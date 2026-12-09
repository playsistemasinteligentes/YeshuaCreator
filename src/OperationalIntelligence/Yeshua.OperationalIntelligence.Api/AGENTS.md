# Contexto Para Agentes Da Operational Intelligence API

- Studio no agente (2026-12-09): o leitor privado existente deriva somente
  conexoes SQL de Apps e da autorizacao Central, em memoria, quando
  AgentDevelopment.Enabled estiver habilitado. Compose repassa a projecao ao
  processo de desenvolvimento workspace-write; observe, login e Git nao a herdam.
  `python3 infra/private/credentials.py studio --target <app>` gera codigo sem SQL
  e fixa Source no checkout atual. `--studio-mode database` usa o Studio existente
  com --database-only e exige ordem explicita, conexoes completas e destino
  confirmado, incluindo a projecao Central. Nao abre credentials.json como agent,
  nao muda ACL, nao cria outro cofre, SQL users, GRANTs ou DDL no startup. A
  projecao e acessivel ao agente administrativo autorizado; nao imprimir/conservar
  segredos nem inferir autorizacao de migration por sua mera disponibilidade.

- Login OAuth comum nao depende de datacenter.administrar, mesmo quando o cliente
  pede datacenter:admin. Escopo nao concede direito: somente a Central emite o
  claim global conforme a concessao atual. MCP administrativo exige o claim e,
  no OAuth, o escopo. Token autenticado com escopo mas sem direito recebe negacao
  sem novo desafio de login; sem autenticacao/consentimento, manter o desafio.
  Revogar a concessao retira o claim nas emissoes/renovacoes seguintes sem bloquear
  a sessao comum. Revogar o consentimento OAuth inteiro continua bloqueando refresh.
  APIs de aplicativos autorizam suas operacoes; o listener interno 5729 permanece.

- Em 2026-12-04, o despacho de negocio passou a executar localmente o receiver/sender compartilhados. UnifiedBusinessExecutor autentica o bearer da Central e usa a sessao emitida, sem chamada HTTP intermediaria a /yapi/agents/execute. getMenu e operacoes vao diretamente ao app; permissoes continuam no destino. Publico/privado usam o mesmo caminho e catalogo. Nao reemitir tokens nem acrescentar filtros de aplicativo, modulo ou funcao.

- Migrations sao exclusivas do executavel separado Yeshua.OperationalIntelligence.Migration, chamado pelo deploy Shared antes da API. O startup HTTP nao cria banco nem aplica DDL. API e migrador sao publicados em diretorios separados na mesma imagem; o migrador reutiliza recursos SQL e o ledger existentes, sem iniciar agentes ou MCP.

Este projeto expoe o indice de engenharia reversa e os bundles de codigo-fonte
para aplicativos Yeshua e sistemas legados.

- Organizacao aprovada em 2026-12-02: existe um unico MCP, endpoint e catalogo.
  Quem executa autoriza. Ferramentas locais protegidas executam diretamente no
  modulo MCP e usam um unico McpAccessPolicy para validar token da Central e
  a concessao datacenter.administrar. Publicas nao exigem login. A rota generica
  /api/operations/{nome} e o cliente HTTP de retorno ao mesmo processo foram
  removidos. Rotas HTTP anteriores conservam seu papel e reutilizam o mesmo
  verificador quando protegidas, sem passar pelo MCP por HTTP.
  A Central emite a permissao no token convencional e, quando consentida, no
  OAuth. Perfil Admin de tenant nao concede esse direito. O JWT convencional
  usa o formato e a validade do login existente; OAuth conserva sua janela de
  5 minutos. Revogacao impede novas emissoes; tokens ja emitidos seguem validos
  ate sua propria expiracao. O listener local confiavel 5729 permanece para o
  agente interno; headers externos nunca simulam esse acesso.
  Operacoes de aplicativos passam sem filtro administrativo no MCP. A Central
  conserva o fluxo de sessao existente e o getMenu dos apps pode emitir seu
  proprio token, que e utilizado literalmente. Ninguem no MCP reconstrui,
  concatena ou reassina tokens, nem decide permissoes de negocio. A base da
  API Central vem do catalogo revisado, preservando /apps/central/.
  Nenhum novo MCP, container, banco ou mecanismo de autenticacao foi criado.
  Esta decisao substitui a ponte HTTP interna e os filtros descritos abaixo.

