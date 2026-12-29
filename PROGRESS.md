# PROGRESS — Projeto LÁZARO

**Estado atual:** laboratório inicial implementado, em revisão.  
**Marco atual:** Sprint 0 — cenário, personagem e movimentação, aguardando validação de Diego.  
**Último registro:** Sprint 0 — compilação, cena salva e smoke test no Editor.

## Legenda

- [x] Entrega documental existente ou decisão registrada.
- [ ] Pendente / não verificado.
- Em revisão: pronto para validação de Diego; não equivale a aceite.

## 1. Realizado

- [x] Conceito de jogo: ação tática isométrica, ficção científica, foco em IA e narrativa.
- [x] Escolha da Unity 6 e C#.
- [x] Campanha contínua, singleplayer primeiro e multiplayer posterior.
- [x] Roteiro central v0.4, doze capítulos, seis soldados, dois resultados centrais.
- [x] Identidade de A-17, passagem de comando, confronto jogável do capítulo 9 e antagonista final adaptativo registrados na história.
- [x] Morte obrigatória de Keller e mortes variáveis de quatro companheiros definidas como requisitos.
- [x] Romance implícito e consequências emocionais definidos.
- [x] README.md, ARCHITECTURE.md, AGENTS.md, PROGRESS.md e ROADMAP.md preparados para iniciar o repositório.

Esses itens representam decisões ou documentos, não sistemas implementados.

## 2. Estado técnico verificado

| Item | Estado |
|---|---|
| Repositório Unity do jogo | Projeto localizado em `Projeto Lazaro/`. |
| Versão exata Unity 6 | 6000.3.9f1, Editor instalado e usado. |
| URP e pacotes | URP 17.3.0, Input System 1.18.0, AI Navigation 2.0.10 e Test Framework 1.6.0 verificados. |
| Cenas, prefabs e código | Prototype_Locomotion salva, controles compilados. |
| Git e identidade de commit | Dois repositórios aninhados; alterações preservadas, sem commits novos. |
| Edit Mode / Play Mode | Play Mode manual executado; suítes automatizadas pendentes. |
| Build Windows | Não executado. |
| Assets finais | Não produzidos nesta entrega. |
| História v0.4 | Importada e lida em Docs/Narrative/. |

## 3. Backlog imediato — Sprint 0

- [x] Escolher/criar o diretório local do projeto e confirmar a versão Unity 6.
- [x] Colocar os cinco documentos na raiz e importar a narrativa v0.4.
- [x] Inicializar ou inspecionar Git; configurar exclusões e preservar .meta.
- [x] Criar projeto URP ou validar existente, sem instalar dependências desnecessárias.
- [x] Organizar as pastas mínimas e construir um cenário 3D simples.
- [x] Adicionar Ethan provisório e câmera ortográfica isométrica.
- [ ] Implementar e testar movimentação, orientação, colisões e resposta dos controles.
- [ ] Confirmar que abre no Editor sem erros.
- [ ] Executar teste de carregamento da cena e testar conforto da movimentação.
- [ ] Gerar build Windows x64 se módulo e ferramenta estiverem disponíveis.
- [x] Registrar reprodução, evidências e pendências.
- [ ] Obter aceite de Diego.

## 4. Decisões em aberto

| Decisão | Dependência |
|---|---|
| Versão exata Unity 6 e pacotes | Inspeção do ambiente. |
| Estética definitiva 3D pixelada | Sprint 1, protótipo com câmera e close-up. |
| Controles, zoom e pausa tática | Testes de gameplay; tempo real é proposta inicial. |
| IA líder e formato de ordens | Prototipagem de esquadrão. |
| Janela de recuperação após incapacitação | Teste de justiça e dificuldade. |
| Reload na campanha padrão após perda confirmada | Definir política antes do save definitivo. |
| Início exato da morte sistêmica | Validar no prólogo e tutorial. |
| Condição de falha durante o controle do androide | Definir no sistema narrativo/controle. |
| Perfis de aprendizagem e balanceamento do boss | Validar em protótipo sem spoilers. |
| Ramificações por morte e epílogos | Escrita após mapa de dependências narrativas. |
| Escopo e número de jogadores no cooperativo | Pós-campanha. |
| Licença do projeto e pipeline final de assets | Decisão de produção. |

## 5. Registro de entregas

| ID | Entrega | Resultado de verificação | Aceite |
|---|---|---|---|
| DOC-001 | Documentos iniciais do repositório | Cinco Markdown preparados; links internos e consistência documental verificados. Nenhuma validação Unity realizada. | Pendente de revisão do usuário. |

## 6. Modelo de atualização futura

Copiar esta estrutura para cada sprint ou entrega relevante:

