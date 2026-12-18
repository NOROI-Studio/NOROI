# Arquitetura de Kurohana

A cena Bootstrap contém NoroiGame e a referência a ChapterData. Start monta a aldeia em tempo de execução. A interface uGUI fica em UI/Shell.cs. Village e StageView desenham os dados do mundo. Shapes compartilha materiais. Soundscape sintetiza áudio.

O host avança Motor a 40 Hz. CharacterController resolve movimento. Battle processa energia, dano e ataques. Kurohana resolve alcance e itens por máscaras de bits. World determina as transições. Os clientes enviam InputFrame e recebem Snapshot a 20 Hz. Session associa cada socket a uma vaga. Link usa TCP com tamanho em quatro bytes little endian e JSON UTF-8 limitado a 32 KiB. Somente a thread principal altera a simulação.

O perfil local guarda aparência, itens, lanternas, assoalhos, XP e escolhas. ISave permite substituir LocalSave. O anfitrião mantém o estado compartilhado da investigação. A purificação é registrada também no perfil dos clientes. O protocolo é para redes confiáveis e ainda carece de autenticação, proteção de sessão, interpolação e compensação de latência.
