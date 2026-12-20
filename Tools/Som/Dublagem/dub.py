import subprocess,json,numpy as np
from pathlib import Path
from scipy.io import wavfile
from scipy import signal
lines={"hero0":"Selo da vida!","hero1":"Virem cinzas!","hero2":"Calo seus feitiços!","heroform":"Agora!","heroend":"Acabou.","death":"Eu... falhei.","start":"Esses fios... vão até o santuário.","c0":"Nem mais um passo.","c1":"Ouvi seus passos.","c2":"Fique comigo.","c3":"Não adianta correr!","rise":"Ainda estou aqui.","duel":"Vou costurar o seu destino.","end1":"Eu bordava garças nas mangas dela.","end2":"Agora eu ouço a voz da minha filha.","end3":"Enfim... eu posso voltar pra casa.","npc10":"Quando ela chamar seu nome, pare. Até o último sussurro.","npc11":"A agulha tá na primeira casa à esquerda. Cuidado com o piso.","npc12":"Levaram a carta para a casa do prefeito, perto do santuário.","call":"Pare. Não se mova.","heal":"Preciso de forças.","rescue":"Obrigada.","formb":"Os selos se abrem!","rescue2":"Você me salvou!","b1":"Ardam!","b2":"O véu se rompe!","b0":"Pela vida!","rage":"A vila pertence a mim!"}
output=Path('../../../NOROI/Assets/_NOROI/Resources/AudioVale')
for voice in ('helena','faber'):
 batch=[]
 for name,line in lines.items():
  male=name.startswith(('hero','death','start','heal','npc11','formb','b0','b1','b2','rescue2'))
  if male!=(voice=='faber'):continue
  batch.append(json.dumps(dict(text=line,output_file=name+'.wav'),ensure_ascii=False))
 import wave
 from piper_tts import PiperVoice
 v=PiperVoice.load(voice+'.onnx')
 for item in batch:
  req=json.loads(item)
  with wave.open(req['output_file'],'wb') as file:v.synthesize_wav(req['text'],file)
for name in lines:
 sr,x=wavfile.read(name+'.wav');x=x.astype(float);x/=max(abs(x))
 idx=np.where(abs(x)>.009)[0];x=x[max(0,idx[0]-800):idx[-1]+1300]
 dark=name.startswith(('c','rise','duel','rage','end'))
 ratio={'npc10':.88,'npc12':1.075,'npc11':.915,'hero1':.96,'rescue2':.915}.get(name,.95 if dark else 1.)
 F=32000;ratio=max(ratio,len(x)/sr/3.01 if name.startswith('end') else 0)
 x=signal.resample(x,int(len(x)/sr*F/ratio))
 x=signal.sosfilt(signal.butter(2,76,'highpass',fs=F,output='sos'),x)
 x=np.tanh(1.55*x)
 if dark:
  y=np.zeros(len(x)+int(.52*F))
  for d,g,p in [(0,1,1),(.053,.19,.89),(.17,.13,1.01),(.32,.065,1)]:
   z=signal.resample(x,int(len(x)/p))[:len(y)-int(d*F)];i=int(d*F);y[i:i+len(z)]+=z*g
  x=y
 x=x/max(abs(x))*.8;x[-300:]*=np.linspace(1,0,300);x[:150]*=np.linspace(0,1,150)
 wavfile.write(output/(name+'.wav'),F,(x*32767).astype('<i2'))
 print(name,round(len(x)/F,2))
