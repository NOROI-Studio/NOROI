from bake import *
from PIL import Image
from math import sin,cos,pi
from collections import defaultdict
# Data is in metres with forward along +Z. Reflect X for Unity on serialization.
def raw(a,fmt='<f4'):return np.asarray(a,dtype=fmt).tobytes()
def num(a):return struct.pack('<i',a)
def text(s):return num(len(s))+s.encode()
def write_motion():
 names=['Idle_relaxed','Walk_forwards','Run_jog_forwards','Run_sprint','Idle_with_a_sword','Sword_slash','Block_with_the_sword','Dodge_roll','Hit_to_the_chest','Action_pick_up_from_a_table','Death_fall_backwards','Punch_cross_right_2','Punch_hook_right_2','Action_interact']
 with (out/'Movement.bytes').open('wb') as f:
  f.write(num(len(P)))
  for i in range(66):
   f.write(text(nodes[i]['name'])+num(parents[i])+raw(P[i]*[-1,1,1]))
  f.write(num(len(names)))
  for name in names:
   t,pt,q,rots=sample(name)
   cp=pt[:,64].copy()
   drift=cp[-1]-cp[0];drift[1]=0
   cp-=np.linspace(0,1,len(t))[:,None]*drift
   cp[:,0]*=-1
   if name in names[:5]:
    cp[-1]=cp[0];q[-1]=q[0]
   f.write(num(len(t))+raw(cp)+raw(q))
write_motion()
def mhproxy(key):
 path=Path(key)
 v,uv,faces=readobj(str(path)+'.obj')
 scl={};q=[]
 for line in open(str(path)+'.mhclo'):
  s=line.split()
  if not s:continue
  if '_scale' in s[0]:
   ax='xyz'.index(s[0][0]);scl[ax]=abs(V[int(s[1]),ax]-V[int(s[2]),ax])/float(s[3])
  if len(s)==9 and s[0].isdigit():q.append(list(map(float,s)))
 q=np.array(q);assert len(q)==len(v)
 v=(V[q[:,:3].astype(int)]*q[:,3:6,None]).sum(1)+q[:,6:9]*[scl[j] for j in range(3)]
 return v,uv,sum(faces.values(),[])
def skinweight(b):
 if isinstance(b,(int,np.integer)):return [(b,1.)]
 return [(k,v) for k,v in b.items() if v>.00001]
def norm(x):return x/max(np.linalg.norm(x),1e-7)
def between(a,b):
 u,v=norm(a),norm(b);return R.from_quat([*np.cross(u,v),1+u@v]).as_matrix()
def frame(x,z):
 x=norm(x);y=norm(np.cross(z,x));return np.array([x,y,np.cross(x,y)]).T
def mix(i,j,t):
 t=np.clip(t,0,1);return {i:1-t,j:t}
