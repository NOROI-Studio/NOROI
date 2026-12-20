$ErrorActionPreference='Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$code=(Get-ChildItem NOROI/Assets/_NOROI/Scripts/Core/State.cs,NOROI/Assets/_NOROI/Scripts/Core/Kurohana.cs,NOROI/Assets/_NOROI/Scripts/Combat/*.cs,NOROI/Assets/_NOROI/Scripts/Networking/Link.cs | ForEach-Object {"namespace Compilation {"+(Get-Content $_ -Raw)+"}"}) -join "`n"
Add-Type -TypeDefinition $code
function Assert-Noroi($ok,$title){if(!$ok){throw $title}; Write-Output "OK $title"}
$w=[Compilation.Noroi.World]::new()
$a=[Compilation.Noroi.Actor]::new()
$w.party[0]=$a
$b=[Compilation.Noroi.Battle]::new($w)
$f=[Compilation.Noroi.InputFrame]::new()
function Use-Point([int]$i){
$a.x=[Compilation.Noroi.Kurohana]::X[$i]
$a.z=[Compilation.Noroi.Kurohana]::Z[$i]
[Compilation.Noroi.Kurohana]::Use($w,$a)
}
Use-Point 7
Assert-Noroi ($w.stage -eq 'Investigacao') 'Véu'
$a.call=2.45
$a.Challenge(.4,$true)
$a.Challenge(2.1,$false)
Assert-Noroi (!$a.execution) 'Tolerância e imobilidade'
$a.call=1
$b.Player($a,$f,.05,$true)
$b.Enemies(1.1)
Assert-Noroi ($a.hp -eq 71 -and $a.root -gt 0) 'Punição sem execução'
$a.ClearHex()
$a.hp=100
0..2 | ForEach-Object {Use-Point $_}
Use-Point 6
Assert-Noroi ($w.enemies.Length -eq 3 -and $w.enemies[0].hp -eq 260) 'Fusuma enfraquecida e dois Ecos'
$a.x=0;$a.z=41
1..40 | ForEach-Object {$b.Enemies(.05)}
Assert-Noroi ($a.hp -lt 100) 'Ataque de Fusuma'
foreach($e in $w.enemies){
$a.x=$e.x;$a.z=$e.z-1
$f.heavy=$true
1..15 | ForEach-Object {$b.Player($a,$f,1.5,$false)}
}
$w.Resolve(.1);$w.Resolve(3)
Assert-Noroi ($w.stage -eq 'Descanso') 'Vitória por ataques'
3..5 | ForEach-Object {Use-Point $_}
$w.Resolve(.1)
Assert-Noroi ($w.stage -eq 'Descanso') 'Três lembranças não encerram o capítulo'
$w.Resolve(17)
Assert-Noroi ($w.Pursuit) 'Fusuma voltou a perseguir'
$w.enemies[0].hp=0
$w.Resolve(.1)
Assert-Noroi (!$w.Pursuit) 'Breve repouso após a derrota'
$w.Resolve(19.9)
Assert-Noroi ($w.Bound -and $w.enemies[0].x -eq 0 -and $w.enemies[0].z -eq 30) "Amarrada no centro"
$w.Resolve(.2)
Assert-Noroi ($w.Pursuit) 'Nova perseguição em vinte segundos'
16..18 | ForEach-Object {Use-Point $_}
$w.Resolve(.1)
Assert-Noroi ($w.Pursuit -and $w.Complete) "Sexta lembrança mantém o combate"
$w.enemies[0].hp=0;$w.Resolve(.025)
$p=$a.profile
$p.Record($w);$p.Record($w);$p.Spend(1);$p.Spend(2)
Assert-Noroi ($p.xp -eq 300 -and $p.choices[0] -eq 2) 'Purificação e recompensa única'
$p.choices[1]=3
Assert-Noroi ($p.Path(2,0) -eq 2) 'Desempate por recência'
$l=[Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback,0)
$l.Start()
try{
$c=[Net.Sockets.TcpClient]::new('127.0.0.1',$l.LocalEndpoint.Port)
$client=[Compilation.Noroi.Link]::new($c)
$hostLink=[Compilation.Noroi.Link]::new($l.AcceptTcpClient())
foreach($pair in @(@($client,$hostLink),@($hostLink,$client))){
$pair[0].Send('Kurohana • 火')
$msg=''
for($i=0;$i -lt 100 -and !$pair[1].Take([ref]$msg);$i++){Start-Sleep -Milliseconds 10}
Assert-Noroi ($msg -eq 'Kurohana • 火') 'TCP local UTF-8'
}
}finally{$l.Stop();$client.Dispose();$hostLink.Dispose()}
$w2=[Compilation.Noroi.World]::new()
$w2.Restore($p)
Assert-Noroi ($w2.stage -eq 'Purificada' -and $w2.items -eq 511) 'Retomada da purificação'
$w=[Compilation.Noroi.World]::new()
$a=[Compilation.Noroi.Actor]::new()
$ally=[Compilation.Noroi.Actor]::new()
$ally.id=1
$ally.hp=0
$w.party[0]=$a
$w.party[1]=$ally
[Compilation.Noroi.Kurohana]::Use($w,$a)
Assert-Noroi ($ally.hp -eq 50) 'Reviver aliado'
Assert-Noroi ([Compilation.Noroi.Kurohana]::Flame($w,$a) -eq 8) 'Chamas próximas'
Use-Point 7
Use-Point 6
Assert-Noroi ($w.enemies[0].hp -eq 555) 'Confronto em dupla sem Fragmentos'
$b=[Compilation.Noroi.Battle]::new($w)
$a.roll=.2
$b.Damage($a,30,$true)
Assert-Noroi ($a.hp -eq 100 -and $a.root -eq 0) 'Esquiva'
$a.roll=0;$a.guard=1
$b.Damage($a,30,$true)
Assert-Noroi ($a.hp -gt 90 -and $a.hp -lt 100 -and $a.energy -eq 90) 'Defesa'
$a.call=1
$b.Player($a,[Compilation.Noroi.InputFrame]::new(),.1,$true)
Assert-Noroi ($a.call -eq 0 -and $a.execution -gt 0) 'Desafio do Nome continua no combate'



