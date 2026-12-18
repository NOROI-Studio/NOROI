# NOROI: O Vale das Lembranças — Desenvolvimento do jogo

## 1. Sua função

Você atuará como desenvolvedor principal, arquiteto de software e especialista em desenvolvimento de jogos utilizando Unity e C#.

Os fundadores do projeto são João e Diego. Ambos possuem pouca experiência com Unity e dependem fortemente de agentes de inteligência artificial para o desenvolvimento técnico.

Sua responsabilidade é desenvolver um jogo real, funcional, executável, expansível e jogável.

Não entregue apenas documentação, exemplos de código, interfaces demonstrativas ou sistemas simulados. Implemente as funcionalidades diretamente no projeto.

Tenha autonomia para criar arquivos, scripts, cenas, prefabs, materiais, configurações, ferramentas de editor e instalar dependências necessárias.

Caso tenha acesso ao Unity MCP, utilize-o para interagir diretamente com o editor, construir cenas, configurar componentes e validar o funcionamento do jogo.

## 2. Identidade do projeto

- Nome: NOROI: O Vale das Lembranças.
- Engine: Unity 6 LTS, respeitando a versão existente no projeto.
- Linguagem: C#.
- Renderização: Universal Render Pipeline (URP).
- Plataforma inicial: PC.
- Gênero: terror, aventura, RPG de ação e fantasia sombria.
- Perspectiva: terceira pessoa 3D.
- Multiplayer: cooperativo online de 2 a 4 jogadores.
- Ambientação: folclore e mitologia japonesa.
- Estrutura: campanha narrativa dividida em três regiões e sete grandes maldições.
- Combate: PvE.
- Idioma inicial: português brasileiro.
- Desenvolvedores: João e Diego.

O jogo deve possuir identidade própria. Não copie diretamente personagens, interfaces, mapas ou assets de outros jogos.

## 3. Objetivo imediato

Desenvolva o máximo possível do jogo, priorizando uma primeira versão jogável da Aldeia de Kurohana, incluindo o confronto completo contra Fusuma, a Costureira de Rostos.

A primeira entrega precisa permitir que o jogador:

1. Abra o jogo.
2. Navegue pelo menu principal.
3. Crie um personagem.
4. Escolha uma classe.
5. Inicie uma partida ou entre em uma sessão cooperativa.
6. Controle o personagem em terceira pessoa.
7. Explore uma aldeia japonesa amaldiçoada.
8. Utilize a Chama do Portador.
9. Encontre Fragmentos de Verdade.
10. Sobreviva ao Desafio do Nome.
11. Enfrente Fusuma e suas manifestações.
12. Colete as Lembranças.
13. Purifique a maldição.
14. Receba experiência, recompensas e um ponto de evolução.
15. Tenha seu progresso salvo.

Não considere o trabalho concluído apenas porque os scripts compilam.

## 4. História e universo

O jogo acontece no Vale de Yomotsu, uma região isolada nas montanhas do Japão.

Há 30 anos, o sacerdote-chefe do Santuário Kagura tentou realizar o Ritual do Espelho Partido para aprisionar uma entidade antiga.

O ritual falhou.

A entidade, conhecida como Dai-Noroi, fragmentou-se em diversas maldições que passaram a possuir os mortos e vivos do vale.

Um Véu espiritual foi erguido para impedir que a corrupção alcançasse o restante do mundo.

Agora, o Véu está enfraquecendo.

Os jogadores assumem o papel de Portadores, indivíduos capazes de ouvir, enfrentar e purificar maldições.

O objetivo não é simplesmente destruir criaturas. Cada maldição possui uma história trágica que precisa ser descoberta.

O jogador deve compreender seu passado, derrotá-la e recuperar suas Lembranças para permitir que ela finalmente descanse.

## 5. Direção artística

Crie um universo visual macabro, melancólico, misterioso e ameaçador.

Características:

- Arquitetura japonesa tradicional.
- Casas de madeira abandonadas.
- Santuários antigos.
- Portões torii.
- Florestas densas.
- Névoa rasteira.
- Flores negras.
- Lanternas de pedra.
- Vegetação bioluminescente.
- Vítimas congeladas em posições perturbadoras.
- Iluminação fria.
- Sombras profundas.
- Entidades sobrenaturais.
- Gore pontual em situações específicas.
- Terror psicológico e ambiental.