class Model:
 def __init__(self):
  self.verts=[];self.parts=defaultdict(list)
 def add(self,p,uv,b):
  w=sorted(skinweight(b),key=lambda x:-x[1])[:4];total=sum(x[1] for x in w)
  w+=[(0,0)]*(4-len(w))
  self.verts.append((*p,*uv,*[k for k,v in w],*[v/total for k,v in w]))
  return len(self.verts)-1
 def poly(self,m,ids):
  for k in range(2,len(ids)):self.parts[m].extend((ids[0],ids[k-1],ids[k]))
 def obj(self,m,v,uv,faces,b):
  seen={}
  for face in faces:
   ids=[]
   for k in face:
    i,j=k
    if k not in seen:seen[k]=self.add(v[i],uv[j],b[i] if isinstance(b,list) else b)
    ids.append(seen[k])
   self.poly(m,ids)
 def write(self,name):
  v=np.array(self.verts)
  v[:,0]*=-1
  with (out/(name+'.bytes')).open('wb') as f:
   f.write(num(len(v))+raw(v)+num(len(self.parts)))
   for mat,idx in self.parts.items():f.write(text(mat)+num(len(idx))+raw(np.array(idx).reshape(-1,3)[:,::-1],'<i4'))
  print(name,len(v),sum(len(x) for x in self.parts.values())//3,flush=True)
def headvert(v):
 return (v-pos('head'))*[.106,.109,.105]+[0,1.635,-.009]
face=Model()
face.obj('skin',headvert(V),UV,[q for q in F['body'] if min(V[x,1] for x,u in q)>5.88],1)
for k,m in [('high-poly','eyes'),('eyebrows/eyebrow004/eyebrow004','brow')]:
 v,uv,f=mhproxy(k)
 if m=='eyes':
  from scipy.sparse.csgraph import connected_components
  from scipy.sparse import coo_matrix
  edges=np.array([(p[0],q[0]) for face0 in f for p,q in zip(face0,face0[1:])])
  _,g=connected_components(coo_matrix((np.ones(len(edges)),edges.T),shape=(len(v),len(v))),directed=False)
  f=[face0 for face0 in f if g[face0[0][0]] in (1,3)]
  v[:,2]+=.015
 if m=='brow':
  v[:,2]+=.018
  v[:,1]=7.30+(v[:,1]-7.30)*1.25
 face.obj(m,headvert(v),uv,f,1)
 print(m,headvert(v).min(0),headvert(v).max(0))
face.write('Visage')
for name,k in [('Tied','ponytail01'),('Short','short04'),('Loose','short03')]:
 hair=Model();v,uv,f=mhproxy('hair/'+k+'/'+k)
 hair.obj(name,headvert(v),uv,f,1)
 hair.write(name)
 shutil.copyfile('hair/'+k+'/'+k+'_diffuse.png',out/(name+'.png'))
shutil.copyfile('eyebrows/eyebrow004/eyebrow004.png',out/'brow.png')
shutil.copyfile('eyes/materials/brown_eye.png',out/'eyes.png')
# Only include texels used by the face and hands.
from PIL import ImageDraw
img=Image.open(next(Path('skins/young_asian_male').glob('*.png')))
mask=Image.new('L',img.size);paint=ImageDraw.Draw(mask)
hands=[q for q in F['body'] if min(abs(V[x,0]) for x,u in q)>4.15]
for q in hands+[q for q in F['body'] if min(V[x,1] for x,u in q)>5.4]:
 pts=[(int(UV[j,0]*img.width),int((1-UV[j,1])*img.height)) for x,j in q]
 paint.polygon(pts,255);paint.line(pts+pts[:1],255,12)
Image.composite(img,Image.new("RGB",img.size,(173,116,90)),mask).save(out/'skin.png')
# Fit the measured human rest pose to the motion library's bind skeleton.
weights=json.load(open('default_weights.mhw'))['weights']
W=[defaultdict(float) for _ in V]
for key,arr in weights.items():
 side=key.endswith('.R');offset=24*side
 name=key.split('.')[0];id=1
 if name.startswith('finger'):
  f,j=map(int,re.findall(r'\d+',name));id=[22,6,10,18,14][f-1]+offset-j+1
 elif name.startswith('metacarpal') or name=='wrist':id=23+offset
 elif name.startswith('upperarm'):id=25+offset
 elif name.startswith('lowerarm'):id=24+offset
 elif name.startswith(('shoulder','clavicle')):id=26+offset
 elif name.startswith('upperleg'):id=58+5*side
 elif name.startswith('lowerleg'):id=57+5*side
 elif name.startswith(('toe','foot')):id=56+5*side
 elif name.startswith('neck'):id=2
 elif name.startswith(('root','pelvis')):id=64
 elif name.startswith('breast'):id=51
 elif name.startswith('spine'):id=[0,51,51,52,53,64][int(name[-1])]
 for i,w in arr:W[i][id]+=w
transforms={}
def fit(id,src,dst,mat):transforms[id]=(src,dst,mat)
for id,y in [(64,.53),(53,1.7),(52,2.67),(51,3.9),(2,5.55),(1,6.8)]:
 fit(id,np.array([0.,.53,-.026]),np.array([0,.95,-.036]),np.diag([.113,.111,.103]))
for s in [0,1]:
 pref=['l-','r-'][s];sign=1-2*s
 def joint(n):return pos(pref+n)
 for a,b,i,j in [('upper-leg','knee',58+5*s,57+5*s),('knee','ankle',57+5*s,56+5*s),('ankle','foot-1',56+5*s,55+5*s),('shoulder','elbow',25+24*s,24+24*s),('elbow','hand',24+24*s,23+24*s)]:
  src=joint(a);v=joint(b)-src;w=P[j]-P[i];mat=between(v,w)*np.linalg.norm(w)/np.linalg.norm(v)
  fit(i,src,P[i],mat)
 fit(26+24*s,joint('shoulder'),P[25+24*s],np.diag([.115,.115,.11]))
 i=23+24*s
 m=frame(P[10+24*s]-P[i],P[6+24*s]-P[14+24*s])@frame(joint('finger-3-1')-joint('hand'),joint('finger-2-1')-joint('finger-5-1')).T
 fit(i,joint('hand'),P[i],m*.104)
 for finger,z in enumerate([22,6,10,18,14],1):
  for k in range(3):
   i=z+24*s-k
   src=joint(f'finger-{finger}-{k+1}')
   vec=joint(f'finger-{finger}-{k+2}')-src;dest=P[i-1]-P[i]
   fit(i,src,P[i],between(m@vec,dest)@m*.108)
body=Model()
T=np.zeros_like(V)
for i,w in enumerate(W):
 for b,p in w.items():
  src,dst,m=transforms[b];T[i]+=p*(dst+m@(V[i]-src))
 if w:T[i]/=sum(w.values())
Q=F['body']
body.obj('skin',T,UV,hands,W)
# Scarf base, cloth tunic and sleeves follow the underlying muscle weights.
shirt=[q for q in Q if all(V[x,1]>.64 and V[x,1]<5.38 and abs(V[x,0])<4.53 for x,j in q)]
body.obj('ink',T,UV,shirt,W)
body.write('Anatomy')
# Kurohana field clothes. All armour and embroidery share one skinned mesh.
suit=Model()
def panel(mat,n,h,fn,flip=False):
 start=len(suit.verts)
 for k in range(h+1):
  for j in range(n+1):
   u=j/n;v=k/h;p,w=fn(u,v)
   i=suit.add(p,[u,v],w)
   if k and j:
    face=[i-n-2,i-n-1,i,i-1]
    suit.poly(mat,face[::-1] if flip else face)
def loft(mat,rings,b,x=0,fold=.01,n=36,warp=lambda a,t:0):
 def row(u,v):
  a=u*2*pi;y,rx,rz,z=rings[round(v*(len(rings)-1))]
  d=1+fold*(sin(a*9+v*1.7)+.4*cos(a*16-v))
  return (x+sin(a)*rx*d,y+warp(a,v),z+cos(a)*rz*d),b(y) if callable(b) else b
 panel(mat,n,len(rings)-1,row)
def band(mat,x,y,z,rx,rz,h,b,warp=lambda a,t:0):
 loft(mat,[(y-h*.5,rx,rz,z),(y+h*.5,rx,rz,z)],b,x,.006,36,warp)
def spine(y):
 if y<1.08:return mix(64,53,(y-1)/.08)
 if y<1.21:return mix(53,52,(y-1.08)/.13)
 return mix(52,51,(y-1.21)/.13)
def tube(mat,points,r,b,n=8):
 points=np.array(points);axes=[];u=np.array([0,1.,0])
 for i,p in enumerate(points):
  d=norm(points[min(i+1,len(points)-1)]-points[max(i-1,0)])
  if abs(d@u)>.995:u=np.array([1.,0,0])
  u=norm(u-d*(d@u));axes.append((u,np.cross(d,u)))
 def row(x,t):
  i=round(t*(len(points)-1));u,v=axes[i];p=points[i];a=x*2*pi
  return p+r*(cos(a)*u+sin(a)*v),b(p[1]) if callable(b) else b
 panel(mat,n,len(points)-1,row)
def jewel(mat,p,r,b):
 x,y,z=p
 loft(mat,[(y+sin(a)*r,max(.0001,r*cos(a)),max(.0001,r*cos(a)),z) for a in np.linspace(-pi/2,pi/2,7)],b,x,0,10)
loft('robe',[(.908,.177,.126,-.035),(.932,.181,.128,-.031),(.974,.183,.14,-.028),(1.06,.172,.129,-.018),(1.14,.153,.126,-.012),(1.18,.16,.13,-.01),(1.235,.176,.141,-.011),(1.3,.2,.152,-.012),(1.36,.214,.15,-.017),(1.4,.217,.139,-.022),(1.447,.21,.126,-.026),(1.482,.16,.113,-.029),(1.525,.087,.081,-.02)],spine,fold=.022,n=56)
# Layered waist, oxblood obi and gilt ropes.
for mat,y,rx,rz,h in [('leather',1.04,.184,.146,.17),('silk',1.023,.193,.15,.102),('gold',1.045,.196,.153,.009),('gold',1.026,.197,.154,.005),('ink',.971,.191,.148,.015)]:
 band(mat,0,y,-.021,rx,rz,h,spine,lambda a,t:.012*sin(2*a+.23)+.005*cos(5*a))
for s in [-1,1]:
 # Crossover collar, bound with narrow embroidered tape.
 path=np.array([[.074*s,1.54,.052],[.123*s,1.469,.086],[.113*s,1.412,.101],[.061*s,1.339,.139],[0,1.26,.14],[-.071*s,1.17,.109],[-.129*s,1.079,.069]])
 def lap(x,t):
  p=path[round(t*6)]+np.array([s*(x-.5)*.057,-(x-.5)*.032,.006*s+.009])
  return p,spine(p[1])
 panel('ink',5,6,lap)
 for edge in [.08,.91]:tube('gold' if edge<.5 else 'linen',[lap(edge,j/6)[0]+[0,0,.002] for j in range(7)],.003,spine)
 i=0 if s>0 else 1
 upper=25+24*i;lower=upper-1;thigh=58+5*i;shin=thigh-1;foot=thigh-2;x=s*.114
 # Voluminous above, bound tightly below knee.
 def wt(y):
  if y>.81:return mix(thigh,64,(y-.81)/.155)
  return mix(shin,thigh,(y-.465)/.15)
 loft('pants',[(.348,.062,.066,-.058),(.403,.078,.083,-.052),(.458,.085,.093,-.044),(.507,.083,.085,-.035),(.546,.079,.09,-.033),(.58,.084,.092,-.035),(.62,.092,.108,-.039),(.71,.105,.119,-.04),(.81,.11,.137,-.041),(.91,.115,.139,-.046),(.99,.089,.115,-.044)],wt,x,.044,32)
 loft('leather',[(.062,.048,.057,-.085),(.135,.045,.055,-.079),(.22,.055,.064,-.073),(.335,.072,.078,-.062),(.392,.073,.078,-.058),(.435,.067,.074,-.049)],shin,x,.01,24)
 for j in range(7):
  r=.055+j*.0043
  band('gold' if j in (1,6) else 'ink',x,.161+j*.045,-.077+.004*j,r,r+.009,.011 if j in (1,6) else .023,shin,lambda a,t:.016*sin(a+j*pi))
 loft('leather',[(.002,.059,.149,-.005),(.041,.061,.151,-.005),(.065,.059,.138,-.012),(.09,.055,.106,-.043),(.115,.05,.063,-.073),(.148,.043,.05,-.077)],foot,x,.007,24,lambda a,v:.014*max(0,cos(a))**4)
 band('ink',x,.012,-.005,.061,.15,.024,foot,lambda a,t:.014*max(0,cos(a))**4)
 def sleeve(u,v):
  length,r,depth=[(.161,.058,.066),(.206,.083,.084),(.247,.084,.085),(.3,.078,.079),(.39,.064,.07),(.455,.059,.062),(.49,.064,.066),(.535,.066,.066),(.57,.059,.058),(.63,.048,.05),(.695,.035,.038)][round(v*10)]
  a=u*2*pi;d=1+.04*sin(a*7+v*5)
  b=mix(26+24*i,upper,(length-.16)/.06) if length<.22 else mix(upper,lower,(length-.39)/.14)
  return (length*s,1.455+sin(a)*r*d,-.068+cos(a)*depth*d),b
 panel('robe',32,10,sleeve,s>0)
 for j in range(8):
  h=.505+.025*j;r=.071-.0041*j
  tube('gold' if j in (0,6) else 'leather',[[s*(h-.012),1.455,-.067],[s*(h+.012),1.455,-.067]],r,lower,22)
 # Shoulder guards with individual gilt studs.
 for j in range(3 if s>0 else 2):
  def plate(u,t):
   a=(u-.5)*3.48;r=.092+j*.003+t*.005
   return (s*(.189+j*.035+t*.043),1.455+r*cos(a),-.066+r*sin(a)),upper
  panel('linen' if s>0 else 'lacquer',24,3,plate,s<0)
  tube('gold',[plate(q/24,.98)[0] for q in range(25)],.003,upper)
  for u in [.08,.17,.83,.92]:jewel('gold',plate(u,.56)[0],.005,upper)
 # Split riding coat attached to each thigh.
 def hem(u,v):
  a=.24+u*2.69;theta=a*s;r=1+.04*sin(12*a+v)
  return (s*(.024+.013*v)+sin(theta)*(.183+.064*v)*r,.987-v*(.278+.173*u+.014*sin(7*u)),-.029+cos(theta)*(.18+.041*v)*r-.023*v),mix(64,thigh,min(1,v*2.13))
 panel('robe',28,10,hem,s>0)
 for t in [.92,.97]:tube('gold' if t>.95 else 'silk',[hem(j/28,t)[0] for j in range(29)],.004,thigh)
# High collar scarf and a wind-blown tail. Extra joints 66 and 67.
loft('silk',[(1.447,.163,.140,-.018),(1.465,.172,.142,-.025),(1.495,.158,.136,-.021),(1.525,.123,.12,-.012),(1.556,.106,.113,-.006),(1.578,.081,.092,-.006)],51,fold=.025,n=52,warp=lambda a,v:.013*sin(a*2+v*4)-.01*cos(a)*(1-v))
for j in range(2):
 def streamer(u,v):
  return (.09+(u-.5)*(.094-.026*v)+(.136-.229*j)*v+.044*sin(v*6),1.49-v*(.56+j*.14+.051*u),-.128-.136*v-.045*sin(v*pi)+.012*sin(6*u+j)),mix(51,66+j,min(1,v*1.2))
 panel('silk',9,18,streamer)
 for t in [.87,.921]:tube('gold',[streamer(x,t)[0] for x in np.linspace(0,1,9)],.0025,66+j)
# Insignia on the back, circular silk cord and gilt crescent.
for k in range(2):
 tube('gold',[(.082*sin(a)+k*.012,1.328+.082*cos(a),-.178+.012*cos(a)**2) for a in np.linspace(.48*k,2*pi-.48*k,39)],.0035,51)
for j in range(5):
 a=j*pi*.4
 tube('gold',[(sin(a+t*.32)*t*.064,1.328+cos(a+t*.32)*t*.064,-.182) for t in np.linspace(0,1,7)],.006,51)
jewel('jade',[0,1.328,-.187],.013,51)
# Japan-inspired layered lamellar breastplate, obi knot and ties.
for k in range(4):
 y=1.09+.044*k;rx=.176+.008*k;rz=.152+.004*k
 band('lacquer',0,y,-.015,rx,rz,.044,spine,lambda a,t:-.04*cos(a)**5)
 band('gold' if k in (0,3) else 'leather',0,y-.019,-.015,rx+.002,rz+.002,.006,spine,lambda a,t:-.04*cos(a)**5)
 for s in (-1,1):
  for a in [.554,2.58]:
   jewel('gold',[s*(rx+.006)*sin(a),y-.04*cos(a)**5,-.015+(rz+.006)*cos(a)],.0055,spine)
for side in (-1,1):
 for k in range(2):
  tube('gold' if k==0 else 'silk',[(side*(.056+.038*cos(a)),1.006+.019*sin(a),.142+.008*k) for a in np.linspace(0,pi*2,19)],.0065,64)
 for j in range(3):
  def tab(u,t):
   return (side*(.088+.059*j+(u-.5)*.053+.038*t),.994-t*(.243-.027*j),.138-.038*j-.012*j*j+.025*t),mix(64,58+(5 if side<0 else 0),t)
  panel('lacquer',3,5,tab)

jewel('gold',[0,1.008,.142],.032,64);jewel('jade',[0,1.008,.161],.018,64)
for j in range(3):
 band('silk',0,1.47+.028*j,-.016,.175-.018*j,.154-.012*j,.044,51,lambda a,t:.018*sin(a+j)+.007*sin(3*a+2*j))
# Swept loose locks. MakeHuman scalp cards remain visible between locks.
# Eclipse circlet, temple chains and one ivory fan of crane feathers
band('ink',0,1.724,.002,.101,.11,.034,1,lambda a,t:.008*sin(a))
for y in (1.709,1.74):
 tube('gold',[(.103*sin(a),y+.008*sin(a),.002+.111*cos(a)) for a in np.linspace(-pi,pi,48)],.0024,1)
tube('gold',[(.032*sin(a),1.751-.038*cos(a),.117) for a in np.linspace(-2.18,2.18,33)],.005,1)
jewel('jade',[0,1.744,.121],.012,1)
for s in [-1,1]:
 tube('gold',[(s*.102,1.63,.022),(s*.111,1.569,.02)],.0025,1)
 jewel('jade',[s*.111,1.568,.02],.009,1)
for k in range(5):
 def feather(u,v):
  w=(u-.5)*.052*(1-v**2)
  return (.254+.088*v+.011*k,1.522+.077*v-.014*k+w,-.101-v*(.16+.023*k)+w),25
 panel('linen' if k%2==0 else 'gold',4,8,feather)
 panel('linen' if k%2==0 else 'gold',4,8,feather,True)
 tube('gold',[feather(.5,u)[0] for u in np.linspace(0,1,8)],.002,25)
for k in range(7):
 a=k*pi/3.5
 tube('gold',[(.061*sin(a)+.019*sin(b)*cos(a)+.033*cos(b)*sin(a),1.318+.061*cos(a)-.019*sin(b)*sin(a)+.033*cos(b)*cos(a),-.194) for b in np.linspace(0,2*pi,20)],.003,51)
jewel('jade',[0,1.32,-.195],.025,51)
suit.write('Raiment')
suit=Model()
rng=np.random.default_rng(991)
def lock(path,radius,mat='hairInk'):
 path=np.array(path)
 def strip(u,v):
  t=v;w=1-t
  p=path[0]*w**3+3*w*w*t*path[1]+3*w*t*t*path[2]+t**3*path[3]
  tangent=norm(w*w*(path[1]-path[0])+2*w*t*(path[2]-path[1])+t*t*(path[3]-path[2]))
  right=norm(np.cross(tangent,norm(p-[0,1.716,-.013])))
  axis=norm(np.cross(tangent,right))
  e=radius*(1-t**1.75)
  return p+e*(right*cos(2*pi*u)+axis*sin(2*pi*u)*.44),1
 panel(mat,7,10,strip)
for s in [-1,1]:
 for j in range(13):
  u=j/12;z=.095-.116*u
  lock([(-.023,1.799,-.009+z*.39),(.055*s,1.829,z+.052),(.102*s,1.742,z+.011),((.091+.016*rng.random())*s,1.632+rng.uniform(-.04,.069),z-.028)],.013+rng.uniform(0,.009),'hairInk' if j%4 else 'hairSheen')
 for j in range(8):
  x=j/7;z=.10-.02*x
  lock([(-.027,1.794,.039),(.019*s,1.809,.10),(.076*s,1.743,.092),((.037+.063*x)*s,1.692+.022*rng.random()-.037*x,z-.028*x)],.0135,'hairInk' if j%3 else 'hairSheen')
 for j in range(13):
  x=j/12
  lock([(s*.015,1.795,-.023),(s*.08*x,1.807,-.134),(.102*s*x,1.692,-.154+.065*x*x),(.112*s*x,1.53+rng.uniform(-.025,.067),-.115+.04*x*x)],.018)
suit.write('Fringe')

