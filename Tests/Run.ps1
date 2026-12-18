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
$b.Player($a,$f,1.1,$false)
Assert-Noroi ($a.hp -eq 0) 'Execução'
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
Assert-Noroi ($w2.stage -eq 'Purificada' -and $w2.items -eq 63) 'Retomada da purificação'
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
Assert-Noroi ($a.call -eq 0 -and $a.execution -eq 0) 'Sem Desafio do Nome durante o combate'