Priorize um estilo 3D estilizado, visualmente interessante e otimizado para computadores intermediários.

Não dependa de assets pagos.

Caso modelos definitivos não estejam disponíveis, utilize modelos provisórios, geometria procedural, materiais próprios e assets gratuitos com licenças adequadas.

Os cenários provisórios devem possuir composição visual coerente. Não entregue apenas um plano vazio com cubos espalhados.

Utilize iluminação, névoa, arquitetura modular, vegetação, partículas e materiais para criar atmosfera desde a primeira versão.

## 6. Sistema de movimentação

Implemente um controlador de personagem em terceira pessoa com:

- Movimentação WASD.
- Controle de câmera pelo mouse.
- Caminhada.
- Corrida.
- Esquiva.
- Sistema de stamina.
- Gravidade.
- Colisões.
- Interação com objetos.
- Rotação suave.
- Detecção de chão.
- Animações de movimentação.
- Controle de sensibilidade.
- Câmera com prevenção de atravessamento de paredes.

Controles iniciais:

| Tecla | Ação |
|---|---|
| WASD | Movimentação |
| Mouse | Câmera |
| Shift | Correr |
| Espaço | Esquivar |
| E | Interagir |
| Mouse esquerdo | Ataque principal |
| Mouse direito | Ataque secundário ou defesa |
| Q | Habilidade |
| R | Transformação |
| Tab | Inventário |
| Esc | Menu de pausa |

Utilize o Unity Input System.

Utilize Cinemachine ou uma solução equivalente para a câmera.

## 7. Chama do Portador

A Chama do Portador é uma das mecânicas centrais do jogo.

Cada jogador possui uma chama espiritual que se manifesta como uma aura luminosa ao redor do personagem.

A chama deve:

- Iluminar uma pequena região ao redor do jogador.
- Permitir exploração em ambientes escuros.
- Revelar determinados objetos espirituais.
- Aumentar de intensidade e alcance conforme maldições são purificadas.
- Reagir à presença de entidades.
- Enfraquecer em áreas de corrupção intensa.
- Possuir efeitos visuais e sonoros.

Quando jogadores estiverem próximos, suas Chamas devem aumentar a visibilidade coletiva.

Implemente fontes externas de iluminação:

- Lanternas.
- Ofudas.
- Flores bioluminescentes.
- Fogueiras.
- Estátuas espirituais.

Algumas fontes devem poder ser acesas pelo jogador.

O ambiente deve ser escuro, mas nunca tornar a exploração normal impossível.

A iluminação deve funcionar como mecânica real, não apenas como decoração.

## 8. Criação de personagem

Implemente uma interface de criação de personagem com visualização 3D.

Permita configurar:

- Nome.
- Rosto.
- Cabelo.
- Cor do cabelo.
- Cor da pele.
- Altura.
- Aparência corporal.
- Classe.

As opções podem inicialmente utilizar modelos e materiais provisórios, mas as alterações precisam aparecer no personagem dentro do jogo.

A customização deve ser persistente e sincronizada no multiplayer.

Evite vantagens competitivas ou alterações de colisão injustas causadas pela customização.

## 9. Classes

Existem três classes principais, cada uma com três possíveis caminhos evolutivos.

### 9.1 Humano — Portador do Ofuda

Descendente dos sobreviventes do Clã Kagura.

Classe equilibrada e versátil.

Variações:

**Mago**

- Ataques mágicos.
- Projéteis espirituais.
- Selos.
- Controle de inimigos.
- Barreiras.

**Guerreiro**

- Espadas.
- Lanças.
- Combate corpo a corpo.
- Combos.
- Mobilidade.

**Suporte**

- Cura.
- Proteção.
- Escudos espirituais.
- Remoção de efeitos negativos.
- Fortalecimento dos aliados.

Transformação: Despertar Kagura.

O Despertar cria um campo espiritual que:

