# AGENTS.md — Instruções do Projeto LÁZARO

Estas instruções aplicam-se ao repositório do Projeto LÁZARO. Diego é o responsável pelas decisões criativas e pelo aceite de cada entrega.

## 1. Leitura obrigatória

Antes de alterar código ou assets:

1. Ler este arquivo e eventuais instruções mais específicas que se apliquem ao diretório.
2. Ler README.md, ARCHITECTURE.md, PROGRESS.md e ROADMAP.md.
3. Inspecionar o estado efetivo do repositório, incluindo `git status`, versão do editor e pacotes, cenas e testes relevantes.
4. Para tarefas narrativas, ler a história v0.4 em `Docs/Narrative/Projeto_LAZARO_Historia_Central_v0.4.md` ou sua revisão aprovada mais recente.
5. Consultar Diego se uma referência essencial estiver ausente ou se houver conflito de requisitos que não possa ser resolvido com segurança.

Não inventar arquivos, resultados de testes, contexto de projeto ou acesso a ferramentas. Se a história ainda não foi importada, indicar essa pendência.

## 2. Regras de escopo e autorização

- Executar apenas a tarefa/sprint solicitada. Não iniciar automaticamente a próxima.
- Não reescrever narrativa, trocar a engine, substituir o pipeline visual ou alterar condições essenciais sem aprovação.
- Não implementar multiplayer, serviços online ou Hardcore antecipadamente.
- Se for pedido apenas planejamento ou avaliação, não alterar o projeto.
- Planejar mudanças significativas em termos de objetivo, arquivos, riscos e critérios de validação; preservar alterações existentes do usuário.
- Não fazer alterações destrutivas, mover/remover assets em massa, resetar histórico, fazer push/publicação ou instalar dependências desnecessárias sem autorização adequada.
- Não substituir uma implementação funcional por uma arquitetura mais complexa sem necessidade demonstrada.

A prioridade inicial é prototipar cenário, personagem e movimento, depois comandos de esquadrão e as demais mecânicas. Trabalhar com placeholders até a validação do laboratório; não iniciar a campanha ou produzir assets definitivos prematuramente.

## 3. Invariantes criativos

1. Unity 6, C#; singleplayer primeiro.
2. Campanha cinematográfica contínua de doze capítulos previstos; sem seleção de missão como fluxo obrigatório.
3. Seis soldados no início: Keller, Ethan, Elena, Marcus, Noah e Vivian.
4. Keller é líder IA até sua morte autoral no capítulo 3; Ethan assume o comando.
5. Elena, Marcus, Noah e Vivian possuem mortes sistêmicas permanentes; não ressuscitam em transições de capítulo, nem são substituídos automaticamente.
6. O jogo deve permanecer concluível mesmo com zero companheiros sobreviventes após Keller.
7. LÁZARO/A-17 não compõe o efetivo militar. Sua identidade pública é A-17 até a revelação correspondente.
8. No capítulo 9, o jogador controla temporariamente o androide; Thomas morre e o jogador conhece a verdade antes de Ethan.
9. Em Meridiano ocorre o confronto final adaptativo. A derrota narrativa produz um final diferente, não equivale à morte do jogador.
10. O romance Ethan/Elena é implícito; não implementar minimapa de romance, conquistas afetivas ou escolhas de flerte.
11. O impacto emocional das perdas deve ser legível e limitado: não corromper controles nem criar derrota inevitável.
12. A narrativa e os assets devem ser originais; não copiar conteúdo de jogos ou filmes usados como referência.

A história v0.4 contém spoilers e prevalece sobre versões narrativas antigas. Não revelar esses spoilers na UI, nas descrições públicas ou em diálogos antes dos marcos autorais. Alterações autorizadas por Diego devem ser documentadas.

## 4. Padrões de código

- Usar C# com nomes de classes/métodos em PascalCase, campos privados em camelCase com prefixo coerente (escolher uma convenção única), namespaces `Lazaro.*`.
- Separar regras de domínio, orquestração de casos de uso e componentes Unity onde isso reduzir acoplamento.
- Preferir composição, dependências explícitas e módulos com responsabilidades claras. Não criar abstrações sem uso comprovado.
- Usar ScriptableObjects como definições de conteúdo; salvar estado mutável em modelos próprios, nunca modificar assets de configuração como persistência.
- Não usar nomes de GameObjects, índices de cena ou referências mutáveis de objetos como IDs permanentes.
- Evitar alocações recorrentes desnecessárias e operações caras por frame; medir primeiro.
- Centralizar validação de comandos, transição de controle e registro de mortes. Não permitir que UI, animação ou cutscene alterem diretamente uma regra crítica.
- Preferir logs úteis e instrumentação opcional; evitar spam em produção.
- Comentários explicam intenção, restrições e decisões. Não duplicar o óbvio.

## 5. Unity e assets

- Preservar a versão do editor declarada em `ProjectSettings/ProjectVersion.txt` e os packages existentes; alterações de versão exigem revisão.
- Manter os arquivos .meta e GUIDs. Mover/renomear assets por meio seguro quando houver dependências.
- Não editar manualmente cenas/prefabs complexos sem conhecer seu formato e relações; usar ferramentas de editor quando disponíveis e verificar importação.
- Registrar input actions, layers, tags e settings necessários à reprodução da cena.
- Cadastrar procedência/licença de assets e separar placeholders de conteúdo final.
- Não presumir que imagens conceituais são modelos 3D utilizáveis.
- Guardar em Git os assets/meta, packages e ProjectSettings necessários; excluir Library, Temp, Logs, Obj, caches e builds conforme política do projeto.
- Não colocar segredos, credenciais ou caminhos pessoais no código, commits ou logs.

