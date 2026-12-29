# ARCHITECTURE — Projeto LÁZARO

**Status:** arquitetura proposta para prototipagem; não representa código implementado.  
**Referência narrativa:** história central v0.4, em Docs/Narrative/ quando importada.

## 1. Estratégia

A primeira entrega é uma cena 3D simples, com um personagem controlável, câmera isométrica e movimentação validada. Em seguida, evoluímos para comandos e autonomia de companheiros, acrescentando as demais mecânicas de forma incremental. Usar modelos provisórios e representações visuais simples até validar os sistemas essenciais.

A arquitetura deve nascer do protótipo jogável. Não construir uma grande camada de serviços, editor de missões, framework de rede ou sistema narrativo completo antes de testar os comportamentos que justificam sua existência.

## 2. Stack proposta

| Componente | Escolha | Observação |
|---|---|---|
| Engine | Unity 6 / C# | Registrar a versão instalada e compatível no início. |
| Render | URP + câmera ortográfica | Provar legibilidade antes de decidir pixelização final. |
| Input | Unity Input System | Ações configuráveis; separar input de simulação. |
| Navegação | AI Navigation / NavMesh, se adequado aos testes | Validar obstáculos, portas e companheiros. |
| Animação | Animator, rigs 3D | Placeholder no início. |
| Cinemática | Timeline + Cinemachine | Em fases de prototipagem narrativa. |
| Configuração | ScriptableObjects | Definições de conteúdo; nunca estado persistente mutável. |
| IA | Percepção + memória + Utility AI + estados | Local, com debug e testes. |
| Persistência | DTOs versionados e serialização local | Formato final a definir após teste. |
| Testes | Unity Test Framework + sessões Play Mode | Validar comportamento incrementalmente. |
| Arte | Blender, ferramentas de textura/pixel art | Origem/licença registradas. |
| Git | Código, assets e metas versionados | LFS somente quando tamanho/fluxo justificarem. |

Não fixar versões de packages sem conferir o projeto. Não adicionar todos os packages antecipadamente.

## 3. Organização de pastas

O layout é um destino incremental. Inicialmente criar somente as pastas necessárias ao protótipo.

```text
Assets/_Project/
  Art/
    Characters/
    Environments/
    Materials/
    Animation/
  Audio/
  Prefabs/
  Scenes/
    Prototype/
    Campaign/
  Settings/
  Scripts/
    Core/             # Identidade, relógio, contratos de eventos
    Gameplay/         # Movimento, interação, combate, condição
    Characters/       # Atores e controladores
    Squad/            # Liderança e comandos
    AI/               # Percepção, memória, decisão, execução
    Narrative/        # Eventos, conhecimento, relações, capítulos
    Adaptation/       # Perfil observado por A-17/LÁZARO
    Persistence/      # Estado/save/checkpoint
    Presentation/     # UI, áudio, câmeras, cinematics
    Composition/      # Binding entre Unity e módulos
  Tests/
    EditMode/
    PlayMode/
  Editor/             # Ferramentas de produção, quando úteis
Docs/
  Narrative/
  Design/
```

Namespaces sugeridos: Lazaro.Core, Lazaro.Gameplay, Lazaro.Characters, Lazaro.Squad, Lazaro.AI, Lazaro.Narrative, Lazaro.Adaptation, Lazaro.Persistence, Lazaro.Presentation. Assembly Definitions devem ser acrescentadas quando houver divisões reais e verificáveis, evitando dependências circulares.

## 4. Fluxo de dependências

```mermaid
flowchart TD
  P[Input local] --> C[Comandos de personagem]
  L[IA líder] --> S[Comandos coletivos]
  P --> S
  S --> I[IA individual dos aliados]
  I --> C
  C --> G[Simulação e validação]
  G --> E[Eventos de domínio]
  E --> N[Estado narrativo e emocional]
  E --> A[Observações de A-17]
  E --> U[Apresentação e feedback]
  N --> U
  N --> D[Checkpoints e persistência]
  A --> D
  G --> D
```

As setas representam fluxo de dados, não necessariamente referências entre assemblies. A UI apresenta estados e envia intenções; não decide dano, morte ou progressão. O motor de decisões recebe snapshots relevantes, não acesso ilimitado a todos os fatos narrativos.

### Responsabilidades