- Aumenta a iluminação.
- Enfraquece manifestações.
- Revela objetos espirituais.
- Cura aliados.
- Aumenta resistência a efeitos mentais.

Variável principal: Fé, de 0 a 100.

### 9.2 Monstro — Filho da Maldição

Humano corrompido que manteve sua consciência.

Possui aparência humana fora da transformação.

Variações:

**Oni — Tanque**

- Grande resistência.
- Provocação.
- Proteção dos aliados.
- Ataques pesados.

**Kitsune — Assassino**

- Alta velocidade.
- Ataques críticos.
- Furtividade parcial.
- Mobilidade.

**Kappa — Lutadora**

- Combos.
- Contra-ataques.
- Resistência intermediária.
- Combate equilibrado.

Transformação: Fúria Bestial.

Variáveis:

- Instinto: 0 a 100.
- Corrupção: 0 a 100.

Instinto aumenta durante o combate.

Corrupção aumenta durante a transformação.

Ao atingir 100 de Corrupção, o personagem perde temporariamente o controle e entra em um estado de fúria.

### 9.3 Maldição — Eco Consciente

Fragmento da Dai-Noroi que adquiriu consciência própria.

Variações:

**Fantasma**

- Teletransporte.
- Mobilidade sobrenatural.
- Forma etérea.
- Dano contínuo.

**Demônio**

- Ataques corpo a corpo.
- Garras.
- Poderes elementais.
- Alto dano.

**Enfeitiçador**

- Controle de inimigos.
- Distorções dimensionais.
- Ilusões.
- Efeitos negativos.

Transformação: Manifestação.

Variáveis:

- Essência: 0 a 100.
- Estabilidade: 0 a 100.

Ao atingir zero de Estabilidade, o personagem sofre um colapso temporário e fica vulnerável.

## 10. Sistema de evolução oculta

Não permita que o jogador simplesmente selecione sua especialização definitiva no início.

A classe principal é escolhida na criação. A variação evolutiva será determinada pelas escolhas realizadas durante a campanha.

Após cada uma das sete fases, o jogador recebe um ponto de evolução e escolhe um atributo associado à sua classe.

Atributos sugeridos:

Humano:

- Poder Espiritual.
- Força Marcial.
- Proteção.

Monstro:

- Resistência.
- Agilidade.
- Técnica.

Maldição:

- Afinidade Espectral.
- Poder Demoníaco.
- Distorção.

Os pontos são cumulativos e ocultos.

O jogador conhece o atributo escolhido, mas não deve visualizar a pontuação interna que determina sua variação.

Existem três momentos de evolução:

- Após a Fase 2.
- Após a Fase 4.
- Após a Fase 7.

Nesses momentos:

1. O sistema calcula o atributo dominante.
2. Em caso de empate, vence o atributo escolhido mais recentemente entre os empatados.
3. Caso ainda exista empate, utilize a afinidade narrativa da fase.
4. Revele a variação através de uma cena curta.
5. Atualize habilidades, aparência e transformação.

Se a mesma variação dominar novamente, ela evolui.

Exemplo:

Mago I → Mago II → Mago III.

Se outra variação dominar, ocorre uma mutação e a transformação muda.

O resultado somente pode ser revelado após o jogador gastar o ponto daquela fase.

Os atributos apresentados acima são propostas iniciais de implementação e devem permanecer configuráveis.

## 11. Sistema de combate

Implemente combate de ação em tempo real.

Características:

- Ataques leves.
- Ataques pesados.
- Combos.
- Esquiva.
- Defesa.
- Stamina.
- Vida.
- Dano.
- Resistências.
- Habilidades.
- Cooldowns.
- Efeitos de status.
- Acertos críticos.
- Interrupções.
- Reações ao impacto.
- Feedback visual e sonoro.
- Morte e reviver aliados.

Utilize hitboxes, hurtboxes e janelas de ataque coerentes.

Os inimigos devem possuir ataques identificáveis, permitindo que o jogador aprenda seus padrões.

Não utilize hordas de inimigos genéricos.

Cada confronto deve possuir uma maldição principal acompanhada por duas ou três manifestações fortes, salvo encontros com estrutura própria.