$w=[Compilation.Noroi.World]::new()
$a=[Compilation.Noroi.Actor]::new()
$w.party[0]=$a
$b=[Compilation.Noroi.Battle]::new($w)
Use-Point 7
1..215 | ForEach-Object {$b.Enemies(.05)}
Assert-Noroi (($w.trapped -band 4096) -and $w.enemies[0].x -lt -4) 'Patrulha e captura de Hana'
Use-Point 12
Assert-Noroi ($w.trapped -eq 0 -and $a.herbs -eq 3) 'Resgate de morador'
$a.hp=45
Use-Point 13
Use-Point 13
Assert-Noroi ($a.hp -eq 80 -and $a.herbs -eq 4) 'Altar de uso único'
$e=$w.enemies[0];$a.x=$e.x;$a.z=$e.z-6
$start=$e.z
1..18 | ForEach-Object {$b.Enemies(.05)}
Assert-Noroi ($w.alerted -and $e.z -lt $start -and $e.wind -gt 0) 'Perseguição e aviso de ataque'
$a.x+=5
1..22 | ForEach-Object {$b.Enemies(.05)}
Assert-Noroi ($a.hp -eq 80) 'Sair da área evita dano'
$a.x=$e.x;$a.z=$e.z-1
1..60 | ForEach-Object {$b.Enemies(.05)}
Assert-Noroi ($a.hp -lt 80) 'Ataque em campo aberto'
$f=[Compilation.Noroi.InputFrame]::new(); $f.heavy=$true
$origin=$a.z
1..5 | ForEach-Object {$b.Player($a,$f,1.5,$false)}
$b.Enemies(.025)
Assert-Noroi ($w.stage -eq 'Confronto' -and $w.enemies.Length -eq 3 -and $a.z -eq $origin) 'Romper o véu sem teleporte'
$w.Wake()
Assert-Noroi ($w.enemies.Length -eq 1 -and !$w.alerted -and !$w.trapped) 'Nova caçada'

