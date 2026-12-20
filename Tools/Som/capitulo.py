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
for j in range(8):cue(('grass' if j<4 else 'wood')+str(j%4),1+j*.43,.2)
cue('duel',5,.79)
for j in range(3):
 cue('swing'+str(j+1),8.3+j*.45,.43)
 cue('hit',8.41+j*.45,.36)
cue('seal',9.2,.31)
cue('hero0',11,.79);cue('cast0',11,.5)
cue('curse1',14,.43);cue('c1',14,.77);cue('boom',14.97,.4)
cue('swing4',17,.52);cue('parry',17.3,.45)
cue('cure',18,.4);cue('heal',18,.76)
cue('end3',21,.86)
a*=np.minimum(1,(26-t)/2)*np.minimum(1,t*2)
print('peak',abs(a).max(),'rms',np.std(a))
wavfile.write('../../NOROI/Screenshots/Capitulo1.wav',F,(np.tanh(a)*32700).astype('<i2'))

