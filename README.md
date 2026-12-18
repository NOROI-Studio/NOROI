# NOROI • O Vale das Lembranças

Abra a pasta NOROI no Unity 6000.7.1f1. Em NOROI → Setup Project, a ferramenta cria a cena inicial se faltar e a coloca primeiro na lista de build. Abra Assets/_NOROI/Scenes/Bootstrap.unity e pressione Play. A aldeia é construída ao iniciar. Para gerar o jogo, use NOROI → Build Windows. O destino é NOROI/Builds/Windows/NOROI.exe.

## Primeiro percurso

1. Em Personagem, escolha aparência e classe. Salve e clique em Jogar.
2. Ande até o primeiro portão. Use E para atravessar o Véu. O caminho principal segue em frente.
3. Entre na primeira casa à esquerda, na segunda à direita e na terceira à esquerda. A Chama revela os objetos próximos. Ao ler PARE, solte as teclas de movimento. A câmera pode girar.
4. Use E no portão da arena, mesmo sem todos os Fragmentos. Encare os alvos, elimine os Ecos e saia dos círculos vermelhos antes do golpe.
5. Volte à primeira casa à direita, às flores à esquerda do poço e à direita do portão da arena. Pegue as três Lembranças e abra a bolsa para investir o ponto.
6. Os dados ficam em Application.persistentDataPath/kurohana-v1.json. Existe um perfil local por usuário do Windows. Testes no mesmo usuário podem compartilhar esse arquivo.

## Controles

WASD move, mouse gira, Shift corre, Espaço esquiva e E interage ou reanima. Segure o botão esquerdo para atacar, direito para defender. F golpe pesado, Q técnica, R transformação, H erva, Tab inventário e Esc menu. Em rede a simulação continua com o menu aberto.

## Teste cooperativo

Em duas máquinas da mesma rede privada, use a mesma versão. No primeiro PC escolha Criar sessão. No segundo escolha Entrar em sessão e informe o IPv4 local do primeiro. Na mesma máquina use 127.0.0.1 com o Editor e o executável. Se o Windows bloquear a conexão, permita o jogo apenas na rede privada. A porta é TCP 27470. O anfitrião precisa permanecer no jogo. Verifique o nome do aliado no HUD e confirme em ambas as telas a coleta de um item e a perda de vida. Use apenas rede confiável ou VPN pessoal. Não há Relay ou descoberta automática.

## Desenvolvimento

Execute Tests/Run.ps1 em PowerShell 7. Para testar a sessão com o serializador da Unity, execute Noroi.NetworkChecks.Run no Editor sem partida ativa. Consulte STATUS.md antes de assumir que uma funcionalidade foi validada.

## Edição visual de Kurohana

A roda do mouse aproxima ou afasta a câmera. O botão do meio alterna a mira no inimigo mais próximo em combate. As teclas [ e ] alteram o campo de visão. No menu Configurações é possível reduzir os clarões e desativar o tremor. O jogo não aplica desfoque de movimento.

| Perfil | Escala interna | Distância das sombras | Resolução da sombra principal | Suavização |
|---|---:|---:|---:|---|
| Baixo | 67% | 11 m | 512 | FXAA |
| Médio | 84% | 20 m | 1024 | FXAA |
| Alto | 100% | 36 m | 2048 | SMAA |
| Ultra | 110% | 54 m | 4096 | SMAA |

Baixo reduz a folhagem secundária e o brilho. A distância dos LODs e a densidade da bruma variam por perfil. Em computadores com vídeo integrado, comece em 1280 × 720 no Baixo. Para compartilhar o jogo, copie a pasta Windows inteira, inclusive NOROI_Data, UnityPlayer.dll e os avisos de licença das fontes.
