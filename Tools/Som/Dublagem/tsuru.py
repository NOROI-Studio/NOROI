from pathlib import Path
import sys
sys.path[:0]=['deps','../../Hero/deps']
s=Path('viuva.py').read_text(encoding='utf-8-sig').splitlines()
s[4]='lines={"npc10":"Três estalos. Fique imóvel até passar o ruído."}'
exec('\n'.join(s))
