import struct,json,numpy as np
from scipy.spatial.transform import Rotation as R
from pathlib import Path
def readobj(path):
 v=[];uv=[];faces={};g=''
 for l in open(path):
  if l.startswith('v '):v.append(list(map(float,l.split()[1:4])))
  if l.startswith('vt '):uv.append(list(map(float,l.split()[1:3])))
  if l.startswith('g '):g=l.split()[1]
  if l.startswith('f '):faces.setdefault(g,[]).append([tuple(int(c)-1 for c in k.split('/')[:2]) for k in l.split()[1:]])
 return np.array(v),np.array(uv),faces
V,UV,F=readobj('base.obj')
for n,m in [('asian-male-young',.82),('caucasian-male-young',.18),('universal-male-young-maxmuscle-averageweight',.47)]:
 data=np.loadtxt(n+'.target')
 V[data[:,0].astype(int)]+=m*data[:,1:]
def pos(g):return V[[k[0] for q in F['joint-'+g] for k in q]].mean(0)
def glb(name):
 b=open(name+'.glb','rb').read()
 end=20+struct.unpack_from('<I',b,12)[0];d=json.loads(b[20:end])
 def acc(i):
  a=d['accessors'][i];v=d['bufferViews'][a['bufferView']]
  off=end+8+v.get('byteOffset',0)+a.get('byteOffset',0)
  return np.frombuffer(b,'<f4',count=a['count']*{'SCALAR':1,'VEC4':4,'VEC3':3,'MAT4':16}[a['type']],offset=off).reshape(a['count'],-1)
 return d,acc
if __name__=='__main__':
 print('V',V.shape, len(F['body']))
 for g in ['ground','pelvis','spine-4','spine-3','spine-2','spine-1','neck','head','head-2','l-eye','l-shoulder','l-elbow','l-hand','l-upper-leg','l-knee','l-ankle','l-foot-1']:print(g,pos(g).round(3))
 print(' '.join([k for k in json.load(open('default_weights.mhw'))['weights'] if not k.endswith('.R')]))
 d,a=glb('KinemIQ_Mannequin');sk=d['skins'][0];bind=np.linalg.inv(a(sk['inverseBindMatrices']).reshape(-1,4,4).transpose(0,2,1))
 for i,j in enumerate(sk['joints']):
  if i<4 or not any(x in d['nodes'][j]['name'] for x in ('_r','finger','index','pinky','thumb','middle','leaf','ring')):print(j,d['nodes'][j]['name'],bind[i,:3,3].round(3))
 print(d['nodes'][sk['joints'][0]])
 print(glb('GLB/Walk_forwards')[0]['nodes'][66])