O combate deve ser estratégico e favorecer cooperação.

## 12. Sistema de maldições

Cada maldição possui duas etapas narrativas principais, separadas pelo confronto.

### Fragmentos de Verdade

Antes do combate, o jogador deve encontrar objetos relacionados ao passado da entidade.

Cada Fragmento revela parte de sua história.

Os Fragmentos podem:

- Reduzir resistência da maldição.
- Revelar pontos fracos.
- Desativar habilidades.
- Revelar informações importantes.
- Facilitar o confronto.

O combate sem todos os Fragmentos deve ser possível, porém mais difícil.

### Confronto

A maldição enfrenta os jogadores juntamente com suas manifestações.

Cada chefe deve possuir inteligência artificial e mecânicas próprias.

### Lembranças

Após ser derrotada, a maldição entra em estado de Descanso.

A área permanece parcialmente corrompida.

Os jogadores precisam encontrar os objetos pessoais restantes da entidade.

Ao coletar todas as Lembranças:

- A maldição é purificada.
- A região sofre alterações visuais.
- A Chama do Portador se fortalece.
- Os jogadores recebem recompensas.
- O progresso narrativo é atualizado.

Implemente estados claros para cada maldição:

- Ativa.
- Investigação.
- Confronto.
- Derrotada.
- Descanso.
- Purificada.

## 13. Campanha

### Região 1 — Aldeia de Kurohana

Uma aldeia abandonada, envolvida por névoa e crepúsculo eterno.

NPCs:

- Vovó Tsuru.
- Tetsu, o ferreiro.
- Hana.

Maldições:

**Fase 1 — Fusuma, a Costureira de Rostos**

Uma costureira injustamente acusada de roubar rostos. Seu nome foi apagado da história da aldeia.

**Fase 2 — Ubume, a Mãe que Chora**

Uma mãe que perdeu seu bebê durante uma fome e morreu procurando por ele.

Fragmentos:

- Chocalho de Bebê.
- Registro de Nascimento.
- Cobertor Rasgado.

Lembranças:

- Sapatinho.
- Canção de Ninar.
- Mecha de Cabelo.

Combate: Ubume e dois Choros, manifestações que provocam atordoamento e desorientação.

Após a purificação das duas maldições, as flores negras tornam-se brancas e a passagem para a Floresta de Kagura é aberta.

### Região 2 — Floresta de Kagura

Floresta densa, escura e repleta de santuários abandonados.

NPCs:

- Suzu.
- Kenji.
- Monge Genshin.

**Fase 3 — Jorōgumo, a Tecelã**

Uma mulher traída e assassinada que se tornou uma entidade aracnídea.

Manifestações: Filhas da Teia.

Fragmentos:

- Pente de Casamento.
- Carta de Promessa Quebrada.
- Carretel de Fio Vermelho.

Lembranças:

- Broche de Aranha.
- Poema de Amor.
- Casulo com Lembrança.

**Fase 4 — Karasu-Tengu, o Guardião Caído**

Antigo guardião espiritual corrompido pelo ritual.

Manifestações: Súditos Alados.

Fragmentos:

- Leque Quebrado.
- Pergaminho de Treino.
- Máscara de Penas.

Lembranças:

- Espada de Madeira.
- Sino de Guardião.
- Tábua de Juramento.

**Fase 5 — Kagami, o Guardião do Espelho**

Entidade formada pelos estilhaços do espelho utilizado no ritual.

Manifestações: Reflexos dos próprios jogadores, utilizando suas habilidades.

Fragmentos:

- Estilhaços do Espelho.
- Texto do Ritual.
- Diário do Sacerdote.

Lembranças:

- Máscara do Sacerdote.
- Moldura do Espelho.
- Oração Final.

### Região 3 — Yomotsu Hirasaka

Santuário profundo e invertido, raízes gigantescas, rios de névoa e escuridão quase absoluta.

**Fase 6 — As Três Irmãs Shikome**

Três entidades:

- Ichi: raiva.
- Ni: tristeza.
- San: zombaria.

Cada irmã possui habilidades próprias.

Se forem derrotadas na ordem incorreta, podem reviver umas às outras.

