> Registro historico da primeira rodada. A afirmacao de cobertura dos quinze
> criterios nao comprova aceite integral. Matriz vigente e correcoes da retomada:
> [continuation/VALIDATION.md](continuation/VALIDATION.md).

# Validação local — issue #89, 04/12/2026

O texto integral consultado está em [ISSUE.md](ISSUE.md). Esta entrega trata os
quinze critérios de aceite do escopo inicial. Imagem voluntária, snapshot de DOM
e classificação automática da fase enriquecida não foram ativados; a narração
reutiliza a revisão do chamado e uma referência privada, sem outra cópia.

Branch isolada preparada pelo aplicativo:
`codex/task-f8731e06221442f4849a652323d7c4b5`.
HEAD/base consultado: `786a1f0c4e4011b5db4bd58c6e6a5bc587f80d5e`.
As alterações estão no workspace, ainda sem SHA de publicação confirmado.
Nenhum commit/push/merge/deploy pelo terminal. A consulta pública do GitHub está
em [publication-check.json](publication-check.json); não confirma publicação
posterior pelo aplicativo. A investigação #38 foi feita primeiro e continua
[parcial por acesso privado negado](../issue-38/VALIDATION.md).

## Matriz dos critérios

| Critério integral da issue | Implementação e evidência local |
| --- | --- |
| Não iniciar antes da prontidão real | Estado Preparing até API/Worker com exportação OTLP e Collector/Loki/Tempo; confirmação recente e armazenamento da aba. `Readiness_is_required_and_partial_pipeline_names_the_missing_layer`, teste HTTP assinado, recusa de ConsoleJsonl e navegador com Tempo pendente. |
| API aplica D2 imediatamente | Middleware compartilhado autentica/autoriza pelo esquema existente, atualiza e instala antes do Receiver. Teste Kestrel `Valid_session_applies_d2_to_the_real_receiver_and_failure_preserves_business_result`, sem espera pelo polling. |
| Worker atualiza sob demanda | DiagnosticRecordScope na borda do registro, updater compartilhado e contexto Worker gerado. Testes updater/propagação, geração e builds dos seis aplicativos. Não foi executado Worker com banco/broker real. |
| Polling preservado | Padrão 30 s, mínimo 5 s e configurações anteriores preservados; teste de geração da cadência. Confirmações usam o GET existente, sem endpoint de Worker. |
| Normal sem rede nova | Testes de ausência com zero chamadas/instalações e zero bytes alocados em 10.000 chamadas do updater; política com 100 sessões também mede zero bytes em 10.000 avaliações normais. Browser confirma somente a chamada de negócio sem header diagnóstico. |
| Sessão durante navegação na aba | sessionStorage, actor binding, indicador, SPA e reload. Browser confirma ausência em outra aba e preservação da referência ao chamado após expiração. |
| Ações, HTTP e erros correlacionados | Contrato explícito, CRUD/router/apiFetch, causationEventId e quatro IDs técnicos. Browser valida navegação, ação Detail, HTTP 200, resultado invisível, erros e rejeições sem mensagens brutas. |
| Logs/traces com sessão, sem labels de métricas | Logger/OperationalActivity/EvidencePublisher existentes recebem sessão e revisão; marker de retenção existente. Testes HTTP inspecionam evidência e Activity; suites EvidencePublisher/Metrics preservam proteção e labels permitidos. |
| Continuidade na drenagem | Campos standard persistidos em Saga/Step/Inbox/Outbox, identidade/QueueMessage/envelopes e validação por registro. Testes propagação/serialização, isolamento paralelo, lease/expiry e browser com requisição admitida antes de Stop. |
| Encerrar não fecha chamado | Estado da sessão separado; teste de lifecycle/idempotência mantém status do chamado. |
| Manifesto Loki/Tempo limitado | Saga padrão, repositories, consultas escopadas, contagens/TraceIds e limites de linhas/bytes; teste de manifesto/visual e falha parcial. Nenhum corpo de log/span persistido. |
| NeverCapture ausente da coleta automática | Allowlist tipada, sem valores DOM, queries, headers, payloads ou mensagens de erro. Sentinelas clínicas/segredos nos testes de browser, HTTP e publisher; narração somente referência privada após revisão; nenhum snapshot automático. |
| Captura não altera resultado de negócio | Timeout, cache negativo, erros isolados e falso Applied. Browser força 503 de telemetria e erro síncrono do provedor de contexto, mantendo HTTP 200 e resultado da ação; HTTP real cobre falha da política. |
| Concorrência/expiração/limites/isolamento/falha segura | 100 pedidos compartilham um refresh; HTTP/continuação compartilham flight; cancelamento de um waiter não cancela outros; origem não cooperativa é limitada; cota não reinicia com snapshot; isolamento tenant/ator/sessão/24 scopes paralelos e expiração. |
| Problema visual com HTTP 200 | `tests/Front/Central/diagnostic-session.cjs`, Chromium real: API fixture retorna 200/preenche dado clínico sintético em formulário oculto; manifesto recebe `visible:false` causalmente ligado a Detail e ao trace, sem o dado. O teste reproduz a lacuna; não altera a tela de Sessões do negócio. |

## Execuções e limites