```text
ID:
Data:
Sprint/tarefa:
Objetivo:
Arquivos alterados:
Decisões:
Testes executados (com resultado real):
Testes não executados (motivo):
Build/commit (somente se verificado):
Riscos e pendências:
Passos de teste manual:
Status: Pendente / Em andamento / Em revisão / Aceito / Bloqueado
Próxima ação:
```

Manter o registro cumulativo e alterar o status apenas com evidência. Se houver regressão, reabrir o item e registrar o motivo. A Sprint 1 (comandos) só começa após aceite da Sprint 0 (movimentação). A produção da campanha só começa depois dos protótipos de todas as mecânicas essenciais e do vertical slice.

## 7. Sprint 0 — LAB-001

- **Objetivo:** primeira cena jogável com Ethan provisório, piso, paredes, obstáculos e corredor estreito.
- **Cena:** `Projeto Lazaro/Assets/_Project/Scenes/Prototype/Prototype_Locomotion.unity`, primeira cena nas configurações de build.
- **Implementação:** `PrototypeLocomotion.cs` usa Input System, CharacterController, deslocamento relativo à câmera, aceleração/parada, orientação e gravidade. `PrototypeCamera.cs` segue o ator com direção fixa. Animator com blend tree de idle/caminhada. `LocomotionLab.cs` criou os assets e a cena via APIs do Editor.
- **Modelo provisório:** Space Robot Kyle, materiais e texturas, idle e caminhada do pacote local First Person Third Person Character Controllers, Unity Technologies. Importados com respectivos .meta. Armature.fbx incluído como origem do avatar dos clips. Conteúdo de terceiros usado como placeholder; termos específicos de distribuição devem ser conferidos antes de publicar.
- **Safe Mode:** erros CS1061 e CS0122 em RuntimeHitTest.cs, com.unity.pipeline 1.2.0, referentes a PanelSettings.renderMode e PanelRenderMode. Dependência direta retirada do manifest; Unity atualizou packages-lock.json. Editor e URP preservados. O script temporário HubForceResolve se autodeletou pelo seu próprio fluxo de cleanup.
- **Evidência:** Editor recompilou (Tundra build success), cena foi criada e salva (LAZARO: locomotion laboratory saved), materiais e robô renderizados; Play Mode entrou e saiu normalmente, com resposta visual a toques de W. Console apresentou um erro histórico de resolução de Assembly-CSharp-Editor anterior à recompilação; nenhum erro novo observado na sessão de gameplay.
- **Limites:** teste sustentado de colisão e conforto dos controles pendente (automação do teclado não permite manter tecla pressionada). Testes automatizados e build Windows x64 não executados. A tentativa batch retornou 1 porque o projeto já estava aberto; a cena foi produzida pelo Editor existente.
- **Teste manual:** abrir Prototype_Locomotion, iniciar Play, mover com WASD/setas ou analógico, experimentar diagonais, soltar comandos, contornar e pressionar contra paredes/obstáculos, atravessar corredor, conferir animações e direção da câmera. Esperado: movimento responsivo, colisão sem atravessar paredes, rotação coerente, parada e câmera estável.
- **Status:** Em revisão, aceite de Diego pendente.


### LAB-001 — correção do evento de animação

- No teste de Diego, o clip Walk_N disparou AnimationEvent OnFootstep sem o receptor do controlador de terceira pessoa. Removidos os dois eventos de passos no importador do clip provisório, preservando seu GUID e as referências do Animator.
- Reimportação solicitada no Editor, novo Play Mode iniciado e encerrado; Console manteve o total anterior de dois erros, sem novas ocorrências durante os comandos breves de movimento. Teste sustentado de caminhada segue pendente.


## LAB-002 — Complexo de treinamento Greybox

