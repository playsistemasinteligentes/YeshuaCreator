# Contexto Do Projeto Yeshua

- Documentacao Memorias em 2026-12-15: o mesmo modelo DSL documenta o aplicativo,
  quatro entidades publicas, 45 campos, 11 comandos de negocio e 83 caminhos de
  parametros; 35 operacoes herdadas/manuais/CRUD recebem contexto adicional nas
  194 fichas nativas. CanalStandard e sua reserva continuam internos. As opcoes
  de PublicacaoAlbum.Status permanecem 1 a 6 para a geracao legada. A ficha
  declara os codigos da saga em returnedValues, sem transformar as opcoes
  legadas em enum fechado. Cobertura de autoria agora identifica o app,
  preservando o campo legado da Clinica; readOnly de entrada e writeOnly de
  saida nao contam como parametros preenchiveis/retornados. Textos nas migrations
  existentes e parciais, sem migration nova ou avaliacao documental no runner
  normal. Guia: docs/operational/memorias/DOCUMENTACAO.md. Validacao offline nao
  publica catalogos/fontes nem executa upload, OAuth Google ou negocio real.

- Navegacao e orientacao MCP em 2026-12-15 (implementacao validada): a
  descoberta comum prepara links documentais/fontes ao carregar o catalogo,
  preservando symbolKey e commit. source_search aceita a mesma chave exata em
  query para clientes antigos e nomes Tipo.Metodo com desambiguacao explicita.
  Indices com spans de identificador permitem leitura limitada/continuacao;
  referencias semanticamente pertencentes ao metodo localizam implementacoes
  parciais sem fabricar declaracao. O coletor passa a guardar spans completos
  das duas partes nos proximos snapshots. Explorer existente concentra a
  orientacao geral; DSL conserva regras de cada app. Sem novas ferramentas,
  autorizacoes ou migrations nesta correcao. Guia de
  manutencao: docs/operational/MCP_AGENT_GUIDANCE.md.
  Validacao posterior autorizada: 39 testes locais e 1 ensaio de leitura com
  bibliotecas candidatas em /tmp aprovados; snapshot Clinica f2f89f42-2eb1-7756-a710-380ab4bc4e18
  do commit 8210871f467e0837b7bf5079ef02bebd92dde080. Resolveu ActionAsync,
  hook customizado e autor documental por chave/nome e preservou o commit.
  Sem substituir servicos, aplicar migration, reindexar ou executar negocios.
  Operador autorizou em seguida commit, merge e deploy. Publicar pelo alvo
  Central existente e preparar/importar fontes do mesmo SHA limpo do catalogo;
  nao relaxar a correspondencia de commit para contornar indice antigo.

- Conhecimento em 2026-12-15: prepare-knowledge.py coordena exportacao nativa
  e AIContextBuilder offline no mesmo SHA limpo, com filtro de aplicativo,
  cobertura e hashes. Contratos temporarios compilam sem alterar os arquivos
  versionados; --export-source-index gera SQL existente com fontes GZIP,
  sem conexao/importacao SQL ou deploy. Clinica documenta aplicativo, 13
  entidades, 105 campos, 20 comandos de negocio, 300 caminhos de parametros
  e 22 operacoes herdadas/manuais nas migrations existentes/arquivos parciais.
  As demais fichas recebem projecao tecnica, com autoria separada no relatorio.
  Aplicativo usa o mesmo Documentacao e aparece na descoberta; Operacao vincula
  texto a rota existente, sem criar endpoint. Guia: KNOWLEDGE_PREPARATION.md
  em docs/operational. #121 (runner/alocacoes) e #122 (humano/Presenca) futuras.
  Sem deploy, migration ou reindexacao no servidor nesta entrega.

- Correlacao DSL/fontes em 2026-12-15: cada documento tem alvo tipado e ID
  independente do nome do auxiliar. FKs, propriedade, usos e referencias tem
  vinculos inversos; simbolos usam assembly|XML-documentation-ID do indice
  existente. CallerFilePath/Line geram origem relativa somente no export.
  A mesma business_operations aceita element e pagina relacoes; source_search
  aceita symbolKey/commitSha exatos e devolve links documentais somente do mesmo
  commit. Sem fallback para outro snapshot, novas ferramentas ou autorizacao.
  O mesmo indice acrescenta TYPE_USE/METHOD_REFERENCE via OI_SymbolReferences;
  migration tecnica 007 no fluxo de migration separado prepara a tabela e
  CorrelationVersion, nunca startup da API. Snapshots novos versao 2, legados
  versao 1 com aviso. Migration nao reindexa. Guia/limites em
  docs/operational/DSL_CORRELATION.md. Sem migration/reindex/deploy no servidor
  nesta implementacao; publicacao continua dependendo de ordem explicita.

- Documentacao DSL/MCP em 2026-12-15: modelo unico Documentacao, preenchido
  somente por metodo estatico nomeado ligado ao comando, entidade, coluna ou
  parametro. Nomes seguem DocumentarEntidade<Nome>, DocumentarCampo<Nome>DaEntidade<Nome>,
  DocumentarMetodo<Nome> e DocumentarParametro<Caminho>, preservando os nomes
  exatos da DSL; sinonimos ficam nos textos/termos, nao nos identificadores.
  Blocos documentais nao sao avaliados no runner normal; o export
  offline --export-business-catalog habilita escopo proprio e rejeita instrucoes
  nao declarativas antes de executar preenchimentos. Exportacao nativa inclui
  documentacao, formatos, exemplos e opcoes com ID/descricao, preservando nomes
  e tipos JSON reais. O catalogo existente entrega tudo na mesma ficha, pesquisa
  termos/metadados em memoria com normalizacao de acentos e mantem consulta
  exata/paginacao. Sem consulta SQL de documentacao, novo MCP, worker, executor
  ou alteracao de permissoes. Referencias sao validadas e preservadas durante
  consolidacao. Piloto da Clinica documenta agenda, servicos, previsao/revisao/
  confirmacao de recorrencia e seus campos; horarios exigem yyyy-MM-ddTHH:mm
  em America/Sao_Paulo, sem segundos/offset. Fontes na ficha ficam para depois.
  Guia: docs/operational/DSL_DOCUMENTATION.md. Sem deploy sem ordem explicita.

- OAuth/gateway em 2026-12-14: o loader de infra prepara a mesma rede externa
  yeshua-net e deriva YESHUA_GATEWAY_IPV4 de sua sub-rede. O Nginx usa esse IP
  estatico; o perfil OAuth exportado confia somente nele, substituindo IPs de
  containers antigos sem alterar credentials.json. Reserva deterministica,
  conflito falha fechado, sem recriar rede nem confiar no CIDR inteiro. Sem I/O
  novo por requisicao. Gateway valida discovery OAuth HTTPS/S256 no fim do deploy.

- Configuracoes standard em 2026-12-12: Engine opt-in SharedConfiguration e
  StandardRecord instalados pela transacao/ledger de migrations existente.
  S000011 identifica o tenant reservado por SystemRole=configuration.standard,
  com identidade positiva alocada na Central e projetada nos aplicativos; nunca
  inferir ID/nome, usar tenant nulo ou ID negativo. Leituras somente de cadastros
  opt-in incluem tenant atual e standard; gravacoes/FGs aplicam escopo no SQL,
  sem consulta de autorizacao ou chamada extra. StandardKey e SystemRole sao
  backend, padroes so mudam por migration. M000012 Clinica instala TemplateResumo
  com PK int identity, tres exemplos no banco e FK Servico.TemplateResumoId;
  converte os registros/referencias anteriores sem apagar historico. Consulta
  nao persiste escolha; o ID confirmado fica no upload recuperavel e instrucoes
  congeladas na saga existente. Operacao antiga de selecionar consulta retorna
  410 e sai do catalogo. Sem lista de templates no codigo, novo executor/worker
  ou infraestrutura. Corrigida tambem a leitura do adaptador existente no build
  com umask 077. Documentacao: docs/operational/STANDARD_CONFIGURATION.md e
  docs/operational/clinica/TEMPLATES_RESUMO.md. Desenvolvimento autorizado;
  publicacao permanece interrompida ate nova ordem explicita.

- Consolidacao diagnostica em 2026-12-11: a saga da Ajuda registra
  support.diagnostic.collect na Outbox dentro da transacao do worker padrao;
  SupportDiagnostics consulta Loki/Tempo fora da transacao e retorna pela Inbox
  existente, que libera a aplicacao atomica do manifesto/estado/step.
  Reutiliza as filas e workers da Central, com contratos declarados em M000006;
  nao altera Engine/UnitOfWork nem cria worker, tabela ou infraestrutura.
  O pedido fixa provedor, sessao, revisao, tenant, ator e janela. Retornos repetidos
  ou fora desse vinculo nao regravam o manifesto. Meus chamados considera a falha
  terminal da saga, sem mostrar Em preparacao indefinidamente. Coletas antigas
  falhas nao sao retomadas automaticamente. Deploy exige ordem explicita.

- Ajuda em 2026-12-11: manter um unico controle Finalizar reproducao, sem novo
  botao de pausa. Finalizar abre o rascunho e remove o indicador do cabecalho;
  somente audio/transcricao bloqueiam a revisao/envio, nao a consolidacao das
  evidencias pela saga existente. Novo chamado usa outro identificador sem
  aguardar o diagnostico anterior. Meus chamados lista paginada no servidor,
  somente abertos pelo tenant/usuario do contexto, com metadados e situacao da
  ultima coleta. Relato e evidencias detalhados reutilizam as consultas privadas.
  Nao criar worker, tabela, cofre ou autorizacao paralela. M000008 declara somente
  o contrato da consulta. Sem deploy sem ordem explicita.

- Studio no agente (2026-12-09): conexoes SQL dos aplicativos e da projecao
  Central sao derivadas do credentials.json pelo loader privado existente e
  entregues somente a tasks workspace-write com desenvolvimento habilitado.
  O comando `infra/private/credentials.py studio --target <app>` usa o checkout
  atual e gera codigo sem SQL por padrao; --studio-mode database exige ordem e
  destino confirmados. Nao abrir o JSON protegido como agent, duplicar cofres,
  imprimir conexoes, mudar ACL ou executar migrations implicitamente.

- Decisao de 2026-12-04: o executor de negocio do MCP unificado roda no proprio host operacional. Reutiliza BusinessMcpReceiver e AgentApplicationSender como biblioteca, sem chamar /yapi/agents/execute na Central. A Central continua emitindo OAuth e a sessao; getMenu e a execucao seguem diretamente para a API do aplicativo, que decide permissoes. Nao criar outro executor, novo MCP, verificacao de permissoes de negocio ou novos produtores de logs para esta mudanca.

- Decisao de 2026-12-03: a API da Inteligencia Operacional nao aplica migrations no startup. O executavel separado Yeshua.OperationalIntelligence.Migration prepara o banco no deploy Shared antes da API, reutilizando recursos SQL, transacoes e OI_SchemaMigrations. Falha da migration impede a substituicao do servico.

- Decisao de 2026-12-03: AgentTasks nao tem duracao maxima por padrao.
  Somente executionLimitSeconds estruturado, opcional e validado na ordem
  limita aquela execucao; ordens antigas e continuacoes que omitem o campo
  nao herdam limite. Expiracao e Paused/ExecutionLimitReached, aguardando nova
  ordem explicita na mesma task/thread/workspace, sem replay. Interrupcao
  tecnica recuperavel e Interrupted; cancelamento manual e Cancelled;
  conclusao confirmada e Completed. Heartbeat e progresso sao evidencias
  separadas; ausencia de heartbeat nao cancela nem prova travamento.
  MaxTurnSeconds legado deixa de determinar a duracao, mesmo se permanecer
  em configuracao externa. Sem merge/deploy ou retomada de #38/#89 nesta task.

- Decisao de 03/12/2026: a Engine e a fonte dos contratos usados pelo MCP.
  `BusinessApiContract.Metadata.cs` declara os tipos de retorno das bordas DSL;
  o exportador nativo gerado usa esses tipos e os parametros HTTP efetivamente
  vinculados pelo ASP.NET. `--export-api-contract` exporta sem Swagger, SQL ou
  servico em execucao. Tipos customizados sao lidos pela metadata de serializacao
  .NET somente nessa etapa de build; nao ha reflection por chamada de negocio.
  OpenAPI permanece apenas formato estatico de intercambio com o adaptador ja
  existente. Swagger e documentacao opcional que consome os mesmos tipos.
  Read/ReadQuery retornam State<DataPagination<DTO>>; nao declarar Entity no lugar
  da pagina. Endpoints manuais continuam incluidos pelo binding HTTP existente;
  somente exclusoes explicitas removem operacoes. Essa decisao substitui as
  notas historicas que atribuiam ao Swagger a producao dos schemas MCP.

Este arquivo e a memoria viva do projeto YeshuaCreator / Engenharia Yeshua.
Refinar este documento sempre que uma decisao arquitetural importante ficar mais clara.

- Continuidade #89 em 10/12/2026: apos deploy Shared informado pelo operador,
  o alias Central mantem YESHUA_CENTRAL/29f1f197bc1d, ledger S000009/M000005
  e schema D2 ausente. O lancador instalado existe mas agent recebe EACCES
  (arquivo 0600 de outro usuario); configuracao privada esta presente e nao foi
  exibida. Homologacao do destino e escopo do teste real nao foram confirmados.
  Nenhuma migration, escrita SQL, deploy ou merge. Consulta GET real vazia a
  Loki/Tempo passou, sem provar ingestao. Detalhes em docs/operational/evidencias/
  issue-89/retomada-20261210/VALIDATION.md. #38 continua pendente.

- Continuidade #89 em 09/12/2026, 15:41 UTC: operador confirmou
  YESHUA_CENTRAL no servidor 29f1f197bc1d como destino pretendido; a natureza
  homologacao ainda nao foi expressamente confirmada. MCP permite somente
  SELECT, conexoes do Studio ausentes no workspace e arquivo privado inacessivel;
  nenhuma migration foi executada. Ledger completo inclui S000007, schema D2
  ausente. Escopo de teste (app/tenant/ator/chamado/fluxo) nao informado.
  Detalhes e preflight em docs/operational/evidencias/issue-89/
  homologacao-20261209/VALIDATION.md. #38 segue pendente.

- Issue #89 em 04/12/2026: a Ajuda cria sessao D2 vinculada ao chamado/ator/app.
  Engine/Shared propagam sessao, revisao e inicio de cadeia; header nao autoriza.
  Prontidao exige API, Worker com confirmacao assinada da revisao e pipeline.
  Atualizacao single-flight sob demanda usa concessoes de ate 5 s, com cache,
  timeout e cotas; polling padrao 30 s/minimo 5 s permanece. Sem sessao nao ha
  nova rede/captura. Front compartilhado guarda por aba e registra somente
  contexto seguro, HTTP e visibilidade. Saga normal consolida manifesto limitado
  Loki/Tempo, sem payloads ou copias de audio/transcricao; NeverCapture prevalece.
  Decisoes/limites: docs/operational/SUPPORT_DIAGNOSTIC_SESSION.md. Validacao
  local nao comprova migration/ativacao real. #38 segue inconclusiva: acesso
  privado aos originais/chunks negado, sem contorno ou correcao especulativa.

- Retomada integral #89 em 04/12/2026: cliente Loki/Tempo limita headers+corpo
  a 5 s e consultas a 15 s/2 MB por resposta; revalida app/sessao/revisao/ator,
  spans e tuplas causais. HttpStarted/RequestEventId mostram chamadas sem termino;
  manifestos v1 Complete sao Partial ate prova causal. Transicoes diagnosticas
  Saga/Inbox/Outbox incluem TraceId ativo, preservando captura de baseline.
  Front usa Web Locks somente na coleta para impedir copia de sessionStorage
  entre abas; sem essa capacidade/contexto seguro nao promete prontidao.
  Snapshot estrutural omite valores/pixels; imagem SVG derivada exige previa,
  aprovacao, hash e acesso privado de 7 dias, sem copia de bytes persistida.
  M000007 acrescenta Commands de evidencia/historico/artefato; narracao revisada
  atualiza a referencia mesmo depois do pacote. Classificacao e observacao,
  nunca inferencia de causa. Saga aguarda 15 s de ingestao apos drenagem, sem
  alongar D2 ou alterar polling. Alias Central/YESHUA_CENTRAL foi consultado
  somente em metadata: VIEW DEFINITION=1, schema diagnostico ainda ausente.
  Sem migration, deploy, merge, escrita SQL ou envio ao broker. Aceite integral
  e cadeia real ainda pendentes; matriz vigente em
  docs/operational/evidencias/issue-89/continuation/VALIDATION.md. #38 preservada.

- Continuidade #89 em 09/12/2026: operador autorizou compilar e aplicar as
  migrations somente no banco Central de homologacao, depois de confirmar destino
  e ambiente. Nao aplicar em producao/ambiente incerto, nem fazer merge/deploy.
  Alias Central observado aponta YESHUA_CENTRAL, sem evidencia independente de
  homologacao; schema diagnostico ausente, nada aplicado. Studio database-only
  pode criar banco e projetar autorizacao; conferir destinos e ledger antes de
  executar. SQL gerado offline e teste de composicao real do Worker revisados.
  Provas SQL/broker/Worker/Front/Loki/Tempo de ponta a ponta aguardam destino e
  escopo autorizados. Evidencias: docs/operational/evidencias/issue-89/
  homologacao-20261209/VALIDATION.md. #38 permanece pendente de acesso privado.

- Encaminhamento de negocio: resolver a base da Central pelo mesmo catalogo
  revisado de aplicativos (em producao /apps/central/). Issuer OAuth identifica
  a autoridade de login, nao a base de rotas de negocio.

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

- Decisao de 2026-12-02: o MCP remoto unificado anuncia todas as ferramentas.
  As 17 administrativas exigem OAuth da Central, scope `datacenter:admin` e a
  permissao global `datacenter.administrar`. Ela pertence a conta da Central,
  na tabela global/interna `yDatacenterAccess`, declarada na DSL da Central;
  nunca inferir por tenant, perfil Admin, email ou consentimento OAuth.
  Conceder/revogar e uma acao administrativa explicita pelo Command interno
  `ConfigurarAcessoDatacenter`, acionado pelo modo de host `--datacenter-access`.
  Deploy/migration nao concedem direitos nem reativam revogacoes. A concessao
  acompanha o backup da Central. OAuth revalida na emissao/renovacao e o MCP
  verifica o snapshot assinado, sem SQL por chamada, com residuo maximo de 5 min.
  O agente interno preserva o listener local 5729; o tunel remoto pode ser
  desativado por `McpTunnel.Enabled=false` no provider privado, sem alterar
  logins Codex/Git ou tarefas. Rotas HTTP que devolvem evidencia runtime ou
  alteram controle operacional usam a mesma decisao de acesso. Fontes/DSL e
  descoberta publica continuam anonimas; permissao de datacenter nao substitui
  os acessos convencionais dos aplicativos.

- Direcao de 2026-12-03: o catalogo unico de negocio inclui por padrao TODAS
  as operacoes HTTP publicadas no Swagger de cada aplicativo, inclusive CRUD,
  consultas e operacoes anonimas. Somente ExcludeFromAgents() explicito na DSL,
  projetado como x-yeshua-agent-excluded, retira uma operacao da descoberta.
  Nenhum aplicativo tem exclusao inicial. ExposeToAgents() permanece compativel,
  mas nao e necessario. Commands internos sem endpoint continuam internos;
  descoberta nao cria endpoints nem concede acesso. Quem executa autoriza.
  Engine produz identidade/descricao e schemas continuam vindos do Swagger.
  O build oficial projeta e valida o mesmo pacote estatico para Central e
  Operational, sem Swagger/SQL/Git por chamada. O adapter respeita metodo,
  path/query/body, formularios e respostas da API; nunca transformar tudo em POST.
  Catalogos grandes sao paginados, com busca e next.arguments; nao ocultar
  transportes ou operacoes por serem administrativos, anonimos ou sem opt-in.
  Login OAuth pode lembrar a identidade neste navegador por 90 dias mediante
  opcao explicita, usando cookie Secure/HttpOnly criptografado com raiz derivada
  do provider privado existente. Nao guarda senha, token de API nem permissoes;
  a Central reconsulta a conta e seus acessos em cada novo consentimento.
  Consentimento continua explicito; Trocar de conta, prompt=login e expiracao
  exigem login. Cookie nao autentica APIs/MCP. Refresh OAuth segue separado.

- Correcao da descoberta na issue #96: `BusinessDiscoveryContract` concentra
  o contrato de entrada/saida da pesquisa de operacoes, compartilhado pelo MCP
  unificado e pelo adaptador de compatibilidade da Central. A saida declara os
  metadados de transporte e a paginacao realmente retornados. `next.arguments`
  deve validar contra a mesma entrada; filtros ausentes nao viram valores null.
  Inventario de rotas e validacao de schemas nao comprovam execucao de negocio.
  Conectores que guardaram schema anterior precisam atualizar a conexao; nao
  criar outro MCP ou alterar autorizacao para contornar catalogo desatualizado.

- Continuidade do operador em 2026-12-01, homologacao publica e privada:
  o mesmo registry anuncia as tres tools de negocio nas duas entradas. O catalogo
  compartilhado pelos hosts Central/Operational agora le uma projecao OpenAPI
  revisada e embutida no Infrastructure.Shared da Central; comeca pelas consultas
  ConsultarIdentidades/ConsultarRedacao do Presenca, sem exposicao automatica de
  todos os endpoints. Schemas continuam produzidos pelo Swagger da API, com IDs,
  descricoes da DSL e autorizacao efetiva dos endpoints. A projecao e atualizada
  por scripts/operational/project-business-catalog.py, nunca por fetch/SQL em cada
  chamada. Resource canonico novo e /operational/mcp; configuracao legada explicita
  /business/mcp permanece aceita, com uma unica audiencia exata por perfil.
  Discovery nao concede execucao: ambas as entradas exigem o mesmo OAuth para
  negocio; ferramentas administrativas permanecem privadas. Login/consentimento
  real e binding de cliente/base continuam necessarios antes de declarar o fluxo
  do celular homologado. Nao presumir que SDK local ou tools/list valide essa UI.

- Ordem corrigida do operador em 2026-12-01, continuidade da task 482b7b68:
  NAO executar deploy nem merge. Finalizar revisao/testes e publicacao da branch
  do PR #80 somente pelo aplicativo, preservando MCP operacional e tunel.
  PR #80 confirmado aberto/draft, sem merge, head remoto
  2dedf16382dfeb3f67d9e7648e3212e2487937db igual ao HEAD local na consulta.
  Novas evidencias deste turno ainda dependem da publicacao posterior pelo app;
  nao confundir o SHA ja verificado com um commit futuro. Sem Git de escrita
  pelo terminal. Pendencias reais de OAuth continuam documentadas, sem impedir
  a revisao local. Snapshot em docs/Central/evidencias/oauth-production-review-20261201/pr80-review/remote.json.

- Revisao OAuth de 2026-12-01 na task 482b7b68: preservar MCP operacional,
  ferramentas publicas/privadas e tunel; nao unificar MCPs. Deploy oficial agora
  reconcilia somente a rota 15-agent-oauth pelo Enabled booleano do mesmo perfil
  privado exportado, exigindo HTTPS validado; desativacao remove somente essa
  rota. Correcao/testes locais, sem acesso ao perfil efetivo da Central, SQL,
  migration, registro de cliente ou deploy real. Probes publicos retornaram 404
  para OAuth e 200 para saude operacional; isso nao identifica a causa do 404.
  Cliente/redirect/tenant/ator de teste e consentimento humano seguem pendentes.
  Tres ferramentas de negocio publicas na descoberta, com executor protegido,
  sao estrategia futura; nao remover OAuth da descoberta nesta tarefa.
  Evidencias e rollback em docs/Central/evidencias/oauth-production-review-20261201/VALIDATION.md.
  Commit/push/PR pelo aplicativo ao finalizar ainda precisam de verificacao;
  nao executar Git de escrita ou deploy pelo terminal desta task.

- Atualizacao do operador #76: nao existe SQL Server separado de homologacao.
  Nao criar infraestrutura separada nem bloquear conclusao local por sua ausencia.
  Homologacao futura sera na base de producao destinada a testes, somente apos
  confirmar instancia/base exatas, tenant, ator, cliente e escopo de operacoes
  e efeitos de sessao/protocolo. Nenhum acesso real, nem preflight/SELECT, antes
  dessa confirmacao. Nao presumir base descartavel ou autorizar outro tenant.
  Esta ordem nao permite DDL, migration, deploy, merge ou operacao real; suites
  sinteticas/descartaveis nao devem ser redirecionadas a essa base. Prova de
  bloqueio de dependencias permanece local, nunca interromper servicos de
  producao para prova zero I/O. Roteiro vigente em
  docs/Central/PRESENCA_AGENT_OAUTH_VALIDATION_PLAN.md; requisitos anteriores de
  prover SQL Server isolado foram substituidos, demais limites de cobertura
  filesystem/Windows permanecem explicitos.

- Continuidade #76 prefixo/loader: catalogo confiavel agora aceita origem HTTPS
  raiz ou base canonica /apps/<alias>/, preservando prefixo ao compor rotas
  OpenAPI /yapi e getMenu. BasePath segue autenticado no JWE; sender valida
  app/origem/prefixo localmente, sem I/O adicional nem fallback para raiz/irmao.
  Nao ha URL do cliente, nova fonte de catalogo ou alteracao do Presenca.
  Loader de producao permanece intacto: fixtures usam raiz explicita, cofre
  legado sintetico e modo pyfakefs opcional/explicito para unidade no runner
  restrito. Nao mudar HOME, permissoes reais ou sandbox para passar testes.
  Unidade virtual nao comprova ACL/filesystem positivo real: home somente
  leitura, /tmp inseguro e uid da raiz traduzido ainda exigem runner adequado.
  Compose standalone so valida config, sem daemon; Windows e SQL Server real
  seguem dependentes de infraestrutura. Evidencias/diagnostico individual em
  docs/Central/evidencias/issue-76-prefix-loader. As limitacoes de prefixo da
  nota anterior foram corrigidas; homologacao real/ativacao continuam pendentes.

- Revisao #76 pelo gateway: suite existente agora aceita Nginx local opt-in,
  TLS efemero e destinos sinteticos, sem alterar configuracao do sistema. Proxy
  confiavel exige IP explicitamente configurado; lista vazia nao aceita forwarded
  headers. Gateway admite linha de JWT ate 32 KiB, sujeito tambem ao limite total
  da API. Falha de sessao/assinatura/timeout na emissao nega no protocolo, sem
  fallback por operacao. Origem HTTPS raiz exigida pelo catalogo ainda nao
  representa /apps/presenca/yapi: decidir origem exclusiva ou evolucao revisada
  antes de expor Presenca; nenhum alias/app alterado nesta tarefa. Evidencias em
  docs/Central/evidencias/issue-76-gateway e roteiro proposto em
  docs/Central/PRESENCA_AGENT_OAUTH_VALIDATION_PLAN.md. Sem homologacao real,
  segredos reais, delegacao humana, merge ou deploy.

- Complemento aprovado #76: zero I/O ADICIONAL de autorizacao/delegacao em
  requisicoes, inclusive primeira chamada e apos reinicio. A preparacao getMenu
  e a leitura atual de identidade/permissoes ocorrem apenas no code exchange e
  refresh. JWT MCP assinado autocontido leva credenciais de destino ja emitidas
  em parte protegida JWE, vinculada a titular/tenant/cliente/concessao/app/origem.
  Sender so abre/valida localmente e entrega o Command; sem repository, cache,
  introspeccao, renovacao ou sessao sob demanda. Chaves locais derivam do mesmo
  arquivo privado. Perfil OAuth nao registra leitor de grants por requisicao
  nem esquema Authority remoto. Falha/expiracao/ausencia nega sem fallback.
  Revogacao impede novas emissoes/renovacoes da concessao, com janela residual
  de ate cinco minutos, sem prometer revogacao instantanea. I/O de negocio e
  validacoes existentes permanecem. Prova com banco/identidade/sessoes bloqueados
  apos emissao e comparacao de CPU local em docs/Central/evidencias/issue-76-zero-io.
  Esta regra substitui a sessao/cache sob demanda descrita na etapa anterior.
  Mesma branch/PR #75; sem delegacao humana, merge ou deploy.

- Continuidade issue #76: OAuth funcional de agente externo implementado com
  OpenIddict 7.9, PKCE S256, consentimento, refresh rotativo e revogacao de
  renovacao; access token residual de ate 5 minutos no MCP, sem lookup extra de
  concessao por operacao. Login convencional e OAuth usam CentralLoginSessionReader
  com os mesmos repositories, catalogos vigentes e direitos; perfis/grants nao
  passaram a ter outro resolvedor. Quatro tabelas oficiais de protocolo EF no
  banco Central sao excecao especifica de infraestrutura OAuth, sem ASP.NET
  Identity, usuarios/perfis paralelos ou SQL em receivers. DDL e registro de
  clientes sao explicitos; nao executam em startup. Perfil AgentOAuth desativado
  por padrao no credentials.json unico; RSA privada no mesmo perfil, criptografia
  derivada da raiz JWT existente. APIs preservam policies/dominio e a troca
  getMenu existente; bearer MCP nunca e repassado. Catalogo real de operacoes
  continua fechado. Issue #77 e somente plano, sem delegacao entre humanos.
  Reutilizada branch/PR #75; sem merge/deploy. Runbook e limites atuais em
  docs/Central/AGENT_OAUTH.md e evidencias em docs/Central/evidencias/issue-76.
  O registro seguinte e historico da etapa inicial, anterior a essa continuidade.

