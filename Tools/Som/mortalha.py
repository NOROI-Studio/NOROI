from pathlib import Path
import sys,subprocess
sys.path.insert(0,str(Path('../Hero/deps').resolve()))
import numpy as np,imageio_ffmpeg
from scipy import signal
F=32000
D=72
out=Path('../../NOROI/Assets/_NOROI/Resources/AudioVale')
rng=np.random.default_rng(706)
def time(d):return np.arange(round(d*F))/F
def wave(x):return np.sin(2*np.pi*x)
def noise(t,l,h):
 x=signal.sosfilt(signal.butter(3,[l,h],fs=F,btype='band',output='sos'),rng.normal(size=len(t)))
 return x/max(x.std(),1e-6)
def add(b,x,z,p=0):
 i=round(z*F)%len(b)
 y=x[:,None]*np.sqrt([1-p,1+p])
 k=min(len(x),len(b)-i)
 b[i:i+k]+=y[:k]
 if k<len(x): b[:len(x)-k]+=y[k:]
def write(b,id):
 b=signal.sosfilt(signal.butter(2,32,'highpass',fs=F,output='sos'),b,axis=0)
 b=np.tanh(.157*b/b.std())*.91
 print(id,np.max(abs(b)),np.sqrt(np.mean(b*b)))
 subprocess.run([imageio_ffmpeg.get_ffmpeg_exe(),'-loglevel','error','-y','-f','f32le','-ar',str(F),'-ac','2','-i','-','-c:a','libvorbis','-q:a','5',str(out/(id+'.ogg'))],input=b.astype('<f4').tobytes(),check=True)
def space(b,x,z,p=0):
 add(b,x,z,p)
 for i in range(9):add(b,x*.24*np.exp(-i*.23),z+.075+i*.128+rng.random()*.14,(-1)**i*.72)
def bell(f):
 t=time(7)
 return sum(wave(f*k*t)*np.exp(-t*(.62+.15*k))/(k**.7) for k in [1,1.011,2.71,4.13,6.24])*(1-np.exp(-t*90))*(1-t/7)
def bow(f,d,bend):
 t=time(d)
 p=np.cumsum(f*(1+bend*(t/d)**2+.002*wave(t*4.6)+.003*noise(t,1,7)))/F
 return (sum(wave(p*j+.08*wave(t*.7+j))/(j**1.16) for j in range(1,11))+.081*noise(t,830,2950))*np.sin(np.pi*t/d)**1.4
bed=np.zeros((F*D,2))
fight=np.zeros_like(bed)
for i in range(8):
 z=9*i
 t=time(18)
 add(bed,.105*noise(t,62,207)*np.sin(np.pi*t/18)**2,z-8,.5*(-1)**i)
 for j,f in enumerate([46.25,92.91,[138.6,146.8,130.8,98][i%4]]):
  add(bed,bow(f,18,.005*(-1)**i)*[.35,.23,.15][j],z-9+.63*j,(-1)**j*.38)
 space(bed,bow([369.99,392,277,293.66,466,440,329.63,311][i],8,(-1)**i*.05)*.091,z+2,.64*(-1)**i)
 t=time(3.6)
 hiss=noise(t,520,2480)*(.48+.42*wave(t*3.2+.3*wave(t*.9)))*np.sin(np.pi*t/3.6)**2
 space(bed,.052*hiss,z+rng.uniform(1,6),rng.choice([-1,1])*.86)
for z,f in [(1,554.37),(4,523.25),(12,293.66),(23,554.37),(24.75,523.25),(28,233.08),(42,277.18),(52,554.37),(55,523.25),(60,196),(66,185)]:
 x=bell(f)
 space(bed,.21*x,z,rng.uniform(-.55,.55))
 add(bed,.097*x[:F*2][::-1],z-2)
for i in range(96):
 z=.75*i
 for lag,g in [(0,1),(.21,.6)]:
  t=time(.68)
  x=(wave(51*t-1.32*np.exp(-56*t))+.31*wave(102*t)+.26*noise(t,75,290))*np.exp(-9*t)*np.minimum(1,t*160)
  add(fight,g*x,z+lag)
  if i%16 in [0,2,4]:add(bed,g*.26*x,z+lag)
 if i%4==0:
  space(fight,.34*bow([92.5,98,92.5,87.31][i//4%4],3.6,.06),z-.55)
  t=time(1.45)
  scrape=noise(t,1250,1660)*np.sin(np.pi*t/1.45)**4
  space(fight,.07*scrape,z-1.24,.63*(-1)**(i//4))
 if i%8==0:
  space(fight,bow(246.94,6,.42)*.19,z)
  space(fight,bow(261.63,6,-.12)*.16,z,-.44)
write(bed,'mortalha')
write(fight,'pulso')