| Módulo | Responsabilidade |
|---|---|
| Core | IDs estáveis, contratos, eventos e convenções de tempo. |
| Gameplay | Locomoção, colisões, interações, resolução de ações e condição dos atores. |
| Characters | Ator, controlador disponível, lifecycle e vínculo com a apresentação. |
| Squad | Líder atual, ordens válidas, destinatários e status. |
| AI | Percepção, memória individual, utility, execução de ações e navegação. |
| Narrative | Capítulo, eventos, fatos, relações, perdas e seleção de conteúdo. |
| Adaptation | Observações autorizadas, perfil de comportamento e modificadores de encontro ficcional. |
| Persistence | Snapshot consistente, versão de save, loading e migrações. |
| Presentation | Câmera, UI, animação, áudio, Timeline, feedback e binding de atores. |
| Composition | Inicialização e ligação dos módulos/serviços conforme a cena. |

## 5. Primeiro protótipo — Movimento

**Cena:** Prototype_Locomotion, pequena geometria 3D de teste: piso, limites, obstáculos simples e áreas livres.  
**Ator:** Ethan provisório, sem dependência de modelo ou animação final.

- Câmera ortográfica isométrica, com direção visual estável.
- Input direcional relativo à câmera e orientação legível do personagem.
- Locomoção responsiva; velocidades configuráveis, colisão, início/parada e feedback.
- Comparar opções de movimento/controle antes de fixar a implementação. Características como corrida, agachamento e mira entram somente quando justificadas pelo protótipo.
- Não exigir sistema de combate, IA líder, narrativa ou pixelização definitiva para validar deslocamento.

O controlador converte ações em intenção, e o ator executa movimento dentro das regras. A lógica deve admitir uma fonte de intenção de IA depois. Evitar implementação genérica de rede ou ECS prematuro.

**Gate:** movimentação percebida como agradável por Diego, sem atravessar obstáculos nem travar no cenário; controle e câmera compreensíveis; cena e testes reproduzíveis.

## 6. Segundo protótipo — Comando e IA de aliados

Começar com um aliado provisório; expandir para o tamanho real do esquadrão somente após o fluxo de ordens funcionar.

### 6.1. Contratos conceituais

| Dado | Campos mínimos indicativos |
|---|---|
| CharacterIntent | ActorId, tipo, alvo/valor e origem. |
| SquadOrder | OrderId, CommanderId, RecipientIds, tipo, alvo e validade. |
| OrderStatus | Aceita, em andamento, concluída, bloqueada, cancelada. |
| ActorStatus | Identidade, condição, controlador atual e disponibilidade. |

Implementar ordens básicas de jogo, como acompanhar, ir a marcador, esperar e interagir com objetivo. Destinatários confirmam, executam e sinalizam falha. Comandos inválidos ou incompatíveis com personagem morto são rejeitados explicitamente.

### 6.2. Transferência de controle

Separar três estados:

1. **Liderança de Keller:** jogador controla Ethan, Keller é a fonte das ordens coletivas.
2. **Liderança de Ethan:** morte autoral de Keller registrada; jogador emite ordens aos quatro companheiros ainda vivos.
3. **Segmento A-17:** troca temporária de personagem jogável no capítulo 9; nenhum comando a aliados ausentes; restauração de Ethan ao concluir o segmento.

O controlador não é o personagem. A transição deve cancelar ou reconciliar ações pendentes, atualizar a HUD, persistir o novo ator e evitar dupla autoridade. Qualquer habilidade desbloqueada deve consultar o estado narrativo, não um índice arbitrário de cena.

## 7. Combate, interação e percepção

O combate é uma mecânica ficcional de jogo; não pretende simular procedimentos operacionais reais. Trabalhar primeiro com atributos abstratos, regras verificáveis, feedback, acessibilidade e risco compreensível.

- Ações básicas de combate e equipamentos configuráveis.
- Resolução centralizada de dano, incapacidade e morte.
- Interações com portas/objetos, objetivos, civis e atores.
- Visibilidade resultante da geometria e das regras de percepção; comunicar informação desconhecida sem revelar tudo.
- Feedback de ação, interrupção, dano, indisponibilidade e condições de falha.
- Balancear cada encontro para a composição reduzida, sem exigir uma habilidade que só exista em um personagem mortal.

## 8. IA de jogo

