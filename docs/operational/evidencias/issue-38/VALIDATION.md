# Investigação #38 — 03/12/2026

Refs #38. Investigação parcial: causa inconclusiva por falta de acesso ao áudio.

Issue integral lida por GET público da API GitHub em 03/12/2026, sem comentários:
https://github.com/playsistemasinteligentes/YeshuaCreator/issues/38.
Base local: `786a1f0c4e4011b5db4bd58c6e6a5bc587f80d5e`, branch isolada
`codex/task-f8731e06221442f4849a652323d7c4b5`.

## Evidência observada

`private-file-access.json` registra `PermissionError`/errno 13 ao consultar os
originais 5 e 6 e a pasta pending_merge do upload 5, tanto pelo caminho informado
em /root/YeshuaStorage quanto pelo volume /storage. Isso **não comprova ausência**.
Não foi possível medir tamanho real, SHA-256, duração, integridade do contêiner,
sequência dos chunks ou fala audível. Nenhuma cópia, reprodução, transcrição nova,
alteração de permissões ou exportação de áudio foi realizada.

Uma consulta SELECT parametrizada pelo MCP, limitada aos uploads/sagas 5 e 6 do
tenant 1 e EntityType ChamadoSuporte, comparou os textos no servidor sem retornar
payloads. `database-comparison.json` contém os metadados sanitizados: ambas as
sagas concluídas, um processamento do step, nenhum retry, FileSize=0 em ambas.
Os textos persistidos coincidem com os dois resultados descritos na issue.
Uploads concluídos às 10:01:31.417Z e 10:02:01.327Z, equivalentes a
07:01:31 e 07:02:01 de Brasília. Essa consulta não comprova a fala original.

O código atual usa chave segregada central/tenant/upload, monta chunks por índice
e envia o arquivo pelo adaptador compartilhado; o step lê o texto retornado pelo
provedor. A existência desse caminho no SHA local não prova sua execução nem
equivalência ao SHA histórico de produção `16d555d4579203ef85d8e3a44b1f45edf9c312a6`.
FileSize zerado nas duas gravações não demonstra arquivo vazio ou causa da
divergência. HTTP 200 do provedor é informação histórica da issue, não prova
renovada neste turno e não atesta fidelidade da transcrição.

## Verificação e continuidade

Executado: `dotnet test tests/CQRS/Yeshua.Central.CQRS.Tests.Integration.Api.Smoke/Yeshua.Central.CQRS.Tests.Integration.Api.Smoke.csproj --filter FullyQualifiedName~HelpSupportTests`.
Resultado: **8 passaram, 0 falharam, 0 ignorados**. São testes locais com destinos
simulados; não validam o áudio histórico. Não houve correção especulativa.

Para concluir, um operador com acesso já autorizado ao volume privado deve medir
e ouvir uma cópia privada dos originais, comparar hashes/tamanhos e contiguidade
dos chunks, e informar apenas a conclusão técnica sanitizada. Preservar os
originais e as permissões. Se os arquivos tiverem sido removidos, registrar a
evidência observável, sem atribuir retrospectivamente causa ao gravador ou à IA.
A issue permanece aberta. Não houve deploy, merge ou postagem no GitHub.

Retomada em 04/12/2026: branch e SHA base preservados, issue integral relida,
sem comentários remotos. `private-file-access-20261204.json` confirma novamente
errno 13 para ambos os originais e ambas as pastas pending_merge, pelos dois
caminhos. O bloqueio continua; não foi tentado contorno de permissões.
