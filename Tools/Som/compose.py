from pathlib import Path
import numpy as np,zipfile,subprocess,imageio_ffmpeg
from scipy import signal
from scipy.io import wavfile
F=32000
out=Path('../../NOROI/Assets/_NOROI/Resources/AudioVale')
out.mkdir(exist_ok=True)
rng=np.random.default_rng(183)
ff=imageio_ffmpeg.get_ffmpeg_exe()
def T(d):return np.arange(round(F*d))/F
def normal(x):return x/max(.000001,np.max(abs(x)))
def band(x,a,b):return signal.sosfilt(signal.butter(2,[a,b],fs=F,btype='band',output='sos'),x)
def speed(x,s):return np.interp(np.arange(0,len(x)-1,s),np.arange(len(x)),x)
def mix(dst,x,t,g=1):
 i=round(t*F);n=min(len(x),len(dst)-i)
 if n>0:dst[i:i+n]+=x[:n]*g
def tails(x,r=.22,sec=1.3):
 t=T(sec);ir=normal(band(rng.normal(size=len(t)),270,5900))*np.exp(-5*t/sec)*np.minimum(1,t*40)
 ir=ir/np.linalg.norm(ir)*r;ir[0]=1
 return signal.fftconvolve(x,ir)
def save(k,x,g=.8):
 x=normal(x)*g
 n=min(320,len(x)//3);x[-n:]*=np.linspace(1,0,n);x[:32]*=np.linspace(0,1,32)
 wavfile.write(out/(k+'.wav'),F,(x*32767).astype('int16'))
def voice(k):
 sr,x=wavfile.read(k);x=normal(x.astype(float))
 idx=np.flatnonzero(abs(x)>.008)
 x=speed(x[max(0,idx[0]-380):idx[-1]+800],sr/F);name=k.stem
 dark=name.startswith(('c','rise','duel','end'))
 x=speed(x,{'npc10':.91,'npc12':1.13,'npc11':.88,'death':.89,'hero1':.9}.get(name,.95 if dark else 1))
 x=np.tanh(2.15*band(x,92,10500))
 if dark:
  y=np.zeros(len(x)+int(.6*F));mix(y,x,0)
  mix(y,speed(x,.84),.059,.28);mix(y,speed(x,1.06),.126,.15);mix(y,x,.28,.13)
  x=y
 if name.startswith('end') and len(x)>3.06*F:x=speed(x,len(x)/(3.06*F))
 save(name,tails(x,.35 if dark else .12,.75),.82)
def note(n,d,dec=2):
 t=T(d);p=2*np.pi*440*2**((n-69)/12)*t
 return sum(np.sin(p*h)*g*np.exp(-t*dec*h**.42) for h,g in [(1,1),(2.003,.45),(3.01,.23),(4.03,.12),(6.1,.04)])*(1-np.exp(-t*355))*np.minimum(1,(d-t)*15)
# A volta da garça. 24 bars, 90 bpm.
def flute(n,d):
 t=T(d);v=2*np.pi*440*2**((n-69)/12)*np.cumsum(1+.004*np.sin(31*t)-.036*np.exp(-22*t))/F
 return (.69*np.sin(v)+.13*np.sin(2*v)+.062*np.sin(3*v)+.035*band(rng.normal(size=len(t)),840,4400))*(1-np.exp(-10*t))*np.minimum(1,(d-t)*4)
def drum(f):
 t=T(.95);p=2*np.pi*(f*t+1.16*(1-np.exp(-39*t)))
 return (np.sin(p)+.4*np.sin(1.54*p)+.14*band(rng.normal(size=len(t)),112,2600)*np.exp(-32*t))*np.exp(-6*t)*np.minimum(1,t*390)
def loop(k,a):
 x=tails(a,.54,2.35);m=F*64;x[:len(x)-m]+=x[m:];x=x[:m]
 x=np.tanh(x/np.std(x)*.18)
 subprocess.run([ff,'-loglevel','error','-y','-f','f32le','-ar',str(F),'-ac','1','-i','pipe:0','-c:a','libvorbis','-q:a','5',str(out/(k+'.ogg'))],input=x.astype('<f4').tobytes(),check=True)
 print(k,x.std(),abs(x).max())
bed=np.zeros(68*F);rush=bed.copy();beat=2/3
for bar in range(24):
 at=bar*4*beat;b=bar%8
 root=[38,38,34,36,38,41,36,33][b]
 for n,g in [(root,.27),(root+7,.16),(root+12,.096)]:
  t=T(3.94);p=2*np.pi*440*2**((n-69)/12)*t
  mix(bed,(np.sin(p)+.58*np.sin(p*1.004)+.23*np.sin(p*2.01))*np.sin(np.pi*t/3.94)**1.4,at,g)
 for i,n in enumerate([[62,69,74,77],[69,65,62,57],[65,70,77,74],[67,72,79,67],[62,69,74,81],[65,72,77,81],[67,72,79,72],[69,64,57,64]][b]):
  if i==2 and bar%3==1:continue
  mix(bed,note(n-(12 if bar<8 else 0),1.94,2.4),at+[0,.5,1.5,2.75][i]*beat,.23 if i==0 else .13)
 if bar%2==0:
  for offset,n,d in [[(.5,74,1.38),(2,77,.69),(3,81,2.7),(6,77,1.64)],[(0,77,1.4),(1.5,74,.45),(2,72,2),(4.5,69,2.8)],[(1,69,1),(2,74,2.65),(5,81,.7),(6,84,1.83)],[(0,81,2),(2,79,.5),(2.5,77,1),(4,74,3.4)]][b//2]:
   if bar not in (0,14):mix(bed,flute(n-(12 if bar<6 else 0),d*beat),at+offset*beat,.22)
 for offset,f,g in [(0,64,1),(1.5,92,.55),(2,74,.72),(3.5,106,.49)]+([(2.75,105,.48),(3,98,.5)] if b in [3,7] else []):
  mix(rush,drum(f),at+beat*offset,g)
 for i in range(8):
  mix(rush,note(root+[12,19,24,19][i%4],.41,7),at+i*.5*beat,.18 if i%2==0 else .105)
loop('garca',bed);loop('cacada',rush)