Rodada final: **158 testes .NET, 30 testes Node, 12 verificações diagnósticas em
Chromium e quatro regressões de navegador aprovadas; 13 builds de hosts e seis
Studios codegen-only aprovados. Zero falhas finais e zero testes ignorados nas
suítes selecionadas.** Há avisos de compilação, discriminados nos relatórios.
Resumo verificável em [result-summary.json](result-summary.json).

[verification.json](verification.json) registra comandos exatos, exit codes e
contadores TRX das suítes .NET e builds. [front-verification.json](front-verification.json)
e [front-diagnostic.json](front-diagnostic.json) registram os testes do Front.
As regressões adicionais de cache/304 e de credencial Central isolada a partir
da Clínica passaram, mantendo uma troca getMenu e o token do aplicativo intacto.
Nenhum teste foi redirecionado a SQL ou serviços de produção.

Os testes usam repositories/relógio/probes sintéticos; o teste HTTP sobe Kestrel
local com autenticação fixture e Receiver/Logger reais; o navegador usa arquivos
reais do Front e uma API fixture. Eles demonstram contratos e comportamento local,
não transação/locks SQL Server reais nem entrega através de Rabbit/Celery, gateway,
Collector, Loki e Tempo implantados. O SQL permanece exclusivamente no repository;
a migration standard foi validada na geração de DDL e compilação, sem aplicação.
Não foram executados code exchange real, gravação de microfone/celular ou áudio
histórico. `Closes` não deve ser usado para a #38.

Seis Studios executados em modo `--codegen-only`, sem SQL:
[codegen.json](codegen.json). Nenhum dos 12.184 arquivos Custon preexistentes foi
sobrescrito pelo gerador: [custom-preservation.json](custom-preservation.json).
As alterações intencionais nos adapters customizados estão no diff, fora da geração.
[Generation-scope](generation-scope.json) registra a restauração dos pontos de
entrada e hunks herdados alheios à issue, preservando OAuth/MCP, getMenu e a
autorização anterior. A metadata paginada Read/ReadQuery segue o contrato vigente
da Engine. O dicionário bootstrap da Engine conserva somente os novos campos
standard; APS.Cadastros histórico/inativo não foi regenerado como outro aplicativo.

Os seis Compose foram analisados com `yaml@2.8.1`, chaves únicas, sem erro:
[compose-static.json](compose-static.json). Docker CLI não está disponível; isso
não equivale a `docker compose config`, criação de container ou deploy.

Playwright 1.56.1/Chromium e bibliotecas Debian verificadas por SHA-256 foram
preparados em `.artifacts/issue-89`, sem instalação no sistema, mudança de HOME
ou de permissões. [browser-dependencies.json](browser-dependencies.json) identifica
as bibliotecas. As regressões de Ajuda aceitam `PLAYWRIGHT_CHANNEL=default` para
usar o Chromium disponível, preservando o padrão msedge do runner anterior.

## Falhas encontradas e corrigidas

A primeira rodada final não passou: Central 18/19, Shared 40/42. Os dois testes
de alocação mediram 32 e 40 bytes por execução por closures antes do retorno;
foram separados caminhos rápidos sem closures. A terceira falha era a ausência
de JsonConstructor em QueueMessage; corrigida e o round-trip repetido. Evidências
originais em [initial-failures](initial-failures/). A repetição passou Central
19/19 e Shared 42/42; o caso posterior de correlação sem concessão elevou Shared
a 43/43. A prova HTTP de ConsoleJsonl elevou a borda HTTP de 3 a 4 testes.

A primeira tentativa de build com `--no-restore` falhou por assets ausentes
NETSDK1004 nos hosts ainda não compilados deste workspace; os builds foram
repetidos com restore. Duas regressões browser inicialmente falharam pela falta
de libavahi ao selecionar Chromium completo; passaram com o headless instalado.
Erros intermediários anteriores de referência ASP.NET e namespace e uma chamada
HydrateOperationalIdentity com cinco argumentos já foram corrigidos antes da
rodada final. Nenhuma falha foi convertida em skip ou mascarada por permissões.

## Observabilidade e ativação

O contrato de Loki extrai `Data.DiagnosticSessionId`, `Data.TenantId` e
`Data.UserId` do envelope existente, sem labels novas. As consultas Tempo usam
atributos de span. Referências primárias usadas na revisão:
[JSON em LogQL](https://grafana.com/docs/loki/latest/query/log_queries/#json),
[API HTTP do Loki](https://grafana.com/docs/loki/latest/reference/loki-http-api/),
[TraceQL](https://grafana.com/docs/tempo/latest/traceql/construct-traceql-queries/).
A efetividade no pipeline implantado permanece sem homologação nesta tarefa.

Concessões de até 5 s, cotas, retenção, limites da conclusão e roteiro de ativação
estão em [SUPPORT_DIAGNOSTIC_SESSION.md](../../SUPPORT_DIAGNOSTIC_SESSION.md).
A revisão/manifesto não afirma causa automática a partir de HTTP 200. A falha de
pipeline resulta em lacunas explícitas. Fases futuras de imagem/replay não são
anunciadas como implementadas. Sem merge, deploy ou alteração operacional real.