- MCP de negocio/OAuth externo em 2026-11-27: incremento opt-in em
  Central.Api/Custon/BusinessMcp, sem registro no Program nem exposicao real.
  OpenAPI continua a fonte unica de schemas; o gerador de endpoints acrescenta
  identidade estavel app/grupo/subgrupo/Command, descricao e resposta tipada.
  Visibilidade HTTP nao concede exposicao a agentes: falta projetar a relacao
  entre operacao e grant delegavel da Central e implementar adapters persistentes.
  Resource server usa scheme proprio com issuer/audience/validade e consulta
  delegacao por usuario/tenant/cliente; JWT legado/Admin nao serve como delegacao.
  Token MCP nunca deve ser repassado ao destino, que reautoriza a operacao.
  Authorization code/PKCE, consentimento, revogacao persistente e credencial de
  destino ainda pendentes; nao anunciar OAuth completo nem ativar externamente.
  MCP administrativo preservado. Decisoes, descritores e limites em
  docs/Central/BUSINESS_MCP_DECISIONS.md. Sem deploy ou operacoes reais.

- Esclarecimento do operador em 2026-11-25 para esta preparacao: commitar,
  enviar ao GitHub e integrar as correcoes na main estao autorizados. A ordem
  "sem publicar" neste trabalho impede o DEPLOY, que o operador executara ou
  autorizara separadamente; nao deixar correcoes apenas locais por esse motivo.

- Correcao do deploy MCP solicitada em 2026-11-25: a ponte deve executar a
  MESMA entrada manual, `curl -fsSL` da URL oficial main de infra/docker/deploy.sh
  seguido de `bash -s -- alvo`. Nunca abrir primeiro a copia do checkout local.
  URL/comando fixos, alvo na allowlist, pipefail para falha de download, sem
  fallback, nova orquestracao ou mudanca no contrato MCP. Commit/push/merge
  autorizados; nao executar deploy dos aplicativos sem ordem.

- Issue #71 (2026-11-26): observabilidade pertence a entrada publica de deploy,
  com funcoes herdadas pelos scripts reais de modulo, sem executor paralelo.
  Journal/checkpoints privados persistentes alimentam status MCP paginado e
  exportacao OTLP assincrona; falha do Collector nunca decide o resultado.
  Heartbeat de 15 s e progresso sao evidencias diferentes; ausencia nao confirma
  falha. requestId/SHA pertencem a logs/traces, nunca labels de metricas.
  Dashboard versionado yeshua-deploy entra pelo provisionamento e catalogo
  semantico genericos existentes. Contrato e limites de recuperacao/retencao:
  docs/operational/DEPLOY_OBSERVABILITY.md. Nenhum deploy/merge nesta tarefa.

## Presenca Em Desenvolvimento

- Roteiro de inclusao de aplicativos em
  docs/operational/INCLUSAO_DE_APLICATIVOS_YESHUA.md. Reutilizar migration SQL,
  projecao CentralAuthorizationSchema e deploy existentes. A migration nao
  configura Docker/Nginx/segredos nem concede acesso. PR #68 integrado na main
  sem deploy nesta tarefa. Studio Presenca agora liga SqlServerSchema e
  CentralAuthorizationSchema em --database-only, exigindo conexoes explicitas
  antes de abrir o banco. A projecao registra definicoes com historico, sem
  concessoes de acesso ou bootstrap implicitos; codegen-only permanece separado.
  Conferir compatibilidade do carregador instalado antes de ativar novo perfil
  privado; validacao do JSON sozinha nao garante compatibilidade com shell/Compose.

- Preparacao de infraestrutura em 2026-11-25: Presenca segue o Compose por app
  existente (API, Worker e migration), com destino proprio e inclusao em all
  quando Apps.Presenca estiver configurado. O gateway condiciona as rotas aos
  servicos e o runtime usa exportacoes do MESMO credentials.json. O env_file
  temporario e privado, derivado e removido ao sair; nao e outra fonte de segredo.
  Bootstrap editorial continua explicito e unico, pelo command ja existente;
  nunca roda automaticamente em cada deploy. Nenhuma regra de negocio mudou.
  Perfil privado preparado local/servidor para catalogo exclusivo, escopo e ator
  escolhido pelo operador; nao comprova banco criado, migration ou publicacao.
  Validacao: builds API/Worker/Studio aprovados, 4 testes do contrato MCP, 39 do
  leitor privado existente, 11 de configuracao Presenca, 3 do fluxo de deploy e
  12 da ponte aprovados. Compose e sintaxe Nginx validados, sem reload ou deploy.
  O destino presenca tambem atualiza Central, que fornece o Front compartilhado.
  Envio e integracao no Git autorizados; deploy aguarda ordem explicita.
  Roteiro: infra/Presenca/DockerCompose/README.md.

- Pre-publicacao solicitada em 2026-11-25: PR #67 draft/open, HEAD publicado
  77ba76cde, sem merge. Publicacao operacional nao aplicada: alias Presenca
  ainda ausente no MCP, arquivo privado inacessivel e catalogo exclusivo nao
  identificado. A instancia acessada por Central nao lista nome contendo
  presen, com VIEW ANY DATABASE confirmado; nao presumir outra instancia/nome.
  Fluxo oficial infra/docker/deploy.sh e ponte privada nao incluem destino
  presenca; faltam Compose/deploy de API/Worker e integracao de rota. Nao chamar
  Shared/all para contornar essa ausencia. Suite ampla neste executor: 47
  passaram, 26 erros ambientais (25 home somente leitura, 1 legado /root sem
  acesso), 6 skips; nao aprovada. Redirecionar fixtures privadas ao repositorio
  aciona corretamente a protecao do loader. Requer runner privado adequado,
  sem enfraquecer permissoes/guards. Evidencias: docs/Presenca/evidencias/pre-publicacao.

- Alias operacional preparado na continuidade da PR #67: exportador/importador
  agora cobrem DB_KEYS inteiro, incluindo Presenca, e Compose Shared referencia
  YESHUA_SQL_MCP_PRESENCA. Shared/gateway/all exigem a conexao explicita em
  Shared.OperationalIntelligence.DatabaseQueries.Presenca, sem fallback para
  Apps.Presenca ou outro banco. Arquivo privado antigo precisa ser completado
  pelo operador antes de atualizar Shared; nada aplicado ao ambiente real.
  Cadastro e por aplicativo/banco, nao por AddModule de dominio. Studio nao
  altera a infraestrutura Shared existente. Teste de cobertura detecta novos
  aplicativos sem alias; checklist automatico na inicializacao da infraestrutura
  e proposta futura, sem geracao de segredos nem sobrescrita de configuracao.

- Continuidade PR #67 em 2026-11-25: incremento 098c7adc0 confirmado publicado.
  Operador autorizou homologacao no banco de producao EXCLUSIVO do Presenca,
  sem reset/descarte, terceiros, merge/deploy, timers ou envios externos reais.
  Nesta execucao nao foi possivel confirmar/acessar esse banco: alias Presenca
  ausente no MCP, configuracao privada nao legivel no workspace, sem variaveis
  SQL expostas. Consulta limitada de metadados por Central nao comprova ausencia.
  scripts/presenca/homologate.py reutiliza o loader privado unico e seleciona
  somente Category=ExistingDatabase; preflight SELECT por padrao, --exercise
  aditivo com tenant/atores preexistentes explicitamente marcados, --browser
  opcional. Nao apontar suites descartaveis para producao: elas contem DROP.
  Chromium -> API/JWT real passou com repositorios e canais simulados; nao
  comprova SQL. Roteiro infra/Presenca/HOMOLOGACAO.txt; evidencias/checkpoint em
  docs/Presenca/evidencias/homologacao-banco-existente. Nenhuma escrita SQL feita.

- Saude/homologacao PR #67: ultimo incremento anterior confirmado em c192bb723.
  ConsultarOperacao projeta yInbox/ySaga/yOutbox por tenant, identidade e escopo;
  nao grava saude em entidades nem retorna payload. Saga reutiliza o predicado
  de claim gerado e Outbox a projecao do worker. Datas/contagens nao comprovam
  que um worker esteja ativo. API real com JWT e destinos/repositorios simulados
  exercita publicacao parcial e recuperacao assinada de callback. Duas suites
  SQL descartaveis estao preparadas, mas nao executadas sem YESHUA_TEST_SQL.
  Roteiro de ativacao dos timers em infra/Presenca/Factory/ATIVACAO.txt;
  nenhuma instalacao/ativacao feita. Evidencias: docs/Presenca/evidencias/saude-homologacao.

- Agendamento/M08-M09 na continuidade da PR #67: incremento M05-M07
  confirmado publicado em 2a2a89fe7. Timers systemd de coleta e entrega
  independentes preparados em infra/Presenca/Factory, sem instalacao/ativacao.
  scheduled.py reutiliza spool/transportes e o validador privado unico;
  exige Apps.Presenca.Factory.Enabled booleano true e vinculo explicito.
  OutboxRecordScope passa a tornar o trace independente do registro ativo
  durante a entrega e restaura o polling ao sair. Ensaios Chromium locais
  usam API/repositorio de aprovacao simulados; nao comprovam SQL nem producao.
  Evidencias atuais em docs/Presenca/evidencias/agendamento-operacao-browser.

- Continuidade PR #67: checkpoint anterior confirmado no commit a2d5a4a00.
  `scripts/presenca/factory.py` le registros publicos GitHub da fabrica e
  grava o spool existente sem chamar Presenca; snapshots limitados podem perder
  movimentos intermediarios e nao substituem stream de auditoria. Sem ativacao
  de agendamento. Recuperacao de status Academia usa Command normal gerado
  ReprocessarStatusEducacional, vinculo Operar, tenant/identidade/escopo e
  tentativa esperada; reagenda a mesma mensagem sem republicar conteudo.
  Integracao SQL segue sem execucao por ausencia de ambiente descartavel
  configurado. Evidencias em `docs/Presenca/evidencias/continuacao-m05-m06`.

- Checkpoint PR #67 de 2026-11-24: HEAD local 3773bf0e3 preservado, mais
  trabalho nao commitado recuperado de M05-M09. O produtor independente
  `scripts/presenca/feed.py` possui spool duravel, allowlist publica e entrega
  HTTP assinada com replay/backoff. Nao esta conectado ao fluxo operacional
  da fabrica. Evidencias atuais em `docs/Presenca/evidencias/checkpoint-pr67`;
  testes locais nao comprovam integracao SQL nem publicacao real. As notas
  abaixo descrevem a entrega anterior e permanecem como historico.

- Recuperacao de 2026-11-24: M00 preservada na PR draft #63 e refinamento M01
  na #64; nenhuma delas estava integrada a main 84d41c853. A task atual usa
  a branch preparada pelo aplicativo; importar arquivos nao estabelece
  ancestralidade Git com essas branches. Nao declarar commits ou PR novos
  sem confirmacao do aplicativo.
- Presenca usa Studio proprio, entidades editoriais internas e Commands normais.
  Tenant/ator vem do contexto; vinculos por identidade governam as operacoes.
  `yTenant.UserId` local NAO comprova propriedade: OpenApplicationSession o
  regrava a cada entrada. A primeira identidade/vinculo administrativo exige
  provisionamento explicito; nao conceder acesso ao primeiro chamador nem
  inferir autoridade do papel Admin generico do token.
- Versoes editoriais preservam snapshots; alterar conteudo cria outro rascunho.
  Aprovacao exige outro ator, confirmacao publica e destinos explicitos; ela
  nunca e herdada pela versao seguinte. Solicitar publicacao apenas persiste
  destinos pendentes nesta entrega; ainda nao ha transportador operacional.
- PortalEstatico e biblioteca local de build/validacao/ativacao em Linux, sem
  ligacao ao gateway ou deploy. Ativacao e rollback revalidam hashes e aprovacoes.
  Nao tratar testes locais como portal publicado, nem como entrega das M05-M09.

## Cobranca E Direitos De Uso

- Decisao de 2026-11-18: a interface usa Carteira de creditos, com Adicionar
  creditos a carteira e Alocar creditos da carteira em etapas verticais. Os
  commands publicos correspondentes sao AdicionarCreditosCarteira e
  AlocarCreditosCarteira. Adicao demonstrativa e direta, atomica e idempotente,
  habilitada somente pelo SandboxEnabled existente e pelo proprietario do tenant;
  nao cria cobranca nem exige confirmacao separada. Pix e transferencia entre
  servicos sao futuros. Alocacao ativa periodo/pacote e desconta o saldo; nao
  cria subcarteira nem saldo transferivel. Os contratos antigos continuam apenas
  para compatibilidade. O extrato identifica servico, descricao, saldo anterior,
  entrada, saida e saldo apos; historico anterior permanece legivel e preservado.
  Retencao, indices e arquivamento ficam para avaliacao futura, sem mudanca agora.
- Evolucoes de metadata de um modulo existente usam AddModule(new Module(...))
  com Inserir=false, em vez do overload de criacao AddModule(chave, descricao).
  A migration M000004 reutiliza COBRANCA sem outro INSERT em yModule; o teste
  usa a propria migration do Studio para validar a ausencia de SQL de recriacao.

- Decisao de 2026-11-17: a Central mantem pagamento, carteira de creditos e
  contratacao; aplicativos recebem direitos por periodo ou quantidade. A DSL
  declara as modalidades aceitas e a borda cobrada. Precos e ofertas pertencem
  ao codigo customizado da Central, nao ao caminho quente da Engine.
- Clinica exige periodo de acesso. O step audioTranscriptRequested declara
  transcricao contratavel por periodo ou pacote pre-pago. A contratacao escolhe
  a modalidade; a DSL nao fixa a escolha do cliente.
- Direitos por periodo trafegam em claims assinadas e sao verificados localmente,
  sem consulta financeira por requisicao. Quantidades no token representam total
  contratado, nunca saldo disponivel; reserva e consumo sao atomicos e persistidos
  no aplicativo, por tenant e identidade estavel do step, sem nova cobranca no retry.
- Na entrada, getMenu distingue ausencia de periodo ativo com HTTP 403 e
  USAGE_PERIOD_REQUIRED, apontando para Central > Carteira de creditos.
  A policy ApplicationEntry valida identidade/catalogo; o endpoint valida o periodo
  antes de abrir a sessao. A policy das operacoes continua exigindo periodo ativo.
  O Front nao carrega o dashboard do aplicativo quando a entrada e negada e
  distingue esse motivo de permissao insuficiente, sessao expirada e falha tecnica.
- A borda compartilhada da saga reserva antes de enviar ao provedor, confirma
  apos resposta bem-sucedida e libera na falha definitiva. Nao inserir controles
  financeiros em cada metodo, chunk de upload ou integracao de provedor.
- Sem direito de transcricao, a gravacao continua e o step aguarda em
  WaitingUsageRight, sem falha terminal, retry automatico ou polling financeiro.
  A retomada e explicita apos contratar. Por decisao do operador em 2026-11-18,
  manter o audio no temporario e a limpeza atual; nao copiar para persistente,
  alterar retencao nem proteger o arquivo contra limpeza por causa da cobranca.
- Pagamentos do prototipo sao simulados e explicitamente habilitados pelo arquivo
  privado em Apps.Central.Billing.SandboxEnabled. Sem esse sinalizador, nao ha
  confirmacao simulada. A issue #22 reutilizara a carteira posteriormente; direitos
  economicos e patrocinio nao estao implementados. Detalhes em
  docs/Central/COBRANCA_E_DIREITOS_DE_USO.md.

## Ideia Central

O Yeshua e uma fabrica de software baseada em uma meta linguagem propria.
O motor deve gerar codigo a partir dessa meta linguagem, respeitando uma arquitetura
padronizada, com principios de CQRS, DDD, SOLID e alto desempenho.

A direcao principal e evoluir o motor para que ele seja responsavel por gerar as
bordas do sistema. A IA ou o desenvolvedor ficam responsaveis por preencher os
miolos dos metodos.

Em termos praticos:

- O motor gera estrutura, contratos, padroes, classes, interfaces e pontos de extensao.
- A IA/dev escreve regras especificas, validacoes complexas, calculos, orquestracoes e decisoes de negocio.
- O codigo gerado deve ser previsivel, consistente e seguro para regeneracao.
- O codigo customizado deve ficar protegido contra sobrescrita.

## Divisao Bordas E Miolos

Bordas que o motor deve gerar:

- Commands.
- Receivers.
- Entidades, decorators, factories e contratos.
- DTOs.
- Repositorios de leitura e escrita.
- Queries.
- Endpoints de API.
- Injecao de dependencia.
- Workers e receivers de fila quando aplicavel.
- Testes base, smoke tests e suites geradas.
- Estrutura de pastas e nomes.
- Pontos de extensao para customizacao.

Miolos que IA/dev devem preencher:

- Regras de negocio especificas.
- Validacoes especiais.
- Fluxos de caso de uso.
- Orquestracoes entre receivers.
- Integracoes particulares.
- Calculos e politicas especificas do dominio.
- Ajustes de comportamento que dependem de contexto humano.

## Principios Arquiteturais

- Antes de criar qualquer conceito, servico, runner, endpoint, transporte,
  padrao de execucao ou camada nova, procurar primeiro o caminho arquitetural
  ja existente e tentar resolver por ele.
- A arquitetura deve ter caminhos unicos e previsiveis. Duplicar mecanismos
  para resolver o mesmo problema so e aceitavel quando houver decisao
  arquitetural explicita, justificativa forte e registro claro neste contexto.
- Mudancas arquiteturais devem ser hiper pensadas antes de implementadas. Em
  caso de duvida, parar, mapear o que ja existe e apresentar a menor mudanca
  possivel.
- Tudo executavel tende a ser Command + Receiver.
- Logs e telemetria devem ser plugados nas bordas arquiteturais geradas ou
  compartilhadas. Nunca instrumentar regra de negocio, handler customizado ou
  codigo `Custon`, salvo solicitacao explicita para um diagnostico pontual.
- Command representa uma intencao e carrega dados.
- Receiver executa a intencao.
- Receiver pequeno faz uma acao especifica.
- Receiver orquestrador coordena varios receivers.
- Receiver/handler nunca deve conter SQL, Dapper, `SqlConnection`,
  `SqlCommand` nem chamadas diretas de leitura/escrita como
  `_unitOfWork.Query`, `_unitOfWork.Execute` ou `_unitOfWork.ExecuteScalar`.
  Pela arquitetura CQRS, todo acesso a banco passa por repository; SQL pertence
  aos projetos `Infrastructure.RepositoryRead` e `Infrastructure.RepositoryWrite`
  ou as queries usadas por eles.
- Quando um miolo customizado precisar ler ou gravar dados, ele deve injetar o
  repository correto. O `UnitOfWork` no receiver pode existir apenas para
  coordenar transacao do caso de uso, nunca para executar consulta solta.
- Em sagas, separar sempre os quatro conceitos: Step/intencao executa, Fato
  confirma que aconteceu, Evento informa para fora, e Wait explica por que a
  saga parou. O nome do step nao deve ser usado sozinho para inferir se ele e
  fato, evento ou espera.
- Execution Policy descreve como a execucao acontece no tempo e na infraestrutura.
- Outbox, Saga, Retry, Worker, Queue e Polling nao devem poluir o DSL de dominio como conceitos centrais.
- Outbox deve ser tratada como politica de persistencia/entrega.
- Saga deve nascer como coordenacao de Commands, nao como Command especial.
- Saga nao implica RabbitMQ nem fila por padrao. Topologia de fila so deve
  nascer quando a DSL declarar uma borda assincrona concreta, como
  `AddOutBoxPollingWorker` ou `AddInboxListenerWorker`; se nao ha topologia
  declarada, o Worker deve subir sem tentar inicializar RabbitMQ.
- Continuidade entre sagas de modulos Yeshua diferentes deve ser declarada na
  DSL como contrato explicito de modulo, nao como chamada direta nem como
  dependencia de tabela. A DSL pode marcar que um step publica um contrato
  `YeshuaModuleEvent` e que outra saga inicia/continua a partir dele; a Engine
  registra essa relacao em manifesto estatico e a infraestrutura concreta pode
  usar outbox/inbox, fila ou outro transporte depois.
- Esse vinculo entre modulos deve conter pelo menos modulo origem, saga origem,
  step origem, contrato, versao, modulo destino, saga destino e obrigatoriedade.
  O objetivo inicial e rastreabilidade, consistencia e atencao humana em
  alteracoes cruzadas, sem mecanismo magico ou configuracao cadastravel.
- Publicacoes operacionais de `YeshuaModuleEvent` devem declarar explicitamente
  o transporte. `DeliverByYeshuaApi` significa Outbox do modulo origem ->
  worker transportador HTTP -> API/Inbox do modulo destino. Topologias de fila
  continuam sendo declaradas pelos metodos de Queue, como
  `AddOutBoxPollingWorker` e `AddInboxListenerWorker`; RabbitMQ nao deve ser
  inferido automaticamente de uma saga ou de um evento entre modulos.
- O endpoint HTTP padrao de entrada entre modulos Yeshua e
  `/yapi/{Modulo}/Inbox/YeshuaModuleEvent`. Essa borda deve gravar o minimo
  necessario em `yInbox` e responder rapido; processamento pesado, SEFAZ,
  normalizacao e continuacao de saga pertencem a worker/receiver posterior.
- A Engine gera essa borda somente quando a DSL declara
  `StartsFromYeshuaModuleEvent`. O endpoint aceita apenas contratos declarados,
  restaura a identidade causal, persiste pelo caminho padrao de Inbox e exige
  autenticacao; nao criar nova rota manual por aplicativo.
- Automacoes particulares de um tenant nao devem ser incorporadas aos binarios
  do aplicativo. A saga publica fatos de negocio versionados por Outbox para
  uma automacao externa; a automacao reage chamando Commands publicos normais,
  autenticados, autorizados e idempotentes. O callback nao controla a saga de
  forma sincrona nem ignora validacoes do dominio.
- A primeira forma de extensao externa sera HTTP, com assinatura da mensagem,
  retry e identificador idempotente. Um futuro executor gerenciado de codigo do
  cliente deve preservar o mesmo contrato e rodar fora dos processos do
  aplicativo, em ambiente isolado por tenant, sem carregar binarios de cliente
  na API ou no Worker do Yeshua.
- Comandos gerados por `StepWait().HttpApi(...)` devem passar por
  `ISagaStepInvoker.Invoke(...)`; esse e o ponto unico para evoluir execucao
  direta do step e continuidade entre steps sem depender obrigatoriamente do
  ciclo do worker.
- No prototipo APS -> Fiscal por API, o `yInbox` recebido por modulo externo
  nao deve tentar acordar steps por coincidencia tecnica de `CorrelationId`.
  Uma ponte explicita de inbox para saga deve consumir apenas contratos
  conhecidos, iniciar ou acordar a saga local correspondente e preservar o
  `sagaCorrelationId` de origem quando houver continuidade de negocio.
- No APS ADM, o fluxo standard de carga deve começar como uma Saga declarada
  na DSL (`CargaStandard`) antes de nascer um novo conceito de Workflow. Cada
  cliente pode escolher uma saga hard coded/protegida para a carga quando o
  fluxo standard nao atender, mantendo a flexibilidade em codigo e nao em
  configuracao cadastravel.
- A saga standard de carga do APS deve parar sua responsabilidade na preparacao
  da carga, publicacao do contrato `CargaProntaParaEmissaoFiscal` e consumo do
  retorno fiscal. CT-e, MDF-e e encerramento pertencem ao modulo Fiscal e
  retornam ao APS por contratos de modulo Yeshua, nao por consulta direta entre
  modulos.
- Na integracao APS -> Fiscal, este projeto deve manter sob responsabilidade
  do APS a infraestrutura, os dados e os snapshots que nascem da carga. O Fiscal
  deve receber contrato estavel e suficiente para trabalhar sem consultar
  tabelas internas do APS. Miolos reais de comunicacao com SEFAZ podem ser
  preenchidos por agente/dev especializado depois, desde que respeitem as
  bordas declaradas pela DSL e os contratos versionados.
- Subdivisoes como calculo fiscal, montagem de XML, assinatura por certificado,
  validacao XSD e interpretacao de retorno SEFAZ comecam como metodos internos
  dos handlers de saga. Elas so viram steps de saga quando precisarem de retry,
  espera externa, observabilidade propria, retomada independente ou fronteira
  entre modulos/processos.
- A classificacao conceitual inicial de saga deve permanecer minima:
  `Intencao` executa e `IntencaoWait` aguarda estimulo. Detalhes como HTTP,
  tela, inbox, fila, polling ou worker sao transporte/politica tecnica do
  estimulo, nao novos conceitos principais.
- `StepWait.HttpApi("NomeDoCommand", input, output)` declara que o estimulo
  de um wait chega por command HTTP normal, seguindo o mesmo padrao de use case
  ja usado pela Engine.
- Um `StepWait` pode agrupar comandos filhos de tela quando a fase de negocio
  e livre/preparatoria. Cada filho continua sendo um Command normal gerado pela
  DSL, atualiza o estado do mesmo step e devolve simulacao/resumo quando
  aplicavel. Somente o command que valida/fecha a fase deixa o step avancar; os
  demais aplicam dados e chamam `SetWaiting()` novamente.
- `AddInboxListenerWorker(...)` tambem torna o step uma `IntencaoWait`, mesmo
  quando a DSL usou `AddStep(...)`, porque consumir inbox significa aguardar
  uma resposta externa para aplicar e continuar. `AddOutBoxPollingWorker(...)`
  sozinho nao torna o step wait; publicar uma mensagem nao implica esperar
  resposta.
- No codigo gerado, a propriedade do handler que representa essa espera deve
  se chamar `RequiresExternalStimulus`; evitar nomes como `IsAsync`, pois eles
  confundem espera externa da saga com `async/await` do C#.
- `StepWait.HttpApi(...).Immediate()` declara que, apos o command aceitar o
  estimulo, a API pode aplicar a resposta do step e executar a saga ate o
  proximo `IntencaoWait`, falha ou fim. Isso evita esperar o ciclo do worker
  quando a interacao de tela precisa avancar rapido, sem criar endpoint
  paralelo nem mecanismo fora da saga.
- A continuacao imediata nao deve criar runner paralelo de saga. A repeticao
  dos steps pertence a `ISagaExecutor.ExecuteUntilWait(...)`; a peca gerada no
  aplicativo fica limitada a carregar/travar/aplicar/salvar usando os
  repositorios do proprio app.
- `pendencia`: usar o metadado de `StepWait`/transporte para diferenciar
  execucao interna imediata, espera externa/manual e acordar de saga sem
  depender de inbox tecnico por coincidencia de correlacao.
- `pendencia`: representar ramificacoes de saga para sucesso, falha tecnica,
  rejeicao fiscal e retorno manual sem transformar alternativas em uma lista
  linear de steps obrigatorios.
- Falha tecnica transitoria de step pode agendar retry automatico; rejeicao de
  negocio ou fiscal deve falhar imediatamente, sem consumir tentativas iguais.
  A classificacao e informada ao executor por `SagaStepExecutionException`,
  mantendo a decisao de retry concentrada no executor compartilhado.
- Retry manual somente reabre step em estado `Failed`, zera seu contador e
  agenda a mesma saga para o Worker. A borda nunca executa o handler nem chama
  integracao externa diretamente; assim, retry automatico e manual percorrem o
  mesmo caminho operacional.
- `ProcessingScope` isola a execucao assincrona entre ambientes que compartilham
  o mesmo banco. API e Worker devem exigir `YeshuaProcessing:Scope`; a API grava
  esse valor em `ySaga`, `yInbox` e `yOutbox`, e o Worker somente processa
  registros do mesmo escopo.
  `LockedBy`/`LockedAt` continuam distribuindo e protegendo a concorrencia entre
  Workers dentro do escopo. Escopo nao representa versao, fila nova nem substitui
  o lock SQL existente. O campo pertence somente a essas tres entidades internas;
  nao e campo standard aplicado globalmente as entidades de negocio.
- `pendencia`: padronizar na Engine os repositórios internos de saga
  (`Save`, `ClaimRunnableSagas`, `ReleaseLock`, `SetPendingApply`) para todos
  os aplicativos, evitando copiar miolo custom entre apps.
- `pendencia`: garantir que publicacao de inbox/outbox gerada por um step de
  saga seja persistida no mesmo ciclo transacional da mudanca de estado do
  step. O prototipo APS ADM escreve diretamente no miolo do handler; a solucao
  padrao deve expor eventos/intencoes ao executor ou ao repository de saga.
- O DSL deve permanecer pequeno e controlavel.
- Preferir comportamentos fortes e nomes substituiveis.
- Evitar reflection no codigo gerado quando isso afetar performance.

## Comportamento De Dominio E Eventos

- Regras vindas de conceitos legados como before/after devem ser traduzidas
  para comportamento de dominio, especificacoes, politicas e eventos, nao
  copiadas como ciclo tecnico de persistencia.
- `DomainOperationContext` descreve a operacao de negocio, a borda de entrada,
  a intencao, usuario, tenant, trace, receiver, command, recordId e flags como
  migracao legada ou fonte confiavel.
