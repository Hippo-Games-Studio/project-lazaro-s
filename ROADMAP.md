# ROADMAP — Projeto LÁZARO

**Estratégia:** prototipar todas as mecânicas essenciais antes de produzir a campanha, a arte definitiva ou o multiplayer. Este roadmap descreve entregas planejadas e não cronogramas cumpridos.

## Fase 1 — Laboratório de mecânicas

Cada sprint deve resultar em uma cena ou incremento experimentável. Usar placeholders, ambientes simples e dados mínimos. O aceite de Diego determina se avançamos ou refinamos a mesma mecânica. Não fixar prazos sem medir a execução real.

### Sprint 0 — Protótipo inicial: cenário, personagem e movimento

**Primeira entrega do projeto.**

- [ ] Preparação mínima: projeto Unity 6 URP local, Git, arquivos-base e cena de laboratório.
- [ ] Construir um cenário 3D simples com piso, paredes/obstáculos e espaço para circulação.
- [ ] Colocar um personagem provisório representando Ethan.
- [ ] Configurar câmera ortográfica isométrica.
- [ ] Implementar movimento e orientação, colisões e resposta aos controles.
- [ ] Testar aceleração/parada, mudanças de direção, deslocamento relativo à câmera e obstáculos.
- [ ] Disponibilizar cena jogável e instruções de teste.

**Aceite:** Diego consegue mover o personagem no cenário com sensação agradável e responsiva, sem falhas de colisão graves; cena abre e roda corretamente. Registrar os testes executados. Build de teste se o ambiente permitir, sem atrasar a criação do primeiro protótipo por infraestrutura excessiva.

**Não inclui:** IA, combate, história final, modelos finais, multiplayer ou sistemas complexos de renderização. A câmera simples permite validar a jogabilidade; a pixelização definitiva fica para avaliação posterior.

### Sprint 1 — Protótipo de comando de esquadrão

- [ ] Adicionar um companheiro IA provisório.
- [ ] Implementar ordens básicas: acompanhar, mover a marcador, esperar e interagir.
- [ ] Apresentar feedback de aceitação, conclusão e bloqueio.
- [ ] Verificar navegação com obstáculos e recuperação de ordens inválidas.
- [ ] Aumentar progressivamente para múltiplos aliados.
- [ ] Testar liderança IA e transferência para o jogador em um evento de teste.

**Aceite:** o jogador controla Ethan e consegue comandar aliados sem microgerenciar cada movimento. A troca de liderança mantém a cena funcional; ordens não deixam o grupo preso indefinidamente.

### Sprint 2 — Protótipo de combate e interação

- [ ] Interação com objetos e portas fictícias.
- [ ] Mira, ação básica de combate, dano e feedback audiovisual provisório.
- [ ] Condição do ator, incapacidade temporária e resolução de ações.
- [ ] Configurar inimigo de teste e objetivos simples.
- [ ] Testar combinações de controle direto e comando.
- [ ] Revisar sensação de combate, clareza e dificuldade.

**Aceite:** uma sequência curta com ação e interação é compreensível e satisfatória; controles e consequências são consistentes.

### Sprint 3 — Protótipo de IA individual

- [ ] Percepção observável e memória individual.
- [ ] Utility AI com poucas ações elegíveis e máquina de estados.
- [ ] Perfis distintos de aliado, hostil humano, robô restrito e civil.
- [ ] Variações de medo/moral/disposição, em regras ficcionais.
- [ ] Overlay de debug de percepções, estados e decisões.
- [ ] Cenários de teste reproduzíveis para memória, interrupção e navegação.

**Aceite:** NPCs reagem a informação que realmente receberam, perfis geram comportamentos distintos, falhas são diagnosticáveis e companheiros atuam com autonomia.

### Sprint 4 — Protótipo de morte permanente e liderança emocional

- [ ] Implementar identidades estáveis e estado de condição.
- [ ] Distinguir morte autoral de morte sistêmica.
- [ ] Registrar perda idempotente e atualizar composição da equipe.
- [ ] Efeitos diferentes de perda no estado emocional e nas opções de comando.
- [ ] Feedback e recuperação limitados, sem corromper controles.
- [ ] Testar perda de aliados antes e depois de trocar liderança, inclusive zero sobreviventes.
- [ ] Criar save mínimo para persistir morte e estado; definir política de reload padrão.

**Aceite:** a perda permanece após transição/reload normal; o jogo continua jogável; alterações psicológicas são percebidas e não produzem derrota inevitável; a morte fixa não ocorre fora de seu marco.

### Sprint 5 — Protótipo de narrativa, capítulos e cutscenes

- [ ] Criar dois trechos curtos conectados, sem menu de seleção de missão.
- [ ] Implementar marcos, diálogo, eventos e fatos conhecidos.
- [ ] Testar cutscene in-game com participantes vivos/mortos e câmera de retorno.
- [ ] Demonstrar uma cena que realmente muda pela ausência de um aliado.
- [ ] Testar troca breve de personagem jogável entre Ethan e A-17.
- [ ] Implementar checkpoints consistentes com estado e elenco.
- [ ] Testar eventos repetidos, skip de cutscene se suportado e restauração do controle.

**Aceite:** o roteiro-teste permanece coerente se um aliado morrer e continua sem inventar diálogos ou informações. Carregamento e transição preservam estado, controlador e objetivos.

### Sprint 6 — Protótipo de aprendizagem de A-17 e boss adaptativo

