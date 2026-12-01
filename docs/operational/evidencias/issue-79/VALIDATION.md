# Validacao local — issue #79 — 2026-12-01

Branch: `codex/task-dfdacb60af90415080847626715fd16e`.
Base/HEAD original: `5e842674a3208e404fc87ea4bbcef506dd6466c8`.
Issue #79 e seus comentarios (nenhum), issue #76 e seus comentarios (nenhum),
PR #80, arquivos e comentarios do PR foram lidos via API GitHub somente leitura.
Nenhum comando Git de escrita foi executado. Publicacao em outro PR draft fica
com o aplicativo ao terminar o turno; commit/push/URL ainda nao verificados.

## Execucoes

| Verificacao | Resultado |
| --- | --- |
| OAuth Central ANTES de alterar o MCP operacional | 115 passaram, 2 skips, zero falhas |
| OAuth Central APOS mover/reutilizar runtime | 115 passaram, 2 skips, zero falhas |
| Suite operacional final | 123 passaram, 3 skips, zero falhas; `operational.trx` |
| Tres novos testes isolados, apos corrigir fixture | 3 passaram, zero falhas |
| `node --test scripts/operational/validate-mcp.test.mjs` | 4 passaram |
| `node --test infrastructure.test.mjs` no diretorio agent | 7 passaram |
| `python3 tests/ReleaseAutomation/deploy-bridge.test.py` | 16 passaram |
| Validador Node + `tests/ReleaseAutomation/deploy.test.cjs` | 7 passaram, **1 falhou** |
| `dotnet publish` operacional Release, processor=1, heap=512 MiB, m:1 | Concluiu em `/tmp/issue79-publish`; avisos preexistentes de nullability |
| `git diff --check` | Passou |

Comandos .NET: `dotnet test tests/Central/Yeshua.Central.BusinessMcp.Tests --nologo -v minimal`
e `dotnet test tests/OperationalIntelligence/Yeshua.OperationalIntelligence.Api.Tests --nologo -v minimal`.
A ultima suite operacional adicionou `--logger 'trx;LogFileName=operational.trx' --results-directory docs/operational/evidencias/issue-79`.
Publish usou `DOTNET_PROCESSOR_COUNT=1 DOTNET_GCHeapHardLimit=0x20000000`, `-c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false`.

Falha de deploy: teste `entrada publica atualiza checkout desatualizado pela main
sem selecionar tag`, linha 81. Espera somente `reset --hard`, `clean -fd`,
`pull origin main`; o script da base faz tambem `rev-parse HEAD`. Ambos os arquivos
sao identicos ao HEAD original, confirmado por `git diff --quiet HEAD -- infra/docker/deploy.sh tests/ReleaseAutomation/deploy.test.cjs`.
Nao se trata de deploy real: o teste usa Git e comandos simulados em diretorio
temporario. A falha existente nao foi corrigida aqui para nao misturar o trabalho
sobre esses arquivos no PR #80. A regressao ampla nao esta inteiramente verde.

A primeira tentativa operacional nao compilou por faltar o import de logging no
arquivo movido para o Shared; corrigido. A primeira suite que compilou teve 121
passaram/3 skips/**2 falhas** por JSON sintetico incompleto nos testes novos, antes
de iniciar o host. Corrigido; repeticao isolada e suite final aprovadas. `npm ci`
inicial falhou por cache inacessivel no home; repetido com `--cache /tmp/issue79-npm-cache`
aprovou sem mudar HOME, ACL ou sandbox. Nenhum lockfile foi alterado.

## Cobertura efetiva

Cliente MCP oficial .NET contra listeners locais Kestrel reais, sem bancos ou
provedores reais: descoberta anonima de sete ferramentas e catalogo publico
aprovado; ocultacao de operacao sem PublicMetadata; ausencia de origens/grants;
erros com desafio OAuth por ferramenta; execucao tambem bloqueada no listener
privado sem OAuth; catalogo default vazio; argumentos de credencial/identidade
rejeitados, inclusive aninhados.

Tokens RSA sinteticos reais e JWE do mesmo componente #76: assinatura, issuer,
audiencia, tipo, expiracao, token legado, scope/catalogo ausente, adulteracao de
owner/tenant/client/grant e JWE corrompido. Credencial de destino distinta do bearer
MCP e prefixo `/apps/sample/` confirmado no handler sintetico. A mesma credencial
funciona na primeira chamada em dois hosts novos; cada host nao possui servicos
remotos de identidade/sessao. Um IDelegationRepository que lanca ao ser consultado
permanece registrado para provar que nao ha lookup por chamada. Somente o handler
de entrega do Command recebe I/O de negocio.

Suite #76 existente tambem exercitou emissao/PKCE/consentimento/refresh/revogacao,
getMenu, autorizacao do destino e requests com backends de autorizacao bloqueados.
As regressoes operacionais existentes exercitaram tools administrativas, isolamento
por porta/loopback, headers falsificados e continuidade de tarefas. Testes de
infraestrutura conferiram Compose, listeners e configuracao privada/tunel. Os
arquivos McpAccessPolicy, McpTunnelWorker, Compose Shared e deploy.sh permanecem
identicos a base. Nao houve conexao ao tunel real.

## Limites e proxima etapa

Dois skips Central exigem Nginx opt-in. Tres skips operacionais: Nginx opt-in,
SQL indexado opt-in e probe nativo Codex opt-in. Docker e Nginx nao estao instalados
neste executor; nao foi feito build Docker nem teste da imagem/container. Publish
.NET nao comprova o runtime da imagem. Nao houve SQL Server, filesystem/ACL real,
Windows, OAuth real de producao, login humano, alteracao de servico ou deploy.

PR #80 permanece aberto e nao integrado no HEAD consultado
`702f58afc1efe548992f289ea15162ffd008322a`. Nao impede testes locais, mas a ativacao
OAuth futura depende de revisar essa entrega e homologar #76 separadamente.
Catalogo de operacoes real continua fechado; perfil OAuth nao foi ativado no host
operacional. Compatibilidade da UI ChatGPT e da audiencia canonica com o alias
operacional permanece **nao homologada**. Nao aceitar audiencia alternativa como
fallback nem executar testes sinteticos/descartaveis em producao.

[Decisao, configuracao e limites](../../UNIFICACAO_MCP_OAUTH.md).
[Lista de arquivos alterados](changed-files.txt).