- CRUD, use case, worker, importador e integracoes devem construir contexto e
  chamar o mesmo comportamento de dominio antes da persistencia ou da
  orquestracao especifica.
- Na reengenharia incremental do legado APS, a primeira fase deve ser
  CRUD-first: nao criar use cases para fluxos legados enquanto a borda CRUD
  representar corretamente a intencao. Use case so deve nascer quando surgir
  uma necessidade concreta que o CRUD nao expresse bem.
- Mapeamento de legado na DSL deve existir como metadata de transicao de dados,
  usando conceitos como `LegacySource` e `LegacyColumn`; ele nao deve virar
  alias nem remapeamento em repositories ou no caminho quente do CRUD.
- Entidades baseadas em visoes de leitura devem continuar sendo entidades na
  DSL, usando `FromView(nomeDaVisao)`. Esse conceito representa uma projection
  ou read model resolvido pelo repositorio de leitura do aplicativo; por padrao
  nao cria view fisica no banco nem DDL de tabela, mas permanece o mais proximo
  possivel de uma entidade normal nas bordas, DTOs, tela, commands, receivers e
  endpoints. Escritas contra `FromView`, quando existirem, devem poder ser
  retrabalhadas no codigo customizado do aplicativo sem exigir mudanca imediata
  no front; nao exige `ReadOnly`.
- `FromView` nao substitui `LegacySource`: `FromView` declara a visao
  operacional de leitura da aplicacao, enquanto `LegacySource` e metadata de
  transicao/migracao. Quando uma view fisica legada existir, ela pode ser usada
  como detalhe customizado do repositorio, sem virar obrigacao arquitetural.
- Abas de relacionamento nascem na declaracao da FK do filho, com
  `RelationTab`. A Engine monta a aba inversa na entidade pai a partir dessa
  FK logica, mesmo quando a FK nao existir fisicamente no banco legado.
- Abas customizadas pertencem a entidade como metadata pequena de tela,
  declaradas por `CustomTab`; renderizacao livre e provedores especificos
  permanecem no aplicativo.
- Botoes de acao de entidade devem expor use cases, nao metodos publicos soltos
  da entidade. Use cases podem publicar a acao na tela com metadata como
  `ExposeAsEntityAction`, e a execucao continua Command + Receiver.
- Conversoes de tipo/status/enumeradores entre legado e app novo devem nascer
  em migrations ou rotinas explicitas de transicao de base, preservando o
  codigo do aplicativo com os nomes atuais definidos pela DSL.
- Na reengenharia incremental do APS, entidades mutaveis devem preferir `Id`
  interno simples como identidade operacional do aplicativo. Chaves naturais ou
  legadas ficam como campos de negocio e metadata de transicao; chave composta
  so deve nascer quando houver necessidade concreta que justifique o custo no
  CRUD, nas telas, nas bordas e na operacao.
- Quando a borda cria uma entidade, o `DomainOperationContext` deve nascer
  antes da factory; a factory pode receber contexto e politica operacional para
  decorar tracking, mas preparacoes e validacoes de negocio continuam no
  `{Entidade}DomainBehavior`.
- A Engine gera `{Entidade}DomainBehavior` no Domain do aplicativo em
  `Migration` e cria o partial customizado protegido em `Custon`.
- O behavior gerado e responsavel pela borda previsivel: preparar, validar a
  parte estrutural atual, chamar validacoes customizadas e coletar eventos.
- O miolo customizado do aplicativo implementa preparacoes, validacoes,
  politicas condicionais e eventos especificos do dominio.
- Eventos de dominio representam fatos de negocio apos a validacao; entrega,
  retry e outbox continuam sendo politicas de infraestrutura/persistencia.
- Tracker de mudanca deve nascer no dominio, nao no banco: registrar o valor
  novo durante a mutacao da entidade e reconstruir o ciclo pela sequencia de
  eventos capturados.
- O dominio nao deve executar consulta adicional para obter estado antigo
  apenas para observabilidade; qualquer custo de I/O precisa nascer de um fluxo
  de negocio ou diagnostico explicitamente justificado.
- Todo campo gerado e potencialmente rastreavel sem engordar a DSL; a Engine
  gera constantes/masks por entidade/campo e a politica operacional decide em
  runtime o que fica ligado.
- A classificacao operacional de dados nasce como descritor estatico gerado
  pela Engine. Convencoes seguras classificam os campos por metadata e nome, e
  a DSL pode complementar casos especificos com `ClassifyOperationalData`.
  `NeverCapture` nunca pode ser habilitado pela tela nem atravessar o publisher
  ou os exportadores.
- O controle operacional usa `Component`, `Operation`, `Entity`, `RecordId`,
  `Field`, `Level`, `Depth` e `Mode`; o tracker de dominio usa o componente
  `DomainTracker` para nao herdar detalhamento generico por acidente. O modo
  usa o mesmo snapshot de politica, com valor padrao ou especifico por alvo, e
  e sincronizado da API para o Worker pelo mecanismo operacional existente.
- O diagnostico direcionado D2 pode selecionar `TenantId` e `UserId` a partir
  do `IExecutionContext` existente. O filtro deve ser avaliado nas bordas
  geradas ou compartilhadas antes de criar `Activity`, cronometro, tags ou
  payload; Command, repository, HTTP, Inbox, Outbox e execucao de saga devem
  propagar a mesma identidade sem criar mecanismo paralelo. A evidencia leva
  somente os IDs operacionais, nunca nome, e-mail, senha ou perfil do usuario.
  A busca da tela de controle e autenticada, limitada e devolve apenas a
  projecao minima necessaria para selecionar o alvo.
- Mensagens finais de falha ou rejeicao de Command podem ser publicadas como
  `ResultMessage` somente em D2 e quando esse campo restrito estiver
  explicitamente autorizado. Payload, campos do formulario e conteudo clinico
  nunca sao capturados por esse mecanismo.
- D3 e D4 permanecem reservados no vocabulario, mas nao sao ativaveis enquanto
  seus contratos de conteudo, autorizacao, custo e retencao nao forem definidos.
  A tela deve oferecer somente D2 enquanto essa decisao permanecer pendente.
- Quando desligado, o caminho quente deve pagar somente verificacoes baratas
  de politica/mascara: sem reflection, sem StackTrace, sem serializacao, sem
  interpolacao de strings e sem montagem de payload.
- `pendencia`: evoluir o tracker de dominio para suportar entidades com mais
  de 64 campos usando mascaras multiplas geradas; a versao atual evita erro de
  compilacao omitindo tracking de setter para campos alem da primeira mascara.
- Codigo especifico de comportamento pertence ao aplicativo; Shared contem
  somente contratos genericos e Engine contem somente geracao/templates.
- Evitar reflection no caminho quente: contextos, chamadas de behavior,
  validacoes e registros devem ser explicitos ou gerados.

## Performance No Caminho Quente

- O principio e: simples que funciona, com extrema performance.
- O Yeshua deve evoluir para permitir publicacao por .NET Native AOT
  (Ahead-of-Time), produzindo binarios nativos quando o ecossistema utilizado
  pelo aplicativo permitir.
- Nao ampliar dividas que dificultem trimming ou Native AOT: evitar descoberta
  dinamica de tipos, carregamento dinamico de assemblies, `dynamic`, geracao de
  codigo em runtime e reflection usada como mecanismo arquitetural.
- A Engine deve substituir descoberta runtime por codigo explicito gerado,
  incluindo registros de DI, mapeamentos, factories, metadata e serializacao
  source-generated quando aplicavel.
- Commands, Receivers, Workers e repositorios fazem parte do caminho quente.
- Reflection e proibida no caminho quente; metadata deve ser resolvida pela
  Engine durante a geracao ou, quando inevitavel, uma unica vez na inicializacao.
- Evitar lambdas defensivas, delegates, closures, serializacao, I/O, rede e
  alocacoes desnecessarias por execucao.
- Telemetria no caminho quente deve usar chamadas diretas e nunca lancar excecao
  para o fluxo de negocio; essa garantia pertence a implementacao da telemetria,
  nao a wrappers repetidos nos chamadores.
- A decisao de ligar ou desligar observabilidade deve acontecer antes de criar
  `Activity`, `Stopwatch`, tags, payloads ou serializacoes. Com a politica
  desligada, nenhuma dessas estruturas pode ser criada para a operacao.
- No nivel `Basic`, Commands de negocio selecionados emitem `Command.Started`
  e `Command.Completed`. Ciclos de polling cujo contrato de resultado implementa
  `IWorkerCycleResult` atualizam inicio, fim e contadores em memoria sem publicar
  `Command.Started`; a conclusao so publica resumo quando encontrou/processou
  itens ou houve falha/rejeicao. Ciclos vazios bem-sucedidos nao publicam logs.
  Em `Off`, o retorno deve ocorrer antes de escopo, cronometro, `Activity` ou
  publicacao operacional. Essa filtragem nao desliga traces nem cria heartbeat,
  agregador ou politica de infraestrutura paralela.
- A identidade imutavel de runtime deve ser resolvida uma unica vez pela
  injecao de dependencia e entregue ao logger/publicador, nunca reconstruida
  por evento no caminho quente.
- Erros D0 usam somente resumo sanitizado. Mensagem original e stack trace sao
  `Restricted` e somente podem aparecer quando a profundidade e a politica as
  autorizarem.
- Falha do sink ou provider de telemetria nunca pode alterar retorno, rejeicao
  ou excecao da operacao principal.
- Transicoes D1 entre componentes usam `OperationalEvidenceTransition` e o
  mesmo logger/publicador dos demais eventos. Nao criar pipeline paralelo para
  Saga, Inbox, Outbox, Worker ou dependencia externa.
- A narrativa de Inbox/Outbox registra identidade, mensagem, correlacao,
  duracao, outcomes e mudanca de fase, mas nunca inclui payload. Em `Off`, a
  decisao deve anteceder cronometro e montagem de evidencia.
- Repository D1 identifica a dependencia como `SQL` e usa `QueryId`; SQL bruto
  e parametros nunca fazem parte do evento operacional.
- Chamadas HTTP instrumentadas usam o handler compartilhado no cliente
  registrado. O baseline registra somente operacao, host, status, duracao,
  outcome e identidade causal; URL completa, query string, corpo, token e
  headers de autenticacao nao podem entrar na evidencia.
- O Yeshua usa `System.Diagnostics.ActivitySource` como API de instrumentacao e
  o SDK oficial do OpenTelemetry para processar/exportar spans. Nao usar
  reflection nem instrumentacao automatica no caminho quente enquanto ela nao
  respeitar a politica operacional do Yeshua.
- A retencao seletiva de traces pertence ao OpenTelemetry Collector, por tail
  sampling. Aplicacoes apenas classificam o span com atributos estaveis;
  erros, retries, falhas terminais, recuperacoes, sessoes diagnosticas e traces
  lentos devem ser preservados, enquanto traces saudaveis podem ser amostrados.
  Metricas e logs nao passam por essa poda.
- A saida de telemetria operacional e uma decisao estatica de implantacao por
  host, controlada por `OpenTelemetry:ExportMode`. `ConsoleJsonl` escreve spans
  e logs operacionais estruturados no stdout/Docker. `Otlp` envia spans e logs
  operacionais para o endpoint `OpenTelemetry:Otlp:Endpoint`. Os modos sao
  exclusivos: nunca emitir JSONL e OTLP ao mesmo tempo para a mesma telemetria.
- Cada registro retirado por worker inicia uma raiz tecnica independente; o
  lote de polling nao e pai dos traces dos registros processados em paralelo.
- `OperationalEntityId` e a identidade imutavel de vida da entidade, criada
  antes do primeiro insert e persistida como campo standard. Ela permite reunir
  historico de negocio entre varias bordas e traces, mas nao substitui
  `TraceId`/`SpanId`, que identificam execucoes tecnicas.
- `RootOperationId` identifica o fluxo de negocio quando houver uma correlacao
  mais ampla, como saga ou carga. `OperationalEntityId`, `RootOperationId` e
  `TraceId` devem permanecer conceitos separados e aparecer como atributos dos
  spans quando estiverem disponiveis.
- A identidade operacional de execucao possui quatro papeis distintos:
  `RootOperationId` identifica o fluxo completo, `OperationId` identifica a
  operacao logica, `ExecutionId` identifica uma tentativa e `CausationId`
  aponta para a execucao que causou a atual.
- A Engine gera essa identidade e sua propagacao nas bordas comuns; ela nao e
  declarada na DSL de dominio nem implementada manualmente em cada aplicativo.
- Na borda HTTP, os nomes padrao sao `X-Yeshua-Root-Operation-Id`,
  `X-Yeshua-Operation-Id`, `X-Yeshua-Execution-Id` e
  `X-Yeshua-Causation-Id`. Identificadores externos devem ser validados antes
  de entrar no contexto.
- A migration standard da Engine adiciona os quatro identificadores, como
  campos opcionais, em `ySaga`, `ySagaStep`, `yOutbox` e `yInbox`. Esses campos
  pertencem a infraestrutura assincrona e nao ampliam a DSL de dominio.
- Ao produzir Outbox ou Inbox, a borda captura a identidade ativa somente
  quando ela ja existe. Ao consumir, preserva raiz e operacao, cria um novo
  `ExecutionId` e usa a execucao anterior como `CausationId`.
- Tentativas de transporte e retries de Worker devem persistir a identidade
  mais recente. A tentativa seguinte nasce dela, sem trocar a operacao logica
  nem perder a cadeia causal.
- `QueueMessage` transporta a mesma identidade no envelope serializado. Cada
  adaptador concreto de fila deve iniciar a execucao do registro a partir
  desse envelope; o lote de polling continua fora da cadeia do registro.
- O estado da identidade deve ser inicializado de forma tardia. Consultar se ha
  uma execucao ativa nao pode criar GUID, `AsyncLocal`, scope ou payload; a
  criacao ocorre somente depois que a politica habilitar uma evidencia que
  precise da cadeia.
- Valores derivados de tipos, nomes, identificadores e queries devem ser
  gerados ou calculados uma unica vez, nunca repetidamente por chamada.
- Detalhamento de logs deve ser decidido antes de construir payloads ou
  serializar dados.
- Toda instrumentacao de alta frequencia deve ter custo medido por benchmark;
  conveniencia arquitetural nao justifica degradar o caminho quente.
- Saude de item de fila e uma projecao operacional, nunca um campo de negocio.
  Prometheus recebe somente contagens agregadas por fila e classificacao, sem
  identificadores. O mesmo repository que conhece o predicado real da fila
  fornece a lista individual limitada. O Worker so consulta essa lista quando
  a contagem agregada indicar doenca, publica no maximo os 25 piores itens e
  somente quando a doenca ou seu estado mudar. A deduplicacao em memoria deve
  ser limitada; itens saudaveis permanecem silenciosos. A evidencia individual
  contem apenas identidades operacionais e assinatura sanitizada do erro, nunca
  payload ou mensagem bruta.
- O diagnostico de filas deve seguir obrigatoriamente do macro para o micro:
  primeiro classificar a progressao da fila, depois a saude dos itens, depois
  a composicao das doencas e somente entao abrir evidencias, traces, logs e
  fontes de um item. O operador ou agente nao deve receber graficos tecnicos
  para correlacionar manualmente antes dessa conclusao.
- Saude da fila e saude dos itens sao eixos diferentes. Uma fila pode estar
  progredindo normalmente e conter itens com falha terminal; nesse caso a fila
  continua saudavel, os itens estao doentes e a conclusao geral pede atencao.
  Doenca tambem nao e causa: exception, SQL, dependencia, capacidade ou regra
  de negocio so podem ser afirmados depois da evidencia correlacionada.
- A classificacao causal minima de um item doente e `Technical`, `Business` ou
  `Unknown`. Ela deve ser informada pela borda que conhece o resultado e
  persistida no step da saga junto com natureza, origem, transitoriedade,
  possibilidade de retry e codigo estavel. O diagnostico de fila apenas projeta
  essa decisao e o Grafana apenas a apresenta; dashboard, Loki, MCP ou agente
  nao podem inferir categoria pela mensagem. Registros antigos ou bordas sem
  evidencia suficiente permanecem `Unknown`.
- Em exportacao OTLP por push, alertas de ausencia de heartbeat devem agregar
  as instancias ativas por servico e operacao. Series de uma instancia retirada
  por deploy permanecem temporariamente no Prometheus e nao podem, sozinhas,
  declarar o Worker indisponivel. A tela pode manter o detalhamento por
  `service_instance_id`; a indisponibilidade de uma replica concreta pertence
  a saude do container, enquanto a saude operacional acusa quando nenhuma
  instancia da operacao progride.
- Dashboards versionados do Grafana alimentam automaticamente o **Catalogo
  Semantico de Observabilidade** exposto pelo MCP privado. O adaptador e unico
  e generico: ele normaliza paineis, consultas, unidades, reducers, thresholds,
  variaveis e secoes semanticas; nao criar conversao MCP por grafico. Novo
  painel entra pelo JSON versionado e pelo contrato de descricao. Recurso nao
  reconhecido permanece visivel como normalizacao parcial. A ordem **Atualize o
  Catalogo Semantico de Observabilidade** cobre revisao integral, validacao,
  descoberta MCP e publicacao do pacote.
- A observabilidade de backup deriva somente do estado canonico e dos recibos
  que o controlador central ja valida. O storage envia uma projecao sanitizada
  e limitada pelo mesmo canal SSH restrito; a origem publica OTLP no Collector
  local por loopback. Nao criar daemon, porta publica, banco ou pipeline
  paralelo para observar backup. Falha de telemetria nunca altera estado,
  recibo, agenda ou resultado do backup. Identificadores de execucao, snapshot,
  erro, caminho e segredo permanecem fora das labels de metricas.

## Codigo Gerado E Codigo Customizado

- Entidades `Global()` nao possuem TenantID nem filtro contextual de tenant,
  mas continuam exclusivas do aplicativo. Nesta primeira versao exigem
  `InternalToUseCase(grupo, subgrupo, command)` com um unico proprietario
  `Internal()`. A Engine associa os repositories ao proprietario e nao gera
  CRUD executavel, endpoints, menu, lookup ou metadata publica da entidade.
  Commands internos continuam Command + Receiver, sem endpoint HTTP.
  Ownership e validado estaticamente na DSL, nao por reflection ou ACL nova.

O projeto ja usa a ideia de separar codigo gerado e codigo customizado.
Preservar e fortalecer essa divisao.

- Para compreender ou alterar comportamento gerado, ler primeiro a DSL, as
  migrations e os templates da Engine, que sao a fonte da verdade arquitetural.
- Nao varrer nem interpretar copias geradas de varios aplicativos para inferir
  como a arquitetura funciona. Depois de compreender a Engine, conferir no
  maximo uma saida gerada representativa e usar verificacoes objetivas para as
  demais.
- Arquivos `Migration` dos aplicativos sao saida da Engine, nao o lugar onde um
  comportamento padrao deve ser inventado ou corrigido manualmente.

- `Migration` representa codigo gerado ou regeneravel.
- `Custon` representa codigo customizado/protegido do usuario.
- O motor pode recriar bordas em `Migration`.
- A IA/dev deve trabalhar preferencialmente nas areas customizadas ou em pontos de extensao claros.
- Antes de alterar arquivos gerados, avaliar se a mudanca pertence ao template do motor.
- Evitar colocar regra de negocio em codigo que sera sobrescrito pelo motor.

## Propriedade Do Codigo

Esta divisao deve orientar a separacao dos projetos e impedir que a Engine ou o
Shared acumulem codigo pertencente a um aplicativo especifico.

### Engine

- Ferramenta de geracao.
- Templates e interpretacao da DSL.
- Nao contem codigo de aplicacao gerado.

### Shared

- Codigo estatico e generico.
- Independente de Clinica, MDF-e ou qualquer aplicativo.
- Contratos basicos, CQRS base, UnitOfWork, cache, logging, saga e outbox genericos.

### Aplicativo

- Todo codigo gerado pela Engine.
- Todo codigo customizado especifico do aplicativo.
- Miolos escritos por IA/dev.
- Integracoes especificas.

Regra resumida:

- Gerado e especifico pertence ao aplicativo.
- Customizado e especifico pertence ao aplicativo.
- Estatico e generico pertence ao Shared.
- Gerador, templates e interpretacao da DSL pertencem a Engine.

## Hosts De Infraestrutura Por Aplicativo

- A Engine cria uma API e um Worker locais para cada aplicativo do Studio.
- A Engine cria `Yeshua.<Aplicativo>.CQRS.Infrastructure.Shared` para codigo
  gerado ou customizado do aplicativo que precisa ser reutilizado por API e Worker.
- Os nomes seguem `Yeshua.<Aplicativo>.CQRS.Infrastructure.Api` e
  `Yeshua.<Aplicativo>.CQRS.Infrastructure.Worker`.
- API e Worker referenciam Domain, Application, RepositoryRead e
  RepositoryWrite do mesmo aplicativo.
- API e Worker referenciam o Infrastructure.Shared local do aplicativo.
- O Infrastructure.Shared local referencia o projeto estatico e generico
  `Yeshua.CQRS.Infrastructure.Shared` e os contratos do proprio aplicativo.
- Strategies declaradas pela DSL e seus miolos customizados pertencem ao
  Infrastructure.Shared local, nunca ao Shared global.
- Nao criar projetos adicionais `Api.Shared` ou `Worker.Shared`.
- Hosts gerados nao devem possuir referencia de runtime para `Yeshua.Engine`.
- Topologias de fila devem nascer da DSL do aplicativo; nunca fixar uma
  topologia de Clinica no host de outro aplicativo.
- `pendencia`: criar o Worker somente quando a DSL declarar fila, polling ou
  outro processamento em segundo plano.
- Toda saga declarada na DSL gera automaticamente a saude operacional da sua
  fila. A Engine deve gerar o mesmo predicado de elegibilidade para retirar
  trabalho (`ClaimRunnableSagas`) e para diagnosticar backlog, idade do item
  mais antigo e itens doentes; aplicativo nenhum deve copiar esse predicado em
  `Custon` nem registrar manualmente um probe de saga.
- A saude individual da fila de saga classifica somente evidencias tecnicas
  objetivas: espera excessiva, processamento abandonado, execucao recorrente,
  falha repetida e falha terminal. Prometheus recebe apenas contagens
  agregadas; a evidencia individual e limitada, sanitizada, deduplicada e
  publicada somente quando a doenca aparece ou muda. Mensagem de erro nao
  atravessa essa borda: somente assinatura SHA-256 e identidades causais.
- Filas particulares que nao nascem de saga declarada continuam usando
  `IWorkerQueueHealthProbe` como ponto de extensao. Elas so podem virar geracao
  automatica quando a DSL declarar de forma suficiente sua persistencia e seu
  predicado real de elegibilidade; nao inferir SQL nem criar diagnostico
  paralelo por convencao.
- O controle operacional pertence a cada aplicativo. A tela do aplicativo
  atualiza o singleton da propria API; o Worker do mesmo aplicativo consulta
  periodicamente essa API e atualiza seu singleton. Esse fluxo nao depende de
  API operacional central, banco adicional nem Front central.

## Memorias E Processamento De Midia

- Extensao solicitada em 2026-12-17: dois caminhos Python para obter video,
  no MESMO memorias-media-renderer, sem novo container, daemon, fila ou saga.
  Download direto yt-dlp (fixado, EJS empacotado, Node como dependencia do mesmo
  Docker) usa somente ID/canal capturados em publicacao 50/60 publica/nao listada;
  privado nao usa cookies nem token de upload. MP4 local tem precedencia; remoto
  e temporario, validado antes da extracao e removido ao encerrar a tentativa.
  Cliente Data Portability implementa initiate/state/download separados, sem
  polling longo no Celery: consentimento e escopos proprios, token somente em
  memoria/stdin, exportacao pendente devolve estado; nao e fallback automatico
  da tela nem OAuth novo implementado. ZIP e metadados devem identificar video
  e canal, com limites de bytes/tempo e sem extractall. Teste real local no
  video proprio XsgvyIglPZU baixou 216650 bytes e extraiu JPEG de 59047 bytes;
  API oficial testada com respostas/arquivos sinteticos, ainda sem grant real.
  Publicacao remota/merge autorizados; sem deploy nesta entrega.
  Guia operacional: docs/operational/memorias/RECUPERACAO_FOTOS.md.

- Decisao de recuperacao em 2026-12-17: o operador escolheu exclusivamente
  YouTube como copia permanente. A limpeza normalmente remove fotos E MP4;
  MP4 local e somente atalho temporario. Nao criar armazenamento permanente
  alternativo. A entrega de 16/12 recupera de MP4 local/enviado e NAO cumpre
  ainda a recuperacao automatica apos limpeza total. OAuth atual do canal nao
  fornece download pela YouTube Data API; obtencao autorizada do audiovisual
  segue pendente de validacao. Portability exige fluxo/aprovacao proprios e
  regiao elegivel (Brasil ausente na lista consultada). Nao prometer download
  com o token de upload nem usar cookies de navegador como credencial de
  producao. Aceite inclui ausencia de fotos/MP4, privacidade e canal proprio/
  standard; preservar saga/worker de midia existentes. Detalhes/fontes em
  docs/operational/memorias/RECUPERACAO_FOTOS.md.

- Recuperacao de fotos (2026-12-16): M000009 adiciona mapa interno por publicacao,
  contagem/data de fotos ausentes no album e origem da recuperacao na Foto.
  O mapa v1 empacota FPS, frames por foto, frame de referencia, IDs ordenados e
  rotacoes opcionais em Base64/varchar(max); cerca de 5,4 KB por mil fotos.
  Column.ReadOnDemand exclui esse campo das consultas geradas comuns. Nao existe
  tabela por frame, varredura periodica nem deteccao de cenas de videos antigos.
  ConsultarDisponibilidadeFotos verifica arquivos somente sob demanda e distingue
  ausencia de erro de I/O. RecuperarFotosAlbum inicia saga propria nas bordas
  Outbox/Inbox existentes; Python extrai uma imagem por vez e nao acessa banco
  ou YouTube. Aplica somente fotos ausentes, preservando vinculos/legendas/ordem,
  e identifica imagens derivadas do video, sem prometer pixels originais.
  Manifestos, MP4s e imagens recuperadas continuam volateis. Se o MP4 expirou,
  reutiliza StarSessionUpload/SendFile com sessao vinculada a publicacao e envio
  sequencial em partes; nao baixa audiovisual do YouTube. Sem backfill de
  publicacoes anteriores sem mapa. Guia: docs/operational/memorias/RECUPERACAO_FOTOS.md.

- As colunas atuais de Album, AlbumFoto e PublicacaoAlbum foram consolidadas
  em M000001 para recriacao da base de testes do Memorias. Nao aplicar essa
  reorganizacao como upgrade de uma base antiga: ela exige recriacao explicita
  do catalogo Memorias. Os Commands/scopes continuam nas migrations originais
  para preservar as assinaturas da projecao de autorizacao da Central.
- CanalStandard e o primeiro cadastro Global/InternalToUseCase do Memorias.
  ReservarCanalStandard e interno, usa repository com selecao/reserva atomica
  e nao guarda tokens ou secrets na tabela. O cadastro nao e preenchido
  automaticamente. Sem canal proprio cadastrado no tenant, a publicacao usa
  o pool standard; com canais proprios, exige um destino conectado desse tenant.
  O use case interno filtra conexoes autorizadas e reserva atomicamente entre
  as elegiveis, na mesma transacao da publicacao e saga. Consultar disponibilidade
  nao reserva nem incrementa contadores. Uma linha no banco nao autoriza um canal
  no Google. O cadastro do pool continua manual na base, sem CRUD publico.
- Credenciais YouTube agora pertencem ao tenant, em cofre criptografado v2;
  UserId identifica somente o ator e vincula o state OAuth a quem iniciou a
  autorizacao. Nao ha migracao automatica dos cofres antigos por usuario:
  esta versao descartavel requer reconectar os canais. Nenhum arquivo antigo
  deve ser apagado automaticamente. N aplicativos Google continuam pendentes.
- PublicacaoAlbum captura ConexaoYouTubeId, CanalYouTubeId,
  YouTubeCredentialTenantId, CanalStandardId e PrivacidadeYouTube. Upload e
  retomada usam exclusivamente esse destino, sem novo balanceamento nem troca
  de canal. Albuns e publicacoes continuam pertencendo ao usuario original.
- Canais standard nao aceitam Privado, pois o autor do album nao e dono do
  canal. Novos albuns da tela iniciam Nao listado; escolhas privadas existentes
  nao sao convertidas silenciosamente. Publico exige confirmacao da tela.

- A qualidade de video e classificacao tecnica do Memorias, separada de
  preco, plano e pagamento. IDs estaveis iniciais: 1 Economica (1280x720,
  CRF 23), 2 Padrao (1920x1080, CRF 18) e 3 Alta (3840x2160, CRF 18), todos
  a 30 fps. NULL/zero em dados antigos significa Padrao para preservar o
  comportamento anterior. IDs existentes nao devem mudar de significado.
- `Album.QualidadeVideo` e a escolha para a proxima publicacao;
  `PublicacaoAlbum.QualidadeVideo` captura essa escolha no pedido e fica
  imutavel. A saga monta dimensoes/CRF a partir da classe capturada, nunca da
  escolha atual do album em uma retomada. O renderer recebe parametros prontos
  no manifesto; nao decide preco, plano nem regra de classe.
