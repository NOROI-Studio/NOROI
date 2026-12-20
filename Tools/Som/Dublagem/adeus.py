from pathlib import Path
s=Path('viuva.py').read_text(encoding='utf-8-sig').splitlines()
s[4]='lines={"c8":"Que o fogo te encontre!","c9":"Saiam de perto!","captive":"Estes fios... são meus.","little":"Mamãe! Eu sabia que você ia voltar.","rest":"Vem, minha filha. Vamos pra casa."}'
exec('\n'.join(s).replace("'npc12':1.075","'little':1.19,'npc12':1.075"))