Tambem hospeda a ponte administrativa `AgentTasks`, autorizada em 2026-10-23,
no mesmo processo/container dos agentes. Entradas MCP usam o SDK oficial e
ficam em Modules/Mcp. O MCP remoto unificado anuncia todas as 24 ferramentas.
Seis consultas sao anonimas; negocio conserva a sessao oficial dos aplicativos.
As 17 administrativas exigem token da Central com permissao global; OAuth usa `datacenter:admin` e a concessao global
`datacenter.administrar` da Central. O listener local 5729 permanece confiavel
para o agente interno, sem depender de tunel; cabecalhos nao promovem conexoes.
O provider privado pode desligar o tunel com `McpTunnel.Enabled=false` e seu
loader deixa de exportar Id/ApiKey quando desligado. Nao apagar os logins Codex,
Git, workspaces ou tarefas ao fazer essa mudanca. Rotas HTTP de investigacao
runtime e escrita de politica usam o mesmo `McpAccessPolicy` por filtro.
O endpoint publico inclui yeshua_health, yeshua_explorer
e yeshua_app_explore, alem de yeshua_source_search. A issue #79 acrescenta
as tres tools yeshua_business_applications/operations/execute: descoberta anonima
dos contratos HTTP publicados, exceto exclusoes explicitas; o MCP autentica a sessao emitida pela Central, inclusive no listener privado. Catalogo em
Infrastructure.Shared/Custon/BusinessMcp/Catalog, gerado pelos contratos nativos
da Engine no build oficial, sem consumir Swagger. OpenAPI e apenas o formato do
artefato estatico existente. Todas as operacoes HTTP publicadas entram por padrao, exceto
ExcludeFromAgents() explicito na DSL; nao ha exclusoes iniciais. CRUD, consultas,
operacoes anonimas e multipart aparecem no mesmo catalogo. Descoberta e paginada,
com query/operation/offset/limit e next.arguments. Novos contratos
entram pelo exportador nativo da Engine, sem lista manual no MCP. Nao confundir
catalogo de contratos com apps indexados ou confirmacao de saude. Execucao desabilitada
sem o mesmo perfil privado/root da Central. Reutiliza receiver/sender do
Infrastructure.Shared da Central, sem consulta de autorizacao por operacao;
consultas runtime/banco e yeshua_task_send/yeshua_task_read exigem a concessao
administrativa no acesso remoto. Headers de proxy nao autorizam acesso.
O protocolo registra pedidos/respostas pelo
repository no banco operacional; sessoes/tokens internos das CLIs nao vao para
SQL. Nao adicionar SQL aos receivers nem criar outro banco de estado.
Explorer ensina a IA a escolher consultas e formar entendimento por evidencias;
nao e um manual pre-resumido de cada app nem executa investigacoes. O texto publico
unico fica em Documentation/Explorer.md, embutido no binario e compartilhado por
GET /explorer e MCP. Nao incluir fontes privadas, dados ou configuracoes nesse
documento. Distinguir ferramentas existentes, lacunas e planos futuros.
Por decisao explicita de 2026-10-30, SourceSearch entrega trechos de fontes/DSL
indexados ao agente externo, sem nova camada de permissao por papel. O mesmo
core atende MCP e GET/POST /api/source-context/search. next.arguments conserva
application/version/buildId e filtros. Comecar por applications/builds, depois
DSL/metadados e fontes; screen/action sao pistas textuais, nao um grafo funcional.
O mesmo next devolve url absoluta pronta para GET, montada com a base canonica
OperationalIntelligence:PublicBaseUrl, nunca com Host/headers do chamador.
Limites sao de volume e pertinencia; nao ha leitura de Git/disco em fallback.
Os contratos de saida MCP sao estaticos e ficam em McpOutputSchemas.
`yeshua_deploy` segue o mesmo `McpToolRegistry`/`McpAccessPolicy` das demais
ferramentas administrativas: OAuth administrativo no acesso remoto ou o listener
local confiavel do agente. Descobrir a ferramenta nao autoriza sua execucao.
Nao criar approvals por requestId, segunda autenticacao ou confirmacao adicional.
Command/Receiver chama somente o deploy.sh por SSH com comando forcado, sem
socket Docker ou orquestracao propria. `requestId` deduplica e consulta recibos;
estado incerto nao repete execucao. Configuracao tecnica e recibos/logs privados
do host: `infra/deploy-bridge/README.md`. Por decisao explicita de 19/11/2026,
a instalacao Shared pode ativar essa ponte pelo opt-in Deploy.Enabled do provider
privado. MCP e Codex continuam na mesma unidade administrativa confiavel, sem
promessa de isolamento entre eles nem novos containers nesta frente.
`yeshua_storage_usage` e privada e somente leitura: entrega metadados do relatorio
fixo `/host-diagnostics/disk-usage.json`. Nao aceita caminhos/comandos e nao executa
limpeza. A leitura pela API evita depender de shell. Comandos do agente usam o
perfil especifico e o executor Codex nativo por stdio documentados em
infra/Shared/DockerCompose/operational-intelligence/security/README.md.
Os next.arguments omitindo filtros nulos devem ser validos no schema de entrada.
Nomes qualificados de stack traces podem omitir a assinatura dos parametros;
a busca deve reconhecer a declaracao sem confundir prefixos parciais.
O ciclo de validacao em scripts/operational separa fixtures locais, consultas MCP
reais e avaliacao por agente isolado. Mutacoes de tarefas/autenticacao nao sao
executadas automaticamente na producao para validar uma consulta. Nao anunciar
teste de plugin instalado ou de voz como homologado pelo ensaio isolado.
Alteracoes Git e tarefas continuam no caminho administrativo autorizado.
`yeshua_app_explore`/GET `/explorer/apps` leem somente o catalogo do Front e
arquivos publicos de telas explicitamente permitidas. Nao sao proxy de URLs ou
endpoints: sem cookies, headers do chamador ou redirects. Fontes de interface
nao provam regras do servidor, autorizacao ou estado de uma conta.
`yeshua_task_read` inclui numeros validos somente para a lista apresentada e
`activeExecution`; a selecao fica na conversa do cliente, nunca globalmente.
`yeshua_agent_restart` e outra mutacao administrativa privada, explicitamente
autorizada: exige confirmacao e o par exato taskId/requestId da ordem ativa.
Interrompe o processo e persiste Cancelled/ManualCancellation, sem replay, limpeza de sessoes,
restart de container ou controle Docker. API morta exige recuperacao pelo host.
`yeshua_codex_status` e `yeshua_codex_auth` mediam toda a autenticacao do operador
pelo mesmo MCP privado. Somente account RPCs permitidos usam app-server local
por stdio; nao publicar o Codex em rede nem receber senha/tokens. Claim/execucao
e troca de autenticacao sao mutuamente exclusivos. Durante login, ordens ficam
Queued; falha/cancelamento/logout nao reutilizam a conta anterior silenciosamente.
Um unico CODEX_HOME preserva historico local entre logins; thread de task nao
pode mudar. Sessao ausente bloqueia a continuacao sem nova conversa automatica.
Homologacao real entre contas e obrigatoria antes de prometer continuidade.
O marcador tecnico de reautenticacao no home e volatil, sem credenciais nem
estado de negocio. Nao criar tabela/cofre de contas ou copiar tokens para SQL.