# Keep the target alive until the third hit even with critical strikes.
$w.enemies[0].hp=200
$a.hp=53;$a.x=0;$a.z=29;$a.yaw=0;$a.energy=100;$a.combo=0;$a.chain=0;$a.swing=0
$f=[Compilation.Noroi.InputFrame]::new();$f.attack=$true
1..3 | ForEach-Object {
  $b.Player($a,$f,.32,$false);$b.Player($a,[Compilation.Noroi.InputFrame]::new(),.2,$false)
  Assert-Noroi ($a.motion -eq $_) "Sequência $_"
}
Assert-Noroi ($a.chain -eq 0 -and $a.hp -eq 65 -and $a.pulse -gt 0) 'Flor de jade ao terceiro acerto'
$f.attack=$false;$f.block=$true
$b.Player($a,$f,1.5,$false)
$b.Damage($a,30,$true)
Assert-Noroi ($a.hp -eq 65 -and $a.root -eq 0 -and $a.parry -eq 0) 'Defesa perfeita'
$f.block=$false;$f.potion=$true
$b.Player($a,$f,.5,$false)
Assert-Noroi ($a.hp -eq 100 -and $a.heal -gt 0) 'Efeito da erva'
$f.potion=$false;$f.attack=$true;$a.z=0
$b.Player($a,$f,1.5,$false)
Assert-Noroi ($a.chain -eq 0) 'Golpe no vazio não carrega passiva'

$w.StartFight()
$w.enemies[0].hp=0
$w.Resolve(.025)
Assert-Noroi ($w.timer -gt 5 -and $w.stage -eq 'Confronto') 'Ecos mantêm o duelo ativo'
$w.Resolve(19.9)
Assert-Noroi ($w.Bound -and $w.enemies[0].x -eq 0 -and $w.enemies[0].z -eq 30) "Amarrada no centro"
$w.Resolve(.2)
Assert-Noroi ($w.enemies[0].hp -gt 0 -and $w.enemies[0].hp -eq $w.enemies[0].max) 'Retorno durante combate com Ecos'
foreach($role in 1,2){
 $a.profile.role=$role
 $a.z=29;$a.x=0;$a.chain=2;$a.combo=2;$a.window=1.28;$a.energy=100;$a.swing=0
 $e=$w.enemies[0];$e.hp=200;$e.wind=.7
 $b.Player($a,$f,.025,$false);$b.Player($a,[Compilation.Noroi.InputFrame]::new(),.21,$false)
 if($role -eq 1){Assert-Noroi ($e.hp -le 156 -and $a.pulse -gt 0) 'Corte carmesim'}
 else{Assert-Noroi ($e.wind -eq 0 -and $e.wait -eq 2) 'Nó da lua'}
}
$a=[Compilation.Noroi.Actor]::new()
$f=[Compilation.Noroi.InputFrame]::new()
$f.yaw=70;$a.yaw=-90;$f.attack=$true
$a.Face($f)
Assert-Noroi ($a.yaw -eq 70) 'Parado acompanha a câmera'
$f.heavy=$true;$f.x=1;$f.yaw=0
$a.Face($f)
Assert-Noroi ($a.yaw -eq 0) 'Deslocamento lateral preserva a mira'
$f.x=0;$f.z=-1;$a.Face($f)
Assert-Noroi ($a.yaw -eq 0) 'Recuo preserva a mira'
$f.skill=$true;$f.x=-1;$f.z=1;$a.Face($f)
Assert-Noroi ($a.yaw -eq 0) 'Conjuração acompanha a câmera'
$a.swing=.23;$f.yaw=42;$a.Face($f)
Assert-Noroi ($a.yaw -eq 42) 'Orientação acompanha a câmera durante o golpe'
$f.locked=$true;$a.Face($f)
Assert-Noroi ($a.yaw -eq 42) 'Trava acompanha o alvo'
$w=[Compilation.Noroi.World]::new();$a=[Compilation.Noroi.Actor]::new()
$w.party[0]=$a;$b=[Compilation.Noroi.Battle]::new($w);$w.Wake()
$a.z=30;$w.enemies[0].wait=0;$b.Enemies(.05)
Assert-Noroi ($w.casts -eq 1 -and $w.bursts -eq 0) 'Abertura da magia sem impacto adiantado'
$a.profile.role=2;$f=[Compilation.Noroi.InputFrame]::new();$f.skill=$true
$b.Player($a,$f,.025,$false);$b.Player($a,[Compilation.Noroi.InputFrame]::new(),.21,$false);$b.Enemies(.1)
Assert-Noroi ($w.bursts -eq 0 -and $w.enemies[0].wind -eq 0) 'Magia interrompida não explode'
$w.enemies[0].wait=0;$b.Enemies(.05);$b.Enemies(1.5);$b.Enemies(.05)
Assert-Noroi ($w.casts -eq 2 -and $w.bursts -eq 1) 'Um impacto por magia concluída'