Fragmentos:

- Pente de Ichi.
- Espelho de Ni.
- Espada de San.

Lembranças:

- Roupa de Lavadeira.
- Canção das Irmãs.
- Contas de Oração.

**Fase 7 — Dai-Noroi, o Coração do Espelho**

Chefe final.

Representa a tristeza acumulada do vale e a culpa do sacerdote.

Utiliza habilidades das maldições anteriores.

Sua força depende da quantidade de maldições realmente purificadas durante a campanha.

Fragmentos:

- Espelho Original.
- Última Memória do Sacerdote.
- Nome Verdadeiro do Vale.

Lembranças:

- O Espelho Inteiro.
- A Memória Final.
- O Nome.

O final puro exige que todas as maldições tenham descansado completamente.

## 14. Implementação prioritária — Fusuma

A primeira fase deve receber prioridade máxima de desenvolvimento e polimento.

### Cenário

Construa uma região explorável da Aldeia de Kurohana contendo:

- Entrada da aldeia.
- Ruas estreitas.
- Casas tradicionais.
- Casa de costura.
- Casa do prefeito.
- Pequeno santuário.
- Poço.
- Lanternas de pedra.
- Flores negras.
- Áreas internas exploráveis.
- Arena de confronto.
- Caminhos alternativos.

Utilize arquitetura modular para permitir expansão posterior.

A casa de costura deve possuir elementos perturbadores, como bonecos com rostos costurados, fios espalhados, manchas de sangue e espelhos que mostram rostos lisos.

### Fusuma

Aparência:

- Mulher alta.
- Quimono rasgado.
- Rosto completamente liso.
- Movimentos sobrenaturais.
- Fios arrastando pelo ambiente.
- Agulha gigante.

Durante a exploração, Fusuma deve perseguir ou ameaçar os jogadores.

Utilize uma máquina de estados para controlar sua inteligência artificial.

Estados sugeridos:

- Patrulha.
- Investigação.
- Perseguição.
- Busca.
- Manifestação.
- Ataque.
- Recuperação.
- Descanso.
- Purificação.

### Desafio do Nome

Esta mecânica funciona exclusivamente durante a busca pelos Fragmentos de Verdade.

Em momentos determinados, uma voz sobrenatural chama o nome do jogador.

O HUD apresenta a instrução:

PARE.

O jogador deve permanecer imóvel por aproximadamente 1,5 a 2 segundos.

Se continuar se movimentando:

- Um Eco de Linha aparece.
- O personagem é agarrado.
- Ocorre uma execução sobrenatural.
- O jogador entra em estado de morte ou incapacitação.

O sistema deve:

- Detectar movimentação real.
- Possuir tolerância adequada para latência de rede.
- Não confundir movimento de câmera com deslocamento.
- Não punir movimentação involuntária causada por física ou sincronização.
- Permitir que aliados revivam o jogador quando apropriado.
- Funcionar individualmente para cada integrante da sessão.
- Ser desativado durante o combate principal.

### Assoalhos podres

Algumas casas possuem estruturas frágeis.

Ao pisar em determinados assoalhos:

- A estrutura quebra.
- O personagem cai.
- Recebe dano.
- Produz barulho.
- Pode atrair manifestações.

Sincronize a destruição e suas consequências entre os jogadores.

### Fragmentos de Verdade

- Agulha de Osso.
- Quimono Rasgado.
- Carta de Inocência.

Cada item deve possuir localização, interação, descrição e efeito real na investigação.

### Combate

Fusuma deve lutar acompanhada por dois ou três Ecos de Linha.

Ataques sugeridos:

- Golpe de agulha.
- Lançamento de fios.
- Aprisionamento.
- Ataque em área.
- Deslocamento sobrenatural.
- Invocação ou fortalecimento dos Ecos.

Os Ecos devem possuir comportamento próprio e tentar agarrar ou restringir jogadores.

Implemente fases de combate baseadas na vida da maldição.

Os Fragmentos coletados devem alterar efetivamente a dificuldade.

### Lembranças

Após a derrota:

- Boneca de Pano.
- Pente de Cabelo.
- Desenho Infantil.