### 8.1. Pipeline

```text
Estímulo autorizado
  -> Percepção
  -> Memória individual (origem, confiança, validade)
  -> Contexto e personalidade
  -> Avaliação de ações elegíveis (Utility AI)
  -> Máquina de estados de execução
  -> Resultado e feedback
```

Definir ações com pré-condições, pontuação, critérios de término e interrupção. Evitar alternância excessiva com inércia/limiar de troca e compromisso temporário. Distribuir avaliações por eventos ou frequência configurável; usar profiler para decidir otimizações.

### 8.2. Arquétipos

- Aliados: autonomia individual, confirmação e recuperação de ordens bloqueadas.
- Hostis humanos: personalidade, medo, moral, percepção e memoria limitada.
- Robôs de autonomia restrita: padrões previsíveis e capacidades distintas.
- NPCs civis: cooperação, hesitação, busca de segurança ou rendição conforme contexto ficcional.
- Personagens narrativos: autonomia limitada por objetivos autorais, sem violar as regras de conhecimento.

### 8.3. Debug e avaliação

Mostrar percepções recentes, memória, ação atual, pontuações e falhas de navegação. Usar sementes reproduzíveis quando aleatoriedade for adotada. Testar que atores não conhecem fatos não percebidos, reajam a informação expirada e resolvam ações impossíveis.

## 9. Morte permanente

Keller e Thomas possuem mortes autorais obrigatórias, em capítulos distintos. A morte de Elena, Marcus, Noah e Vivian é sistêmica. Ethan possui falha normal de checkpoint; Hardcore futuro encerra a tentativa. A-17 tem estados e falha específicos a definir.

A transição de condição proposta é saudável → ferido → incapacitado → recuperado ou morto. Uma morte confirmada:

1. Valida estado e gera um DeathEvent estável, único e idempotente.
2. Retira o ator de comandos, capacidades e futuras instâncias vivas.
3. Atualiza memória e relações dos sobreviventes.
4. Informa impacto emocional e alternativas narrativas.
5. Agenda persistência consistente da campanha.

Não mapear personagens mortos para atores genéricos. Não utilizar remoção visual/destruição do GameObject como única evidência de morte. Keller não pode sofrer morte sistêmica antes de seu marco obrigatório.

## 10. Estado emocional e relações

**Abstração narrativa, não modelo psicológico clínico.** Cada personagem possui perfil de influência e relações.

| Perda | Efeito de design proposto |
|---|---|
| Keller | Insegurança de liderança, perda da referência inicial. |
| Elena | Impulsividade, luto, decisões e comunicação prejudicadas. |
| Marcus | Hesitação e perda de experiência. |
| Noah | Culpa e excesso de proteção. |
| Vivian | Julgamento crítico reduzido e informação incompleta. |

Usar vetores limitados de estado (clareza, confiança, estresse, comunicação, abertura etc.), modificadores autorais e recuperação condicionada a eventos. A morte registra momento, testemunhas e vínculo já estabelecido. Perdas acumulam, mas não produzem penalidade ilimitada.

A condição pode alterar opções de abordagem, qualidade de sugestões, clareza e execução de ordens coletivas com sinais visíveis, pedidos de confirmação e alternativas. O jogador conserva controle direto confiável. Não desativar ou trocar secretamente o input.

## 11. Narrativa contínua

Separar os capítulos autorais da lógica de cena. O estado de campanha registra marcos, elenco, fatos conhecidos por personagem, conversas concluídas e acontecimentos observados.

### Regra de continuidade

- 16 composições possíveis dos quatro companheiros após Keller.
- Dois resultados centrais em Meridiano, com epílogos condicionais.
- Não escrever 32 campanhas independentes: marcos convergentes com eventos e cenas autorais condicionais.
- Sobrevivência não é o único estado; capítulo da morte, relações e fatos vividos importam.
- O jogador aprende a identidade de LÁZARO no capítulo 9; Ethan apenas nos capítulos 10–11.
- Fatos têm autorizações de conhecimento distintas para jogador, Ethan e NPCs. O UI e as falas não expõem a identidade antes da revelação.
- Rotas alternativas devem manter objetivos e conhecimento indispensável sem depender de um único companheiro.

### Cutscenes in-game

