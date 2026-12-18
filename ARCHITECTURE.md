# Arquitetura de Kurohana

A cena Bootstrap contém NoroiGame e a referência a ChapterData. Start monta a aldeia em tempo de execução. A interface uGUI fica em UI/Shell.cs. Village e StageView desenham os dados do mundo. Shapes compartilha materiais. Soundscape sintetiza áudio.

O host avança Motor a 40 Hz. CharacterController resolve movimento. Battle processa energia, dano e ataques. Kurohana resolve alcance e itens por máscaras de bits. World determina as transições. Os clientes enviam InputFrame e recebem Snapshot a 20 Hz. Session associa cada socket a uma vaga. Link usa TCP com tamanho em quatro bytes little endian e JSON UTF-8 limitado a 32 KiB. Somente a thread principal altera a simulação.

O perfil local guarda aparência, itens, lanternas, assoalhos, XP e escolhas. ISave permite substituir LocalSave. O anfitrião mantém o estado compartilhado da investigação. A purificação é registrada também no perfil dos clientes. O protocolo é para redes confiáveis e ainda carece de autenticação, proteção de sessão, interpolação e compensação de latência.

## Arte e câmera da revisão visual

O gerador Village cria o terreno Land, os grupos de folhagem Grove e os módulos Architecture. Joinery combina faces em submalhas por material. O arquivo Tools/Surfaces.py recria os campos periódicos de albedo, suavidade no canal alfa e normais tangentes. O importador SurfaceImport prepara as texturas. Os materiais ficam em Resources para impedir descarte durante a build.

Figure, CostumeMesh e as demais partes de Figure montam a hierarquia de ossos e os SkinnedMeshRenderer com dois níveis de detalhe. As poses partem do deslocamento e dos estados recebidos do anfitrião. As colisões continuam no Motor e os efeitos ficam em StageView, Aura e Spirits. O espelho usa um shader de aparição orientado pelo ponto de vista.

OrbitRig faz a composição sobre o ombro. VisualQuality instancia uma cópia do pipeline e um Volume local à execução, evitando editar os assets globais em runtime. A camada uGUI é composta por Shell, PortadorHud, InkMark e RelicBag.

A compilação de revisão usa o símbolo NOROI_REVIEW e o teste VisualTour. Ele aciona a mesma simulação, reposiciona o jogador entre pontos de interesse, usa um perfil de teste e registra imagens do framebuffer. Está excluído da distribuição Windows. Os testes de TCP rodam no Editor antes da build de revisão.
