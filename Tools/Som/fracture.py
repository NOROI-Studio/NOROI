from pathlib import Path
import sys
sys.path.insert(0,str(Path('../Hero/deps').resolve()))
exec('\n'.join(Path('ritual.py').read_text(encoding='utf-8-sig').splitlines()[:29]))
t=T(1.85)
x=.65*np.sin(2*np.pi*(42*t-2.8*np.exp(-24*t)))*np.exp(-5*t)
for lo,hi,g,rate in [(55,165,1.25,4.3),(400,2700,.35,10),(2000,8800,.52,55),(180,360,.51,5)]:
 n=band(rng.normal(size=len(t)),lo,hi)
 x+=g*n/n.std()*.26*np.exp(-t*rate)
for j in range(19):
 mix(x,air(.08,300,6500),rng.random()**2*.64,.16)
save('fracture',tails(np.tanh(x*1.6),.48,1.7),.81)
