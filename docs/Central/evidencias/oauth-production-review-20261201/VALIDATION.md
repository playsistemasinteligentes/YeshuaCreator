# OAuth — revisão operacional de 2026-12-01

## Continuidade: ordem corrigida, revisão do PR #80

O operador substituiu a autorização operacional anterior: **não executar deploy
nem merge**. Esta continuidade apenas revisa a alteração e os testes, prepara
as evidências e deixa a publicação da branch pelo mecanismo do aplicativo.
As instruções operacionais/rollback mais abaixo são documentação para eventual
ordem futura; não são etapas autorizadas para esta continuidade.

[Consulta à API GitHub](pr80-review/remote.json), em 2026-12-01 12:20:23 UTC:
[PR #80](https://github.com/playsistemasinteligentes/YeshuaCreator/pull/80)
aberto, draft, merged=false, mergeable=true e mergeable_state=clean.
Head remoto `2dedf16382dfeb3f67d9e7648e3212e2487937db`, igual ao HEAD local,
na branch `codex/task-482b7b68f67043f98b9f3a5c5e6a5fb3`.
Base main `5e842674a3208e404fc87ea4bbcef506dd6466c8`.
Isso confirma a publicação do incremento anterior, antes não verificada.
Não havia reviews, check-runs ou commit statuses publicados. O status agregado
`pending` com zero statuses não representa uma execução CI em andamento nem
aprovação CI. Mergeability clean também não é aprovação de revisão/merge.

Revisão do diff completo contra a base: mudança de runtime limitada à preparação
da rota dentro da entrada oficial, sem novo executor/provider de segredo ou
mudança de autenticação. Exportação do loader continua disponível por include-shared
nos alvos da entrada pública. Enabled ausente/false não ativa OAuth; true depende
do HTTPS preparado; falhas tratadas não revelam o JSON. A função não abre SQL,
registra clientes nem altera catálogos. Não foi encontrada outra correção
necessária no código nesta continuidade.

`git diff --quiet <base> HEAD` confirmou ausência de alterações em
`src/OperationalIntelligence`, diretório operacional Shared, Compose Shared e
rota `30-operational-intelligence.conf`. As verificações locais não acessam nem
reiniciam MCP/túnel reais. Sua preservação permanece obrigatória.

Os testes reexecutados e seus resultados estão registrados em
[resultados da revisão](pr80-review/tests.json). Permanecem pendentes integração
positiva de filesystem/ACL real, Windows/Compose e homologação OAuth com perfil,
cliente/redirect, instância/base e tenant/ator explicitamente identificados,
incluindo consentimento humano. Os três erros ambientais físicos anteriores
continuam não resolvidos; não foram reclassificados como aprovação virtual.
Essas pendências não autorizam deploy ou operação real e não impedem revisar a
correção local da rota. Nenhuma sondagem de produção foi repetida nesta continuidade.

Alterações deste turno: esta seção, checkpoint de `AGENTS.md` e evidências de
consulta/testes sob `pr80-review/`. Sem mudança adicional de runtime/testes.
O commit/push destas novas evidências será responsabilidade do aplicativo após
o turno e **ainda não foi verificado**. O SHA acima não inclui estes arquivos
novos; não foi alegado um SHA futuro. Sem commit/push/merge/deploy pelo terminal.

## Registro da implementação e primeira validação

Task `482b7b68f67043f98b9f3a5c5e6a5fb3`, branch preparada
`codex/task-482b7b68f67043f98b9f3a5c5e6a5fb3`.
Base confirmada: `5e842674a3208e404fc87ea4bbcef506dd6466c8` (versão 1.0.25).
Não houve recuperação/reexecução da task anterior indisponível.

**Resultado:** correção local da reconciliação da rota OAuth e testes concluídos.
OAuth de produção continua sem homologação: as rotas públicas sondadas retornam
404. Sem perfil efetivo, cliente autorizado identificado ou ferramenta de deploy
anunciada nesta sessão, não houve ativação, migration, registro de cliente,
consentimento, emissão/refresh/revogação real ou operação de negócio.
Na primeira etapa, a autorização para revisar/corrigir/testar/deployar foi considerada;
essas lacunas são de acesso/evidência, não um pedido de repetir a autorização.
Git de escrita e deploy pelo terminal foram expressamente proibidos nesta task.
Naquela etapa, commit/push/PR pelo aplicativo ainda não estavam verificados.
A continuidade acima confirma o PR e SHA então publicados.

## Configuração e correção mínima

O caminho existente permanece `credentials.json` → `credentials.py export` →
`YESHUA_CENTRAL_AGENT_OAUTH_JSON` → Compose `AgentOAuth__ProfileJson` →
`AgentOAuthOptions` na Central. Não há outra fonte de segredo.

O código já exige issuer HTTPS raiz, resource `/business/mcp` na mesma origem,
clientes públicos pré-registrados, redirects HTTPS exatos, RSA privada de pelo
menos 2048 bits e IPs explícitos em KnownProxies. Usa PKCE S256, consentimento,
refresh rotativo, revogação de renovação e JWT de até cinco minutos. O registro
de clientes e o DDL são explícitos; não executam no startup normal.

Lacuna confirmada no deploy versionado: `Enabled=true` era exportado para a
Central, mas nenhuma etapa reconciliava `15-agent-oauth.conf.disabled` para a
rota ativa. A documentação exigia uma ativação manual. Não atribuímos a essa
lacuna, isoladamente, a causa do 404 observado no servidor.

`prepare_agent_oauth_routes`, dentro da entrada oficial `infra/docker/deploy.sh`,
agora usa somente o perfil já exportado. Booleano true copia o template apenas
após HTTPS validado pela preparação existente; perfil ausente/false remove
somente `15-agent-oauth.conf`. JSON/Enabled inválido, ausência de HTTPS ou template
falham antes de alterar essa rota. Erros não imprimem o JSON/chave privada.
Não há DDL, registro de clientes ou geração de chaves nessa função.

MCP operacional, policies de porta/conexão, ferramentas públicas/privadas,
serviço operacional, túnel, Compose e template Nginx não foram modificados.
Não se unificaram os MCPs. A estratégia de três ferramentas de negócio públicas
na descoberta, com executor exigindo OAuth e autorização usuário/tenant/operação,
permanece futura. Hoje `/business/mcp` inteiro continua exigindo OAuth; o catálogo
real permanece vazio. Não houve alteração de autorização para antecipar esse plano.

Também foi corrigida uma expectativa desatualizada do teste da entrada de deploy:
a leitura existente `git rev-parse HEAD`, usada na observabilidade, não constava
da sequência esperada. O primeiro ensaio teve 3 aprovações/1 falha; após incluir
essa leitura na expectativa exata, os quatro passaram. Nenhum comando Git real
de escrita foi executado pelos testes: a fixture usa um binário Git simulado.

## Estado público e limites do ambiente

[HTTP/DNS/TLS](http.json), coletado em 2026-12-01 a partir de 12:10:45 UTC:

| Verificação | Resultado real |
| --- | --- |
| DNS `playsis.com.br` | `69.164.247.138` |
| TLS com cadeia/nome verificados | TLS 1.3, certificado 21/10/2026–19/01/2027 |
| Discovery RFC 8414, OIDC, RFC 9728 e `/.well-known/jwks` | HTTP 404 |
| `GET /oauth/authorize`, `GET /business/mcp` | HTTP 404, sem desafio OAuth |
| `POST /oauth/token`, `POST /oauth/revoke`, formulários vazios | HTTP 404 |
| `GET /operational/health` | HTTP 200 |

Os probes não usaram credenciais nem seguiram redirects. As requisições vazias
não validam code exchange, refresh ou revogação. O 404 não prova Enabled=false,
ausência de tabelas/permissões ou causa específica no Nginx. Não se inspecionaram
`nginx -T`, perfil do container Central, IP efetivo do proxy ou certificado no host.

[MCP público](public-mcp.json): initialize HTTP 200, initialized 202, tools/list
200; exatamente `yeshua_health`, `yeshua_explorer`, `yeshua_app_explore` e
`yeshua_source_search`. Repetido com bearer deliberadamente inválido e headers
forwarded forjados: mesmo catálogo, nenhuma ferramenta administrativa anunciada.
Nenhuma chamada de ferramenta mutável/negativa de mutação foi feita em produção.

[Ambiente](environment.json): `AgentOAuth__ProfileJson` e seletor privado ausentes
no processo desta task; acesso ao caminho privado padrão retorna PermissionError.
Não se inferiu o perfil da Central a partir desse processo. Enabled, issuer/resource,
clientes, redirects, RSA e permissões reais continuam **não verificados**.
Sem Docker/socket/Nginx de host, nem ferramenta `yeshua_deploy` anunciada.
As ferramentas conectadas de saúde, storage e métricas responderam; saúde informou
MCP/Loki/Tempo/Prometheus healthy antes e depois dos probes. Isso comprova uso das
consultas privadas disponíveis, não a integridade de todas as ferramentas, das
mutáveis, nem reconexão/restart do túnel. Nenhuma configuração do túnel foi tocada.

## Verificações executadas

| Verificação | Resultado |
| --- | --- |
| Central/OAuth/MCP, primeira execução TestServer | 115 passaram, 2 skips de gateway, 0 falhas |
| Central/OAuth/MCP, execução completa TLS/Nginx | **117 passaram, 0 skips, 0 falhas** |
| Operacional, McpCompatibilityTests + McpOutputContractTests com Nginx | **13 passaram, 0 skips, 0 falhas** |
| Nova preparação da rota OAuth | **5 passaram** |
| Orquestração gateway/Presença, dois métodos selecionados | **2 passaram** |
| Ponte de deploy existente | **16 passaram** |
| Entrada oficial de deploy, final | **4 passaram**; falha inicial descrita acima |
| Validador MCP, testes Node | **4 passaram** |
| Perfil privado OAuth | **3 passaram** |
| Contrato shell do loader | **PASS**, exit 0 |
| Loader amplo, modo virtual explícito | 91 executados: **84 passaram, 7 skips**, 0 erros |
| test_fixture_security, filesystem físico | **2 passaram, 3 erros ambientais; NÃO APROVADO** |
| `bash -n infra/docker/deploy.sh`, `git diff --check` | passaram |

[Resultados individuais .NET](tests.json), [loader virtual](private-virtual.txt),
[falha física](private-physical-failed.txt),
[falha inicial do teste de deploy](deploy-entry-initial-failed.txt),
[deploy final](deploy-entry-final.txt), [ponte](deploy-bridge.txt),
[validador MCP](mcp-validator.txt).

Os três erros físicos são criação de fixture em `/home/agent` somente leitura.
As duas negativas físicas de checkout e ancestral temporário inseguro passaram,
inclusive no modo virtual. Não houve alteração de HOME, ACL/permissões do host
ou loader para forçar aprovação. Skips: seis Windows e um Compose ausente.
Filesystem positivo real, ACL Windows e Compose continuam sem cobertura nesta rodada.
Build .NET emitiu warnings legados de nulabilidade e aviso do test SDK sobre
VSTEST_ARTIFACTS_DIRECTORY; nenhuma falha de compilação.

Nginx 1.22.1 foi extraído somente em `/tmp/oauth-nginx`, sem instalação/reload de
sistema. Pacote Debian `1.22.1-9+deb12u9`, URL/checksum já fixados na
[evidência anterior](../issue-76-gateway/environment.json), SHA-256 novamente
conferido: `4e7b52f8b31f26d77ffb5c427c41e36223e81b047242ecfa8dc1d7f939734885`.
Certificado efêmero com pin/nome verificado e upstreams sintéticos loopback.

As suítes cobrem discovery/JWKS, authorize, consentimento negar/autorizar/CSRF,
PKCE S256/verifier incorreto, token/replay, refresh/replay/reinício, revoke,
isolamento de titular/tenant/cliente, catálogo removido, assinatura/audience/tipo/
expiração inválidos, credencial protegida/prefixo adulterados, headers grandes e
compatibilidade pública/privada operacional. SQL de protocolo usa SQLite sintético;
o teste do DDL SQL Server apenas gera/inspeciona as quatro tabelas oficiais,
sem conexão. Nada disso comprova migrations/permissões SQL reais.

[Prova zero I/O](zero-authorization-io.json): primeira chamada e demais chamadas
MCP completam com zero comandos/conexões SQL, zero leituras Central e zero getMenu
adicionais depois da emissão, com dependências bloqueadas **somente no fixture**.
Quatro entregas de negócio sintéticas, sem aplicativo real.
[Microbenchmark](local-authorization-cost.json) mede CPU local, não latência/SLO
de produção. Nunca interromper dependências reais para repetir essa prova.

## Continuação e rollback sem comprometer a operação

Antes de executar publicação operacional, obter pelo mecanismo autorizado a
configuração efetiva sanitizada da Central: Enabled, issuer/resource, client_id,
redirects, apps, IPs KnownProxies e presença/tamanho/key-id público da RSA, sem
imprimir chave, bearer, refresh, verifier ou conexões SQL. Conferir arquivo 0600,
ancestrais privados e manutenção das chaves existentes. Identificar instância/base
Central e tenant/ator de teste antes de qualquer SQL; não criar SQL separado.
Nenhum SELECT, DDL ou registro real foi feito nesta task.

Confirmar as quatro tabelas/permissões e cliente pelo processo existente, sem
EnsureCreated/startup migration ou concessão implícita. Se faltar DDL, aplicar
somente o aditivo revisado na base explicitamente confirmada e com backup;
nunca redirecionar suítes descartáveis à produção. Revalidar versão, orçamento de
headers e confiança do proxy na configuração instalada, sem desabilitar TLS.

Publicar primeiro pelo aplicativo e verificar SHA/PR; não presumir que finalizar
o turno publicou. O deploy existente segue a main, não o PR em rascunho.
Somente a ponte oficial autorizada pode publicar o destino pertinente: ela baixa
a entrada oficial main via curl/pipefail e executa o alvo allowlisted. Nesta
sessão não foi anunciada essa ferramenta; não usar shell, SSH alternativo, cópia
de fontes ou acesso Docker para contornar sua ausência.

**Risco a resolver antes do deploy:** o alvo `central` existente também executa
Shared, inclusive reconciliação do serviço operacional, e a preparação pode
reconciliar a política de cache do daemon. A alteração local não amplia esses
efeitos, mas não há estado efetivo/diff para garantir que o próximo deploy
preserve integralmente o MCP/túnel. Não rodar `all`/`shared` para tentar eliminar
o 404. Interromper antes de qualquer mudança real se houver recriação/restart ou
outro efeito incompatível com a preservação exigida pelo operador.

Guardar previamente a revisão/imagens/configuração aprovada e backup privado pelo
procedimento existente, sem exportar segredos para esta evidência. Se a ativação
OAuth falhar, desativar somente AgentOAuth no mesmo arquivo privado e reconciliar
pelo fluxo oficial após conferir seus efeitos: a nova preparação remove apenas
a rota OAuth. Fazer `nginx -t` antes do reload e conferir HTTP/MCP público e
consultas privadas contra o baseline. Não reiniciar o operacional/túnel como
tentativa de reparo. Não apagar tabelas/concessões ou girar chaves no rollback.
JWTs já emitidos conservam janela residual máxima de cinco minutos; desativação
não desfaz operações aceitas. Rollback de código exige reversão revisada/publicada
na main pelo fluxo autorizado; o deploy atual não seleciona SHA/tag arbitrários.
Esse procedimento foi revisado documentalmente, **não ensaiado no host**.

O cliente/redirect/tenant/ator autorizado foi solicitado sem segredos e não foi
identificado até esta evidência. Consentimento humano e fluxo real continuam
pendentes. Após desbloqueio, validar apenas protocolo e descoberta autorizada,
com titular presente para consentir; não executar Commands reais. Escopo adicional
para getMenu/sessão e dados de teste deve ser explícito. Outra identidade/tenant
real não deve ser sondada para reproduzir as negativas já cobertas sinteticamente.

## Disco: contexto somente leitura

`yeshua_storage_usage({})`, consultado às 12:08:24 UTC: collectedAtUtc
12:01:51 UTC, idade 392 s, isStale=false, status=partial. Host e docker-files
timedOut=true; Docker status=unavailable/timedOut=true; demais seções completas.
Nenhuma seção truncada. Relatório: 87,17% de ocupação, aproximadamente 20,3 GB
disponíveis. Não somar escopos sobrepostos nem inferir causa pelas seções parciais.

[Métricas OTEL](disk-metrics.json), consulta do painel versionado: raiz de 82,72%
a 84,23% entre aproximadamente 11:11 e 12:11 UTC. A primeira tentativa com nomes
node_exporter retornou HTTP 200 sem séries; a consulta foi ajustada aos nomes
OTEL existentes. Relatório e métrica têm instantes/denominadores diferentes
(reserva de filesystem); não representam a mesma porcentagem. Não houve limpeza.
