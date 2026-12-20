Add-Type -AssemblyName System.Speech
$lines='{"hero0":"Que este selo nos proteja!","hero1":"Queime!","hero2":"Silêncio!","heroform":"Agora!","heroend":"Acabou.","death":"Ainda... não.","start":"Os fios levam ao santuário.","c0":"Não se mexa.","c1":"Ouvi seus passos.","c2":"Fique comigo.","c3":"Onde você vai?","rise":"Ainda estou aqui.","duel":"Vou costurar o seu destino.","end1":"Eu bordava garças nas mangas dela. Era assim que ela me achava na multidão.","end2":"Seis lembranças. Enfim reconheço a voz da minha filha.","end3":"Já posso voltar para casa.","npc10":"Quando ela chamar seu nome, pare. Até o último sussurro.","npc11":"Procure a agulha na primeira casa à esquerda. Cuidado com o piso.","npc12":"Levaram a carta para a casa do prefeito, perto do santuário.","call":"Pare. Não se mova.","heal":"Preciso de forças.","rescue":"Obrigada."}'|ConvertFrom-Json
foreach($entry in $lines.PSObject.Properties){
 $s=New-Object System.Speech.Synthesis.SpeechSynthesizer
 $id=$entry.Name
 $male=$id -match '^hero|^death|^start|^heal|^npc11'
 if($male){$s.SelectVoice("Microsoft Daniel");$s.Rate=1}else{$s.SelectVoice("Microsoft Maria");$s.Rate=if($id -match '^end|^npc12'){2}elseif($id -match '^npc10|^call'){-2}else{0}}
 $s.SetOutputToWaveFile("$pwd/$id.wav");$s.Speak($entry.Value);$s.Dispose()
}
