# Projeto LÁZARO — A Última Ordem

> O mundo acreditava que LÁZARO estava morto. O esquadrão estava levando-o exatamente para onde queria ir.

**Status:** pré-produção — documentação inicial, implementação não iniciada/verificada.  
**Direção criativa:** Diego  
**Engine:** Unity 6 · C# · URP (pipeline proposto)  
**Plataforma inicial:** PC/Windows (proposta)  
**Modo inicial:** campanha singleplayer; multiplayer e Hardcore em fases posteriores.

## Visão

Projeto LÁZARO é um jogo indie de ação tática isométrica e thriller de ficção científica. Em 2061, após uma crise provocada por uma IA autônoma, um esquadrão recebe a missão de transportar um ativo científico desconhecido em meio a conflitos entre humanos e máquinas.

O jogador acompanha Ethan Ward numa campanha contínua, em doze capítulos, com cutscenes renderizadas in-game. Inicialmente, Ethan recebe ordens do comandante Keller, controlado pela IA. Um acontecimento da história transforma Ethan em líder e desbloqueia o comando de esquadrão.

O combate, as personalidades dos NPCs e as perdas permanentes influenciam a história. As referências de gênero servem como inspiração para mecânicas e atmosfera; o universo, narrativa, personagens, cenários, interface e assets devem ser originais ou licenciados.

## Pilares

1. **Gameplay tática:** controle responsivo, decisões compreensíveis e ação satisfatória.
2. **IA convincente:** percepção e memória limitadas, personalidades e decisões observáveis.
3. **Narrativa cinematográfica:** capítulos interligados, sem menu de seleção de missões como fluxo principal.
4. **Morte permanente:** quatro companheiros podem morrer e a campanha continua sem substitutos genéricos.
5. **Consequências emocionais:** relações, luto e qualidade do comando refletem acontecimentos da partida.
6. **Adversário adaptativo:** a aprendizagem de um personagem ao longo da jornada tem consequências no confronto final.

A arquitetura precisa permitir uma campanha completa mesmo quando o esquadrão perde todos os quatro companheiros elegíveis.

## Escopo e decisões

| Área | Direção |
|---|---|
| Renderização | Ambiente e personagens 3D com estética pixelada em avaliação; câmera ortográfica/isométrica. |
| Controle | Controle direto do protagonista; liderança IA no início e jogador após a transição narrativa. |
| IA | Proposta: Utility AI, percepção, memória e máquinas de estados, executadas localmente. |
| Campanha | Doze capítulos planejados, dois resultados centrais e epílogos condicionais. |
| Arte | Modelos e texturas originais/licenciados, pipeline Blender/Unity a validar. |
| Rede | Separação entre input e simulação desde o início; não implementar rede no MVP. |
| Hardcore | Futuro modo de campanha com morte permanente do protagonista. |

Não são requisitos já implementados. Nomes de pacotes, versões, formatos e metas de desempenho devem ser confirmados quando o projeto Unity existir.

## Documentos do repositório

| Arquivo | Conteúdo |
|---|---|
| [AGENTS.md](AGENTS.md) | Instruções permanentes para Codex e demais agentes. |
| [ARCHITECTURE.md](ARCHITECTURE.md) | Arquitetura pretendida, limites, contratos, persistência e validação. |
| [PROGRESS.md](PROGRESS.md) | Estado real, tarefas, decisões abertas e registro de entregas. |
| [ROADMAP.md](ROADMAP.md) | Sequência de sprints, dependências e critérios de aceitação. |

**Referência narrativa vigente:** `Projeto_LAZARO_Historia_Central_v0.4.md`. Importar a cópia já aprovada da pasta Ideias de Jogos para `Docs/Narrative/` antes de implementar capítulos. O roteiro antigo v0.2 é apenas referência histórica de sistemas; em divergências de trama, vale a v0.4 e alterações aprovadas posteriormente por Diego.

## Estrutura inicial pretendida

```text
Projeto-LAZARO/
├── AGENTS.md
├── README.md
├── ARCHITECTURE.md
├── PROGRESS.md
├── ROADMAP.md
├── Docs/
│   ├── Narrative/
│   └── Design/
├── Assets/
│   └── _Project/
├── Packages/
└── ProjectSettings/
```

A estrutura representa o destino do trabalho, não o conteúdo atual do disco. A Unity deve gerar os diretórios e arquivos de projeto necessários; não copiar metadados de outros jogos.

## Como começar

1. Copiar estes cinco documentos para a raiz do repositório Unity pretendido.
2. Importar a história v0.4 na pasta indicada acima.
3. Confirmar o diretório, o editor Unity 6 instalado, a configuração de URP e Git.
4. Abrir o Codex na raiz e solicitar a Sprint 0: cenário simples, um personagem e movimentação jogável, com a fundação mínima necessária.
5. Validar a sensação de movimentação e a cena de teste conforme PROGRESS.md; gerar build de teste se possível.
6. Aprovar o resultado antes de iniciar outra sprint.

Não há comando de execução ou versão de pacote fixada até a fundação ser realmente criada e verificada.

## Desenvolvimento

- **Diego:** decisões criativas, prioridades, revisão e aceitação de gameplay.
- **ChatGPT:** roteiro, design, arquitetura, direção artística, explicações e revisão.
- **Codex:** implementação, integração, testes, documentação e diagnóstico, conforme acesso autorizado ao repositório.

O primeiro objetivo é um cenário pequeno com personagem controlável; depois validaremos comandos e todas as demais mecânicas no laboratório, antes da produção da campanha. Qualquer asset provisório deve ficar claramente identificado e possuir origem rastreável.

## Licença e distribuição

A licença do código e o modelo comercial ainda não foram definidos. Não presumir permissão para redistribuir assets, modelos, vozes, músicas ou bibliotecas de terceiros. Registrar licenças e fontes antes da distribuição.
