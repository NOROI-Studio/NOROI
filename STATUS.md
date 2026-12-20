# NOROI-Solo • Capítulo I • Seda

Abra NOROI no Unity 6000.7.1f1 e execute Assets/_NOROI/Scenes/Bootstrap.unity. Veja os comandos e créditos em [LEIA-ME-Seda.txt](LEIA-ME-Seda.txt). A campanha é local nesta versão.

- A compilação de Windows x64 terminou sem erros nem avisos. O executável extraído abriu e respondeu.
- Os testes de lógica passaram em 106 verificações. No Editor foram conferidos o combate, a máscara e a forma humana. As capturas em Capturas/Seda foram feitas no Editor.
- Ainda faltam medições de desempenho em dispositivos móveis e testes com jogadores. Os resultados de rede e desempenho abaixo pertencem à revisão anterior.

# NOROI • Revisão visual de Kurohana

Unity 6000.7.1f1, URP 17.7.0, Input System, uGUI. Branch feature/visual-overhaul. A referência anterior é o commit 39d5585. A cena continua em NOROI/Assets/_NOROI/Scenes/Bootstrap.unity. O jogo é construído em tempo de execução.

## Evidência

- Testes PowerShell passaram nas 17 verificações de lógica e TCP. O Editor executou NetworkChecks com sockets locais de anfitrião e cliente e confirmou avatar, comando, item coletado, início de luta e dano. Não houve teste com dois jogadores em máquinas diferentes.
- O executável instrumentado da Unity gerou as 12 imagens em Capturas/Kurohana. Capturas/Antes.png é a versão anterior fornecida pelos fundadores. O teste usa um arquivo de gravação exclusivo e só existe na compilação de revisão. Arquivos de log não são versionados.
- O percurso automatizado mostrou menu, criação, HUD, caminhada de Z −2 até 1,61, entrada em Investigação, Desafio do Nome, costura, três Fragmentos, batalha com transformação, aprisionamento e dano, derrota de Fusuma e dos dois Ecos, três Lembranças, despedida, aldeia purificada e inventário. Restaram 84,4 PV ao entrar em Descanso. A leitura em disco retornou 300 XP e máscara 63. O teste reposicionou o personagem entre pontos de interesse e injetou comandos na simulação. Não validou manualmente todas as rotas, colisões nem escolhas de menu.
- A primeira medição na entrada deu 19,2 FPS. Depois dos ajustes, 21,6 FPS e 46,23 ms por quadro em janela de três segundos, 1.230 chamadas de desenho e 296 MiB de memória usada informados pelo ProfilerRecorder no fim da amostra. Resolução de saída 1920 × 1080, Médio, escala interna de 84%, Intel UHD Graphics 620 e Core i7-8650U. Não é um teste de toda a fase. A meta de 60 FPS segue pendente.

## Próximas verificações

Testar dois clientes reais, queda e reconexão, movimentação e câmera dentro de cada casa e tempo de quadro em combate. A IA continua seguindo o alvo por vetor, sem NavMesh. Medir os custos dos materiais das casas, geometria dos cedros e sobreposição de transparências antes de ampliar o mapa.

Modelagem e movimento são procedurais, com poses por ossos e duas malhas por rig. Falta polimento anatômico, IK de pés e animação com clipes. O áudio é sintético, com alerta sonoro e nome escrito em vez de voz personalizada. A névoa é uma aproximação animada. O espelho mostra uma aparição por shader. Não há reflexão planar do mundo, bake de GI, simulação física de roupas ou as nove evoluções completas. As demais fases não fazem parte desta revisão.
