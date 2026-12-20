from pathlib import Path
import numpy as np,subprocess,imageio_ffmpeg
from scipy.io import wavfile
out=Path('../../NOROI/Assets/_NOROI/Resources/AudioVale')
ff=imageio_ffmpeg.get_ffmpeg_exe()
def song(k):
 return np.frombuffer(subprocess.check_output([ff,'-loglevel','error','-i',str(out/(k+'.ogg')),'-f','f32le','pipe:1']),'<f4')
F=32000
t=np.arange(26*F)/F
fade=np.clip((t-7)*.6,0,1)*np.clip((23-t)*.55,0,1)
a=song('garca')[10*F:36*F]*(.32-.09*fade)+song('cacada')[10*F:36*F]*fade*.34
def cue(k,time,g):
 sr,x=wavfile.read(out/(k+'.wav'))
 assert sr==F
 i=int(time*F);x=x/32768
 a[i:i+len(x)]+=x*g
cue("duel",.45,.76)
for i in range(4):
 k=str(i+4);at=3.5+3.7*i
 cue("curse"+k,at,.42);cue("c"+k,at,.65)
 cue("break"+k,at+[1.13,.93,1.19,1.28][i],.45)
cue("call",18.6,.77);cue("cursevoice",20.7,.78)
cue("rush",20.7,.45);cue("castaway",21.42,.52)
a*=np.minimum(1,(26-t)/2)*np.minimum(1,t*2)
print('peak',abs(a).max(),'rms',np.std(a))
wavfile.write('../../NOROI/Screenshots/Fusuma.wav',F,(np.tanh(a)*32700).astype('<i2'))
