# Revisão da branch do PR #105 — 10/12/2026

Refs #89 e Refs #38. O PR foi consultado no GitHub: aberto, draft, sem merge,
branch `codex/task-f8731e06221442f4849a652323d7c4b5`, head remoto
`a0e844ab9aa0a2615521914bfeaf2f3b1ceebb81` igual ao HEAD local no início da
revisão, base remota `7a72df35a8a7de62bf702ecee0252d8f01cd608b`, zero check
runs/statuses e status agregado `pending`. GitHub retornou mergeable `null` e
estado `unknown`. A descrição remota ainda menciona um head histórico, enquanto
`../PR_DRAFT.md` contém texto local atualizado. A publicação do presente
checkpoint pelo aplicativo após o turno ainda não foi verificada.

O commit de base remoto não está disponível no repositório local; a comparação
remota via endpoint compare retornou HTTP 500. A revisão usou o ancestral local
`786a1f0c4` e inspecionou diretamente o contrato, workflow, autorização por
tenant/ator, coleta e enriquecimento, deadlines e correlação Loki/Tempo,
single-flight, isolamento de aba, comandos, migrations e evidências existentes.
Consulta de conteúdo ao GitHub confirma que a base remota possui migrations
Central até `M000005` e standard até `S000009`; não há colisão de nomes com
`M000006`, `M000007` e `S000010` nessa base. Isso não substitui revisão completa
de compatibilidade contra a base remota ou prova de que o PR é integrável.

O diff desde o ancestral local contém arquivos gerados e evidências históricas.
`git diff --check 786a1f0c4...HEAD` falhou com 47 ocorrências de espaços em 20
arquivos: logs históricos e artefatos C# gerados. São problemas de formatação,
não falhas de execução; foram preservados para não alterar evidências nem editar
manualmente código gerado. `git diff --check` das novas alterações locais passou.

## Testes desta revisão

Após restauração de dependências, `dotnet test --no-restore` com filtros das
suítes indicadas abaixo compilou e executou:

| Suíte | Resultado |
|---|---|
| Central, SupportDiagnostic e HelpSupport | 38 aprovados; 3 ignorados (SQL, broker e GET Loki/Tempo opt-in) |
| Shared, política, propagação, evidências, métricas e HTTP | 48 aprovados |
| Application, operacional, saga e ciclo Worker | 56 aprovados |
| Engine, geração, identidade, entidades e migrations | 38 aprovados |
| Front, três suites Node | 30 aprovados |
| Chromium, diagnóstico em servidor fixture local | 19 verificações aprovadas; 15 eventos sanitizados |

Total .NET: 180 aprovados, 3 ignorados e zero falhas na rodada final. Testes
locais não constituem prova do SQL/broker/Worker/Front/Loki/Tempo reais.
`dotnet build` também passou para Studio Central (117 warnings), API Central
(7 warnings), Worker e Front (zero warnings cada), sem executar Studio ou SQL.

Falhas intermediárias efetivas: a primeira tentativa `--no-restore` falhou na
compilação porque os assets apontavam para um cache NuGet anterior indisponível;
quatro projetos retornaram código 1. Uma tentativa seguinte usou erroneamente
`dotnet test --force`, opção desconhecida, e também retornou código 1 nos quatro.
A correção foi `dotnet restore <projeto> --force` seguido de `dotnet test
<projeto> --no-restore`; os quatro testes acima então passaram. Não houve
alteração de fonte para contornar as falhas. Os logs temporários foram mantidos
em `/tmp/yeshua-89-review` nesta execução.

## Pendências de aceite e operação

- A execução integrada com schema real, broker, Worker, Front, ingestão e
  correlação Loki/Tempo ainda não foi realizada; falta ambiente e escopo de
  aplicativo, tenant, ator, chamado e fluxo autorizado. A matriz detalhada dos
  quinze critérios está em `../continuation/VALIDATION.md`.
- A imagem opcional implementada é um SVG derivado do snapshot estrutural
  sanitizado, revisto pelo usuário; não contém pixels da tela original. A
  adequação a uma evidência visual real permanece pendente de validação.
- Último preflight: schema D2 ausente no destino consultado; a natureza de
  homologação e as conexões do Studio não estavam confirmadas e o lançador
  instalado retornou EACCES. Ver `../retomada-20261210/VALIDATION.md`. Nenhuma
  migration foi executada nesta revisão; produção é explicitamente proibida.
- #38 continua pendente de acesso autorizado aos áudios/chunks; nenhum áudio foi
  acessado. Não houve deploy ou merge. Não usar `Closes #89` antes de entrega
  integral comprovada.