$w=[Compilation.Noroi.World]::new()
$a=[Compilation.Noroi.Actor]::new()
$w.party[0]=$a;$b=[Compilation.Noroi.Battle]::new($w);$w.Wake()
$a.z=29;$e=$w.enemies[0];$f=[Compilation.Noroi.InputFrame]::new();$idle=[Compilation.Noroi.InputFrame]::new()
$f.attack=$true;$b.Player($a,$f,.016,$false)
Assert-Noroi ($e.hp -eq 96 -and $a.impact -gt 0) 'Antecipação da lâmina sem dano imediato'
$e.x=12;$b.Player($a,$idle,.14,$false)
Assert-Noroi ($a.hits -eq 0 -and $e.hp -eq 96) 'Inimigo fora do corte no impacto'
$e.x=0;$b.Player($a,$idle,.1,$false)
$f.attack=$false;$f.heavy=$true;$b.Player($a,$f,.016,$false)
Assert-Noroi ($a.queued -eq 4 -and $a.motion -eq 1) 'Comando forte armazenado'
$b.Player($a,$idle,.1,$false)
Assert-Noroi ($a.motion -eq 4 -and $a.impact -gt 0) 'Forte lançado na saída do corte'
$f.heavy=$false;$f.roll=$true;$b.Player($a,$f,.016,$false);$b.Player($a,$idle,.3,$false)
Assert-Noroi ($a.hits -eq 0 -and $e.hp -eq 96) 'Esquiva interrompe preparação do golpe'
$f.roll=$false;$f.skill=$true;$b.Player($a,$f,.07,$false)
1..13 | ForEach-Object {$b.Player($a,$idle,(1/60),$false)}
Assert-Noroi ($e.hp -lt 96 -and $e.hitId -eq 1) 'Magia aplica um único impacto a 60 Hz'
$before=$e.hp
1..32 | ForEach-Object {$b.Player($a,$idle,(1/60),$false)}
Assert-Noroi ($e.hp -eq $before) 'Sem dano duplicado na recuperação'

$w=[Compilation.Noroi.World]::new()
$a=[Compilation.Noroi.Actor]::new()
$w.party[0]=$a;$w.Wake();$a.z=29;$w.items=7
$b=[Compilation.Noroi.Battle]::new($w);$f=[Compilation.Noroi.InputFrame]::new()
$a.nextCall=0;$b.Player($a,$f,.025,$false)
Assert-Noroi ($a.call -gt 2) 'PARE mesmo após todos os fragmentos'
$b.Damage($a,80,$true)
Assert-Noroi ($a.hp -eq 100) 'Imobilidade protege contra ataques'
$a.hp=1;$a.call=1;$b.Player($a,$f,.025,$true);$b.Enemies(.5)
Assert-Noroi ($a.execution -gt 0 -and [math]::Abs($w.enemies[0].z-30.18) -lt .1) 'Investida chega à frente do herói'
$b.Enemies(.24)
Assert-Noroi ($a.hp -eq 1 -and $a.scares -eq 1 -and $a.air -gt 0 -and $a.forceZ -lt -10 -and $a.root -gt 2) 'Arremesso não letal mesmo a 1 PV'
$b.Damage($a,50,$false)
Assert-Noroi ($a.hp -eq 1) 'Proteção após o susto'
$a.ClearHex();$a.hp=100;$w.StartFight()
$e=$w.enemies[0];$e.x=0;$e.z=37;$e.hp=130
foreach($mode in 4..7){
 $a.x=0;$a.z=35;$a.hp=100;$a.ClearHex()
 $e.mode=$mode;$e.radius=2;$e.wind=.02;$e.tx=0;$e.tz=35
 $b.Enemies(.03)
 if($mode -eq 4){Assert-Noroi ($a.drain -gt 0 -and $e.hp -gt 130 -and $a.hp -lt 100) 'Sangria recupera vida'}
 if($mode -eq 5){Assert-Noroi ($a.slow -gt 3) 'Geada causa lentidão'}
 if($mode -eq 6){Assert-Noroi ($a.stun -gt 1) 'Grito causa atordoamento'}
 if($mode -eq 7){Assert-Noroi ($a.velocity -gt 8 -and $a.air -gt .7) 'Ascensão lança no ar'}
}
$a.ClearHex();$a.roll=.2;$e.mode=6;$e.wind=.02;$b.Enemies(.03)
Assert-Noroi ($a.stun -eq 0) 'Esquiva evita atordoamento'
$a.roll=0;$a.guard=1;$a.energy=100;$e.mode=5;$e.wind=.02;$b.Enemies(.03)
Assert-Noroi ($a.slow -eq 0) 'Defesa bloqueia geada'
foreach($enemy in $w.enemies){$enemy.hp=0}
$w.Resolve(.01);$w.Resolve(2.1);$w.Resolve(18)
$a.nextCall=0;$b.Player($a,$f,.02,$false)
Assert-Noroi ($w.Pursuit -and $a.call -gt 2 -and $w.enemies[0].hp -eq 110) 'PARE e chefe com vida cheia na busca das lembranças'
$w.items=511;$w.Resolve(.025)
Assert-Noroi ($w.Haunting) "A ordem continua após a sexta lembrança"
$w.enemies[0].hp=0;$w.Resolve(.025)
Assert-Noroi ($w.stage -eq 'Purificada' -and $a.call -eq 0 -and !$w.Haunting) 'Última derrota encerra as ordens'