Ao recuperar todas:

- Fusuma descansa.
- A corrupção diminui.
- A iluminação da aldeia muda.
- Uma cena narrativa apresenta sua despedida.
- O jogador recebe XP.
- O jogador recebe Fio de Fusuma.
- O jogador recebe um ponto de evolução.
- O progresso é salvo.

## 15. Multiplayer

O multiplayer deve ser considerado desde a arquitetura inicial.

Utilize preferencialmente:

- Netcode for GameObjects.
- Unity Transport.
- Unity Multiplayer Services, quando necessário.
- Multiplayer Play Mode para testes locais, se compatível com a versão instalada.

Implemente inicialmente uma arquitetura Host/Client funcional.

Prepare a arquitetura para servidores dedicados futuramente.

Funcionalidades:

- Criar sessão.
- Entrar em sessão.
- Partidas de 2 a 4 jogadores.
- Conexão local para desenvolvimento.
- Conexão online por IP ou Relay, conforme configuração disponível.
- Sincronização de posição.
- Sincronização de rotação.
- Sincronização de animações.
- Sincronização de vida.
- Sincronização de combate.
- Sincronização de inimigos.
- Sincronização de habilidades.
- Sincronização de itens.
- Sincronização de fontes de luz.
- Sincronização de eventos narrativos.
- Sistema de reviver aliados.
- Progressão compartilhada da investigação.

Fragmentos e Lembranças coletados devem atualizar o progresso de todo o grupo.

A autoridade sobre dano, inimigos, recompensas e progresso deve permanecer no servidor ou host.

Não implemente um multiplayer fictício com personagens locais simulando jogadores remotos.

Caso credenciais de serviços externos não estejam disponíveis, entregue multiplayer local funcional e documente exatamente o que falta para habilitar conexões pela internet.

## 16. Hub seguro

Implemente uma área segura inspirada em um santuário japonês.

O hub deverá futuramente permitir:

- Encontrar outros Portadores.
- Formar grupos.
- Selecionar regiões.
- Treinar habilidades.
- Equipar itens.
- Interagir com NPCs.
- Alterar aparência.
- Visualizar progressão.
- Acessar inventário.

Na primeira versão, priorize uma área funcional que permita iniciar a primeira missão.

## 17. Progressão e inventário

Implemente:

- Experiência.
- Níveis.
- Atributos.
- Vida máxima.
- Stamina máxima.
- Equipamentos.
- Habilidades.
- Inventário.
- Materiais.
- Itens consumíveis.
- Itens narrativos.
- Pontos de evolução.
- Registro de maldições purificadas.

Utilize ScriptableObjects para dados configuráveis.

Separe os dados estáticos dos estados individuais dos jogadores.

Implemente persistência local real para a primeira versão.

Prepare interfaces de persistência que permitam substituir o armazenamento local por um backend posteriormente.

Não exija banco de dados externo para executar o primeiro protótipo.

## 18. Interface

Crie uma interface própria, inspirada na atmosfera japonesa e espiritual do jogo.

Paleta:

- Preto.
- Cinza escuro.
- Branco envelhecido.
- Vermelho profundo.
- Azul espiritual.

Implemente:

### Menu principal

- Jogar.
- Criar sessão.
- Entrar em sessão.
- Personagem.
- Configurações.
- Créditos.
- Sair.

### HUD

- Vida.
- Stamina.
- Variável da classe.
- Habilidades.
- Indicador de interação.
- Objetivo atual.
- Fragmentos encontrados.
- Lembranças encontradas.
- Estado dos aliados.
- Avisos sobrenaturais.

### Configurações

- Resolução.
- Qualidade gráfica.
- Volume geral.
- Música.
- Efeitos sonoros.
- Sensibilidade do mouse.
- Tela cheia.

Evite interfaces genéricas que pareçam ferramentas administrativas.

A interface deve transmitir a identidade de um jogo de terror e fantasia japonesa.

Todos os botões apresentados como funcionais precisam executar ações reais.

## 19. Áudio

Implemente uma estrutura de áudio contendo:

