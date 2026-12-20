"""Build the detailed rigged hero meshes without modifying the source assets."""
from pathlib import Path
import sys,struct
sys.path.insert(0,str(Path(__file__).parent/'deps'))
import numpy as np
root=Path(__file__).resolve().parents[2]/'NOROI/Assets/_NOROI/Resources/Portador'
def number(n):return struct.pack('<i',n)
def refine(name):
 with (root/(name+'.bytes')).open('rb') as f:
  count=lambda:struct.unpack('<i',f.read(4))[0]
  n=count()
  a=np.frombuffer(f.read(n*52),'<f4').reshape(n,13)
  parts=[]
  for _ in range(count()):
   mat=f.read(count());size=count()
   parts.append((mat,np.frombuffer(f.read(size*4),'<i4').reshape(-1,3)))
  assert not f.read()
 tri=np.concatenate([p[1] for p in parts])
 p=a[:,:3].astype('f8')
 def dot(a,b):return (a*b).sum(1,keepdims=True)
 def unit(v):return v/np.maximum(np.linalg.norm(v,axis=1,keepdims=True),1.e-12)
 # A common position normal on duplicate UV seam vertices avoids splitting the silhouette.
 _,weld=np.unique(p,axis=0,return_inverse=True)
 weld=weld.ravel()
 normal=np.zeros_like(p)
 fn=np.cross(p[tri[:,1]]-p[tri[:,0]],p[tri[:,2]]-p[tri[:,0]])
 for corner in tri.T:np.add.at(normal,weld[corner],fn)
 normal=unit(normal[weld])
 pairs=np.stack((tri,np.roll(tri,-1,axis=1)),axis=-1).reshape(-1,2)
 edges,indices=np.unique(np.sort(pairs,axis=1),axis=0,return_inverse=True)
 i,j=edges.T
 d=p[j]-p[i]
 length=np.linalg.norm(d,axis=1,keepdims=True)
 n1,n2=normal[i],normal[j]
 # Cubic point-normal edge midpoint with sharp-edge and displacement limits.
 offset=(dot(d,n2)*n2-dot(d,n1)*n1)/8
 factor=np.clip((dot(n1,n2)-.32)/.5,0,1)
 offset*=factor*np.minimum(1,.0024/np.maximum(np.linalg.norm(offset,axis=1,keepdims=True),1.e-9))
 mid=(a[i]+a[j])*.5
 mid[:,:3]+=offset
 weights=np.zeros((len(edges),68),np.float32)
 for idx in (i,j):
  for k in range(4):np.add.at(weights,(np.arange(len(edges)),a[idx,5+k].astype(int)),.5*a[idx,9+k])
 ids=np.argsort(-weights,axis=1)[:,:4]
 values=np.take_along_axis(weights,ids,axis=1)
 mid[:,5:9]=ids
 mid[:,9:]=values/np.maximum(values.sum(1,keepdims=True),1.e-9)
 vertices=np.concatenate((a,mid))
 assert np.all(np.isfinite(vertices)) and np.max(abs(vertices[:,9:].sum(1)-1))<.002
 ab,bc,ca=(indices.reshape(-1,3)+n).T
 x,y,z=tri.T
 triangles=np.stack((x,ab,ca,ab,y,bc,ca,bc,z,ab,bc,ca),axis=1).astype('<i4')
 assert triangles.min()>=0 and triangles.max()<len(vertices)
 with (root/(name+'HD.bytes')).open('wb') as out:
  out.write(number(len(vertices))+vertices.astype('<f4').tobytes()+number(len(parts)))
  start=0
  for mat,idx in parts:
   sub=triangles[start:start+len(idx)];start+=len(idx)
   out.write(number(len(mat))+mat+number(sub.size)+sub.tobytes())
 print(name,n,len(vertices),len(tri),len(tri)*4,flush=True)
for asset in ['Anatomy','Raiment','Visage','Fringe','Short','Tied','Loose']:refine(asset)