- [ ] Definir eventos observáveis e contadores de comportamento.
- [ ] Gerar perfil local com limites e volume mínimo de amostras.
- [ ] Demonstrar aconselhamento contextual sem tirar controle do jogador.
- [ ] Criar encontro boss provisório com variantes legíveis e contrapartidas.
- [ ] Testar estilos de jogo diferentes, mudanças de estilo, perfis sem dados e equipe reduzida.
- [ ] Demonstrar sucesso e derrota narrativa como estados diferentes da morte de Ethan.

**Aceite:** o adversário parece adaptar-se sem trapacear ou bloquear totalmente ações; é vencível sem companheiros. Os resultados são registrados corretamente no estado narrativo.

### Sprint 7 — Integração das mecânicas e revisão do laboratório

- [ ] Integrar movimento, comando, combate, IA, interação, percepção, mortes, emoção, narrativa, cutscene, persistência e perfil adaptativo.
- [ ] Testar cenários com combinações de companheiros e falhas/reloads.
- [ ] Validar performance, debug, acessibilidade mínima e consistência do código.
- [ ] Documentar mecanismos aprovados e ajustar a arquitetura às evidências.
- [ ] Retirar ou simplificar sistemas que não contribuíram para a gameplay.

**Gate do laboratório:** uma pequena experiência jogável demonstra todas as mecânicas fundamentais em conjunto. Nenhuma produção em larga escala começa antes de Diego aprovar o loop de jogo. O laboratório não precisa ser um capítulo canônico, nem usar arte definitiva.

## Fase 2 — Direção artística e vertical slice

### Sprint 8 — Validação visual e cinematográfica

- [ ] Testar 3D pixelado versus 3D estilizado sem pixelização.
- [ ] Definir escala e proporções, materiais, resolução interna e estabilidade em movimento.
- [ ] Testar modelos provisórios em gameplay e close-ups de cutscene.
- [ ] Validar iluminação, interface legível e desempenho.
- [ ] Definir pipeline de modelos, rig, animações, texturas, áudio e licenças.

**Gate:** identidade visual aprovada, adequada à gameplay e a cenas cinematográficas. Não produzir dezenas de assets antes dessa decisão.

### Sprint 9 — Vertical slice narrativo

- [ ] Escolher um trecho representativo da história v0.4; preservar spoilers e eventos centrais.
- [ ] Escrever roteiro do trecho com dependências e variantes relevantes.
- [ ] Produzir mapas, personagens, áudio e cutscenes em qualidade representativa.
- [ ] Integrar os sistemas aprovados do laboratório.
- [ ] Testar composição normal e perdas, continuidade, performance e sensação de jogo.
- [ ] Gerar build jogável para revisão.

**Gate:** experiência curta prova a integração de gameplay, IA e narrativa cinematográfica em qualidade-alvo. Estimar custo e duração da campanha a partir dessa entrega, não de suposições.

## Fase 3 — Produção da campanha singleplayer

| Marco | Entrega | Aceite |
|---|---|---|
| P1 — Roteiro de produção | História v0.4 revisada, personagens, diálogos e matriz de dependências | Sem informações indispensáveis vinculadas a companheiro mortal; variantes planejadas. |
| P2 — Ato I | Capítulos 1–3, Keller líder e morte autoral | Passagem de comando funcional e narrativa coerente. |
| P3 — Ato II | Capítulos 4–6, despertar de A-17 e jornada | Identidade preservada; IA de apoio e observação integradas. |
| P4 — Ato III | Capítulos 7–9, revelações, separação e Thomas | Controle temporário de A-17, retorno a Ethan e ordem correta do conhecimento. |
| P5 — Ato IV | Capítulos 10–12, Meridiano e dois finais | Boss adaptativo justo; desfechos e epílogos condicionais coerentes. |
| P6 — Alpha | Campanha inteira percorrível | Sem bloqueios críticos, checkpoints e cenas verificadas. |
| P7 — Beta/polimento | Arte, áudio, UI, performance, acessibilidade e correções | Build estável, licenças revisadas e testes de continuidade concluídos. |
| P8 — Lançamento | Singleplayer PC | Produto independente, aprovado e com escopo divulgado honesto. |

As ramificações das mortes precisam ser planejadas antes da produção dos capítulos respectivos. Testar as 16 composições pós-Keller e os dois resultados finais, além de perdas ocorridas em marcos diferentes. Não basta testar uma única rota.

## Fase 4 — Pós-campanha

### Hardcore

- Morte de Ethan encerra definitivamente a tentativa.
- Preservar mortes dos companheiros e consistência de save.
- Testar encerramento inesperado e recuperação de gravação sem eliminar uma campanha por falha técnica.
- Balancear após validar dificuldade e checkpoints da campanha padrão.

### Multiplayer futuro

Projeto independente de planejamento: cooperativo PvE como primeira hipótese. Definir formato, quantidade de jogadores, autoridade, sincronização, reconexão, progresso, cutscenes e substituição de IA. Reaproveitar arquitetura onde possível, sem promessa de campanha cooperativa automática.

## Controle de escopo

Não avançar para a fase seguinte sem aceite do marco atual. PROGRESS.md deve refletir resultados reais, evidências e bloqueios. Nenhum prazo comercial fechado nesta fase.

**Ordem de prioridade:** primeiro o personagem precisa ser bom de controlar. Depois, o esquadrão precisa ser bom de comandar. Em seguida, todas as demais mecânicas precisam ser testadas e integradas. Só então a produção de campanha e arte em larga escala.
