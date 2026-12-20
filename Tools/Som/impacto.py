from pathlib import Path
import sys
sys.path.insert(0,str(Path('../Hero/deps').resolve()))
exec(Path('pressagio.py').read_text(encoding='utf-8-sig').split('for i in range(3):')[0])
for i in range(3):
 t=T(.64)
 f=(126+21*i+55*np.exp(-18*t))*(1-.66*t+.018*texture(t,5,26))
 p=np.cumsum(f)*2*np.pi/F
 src=signal.sawtooth(p,.18)+.21*texture(t,120,2300)
 v=sum(band(src,lo,hi)*g for lo,hi,g in [(110,310,.8),(440,770,1.6),(980,1320,1.1),(2200,3050,.64)])
 x=(np.tanh(1.64*v)+.105*texture(t,510,1560))*np.minimum(t*27,1)*np.exp(-6*t)
 x+=.59*np.sin(2*np.pi*(65*t-.81*np.exp(-97*t)))*np.exp(-19*t)
 mix(x,snap(190+50*i),0,.35)
 save('wound'+str(i),tails(x,.23,.76),.89)
 t=T(.84)
 x=.61*breath(.84,220+68*i,-.76,1.14)*np.exp(-2*t)
 x+=.29*texture(t,90,480)*np.exp(-7*t)
 for j in range(7):
  x+=.075*np.sin(2*np.pi*(1250+j*312+i*231)*t)*np.exp(-11*t)
  mix(x,snap(220+j*65),.012*j,.26)
 save('shatter'+str(i),tails(np.tanh(x),.49,1.13),.8)
demo=T(6.4)*0
for k,name in enumerate(['wound0','wound2','shatter0','shatter2']):
 mix(demo,wavfile.read(out/(name+'.wav'))[1]/32768,k*1.45)
wavfile.write('../../../Dano-Noroi.wav',F,(normal(demo)*24500).astype('int16'))
