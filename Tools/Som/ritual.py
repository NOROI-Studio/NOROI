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

def sweep(d,lo,hi):
 t=T(d);return np.sin(2*np.pi*(lo*t+(hi-lo)*t*t/(2*d)))*np.sin(t*np.pi/d)**1.35
def air(d,lo,hi):
 t=T(d);return normal(band(rng.normal(size=len(t)),lo,hi)*np.sin(np.pi*t/d)**2)
for j in range(4):
 a=T([1.13,.93,1.19,1.28][j])*0
 if j==0:
  for t in [0,.17,.58,.75]:
   mix(a,sweep(.19,158,49),t,.54);mix(a,air(.16,135,650),t,.32)
  mix(a,air(.86,1200,4700),.21,.41)
 if j==1:
  mix(a,air(.91,240,2500),0,.48)
  for i in range(9):mix(a,sweep(.25,1280+i*65,690-i*24),.067*i,.12)
 if j==2:
  for i in range(3):
   mix(a,sweep(1.1,330+7*i,420+13*i),0,.23);mix(a,air(.47,1800,7100),i*.32,.42)
 if j==3:
  mix(a,air(1.26,94,1120),0,.63)
  for i in range(6):mix(a,sweep(1.1,50+i*19,220+i*76),.022*i,.12)
 save('curse'+str(j+4),tails(a,.43,.96))
 b=T(.94)*0
 mix(b,sweep(.32,170,43),0,.68)
 mix(b,air(.35,160,2200),0,.64)
 if j==0:
  for i in range(18):mix(b,sweep(.06,360+30*i,640+60*i),rng.uniform(0,.67),.25)
 if j==1:mix(b,air(.89,600,4500),.02,.52)
 if j==2:
  for f in (730,737,1466):mix(b,sweep(.87,f,f*.97),0,.2)
 if j==3:mix(b,sweep(.59,55,435),0,.32)
 save('break'+str(j+4),tails(b,.46,.81))
a=T(.84)*0
mix(a,air(.64,90,2050),0,.65)
for i in range(6):mix(a,sweep(.52,74+39*i,320+88*i),0,.12)
mix(a,sweep(.28,184,41),.44,.82);mix(a,air(.18,340,5800),.43,.7)
save('rush',tails(a,.44,1.25),.74)
mix(a,air(.45,240,720),.04,.6)
save('castaway',tails(a[::-1],.3,.72))