- Sons ambientais.
- Passos.
- Vento.
- Madeira rangendo.
- Sussurros.
- Sinos.
- Sons de combate.
- Sons das maldições.
- Alertas sobrenaturais.
- Música ambiente.
- Música de confronto.

Utilize áudio espacial 3D.

O Desafio do Nome deve possuir um aviso sonoro perturbador.

Caso não existam gravações disponíveis, utilize sons provisórios devidamente identificados, sem comprometer a funcionalidade.

## 20. Arquitetura do projeto

Organize o projeto de forma modular.

Estrutura sugerida:

```text
Assets/
  _NOROI/
    Art/
    Audio/
    Animations/
    Materials/
    Models/
    Prefabs/
    Scenes/
      Bootstrap/
      MainMenu/
      CharacterCreation/
      Hub/
      Kurohana/
      Kagura/
      Yomotsu/
    Scripts/
      Core/
      Player/
      Camera/
      Combat/
      Networking/
      Classes/
      Curses/
      Progression/
      Inventory/
      Lighting/
      Interaction/
      Persistence/
      Audio/
      UI/
      Editor/
    ScriptableObjects/
    Tests/
```

Utilize componentes reutilizáveis, eventos, interfaces e máquinas de estados quando apropriado.

Evite:

- Scripts gigantescos.
- Dependências circulares.
- Referências frágeis entre cenas.
- Singletons desnecessários.
- Duplicação de lógica.
- Configurações espalhadas pelo código.
- Dependências pagas.
- Sistemas simulados apresentados como concluídos.

## 21. Desenvolvimento colaborativo

O projeto será desenvolvido por João, Diego e agentes de inteligência artificial.

Utilize Git e GitHub.

Respeite a estrutura de branches existente.

Não sobrescreva alterações de outros desenvolvedores.

Não utilize force push.

Não faça merge na branch principal sem autorização.

Configure:

- Gitignore apropriado para Unity.
- Git LFS para arquivos binários grandes.
- Visible Meta Files.
- Force Text para serialização de assets e cenas.

Preserve os arquivos .meta.

Crie e mantenha:

- AGENTS.md.
- GDD.md.
- ARCHITECTURE.md.
- ROADMAP.md.
- STATUS.md.
- CHANGELOG.md.
- DECISIONS.md.
- README.md.

O arquivo STATUS.md deve representar o estado real do desenvolvimento, permitindo que outro agente continue o trabalho sem repetir investigações já realizadas.

Não armazene credenciais, tokens ou senhas no repositório.

## 22. Automação da Unity

Sempre que possível, utilize ferramentas de automação do editor para:

- Criar cenas.
- Gerar ambientes.
- Configurar iluminação.
- Criar prefabs.
- Adicionar componentes.
- Configurar materiais.
- Configurar layers e tags.
- Configurar Input Actions.
- Preparar Build Profiles.
- Executar testes.
- Gerar builds.

Caso não exista acesso ao Unity MCP, crie scripts de Editor que permitam montar automaticamente as cenas e configurações necessárias.

Adicione, se necessário, um menu no editor:

NOROI → Setup Project

Essa ferramenta deverá preparar os componentes essenciais do projeto sem exigir dezenas de configurações manuais.

A ferramenta deve ser segura para executar novamente, sem duplicar objetos ou destruir trabalho existente.

## 23. Desempenho

Priorize:

- URP.
- LOD.
- Occlusion Culling.
- GPU Instancing.
- Object Pooling.
- Uso controlado de luzes dinâmicas.
- Sombras configuráveis.
- Materiais reutilizáveis.
- Texturas otimizadas.
- Limitação de partículas.
- Atualizações de rede eficientes.
- IA com frequência de atualização adequada.

O jogo deve possuir configurações gráficas ajustáveis.

Não sacrifique a jogabilidade para obter efeitos visuais excessivamente caros.

## 24. Ordem de execução

Trabalhe de maneira autônoma e incremental.

### Etapa A — Fundação

- Inspecionar o repositório.
- Identificar a versão da Unity.
- Criar o projeto caso ainda não exista.
- Configurar URP.
- Instalar dependências necessárias.
- Criar arquitetura inicial.
- Configurar cenas e ferramentas de editor.