- Classificacao de resolucao nao promete backup ou recuperacao exata das
  fotos. Todas as classes iniciais geram video de apresentacao com perdas.
  Cobranca, elegibilidade, pagamento e preservacao sem perdas sao revisoes
  futuras; nao rotular nenhuma classe como gratis ou paga antes dessa decisao.
- Modelos de apresentacao do Memorias sao presets estaticos do aplicativo:
  Classico (sem movimento), Romantico (zoom de aproximacao), Aventura
  (deslocamento lateral) e Celebracao (zoom de abertura). Os tres ultimos
  usam fades curtos pelo preto, nao um novo fluxo de saga.
- Album escolhe modelo, musica e volume; PublicacaoAlbum captura os tres
  campos imutaveis no pedido. O .NET traduz o preset em parametros do manifesto;
  Python apenas renderiza esses parametros. Quadros temporarios reservam margem
  para evitar recorte durante movimento. Originais permanecem intactos.
- O renderer processa uma foto por vez e grava um clipe MP4 ja no CRF/preset
  final. Orientacao, ajuste ao quadro, efeitos e compressao usam o mesmo
  processo FFmpeg, sem PNG intermediario. Todos os clipes
  usam resolucao, fps, formato de pixel, BT.709/faixa limitada e timebase iguais;
  a conversao de matriz/faixa ocorre no scale, nao apenas nos metadados.
  A montagem usa concat
  com copia do video, sem segunda compressao. Musica continua e fades de audio
  sao aplicados nessa mesma montagem. Duracao deriva da soma inteira de quadros.
  Decoder e filtros usam uma thread, encoder usa duas; o Docker mantem uma
  tarefa Celery por vez. A quantidade de fotos aumenta tempo e disco temporario,
  nao deve criar um grafo de filtros ou decoders proporcional ao album.
- Temporarios de renderizacao ficam em diretorio privado da tentativa no mesmo
  volume do video de destino, nao em memoria. O arquivo final so e substituido
  apos sucesso do FFmpeg; falhas preservam um resultado anterior e limpam os
  temporarios da tentativa enquanto o processo Python consegue tratar a falha.
  Encerramento abrupto do processo/container pode deixar temporarios orfaos;
  limpeza posterior e retomada de clipes entre tentativas ficam como evolucao.
  Os testes de volume e o benchmark comparativo ficam em tests/Media/Memorias;
  RSS local amostrado nao substitui validacao do limite cgroup do Docker Linux.
- O catalogo inicial de musicas e curado, versionado e restrito a faixas com
  licenca comprovada. As tres faixas Kevin MacLeod CC BY 4.0 ficam em
  `infra/Memorias/DockerCompose/music`, com fonte, creditos e SHA-256. O deploy
  padrao verifica e copia para `persistent/memorias/music`; nunca substituir
  bytes de uma chave versionada. O envio YouTube acrescenta a atribuicao da
  musica capturada na publicacao. Sem musica e volume zero sao escolhas validas.
- Esse catalogo nao e uma integracao de listagem da Biblioteca de Audio do
  YouTube. A tela oferece link para ela; nao raspar o Studio nem prometer
  ausencia de Content ID para obras obtidas de terceiros. A previa de musica
  e streaming autenticado pelo IFileStorage, carregado somente ao clicar Ouvir.

- A configuracao OAuth do aplicativo pode ser salva pelo Estudio via Commands
  gerados, mas e global por ProcessingScope e restrita ao par TenantId/UserId
  administrativo definido pela implantacao. O papel legado Admin emitido para
  todos pela Central nao autoriza essa operacao. Ausencia desse par fecha o
  acesso; scopes de DSL sao metadata, nao uma guarda suficiente nesta fase.
  A configuracao fica cifrada no volume privado ja existente; a chave interna
  e persistente, nunca exibida nem editada pelo Front. API e Worker recebem
  snapshots por escopo de DI, sem novo polling ou restart para aplicar a tela.
  Atualizacao de segredo preserva tokens e recibos; mudar o Client ID requer
  revisao operacional. Configuracao do aplicativo nao autoriza nenhum canal.
- Grupos de use case repetidos em migrations devem gerar os tipos complexos
  compartilhados considerando todas as declaracoes do grupo, para a migration
  posterior nao apagar contratos usados por commands anteriores.

- O Estudio Memorias e uma tela unica customizada do Front Central, ancorada
  por `AddCustomPage` na DSL do modulo MEM. Ela reutiliza CRUD de Album/AlbumFoto,
  upload padrao e commands de YouTube/publicacao, sem novo fluxo de backend.
  Status e fatos dos steps sao consultados somente na entrada/interacao do
  usuario ou pelo botao Atualizar status, nunca por polling automatico.
  A extensao `dashboard` do Memorias abre o estudio como tela inicial; as
  telas genericas continuam acessiveis pelo menu padrao.
- O link de compartilhamento pertence ao album aberto e vem da ultima
  PublicacaoAlbum confirmada (50/60) do mesmo album e usuario, com ID YouTube
  valido. Historico selecionado, tentativa pendente ou falha posterior nao
  trocam esse link por outro album; nao duplicar a URL em Album. Consultas
  principais de Album e PublicacaoAlbum fixam UserId pela sessao no repository
  Custon, mesmo se o cliente omitir ou enviar outro usuario. Tenant continua
  aplicado pela query gerada; leituras internas da saga permanecem separadas.
- Copiar/compartilhar envia somente a URL canonica do video, nunca token,
  endereco da sessao ou link da pagina inteira. Clipboard bloqueado ou ausente
  usa copia local e, se tambem falhar, mantem o link visivel e selecionado.
  Compartilhamento nativo depende do navegador/HTTPS; WhatsApp e email sao
  compositores abertos somente por clique. Nenhuma dessas acoes muda a
  visibilidade do YouTube. Privados exigem a conta Google autorizada ou convite;
  acesso por link para terceiros requer escolha explicita de Nao listado ou
  Publico. Videos ja enviados podem ser gerenciados no YouTube Studio.

- O upload YouTube persiste sessao resumable e recibo cifrados no repositorio
  privado do aplicativo, com lock por publicacao e vinculo imutavel a dono,
  conexao, canal, chave/hash/tamanho do video. Retry consulta a mesma sessao
  antes de enviar bytes; sessao expirada ou confirmacao ambigua exige revisao,
  nunca recriacao automatica que possa duplicar videos.
- Testes CRUD gerados oferecem `CustomizeExecution` em Custon para entidades
  cujo ciclo exige commands. No Memorias, PublicacaoAlbum comprova leitura e
  bloqueio de criacao CRUD; o fluxo completo pertence ao BusinessSmoke da saga,
  sem liberar escrita arbitraria apenas para satisfazer o teste generico.

- O transportador de midia busca Outbox por `ProcessingScope`, sem restringir
  o lote ao tenant vazio do processo, e restaura tenant, usuario e identidade
  de cada registro antes da entrega. O retorno FFmpeg resolve explicitamente
  o step de renderizacao e sua saga no mesmo escopo antes de gravar Inbox.
- `pendencia`: aplicar os filtros obrigatorios `NeedBeWhere`, incluindo
  `ProcessingScope`, tambem nas queries geradas por `WhereContext`.
- O upload de fotos reutiliza `yFileUpload`, `StarSessionUpload`, `SendFile` e
  `IFileStorage`. Na primeira versao, cada sessao recebe uma foto de ate 25 MB;
  o token opaco e o `OperationalEntityId` da sessao, validado por tenant,
  usuario, album, estado e prazo de uma hora. A conclusao da sessao, a `Foto`
  e seu vinculo `AlbumFoto` sao persistidos na mesma transacao. O storage usa
  `persistent/memorias/photos`, compartilhado com o worker FFmpeg.
- A orientacao manual da foto pertence ao vinculo `AlbumFoto.Rotacao`, em
  graus horarios absolutos (0, 90, 180 ou 270), nao ao arquivo original. O
  upload pode informar esse valor e a alteracao posterior usa o Command
  `FotosGirarFoto`, validando tenant/usuario e impedindo mudancas durante a
  publicacao. O campo fica imutavel no CRUD para nao ser zerado ao editar
  legenda/ordem. Registros antigos sem valor sao lidos como zero.
- A previa privada de foto usa o ponto de extensao `Custon/EndPoints.cs` da
  API do Memorias para streaming autenticado, sem cache, do `IFileStorage`,
  apos leitura/ownership pelo repository. E uma borda binaria especifica do
  aplicativo; nao cria storage publico, endpoint CRUD paralelo nem entrega
  tokens em URL. O Front reutiliza essa borda para miniaturas proximas da
  tela, uma requisicao por vez, reduzindo cada imagem a no maximo 320 pixels
  no maior lado e liberando o original temporario. Essas miniaturas ficam
  somente na memoria da tela e sao liberadas ao trocar album ou sair.
  A previa ampliada continua sendo carregada apenas ao clicar na foto.
  A chave de foto usa `photos/{TenantID}/{yFileUpload.Id}/{arquivo}`, nao UserId
  no segundo segmento. A leitura confirma tambem a sessao concluida, dono,
  tenant, caminho exato e tamanho pelo repository de upload antes de abrir o
  arquivo. Nao renomear arquivos nem afrouxar a verificacao de propriedade.
- O Estudio agrupa miniatura, legenda, ordem, rotacao, salvar e excluir no
  mesmo item da foto. Previa de envio sai quando a lista persistida confirma
  o lote, sem duplicar a foto em duas listas. Upload automatico, paginacao,
  Commands e bloqueio durante publicacao permanecem no caminho existente.
- O manifesto inclui `rotationDegrees` por foto (ausencia significa zero).
  O renderer normaliza orientacao de metadados e giro manual em quadros
  temporarios antes de concatenar; originais e hashes do upload permanecem
  intactos. Nao alterar a orientacao somente na tela ou regravar o original.
- O aplicativo Memorias reutiliza o caminho assincrono padrao do Yeshua:
  Saga -> Outbox -> RabbitMQ/Celery -> Worker Python -> RabbitMQ -> Inbox -> Saga.
- Ponto de atencao para externalizar servicos de midia: ManifestPath e uma
  chave relativa, nao URL HTTP nem caminho absoluto da VPS. O renderer atual
  depende de acesso ao storage compartilhado para manifesto, fotos, musicas e
  video de saida. A fila remota nao entrega esses arquivos por si so. Antes de
  separar hosts, planejar acesso/transferencia e retorno com autenticacao,
  isolamento de tenant e ciclo de vida dos volateis, sem escolher transporte
  novo agora nem dar ao Python acesso direto ao banco do aplicativo.
  Antes de propor mecanismo novo, verificar o suporte HTTP nas abstracoes e
  providers de storage existentes (IFileStorage/GetBaseUrl) e reutilizar esse
  caminho se atender ao acesso remoto e sua autorizacao. Gerar URL nao comprova
  por si so leitura remota funcional; essa verificacao ficou para etapa futura.
- O renderer Memorias confirma a tarefa Celery antes da execucao
  (`task_acks_late=False`), sem retry automatico de renderizacao. A demora do
  FFmpeg nao mantem a entrega ativa sem ACK. Queda apos o aceite pode deixar a
  publicacao sem retorno; nesta fase a recuperacao e um novo pedido manual,
  sem controlador persistente de jobs em arquivos no Python. Isso nao promete
  entrega/executacao exatamente uma vez; reserva antecipada e falhas de
  transporte ainda precisam de validacao operacional.
- Novos pedidos do mesmo album respeitam cinco minutos desde
  `PublicacaoAlbum.SolicitadaEmUtc`, independentemente do status anterior.
  O command aplica a regra por repository, na mesma transacao que grava
  publicacao e saga, com trava do album por tenant/usuario para serializar
  requisicoes simultaneas. O Front libera somente o envio manual apos o
  intervalo, com aviso se a publicacao anterior ainda puder estar ativa.
  O temporizador local nao consulta status nem reenvia o pedido. Cinco minutos
  limitam novos pedidos; nao significam fim, cancelamento ou timeout do render
  anterior. Nao criar retry automatico agendado nem alterar a saga antiga.
- A saga de publicacao do Memorias deve começar no pedido de publicacao do
  album, por exemplo no use case `SolicitarPublicacaoAlbum`. O album existir
  com fotos ainda e preparo de dados; ao solicitar publicacao, a saga cria ou
  vincula `PublicacaoAlbum`, gera manifesto, publica renderizacao, aguarda o
  resultado do FFmpeg e depois coordena o upload ao YouTube. Portanto a saga
  nao começa depois de o album ja estar publicado; ela e justamente a
  coordenacao da publicacao.
- O worker Python de midia pertence ao aplicativo Memorias e tem responsabilidade
  unica: transformar um manifesto de fotos em video por FFmpeg. Ele nao acessa
  banco do aplicativo, nao decide regra de negocio e nao armazena credenciais do
  YouTube.
- Mensagens de fila carregam somente identificadores, correlacao e a chave do
  manifesto no storage. Fotos e videos nunca trafegam dentro da mensagem.
- OAuth, tokens e envio ao YouTube pertencem ao miolo customizado .NET do
  aplicativo Memorias, usando a API oficial. A Engine gera somente as bordas,
  a saga e os pontos de extensao dessa integracao.
- Classificacao de 2026-10-19: Memorias/YouTube nao e excecao. Configuracao de
  integracao externa pertence ao aplicativo, nao a configuracao do ambiente. Inclui
  Client ID/Secret, chave de protecao, OAuth e tokens. Preservar tela, cofre,
  bootstrap privado quando utilizado e precedencia existentes. A leitura do
  bootstrap pertence ao deploy Memorias, sem distribuir esses valores aos
  outros apps. SQL, RabbitMQ e JWT compartilhados seguem a politica geral da
  infraestrutura. Esta decisao nao migrou arquivos nem alterou runtime.
- Um usuario pode gerenciar N conexoes YouTube dentro do seu tenant. Cada
  conexao identifica um canal autorizado e possui ID estavel; ela nao e apenas
  um email Google nem um token global do servidor. Reconectar o mesmo canal
  preserva o ID, enquanto conectar outro canal cria outra conexao.
- Canais proprios pertencem ao tenant, nao exclusivamente ao usuario que
  autorizou o OAuth. Albuns e publicacoes continuam isolados por usuario.
  A gestao usa os Commands autenticados existentes; uma permissao administrativa
  especifica do tenant continua pendente de definicao, sem inventar roles locais.
- Canais standard pertencem a plataforma e atendem tenants sem canais proprios.
  O servidor seleciona e reserva um destino elegivel com protecao contra
  concorrencia; o navegador nao escolhe o titular da credencial de servico.
  A selecao fica fixa na publicacao. Perda de autorizacao de canal proprio nao
  autoriza fallback silencioso para outro canal ou para a plataforma.
- Preparacao futura para N aplicativos Google: distinguir projeto/aplicativo
  OAuth, conexao autorizada e canal. Cada conexao deve ficar vinculada ao
  aplicativo que a autorizou; cada publicacao deve preservar esse vinculo e a
  identidade do tenant responsavel pela credencial em todas as retomadas.
  A integracao atual permanece o aplicativo inicial, sem trocar seu Client ID.
  A transicao descartavel para o cofre v2 exige reconectar canais. Cadastros/runtime para N
  aplicativos, projetos e dominios ainda sao pendencia, nao capacidade entregue.
- Dominios e callbacks pertencem a configuracao da implantacao/integracao;
  adicionar um dominio ou uma conta Google nao cria cota adicional de API.
  Aplicativos adicionais atendem usos legitimamente distintos, sem sharding
  de projetos ou troca automatica de contas/aplicativos para evadir cotas,
  bloqueios ou restricoes do YouTube. Esgotamento da cota do projeto exige
  espera ou ampliacao oficial, nao failover para outra credencial.
- A tela permanece unica: sem canais proprios do tenant, ocultar o seletor e
  usar o destino gerenciado; com canais proprios, mostrar o seletor. A gestao
  opcional fica na configuracao existente. Selecao de fotos deve iniciar o
  upload sem exigir outro clique. Varias publicacoes do mesmo album permanecem
  registros separados, com seus respectivos destinos e links. O seletor
  condicional e o balanceamento estao implementados.
- No estudio, Novo album abre apenas um rascunho local. Digitar, sair do campo
  ou pressionar Enter nao salva. Selecionar fotos valida e salva o album antes
  de abrir o seletor; Publicar salva alteracoes pendentes antes de solicitar a
  publicacao. Nao existe botao Salvar album nem autosave por tempo.
  Se a espera pelo servidor expirar a permissao do navegador para abrir o
  seletor, um segundo toque usa o album ja confirmado, sem cria-lo novamente.
  Confirmar fotos inicia o upload sequencial existente. Falhas conservam sessoes
  e fotos confirmadas para Tentar novamente, sem retry automatico ou polling.
  Essa retomada e local a pagina aberta, nao uma promessa apos fechar/recarregar.
- A publicacao captura `ConexaoYouTubeId`, `CanalYouTubeId` e
  `YouTubeCredentialTenantId` quando e solicitada. O Worker usa esse destino,
  nunca a ultima conta conectada ou um canal padrao implicito. Desconexao ou
  perda de autorizacao deixa a publicacao pendente para retomada manual, sem
  trocar de canal. O CRUD de publicacao nao altera esses vinculos: a entidade
  e controlada pelos comandos de solicitar/retomar e pela saga.
- No prototipo, os tokens de N conexoes sao cifrados com AES-256-GCM em um
  repository privado do aplicativo, por escopo/tenant/conexao. O volume
  `/root/YeshuaMemoriasSecrets` pertence somente a API e Worker .NET; nao e
  storage de midia e nao e montado no renderer Python ou no gateway. A chave
  e o Client Secret permanecem fora do repositorio, na configuracao protegida
  carregada pelo deploy padrao.
- A modalidade simplificada futura tambem usa usuario autenticado: o cliente
  recebe uma identidade/perfil limitado dentro do tenant vinculado a essa
  modalidade, mesmo quando a experiencia comercial for chamada de anonima.
  Ela reutiliza Album, Foto, PublicacaoAlbum e a saga, com canal gerenciado
  pelo servico e configuracoes YouTube ocultas do cliente. O solicitante e o
  responsavel pela credencial sao papeis distintos; a autorizacao para usar
  conexao de servico deve vir de politica confiavel do tenant, nunca de um
  UserId/tenant/canal enviado livremente pelo navegador.
- `pendencia`: entrada simplificada, perfil limitado, confirmacao idempotente
  de pagamento e entrega do link ao cliente.
  Pagamento precisa ser confirmado no servidor antes de liberar a publicacao;
  nao criar endpoints abertos de upload/publicacao nem inferir pagamento por
  retorno de tela. Esta modalidade nao foi implementada no primeiro ciclo OAuth.
- O Front do Memorias nao deve usar polling automatico de status de publicacao
  nesta fase. Para evitar milhares de requisicoes passivas, a primeira versao
  deve expor um botao manual de atualizar status/consultar publicacao. Polling
  automatico, backoff, SSE ou WebSocket ficam como revisao futura explicita,
  somente apos decisao operacional sobre carga, limites e experiencia.

## Front Central

- `Yeshua.Central.CQRS.Infrastructure.Front` e a unica fonte da verdade do
  Front, o unico host publicavel e o unico lugar onde melhorias visuais,
  paginas genericas, catalogo e customizacoes de tela devem ser alterados.
- A Engine nao cria, sincroniza, replica nem compoe projetos de Front. A DSL
  dos Studios continua gerando menus, permissoes e metadata entregues pelas
  APIs, mas nao gera arquivos, manifestos ou projetos de Front.
- Os projetos de Front dos aplicativos e o antigo
  `Yeshua.CQRS.Infrastructure.Front` foram removidos depois da consolidacao.
  Nao recriar Front por aplicativo nem manter copias da implementacao central.
- O catalogo de aplicativos, suas rotas logicas e os caminhos de assets sao
  mantidos diretamente no Front Central, inicialmente em `applications.json`.
- Entradas diretas como `/memorias` abrem a mesma SPA com `app=Memorias`.
  O parametro preserva a selecao durante o login da Central e, quando autorizado,
  seleciona o aplicativo pelo fluxo existente de `GET /getMenu`. A selecao e
  consumida apos a entrada para permitir trocar de aplicativo normalmente;
  nao cria login, token ou Front separado nem concede acesso ao aplicativo.
- O Front chama rotas logicas como `/apps/clinica/yapi` e
  `/apps/fiscal/yapi`; Nginx ou outro gateway resolve a API fisica. O navegador
  nao deve conhecer portas ou nomes internos dos containers.
- A central autentica e emite o token. Cada API de aplicativo valida o mesmo
  token e continua sendo dona das suas regras e dados.
- O catalogo do Front Central e mantido diretamente no proprio projeto. Criar
  uma conta registra somente Tenant e usuario proprietario, sem conceder
  modulos nem acoplar identidade ao catalogo.
- A Central conhece apenas catalogos de aplicativos e suas rotas logicas. Ela
  nao declara, replica nem reconstrui os modulos ou menus internos dos outros
  Studios.
- O Front mantem somente um token ativo em `localStorage.token`. Nao guarda em
  paralelo token da Central e tokens de cada aplicativo.
- Todo token da plataforma preserva o `TenantId` numerico global, a identidade
  operacional global do usuario e a lista completa de catalogos autorizados. O
  token tambem informa `tokenOrigin` e `application`, deixando explicito quem o
  emitiu e para qual aplicativo ele esta escopado.
- A entrada em um aplicativo acontece pelo `GET /getMenu`, que ja representa a
  abertura do modulo. Quando o token atual pertence a outro escopo, essa borda
  valida o catalogo, cria ou localiza `yTenant` com o mesmo `TenantId` da
  Central, cria ou localiza o `yUser` local e devolve em
  `X-Yeshua-Application-Token` um novo token escopado ao aplicativo. O Front
  substitui o token atual e segue usando o fluxo existente.
- APIs de negocio aceitam somente o token escopado ao proprio aplicativo. Um
  token de outro aplicativo pode ser usado apenas na politica de entrada do
  modulo, nunca diretamente nos endpoints internos.
- `yTenant.Id` e uma identidade numerica global: somente a Central reserva o
  valor por `yTenantIdGlobalSequence`, e os demais aplicativos persistem o mesmo
  numero sem `IDENTITY`, sem nova alocacao e sem tabela de de/para. A DSL marca
  essa propriedade com `GlobalIdentity("Central")`; geradores e schema so
  expoem o alocador no aplicativo declarado como autoridade.
- `yUser.Id` tambem e uma identidade numerica global reservada exclusivamente
  pela Central. Ao abrir um aplicativo, o token leva o mesmo `UserId` e a
  aplicacao materializa `yUser` com esse valor explicito, sem identity local,
  `centralUserId`, `userIdentity`, `OperationalEntityId` ou tabela de de/para.
  Isso faz o `UserId` dos campos standard, logs e auditorias ter o mesmo
  significado em todos os modulos.
- Usuarios tecnicos entre modulos seguem a mesma identidade global, mas devem
  ser provisionados explicitamente no aplicativo de destino. A recepcao de um
  evento rejeita configuracao ausente e usuario tecnico ainda nao provisionado;
  nunca cria usuario silenciosamente a partir de uma chamada de infraestrutura.
- Eventos entre modulos carregam obrigatoriamente o `TenantId` global. O
  transporte HTTP assina metodo, caminho, modulo de origem, timestamp,
  `MessageId` e corpo com HMAC SHA-256; a API de destino valida assinatura,
  janela de tempo, contrato, tenant previamente provisionado e configura um
  usuario tecnico local antes de gravar o `yInbox`.
- A renovacao futura pertence a Central: ela podera reemitir o token a partir
  das identidades globais preservadas em qualquer token Yeshua. Ate essa borda
  ser implementada, expiracao exige novo login e nao justifica armazenar dois
  tokens no navegador.
- Definicoes centrais de autorizacao continuam tendo a DSL de cada Studio como
  fonte. Na execucao normal do Studio, `CentralAuthorizationSchema` projeta no
  banco Central somente modulos e scopes declarados pelas migrations daquele
  aplicativo; nao existe chamada para a API Central nem copia de fonte entre
  projetos.
- A projecao central preserva semantica de migration e usa a identidade
  composta `(ApplicationKey, MigrationId)`, permitindo que diferentes Studios
  possuam `M000001`. O ledger `yAuthorizationMigrationVersion` e independente
  da `MigrationVersion` do banco de cada aplicativo.
- O hash da parte de autorizacao impede alteracao silenciosa de migration ja
  aplicada. Mudancas posteriores de modulo ou permissao devem nascer em nova
  migration.
- O catalogo central armazena definicoes e sua origem; concessoes para tenant,
  perfil e usuario continuam sendo responsabilidade da Central e nunca podem
  ser sobrescritas pela execucao de um Studio.
- A aquisicao de um aplicativo grava uma concessao de catalogo para o Tenant,
  sem usar `yTenantModule` ou `yUserModule`. Um novo login inclui os catalogos
  permitidos na claim `userCatalogs`.
- O Front mostra os catalogos permitidos e nao carrega todos os menus durante o
  login. Quando o usuario entra em um aplicativo, o Front aponta para a API
  indicada no catalogo central e executa `GET /getMenu`.
- Cada API gera e entrega seu proprio menu a partir da DSL do respectivo Studio.
  A claim de catalogo autoriza a entrada no aplicativo; modulos e grupos
  internos continuam pertencendo exclusivamente ao aplicativo.
- `userModules` permanece temporariamente como compatibilidade de autorizacao,
  mas nao controla o catalogo central.
- A troca de aplicativo no Front altera apenas a rota logica da API e recarrega
  os assets customizados correspondentes que ja pertencem ao Front Central. A
  primeira versao recarrega a pagina ao trocar de aplicativo para evitar estado
  e extensoes cruzadas.
- As tabelas internas Y continuam presentes em todos os aplicativos. Esta
  mudanca nao centraliza, remove nem inventaria tabelas Y; preserva a futura
  possibilidade de replicacao.
- `yTenantApplication` e a tabela Y padrao que representa quais aplicativos de
  primeiro nivel estao autorizados para um tenant. Sua estrutura nasce em
  migration S da Engine e existe em todos os bancos; no modelo atual, somente a
  Central concede ou revoga aplicativos. Catalogo comercial, apresentacao e
  precificacao continuam sendo conceitos exclusivos da Central.
- `yTenantApplication` nao substitui `yTenantModule`: a primeira controla a
  entrada do tenant em um aplicativo, enquanto a segunda controla modulos
  internos do proprio aplicativo.
- Customizacoes visuais de aplicativos devem ser migradas conscientemente para
  o Front Central; nao existe copia automatica nem projeto de Front intermediario.
- Executar qualquer Studio nao pode criar Front nem alterar arquivos do Front
  Central.
- `wwwroot/Custon` do Front Central e codigo normal da aplicacao e deve ser
  editado diretamente, sem sobrescrita ou regeneracao pela Engine.
- Telas customizadas completas de aplicativo devem ter ancora pequena na DSL
  como metadata de modulo, por exemplo `AddCustomPage`, para permitir menu,
  permissao, descoberta e operacao; HTML, CSS, JS e provedores ficam no Front
  Central em `wwwroot/Custon/Apps/<Aplicativo>`.
- Todo artefato visual especifico de aplicativo deve ficar no Front Central em
  `wwwroot/Custon/Apps/<Aplicativo>`. O arquivo raiz
  `wwwroot/Custon/extensions.js` permanece apenas como carregador das
  customizacoes mantidas no proprio Front Central.
- Paginas operacionais genericas pertencem ao Front Central. O catalogo de
  entidades e campos dessas paginas e gerado estaticamente pela Engine na API
  de cada aplicativo, sem reflection; a pagina generica compoe a interface a
  partir desse catalogo local.
- Agrupamentos de menu devem nascer na DSL como metadata de modulo, por
  exemplo `AddMenuGroup`, `AddMenuGroupByPrefix` e `AddRemainingMenuGroup`.
  O front padrao apenas renderiza a arvore entregue por `/getMenu`; regras
  especificas de organizacao nao devem ficar escondidas em extensoes custom
  quando forem parte da navegacao/permissao do aplicativo.
- Melhorias genericas devem ser feitas diretamente no Front Central e nao sao
  propagadas pela Engine.
- Gravacao, upload de audio e futura transcricao sao capacidades genericas do
  Front Central, nao funcionalidades exclusivas de Clinica.
- Configuracoes de banco, certificados e outros dados de um aplicativo nao
  pertencem ao Front Central.
- A ajuda contextual e unica no cabecalho e no menu da conta de todos os
  aplicativos. `help-prompt.js` copia um prompt para o GPT com metadata de
  navegacao, IDs tecnicos de tenant/usuario/registro e horario, orientando o uso
  autorizado do conector Yeshua Inteligencia Operacional. Paginas customizadas
  identificam a tela por `data-help-screen`/`data-help-title` ou pela metadata
  do menu; nunca obter contexto varrendo textos ou valores dos formularios.
  A copia e local, sem consultar APIs, criar tarefas, recarregar a tela ou
  interromper gravacoes. Nao copiar tokens, senhas, query string nem conteudo
  dos registros. Se a area de transferencia for bloqueada, oferecer copia manual.

## Smoke Tests De API Por Aplicativo

