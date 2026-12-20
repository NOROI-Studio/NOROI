"""Render seamless procedural surfaces in strips, keeping generators deterministic."""
from pathlib import Path
import sys
sys.path.insert(0,'Hero/deps')
exec(Path('Surfaces.py').read_text(encoding='utf-8-sig').split('dust=noise')[0])
N=2048
bands=128
surfaces={}
def write(name,c):
 if name not in surfaces:surfaces[name]=np.empty((N,N,4),dtype='u1')
 surfaces[name][start:start+bands]=np.clip(c*255,0,255).astype('uint8')
src=Path('Brocade.py').read_text(encoding='utf-8-sig')
src=src[src.index('def sat'):]
src=src.replace('np.ones((N,N,3))','np.ones((*x.shape,3),dtype="f")').replace('dust=noise(512)','dust=noise(512)+.24*noise(1440)')
src=src.replace('stitch=np.exp(-48','stitch=np.exp(-28').replace('x*1200','x*2400').replace('y*1200','y*2400')
for start in range(0,N,bands):
 rng=np.random.default_rng(98976)
 y,x=np.mgrid[start:start+bands,:N].astype('f')/N
 exec(src)
for label,pixels in surfaces.items():
 Image.fromarray(pixels).save(P/(label+'.png'),compress_level=2)
 print(label,pixels.shape,flush=True)