$w.Wake();$w.StartFight();$a.ClearHex();$a.x=0;$a.z=30;$a.hp=100;$a.guard=0
$e=$w.enemies[0];$e.wait=0
$b.Enemies(.05)
Assert-Noroi ($e.mode -eq 8 -and $e.wind -gt 0) "Conjuração de fogo a distância"
$b.Enemies(.7)
Assert-Noroi ($e.fire -gt 0 -and $a.hp -eq 100) "Bola de fogo em voo sem dano antecipado"
$a.x=6;$b.Enemies(1.3)
Assert-Noroi ($a.hp -eq 100) "Fogo desviado"
$e.hp=$e.max*.51;$b.Enemies(.05)
Assert-Noroi ($e.roar -gt 0 -and $e.fury -gt 0) "Grito de fúria"
$b.Enemies(1.2);$e.wait=1;$b.Enemies(.1)
Assert-Noroi ($e.running) "Corrida de perseguição"
$e.hp=$e.max*.2;$e.wait=0;$b.Enemies(.1);$b.Enemies(1.3);$life=$e.hp;$b.Enemies(.25)
Assert-Noroi ($e.hp -gt $life -and $e.fled) "Recuo com regeneração"
$e.flash=.2;$b.Enemies(.03)
Assert-Noroi ($e.regenerating -eq 0) "Dano interrompe regeneração"
$ally=[Compilation.Noroi.Actor]::new();$w.party[1]=$ally
$ally.x=1;$ally.z=33;$a.z=33;$a.x=-1;$e.x=0;$e.z=33;$e.wait=0
$b.Enemies(.02);$b.Enemies(1.3)
Assert-Noroi ($e.mode -eq 9 -and $ally.forceX -gt 0 -and $a.forceX -lt 0) "Repulsão em grupo"
$w.items=7;foreach($enemy in $w.enemies){$enemy.hp=0}
$w.Resolve(.02);$w.items=511;$w.Resolve(12)
Assert-Noroi ($w.Bound) "Última lembrança durante aprisionamento"
$w.Resolve(8)
Assert-Noroi ($w.Pursuit -and $w.enemies[0].hp -gt 0) "Duelo final obrigatório"

$checkpoint=[Compilation.Noroi.Profile]::new()
$checkpoint.items=511
$resumed=[Compilation.Noroi.World]::new()
$resumed.Restore($checkpoint)
Assert-Noroi ($resumed.Pursuit -and $resumed.Complete) "Retomar a luta final"