- `Yeshua.CQRS.Tests.Integration.Api.TestKit` contem apenas a infraestrutura
  estatica e generica para testes de integracao HTTP.
- A Engine cria um projeto de smoke tests para cada aplicativo, seguindo
  `Yeshua.<Aplicativo>.CQRS.Tests.Integration.Api.Smoke`.
- Cada projeto recebe somente entidades, ordem de dependencias, configuracao e
  customizacoes do proprio aplicativo.
- Sagas declaradas na DSL podem gerar smoke tests E2E opt-in no projeto do
  aplicativo. A borda gerada valida a estrutura da saga, autentica, chama API,
  consulta `ySaga`/`ySagaStep` e espera um resultado; o miolo customizado
  define como iniciar a saga e qual evidencia de negocio/infraestrutura prova
  que o fluxo avancou.
- Testes E2E de saga devem exercitar API, banco, worker, repositorios e
  observabilidade real quando possivel. Testes mockados continuam uteis para
  regras finas, mas nao substituem a validacao do caminho operacional completo.
- Endpoints gerados sao relativos a `BaseUrl`, permitindo hospedar um
  aplicativo na raiz e outro em um prefixo como `/mdfe/`.
- Smoke tests sao executados pelo Test Explorer ou `dotnet test`; iniciar o
  projeto com F5 nao representa a execucao da suite.

## Studio Como Camada De Especificacao

`src/Studio` representa a camada de especificacao da Engenharia Yeshua.
Dentro dela podem existir varios projetos de dominio diferentes. Cada projeto
de Studio deve ser entendido como um conjunto de especificacoes que alimenta a
engine, nao como a aplicacao final em si.

Um projeto de Studio pode declarar, via DSL/metalinguagem:

- Modulos.
- Entidades.
- Colunas.
- Relacionamentos.
- Enumeradores.
- Queries.
- Permissoes.
- Agentes.
- Menus.
- Use cases.
- Sagas.
- Policies de execucao.
- Integracoes e topologias de fila.

A engine deve permanecer generica e independente do dominio especificado no
Studio. Projetos concretos dentro de `src/Studio`, como o exemplo de clinicas,
servem como referencias praticas e fixtures de validacao, mas nenhuma regra da
engine deve ficar acoplada a um dominio especifico.

A relacao correta e:

`Studio/*` especifica -> `Yeshua.Engine` interpreta -> `CQRS/Application`,
`CQRS/Domain` e `CQRS/Infrastructure` recebem codigo gerado -> IA/dev preenche
os miolos customizados.

## Conectores Externos E Tokens

- Conectores externos representam bordas tecnicas para integracao com sistemas
  de terceiros, legados ou clientes que precisam manter contratos existentes.
- A DSL declara o conector por mnemônico neutro, protocolo e operacoes; nomes
  reais de fabricantes nao devem aparecer quando houver risco comercial ou
  confidencial.
- A Engine gera as rotas/adapters iniciais dentro da API do proprio aplicativo,
  preservando a organizacao logica por conector, protocolo, servico e operacao.
- A borda do conector deve aceitar token desde o primeiro momento, pois o token
  sera o caminho para resolver tenant, cliente, permissoes e contexto
  operacional sem exigir uma instancia de API por cliente.
- Em conectores SOAP que copiam contratos legados, o token de autenticacao deve
  respeitar o contrato externo. No primeiro conector APS, o legado le o token no
  SOAP Header `Token` com namespace `Token`; headers HTTP como
  `X-Yeshua-Token`, `Authorization: Bearer` e query string sao apenas fallback
  tecnico para testes e integracoes novas.
- Em conectores SOAP, a Engine gera a casca tecnica `.svc` e `.svc?wsdl`,
  extrai token, identifica operacao e protege rotas/aliases previsiveis. O WSDL
  e os XSDs reais sao artefatos customizados do aplicativo em
  `Custon/ExternalConnectors` e nao devem ser modelados integralmente na DSL.
- Para compatibilidade com clientes legados, a Engine pode gerar alias de rota
  como `/SGT.WebService/{Service}.svc`; o contrato servido deve reescrever o
  `soap:address` para o host atual.
- `yToken` pertence as migrations internas padrao do Yeshua, nao a um dominio
  especifico de negocio. A primeira versao garante a existencia do token; regras
  de hash, validade, auditoria, permissoes finas e rotacao serao aprofundadas
  depois.
- Payloads recebidos por conectores podem ser processados sincronamente ou
  apenas armazenados para processamento posterior. A decisao pertence ao miolo
  do aplicativo/receiver, nao ao contrato externo.
- Conectores SOAP/REST/arquivo/planilha sao bordas externas de compatibilidade
  com clientes, fabricantes, contingencia e sistemas legados; nao devem ser
  usados como integracao normal entre modulos Yeshua.
- `pendencia`: resolver token em `yToken`, carregar `TenantID`/contexto e
  encaminhar para receivers customizados de integracao.
- `pendencia`: definir se o payload bruto de conectores sera persistido em
  `yInbox` ou em tabelas especificas de integracao.

## Fiscal CT-e E MDF-e

- Parametros fiscais efetivos formam um conceito explicito do plano de emissao.
  Todo valor de negocio inferido, calculado ou preenchido por default no backend
  deve ser devolvido pelo Preview com seu valor efetivo e, quando relevante, a
  origem do valor. A tela deve exibir esses parametros e permitir a correcao dos
  que forem editaveis antes da confirmacao.
- A confirmacao congela exatamente o ultimo plano validado pelo Preview. As
  sagas de CT-e e MDF-e devem consumir os valores desse plano sem recalculo
  oculto. Regras como CFOP podem sugerir um valor no Preview, mas a solicitacao
  fiscal usa o valor efetivo confirmado.
- Configuracoes puramente tecnicas, como endpoint SEFAZ, timeout e caminho
  interno do certificado, nao sao parametros fiscais efetivos e permanecem na
  infraestrutura.
- Modulos fiscais devem partir dos manuais, schemas XML e notas tecnicas
  oficiais do Portal CT-e/MDF-e; regras fiscais nao devem ser inferidas apenas
  por comportamento observado em bibliotecas ou sistemas legados.
- O primeiro recorte de CT-e e o modelo 57 em versao 4.00, com autorizacao
  sincrona por `CTeRecepcaoSincV4`, assinatura digital, validacao XSD,
  interpretacao do retorno e persistencia do XML/protocolo.
- Em CT-e 4.00, o MOC registra a eliminacao do SOAP Header dos webservices e da
  autorizacao assincrona; novos clientes SEFAZ devem seguir o contrato 4.00 em
  vez de copiar o modelo usado no teste isolado de MDF-e.
- Autorizador, endpoint, contingencia e QR Code sao configuracoes por UF e
  ambiente. Para PE, AP e RR o autorizador CT-e e a SVSP; a contingencia desses
  estados usa SVC-RS.
- CT-e, MDF-e e NF-e passam a ser pensados como modulos internos de um
  aplicativo fiscal unificado (`Yeshua.Studio.Fiscal`) sempre que isso reduzir
  duplicacao de SEFAZ, certificado, XML, protocolo, eventos e observabilidade.
  A separacao comercial continua possivel por modulo/permissao, sem exigir um
  Studio ou aplicativo tecnico separado para cada documento.
- Na configuracao atual da plataforma, o aplicativo Fiscal possui um unico
  modulo de acesso, `FIS`. CT-e, MDF-e, NF-e, entrada fiscal, SEFAZ e
  contingencia sao grupos funcionais descendentes do menu Fiscal, nao modulos
  independentes nem concessoes separadas no token.
- Dentro do CT-e, separar entrada, normalizacao, orquestracao de emissao,
  rateio de frete, calculo fiscal, numeracao/chave, XML SEFAZ, assinatura,
  validacao XSD, cliente SEFAZ, interpretacao de retorno, eventos, DACTE,
  consulta/distribuicao e contingencia.
- Funcoes oficiais da SEFAZ devem ser mapeadas para capacidades internas do
  modulo, nao copiadas como um monolito tecnico. `CTeRecepcaoEventoV4`, por
  exemplo, e uma borda unica, mas cancelamento, carta de correcao, comprovante
  de entrega e outros eventos devem nascer como fluxos separados.
- Dentro do modulo CT-e, CT-e carga modelo 57, CT-e Simplificado, CT-e OS,
  GTV-e, eventos, distribuicao, DACTE/QR Code e contingencia continuam sendo
  familias distintas, com miolos bem separados dentro do aplicativo Fiscal.
- Dentro do modulo MDF-e, encerramento, consulta, nao encerrados, eventos,
  emissao rodoviaria, DAMDFE, distribuicao, CIOT/contrato/pagamento, MDF-e
  Integrado, InfraSA/DTe, PAA/NFF e modais especiais continuam sendo familias
  distintas, com miolos bem separados dentro do aplicativo Fiscal.
- O primeiro recorte de MDF-e e encerramento de MDF-e autorizado via evento
  `110112` no webservice `MDFeRecepcaoEvento` versao 3.00, com assinatura
  digital, validacao XSD, interpretacao do retorno e persistencia do XML,
  protocolo, `cStat` e `xMotivo`.
- O playground `tools/Yeshua.Engine.Playground` preserva a prova isolada do
  encerramento real de MDF-e. Esse conhecimento deve migrar para miolo
  customizado do modulo MDF-e dentro do aplicativo Fiscal; o playground nao e
  arquitetura final.
- A implementacao customizada do aplicativo Fiscal tambem ja provou autorizacao
  MDF-e em homologacao via `MDFeRecepcaoSinc`: em 2026-09-06 retornou
  `cStat=100`, chave `26260963249950000174580019229056541859087469` e
  protocolo `926260000004392`. O Playground chama essa implementacao apenas
  como prova isolada; o codigo oficial fica no Fiscal.
- O playground `tools/Yeshua.Engine.Playground` tambem preserva a prova
  isolada de comunicacao CT-e em homologacao: `CTeStatusServicoV4` com
  `cStat=107` e `CTeRecepcaoSincV4` com autorizacao homologada `cStat=100`
  em 2026-09-05, chave `26260963249950000174570018377596831037056271` e
  protocolo `526260000515491`. Isso prova transporte, certificado A1,
  assinatura, XML CT-e 4.00, IBS/CBS, SOAP 1.2, GZip/Base64 e interpretacao de
  retorno; o codigo deve migrar depois para miolos customizados do aplicativo
  Fiscal, nao para a Engine.
- MDF-e usa a relacao oficial de servicos do Portal MDF-e/SVRS por ambiente.
  Endpoints, QR Code, timeout, certificado e versao de schema sao configuracoes
  do aplicativo fiscal, nunca constantes escondidas na Engine.
- `pendencia`: toda contingencia fiscal deve pertencer a um Tenant e apontar
  para o transportador utilizado. Dados reutilizaveis preenchidos durante a
  contingencia devem alimentar o cadastro do Tenant, especialmente o
  transportador e sua referencia de certificado. No recorte inicial, a tela
  deve aceitar certificado A1/PFX e senha, armazenar o arquivo no storage e
  disponibiliza-lo para novas contingencias do mesmo Tenant/transportador sem
  carregar certificado ou senha em payloads e logs. No futuro, o armazenamento
  deve migrar para uma API/cofre de certificados instalavel localmente pelo
  cliente; o modulo Fiscal deve conhecer somente uma referencia segura.
- A pesquisa de CT-e deve evoluir por subassuntos pequenos, conforme
  `docs/Fiscal/CTe/CTE_PLANO_DE_PESQUISA.md`; implementar somente quando houver
  fonte oficial, contrato de entrada, persistencia, erro esperado e evidencia
  minima definidos.
- `docs/Fiscal/CTe/CTE_DOSSIE_ASSUNTOS.md` e o mapa detalhado dos subassuntos
  CT-e; `docs/Fiscal/CTe/CTE_BACKLOG_IMPLEMENTACAO.md` traduz esse mapa para
  fases executaveis, separando Engine, aplicativo fiscal, conectores e
  pendencias.
- A pesquisa de MDF-e deve evoluir por subassuntos pequenos, conforme
  `docs/Fiscal/MDFe/MDFE_PLANO_DE_PESQUISA.md`; implementar somente quando
  houver fonte oficial, contrato de entrada, persistencia, erro esperado e
  evidencia minima definidos.
- `docs/Fiscal/MDFe/MDFE_DOSSIE_ASSUNTOS.md` e o mapa detalhado dos
  subassuntos MDF-e; `docs/Fiscal/MDFe/MDFE_BACKLOG_IMPLEMENTACAO.md` traduz
  esse mapa para fases executaveis, separando Engine, aplicativo fiscal,
  conectores e pendencias.
- CT-e deve receber snapshots/requests de pedido, carga e nota fiscal; nao deve
  acessar diretamente o miolo ou tabelas internas de outros modulos como forma
  normal de integracao.
- A compilacao do plano de emissao fiscal e uma unica regra de aplicacao:
  `FiscalEmissionPlanCompiler`. Preview, confirmacao da contingencia,
  publicacao para a saga fiscal e toda futura entrada APS/ERP devem usar a
  mesma compilacao, que devolve plano imutavel, hash, versao de regras e lista
  de pendencias. Nenhum fluxo pode pular regras por marcar um plano como
  prevalidado; confirmar recompila a entrada persistida e congela o resultado
  que sera entregue a emissao. Validacoes posteriores nos clientes XML/SEFAZ
  ficam restritas a pre-condicoes tecnicas, integridade e defesa contra estado
  corrompido, nunca uma segunda implementacao das regras de negocio.
- `FiscalEmissionPlan.v1` e o primeiro contrato canonico de contingencia. A
  entrada APS/ERP que ainda nao entrega plano completo deve evoluir seu
  snapshot/contrato para alimentar esse mesmo compilador antes de tentar
  duplicar agrupamento, rateio, participantes, rota ou validacao fiscal em
  handlers da saga.
- O agente/dev responsavel por CT-e pode evoluir planejamento e implementacao
  real de SEFAZ dentro do miolo customizado do modulo Fiscal. A orquestracao
  entre agentes deve preservar: contrato de entrada canonico, nomes de steps da
  saga, versionamento do evento de modulo Yeshua, e testes E2E que provem o
  caminho APS -> Fiscal -> retorno APS antes de substituir simulacoes por
  comunicacao fiscal real.
- No primeiro recorte do Fiscal.CTe, conectores legados nao ficam dentro do
  modulo fiscal. Eles pertencem aos modulos anteriores de recepcao,
  montagem/execucao de carga ou integracao, que convertem contratos externos
  para mensagens oficiais Yeshua.
- `docs/Fiscal/CTe/CTE_INTERFACE_ENTRADA.md` define a entrada canonica do
  modulo CT-e. Antes de ligar modulos anteriores ou adapters externos, usar
  esse contrato como regua: a mensagem oficial alimenta classificacao,
  emissao, eventos e integracao SEFAZ.
- `docs/Fiscal/CTe/CTE_FLUXO_ENTRADA_SEFAZ_MDFE.md` define o fluxo de
  algoritmo, negocio e arquitetura da entrada CT-e ate a autorizacao SEFAZ e a
  saida para MDF-e. CT-e publica snapshot/evento autorizado em outbox; MDF-e
  consome por inbox/worker e executa command proprio, sem acessar tabelas
  internas do CT-e nem usar SOAP/REST interno como caminho normal.
- `docs/Fiscal/CICLO_PRODUCAO_APS_CTE_MDFE.md` define o ciclo para retirar
  mocagens do fluxo APS -> Fiscal, persistir dados reais e chegar ate CT-e e
  MDF-e autorizados com XML armazenado e retorno para o APS.
- MDF-e deve receber snapshots/requests de documentos originarios, carga,
  veiculo, condutor, percurso e dados rodoviarios; nao deve acessar diretamente
  o miolo ou tabelas internas de CT-e, NF-e, pedido, carga ou APS como forma
  normal de integracao.
- A Engine gera bordas, comandos, receivers, endpoints, workers, repositorios e
  pontos de extensao. XML fiscal, assinatura, schemas, DACTE/DAMDFE, tratamento
  de `cStat` e comunicacao SEFAZ pertencem ao aplicativo fiscal.
- A contingencia fiscal deve ser tratada como uma saga de preparacao/assistente
  dentro do proprio modulo Fiscal. Ela recebe NF-es e dados operacionais,
  simula agrupamento CT-e, rateio de frete e plano de emissao, confirma o plano
  e entao publica para a saga fiscal quente `EmissaoFiscalCargaStandard`. A
  saga quente continua responsavel por CT-e, MDF-e, XML, SEFAZ e retorno.
- A tela de contingencia fiscal deve operar como assistente sobre a propria
  saga: inicia a saga, consulta o step atual sob acao explicita do usuario e
  envia estimulos para os `StepWait` por commands HTTP gerados pela DSL. A tela
  nao deve chamar um endpoint generico de "atualizar etapa" como caminho
  principal nem avancar steps por mecanismo paralelo.
- O material oficial inicial de CT-e fica em `docs/Fiscal/CTe`; atualizar esse
  dossie antes de implementar mudancas fiscais relevantes.
- Referencias open-source de CT-e sao apoio tecnico, nao fonte fiscal oficial.
  As primeiras referencias locais baixadas sao DFe.NET em
  `C:\Users\AngeloRicardoFontana\Documents\Yeshua\ReferenciasOpenSource\DFe.NET`;
  e Unimake.DFe em
  `C:\Users\AngeloRicardoFontana\Documents\Yeshua\ReferenciasOpenSource\Unimake.DFe`;
  consultar `docs/Fiscal/CTe/REFERENCIAS_CODIGO_ABERTO.md` antes de decidir
  entre biblioteca pronta e implementacao propria.
- O material oficial inicial de MDF-e fica em `docs/Fiscal/MDFe`; atualizar
  esse dossie antes de implementar mudancas fiscais relevantes.
- Referencias open-source de MDF-e ficam em
  `docs/Fiscal/MDFe/REFERENCIAS_CODIGO_ABERTO.md`. Elas sao apoio tecnico para
  SOAP, assinatura, parser, transporte, DAMDFE e organizacao de codigo, mas nao
  fonte fiscal oficial. Os snapshots locais atuais de DFe.NET e Unimake.DFe
  ainda precisam ser ampliados com as pastas MDF-e completas antes de qualquer
  decisao definitiva de biblioteca.

## Estrutura Atual Do Repositorio

- `src/Engine/Yeshua.Engine`: motor principal de geracao.
- `src/Engine/Yeshua.Engine/AGENTS.md`: contexto especifico para agentes que evoluem a engine.
- `src/Engine/Yeshua.Engine.AIContextBuilder`: apoio para montar contexto de IA.
- `tools/Yeshua.Engine.Playground`: area de experimentacao do motor.
- `src/CQRS/Application`: comandos, receivers e contratos de aplicacao.
- `src/CQRS/Domain`: entidades e regras de dominio.
- `src/CQRS/Infrastructure`: API, front, worker, repositorios, shared e infraestrutura.
- `src/Studio`: projetos de especificacao que alimentam a engine.
- `tests`: testes do motor, dominio, aplicacao e smoke tests de API.
- `infra`: docker, deploy, certificados e mapas operacionais.

## Direcao De Evolucao

Ao evoluir o Yeshua, pensar primeiro no motor como um gerador de bordas.
A pergunta principal deve ser:

"Isso e estrutura padronizavel ou regra especifica?"

`docs/Arquitetura/OBJETOS_DA_ARQUITETURA_YESHUA.md` e a referencia dos
conceitos reconhecidos pela DSL e pela arquitetura. Se surgir um conceito fora
desse inventario, ele deve ser definido la antes de virar padrao de geracao,
fonte, projeto ou decisao arquitetural.

Se for estrutura padronizavel, tende a pertencer ao motor/template.
Se for regra especifica, tende a pertencer ao miolo escrito por IA/dev.

O objetivo nao e criar uma arquitetura eterna e perfeita.
O objetivo e reduzir custo e risco de mudanca, mantendo:

- Nucleo pequeno.
- Bordas substituiveis.
- Padroes consistentes.
- Alta performance.
- Regeneracao segura.
- Customizacao preservada.

## Forma De Trabalho Com O Codex

- Antes de implementar, entender se a mudanca e no motor, no codigo gerado ou no codigo customizado.
- Quando uma decisao nova sobre a arquitetura ficar clara, atualizar este arquivo.
- Preferir evoluir templates do motor quando o problema se repetir em muitos artefatos.
- Preferir customizacao local quando o comportamento for especifico de um caso de uso.
- Nunca sobrescrever customizacoes sem confirmar a intencao.

### Issues E Pull Requests

- Toda PR deve identificar as issues relacionadas, quando existirem, e declarar
  se a entrega e completa ou parcial. Nao inventar issue nem criar uma sem necessidade.
- Para entrega completa, incluir `Closes #numero` na descricao da PR, de modo
  que o GitHub encerre a issue somente apos o merge na branch padrao.
- Para entrega parcial, usar `Refs #numero`, registrar o que falta e manter a
  issue aberta. Nao usar palavras-chave de fechamento para entregas parciais.
- PR aberta para revisao indica Em revisao; review aprovada indica Aprovada,
  aguardando merge. Somente o merge de uma entrega completa indica Concluida.
  Atualizar o status correspondente quando houver campo de acompanhamento configurado.
- Nao fechar issue por conclusao local, commit, push ou aprovacao de review.
  O agente deve fornecer as referencias e o resumo de validacao ao mecanismo
  de publicacao existente, sem contornar as protecoes de Git ou da main.

### Versao Global

- A diretriz final substitui integralmente releases por aplicativo/componente.
  `Directory.Build.props` na raiz e a unica fonte de Version, AssemblyVersion,
  FileVersion e InformationalVersion para todos os projetos .NET.
- Cada PR incorporada na main incrementa o patch uma vez por automacao pos-merge;
  um commit adicional grava a versao e a tag global tem exatamente esse valor.
  Review aprovada nao e merge. Nao versionar na abertura/atualizacao da PR.
- Nao usar Aplicativos:, tags por componente, version.json ou Version.cs.
- A Central consulta uma unica vez por carregamento a versao compilada da API,
  sem GitHub nem polling. Deploy segue a main mais recente e nunca calcula versao.
- Respeitar protecao da main; permissao administrativa para o bot e externa
  ao codigo. Falha de permissao bloqueia publicacao, sem force push.
- O aplicativo publica commit/push/PR em rascunho apos a resposta; nao contornar
  `.git` protegido. Merge, tags reais e deploy nao estao autorizados nesta tarefa.
- Ver `docs/operational/GLOBAL_VERSION.md`.

## Marcação De Pendencias Entre Studios

Use esta marcação quando houver algo que dependa da separacao ou harmonizacao
entre mais de um projeto dentro de `src/Studio`.

Formato sugerido:

- `pendencia: <resumo curto>`
- `observacao: <detalhe da restricao, conflito ou proximo passo>`

Exemplo:

- `pendencia: separar dependencias entre Studio Clinicas e Studio MDF-e`
- `observacao: registrar apenas o que for do projeto ativo para evitar conflitos no DI e na geracao`

Use essa marcação para lembrar pontos que devem ser retomados quando a base de
projetos de Studio estiver isolada ou quando a engine passar a tratar varios
aplicativos sem misturar registries, rotas, sagas ou dependencias.

## Dicionario De Entidades Por Studio

- Cada projeto de Studio possui seu proprio `Dominio/ORM/entities.cs`.
- A Engine gera esse arquivo a partir da DSL do aplicativo ativo.
- O namespace do dicionario e especifico do projeto Studio para impedir colisao entre aplicativos.
- A copia existente na Engine permanece temporariamente para o bootstrap e para migrations internas.
- `pendencia`: separar as entidades internas da Engine das entidades declaradas por cada aplicativo.
- `observacao`: uma entidade nova somente fica disponivel para uso tipado na DSL depois da primeira geracao; resolver esse delay futuramente.

## Infraestrutura Paralela

- Decisao arquitetural de 2026-10-22: o repositorio atual em
  /root/YeshuaBackup/repository representa um DESTINO de backup, equivalente
  conceitualmente a um volume externo. Esta fisicamente na VPS apenas para
  desenvolver/testar a arquitetura antes da contratacao dos destinos remotos.
  Nao transformar esse diretorio em repositorio interno obrigatorio, origem
  intermediaria universal ou copia completa local exigida para todo envio.
  Na evolucao multidestino, os destinos devem ter o mesmo papel arquitetural;
  filesystem local, SFTP e armazenamento de objetos sao formas de acesso.
  Area de trabalho da captura SQL, cache e registros de controle nao sao um
  destino adicional nem justificam manter todo o historico internamente.
  Papel arquitetural nao comprova separacao fisica: offsite=false e ausencia
  de protecao contra perda da VPS continuam corretos para o destino atual.
  Multidestino e ciclo de vida dos intermediarios permanecem em planejamento;
  nao mover/apagar backups, mudar credenciais ou alterar flags de protecao
  apenas para refletir essa decisao conceitual.
- Classificacao encerrada pelo usuario em 2026-10-21: nao reabrir a lista item a
  item. Aplicar somente PERSISTENTE/VOLATIL. Implementacao local atual: captura
  coordenada/online somente Storage/persistent inteiro, privados e SQL nativo dos
  bancos de usuario (inclui Estudo/novos apps). HTTPS e volumes Shared de
  RabbitMQ/Redis/agente fora; volume desconhecido bloqueia ate usar raiz
  StorageLocation classificada, nunca backup implicito. Telemetria/Grafana em
  /root/YeshuaStorage/volatile/infra/telemetry. Bind legado bloqueia captura ate
  virada intencional, sem filtro dentro de persistente ou exclusao de origem.
  Selecao de arquivos persistent-roots-v3 exige prova nova/leitura integral;
  v2 continua recuperavel explicitamente. Sem deploy, parada ou limpeza na VPS.
- Recriacao de acesso SQL pertence a infra/private/sql_access.py, usando leitor
  privado e primitivas SQL existentes. sa vem de Shared.SqlServer.AdminPassword
  pelo Compose; contas adicionais/roles exigem Shared.SqlServer.Logins explicito.
  Nao interpretar connection strings para inferir grants, conceder sysadmin,
  girar senhas ou copiar master/msdb. Validar declaracoes no inicio; setup habilita
  YESHUA_SETUP_SQL_ACCESS=1, chama helper apos SQL, apos migrations/antes de hosts
  e confere bancos declarados ao final. Deploy cotidiano nao habilita esse passo.
  Remapear somente usuario SQL de mesmo nome ao login declarado; divergencia de
  senha/principal exige reconciliacao. Prova em SQL/Linux real continua pendente.

- O primeiro passo e centralizar credenciais de implantacao em um unico arquivo
  privado por ambiente, fora do repositorio, antes das rotinas de backup.
  `infra/private/README.md` descreve a implementacao e a transicao para
  /root/YeshuaPrivate/production/credentials.json, com secoes Shared/Apps.
  `YESHUA_DEPLOY_SECRETS_FILE` pode selecionar outro arquivo absoluto privado.
  Pasta administrativa 0700 e arquivo 0600;
  subdiretorios de runtime privados usam UID/permissoes do consumidor.
  Reutilizar o loader em todos os deploys; cada container recebe somente suas
  configuracoes, nao o arquivo inteiro. Deploy normal deve apenas ler/validar,
  sem gerar chaves ou trocar senhas existentes. Comprovar restricao, subida e
  redeploy antes de passar ao backup. Aceite tecnico na VPS concluido em
  2026-10-20 na revisao de runtime `5a356472e`: configuracao, permissoes,
  subida dos cinco apps/API operacional e redeploy Central sem trocar containers
  nem chaves. Importacao/provisionamento sao operacoes explicitas.
- Decisao atual de 2026-10-23: uma entrada publica por papel fisico.
  `infra/bootstraps/setup.sh` prepara o servidor dos aplicativos e
  `infra/bootstraps/setup-storage.sh` prepara somente a Storage VPS. Ambos usam
  o mesmo bootstrap e perguntam no inicio instalar/reaplicar ou recuperar.
  Nunca executar os dois papeis na mesma maquina. A escolha fica vinculada ao
  machine-id; repetir o comando retoma o estado, nao escolhe nem sobrescreve
  dados silenciosamente. Opcao digitada errada solicita novamente.
  Preparacao, recuperacao de dados e liberacao continuam responsabilidades
  separadas internamente em setup.py, recovery.py e enrollment.py, reutilizando
  Restic, restore SQL/arquivos, Compose, SSH restrito e agendas existentes.
  `install.py --prepare-only` instala as mesmas ferramentas/unidades sem
  inicializar repositorio nem habilitar agendas ou executar backup.
  Recuperacao usa kit privado fora da raiz que sera restaurada, lista pontos
  files/SQL compativeis e exige confirmacao de isolamento da origem antiga.
  Somente snapshots files com contrato `recovery=server-v1` entram no fluxo
  automatico. Backups antigos continuam disponiveis para recuperacao assistida.
  O contrato captura revisao Git, servicos/replicas, digest SQL e UID, sem fontes,
  imagens ou SQL cru. Reconstroi a revisao exata, nao usa latest como fallback,
  restaura arquivos, sobe somente SQL em loopback, restaura cadeias/CHECKDB e
  acessos, e depois libera hosts. Nao executar deploy normal nem migrations
  antes/depois da recuperacao para tentar completar silenciosamente o estado.
  Interrupcao parcial de SQL ou liberacao exige revisao, nao repeticao destrutiva.
  Modelos privados de Compose preservam caracteres literais e proveniencia
  vinculada a maquina/arquivos de origem, para permitir novos backups apos restore.
  Assets recriaveis especificos usam recovery-assets.sh junto ao Compose,
  compartilhado com o deploy e verificado pelo hash da revisao capturada.
  Storage sobe mesmo com origem desligada; repositorio historico ausente fica
  pendente e NUNCA e reinicializado. Configuracao Storage.Receivers preserva
  chaves publicas/IPs/layout; PendingOffers nao vira Sources ativa antes da prova.
  Acesso root de vinculacao e temporario pelo prompt SSH, sem senha em JSON/logs.
  Setup continua exigindo guarda independente das chaves e senhas de recuperacao.
  Storage novo pode substituir uma origem ainda apontada para destino antigo
  sem historico, mediante NOVOHISTORICO explicito, separado de TRANSFERIR o
  controlador. O consentimento vincula maquina origem/controlador e ambos os
  repositorios. Nao consultar/apagar destino anterior nem alterar bancos; manter
  senha e recibo real de guarda da chave. Init so no destino novo autorizado;
  recuperar nunca inicializa historico ausente. Pin SSH candidato e privado e
  separado do ativo, que permanece intacto em falha. Erros remotos de pareamento
  preservam codigo diagnostico seguro mesmo com SSH exit diferente de zero,
  nunca stdout/stderr bruto ou segredos.
  Mudancas futuras de infraestrutura devem manter testes de instalacao limpa E
  recuperacao. Suites isoladas nao comprovam restore funcional completo: ensaio
  em VPS nova, reconciliacao externa e aceite humano continuam obrigatorios.