Timeline e Cinemachine são hipóteses técnicas. Separar conteúdo de cena e decisões de mundo: resolver participantes vivos/aptos, condições de entrada, eventos autorais e saída antes da execução. Concluir ou pular uma cena deve aplicar os mesmos eventos previstos uma única vez. Garantir restituição de controle, câmera e HUD mesmo em cancelamento ou falha controlada.

## 12. A-17 — Aprendizagem e confronto final

Implementar inicialmente um perfil de regras locais, não um LLM nem treinamento online.

- Registrar apenas eventos ficcionais observáveis por A-17 após despertar: frequência/variedade de ações, dependência de ordens, ritmo e decisões de proteção.
- Separar observação de interpretação. Normalizar por oportunidades reais (ex.: ausência de aliados não é preferência por jogar sozinho).
- Usar amostras mínimas, valores suavizados e limites para reduzir resultados espúrios.
- Participação de A-17 como conselheiro e observador utiliza a percepção autorizada; sugestões não controlam inputs.
- O encontro final seleciona variantes limitadas de desafios, todas com resposta possível e sinalização. Nenhuma ação fica permanentemente anulada.
- Perfil armazenado localmente por campanha, sem telemetria externa.

Validar com estilos contrastantes, perfis sem dados, morte de companheiros e mudanças de estilo. O confronto deve ser vencível por Ethan sem aliados. A derrota narrativa é um resultado explícito do encontro; não confundir com a morte do protagonista.

## 13. Persistência

Modelo de snapshot exemplificativo:

```text
CampaignSnapshot
  SchemaVersion, CampaignId, Mode
  ChapterId, MilestoneId, CheckpointId
  ControlledCharacterId, CommanderId
  CharacterStates[]           # Health, SurvivalState, State, DeathEventId
  Relationships[]
  EmotionalStates[]
  ObservedEventHistory[]
  KnownFactsByCharacter[]
  NarrativeFlags, CompletedEventIds
  AdaptiveProfile
  WorldState
  EncounterOutcome
```

Usar IDs estáveis e DTOs, não referências diretas de objetos Unity. Preservar escolhas e mortes através de transições. Resolver snapshot e cena conjuntamente, com escrita segura (temporário + troca suportada) e referência a último estado válido. Testar corrupção, duplicação de eventos e falhas de carregamento.

**Decisão aberta:** recuperar checkpoint após morte de aliado na campanha padrão. Não prometer irreversibilidade absoluta de arquivos antes de validar uma política de rollback coerente; a continuidade normal nunca resgata um aliado morto. Hardcore será projetado e testado após a campanha padrão.

## 14. Arte, desempenho e UX

- Prototipar com geometria e personagens simples; identidade artística final após prova de mecânicas.
- Comparar 3D pixelado com renderização sem pixelização. Testar leitura em movimento, sombras, alinhamento amostral e close-ups de cutscene.
- HUD em resolução legível independente da resolução interna da cena.
- Assets com procedência registrada, rig e escala consistentes.
- Meta provisória: 60 FPS em 1080p no PC de referência do Diego (Ryzen 7 5700X, RTX 3060 12 GB, 32 GB RAM); não é requisito mínimo do produto.
- Medir frame time, custo de navegação, IA e render antes de otimizar. Opções de acessibilidade e input remapeável serão validadas no polimento.

## 15. Preparação para multiplayer, sem implementar

Comandos, identidade e estado desacoplados da apresentação reduzem retrabalho futuro. Não pressupor determinismo perfeito de física, replicação automática ou sincronização pronta.

Quando a campanha singleplayer estiver estável, projetar autoridade, replicação, latência, reconexão, troca de controladores, permadeath e consistência de cutscenes em um documento separado. Backend, lobbies e serviços externos estão fora do protótipo.

## 16. Critérios de arquitetura

- O protótipo roda depois de cada pequeno incremento.
- Cada módulo pode ser testado na camada adequada, sem depender de toda campanha.
- Sistemas não referenciam personagens por nome de GameObject.
- Ações, mortes e marcos persistem de modo consistente.
- O jogador distingue sugestões da IA, ordens recebidas e decisões do roteiro.
- Nenhum sistema avançado substitui a necessidade de testar confortavelmente movimento, comando e combate.

As decisões técnicas deste documento são propostas iniciais. Ajustes relevantes devem ser registrados em PROGRESS.md e aprovados quando mudarem requisitos.