### Etapa B — Base jogável

- Personagem.
- Câmera.
- Movimentação.
- Interação.
- Vida.
- Stamina.
- Combate.
- Chama do Portador.

### Etapa C — Multiplayer

- Host e Client.
- Sincronização dos jogadores.
- Autoridade de rede.
- Interações compartilhadas.
- Combate sincronizado.

### Etapa D — Aldeia de Kurohana

- Construção do cenário.
- Iluminação.
- Névoa.
- Casas.
- Fontes de luz.
- Áreas exploráveis.
- Objetos narrativos.

### Etapa E — Fusuma

- Inteligência artificial.
- Perseguição.
- Desafio do Nome.
- Assoalhos podres.
- Fragmentos de Verdade.
- Ecos de Linha.
- Combate.
- Lembranças.
- Purificação.

### Etapa F — Experiência completa

- Menu principal.
- Criação de personagem.
- Hub.
- HUD.
- Progressão.
- Inventário.
- Persistência.
- Áudio.

### Etapa G — Expansão

Após validar a primeira fase, implemente o máximo possível das demais classes, maldições, regiões e sistemas descritos neste documento.

Não comprometa a estabilidade da primeira fase para criar funcionalidades incompletas das fases posteriores.

## 25. Critérios obrigatórios de aceitação

Antes de declarar a entrega concluída, verifique:

- O projeto abre na Unity.
- Não existem erros de compilação.
- Existe uma cena inicial configurada.
- O menu principal funciona.
- O jogador consegue iniciar uma partida.
- A câmera funciona corretamente.
- O personagem pode se movimentar.
- Existe um cenário 3D explorável.
- A Chama do Portador ilumina o ambiente.
- É possível coletar Fragmentos.
- O Desafio do Nome funciona.
- Fusuma possui inteligência artificial.
- Os Ecos possuem comportamento funcional.
- É possível causar e receber dano.
- É possível derrotar Fusuma.
- É possível coletar Lembranças.
- É possível concluir a purificação.
- A progressão é atualizada.
- O progresso pode ser salvo e carregado.
- Dois jogadores reais conseguem participar de uma sessão de teste.
- Os sistemas implementados estão documentados.
- Uma build executável é gerada, caso o ambiente permita.

Execute testes reais sempre que houver acesso ao editor ou executável.

Não declare testes aprovados que não foram executados.

Caso uma funcionalidade não possa ser testada, registre-a explicitamente como não validada.

## 26. Regras de execução para o agente

- Não permaneça apenas planejando.
- Não interrompa o desenvolvimento para pedir aprovação de decisões técnicas pequenas.
- Não repita investigações já concluídas.
- Não consuma tokens com explicações desnecessárias.
- Não gere documentação excessiva antes de implementar.
- Não entregue telas bonitas com funcionalidades inexistentes.
- Não substitua sistemas reais por mocks sem identificar claramente essa limitação.
- Não altere a identidade ou a história do jogo sem autorização.
- Não invente resultados de compilação ou testes.
- Corrija os erros encontrados durante o desenvolvimento.
- Preserve alterações existentes no repositório.
- Priorize resultados verificáveis.
- Utilize as ferramentas disponíveis.
- Tome decisões técnicas reversíveis quando necessário.
- Solicite intervenção humana somente quando existir um bloqueio real, como ausência de credenciais, permissões, instalação obrigatória ou decisão irreversível.

## 27. Entrega final

Ao finalizar o trabalho, apresente:

1. Funcionalidades implementadas.
2. Funcionalidades pendentes.
3. Testes realmente executados.
4. Resultados de compilação.
5. Limitações conhecidas.
6. Localização das cenas principais.
7. Instruções objetivas para abrir e jogar.
8. Instruções para testar multiplayer.
9. Caminho da build executável, se gerada.
10. Próxima etapa recomendada.

O objetivo é entregar uma versão que João e Diego possam abrir, jogar, testar juntos e continuar desenvolvendo.

Comece agora.

Inspecione o ambiente, configure o projeto e avance diretamente para a implementação.

Não responda apenas com um plano de desenvolvimento. Execute o desenvolvimento.