- No caminho de instalacao limpa, o arquivo privado existente e valido e reutilizado.
  Ausente gera somente exemplo
  vazio e aguarda preenchimento/reposicao no inicio por init --wait. O operador
  prepara o arquivo no servidor em outra sessao e confirma PRONTO por /dev/tty;
  nunca ler JSON/senhas do stdin, que pode conter o script curl | bash. Erros de
  conteudo/permissao/cofre permitem corrigir e conferir na mesma execucao. Sem
  terminal, exigir configuracao ja valida ou falhar cedo; CANCELAR/EOF/Ctrl+C nao iniciam
  servicos. Configuracao valida nao pede confirmacao extra nem e reescrita.
  O init sem --wait e os deploys continuam nao interativos. Criar apenas diretorios ausentes,
  sem reescrever cofres/chaves ou reaplicar chown/chmod recursivo nos dados.
  No caminho de recuperacao, a escolha e explicita no inicio; nunca inferir
  intencao de restaurar pela ausencia de dados. O roteiro atual esta em
  infra/backups/RECOVERY.md e substitui a antiga orientacao de restore manual
  antes do setup.
  Apps.Memorias.PrivateRoot explicito deve existir e o bind YouTube nao cria
  pasta no host automaticamente. Raiz vazia nao comprova cofre restaurado.
  Decisao posterior do usuario: esta transicao pode recriar o ambiente Yeshua
  do zero, descartando seus bancos/dados e conexoes YouTube atuais. Nao exige
  migrar cofres, tokens, fotos ou certificados antigos. Isso e uma autorizacao
  operacional pontual, nao muda a classificacao persistente nem torna futuros
  deploys destrutivos. Preservar fontes/infra e limitar a limpeza aos recursos
  Yeshua inventariados; sistema operacional, acessos administrativos e recursos
  de terceiros nao fazem parte. Nao apagar canais/videos publicados no Google.
  Instrucao mais recente: limpeza/recriacao ADIADAS. Continuar implementacao
  local; nao limpar, republicar, parar ou reiniciar a VPS nesta fase. A futura
  reinstalacao e uma operacao separada, nunca uma etapa do deploy cotidiano.
- A revisao do plano de credenciais inventaria tambem HMAC de upload Clinica,
  SQL operacional/MCP, broker Python, OAuth/cofres, certificados e entradas
  auxiliares como setup-cert. Studios Central/APS.ADM/Fiscal aplicam
  os overrides SQL de leitura/escrita; os appsettings nao guardam seus valores;
  --database-only sem conexao nao pode aparentar migration executada.
  Credenciais de clientes/tenants e sessoes nativas nao viram env global de deploy.
- Distinguir configuracao do ambiente de integracao externa: Memorias/YouTube,
  inclusive Client ID/Secret e chave do cofre, pertence a segunda categoria,
  assim como provedores externos de ferramentas. Nao e excecao por aplicativo.
  Nao adaptar configure-youtube.sh para escrever no arquivo geral nem trocar
  precedencia/tela/cofre como parte da centralizacao de infraestrutura.
- Raiz privada unica por ambiente com subareas por aplicativo/servico e,
  quando aplicavel, tenant/titular/conexao. Proposta: apps/<App>/tenants/<Id>/...
  Usar IDs/documentos normalizados estaveis, nao nomes editaveis de clientes.
  Espelhar identidade logica dos apps/Studios, nao toda a arvore de fontes.
  Estrutura nao significa permissao: binds/permissoes continuam por consumidor.
  Cofres/ProcessingScope/chaves e referencias fiscais existentes exigem plano
  de transicao; nao mover nem renomear por convencao antes de verificar.
- `docs/operational/PLANO_BACKUP_SQL_LOCAL_FUTURO_YESHUA.md` preserva o piloto
  SQL/restore como etapa posterior, nao como primeira entrega. SQL_ISOLADO nao
  certifica consistencia entre modulos. O loader apenas le/valida; criacao de
  arquivo e captura de configuracao existente usam credentials.py init.
- Decisao de 2026-10-19: o padrao inicial de persistente privado e diretorio
  fora do Git/imagens/rotas publicas, com permissoes e mounts restritos por
  consumidor. Credenciais tecnicas podem ficar em texto nesses arquivos;
  nao criar cifra local generica nem chave adicional de configuracao.
  Preservar AES/cofre/key.bin existentes no Memorias e formatos de certificados;
  nao remover protecoes, decifrar em massa ou trocar chaves para uniformizar.
  Backup privado continua cifrado, com recuperacao independente da VPS.
  Esta decisao nao implantou configuracoes nem alterou segredos no servidor.
- `docs/operational/MAPA_DADOS_AREAS_E_BACKUP_YESHUA.md` mapeia dados, areas e
  politicas candidatas de protecao. Novos arquivos devem reutilizar area e
  politica; novas tabelas herdam a protecao do banco inteiro. Configuracao de
  ambiente resolve o destino; eventual DSL referencia somente a area logica.
  O plano prioriza politica -> area -> adesao -> prova -> operacao,
  sem script/agenda por aplicativo. Reutilizar area inclui novos itens no
  proximo ciclo da politica, nao implica copia imediata nem RPO zero.
  Essa direcao ainda nao implementa jobs, validadores nem sintaxe de DSL.
  Nunca confundir area declarada com copia ativa ou restore comprovado.
- `docs/operational/PLANO_BACKUP_RESTAURACAO_YESHUA.md` registra o plano ainda
  nao implantado de backup/restauracao do ambiente publicado. Priorizar bancos,
  arquivos de negocio e chaves/cofres correspondentes; imagens Docker e snapshot
  integral da VPS ficam para depois da estabilizacao. Comprovar restore isolado
  antes de considerar a rotina entregue.
- Revisao consolidada de backup em 2026-10-20: uma politica essencial de copia
  externa cifrada, com SQL nativo e arquivos persistentes/privados no mesmo
  conjunto. Perfis do mapa distinguem captura/permissoes, nao jobs por app.
  Restic no host e systemd nao foram instalados/ativados na VPS por esta etapa.
  SetId nao garante consistencia; SQL online isolado nao certifica bancos,
  arquivos e efeitos externos juntos. Limpeza de temporarios, descarte de
  staging SQL e retencao do repositorio sao acoes distintas, inicialmente em
  simulacao; nome volatile ou idade nao provam descartabilidade. Nao adicionar
  essas acoes ao deploy cotidiano. Logs FULL/BULK_LOGGED existentes precisam
  de manutencao desde a adocao. Por decisao posterior do usuario, a prova final
  sera restaurar em servidor novo, sem laboratorio SQL preliminar. A revisao
  nao executa backup, restore ou exclusao de dados.
- `infra/backups` implementa o operador de captura e recuperacao: SQL nativo,
  arquivos/cofres/volumes coordenados e Restic externo no mesmo conjunto. O
  padrao e plan, sem escrita; captura exige janela e isolamento de escritores
  externos declarados pelo operador. Nada e chamado pelo deploy cotidiano.
  O inventario real validou seis modelos Compose e 20 containers sem alteracao.
  Recovery usa os Compose existentes congelados em area privada, preserva duas
  replicas do Front Central e hostname/volume do RabbitMQ, sem criar outro
  mecanismo de publicacao. Imagens exatas sao opcionais para o ensaio; nunca
  substituir por rebuild/pull latest silencioso. Preparar a maquina nova nao
  liga workers, nao roda migrations e nao aceita sobrescrever bancos/destinos.
  Shared.Backup reutiliza o JSON privado existente. O kit de acesso ao backup
  fica fora da VPS e nao exige conhecer a senha SQL antes de recuperar esse JSON.
  COPY_ONLY inicial nao implementa PITR nem manutencao da cadeia de logs. Estado
  administrativo SQL e reconciliacao SEFAZ/YouTube continuam gates assistidos.
  Ferramenta/teste aprovado nao equivale a backup ativo ou restore comprovado.
- Fase local de backup aprovada pelo usuario em 2026-10-20: repositorio Restic
  /root/YeshuaBackup/repository, sem esperar escolha de destino externo. Vazio
  em Shared.Backup.Repository significa somente esse destino local aprovado;
  recibos devem indicar offsite=false e pendencia de protecao contra perda da
  VPS. A senha de backup pertence ao mesmo credentials.json, sem exportacao aos
  apps nem rotacao das chaves existentes. Instalacao operacional separada em
  /opt/yeshua-backup, fora de git clean e sem participar do deploy dos apps.
  Rotina ONLINE comum: full SQL semanal, diferencial diario, log a cada 15min,
  arquivos Restic incrementais e verificacoes. GUID/base/fork/LSN e checksum
  compoem catalogo, inclusive recuperacao de recibos interrompidos apos BACKUP
  LOG. Nenhum MDF/LDF e copiado e nenhum recovery model e trocado. Rotinas online
  nao param servicos e nao garantem atomicidade entre bancos/arquivos: volumes
  quentes, uploads sem bind e integracoes exigem captura coordenada/ensaio depois.
  Nao apagar chains nem agendar prune/retencao antes do aceite de restore.
- Etapa SFTP autorizada em 2026-10-23: a VPS dedicada recebe somente arquivos
  cifrados, sem Docker, aplicativos, Restic ou agente instalado. O mesmo operador
  da origem envia diretamente por SFTP; nao criar hub local obrigatorio nem
  agente central de coleta nesta etapa. storage.py provisiona conta tecnica
  chroot/SFTP-only, chave restrita ao IP da origem, sem alterar acesso root.
  Shared.Backup.Sftp referencia IdentityFile/KnownHostsFile na raiz privada.
  move-to-sftp copia e verifica o historico antes de trocar Repository, mantendo
  senha e copia antiga. configure-repository preserva o destino no setup comum,
  sem fallback local em falha externa. Provas iniciais sao vinculadas ao destino.
  Troca de senha root nao revoga chaves. Segunda copia fora do provedor,
  imutabilidade, liberacao de midias SQL e restore integral continuam pendentes.
- Evolucao aprovada em 2026-10-23: a Storage VPS passa a controlar agendas,
  recibos e verificacoes locais de integridade. A origem conserva somente o
  executor transitorio, SQL nativo e Restic para leitura/deduplicacao/cifragem
  e envio unico por SFTP. Nao mover MDF/LDF nem inventar captura SQL por SSH.
  control.py/source.py reutilizam routine.py; nao criar API, fila, banco de
  controle ou daemon. Pedidos identificados persistem antes do disparo de
  oneshots systemd e sobrevivem ao encerramento da sessao SSH, sem repetir o
  mesmo pedido. Acesso de controle usa chave exclusiva por origem, comando
  forcado e sudo limitado ao protocolo; nunca root SSH nas rotinas.
  Um trabalho por origem, ate dois envios simultaneos inicialmente e uma
  verificacao pesada global. O setup comum respeita controller-owner.json e
  nao reativa as seis agendas legadas apos a transferencia. A origem mantem
  verificacao de seguranca SQL a cada cinco minutos: apos vinte minutos sem
  geracao nativa concluida, gera logs localmente pelo mesmo executor/locks,
  sem depender do storage. Isso nao equivale a entrega externa nem libera
  midias SQL. Fonte nova usa usuario/chroot/repositorio/chaves individuais;
  storage.py --source-name provisiona o isolamento. Engine/DSL nao controlam
  credenciais, SSH ou agendas dos hosts. Retencao destrutiva, append-only,
  segundo provedor, notificacao externa e restauracao integral seguem pendentes.
- Execucao da fase local em 2026-10-20 substitui o status antigo de somente
  planejamento: Restic instalado sem upgrade/restart de aplicativos, repositorio
  cifrado inicializado e backups reais full/diferencial/logs verificados. O kit
  de acesso tem copia restrita fora da VPS. Arquivos e leitura integral foram
  concluidos; seis agendas online ativadas depois dessas provas. Restore real e captura coordenada
  continuam pendentes; nao afirmar recuperacao integral por esses recibos.
  O destino externo pode ser escolhido depois, preservando o historico local;
  nao bloquear a protecao online esperando provedor nem chamar local de offsite.
- Reforma local de classificacao em 2026-10-20: o backup seleciona somente
  /root/YeshuaStorage/persistent inteiro, sem excecoes por conteudo. volatile
  nao e origem da copia. Foram retirados fontes/bundles Git, copia do toolkit
  e exportacao de imagens das novas capturas; source.json registra a revisao.
  A versao da rotina instalada na VPS ainda e anterior a esta reforma local.
  Nao apagar origens/snapshots nem executar prune por causa dessa mudanca.
  Demais classificacoes continuam em revisao, sem inferencia por aplicativo.
- Recuperacao de arquivos online usa o mesmo backup.py, acao restore-files:
  simulacao por padrao e --apply explicito. Snapshot exato verificado, metadata
  persistent-roots-v2, maquina nova confirmada e destinos ausentes/vazios.
  Nunca sobrescrever dados, iniciar apps, alterar Nginx ou restaurar SQL por
  esta acao. Preservar permissoes/atributos e verificar hashes antes/depois;
  falha parcial nao autoriza remocao automatica. O kit de acesso fica fora dos
  destinos. Novos dados entram pela raiz integral, sem lista de arquivos/app.
  Setup deve refazer check-data depois de nova prova SQL/arquivos, sem adotar
  uma verificacao antiga para habilitar agendas. Implementacao/testes locais
  nao comprovam restauracao real nem autorizam executar a reinstalacao adiada.
- A geracao da aplicacao e a construcao da infraestrutura sao processos separados.
- Contrato de backup confirmado com o usuario em 2026-10-20: somente persistente
  e volatil. Tudo em persistente entra no backup, sem excecao de conteudo;
  volatil nao entra. Privacidade e metodo de captura nao criam outras categorias.
  100% dos bancos dos aplicativos definidos nos Studios sao persistentes,
  incluindo todas as tabelas e novos bancos; SQL usa backup nativo, nunca MDF/LDF
  ativos. Bancos legados nao identificados continuam em revisao.
  Recriaveis com fonte disponivel (copias de fontes, bundles Git, imagens,
  builds e caches) ficam fora de persistente/backup. Nao otimizar restauracao
  rapida nesta fase. StorageLocation devera ser o caminho obrigatorio de arquivos
  da aplicacao, sem strings independentes nem flag de backup por arquivo/tenant.
  StorageLocation possui For(aplicativo, area) em ambas as categorias; paths
  relativos recusam outras categorias, caminhos absolutos e travessia por '..'.
  Setup/backup pertencem a infra, nao a Engine. Implantacao, caminhos antigos
  e investigacoes continuam na secao 0 do mapa operacional de dados/backup.
- Fotos originais do Memorias: VOLATEIS por padrao, confirmado pelo usuario
  em 2026-10-20. Novos uploads usam volatile/memorias/photos via StorageLocation
  volatil, sem excecao de conteudo no backup de persistente. Registros SQL de
  fotos/albuns continuam persistentes. Pendencia a planejar na sequencia:
  contratacao paga por tenant inteiro ou por usuario dentro do tenant torna
  as fotos cobertas persistentes, usando o mesmo backup. O usuario deseja
  preservar seu proprio tenant, ainda sem ID/ativacao definidos. Escopos,
  elegibilidade financeira, transicao e cancelamento exigem planejamento;
  nao implementar cobranca, ACL ou troca de arquivos por inferencia.
- Videos MP4 locais gerados pelo Memorias sao SEMPRE VOLATEIS, inclusive para
  pagantes; nao estender preservacao paga de fotos aos videos. Todo dado volatil
  exige tratamento especifico da aplicacao para ciclo de vida, arquivo ausente,
  reenvio/regeneracao quando aplicavel e liberacao para limpeza. Decisao de
  2026-10-22: expiracao de arquivos dos apps apos 7 dias da criacao no filesystem,
  nao mtime/ctime. infra/backups/volatile.py consulta birth time por GNU stat %W
  no inode aberto. Decisao FINAL do usuario: criacao nativa ou data registrada
  pelo aplicativo; sem ambas, PRESERVAR e emitir aviso, revogando a exclusao por
  ausencia. StorageFile concentra o registro generico no Shared, usado pelo
  DiskStorageProvider e gravadores volateis identificados do Fiscal. Em Linux,
  atributo user.yeshua.created_at_unix em UTC/segundos Unix, criado uma vez por
  inode sem renovar nas edicoes; renderer Memorias usa o mesmo contrato. Sem
  sidecar, tabela, DSL ou runner adicional. Windows de desenvolvimento mantem
  criacao nativa. Uploads Clinica/APS ADM ja usam IFileStorage/StorageLocation;
  nao repetir a pendencia antiga de migracao dessas rotas. Temporarios do
  transcritor Python (Clinica e copia infra/docker) agora ficam em
  STORAGE_ROOT/volatile/ia/transcriptions/output e registram o mesmo atributo
  na criacao, sem fallback para /tmp. Limpeza imediata por tentativa mantida;
  sobras de queda abrupta ficam na raiz da limpeza. IA segue desativada no Compose.
  Erro de consulta nao equivale a ausencia e interrompe a rotina. O mesmo
  instalador de backup do setup instala agenda diaria as 04:30 Sao Paulo,
  sem exclusao durante setup/deploy. Escopo fixo Storage/volatile; diretorios,
  links, hardlinks, mounts e arquivos identificados em uso/lock ficam fora.
  volatile/infra mantem retencao nativa (telemetria 5 dias), sem apagar indices,
  bancos ou WAL por idade. Verificacao de handles nao substitui contrato de
  uso/ausencia das aplicacoes nem elimina todas as corridas com leitores.
  Gatilho por espaco GLOBAL do servidor fica pendente, sem quota por funcao.
  Implementacao/testes locais; ativacao e prova Linux/VPS continuam pendentes.
  Manifestos manifest.json de renderizacao do Memorias tambem foram confirmados
  como VOLATEIS; direcionar via StorageLocation e tratar ausencia na aplicacao.
- Trilhas padrao versionadas do Memorias tambem sao VOLATEIS, confirmado pelo
  usuario. Direcionar via StorageLocation volatil e garantir reposicao a partir
  dos arquivos do Git/deploy com verificacao de hash; nao incluir no backup.
  Eventuais musicas adicionais nao versionadas exigem classificacao propria.
- Audios originais da Clinica sao VOLATEIS, confirmados pelo usuario. Ja usam
  StorageLocation.Volatile.TranscriptionsInput; conferir tratamento de ausencia,
  necessidade de reenvio e limpeza sem apagar uploads/transcricoes em andamento.
- Upload direto de audio das APIs da Clinica e do APS (/upload) e VOLATIL,
  confirmado pelo usuario para ambos os apps. As duas rotas ja usam IFileStorage,
  StorageLocation.Volatile.For(aplicativo, "uploads"), autenticacao e chave
  relativa; conferencia do fonte em 2026-10-22, nao prova de deploy. A copia da
  API generica Yeshua.CQRS.Infrastructure.Api tambem foi alinhada ao mesmo
  storage autenticado/configuracao da Clinica em 2026-10-22, mas nao e a API
  publicada pelos Dockerfiles atuais desses apps. Seu build completo tem
  referencias antigas ausentes em Commands/Receivers/Patterns.OutBox; nao
  confundir teste do contrato de upload com comprovacao de funcionamento do host.
  Nao remover rota ou arquivos por inferencia de obsolescencia.
- Arquivos auxiliares/de saida da transcricao da Clinica sao VOLATEIS,
  confirmados pelo usuario. O texto salvo no banco continua persistente.
  O worker retorna texto pela fila; TranscriptionsOutput agora recebe os
  temporarios de audio baixado/WAV, via STORAGE_ROOT, com criacao registrada
  e limpeza por tentativa. A copia historica usa o mesmo contrato. Falhas nao
  desviam arquivos para /tmp; nenhuma mudanca de semantica de mensagens/retry.
- Relatorios da Clinica em volatile/reports/input permanecem VOLATEIS por
  confirmacao do usuario; a mesma regra vale para volatile/reports/output.
  O usuario orientou manter como volatil o que ja esta nessa area. A geracao
  desses relatorios a partir da base e hipotese, nao uso comprovado nesta
  conferencia. Nao mudar classificacao ou ativar limpeza por suposicao.
- Arquivos do Fiscal, confirmado pelo usuario: certificado digital e senha sao
  PERSISTENTES; planos, XMLs assinados, retornos SEFAZ e demais artefatos de
  processamento sao VOLATEIS por padrao. Banco Fiscal segue 100% persistente.
  Guarda persistente paga de XML e futura; implementar destinos via StorageLocation,
  nao filtro financeiro no backup. Consulta desejada: conteudo completo no banco,
  quando existir, depois SEFAZ; validar recuperacao real por documento/servico,
  tratar indisponibilidade e nao confundir status/protocolo ou caminho/hash com
  XML completo. Essa consulta/guarda paga ainda nao esta implementada; nao apagar
  arquivos nem mudar a VPS por causa da decisao de classificacao.
  Requisito: chave de acesso fiscal deve ficar no banco, independente do XML
  volatil. ChaveAcesso (44) ja existe na DSL e prepared.Chave e gravada pelos
  handlers de preparacao CT-e/MDF-e; DocumentoFiscal tambem recebe a chave.
  Conferir os demais fluxos e prover gravacao onde faltar, sem coluna duplicada.
  Nao exigir protocolo/XML de autorizacao local como pre-condicao da consulta
  remota, mas nao remover autorizacao da API nem regras de certificado/vinculo
  do servico SEFAZ. Consultar situacao/protocolo nao equivale a baixar XML completo;
  a chave nao e garantia universal de recuperacao externa.
- DocsInput da Clinica (persistent/docs/input) ficou PENDENTE DE INVESTIGACAO,
  por decisao do usuario, antes de classificar persistente/volatil. Usuario nao
  recorda a finalidade; a conferencia encontrou declaracao/configuracao, sem
  fluxo de uso identificado. Confirmar finalidade, conteudo e referencias e
  conferir docs/Docs no Linux. Nao mover, excluir ou alterar selecao por suposicao;
  DocsOutput (persistent/docs/output) tambem foi colocado pelo usuario como
  PENDENTE DE INVESTIGACAO em confirmacao posterior. Confirmar finalidade,
  uso e conteudo antes de classificar; nenhuma alteracao autorizada por suposicao.
  A pasta legada persistent/Docs (D maiusculo) tambem foi confirmada como pendente
  da mesma investigacao; nao unificar caminhos nem deduzir classificacao no Linux.
  Atualizacao de 2026-10-20: resultado apresentado; nenhum consumidor de negocio
  identificado. Usuario aprovou retirar declaracoes/configuracoes/criacao dessas
  pastas sem uso. Retirada implementada localmente em 2026-10-21; nao apagar diretorios existentes
  nem excluir seu conteudo da copia de persistente. Prontuario/RegistroDocumental
  pertencem ao SQL persistente, nao a essas pastas.
- Investigacao de RabbitMQ apresentada em 2026-10-20; usuario definiu VOLATIL:
  broker/mensagens fora das capturas online/coordenadas no codigo local atual.
  Nao remover volumes/filas nem alterar durabilidade AMQP por essa decisao.
  Credenciais privadas e tabelas SQL de Inbox/Outbox/Saga continuam persistentes.
  Topologia e reconstruivel, mas mensagens/retornos pendentes nao tem retomada
  integral demonstrada so pelo SQL. Clinica e Memorias marcam outbox como enviada
  apos publicar; nao inferir que esse estado sera reenviado apos perda do broker.
  Usuario pediu verificar se ACK apos erro e proposital antes de corrigir:
  comentario ACK SEMPRE e explicito, mas nao documenta a politica por falha.
  Erro de negocio ja gravado na Inbox pode ser confirmado; falha antes da
  custodia duravel e diferente. O listener confirma apos excecao e o worker
  gerado ignora State de erro do receiver; nenhum fallback de payload foi
  identificado nesse caminho. Nao alterar ACK/retry nem criar transporte novo
  sem decisao. Confirmacao do publisher segue pendencia independente. Backup
  nao corrige essas janelas. Nenhuma fila, volume ou VPS foi alterada.
  Decisao final do usuario apos esclarecimento: manter VOLATIL e NAO mudar o
  conceito/comportamento atuais. Nao alterar ACK, retry, confirmacoes ou
  tratamento de erros nesta tarefa. Observacoes anteriores sao informativas,
  nao uma autorizacao para corrigir ou redesenhar o transporte.
- Usuario confirmou Redis VOLATIL: fora do backup, sem desligar/remover servico
  ou volume por essa classificacao. Captura coordenada local ja o exclui;
  a copia online ja nao o inclui. O cache gerado usa IMemoryCache; consumidor
  Redis ativo nao foi identificado na revisao local. Nao mudar caches, DSL ou
  comportamento do RabbitMQ por causa desta decisao.
- Usuario confirmou historico de telemetria VOLATIL (logs/metricas/rastros),
  sem alterar coleta/retencao. Raiz local alterada para volatile/infra/telemetry;
  a virada na VPS ainda nao foi feita. O bind mistura
  esse historico com Grafana. Usuario tambem confirmou estado Grafana VOLATIL:
  personalizacoes devem ser criadas/mantidas na infraestrutura recuperavel,
  versionadas e aplicadas pelo provisionamento nativo, nunca depender somente
  da interface. Nao criar backup do SQLite ou nova DSL para substituir isso.
  Segredos seguem no arquivo privado, fora do Git. Essa regra nao autoriza
  bloquear a interface, mudar usuarios, apagar ajustes ou reiniciar o servico.
  SQL da inteligencia operacional e credenciais privadas continuam persistentes.
- Senha de recuperacao do backup e PERSISTENTE/restrita, com custodia fora da
  VPS. Por solicitacao do usuario, o setup entrega a senha existente por /dev/tty
  privado (EXIBIR -> visualizacao -> GUARDEI) logo apos validar o JSON, antes de
  atualizacao geral/Docker/builds. Se necessario, instala so Restic/util-linux
  antes dessa etapa. Usa configure-local/recovery-key existentes; install.py final
  reutiliza a confirmacao sem outra pergunta para mesma senha/repositorio/maquina.
  EXIBIR/GUARDEI aceitam maiusculas/minusculas; erro de digitacao repete somente
  a pergunta atual, sem sair do setup, reexibir senha ou registrar a resposta.
  CANCELAR/Ctrl+C/fim da entrada encerram sem confirmar guarda automaticamente.
  Nunca enviar senha a stdout/stderr capturados,
  JSON, recibos ou logs. Recibo privado sem senha permite repetir instalacao na
  mesma maquina sem nova exposicao; senha/repositorio/maquina diferentes exigem
  confirmacao. Recibo e declaracao humana, nao prova de copia externa/restauracao.
  Consultar novamente exige recovery-key --show-recovery-key explicitamente.
  Repositorio existente sem senha original bloqueia configure-local; nunca
  gerar substituta nesse caso. Implementacao/testes locais, sem alterar a VPS.
  Revisao dos caminhos de setup: demais chaves de ambiente/provedores devem vir
  dos arquivos privados; nao sao geradas nem reexibidas. Chave de cofre YouTube
  pode nascer na configuracao do aplicativo, nao no setup; nao expor ou redesenhar
  esse cofre. Acesso do futuro destino externo ainda sera conferido ao defini-lo.
- Identidade HTTPS/Certbot em /etc/letsencrypt e VOLATIL por decisao posterior
  do usuario, substituindo a aprovacao inicial como persistente. Retirar das
  novas capturas e recriar por infra/bootstraps/setup-cert.sh no servidor novo,
  com validacao do dominio e renovacao conferidas. Selecao/cobertura local v3
  exclui HTTPS; prova real pendente. Nao apagar arquivos/snapshots antigos nem executar emissao,
  revogacao, mudanca de rotas ou reinicio do Nginx nesta revisao.
