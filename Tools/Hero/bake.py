from human import *
from scipy.spatial.transform import Slerp
from collections import defaultdict
import re, shutil
out=Path('../../NOROI/Assets/_NOROI/Resources/Portador')
out.mkdir(exist_ok=True)
d,a=glb('KinemIQ_Mannequin');sk=d['skins'][0];bind=np.linalg.inv(a(sk['inverseBindMatrices']).reshape(-1,4,4).transpose(0,2,1))
nodes=d['nodes']; indices=sk['joints']
assert sorted(indices)==list(range(66))
B=np.zeros((66,4,4));B[indices]=bind
P=B[:,:3,3]
def rotation(i):return R.from_matrix(B[i,:3,:3])
parents=[-1]*66
for j in indices:
 for k in nodes[j].get('children',[]):parents[k]=j
def sample(name):
 g,acc=glb('GLB/'+name)
 an=g['animations'][0]
 dur=acc(0)[-1,0]
 times=np.linspace(0,dur,round(float(dur)*30)+1)
 A={};p0={}
 for c in an['channels']:
  i=c['target']['node'];s=an['samplers'][c['sampler']]
  t=acc(s['input']).ravel();v=acc(s['output'])
  if c['target']['path']=='rotation':
   A[i]=Slerp(t,R.from_quat(v))(np.clip(times,t.min(),t.max())) if len(t)>1 else R.from_quat(np.tile(v,(len(times),1)))
  if c['target']['path']=='translation':p0[i]=np.array([np.interp(times,t,x) for x in v.T]).T
 globalRot={};delta={};Q=np.zeros((len(times),66,4));points=np.zeros((len(times),66,3))
 for i in indices:
  assert g['nodes'][i]['name']==nodes[i]['name']
  j=parents[i]
  prev=globalRot[j] if j>=0 else R.identity()
  globalRot[i]=prev*A.get(i,R.from_quat(g['nodes'][i].get('rotation',[0,0,0,1])))
  delta[i]=globalRot[i]*rotation(i).inv()
  local=delta[j].inv()*delta[i] if j>=0 else delta[i]
  Q[:,i]=local.as_quat()*[1,-1,-1,1]
  if i==64:points[:,i]=prev.apply(p0[i])
  elif j>=0:points[:,i]=points[:,j]+delta[j].apply(P[i]-P[j])
 return times,points,Q,delta
if __name__=='__main__':
 for name in ['Walk_forwards','Run_jog_forwards','Run_sprint','Idle_relaxed','Idle_with_a_sword','Sword_slash','Dodge_roll','Block_with_the_sword']:
  ts,pts,q,r=sample(name)
  print(name,len(ts),'first',pts[0,64].round(2),'end',pts[-1,64].round(2),'ankles',pts[:,[56,61],1].min().round(3),'palm',pts[0,47].round(2),'fingers',(pts[0,34]-pts[0,47]).round(2),'thumb',(pts[0,46]-pts[0,47]).round(2))
  if name=='Walk_forwards':print('hip/foot',np.round(pts[::5,[64,56,61],2],2))
  if name=='Idle_with_a_sword':print([(n,pts[0,n].round(3)) for n in [64,1,25,26,47,48,30,28,46,44,61,62,60]])

