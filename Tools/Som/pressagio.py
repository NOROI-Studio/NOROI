from pathlib import Path
import sys
sys.path.insert(0,str(Path('../Hero/deps').resolve()))
exec('\n'.join(Path('ritual.py').read_text(encoding='utf-8-sig').splitlines()[:29]))
rng=np.random.default_rng(412)
def texture(t,lo,hi):
 x=band(rng.standard_normal(len(t)),lo,hi)
 return x/max(x.std(),.001)
def breath(d,pitch,slope,rough):
 t=T(d);u=t/d
 f=pitch*(1+slope*u+.051*np.sin(33*t)+.028*texture(t,3,16))
 ph=np.cumsum(f)*2*np.pi/F
 folds=signal.sawtooth(ph,.21)+.47*signal.sawtooth(ph*.501,.25)
 folds*=.48+.44*np.sin(2*np.pi*(12*t+4*u*u))+.22*texture(t,5,32)
 raw=folds+.22*texture(t,160,2700)
 v=sum(band(raw,lo,hi)*g for lo,hi,g in [(94,243,1.25),(421,603,1.4),(1280,1510,.91),(2540,2810,.38)])
 v+=rough*(.12*texture(t,330,920)+.047*texture(t,2550,6170))
 return np.tanh(1.5*v)*np.sin(np.pi*u)**.82
def snap(p):
 t=T(.175)
 return (.82*np.sin(2*np.pi*p*t)+.49*texture(t,510,2900))*np.exp(-46*t)
for i in range(3):
 d=1.45+.36*i
 a=breath(d,53+15*i,[.46,-.32,.78][i],1)
 for k in range(6):mix(a,snap(318+44*k),.08+k*.108+k*k*.009,.25)
 save('rasp'+str(i),tails(a,.46,1.4),.69)
# Silence punctuated by three hard taps and a descending, subharmonic rattle.
a=T(2.35)*0
for k in range(3):mix(a,snap(820-k*155),.005+k*.134,.72)
mix(a,breath(1.82,165,-.75,1.44),.16,.68)
mix(a,sweep(.9,119,36),.015,.42)
save('edict',tails(a,.39,1),.86)
for i,name in enumerate(['pounce','snarl','husk','rattle','curse10','break10','curse11','break11']):
 d=[1.11,2.34,2.12,1.42,.83,.74,.97,1.14][i]
 t=T(d)
 a=breath(d,[175,84,66,104,135,82,172,74][i],[1.4,1.8,-.47,-.5,.8,-.46,-.66,.6][i],1.26)
 if i in (0,1,3,7):
  a+=.46*breath(d,61,.52,.58)
  a+=.18*signal.chirp(t,1680,d,470)*np.sin(t*np.pi/d)**3
 if i in (2,4,6):a=a[::-1].copy()
 for j in range([7,4,3,10,3,6,9,6][i]):
  mix(a,snap(410+j*71),.018+d*.057*j,.43)
 if i in (5,7):mix(a,sweep(.38,130,32),0,.99)
 save(name,tails(a,.51,1.54),.8)
demo=T(13)*0
for k,z in [('rasp2',0),('edict',3),('pounce',5.55),('curse10',7.6),('break10',8.54),('snarl',9.4)]:
 mix(demo,wavfile.read(out/(k+'.wav'))[1]/32768,z)
wavfile.write('../../../Pressagio.wav',F,(normal(demo)*24200).astype('int16'))