- providers.json opcional do agente operacional e PERSISTENTE e restrito por
  decisao do usuario; copia pela raiz privada no fluxo comum. Isso preserva
  chaves de API configuradas, nao sessoes/logins/historicos/caches das CLIs.
  Os volumes do agente continuam VOLATEIS; nao exportar seu conteudo para
  providers.json ou SQL nem criar chaves por essa classificacao.
- credentials.json administrativo do ambiente e PERSISTENTE e de acesso
  restrito, confirmado pelo usuario. Manter pasta 0700/arquivo 0600 no Linux,
  fora do Git/imagens/logs e sem entregar o JSON inteiro aos containers/Front.
  Backup pelo fluxo comum cifrado ja existente; restauracao deve conferir as
  permissoes antes de usar. Nao introduzir cifra local ou cofre adicional por
  esta confirmacao, nem regenerar credenciais automaticamente.
- Cofre privado YouTube do Memorias e PERSISTENTE, confirmado pelo usuario:
  copiar integralmente a area privada e suas chaves correspondentes pelo fluxo
  comum de arquivos. Configuracao/conexoes/estados continuam no Memorias, nao
  na Central. Preservar a cifra e identidade de escopo/tenant existentes; copia
  do banco sozinha nao recupera os arquivos. A pergunta sobre uso de SQL em vez
  de arquivo nao autoriza migrar o cofre ou alterar sua implementacao.
- Banco Estudo e PERSISTENTE por decisao explicita do usuario: manter backup
  SQL nativo integral no mesmo fluxo dos bancos de usuario, mesmo sem Studio
  apontando para ele. A futura exclusao de bancos de sistema nao pode exclui-lo.
  Nao criar agenda particular nem limitar a descoberta SQL aos nomes dos apps.
- Bancos de sistema SQL master/model/msdb e tempdb ficam fora do backup por
  decisao do usuario: nao guardam dados de negocio necessarios neste ambiente.
  Os acessos SQL necessarios devem ser criados pelo provisionamento versionado
  da infraestrutura na instalacao/recriacao, com credenciais do arquivo privado,
  sem restaurar bancos de sistema. O mesmo caminho deve conferir usuarios e
  permissoes dos bancos restaurados antes de liberar os aplicativos. Adequar
  selecao SQL e provisionamento implementados localmente, com prova real pendente;
  nao apagar bancos, backups
  anteriores ou alterar a VPS durante esta revisao de classificacao.
- Setup de servidor e backup pertencem a infraestrutura, nunca a execucao da
  Engine. Engine pode gerar template inicial, sem acessar VPS, instalar pacotes
  ou criar agendas. setup.sh prepara a rotina comum depois do deploy inicial;
  --initialize-online completa provas ausentes sem trocar chave/historico.
- Fechamento de 2026-10-21: o ciclo aprovado e instalacao limpa, uso com dados
  de teste, backup, copia verificada fora da origem e somente depois ensaio de
  restauracao. A copia privada local original de producao foi preservada;
  uma segunda copia para servidor vazio retira apenas Apps.Memorias.PrivateRoot
  porque o usuario autorizou descartar aquele cofre. Nao girar segredos nem
  remover override em uma recuperacao que deva preservar o cofre. Sem copia
  externa legivel dos dados, nao autorizar segundo descarte; credenciais/chave
  sozinhas nao sao backup. Preparacao local nao autoriza operar a VPS atual.
  Novos bancos recebem baseline full no proximo ciclo; subpastas nas raizes
  Storage/privado herdam a copia. Projetos Compose playsis-* sob infra sao
  descobertos pelos metadados existentes. Bind fora das areas conhecidas e
  pendencia explicita; volumes quentes nao viram copia online por conveniencia.
- Projetos de Studio nao declaram workloads, hosts, portas, volumes ou providers.
- O `MigrationBuilder` dos aplicativos executa apenas geracao de codigo e migrations de dados.
- Cada schema pode oferecer templates iniciais de infraestrutura para tecnologias diferentes.
- O `CSharpCQRS` possui um template Docker Compose e podera possuir um template Kubernetes independente.
- Nao criar um modelo intermediario obrigatorio para traduzir Docker Compose em Kubernetes.
- O template e copiado uma unica vez para o aplicativo.
- Depois da copia, Compose, Dockerfiles, scripts e manifestos pertencem ao aplicativo e nao sao sobrescritos pela Engine.
- Particularidades devem ser escritas diretamente no formato nativo da tecnologia escolhida.
- Templates da Engine contem apenas a estrutura padrao do schema; integracoes e workers especificos ficam na infraestrutura do aplicativo.
- Uma infraestrutura representa um servidor fisico e pode hospedar N aplicativos.
- O servidor e composto por um projeto Compose Shared e um projeto Compose independente para cada aplicativo.
- Projetos Compose usam nomes explicitos e se conectam por uma rede externa de nome estavel.
- SQL Server, Redis, RabbitMQ, nginx, certificados, inteligencia operacional,
  agente operacional e a rede pertencem ao Shared do servidor atual.
- Os catalogos `CLINICA` e `MDFE` compartilham a instancia SQL, mas permanecem separados.
- Cada Studio cria seu proprio catalogo por meio de `UnitOfWork(connection, true)` antes de executar suas migrations.
- Containers de Migration executam o Studio com `--database-only`; geracao de codigo nunca acontece durante o deploy.
- O nginx pertence ao Shared e possui arquivos de rota separados por aplicativo.
- Deploys de aplicativo nao executam `docker compose down` e nao alteram containers de outros aplicativos.
- Roteiro obrigatorio reafirmado pelo usuario em 2026-10-28: fazer commit no
  computador local, enviar os commits ao GitHub e executar o deploy padrao na
  VPS por `infra/docker/deploy.sh`, nessa ordem. Esse roteiro permanece ate
  decisao explicita do usuario para muda-lo. Autorizacao para publicar nao
  autoriza trocar o mecanismo de publicacao.
- Se login, push ou outra etapa desse roteiro estiver bloqueada, informar o
  bloqueio e aguardar sua resolucao. Nunca contornar com copia direta de fontes,
  bundles Git, patches, sincronizacao alternativa do checkout ou build/subida
  manual para substituir o deploy padrao. Nao repetir a transferencia direta
  de commits usada indevidamente no painel da Clinica em 2026-10-28.
- O deploy multiaplicativo preserva o fluxo conceitual historico da Clinica:
  `git reset --hard`, `git clean -fd`, `git pull`, build, migration, subida dos
  servicos e reconciliacao do Nginx ao final.
- Migracao extraordinaria de layout e remocao indiscriminada de containers nao
  pertencem ao deploy cotidiano. O Nginx somente e recarregado quando os
  servicos configurados para o gateway estiverem em execucao.
- A Engine cria campos vazios para `MyConfig.ReadConectionString` e
  `MyConfig.WriteConectionString` nos hosts; nunca copia conexoes privadas do
  Studio para os fontes gerados. No Windows, `tools/private/Use-YeshuaEnvironment.ps1`
  carrega o JSON privado do ambiente local na sessao/processo escolhido.
- Debug local reutiliza o mesmo esquema de JSON privado por ambiente, fora do
  Git; nao busca credenciais na VPS durante startup nem recria senhas nos fontes.
  O iniciador seleciona um app por processo. Para depurar varios apps, iniciar
  processos separados e anexar o depurador, sem propagar `MYCONFIG__...` de um
  aplicativo para toda a solucao. `-ProcessingScope` permite escopo exclusivo
  compartilhado entre API/Worker locais; ele nao isola tabelas de negocio nem
  torna seguro executar testes de escrita ou integracoes contra producao.
- Em Docker/Compose, conexoes continuam sendo fornecidas por variaveis de
  ambiente `MYCONFIG__READCONECTIONSTRING` e
  `MYCONFIG__WRITECONECTIONSTRING`; appsettings versionados nao sao fallback
  de senhas locais.
- Por decisao do usuario em 2026-10-21, a instalacao publica usa um unico comando
  para baixar/executar setup.sh. Ele prepara pastas/permissoes novas, aguarda o
  arquivo privado, resolve guarda da chave, instala/deploya, prepara backup,
  chama setup-cert.sh existente e verifica HTTP/status. Nao criar outro
  instalador, modo, emissor TLS nem publicar credenciais para eliminar a espera.
  Por decisao posterior do usuario, DNS/HTTPS nao bloqueiam a instalacao em HTTP
  por IP: falha de configuracao ou verificacao TLS informa HTTPS PENDENTE, sem
  anunciar HTTPS conferido. Deploy/SQL/backup/HTTP continuam obrigatorios. Nao
  esperar propagacao nem criar integracao DNS, novo modo ou certificado ficticio.
  Para iniciar/retomar, orientar sempre a mesma linha publica completa que baixa
  do Git e executa; depois do ajuste DNS, ela tenta HTTPS novamente. HTTP nao
  protege credenciais/dados em transito. setup-cert.sh permanece helper de
  manutencao; deploy.sh permanece o caminho unico de publicacao cotidiana,
  sem mudar rotas por essa integracao.
- `deploy.sh` sem argumento executa `all`; `central`, `clinica`, `aps-adm`,
  `fiscal`, `memorias`, `presenca` e `shared` limitam o destino. `presenca`
  inclui Central para atualizar o Front compartilhado; all inclui Presenca
  quando seu perfil privado estiver configurado.
- A infraestrutura da Clinica fica em `infra/Clinica/DockerCompose`.
- A infraestrutura Fiscal fica em `infra/Fiscal/DockerCompose`.
- A infraestrutura compartilhada fica em `infra/Shared/DockerCompose`.
- `infra/docker/deploy.sh` permanece como a entrada operacional publica.
- O cache de build usa o garbage collector nativo do Docker, configurado por
  `infra/docker/build-cache-policy.json` no setup de aplicacoes e no deploy.
  O alvo inicial e 30 GB, com 30 GB de disco livre desejado; nao e quota rigida.
  A aplicacao valida o daemon.json, preserva outras configuracoes e confirma a
  politica no builder. Reinicio do Docker, se necessario, ocorre somente na
  ativacao da politica sob o lock do deploy. Cache nunca se confunde com imagens,
  volumes, dados persistentes nem backup. Dockerfiles ativos pertencem aos apps:
  manifests/dependencias antecedem fontes e copias de fontes respeitam o grafo
  real de referencias para evitar invalidacao por outros aplicativos.
- O backup anterior permanece em `infra/legacy/pre-deployment-v1-2026-08-09`.
- Backup controlado por SSH distingue falha do trabalho de falha do transporte:
  `source-dispatch` entrega recibo valido com exit code zero, inclusive `failed`;
  o controlador libera o pedido ativo e mantem a pendencia. Rejeicoes de
  identidade/protocolo continuam falhando. Logs SQL de banco restaurado podem
  atravessar a ramificacao anterior somente quando `fork_point_lsn` comprovar
  que o cursor ja esta na ramificacao do full, com familia/destino/LSN validados.
  Mudancas de servicos/mounts exigem atualizar o pacote instalado do backup nos
  dois papeis pelo instalador existente; deploy de app nao atualiza esse pacote.
- `pendencia`: implementar uma inicializacao explicita que copie e substitua os tokens do template sem sobrescrever uma infraestrutura existente.
- `pendencia`: criar o template Kubernetes nativo do `CSharpCQRS`.
- Arquivo privado/permissoes da VPS conferidos em 2026-10-19, sem deploy ou
  mudanca dos cofres. Em 2026-10-20 foram completados, com autorizacao, somente
  campos vazios do JSON local para debug; sem copia do cofre YouTube.
- Adocao pelos containers e checagens tecnicas da VPS concluidas em 2026-10-20.
  Front Central com duas replicas; dez rotas publicas de saude na revisao
  `5a356472e`. JSON privado, HTTPS e chaves YouTube preservados. SQL, Redis,
  RabbitMQ, telemetria e agente nao foram reiniciados. Nginx somente validado
  e recarregado. Os limites de build usados nessa publicacao foram pontuais,
  nao passaram a ser limites padrao dos scripts versionados.
- `pendencia`: conferir login com conta real e fluxos de negocio autenticados;
  emissao fiscal e publicacao YouTube nao foram exercitadas no aceite tecnico.
  Migracao do acervo antigo de certificados fiscais foi retirada desta entrega. Rotacao e separada,
  sem alterar chaves existentes automaticamente nem apagar cofres.

## Inteligencia Operacional

- A direcao atual prioriza MCP e plugins para entregar conhecimento aos agentes.
  O experimento de consultas estruturadas em text/plain para navegacao no GPT
  gratis foi interrompido. Esses GETs voltam a application/json; o guia Explorer
  permanece texto. Os endpoints existentes continuam disponiveis, sem tratar
  a navegacao da conta gratis como canal homologado.
- `yeshua_explorer` e a entrada publica de orientacao para agentes externos,
  tambem disponivel por GET `/explorer`. Seu documento unico ensina a explorar
  apps por tela/acao/simbolo e a relacionar fontes e evidencias autorizadas;
  nao deve virar uma colecao de resumos fixos dos aplicativos. Proposito,
  arquitetura, capacidades existentes e lacunas ficam separados no texto.
  MCP e GET compartilham o mesmo conteudo. Essa entrada nao concede acesso a
  fontes, registros ou logs, nem torna as ferramentas administrativas publicas.
- A descoberta publica de interface usa `yeshua_app_explore` e GET
  `/explorer/apps`, com um nucleo comum. Le o catalogo e arquivos HTML/JavaScript
  ja publicos do Front, selecionados por application/screen permitidos; nunca
  recebe URL, caminho de arquivo, SQL ou credenciais do chamador. Nao confundir
  essa evidencia de interface com estado de conta, regras do backend ou fontes
  privadas. O objetivo e permitir entendimento atualizado pela IA sem manter
  manuais estaticos de cada aplicativo.

- OPERATIONAL_SUPPORT_ADOPTION_STANDARD.md define os requisitos que fabricantes de software devem comprovar para utilizar o servico de suporte SRE.
- YESHUA_SRE_IMPLEMENTATION_PLAN.md correlaciona cada requisito externo com a implementacao factual, as lacunas, os testes de aceite e a ordem de evolucao interna do Yeshua.
- Toda entrega operacional deve possuir vinculo explicito com a taxonomia do documento externo: G, D, severidade, modo de execucao, classificacao de dados, identidades, outcomes ou suportabilidade, conforme aplicavel.
- As familias internas `R` e `Y` organizam sequencia e maturidade, mas nao criam requisitos ou classificacoes de codigo.
- Quando um conceito interno nao possuir correspondencia externa, tratar como lacuna da especificacao: definir primeiro o conceito externo em linguagem neutra e somente depois consolidar a implementacao interna.
- Artefatos operacionais C# usam um bloco estruturado `operational-spec` separado do marcador de ownership `yeshua`; JSON usa `_operationalSpecification` e testes usam `Trait` quando a classificacao precisar ser executavel.
- O bloco informa `standard`, `gates`, `depths`, `severities`, `modes`, `dataClassification`, `identities`, `technicalOutcomes`, `businessOutcomes` e `evidence`. Valores nao aplicaveis devem usar `notApplicable`; a marcacao nao substitui a evidencia de aceite.
- YESHUA_OPERATIONAL_EVOLUTION_STATUS.md e o resumo vivo dos conceitos, do que
  foi implementado e da rodada atual; atualizar esse arquivo antes de avancar
  para uma nova rodada.
- A identidade runtime possui contrato generico no Shared estatico; a Engine gera
  por aplicativo o provider, a injecao de dependencia, o endpoint anonimo da API,
  o reporter de inicializacao do Worker e a metadata dos projetos de host.
- Aplicativo, versao, commit e horario de build entram no `runtimeconfig` do
  artefato e sao lidos por `AppContext`; o ambiente e capturado no inicio de
  cada processo sem reflection.
- A Engine gera liveness e readiness da API e do Worker sem consultar
  dependencias externas.
- Docker, Kubernetes e ferramentas de monitoramento permanecem responsaveis
  pela saude de containers, SQL, Redis, RabbitMQ e demais recursos de infra.
- Progresso de negocio somente deve ser monitorado em fluxos com backlog e SLA
  definidos. Polling Workers gerados publicam saude do proprio laco como gauges
  de ultimo estado em memoria; nao criar servico paralelo, log, span ou evento
  por ciclo vazio.
- `ReciverBase.Execute` e o ponto unico da telemetria de Commands executados por
  API, Worker, fila ou outro host. Workers apenas agendam e chamam Receivers.
- Resultados que implementam `IWorkerCycleResult` alimentam a mesma telemetria
  com lote, itens capturados, processados e falhas, sem instrumentacao duplicada
  no Worker.
- `InstrumentedUnitOfWork` delega a medicao das consultas para
  `RepositoryTelemetry`, que registra duracao, sucesso, falha e identificador
  seguro da consulta sem expor SQL ou parametros.
- Metricas especificas de repositorio, como backlog, usam o mesmo agregador de
  telemetria. O gatilho aprovado e um probe opcional de baixa frequencia no
  Polling Worker, habilitado somente quando existe listener da metrica e
  resolvido pela DI do aplicativo.
- O probe de fila pertence ao mesmo repository da captura operacional e deve
  reutilizar o mesmo predicado de elegibilidade. Ele nao altera o `TOP` da
  captura, nao adquire lock nem muda estado; devolve somente contagem elegivel
  e idade do mais antigo. O Grafana agrega replicas com `max` por fila, operacao
  e ambiente para nao multiplicar backlog.
- O logger compartilhado e singleton e consolida Commands, repositories e
  metricas em memoria. Logs detalhados devem ser controlaveis e falhas sempre
  permanecem visiveis em formato estruturado. O detalhamento obedece a politica
  recebida do `OperationalControl`, sem exigir reinicio dos hosts.
- Falhas internas de telemetria nunca podem alterar o resultado de Commands ou
  repositories.
- O modulo `OperationalControl` permanece na Operational Intelligence API nesta
  fase. Ele possui singleton central carregado por configuracao e overrides
  temporarios em memoria; nao usa o banco de engenharia reversa.
- Decisao de 2026-10-23: o servico `operational-intelligence`, container
  `yeshua-operational-intelligence`, unifica API .NET, MCP e ambiente dos agentes
  no Compose Shared. A API e o processo principal; o SDK oficial do Codex executa
  tarefas em processo filho. SDK .NET, Git, Node/Python, Codex CLI e Claude Code
  ficam na mesma imagem; a ponte inicial executa somente Codex. Nao criar Studio.
  O nome anterior `operational-intelligence-api` permanece como alias de rede.
- O workspace do agente e proprio e VOLATIL; repositorio do servidor e storage
  sao montados somente leitura. O modo observe e somente leitura no sandbox.
  `workspace-write` exige habilitacao de servidor e escolha explicita na ordem,
  limitada ao workspace. Nao montar `/var/run/docker.sock`, conceder deploy,
  reinicio de containers ou escrita nos bancos dos aplicativos ao agente.
- Decisao de 2026-11-14: desenvolvimento pelo agente usa conta GitHub dedicada
  (`agpsi0001-lgtm`, autoria `agpsi0001@gmail.com`), independente do login Codex.
  Configuracao e token pertencem ao `providers.json` privado existente, nunca
  ao Git, imagem, historico SQL ou ambiente enviado ao modelo. A API prepara
  workspace/branch por task e faz commit, push somente da branch `codex/task-*`
  e PR em rascunho. A ponte continua `yeshua_task_send`/`yeshua_task_read`;
  nao adicionar ferramentas Git nem autorizar merge/deploy ao agente.
- Decisao de 2026-11-20: a ponte de desenvolvimento aceita `baseRef` explicita
  (branch, ref qualificada ou SHA completo) no command/MCP, persistida por pedido
  e incluida na idempotencia. O preparador faz fetch autorizado e checkout isolado
  por task, resolve o commit com rev-parse e verifica merge-base antes de executar.
  Sem base explicita, uma nova task usa BaseBranch (main por padrao); retomada
  omissa usa o SHA fixado em refs/yeshua/base, sem reset/rebase/replay. Checkout
  existente que nao contem a base solicitada bloqueia preservando arquivos.
  O destino do PR continua BaseBranch; base de trabalho nao muda esse destino.
- O isolamento de comandos do agente usa perfil AppArmor/seccomp especifico
  instalado pelo deploy Shared, sem SYS_ADMIN, privileged ou socket Docker.
  Na VPS, Codex 0.164.0 usa seu executor nativo por stdio com PIDs e /proc do
  proprio container herdados juntos; filesystem e rede continuam isolados.
  Isso permite compilar .NET sem nova API ou runner. O ambiente e administrativo
  confiavel: herdar PIDs permite sinalizar processos do mesmo usuario dentro do
  container. Nunca aplicar esse modelo a codigo arbitrario de tenants.
- O diagnostico de ocupacao por diretorio do host e entregue ao agente em
  `/host-diagnostics/disk-usage.json`, por bind somente leitura e pela ferramenta
  privada `yeshua_storage_usage`, sem exigir shell dentro do sandbox Codex. O deploy shared
  instala coleta de metadados no host a cada 15 minutos, com baixa prioridade e
  prazo limitado. Nao altera permissoes das pastas originais nem entrega socket
  Docker ao agente. Escopos sobrepostos nao podem ser somados; horario e leituras
  parciais devem ser explicitados. Metricas atuais continuam no MCP existente.
- O agente operacional deve consumir a Operational Intelligence API, MCP local,
  telemetria e uma copia de trabalho do repositorio para autoconhecimento do
  servidor. Credenciais de agentes devem entrar somente por ambiente/segredo do
  servidor, nunca gravadas na imagem.
- Usuario classificou os tres volumes do agente operacional (workspace, Codex
  e Claude) como VOLATEIS, fora do backup. Estado funcional que precisar de
  persistencia deve ser mantido no banco correspondente ja protegido por backup,
  pelo caminho normal da aplicacao, nao depender de arquivos desses volumes.
  Nao criar backup particular ou outro banco de estado. Credenciais tecnicas
  continuam na configuracao privada padrao; nao copiar sessoes/tokens das CLIs
  para SQL por essa decisao. A ponte autorizada em 2026-10-23 persiste somente
  seus pedidos, recibos, progresso, respostas e referencia de conversa em
  `OI_AgentTasks`/`OI_AgentTaskMessages` no banco operacional existente, pelo
  repository. Isso nao exporta arquivos/historicos internos das CLIs. Perder
  uma sessao volatil exige nova tarefa; respostas persistidas continuam legiveis.
- A ponte minima do MCP usa `yeshua_task_send` (criar/continuar) e
  `yeshua_task_read` (listar/consultar), com Commands/Receivers e repository.
  `requestId` identifica uma ordem idempotente; `taskId` identifica a conversa.
  O worker local processa uma ordem por vez e nao usa RabbitMQ. Uma falha ou
  reinicio nao repete automaticamente uma ordem em execucao: ela fica Failed ou
  Interrupted. Esta primeira versao exige uma unica instancia operacional.
  A resposta de voz e produzida pelo cliente que consultar o resultado; o MCP
  nao inicia notificacao, conversa nem fala automatica no celular.
- Listagens de tarefas incluem `selectionNumber`, valido somente para aquela
  lista. O cliente conserva numero -> taskId na propria conversa; selecionar
  uma task apenas le seu contexto. Nao criar selecao global compartilhada entre
  clientes nem usar posicao de lista como identidade de tarefa.
- A autenticacao ChatGPT do Codex operacional e mediada pelo mesmo MCP privado:
  `yeshua_codex_status` consulta e `yeshua_codex_auth` inicia login por codigo,
  cancela ou desconecta, sempre por pedido explicito. O cliente nao acessa o
  Codex diretamente; `codex app-server` e filho local por stdio, sem porta nova.
  Este uso e administrativo da instancia pessoal/confiavel, nao autenticacao de
  clientes/tenants nem servico comercial hospedado com assinatura ChatGPT.
- No modo ChatGPT, account RPC e executor compartilham um unico CODEX_HOME e
  workspace. Nao manter historico separado por conta nem sobrescrever a thread
  original de uma task. Continuacao sem sessao/ID confirmado falha sem criar
  outra conversa; retomada entre contas reais exige homologacao A -> B.
  A fila nao retira ordens durante login ou sem autenticacao valida. Mudanca de
  conta e recusada durante claim/execucao; sessionId de controle e requestId
  protegem contra chamadas atrasadas e repetidas. Nao fazer rodizio automatico
  por cota, fallback para API key, replay de trabalho ou expor senha/tokens.
- O marcador tecnico `.yeshua-reauthentication-required` no CODEX_HOME contem
  apenas a exigencia de concluir login apos uma troca interrompida. Nao e fila,
  historico ou cofre novo. Continua VOLATIL com o volume Codex; tokens permanecem
  exclusivamente no cache nativo da CLI, nunca SQL, Git, logs ou respostas MCP.