Tambem hospeda o modulo `OperationalControl`, que mantem em memoria a politica
central de logging. A configuracao fornece o baseline; overrides temporarios
sao aplicados por API e se perdem com seguranca quando o processo reinicia.
Aplicativos consultam
`GET /api/operational-control/{application}/{environment}` e mantem um snapshot
local. Aplicativo e ambiente formam a identidade da politica. O modulo nao
persiste politicas no banco de engenharia reversa.

O `RuntimeContextCollector` consulta o Loki pelo provider existente e entra no
orquestrador quando `sources` contem `runtime` ou quando a requisicao informa
ambiente, periodo ou alguma identidade operacional. A consulta e limitada por
`Mcp:MaxTimeRangeHours` e `Mcp:MaxLimit`; indisponibilidade do Loki retorna
aviso e nunca chama os aplicativos.
Quando referencias de conhecimento estao habilitadas, o coletor usa a versao e
o commit dos rotulos do Loki para selecionar o snapshot indexado e reaproveita
o resolvedor `log -> fonte` do MCP. O bundle deve manter fatos runtime,
inferencias de fonte e lacunas em secoes separadas.

## Chamadas Diretas Pelo Agente

Quando o usuario solicitar uma investigacao, uma consulta de contexto ou a
geracao de um bundle, o agente deve realizar diretamente as chamadas HTTP desta
API. Nao orientar o usuario a operar o Swagger quando a chamada puder ser feita
pelo proprio agente.

Fluxo padrao:

1. Consultar GET /api/health.
2. Quando aplicativo ou versao precisarem ser confirmados, consultar
   GET /api/applications e GET /api/applications/{application}/builds.
3. Para diagnostico estruturado, usar POST /api/investigations.
4. Para contexto compacto, usar POST /api/investigations/context.
5. Para explorar fontes, preferir yeshua_source_search ou GET/POST
   /api/source-context/search, preservando o snapshot e lendo snippets/next.
   POST /api/investigations/context/bundle permanece como compatibilidade para
   pacotes completos; nao e o caminho padrao da exploracao incremental.
6. Para agentes compativeis com MCP, usar POST /mcp com `tools/list` e
   `tools/call`. As tools iniciais sao `yeshua.health`,
   `yeshua.errors.query`, `yeshua.logs.query`, `yeshua.traces.query`,
   `yeshua.metrics.query`, `yeshua.source.search`,
   `yeshua.logs.source_context`, `yeshua.observability.dashboards.list` e
   `yeshua.observability.dashboard.get`. Quando uma consulta SQL operacional for
   necessaria, usar `yeshua.database.select`, que aceita somente conexoes
   nomeadas configuradas no servidor e consultas SELECT/CTE.
   Quando o usuario pedir logs com contexto, preferir
   `includeKnowledgeReferences=true` em `yeshua.logs.query` ou
   `yeshua.errors.query`. Usar `yeshua.logs.source_context` quando ja houver um
   log especifico em maos e for preciso resolver suas fontes depois.
