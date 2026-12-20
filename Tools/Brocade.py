from pathlib import Path
import sys
sys.path.insert(0,'Hero/deps')
exec(Path('Surfaces.py').read_text(encoding='utf-8-sig').split('dust=noise')[0])
def sat(v):return np.clip(v,0,1)
def mix(a,b,u):
 u=sat(u)[:,:,None]
 return a*(1-u)+u*np.array(b)
dust=noise(512);cloud=field(6)
# The face unwrap starts at the philtrum, with z pointing out of the mask.
X=np.minimum(x,1-x);Y=1-y
def spot(u,v,w,h):return np.exp(-((X-u)/w)**2-((Y-v)/h)**2)
socket=spot(.067,.435,.057,.087)
cheek=spot(.09,.348,.065,.071)
temple=spot(.184,.478,.08,.27)
lips=spot(.008,.187,.108,.051)
base=np.ones((N,N,3))
skin=mix(base,[.99,.66,.55],cheek*.53+temple*.3)
skin=mix(skin,[.52,.22,.21],socket*.33+lips*.24)
skin=mix(skin,[1,.54,.44],.33*spot(0,.31,.031,.041))
write('LinenFace',np.dstack([skin*(.97+.014*dust+.006*cloud)[:,:,None],.26+.07*dust]))
from scipy.spatial import cKDTree
coords=rng.uniform(0,1,(62,2))
tree=cKDTree(np.vstack([coords,coords+[1,0],coords-[1,0]]))
d,_=tree.query(np.dstack([x+.004*field(11),.55*Y+.003*field(16)]),k=2)
edge=d[:,:,1]-d[:,:,0]
crack=np.exp(-edge*430)
glaze=mix(base,[.16,.082,.14],socket*.98+temple*.52+lips*.7)
glaze*=sat(.87+.051*cloud+.036*dust)[:,:,None]
glaze=mix(glaze,[.08,.022,.036],crack*1.43)
glaze=mix(glaze,[1,.58,.21],crack*sat(.37+noise(5)*.8))
write('Kiln',np.dstack([glaze,.34+.46*crack+.05*dust]))
# Layered seigaiha arcs, plum flowers and woven silk grain
u=x*5;v=y*8
r=np.hypot((u+.5*(np.floor(v)%2))%1-.5,(v%1)*.51+.22)
stitch=np.exp(-48*abs(np.sin(r*32))**2)
thread=stitch*.36+np.exp(-98*abs(np.sin(r*16))**2)*.2
silk=.93+.045*dust+.044*np.sin(x*1200)*np.cos(y*1200)+.052*cloud
for name,base,trim,bud in [('Plum',[.49,.065,.14],[1,.71,.35],[1,.69,.56]),('AshSilk',[.156,.043,.135],[.65,.32,.25],[.84,.042,.11]),('Reed',[.051,.31,.36],[.92,.77,.45],[.81,.94,.82])]:
 fabric=mix(np.array(base),trim,thread)
 raised=thread.copy()
 for j in range(17):
  ax,ay=rng.random(2)
  dx=(x-ax+.5)%1-.5;dy=(y-ay+.5)%1-.5
  a=np.arctan2(dy,dx)+j
  radius=np.hypot(dx,dy)
  t=rng.uniform(.018,.069)*(.76+.23*np.cos(5*a))
  petal=sat((t-radius)*440)*(.87+.13*np.cos(a*10))
  center=sat((t*.31-radius)*350)+sat(1-abs(t-radius)*410)
  fabric=mix(mix(fabric,bud,petal),trim,center)
  raised+=.5*petal+center
 write(name,np.dstack([fabric*silk[:,:,None],.24+.49*raised+.047*dust]))