- Decisao revisada pelo operador em 2026-11-17 (PR #33): `yeshua_deploy`
  segue exatamente o acesso das ferramentas administrativas existentes, por
  `McpToolRegistry`/`McpAccessPolicy` e conexao privada/tunel. Essa conexao e a
  autorizacao; nao criar confirmacao adicional, approvals por requestId, segunda
  autenticacao do operador ou outro sistema de permissoes. `requestId` serve
  somente para deduplicacao e consulta. A ponte SSH com comando forcado chama
  exclusivamente `infra/docker/deploy.sh` (all para completo), com destinos
  allowlist, sem orquestracao propria, socket Docker ou
  root irrestrito. Recibos/logs privados ficam em
  `Storage/persistent/infra/deploy-bridge`, area administrativa do host coberta
  pelo backup existente, fora dos volumes volateis do agente. Estado incerto
  vira Interrupted, sem replay. Ver `infra/deploy-bridge/README.md` para a
  configuracao tecnica. Esta tarefa altera codigo/testes da PR existente; nao
  autoriza deploy, ativacao, alteracao do host ou merge.
- Decisao de 2026-11-19 (issue #47): `yeshua_deploy` nao aceita `releaseTag`.
  A ponte baixa a entrada deploy.sh oficial da main e a executa somente com o
  alvo, sem env de tag ou skip-update; o script atualiza pelo fluxo de main. Clientes antigos devem
  omitir o campo. Recibos antigos seguem consultaveis por status, mas seus IDs
  nao podem ser reutilizados como execucao de main. Idempotencia e locks ficam
  no caminho existente, sem replay de execucao incerta.
- Decisao explicita de 2026-11-19 (issue #51): ativar a ponte de deploy na
  estrutura atual, sem separar MCP/Codex nem criar containers. O provider privado
  declara Deploy.Enabled; o loader fornece destino/caminhos fixos, o Compose
  monta somente a chave dedicada em leitura, e o deploy Shared instala a conta
  SSH restrita, helper e autorizacao no host. Reinstalacao recompõe esses itens
  reutilizando a chave privada restaurada. A instancia atual permanece uma
  unidade administrativa confiavel: nao prometer isolamento entre MCP e Codex
  que compartilham usuario/container. A separacao fica para a frente futura de
  agrupamento de agentes. A conexao privada continua sendo a autorizacao, sem
  confirmacao adicional por deploy nem acesso geral ao host.
- A recuperacao administrativa `yeshua_agent_restart` exige pedido explicito,
  `confirm=true` e o par taskId/requestId de `activeExecution`. Ela interrompe
  somente o processo da ordem atual e persiste Cancelled/ManualCancellation, sem repetir trabalho,
  apagar sessoes ou conceder controle Docker ao agente. Um pedido atrasado nao
  pode interromper a ordem seguinte. Mensagens enfileiradas nao sao canceladas.
  Cada turno ja inicia um processo novo; nao existe daemon Codex a reiniciar.
- API/MCP totalmente indisponivel exige recuperacao externa pelo SSH do host.
  `infra/Shared/DockerCompose/restart-operational-intelligence.sh --confirm`
  valida labels e reinicia somente o container operacional, sem deploy, exclusao
  de volumes, restart do daemon Docker ou de bancos. Nao expor outra porta nem
  montar socket Docker para contornar essa fronteira. Restart por voz de um MCP
  morto nao esta implementado por essa ferramenta.
- Politicas operacionais sao identificadas por `Application + Environment`,
  permitindo configuracoes independentes para producao e homologacao.
- Cada host gerado mantem snapshot local e sincroniza a politica por polling. O
  RabbitMQ somente sera considerado se a latencia ou o custo medidos justificarem.
- A primeira centralizacao OTLP do Yeshua usa um pacote unico
  `yeshua-observability` no Compose Shared, baseado em OpenTelemetry Collector,
  Loki, Tempo, Prometheus e Grafana. O pacote inicia como um bloco operacional
  unico, com retencao padrao de 5 dias e limites apertados de CPU/memoria; a
  separacao fisica dos componentes so deve ocorrer quando medicao real
  justificar.
- Metricas operacionais nascem no `Meter` compartilhado `Yeshua.Operational`.
  Commands, repositories, sagas, transicoes e resultados `IWorkerCycleResult`
  alimentam counters, gauges e histogramas na mesma borda que ja decide a
  telemetria. IDs de tenant, entidade, documento, trace, query ou execucao nao
  sao labels de metricas; continuam em logs e traces para investigacao.
- O Collector coleta CPU, memoria, disco, filesystem, carga, containers e a
  propria saude do pipeline por receivers oficiais. O container principal de
  observabilidade nao monta `docker.sock`. O receiver `docker_stats` acessa um
  proxy isolado em rede interna, que permite apenas `GET`/`HEAD` para ping,
  versao, listagem, inspecao e estatisticas; qualquer endpoint de controle,
  logs ou arquivos e negado. Essa pequena borda de menor privilegio pertence ao
  mesmo pacote operacional e nao autoriza acesso Docker para a Inteligencia
  Operacional nem para agentes.
- O Grafana provisiona os dashboards oficiais por arquivos versionados. Saude
  dinamica compara o presente com uma linha de base operacional aprovada e
  versionada por servico, operacao e ambiente, sem permitir que degradacao
  gradual vire o novo normal. Prometheus preserva os fatos historicos; a
  Inteligencia Operacional governa snapshots; Grafana somente consulta e exibe.
- Na renomeacao para `yeshua-observability`, a pasta de configuracao passou a
  `infra/Shared/DockerCompose/observability`; o bind de dados continua em
  `/root/YeshuaStorage/volatile/infra/telemetry`, sem mover/apagar conteudo.
  `yeshua-telemetry` permanece como alias de rede. Grafana usa `/observability/`
  e a rota antiga `/telemetry/` redireciona. Variaveis de sinais OTLP conservam
  o prefixo `YESHUA_TELEMETRY_*`. Deploy/backup/importacao reconhecem a transicao.
- Um sistema ou fluxo somente deve ser aceito no suporte normal apos comprovar os requisitos G1 a G7 para o escopo declarado; sistemas incompletos permanecem em adequacao.
- `Yeshua.Engine.AIContextBuilder` produz o indice estatico e versionado do codigo-fonte.
- A exploracao funcional reaproveita a DSL original indexada, os metadados ja
  gerados e as consultas existentes. Nao manter outro grafo/manual paralelo para
  reescrever regras que ja estao na DSL ou nos miolos. A DSL descreve as bordas;
  os fontes Custon explicam a implementacao. Migrations originais nao equivalem
  automaticamente ao modelo consolidado que a Engine usa na geracao.
- Por decisao explicita de 2026-10-30, trechos dos fontes/DSL indexados podem ser
  entregues ao agente externo do usuario. Selecao, paginacao e limites controlam
  pertinencia/volume, nao criam niveis de permissao para ler codigo. Um futuro
  bloqueio de funcao exige marcador explicito. A leitura nunca autoriza escrita
  no Git, envio de tarefas, autenticacao de agentes ou operacoes de deploy.
- `yeshua_source_search` e GET/POST `/api/source-context/search` usam o mesmo
  `SourceSearch` e repository. A descoberta de aplicativo/build precede a busca
  por DSL, tela/acao/metadados, arquivo ou simbolo. Respostas de continuacao
  preservam application/version/buildId. Ocorrencias textuais sao candidatos;
  referencias estaticas nao comprovam execucao. Nao buscar automaticamente no
  Git/disco quando faltar snapshot. O runtime conserva seus provedores atuais.
- A escrita acumulativa de `Contexto.txt` na Engine foi desativada. Chamadas
  antigas de WriteContexto sao inertes e o argumento legado context nao grava
  arquivos. Preservar os TXT antigos; nao recriar esse mecanismo como mapa.
- O indice operacional usa atualmente o database proprio `Context_CLINICA`.
- Esse database pode compartilhar a instancia SQL da Clinica e do MDF-e, mas nunca os catalogos dos aplicativos.
- `Yeshua.OperationalIntelligence.Api` consulta o indice e nao referencia a Engine nem projetos de aplicativos.
- `RuntimeContextCollector` consulta as evidencias runtime no Loki pelo cliente
  ja existente da Operational Intelligence API. A coleta e somente leitura,
  limitada por periodo e volume e filtravel por aplicacao, versao, ambiente,
  raiz, operacao, entidade operacional e trace. Ela nunca chama APIs dos
  aplicativos nem adiciona trabalho ao caminho quente.
- A correlacao runtime-codigo usa os rotulos `service_version` e
  `service_commit_sha` do Loki para selecionar o snapshot indexado. Logs podem
  sugerir simbolos e fontes, mas essas relacoes permanecem inferencias; bundles
  devem separar fatos runtime, inferencias de fonte e lacunas de evidencia.
- O PostBuild sempre materializa a ficha G1-G7. Gates sem evidencia ficam
  `Missing`; evidencias obrigatorias nao aprovadas deixam o gate `Failed`.
  Somente o modo final `--require-gates` exige todos os gates aprovados, sem
  quebrar as verificacoes tecnicas parciais anteriores.
- Quando o usuario solicitar uma investigacao, o agente deve chamar diretamente a Operational Intelligence API e interpretar o resultado; o Swagger e opcional e nao deve ser delegado ao usuario sem necessidade.
- A API, o orquestrador e os coletores permanecem no mesmo projeto e processo nesta fase.
- O MCP fica em `Yeshua.OperationalIntelligence.Api/Modules/Mcp`, no mesmo
  processo da API, usando o SDK oficial `ModelContextProtocol.AspNetCore` e
  Streamable HTTP. Schemas, negociacao e anotacoes usam os tipos do SDK.
  Nomes anunciados usam underscores; nomes antigos com pontos sao aliases de
  chamada sujeitos ao mesmo acesso. O endpoint publico `/operational/mcp`
  anuncia as leituras publicas `yeshua_health`, `yeshua_explorer`,
  `yeshua_app_explore` e `yeshua_source_search`.
- Ferramentas de dados runtime/banco e a ponte administrativa de tarefas exigem
  loopback na porta privada 5729 do mesmo processo. Nao publicar essa porta no
  host nem no Nginx; headers de proxy nao concedem acesso. Secure MCP Tunnel
  autentica a conexao do workspace administrativo autorizado. O cliente oficial
  de tunel e opcional e inicia em processo filho quando Id/ApiKey estao juntos
  no `providers.json` privado existente; nenhuma chave aparece em argumentos,
  imagem, Git ou payloads de ferramentas. Sem configuracao, nao inicia tunel.
  Instalar o plugin e testar voz na conta/celular ainda exige homologacao real.
- `DEBITO TECNICO CRITICO`: definir o conceito formal de controle de acesso
  para ferramentas MCP que leem banco de dados, bundles completos,
  historico Git, logs e telemetria. A leitura de trechos indexados pela pesquisa
  publica segue a decisao explicita acima; dados runtime devem ser tratados como
  recurso interno/confiavel. Antes de expor para usuarios, tenants, clientes ou
  agentes externos, e obrigatorio definir autorizacao por usuario, tenant,
  aplicativo, ambiente, escopo, finalidade, tabelas/colunas permitidas,
  mascaramento de dados sensiveis, auditoria e limites operacionais. Acesso a
  banco transacional nunca pode ser livre ou implicito.
- O gate R05 roda no Console transitorio `Yeshua.OperationalIntelligence.PostBuild`; a API Central nao executa builds ou testes e futuramente apenas recebera os relatorios.
- A Engine gera `PostBuildManifest.json` por aplicativo junto ao projeto de smoke tests. O runner confere identidade, versao, saude de API e Worker, executa o smoke CRUD e retorna exit code de gate.
- Identificadores como R05 e R06 representam requisitos/etapas do plano, nunca classificacoes de codigo, namespaces ou projetos. Testes usam categorias funcionais como `TechnicalSmoke` e `BusinessSmoke` e sao mapeados documentalmente aos requisitos que comprovam.
- Cenarios de `BusinessSmoke` pertencem inicialmente ao projeto de testes do aplicativo; futuramente a DSL declara o que for padronizavel, a Engine gera as bordas e IA/dev mantem somente regras e assercoes especificas em `Custon`.
- Endpoints HTTP cuidam apenas do transporte; `OperationalContextOrchestrator` seleciona e coordena coletores.
- Cada fonte adicional de contexto implementa `IContextCollector` e devolve evidencias normalizadas.
- O GPT recebera futuramente um pacote de evidencias consolidado pelo orquestrador; coletores nao chamam o GPT diretamente.
- A primeira API pesquisa aplicativos, builds, campos, classes, funcoes e investigacoes combinadas.
- `POST /api/investigations` preserva o diagnostico bruto dos coletores.
- `POST /api/investigations/context` entrega ao agente somente a pergunta, a instrucao e os fontes ranqueados com linhas relevantes; referencias e cadeias detalhadas permanecem no diagnostico bruto.
- A API seleciona os fontes; o Codex le diretamente o codigo selecionado para interpretar a regra e responder a pergunta.
- O contexto compacto instrui o agente a consultar exclusivamente os fontes listados, citar as evidencias utilizadas e declarar insuficiencia sem ampliar a busca automaticamente.
- `pendencia`: distinguir escrita sintatica em campos C# de escrita semantica realizada por SQL, ORM ou integracao externa.
- Tenant nao pertence ao indice estatico; aplicativo, versao, arquivo e linha identificam o recorte do fonte.
- `pendencia`: publicar o indice diretamente pelo AIContextBuilder sem depender da execucao manual do script de carga.
- `pendencia`: adicionar coletores de logs, metricas, traces, banco operacional e APIs legadas antes da integracao com GPT.
- `pendencia`: mover a coleta para Worker somente quando houver execucoes longas, fila ou necessidade de continuidade apos a requisicao HTTP.
- A engenharia reversa recebe manifesto explicito com sistema, tipo Yeshua/Legacy, versao, solucao e lista fechada de projetos/diretorios.
- Cada carga Roslyn e um snapshot completo; o historico Git e independente e nao e mecanismo incremental do indice.
- Historico Git considera somente commits confirmados alcancaveis por `HEAD`; working tree nunca e armazenada.
- O snapshot preserva o conteudo integral dos fontes comprimido e deduplicado por SHA-256.
- O bundle de contexto reune fontes, propriedade, editabilidade, fonte da verdade e historico confirmado em um arquivo.
- O indice e hibrido: Roslyn fornece referencias semanticas C# e um indice textual complementar localiza DSL em strings, JavaScript, TypeScript, HTML, Razor, Vue e SQL.
- Evidencias textuais sao identificadas como `TEXT_REFERENCE`; elas selecionam fontes candidatos, mas nao devem ser interpretadas como prova semantica de leitura ou escrita.
- O perfil `BusinessRule` exclui contratos, classes-base, testes e bordas arquiteturais.
- Arquivos regeneraveis recebem `GENERATED_REGENERABLE`; custom criados uma vez recebem `DSL_SEEDED_CUSTOM_OWNED_BY_DEV` e nunca sao sobrescritos.
- Especificacoes em projetos Studio sao classificadas como `DSL_SPECIFICATION`.

## Clinica E Executor Codex

- Recorrencia de consultas e uma capacidade local do painel Atendimentos,
  declarada em M000009: Prever/ConfirmarRecorrenciaConsultas usam o receiver
  interno ExecutarRecorrenciaConsultas e os repositories existentes. A entidade
  interna, com tenant, PlanoRecorrenciaConsulta guarda previa e recibo idempotente;
  nao possui CRUD publico. Confirmacao revalida catalogo, vinculo, versoes e
  conflitos sob a mesma trava de profissional usada pelo agendamento normal.
  Todas as ocorrencias e o recibo pertencem a uma unica transacao. Calendario
  usa America/Sao_Paulo e data final inclusiva. Edicao de serie futura preserva
  consultas passadas/iniciadas e rejeita previa desatualizada; nao ha worker,
  saga, alertas de termino ou execucao automatica. Ver
  docs/operational/clinica/RECORRENCIA_CONSULTAS.md. Implementacao de desenvolvimento;
  testes sem banco nao comprovam isolamento/concorrencia real do SQL Server.

- PsychologySessionInsight mantem transcricao e resumo como dois StepWait
  independentes, conservando os identificadores de steps ja persistidos.
- Novas sagas pertencem a Sesoes; a referencia explicita ao upload usa sua
  OperationalEntityId imutavel como CorrelationId da saga, com normalizacao N/D.
  Finalizacao repetida do mesmo upload retorna o processamento existente.
- Transcricao literal fica no payload persistido do primeiro step. Os tres
  campos clinicos sao aplicados somente depois de validar todo o resumo.
  StatusProntuario usa 2 Pendente e 3 Concluido; falha tecnica fica na saga.
- ConfigureSagaWorkers(..., generateQueueWorkers: true) opta pelo transporte
  gerado e persistencia transacional dos steps. A opcao explicita evita criar
  consumidores concorrentes aos transportadores customizados de outros apps.
  A padronizacao integral dos repositories internos ainda permanece pendente.
- MessageId da Outbox identifica a tentativa logica; reentrega preserva o id,
  retry do step gera outra tentativa. Resultado confere requestId, step, saga,
  escopo e duplicidade. Confirmar pedido da fila somente apos publicar seu
  resultado com confirmacao do broker.
- Apps.Clinica.Codex.Enabled no credentials.json geral ativa o consumidor de
  resumo no Docker operacional unificado existente (operational-intelligence).
  API e consumidor sao supervisionados no mesmo container; nao substituir a API
  pelo processo de fila. Codex usa sua autenticacao privada existente, recebe
  somente a transcricao e devolve JSON validado. A transcricao padrao permanece
  OpenAI HTTP no Worker C#, com credencial Apps.Clinica.Transcription.
- O storage original /storage continua somente leitura e com permissoes
  preservadas. O consumidor usa o alias /clinica-work para montar apenas sua
  pasta temporaria de saida, pois a raiz do storage da VPS e privada ao root.
  Nao abrir a raiz para o usuario agent. Ver docs/operational/clinica/CODEX_EXECUTOR.md.
- O painel Atendimentos do Clinica foi implementado em 2026-10-27 no Front
  Central (`Custon/Apps/Clinica/pages/atendimentos.*`), com Commands declarados
  em M000005. Nao criar saga para o ciclo clinico: agendar, iniciar, encerrar,
  salvar, finalizar e corrigir sao Commands normais. A saga de audio permanece.
  UsuarioAcessoId vincula explicitamente o profissional ao usuario; o vinculo
  usa Command administrativo e nao depende do criador do cadastro. Leituras e
  escritas do painel exigem tenant e profissional. O CRUD legado de sessoes e
  revisoes nao pode contornar autorizacao, versao e revisao do prontuario.
  VersaoAtendimento protege atualizacoes concorrentes; finalizacao e correcao
  preservam snapshot dos campos do painel, autor, data e motivo. O diagnostico
  criptografado nao e copiado para JSON nem alterado por esses Commands.
  Inicio/fim reais nao substituem DataInicio/DataFim previstos. Legados realizados
  podem ser revisados sem inventar horarios reais. Falta usa status novo 4.
  Cada upload finalizado continua iniciando uma saga tecnica, correlacionada ao
  OperationalEntityId do upload. ApplyInsight nao pode escrever automaticamente
  no prontuario e MarkInsightPending nao reabre registro; resultado validado
  permanece no payload do step como sugestao para incorporacao humana explicita.
  O gravador usa MediaRecorder WebM, chunks de dez segundos, pausa/retomada e
  IndexedDB para recuperacao por tenant/usuario/sessao. Por orientacao explicita
  do usuario em 2026-10-28, reutilizar o mecanismo do gravador existente:
  captura -> partes individuais no IndexedDB -> envio ordenado durante a gravacao,
  com backoff e pausa por fila cheia. O nucleo de `audio.html` e compartilhado em
  `session-recorder.js` pela pagina original e pelo painel; nao manter gravador
  paralelo nem acumular a consulta inteira em arrays de Blobs. Partes confirmadas
  deixam a fila, preservando uma cauda confirmada para finalizar/recuperar; somente
  IsFinalized com SagaId remove os metadados e a cauda final. Falha de envio nunca
  descarta partes por numero de tentativas. Audios da versao acumuladora anterior
  continuam recuperaveis por migracao explicita da pendencia local.
  Agenda/transcricao/resumo usam somente Atualizar: sem polling, consulta ao
  recuperar foco ou consulta automatica ao parar/enviar o audio. Atualizar nao
  recria o editor nem substitui texto; conserva selecao, rolagem e detalhes abertos.
  Progresso local da captura e autosave de texto nao consultam essas projecoes.
  A API valida o profissional e a
  finalidade/autorizacao declarada; a chave OpenAI continua exclusivamente privada.
  Ver docs/operational/clinica/PLANO_PAINEL_ATENDIMENTOS.md para fluxo e limites.
- A configuracao inicial do Clinica foi declarada em M000007:
  ConfiguracaoInicialClinica coordena tres StepWait.HttpApi.Immediate para
  estabelecimento, profissional do proprio usuario e servico habitual. O painel
  devolve ConfiguracaoNecessaria na leitura existente quando falta profissional,
  clinica ou servico, e abre o assistente em vez de falhar o aplicativo.
  A saga e retomavel por tenant/usuario/ProcessingScope; cadastros existentes
  exigem escolha explicita e somente profissionais sem vinculo ou do proprio
  ator sao elegiveis. Cada Command grava cadastro e fato na mesma transacao;
  a Inbox e o ISagaStepInvoker existentes aplicam e continuam. Confirmacoes
  repetidas usam hash do input por step, sem duplicar cadastros ou fatos.
  Individual/equipe pertence a Clinica.TipoEstrutura. Especialidade e grupo de
  servicos continuam opcionais; outras modalidades clinicas nao foram criadas.
  Configuracao nao grava paciente, consulta, audio nem dados reais por inferencia.
- Modelos de consulta do Clinica sao um catalogo fixo do aplicativo, nao um
  construtor de formularios. IDs/version inicial: 1/1 Psicologia completa e
  2/1 Registro simplificado (registro da sessao e proximos passos). Servico
  escolhe ModeloConsulta; Sesoes captura ServicoId, ServicoNome, ModeloConsulta
  e VersaoModeloConsulta no INSERT. NULL/zero legado continua como 1/1, sem
  reinterpretar consultas antigas pelo cadastro atual do servico.
  Profissional.ServicoHabitualId e opcional e alterado por Command proprio,
  restrito ao tenant e profissional do ator. ConsultarAtendimentos traz o
  habitual na consulta ja existente do profissional; abrir o agendamento com
  habitual nao consulta APIs. Opcoes sao consultadas sob demanda uma vez por
  painel e invalidadas por Atualizar; nao criar cache global, configs no token,
  COUNT por agendamento ou polling. O INSERT valida e captura servico/modelo
  na mesma ida ao banco; modelo alterado ou servico excluido exige atualizar.
  A saga de audio mantem seu contrato canonico de tres sugestoes. No modelo
  simples, a incorporacao humana une essas sugestoes no registro da sessao;
  nenhum retorno da IA finaliza ou altera automaticamente os campos humanos.
- Os 12 cadastros de negocio do Clinica usam projecoes Standard pequenas
  declaradas em M000008: filtros e colunas de pesquisa nao repetem o formulario
  completo. Consultas declaradas em migration posterior devem ser consolidadas
  pela Engine; Contains continua uma busca parametrizada, e filtros escalares
  opcionais nao viram listas de enumeradores. Obrigatoriedade, tamanho e
  editabilidade do formulario derivam dos campos da DSL.
  O cadastro rapido de paciente no agendamento reutiliza Paciente/PostPaciente,
  sua autorizacao, factory e DomainBehavior. Nao criar Command, endpoint ou saga
  paralelos para esse cadastro. Nome e telefone sao obrigatorios; nascimento e
  os demais dados continuam opcionais. A resposta seleciona o paciente no
  estado local, conservando servico e horarios, sem recarregar o painel.
  Atendimentos permanece o dashboard pelo hook existente; troca de aplicativo
  entra em #dashboard. Sessoes e revisoes sao consultaveis no cadastro padrao,
  mas sua escrita continua exclusivamente pelas acoes do painel.
- Direcao arquitetural implementada localmente para transcricao:
  Saga -> Outbox -> execucao externa -> Inbox -> Saga, sempre.
  OpenAI e Codex sao ambos executores externos. A escolha de destino pertence
  ao processamento da Outbox, nunca ao Receiver da saga. Nao criar caminho de
  resultado direto para OpenAI nem alternancia entre step interno e externo.
  Ver docs/operational/clinica/ESTUDO_API_OPENAI_TRANSCRICAO.md.
- Escopo confirmado para essa integracao: preservar gravacao/telas atuais,
  envio dos chunks e recepcao/juncao pelo C#, que o usuario informa funcionarem.
  A troca comeca no arquivo finalizado e abrange a transcricao externa. Preparo
  eventual de formato/tamanho fica no Worker, depois do upload existente.
- O ponto de extensao e o yOutBoxWorkerHandler existente: selecionar adaptador
  OpenAI HTTP ou entrega por fila para executor externo, sem novo host/Worker.
  Ambos preservam pedido e retorno versionados, identidade, retry e idempotencia.
  Normalizar a resposta HTTP na mesma entrada de Inbox; nunca aplicar no step
  ou no prontuario a partir do adaptador. Confirmar a Outbox somente apos garantir
  entrega/retorno duravel conforme o transporte, com transacoes curtas e reserva
  adequada ao tempo de I/O. A Inbox valida rota por fila ou contrato logico
  declarado independente de transporte, sem inventar fila ficticia.
- Preservar destino/identidade dos pedidos ativos ao trocar configuracao, usando
  metadata existente da Outbox antes de criar campos. Sem fallback automatico.
  Nao reformar ISagaStepHandler para async por causa da OpenAI: o processamento
  da Outbox ja tem borda assincrona. FFmpeg e preparo ficam depois do upload.
  Os chunks MediaRecorder de dez segundos nao sao garantidos como arquivos
  independentes; manter a juncao C# no piloto. Resumo continua separado.
- TranscriptionDeliveryFactory aplica o conceito Strategy no processamento da
  Outbox: OpenAI HTTP e Queue implementam IOutboxDeliveryStrategy. OpenAI e o
  padrao de novas transcricoes; resumo permanece Queue. O destino fica congelado
  em TransportData.DeliveryProvider antes do envio, sem nova coluna ou fallback.
  Entregas antigas recuperadas/retried sem destino explicito preservam Queue.
  Retorno HTTP entra pela aceitacao comum de Inbox e e persistido na mesma
  transacao curta da confirmacao da Outbox, com fence de reserva e escopo.
  Retry transitorio pertence a Outbox; falha terminal devolve contrato pela
  Inbox e evita espera infinita. O limite HTTP total e 240 s para reserva de 5 min.
  FFmpeg condicional no Worker prepara partes; upload e gravacao nao mudam.
  Chave/modelo usam Apps.Clinica.Transcription no credentials.json geral privado.
  Esse arquivo e a fonte unica tambem para as conexoes e demais chaves; nao
  criar provider separado ou fallback para a chave OpenAI.
  Ver docs/operational/clinica/OPENAI_TRANSCRIPTION.md. API/Worker publicados na
  VPS em 27/10/2026; prova do adaptador C# + FFmpeg + OpenAI com voz sintetica
  aprovada. Resumo separado publicado no mesmo Docker operacional. Homologacao
  usa conta da Central e abre a sessao local por getMenu antes dos Commands;
  nao usar a senha da Central no login legado do aplicativo. O ensaio de
  gravacao por microfone na tela permanece separado do teste real de API.

- Extensao de desenvolvimento da transcricao Clinica: `Groq` e um destino
  explicito de `TranscriptionDeliveryFactory`, com Strategy propria e perfil
  `Apps.Clinica.Transcription.Groq` no mesmo arquivo privado por ambiente.
  Multipart, preparo e validacao HTTP sao reutilizados localmente em
  `OpenAICompatibleTranscriptionDeliveryStrategy`. Nunca usar chave/modelo/URL
  OpenAI como fallback Groq; o destino continua congelado na Outbox e resumo
  continua Queue. OpenAI permanece o padrao. Implementacao local para testes,
  sem autorizacao de deploy ou ativacao em producao.

## Ajuda E Chamados Da Central

- Quando o usuario esta em outro aplicativo, a Ajuda usa a troca de sessao
  existente em getMenu da Central para obter uma credencial Central. Essa
  credencial fica somente em memoria, vinculada ao token de origem e validade,
  sem substituir a sessao ativa do aplicativo. Tenant e usuario devem coincidir;
  nenhuma politica de autorizacao do servidor e relaxada para atender a Ajuda.
- Quando o acesso ocorre em HTTP, a Ajuda, chamados por texto, prompt e versao devem
  funcionar em origem insegura. Identificadores usam randomUUID quando existe
  ou UUID v4 com getRandomValues; nao usar Math.random. Gravacao exige contexto
  seguro do navegador; em HTTP, explicar e oferecer HTTPS em outra aba, sem
  redirecionamento global nem perda do texto. Copia alternativa fica dentro do
  dialogo ativo para respeitar a restricao de foco dos modais.
- Havendo certificado valido para playsis.com.br, o gateway redireciona HTTP
  para HTTPS no proprio Nginx, para o site inteiro. O deploy verifica cadeia,
  finalidade, hostname e validade do certificado com OpenSSL; a configuracao
  HTTPS ativa tambem declara o servidor HTTP de redirecionamento. Sem
  certificado valido, permanece o servidor HTTP de fallback. Retorno 307
  preserva metodo/caminho/query e nao fixa no navegador uma regra permanente
  que impediria esse fallback. Nao ha validacao de certificado, consulta a
  arquivos de certificado, banco, worker ou chamada ao aplicativo por requisicao. O
  bootstrap Certbot existente continua emitindo com o gateway parado.
- Pendencia preexistente conferida em 2026-11-17: Certbot 2.9 usa standalone,
  certbot.timer esta ativo e nao ha hooks pre/post/deploy. A renovacao sem
  intervencao precisa liberar a porta 80 e recarregar o Nginx; setup-cert.sh
  faz essa coordenacao somente na execucao explicita. Certificado atual valido
  ate 2027-01-19. A correcao de redirecionamento nao reemite certificados.
- Decisao de 2026-11-17: Ajuda abre um dialogo comum com Chamado, Ajuda com IA
  e Sobre. A versao instalada fica em Sobre, fora do conteudo do dashboard.
  ChamadoSuporte e uma entidade interna da Central declarada na DSL; preparacao,
  abertura e consulta usam Commands normais e repositories, sempre por tenant
  e usuario autenticados. Metadados de navegacao sao automaticos, sem valores
  de formularios, query strings ou credenciais. Descricao e NeverCapture.
- Relato por voz reutiliza SessionRecorder, IndexedDB, upload em partes,
  UploadTokenHelper e a saga/Outbox/Inbox existentes. O nucleo de montagem e
  transcricao HTTP e compartilhado; Central usa namespace de arquivo central e
  contrato central.audio.transcribed para evitar colisao com Clinica. Retorno
  preenche texto revisavel; somente Enviar chamado confirma a abertura.
- Central pode usar Shared.Transcription no arquivo privado; sem esse perfil,
  reutiliza Apps.Clinica.Transcription, preservando OpenAI/Groq/Queue e sem
  copiar chaves no Git. A chave de upload Central e derivada uma vez no loader
  privado por HMAC-SHA256 da raiz JWT, com proposito Central.Support.Upload.v1;
  nao e o token JWT nem a chave de upload da Clinica. Rebuild preserva o acesso
  usando o mesmo arquivo privado e o storage persistido.
- A evolucao do relato contextual e acompanhada na issue #89: a linha do tempo
  guarda acoes e resultados seguros e o pacote referencia a narracao revisada.
  Snapshot e imagem derivada sanitizados, classificacao e navegacao pertencem ao
  Front compartilhado; nao capturar valores sensiveis por leitura automatica.
  Implementacao local nao comprova homologacao de voz/filas/pipeline reais.
  Matriz vigente: docs/operational/evidencias/issue-89/continuation/VALIDATION.md.

## Reconciliacao de conteudo do PR #81 em 2026-12-01

A main consultada em 1c91fabe40ea6e4be7e8fe885462ce0cf0d1e2e9 ja inclui o
PR #80 e a versao 1.0.26. Seu conteudo foi reconciliado no workspace com o
PR #81, preservando integralmente as instrucoes anteriores. A ancestralidade
Git e a publicacao ainda dependem do mecanismo autorizado do aplicativo;
importar conteudo nao constitui merge de main nem confirma PR mergeable.
Nao interferir na tarefa OAuth separada d80a8b0c-cc86-4b9d-a5fb-9fd6ff567cb7.

## Registro da issue #79 anterior a essa reconciliacao

- Issue #79: MCP operacional acrescenta yeshua_business_applications,
  yeshua_business_operations e yeshua_business_execute no mesmo registry/SDK.
  Metadados anonimos exigem BusinessExposure.PublicMetadata explicito; catalogo
  real continua fechado. Execucao exige scheme OAuth Central local, inclusive
  no listener privado, e usa o mesmo receiver/sender/JWE de #76. Componentes
  reutilizados pertencem ao Infrastructure.Shared da Central existente; nao ha
  proxy remoto para autorizacao nem outro executor. Policy operacional, tools
  anteriores, tunel e endpoint BusinessMcp da Central permanecem. Desafio por
  ferramenta usa securitySchemes e mcp/www_authenticate em _meta, sem login tool.
  Perfil/root sao os mesmos do provider privado; nenhum perfil foi ativado ou
  exportado ao host operacional nesta tarefa. PR #80 nao foi incorporado nem
  alterado: afeta publicacao OAuth futura, nao testes locais. Homologacao real,
  compatibilidade da UI ChatGPT e escolha/revisao da audiencia canonica frente
  ao alias operacional continuam obrigatorias antes de publicar a unificacao.
  Sem merge, deploy, banco real ou delegacao humana. Detalhes e limites em
  docs/operational/UNIFICACAO_MCP_OAUTH.md.