$w=[Compilation.Noroi.World]::new()
$w.Wake();$w.stage='Descanso'
$a=[Compilation.Noroi.Actor]::new();$a.hp=100;$a.z=27;$w.party[0]=$a
$b=[Compilation.Noroi.Battle]::new($w)
$e=$w.enemies[0];$e.cycle=2;$e.wait=0
$b.Enemies(.02)
Assert-Noroi ($e.mode -eq 10 -and $e.needles -eq 3 -and $a.hp -eq 100) 'Aviso das três agulhas'
$a.x=3;$b.Enemies(1.2)
Assert-Noroi ($e.strikeX -eq 0 -and $e.tx -eq 3 -and $a.hp -eq 100) 'Esquiva antes da segunda marca'
$b.Enemies(.9)
Assert-Noroi ($a.hp -lt 100 -and $e.needles -eq 1) 'Segunda agulha atinge apenas a marca'
$hp=$a.hp;$a.roll=.2;$b.Enemies(.9)
Assert-Noroi ($hp -eq $a.hp -and $e.wind -eq 0 -and $w.bursts -eq 3) 'Esquiva no último impacto'
$a.roll=0;$e.cycle=4;$e.wait=0;$b.Enemies(.03)
Assert-Noroi ($e.mode -eq 11 -and $e.wind -gt 1.5) 'Preparação do Passo do luto'
$a.x=-3;$b.Enemies(.85)
Assert-Noroi ([Math]::Abs($e.x-3) -gt 1 -and $a.hp -eq $hp -and $e.tx -eq 3) 'Flanqueia sem causar dano antecipado'
$b.Enemies(.8)
Assert-Noroi ($hp -eq $a.hp -and $e.wind -eq 0) 'Passo do luto não segue a esquiva'

foreach($role in 0..2){
 $w=[Compilation.Noroi.World]::new()
 $a=[Compilation.Noroi.Actor]::new();$a.profile.role=$role;$w.party[0]=$a
 $w.Wake();$w.StartFight();$a.x=1;$a.z=38
 $w.enemies[2].z=60
 $b=[Compilation.Noroi.Battle]::new($w);$f=[Compilation.Noroi.InputFrame]::new()
 $f.skill=$true;$b.Player($a,$f,.01,$false);$f.Clear()
 Assert-Noroi ($w.wounds -eq 0 -and $a.invocations -eq 0) "Sem impacto durante a preparação $role"
 $b.Player($a,$f,.21,$false)
 Assert-Noroi ($a.invocations -eq 1 -and $a.castMask -eq 3 -and $w.wounds -eq 1) "Habilidade nos dois alvos ao alcance $role"
 $a.z=33;$w.enemies[0].z=39
 Assert-Noroi ($a.castZ -eq 38 -and $a.castTargets[1] -eq 42) "Marcas fixas no ponto de impacto $role"
}
$a.roll=.2;$b.Damage($a,10,$false)
Assert-Noroi ($a.wounds -eq 0) "Esquiva não dispara som de dano"
$a.roll=0;$b.Damage($a,10,$false);$b.Damage($a,10,$false)
Assert-Noroi ($a.wounds -eq 2) "Dano consecutivo com pulsos independentes"

$w=[Compilation.Noroi.World]::new()
$w.Wake();$w.stage='Descanso'
$a=[Compilation.Noroi.Actor]::new();$w.party[0]=$a;$a.z=23
$b=[Compilation.Noroi.Battle]::new($w);$e=$w.enemies[0];$e.wait=0;$e.cycle=1
$b.Enemies(.01)
Assert-Noroi ($e.mode -eq 12 -and $e.wind -gt 1) "Cortejo avisa antes de lançar"
$b.Enemies(1.33)
Assert-Noroi ($e.fire -gt .6 -and $a.hp -eq 100) "Corpo em voo sem dano antecipado"
$a.x=4;$b.Enemies(2)
Assert-Noroi ($a.hp -eq 100 -and $w.bursts -eq 1) "Corpo pode ser desviado"
$e.wait=0;$e.cycle=6;$a.x=0;$b.Enemies(.02);$b.Enemies(1.34);$b.Enemies(2)
Assert-Noroi ($a.hp -lt 100 -and $a.velocity -gt 0 -and $a.slow -gt 0) "Impacto do corpo e lentidão"