- **Objetivo:** ampliar o laboratório de Sprint 0 para uma cena tridimensional de testes progressivos, mantendo movimentação e identidade provisória do personagem.
- **Cena:** `Projeto Lazaro/Assets/_Project/Scenes/Prototype/Prototype_GameplayLab.unity`; primeira cena na lista de build. `Prototype_Locomotion` continua disponível.
- **Construção:** `GameplayLabBuilder.cs` gerou a cena por meio da Unity 6000.3.9f1. Geometria em primitivas modulares com piso de 44 × 34 m, perímetro, circulação central e cinco áreas organizadas na hierarquia. Materiais URP provisórios próprios em `GameplayLabMaterials/`; Kyle, Animator, InputActionReference, câmera e controlador de movimentação reaproveitados.
- **Área 01:** pátio livre de corrida futura, marcas de deslocamento, obstáculos de alturas variadas, slalom, corredor estreito de 1,15 m livres e corredor largo.
- **Área 02:** três cômodos internos sem cobertura, corredor, entrada de porta dupla aberta, portas simples abertas e fechada com rota alternativa; janelas aberta e fechada com pivô/proxy, móveis, caixas e pontos de interação. As folhas de porta/janela têm hierarquia e colisores próprios.
- **Área 03:** balcão com três equipamentos de teste diferenciados por forma/cor, itens no chão com colisores trigger e estações para coleta, descarte e troca futuras.
- **Área 04:** escada com 16 espelhos de 0,15 m e pisos de 0,36 m, rampa de ~23°, mezanino a 2,40 m com guarda-corpos, passagem com 1,30 m de altura e rota de contorno, obstáculos de diferentes alturas.
- **Área 05:** pátio reservado a companheiros, cinco marcas de formação, obstáculos e alvos provisórios de ordem. Navegação e IA ficam para a sprint correspondente.
- **Validação:** compilação C# bem-sucedida, cena criada/salva pelo Editor, renderização em Game View e Play Mode observada, Console sem erros ou warnings durante a sessão de verificação. Verificador temporário executou 8 checagens de colisão movendo diretamente o CharacterController em Play Mode, sem modificar o controle runtime, e foi removido após uso.
- **Resultados físicos reais (8/8):** corredor de 1,15 m atravessável (z = -5,790); porta dupla aberta atravessável (z = 5,525); porta simples fechada bloqueou (x = -10,455); acesso alternativo aberto atravessável (x = -8,390); escada e rampa chegaram à superfície do mezanino (y do ator = 2,480; incluindo skin); passagem de 1,30 m bloqueou o ator em pé (z = -11,700); limite externo impediu saída (z = -16,450).
- **Limites:** verificação física direta não substitui a validação sustentada de comandos WASD/analógico por Diego. Corrida configurável, agachamento, abertura de portas/janelas, inventário, equipagem, interação e esquadrão ainda são futuros conforme o roadmap. Build Windows e suíte formal Edit Mode/Play Mode não executados nesta entrega de cenário.
- **Teste manual:** abrir `Prototype_GameplayLab`, pressionar Play, percorrer os setores com WASD/setas ou analógico. Acessar as salas pela porta dupla, contornar a porta simples fechada pelo acesso aberto, subir por escada e rampa, tentar a passagem de 1,30 m em pé e fazer o contorno, circular pela área de esquadrão. Validar câmera, leitura, parada, colisão e sensação do controle.
- **Status:** implementação do cenário finalizada; aguardando revisão independente e aceite de Diego.


### LAB-002 — Revisão técnica independente

- **Resultado:** aprovado tecnicamente pelo agente avaliador. A Sprint 0 aguarda o aceite de Diego.
- **Play Mode (7/7):** teste por teclado virtual via Input System e controlador real. W deslocou o ator de (-12; 0,08; -12) para (-15,113; 0,08; -8,887), rotação 315°. W+D atravessou o corredor (z = -4,801) e a porta dupla aberta (z = 7,421).
- Escada e rampa alcançaram y = 2,480. A passagem baixa bloqueou o ator em pé (z = -11,700) e o perímetro impediu saída (z = -16,450).
- Animator Move entre 0,98 e 1,00 durante a caminhada. Deriva pós-parada de 0,000 m.
- Console com 0 erros e 0 avisos. Tundra build success em 0,75 s após remoção do verificador temporário. Cena Prototype_Locomotion preservada.
- **Pendências:** build Windows x64, avaliação humana de conforto da movimentação e aceite de Diego. Corrida, agachamento, interações, equipamentos e esquadrão continuam nas etapas planejadas.
- **Assets de terceiros:** procedência e licença de redistribuição documentadas em Docs/Licenses/Unity-Companion-License.md.

### LAB-002 — Enquadramento mais próximo

- Por orientação de Diego, tamanho ortográfico da câmera da cena Prototype_GameplayLab reduzido de 9,5 para 7,2 (24,2% menor; personagem aproximadamente 32% maior na projeção). O builder usa o mesmo valor. Rotação, offset, acompanhamento e controle foram preservados; Prototype_Locomotion permanece com 8,5.
- Salvo pelo Inspector do Editor, que também serializou a configuração padrão UniversalAdditionalCameraData da URP na câmera. Comparação visual em Game View mostrou melhor leitura do Kyle, dos obstáculos e das faixas próximas. Play Mode iniciado e encerrado; Console permaneceu com 0 erros e 0 avisos durante o teste breve. Percurso completo e conforto do enquadramento aguardam a avaliação de Diego.
- **Revisão independente:** aprovada tecnicamente. Kyle, pátio e corredor interno permaneceram legíveis; Play Mode com 0 erros e 0 avisos no Console e Tundra build success em 1,82 s. A cena anterior permanece preservada.
- Os sete testes de movimentação anteriores não foram repetidos porque o controle e a física permaneceram intactos. Build Windows x64 e aceite de Diego pendentes.
