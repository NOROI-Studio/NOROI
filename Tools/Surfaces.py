"""Synthesize periodic albedo, smoothness and tangent-space normal fields for NOROI."""
from pathlib import Path
import numpy as np
from PIL import Image
P=Path(__file__).resolve().parents[1]/'NOROI/Assets/_NOROI/Resources/Surfaces'
P.mkdir(parents=True,exist_ok=True)
rng=np.random.default_rng(98976)
N=512
y,x=np.mgrid[:N,:N].astype('f')/N
def noise(a,b=None):
 b=b or a
 g=rng.standard_normal((b,a)).astype('f')
 X=x*a;Y=y*b
 i=X.astype(int);j=Y.astype(int)
 u=X-i;v=Y-j
 u=u*u*(3-2*u);v=v*v*(3-2*v)
 return ((1-u)*g[j,i]+u*g[j,(i+1)%a])*(1-v)+((1-u)*g[(j+1)%b,i]+u*g[(j+1)%b,(i+1)%a])*v
def field(a=4,b=4):
 return sum(noise(a*2**i,b*2**i)*.58**i for i in range(6))
def write(name,c):
 Image.fromarray(np.clip(c*255,0,255).astype('uint8')).save(P/(name+'.png'))
def tile(name,h,base,contrast,bump,smooth,color=(1,1,1)):
 s=np.clip(base+contrast*h,.23,1)
 rgb=np.stack([s*c for c in color],-1)
 write(name,np.dstack([rgb,np.clip(smooth+.12*h,.04,1)]))
 dx,dy=[(np.roll(h,1,i)-np.roll(h,-1,i))*bump for i in (1,0)]
 n=np.stack([dx,-dy,1+dx*0],-1)
 write(name+'_n',n/np.linalg.norm(n,axis=2,keepdims=True)*.5+.5)
dust=noise(512)
w=field(5,3)
f=x+.013*w+.007*np.sin(12.566*y)
wood=.45*field(25,3)+.32*np.sin(f*2*np.pi*41)+.14*dust+.25*w-1.4*(noise(148,3)>.95)
tile("wood",wood,.86,.21,.36,.35,(1,.97,.91))
tile("hair",field(34,2)*.6+noise(272,2)*.48,.81,.21,.28,.56)
tile("cloth",.36*field()+.28*dust+np.sin(x*np.pi*260)*np.cos(y*np.pi*260)*.68,.9,.13,.24,.18)
tile("paper",.57*w+.2*dust+.21*noise(220,38),.94,.088,.14,.14)
tile("skin",w*.3+dust*.5,.98,.049,.1,.29)
tile("metal",w*.3+noise(8,248)*.24+dust*.32,.91,.14,.18,.69)
crack=np.exp(-np.abs(field(6,7))*20)
stone=.5*field(8,7)+.21*noise(75)+.24*dust+.18*w-1.6*crack
tile("stone",stone,.81,.22,.47,.43)
tile("roof",stone*.6-.7*(np.cos(2*np.pi*y*8)>.955)+.3*np.cos(2*np.pi*x*16),.85,.19,.35,.42)
tile("soil",field(7,9)*.53+.38*dust+.23*noise(110),.79,.23,.58,.27,(1,.97,.87))
tile("moss",noise(108)*.55+.5*field(12,10)+.28*dust,.83,.26,.51,.19)
tile("wet",.34*field(3,6)+.06*dust,.87,.12,.23,.93)
# Cloud density, broad ripples and speckled lunar maria
write("ether", np.stack([.51+.165*field(5,8),.44+.173*field(6,4),.43+.18*field(13,10)],-1))