## 6. IA, narrativa e persistência

- NPCs só conhecem informações percebidas, comunicadas ou distribuídas por fatos narrativos autorizados.
- Controlador local, IA líder e IA individual são fontes de intenção; não mudam diretamente o estado do personagem.
- Diferenciar morte autoral de Keller e Thomas, morte sistêmica dos quatro companheiros, falha do protagonista e desfecho alternativo.
- Uma morte confirmada deve ser idempotente e impedir novos comandos/cenas do personagem morto.
- Nenhum evento indispensável depende exclusivamente de companheiro elegível.
- A-17 observa comportamentos de Ethan; não prever inputs do jogador, acessar memória privada ou punir um estilo a ponto de tornar o boss impossível.
- A IA de jogo é local, testável e baseada em regras nesta proposta. Não introduzir APIs generativas ou coleta externa de dados sem aprovação.
- Checkpoints devem guardar estado de campanha coerente com a cena, eventos, relações e elenco. Política de reload anterior a morte permanece decisão pendente.

## 7. Testes e validação

Em cada entrega, executar testes proporcionais à mudança, sempre que o ambiente permitir:

- Edit Mode: regras puras, estado, serialização, decisão e seleção condicional.
- Play Mode: integração de controles, navegação, cena, transferência de controle, cutscene e save.
- Build Windows x64 quando o marco exigir e o editor/módulo estiver disponível.
- Smoke test manual: indicar cena, passos, resultado esperado e erros conhecidos.

Não afirmar que testes, Play Mode ou build passaram se não foram realmente executados. Se não houver Unity ou acesso ao Editor, reportar bloqueio e fornecer passos de verificação para Diego.

## 8. Fluxo de entrega de sprint

1. Ler a tarefa e registrar plano curto.
2. Implementar somente o escopo aprovado.
3. Verificar diferenças no Git e revisar arquivos gerados/modificados.
4. Rodar testes e registrar o resultado real.
5. Atualizar PROGRESS.md: tarefas, evidências, riscos, próximos passos.
6. Atualizar ARCHITECTURE.md/ROADMAP.md somente quando uma decisão realmente mudou, explicando o motivo.
7. Entregar resumo com arquivos alterados, testes executados, pendências, riscos e passos de validação manual.
8. Aguardar aprovação de Diego antes da próxima sprint.

Commits locais podem fazer parte da entrega quando solicitados/autorizados. Não inventar commits nem tratar build ou aceite visual como concluídos sem evidência.

## 9. Definition of Done

Uma tarefa está pronta para revisão quando seu critério de aceitação foi atendido, o comportamento é reproduzível, não há regressão crítica identificada, as verificações possíveis foram executadas, o estado está documentado e pendências foram declaradas. “Pronto para revisão” não significa “aceito por Diego”.

Na dúvida, priorizar um jogo simples, jogável e verificável em vez de uma fundação superdimensionada.

## 10. Organização dos agentes e controle de entregas

A atuação dos agentes é coordenada pelo Codex gerente. Diego define a direção criativa, autoriza o escopo e valida o resultado de cada sprint.

- **Gerente:** organiza as tarefas, define responsáveis e dependências, acompanha a execução, resolve conflitos de escopo e encaminha a entrega integrada para revisão.
- **Agente de código:** implementa sistemas e integrações C# dentro do escopo da tarefa. Coordena com o agente de cenário as alterações que exigirem referências a cenas ou prefabs.
- **Agente de cenário:** constrói e organiza cenas, prefabs, geometrias, materiais e assets do laboratório ou conteúdo aprovado, usando as APIs do Editor quando disponíveis.
- **Agente de pesquisa de assets:** inventaria assets existentes e fontes licenciadas, recomenda recursos conforme a sprint, verifica compatibilidade e licença e coordena a integração. Importa assets somente dentro do escopo autorizado.
- **Agente avaliador:** revisa independentemente a entrega integrada, confere os critérios de aceitação, executa os testes proporcionais possíveis e registra se a entrega está tecnicamente aprovada ou precisa de correções.
- **Agente de Git:** prepara os arquivos auditados, preserva metadados e histórico, verifica exclusões, licenças e o estado do Git. Realiza commit e push ao repositório autorizado somente após aprovação técnica do avaliador e conforme autorização de Diego.

A coordenação exige:

1. Um único responsável por editar cada cena ou prefab de cada vez. O acesso ao mesmo Unity Editor também tem um único responsável por vez, incluindo a etapa de testes.
2. Agentes compartilham evidências e comunicam ao gerente as mudanças que afetam outras tarefas. Trabalhos concorrentes devem ter escopos de edição independentes.
3. A entrega integrada passa por revisão e testes proporcionais independentes antes do push. Reprovações retornam ao agente responsável para correção e nova avaliação.
4. Atualizar PROGRESS.md com tarefas, decisões, evidências verificadas, resultados de testes, pendências e riscos antes do commit.
5. Nenhum push é permitido com erro de compilação conhecido. Bloqueios e verificações não executadas devem ser registrados e comunicados.
6. A aprovação técnica permite entregar o trabalho para validação de Diego. O gerente aguarda o aceite de Diego antes de iniciar outra sprint.
