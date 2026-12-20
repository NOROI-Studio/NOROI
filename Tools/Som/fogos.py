from pathlib import Path
exec('\n'.join(Path('ritual.py').read_text(encoding='utf-8-sig').splitlines()[:29]))
for i,k in enumerate(['curse8','curse9','break8','break9','mend','unbind']):
 d=[.7,1.06,.62,.91,1.85,1.28][i];a=T(d)*0
 mix(a,air(d,90,1150 if i%2 else 4000),0,.6)
 if i<4:mix(a,sweep(d*.8,68 if i<2 else 165,420 if i<2 else 37),0,.35)
 for l in range(7):
  f=[172,114,73,55,330,440][i]*(1+l*.502)
  mix(a,sweep(d*.48,f,f*(1.05 if i>=4 else .65)),l*d*.064,.092)
 save(k,tails(a,.44,1.4))
t=T(1.72)
freq=242+248*np.sin(t*1.76)+17*np.sin(t*40)+rng.normal(size=len(t))*12
phase=2*np.pi*np.cumsum(freq)/F
raw=signal.sawtooth(phase,.24)+.54*signal.sawtooth(phase*.504,.4)
a=sum(band(raw,lo,hi)*g for lo,hi,g in [(600,920,.8),(1150,1470,1),(2290,3020,.59)])+.23*air(1.72,300,4200)
save('wail',tails(np.tanh(a*1.5)*np.sin(t*np.pi/1.72)**.64,.72,1.8),.67)