7. Ler o resultado retornado e responder ao usuario; nao limitar o trabalho a
   informar a URL ou o comando HTTP.

O endereco local padrao e http://localhost:5728. Se ele nao responder,
verificar se ja existe outra porta configurada ou uma instancia em execucao
antes de iniciar outro processo. Informar ao usuario somente o bloqueio
concreto que impedir a chamada.

## Parametros E Evidencias

- Usar a pergunta do usuario como question.
- Usar BusinessRule para entendimento de regras, ChangeImplementation para
  planejar ou implementar mudancas, BugDiagnosis para erros,
  Architecture para estrutura e Full somente quando necessario.
- Informar field, class, function, file e line quando esses dados estiverem
  disponiveis.
- Se a versao nao for informada, confirmar a versao indexada apropriada em vez
  de inventar uma.
- O bundle representa um snapshot confirmado armazenado no banco. Nao confundir
  esse conteudo com a working tree atual.
- Respeitar ownership, editable e sourceOfTruth ao sugerir alteracoes.
- Evidencias TEXT_REFERENCE selecionam fontes candidatos, mas nao provam
  semanticamente leitura ou escrita.
- Ferramentas MCP de consulta continuam somente leitura. A ponte administrativa
  de tarefas permite pedidos idempotentes, consulta, interrupcao explicita da
  ordem ativa, processamento local em serie e respostas. Nao repetir ordens em andamento
  apos falha/reinicio. Nao adicionar assinatura operacional, especialistas,
  runner paralelo ou acesso de tenants por essa ponte.
- DEBITO TECNICO CRITICO: acesso MCP a banco de dados/runtime ainda
  nao possui modelo formal de autorizacao. Antes de expor fora de ambiente
  interno/confiavel, definir controle por usuario, tenant, aplicativo, ambiente,
  escopo, finalidade, tabela/coluna, mascaramento, auditoria e limites. Nunca
  tratar acesso a banco transacional, logs ou bundles completos como livre para
  qualquer agente. A leitura publica de trechos indexados segue a decisao acima.

## Catalogo Semantico De Observabilidade

- Os dashboards versionados do Grafana sao a fonte de verdade do Catalogo
  Semantico de Observabilidade. O MCP privado le os JSONs pelo bind somente
  leitura do repositorio no servidor; nao duplica paineis em banco nem mantem
  conversao manual por grafico.
- `yeshua_observability_dashboards_list` descobre dashboards e
  `yeshua_observability_dashboard_get` normaliza todos os paineis, consultas,
  unidades, reducers, thresholds, variaveis, descricoes e alertas de revisao.
- Novo painel que respeita o contrato de descricao entra automaticamente no
  MCP. Tipo, query ou transformacao desconhecida deve aparecer como
  normalizacao parcial, nunca ser ocultada.
- O catalogo e privado e somente leitura porque expoe topologia e consultas
  operacionais. Para validar dados reais, o agente combina o contrato com as
  ferramentas existentes de metricas, logs e traces.
- A expressao de manutencao **Atualize o Catalogo Semantico de Observabilidade**
  significa revisar todos os dashboards, validar descricoes e configuracoes,
  confirmar a descoberta MCP e publicar o pacote versionado.
- O diagnostico de filas comeca em `yeshua_queue_health_query`, que projeta
  separadamente saude da progressao e saude dos itens. Somente depois de uma
  doenca individual ser confirmada, `yeshua_queue_item_diagnose` lista os itens
  da fila e, repetida com `itemReference`, consulta a evidencia sanitizada e
  procura o trace pela identidade causal. Ferramentas
  cruas de metricas, logs e traces sao aprofundamento, nao a porta de entrada.
- A classificacao nunca transforma sintoma em causa. Uma falha terminal ou
  espera excessiva e uma doenca; exception, banco, dependencia, capacidade e
  regra de negocio exigem evidencia propria antes de serem apresentadas como
  explicacao.

O Swagger permanece disponivel para exploracao humana, mas nao e uma etapa
obrigatoria quando o agente foi solicitado a executar a consulta.

AgentTasks nao possui duracao maxima por padrao. executionLimitSeconds e
opcional/validado por ordem; nao inferir do texto nem herdar na continuacao.
Expiracao explicita persiste Paused/ExecutionLimitReached; interrupcoes
tecnicas persistem Interrupted com motivo, sem replay. Contexto, workspace e
ultimo progresso sao preservados. Heartbeat a cada 15 s e separado de progresso;
heartbeatStale apenas sinaliza perda de observacao, nunca cancela a execucao.
