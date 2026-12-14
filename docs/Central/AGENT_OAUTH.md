# OAuth de agentes externos — issue #76

## Sessão normal e MCP unificado

Há um único MCP, endereço e catálogo. O executor decide acesso: ferramentas
públicas executam sem login; as locais protegidas validam o token da Central
e exigem datacenter.administrar pelo McpAccessPolicy compartilhado. O registry
chama suas implementações diretamente, sem HTTP para o próprio processo.
A rota genérica /api/operations/{nome} e seu cliente de retorno foram removidos.

O mesmo verificador protege as rotas HTTP operacionais que já existiam.
As APIs de fontes indexados, investigações e políticas mantêm seus contratos.
A autorização local não envolve uma consulta de permissões à Central por tool.

Para negocio, o proprio MCP executa o `BusinessMcpReceiver` e o
`AgentApplicationSender` compartilhados como biblioteca. O bearer OAuth da
Central e autenticado localmente; nao ha chamada intermediaria para
`POST /yapi/agents/execute`. O recurso, login, consentimento, refresh e os
contratos das tres ferramentas continuam os mesmos.

O receiver abre a sessao normal emitida pela Central e chama diretamente o
`getMenu` da API do aplicativo. Se houver token novo, usa esse token literalmente;
caso contrario, conserva a sessao corrente, como o front. O Command vai direto
a API de destino, que autoriza e executa. O MCP nao cria permissoes de negocio,
nao reemite tokens e nao faz consultas adicionais de autorizacao a Central.
Cache por identidade/concessao/app e ausencia de retry de Command permanecem.
O endpoint da Central fica apenas para compatibilidade de consumidores antigos;
o MCP unificado nao depende dele.

O usuário informa senha somente no formulário da Central, nunca em argumentos
MCP. OAuth conserva PKCE, CSRF, cliente/retorno cadastrados e revogação.
application:* não filtra operações no MCP. A API do aplicativo aplica suas regras.
Não há novo servidor MCP, serviço ou banco nesta organização.

## Administração global do datacenter no MCP unificado

O endereço continua sendo `https://playsis.com.br/operational/mcp`, com um único
plugin de autenticação mista. O catálogo anuncia 24 ferramentas: seis consultas
anônimas, um executor de negócio com sessão da Central e 17 ferramentas de
administração com permissão global da Central. Anunciar um método não permite executá-lo.

A permissão **`datacenter.administrar`** significa **Administrador do datacenter**.
É uma concessão global à identidade da Central, registrada em
**`yDatacenterAccess`**, criada pela DSL da Central na migration `M000005`.
Essa entidade é `Global()` e pertence ao Command interno
`ConfigurarAcessoDatacenter`: não possui TenantID, CRUD HTTP, menu ou operação
no catálogo de negócio. `yGrant`, perfis de tenant e o papel textual `Admin`
não concedem essa autoridade. O consentimento OAuth também não promove usuários.

O cliente deve estar previamente habilitado com
`AllowDatacenterAdministration: true` em `Apps.Central.AgentOAuth.Clients[]`
no arquivo privado já existente. O deploy normal da Central reconcilia esse
cadastro no OpenIddict depois das migrations; não altera concessões de usuários.
O consentimento administrativo solicita `business:discover datacenter:admin`
e descreve explicitamente o alcance sobre a instalação e seus tenants.

Para um cliente comum, os escopos são offline_access business:discover.
Para o operador do datacenter: offline_access business:discover datacenter:admin.
Não é necessário adicionar application:Presenca nem configurar cada app.
application:* e Clients.Applications ficam somente para compatibilidade do
cadastro antigo. Não concedem nem removem acessos das operações.

A Central inclui datacenter_permissions no token convencional quando a conta
possui a concessão global. No OAuth, inclui quando o acesso administrativo
foi solicitado, consentido e permitido. O MCP usa somente esses claims assinados.

O pedido de `datacenter:admin` por um cliente habilitado não exige que o usuário
seja administrador para concluir o login. O escopo consentido não é a concessão
global: sem ela, a Central emite a sessão normal sem `datacenter_permissions`.
O usuário continua usando os aplicativos, que autorizam suas próprias operações.
Se o token já tem o escopo solicitado mas não a permissão global, o executor
administrativo do MCP responde com negação definitiva (HTTP 403 nas rotas HTTP),
sem novo desafio OAuth. Falta de autenticação ou de consentimento do escopo
continua permitindo o desafio apropriado. Isso evita ciclos de login sem
conceder administração, ocultar ferramentas ou criar outro MCP.

O verificador compartilhado aceita OAuth validado com RSA, issuer, audience,
tipo at+jwt e validade; ou o JWT convencional validado pelo mesmo segredo/formato
do login, com origem e aplicativo Central. Tokens de aplicativos e o papel
Admin isolado não concedem administração. Não há SQL ou consulta de permissões
por ferramenta.

Validade: o token convencional segue o prazo atual de JwtSettings do login.
OAuth mantém cinco minutos. Revogar a concessão global impede novas emissões
da permissão administrativa; a sessão comum pode continuar sem esse claim.
Revogar a autorização OAuth bloqueia sua renovação inteira. Um token já emitido
mantém sua própria validade. Isso não desfaz tarefa ou deploy aceito.

A primeira concessão é uma ação explícita no host administrativo, para uma conta
já cadastrada. Exemplos com o container API da Central em execução:

```bash
docker exec playsis-central-central-api-1 dotnet Yeshua.Central.CQRS.Infrastructure.Api.dll --datacenter-access grant email-da-central
docker exec playsis-central-central-api-1 dotnet Yeshua.Central.CQRS.Infrastructure.Api.dll --datacenter-access inspect email-da-central
docker exec playsis-central-central-api-1 dotnet Yeshua.Central.CQRS.Infrastructure.Api.dll --datacenter-access revoke email-da-central
```

Esses modos chamam o Command/Receiver e os repositories da Central, sem abrir
HTTP ou executar SQL no receiver. A conexão de escrita é explícita e separada
da leitura. Nenhum startup, deploy ou cadastro público de conta concede poder
automaticamente por e-mail. Restaurar a base da Central preserva concessões e
revogações; recriar somente os containers não as modifica. Sem restaurar a base,
é necessário cadastrar a conta e conceder novamente por ação administrativa.

As rotas HTTP de investigação runtime e alteração de política operacional usam
a mesma verificação, evitando contornar o MCP. Fontes/DSL e descoberta continuam
anônimas. O agente já instalado conserva o listener local confiável 5729,
inclusive para HTTP interno, e não precisa do túnel remoto. Com
`McpTunnel.Enabled: false` no `providers.json` existente, o worker do túnel não
inicia e o loader não exporta suas chaves; o arquivo privado pode conservá-las
para recuperação. Login do Codex, conta Git, tarefas e workspace permanecem
independentes dessa autenticação. A permissão global não substitui as permissões
e scopes de negócio de cada aplicativo.

Recuperação fica fora dessa dependência: o operador/agente externo usa o SSH do
host para acompanhar recibos e recuperar containers quando o MCP estiver parado.
O deploy continua no helper do host mesmo durante a substituição do container
operacional. O agente que está dentro dele não pode recuperar a própria execução
enquanto estiver parado. Não distribuir a chave SSH administrativa por OAuth,
token, resposta MCP ou workspace. VPS desligado/sem rede exige o console da VPS.

## Catálogo de negócio gerado pela Engine

Todas as operações HTTP publicadas no Swagger da API entram no catálogo por
padrão: consultas, Commands, CRUD e operações anônimas. A descoberta não concede
permissões. A API de destino continua autorizando cada execução com a sessão
normal da Central/aplicativo; não foi criada uma ACL de negócio no MCP.

`ExposeToAgents()` é compatibilidade com DSLs anteriores, sem necessidade de
marcar novas operações. Para ocultar explicitamente um Command, use
`.ExcludeFromAgents()` no grupo do Command; em uma entidade, a mesma chamada
após `AddEntity` oculta seu CRUD/consultas/metadados. O contrato nativo projeta
`x-yeshua-agent-excluded: true`. Nenhuma aplicação possui exclusões iniciais.
Commands internos que não têm endpoint não ganham endpoint por causa do catálogo.

O Studio exporta `Migration/BusinessCatalog.json` e
`Migration/BusinessApiContract.Metadata.cs`, `BusinessApiContract.Exporter.cs` e
o filtro opcional de documentação `BusinessCatalogSwaggerFilter.cs` pelo modo existente
`--export-business-catalog <arquivo>`, sem SQL nem regeneração dos miolos.
A definição tipada gerada fornece identidade/descrição e o retorno real das
operações. A exportação `--export-api-contract` usa binding HTTP e metadata de
serialização .NET, sem Swagger. Read/ReadQuery descrevem página de DTOs.
O Swagger opcional consome a mesma definição; OpenAPI é formato de arquivo.

O preparador `scripts/operational/project-business-catalog.py --build-all`
compila/exporta as APIs e inclui suas operações reais, aplicando somente a marca
explícita de exclusão. Identidade duplicada, referência externa ou divergência
entre DSL e contrato nativo interrompe o build antes de migrations/troca de serviços.
O adapter real valida o pacote offline. Central e Operational embutem o mesmo
pacote, lido uma única vez no início, sem fetch de Swagger, Git ou SQL por chamada.
A entrada oficial de deploy continua sendo a mesma obtida da main.

As ferramentas permanecem `yeshua_business_applications`,
`yeshua_business_operations` e `yeshua_business_execute`. A lista de operações
aceita `query`, `operation`, `offset` e `limit` (padrão 10, máximo 50), informa
`total` e devolve `next.arguments`. Para uma ação conhecida, pesquisar o nome
antes de carregar contratos grandes. IDs anteriores continuam válidos.

Cada operação informa método HTTP, caminho, autenticação declarada, tipos de
conteúdo e seus schemas. POST/PUT/DELETE com JSON simples conservam parâmetros
planos; quando há parâmetros de rota/query/header ou formulário, o schema usa
`path`, `query`, `headers` e `body`. Arquivos multipart são objetos com `fileName`,
`base64` e `contentType` opcional, nunca caminhos locais. A sessão não pode ser
substituída por headers dos argumentos. A API de destino valida seus dados,
usuário, tenant e direitos. Serialização não suportada produz erro explícito de
transporte, sem esconder a operação nem executar uma adaptação presumida.

Respostas 201/204 são conclusões válidas; 202 continua sendo somente aceite.
Texto/XML retorna conteúdo textual e binário retorna base64, com tipo de conteúdo.
Parâmetros continuam limitados a 64 KiB; o transporte MCP aceita requisições
de até 128 KiB e a resposta de destino é limitada a 1 MiB. Arquivos nesse
executor precisam caber nesse limite; a descoberta não promete upload irrestrito.
Continuam o prazo e a ausência de repetição automática de operações. Timeout não comprova falha e nunca autoriza repetição automática.

## Lembrar login no navegador

O formulário mantém `autocomplete=username/current-password` para o gerenciador
de senhas. A opção **Manter conectado neste navegador por 90 dias** lembra a
identidade por cookie Secure, HttpOnly, SameSite=Lax e host-only. A opção é
voluntária e começa desmarcada. Não grava senha, bearer de API nem permissões.
O cookie é assinado e criptografado com chaves derivadas do mesmo provider
privado da Central, com finalidade e tipo próprios; recriar o container não
invalida a sessão se as chaves forem preservadas. Trocar a raiz invalida cookies
antigos. A duração é absoluta, sem renovação por visita.

A cada novo consentimento a Central resolve a conta e seus acessos atuais pelo
mesmo leitor convencional. A tela identifica a conta e exige **Autorizar este
agente**; não há consentimento silencioso. **Trocar de conta** remove o cookie.
`prompt=login` força os campos de login, e conta indisponível é recusada.
O cookie só é lido na autorização: não serve como autenticação das APIs ou MCP.

Refresh OAuth continua independente, rotativo e limitado a sete dias. A sessão
lembrada facilita uma autorização posterior, sem alterar o bearer ou o acesso
já concedido ao agente. Cada navegador/webview tem seu próprio armazenamento;
a experiência de preenchimento automático no celular depende do cliente e
precisa de teste no aparelho. Senhas nunca são pedidas na conversa com a IA.

## Retorno ao ChatGPT e acesso misto — 2026-12-02

O ensaio real abriu o consentimento da Central pelo plugin `Yeshua OAuth publico`,
configurado com cliente definido pelo usuario `yeshua-chatgpt`, metodo de token
`none`, sem segredo. O plugin privado anterior permaneceu instalado; seu cadastro
ainda indicava autorizacao compativel/usada `Nenhuma`. Atualizar ferramentas nao
alterou esse cadastro. A descoberta OAuth em memoria do tunnel-client tambem foi
renovada porque guardava a metadata anterior aos ajustes de scopes/metodos.

Apos consentimento humano, a Central registrou o aceite e devolveu HTTP 302, mas
o Chrome bloqueou a navegacao com `form-action 'self'`. A correcao inclui na CSP
somente o callback que coincide exatamente com um redirect registrado para o
cliente validado pelo OpenIddict, tanto no GET do formulario quanto no POST de
consentimento/recusa. Os demais endpoints mantem `form-action 'self'`. Scripts,
frames, cache e referrer continuam bloqueados. `style-src 'self'` permite reutilizar
`/spa/styles/yeshua-ui.css`; nao ha CSS inline, scripts ou dependencia externa.

O MCP continua unico na implementacao, com duas entradas de exposicao. As seis
consultas da entrada publica anunciam explicitamente `securitySchemes: noauth`;
`yeshua_business_execute` anuncia OAuth e exige a identidade delegada da Central.
O cadastro do plugin precisa comportar esse acesso misto. No tunel, as 17
ferramentas administrativas adicionais continuam restritas ao transporte privado;
um token OAuth de usuario nao concede acesso a elas na entrada publica. A escolha
de plugin/entrada e diferente do login exigido por uma operacao.

O aceite observado antes da correcao nao comprova troca de codigo nem execucao:
o teste real precisa continuar apos a publicacao e com uma nova abertura do
formulario, para receber a politica corrigida. Nao reenviar o formulario antigo.

Validacao local deste ajuste: 117 testes Central/OAuth aprovados (dois de Nginx
pulados) e 14 testes de compatibilidade MCP aprovados (um de Nginx pulado). A
regressao cobre CSP no formulario e no retorno de aceite/recusa, rejeicao de
callback nao cadastrado, CSS da mesma origem e metadata anonima das seis tools.

## Estado da preparacao em 2026-12-01

Os PRs #75, #80, #81 e #84 estao integrados. O operador autorizou avancar com a
publicacao e preparacao do servidor; as restricoes de publicacao descritas abaixo
pertencem aos ensaios anteriores, nao sao o estado desta continuidade.

- Recurso configurado: `https://playsis.com.br/operational/mcp`; emissor
  `https://playsis.com.br/`. Descoberta publica e privada usa o mesmo catalogo.
- Cliente publico pre-registrado: `yeshua-chatgpt`, aplicativo `Presenca`, PKCE
  S256, sem client secret. Callback estavel suportado pelo protocolo com `iss`:
  `https://chatgpt.com/connector_platform_oauth_redirect`. Conferir essa mesma
  URI no produto ao vincular a conexao; nao adicionar callbacks por suposicao.
- O perfil real foi colocado no `Apps.Central.AgentOAuth` do arquivo privado
  existente, com RSA propria e proxy Nginx explicitamente conhecido. A copia local
  foi sincronizada sem substituir outras configuracoes nem as permissoes do arquivo.
- As quatro tabelas oficiais de protocolo foram criadas no banco existente
  `YESHUA_CENTRAL`, e o cliente foi registrado pela entrada explicita
  `--agent-oauth-register-clients`. Nao houve concessao editorial, login humano,
  consulta de registros editoriais ou publicacao de conteudo.
- Para aplicar o DDL por `sqlcmd`, usar `-I` (QUOTED_IDENTIFIER ON), alem de `-b`.
  Os indices filtrados exigem essa opcao; sem ela a transacao foi revertida e
  nenhuma tabela permaneceu. A aplicacao com a opcao foi conferida: quatro tabelas.
- A descoberta OAuth anuncia `none` para cliente publico nos endpoints de token
  e revogacao e nao anuncia `openid`, que o receiver nao aceita. Mantem somente
  os scopes de negocio/renovacao configurados, sem introduzir OIDC/UserInfo.
- Regressao do protocolo apos esse ajuste: 115 testes aprovados, dois de Nginx
  local pulados. No VPS, o catalogo instalado foi lido por MCP: 7 ferramentas
  publicas e 24 privadas, dois contratos Presenca, sem execucao anonima.

O usuario optou por fazer o login no ChatGPT depois. Consentimento, troca de
codigo feita pelo produto e execucao real como usuario seguem pendentes. Nao
confundir a prontidao do servidor ou os ensaios com SDK com essa homologacao.

## Registro histórico dos ensaios anteriores

As seções restantes registram decisões e validações anteriores à revisão de
sessão de 02/12/2026. Referências ao preparo antecipado, escopos por app e
verificações no MCP foram substituídas pelo fluxo vigente descrito no início.
Não usar esse histórico como instrução de configuração atual.


Continuidade da [issue #76](https://github.com/playsistemasinteligentes/YeshuaCreator/issues/76)
na branch `codex/task-85374af22c2449068d7c25b90bb3122e` e na
[PR #75 existente](https://github.com/playsistemasinteligentes/YeshuaCreator/pull/75),
verificada aberta em rascunho. Base desta continuidade:
`07268d103cf9ce9681a08ca7a466c9058a632390`.

Complemento aprovado da #76: permissões e delegação são resolvidas somente na
emissão/renovação. A primeira operação também não consulta banco, Central,
cache remoto ou introspecção para autorizar. Continuidade atual: [prefixos e diagnóstico do loader](evidencias/issue-76-prefix-loader/VALIDATION.md).
O catálogo já preserva a base confiável `/apps/<alias>/` em sessão/execução,
sem alterar o Presença ou consultar autorização por requisição.

Revisão com Nginx real isolado, correções e regressões em
[evidências de gateway](evidencias/issue-76-gateway/VALIDATION.md); roteiro real
pendente de aprovação em [Presença](PRESENCA_AGENT_OAUTH_VALIDATION_PLAN.md).
Prova instrumentada e custos em
[evidências zero I/O](evidencias/issue-76-zero-io/VALIDATION.md).

Implementação funcional local de authorization code/PKCE, consentimento,
persistência, refresh e revogação. Desativada por padrão. Nenhum schema, cliente,
chave ou configuração real foi aplicado; não houve merge/deploy. A homologação
externa permanece pendente de ambiente específico. [Evidências](evidencias/issue-76/VALIDATION.md).

Revisão operacional de 2026-12-01: [estado público, correção da ativação da rota,
testes e limites de produção](evidencias/oauth-production-review-20261201/VALIDATION.md).
O deploy passa a reconciliar a rota pelo mesmo perfil privado; aplicação em
produção e consentimento com cliente autorizado continuam sem comprovação.

## Permissões existentes confirmadas antes da alteração

| Caminho | Comportamento observado e preservado |
| --- | --- |
| `LoginHandler` custom da Central | Consulta `IyUserReadRepository.FirstByEmail`, valida a senha pela regra convencional existente e obtém o tenant do próprio registro. OAuth chama o mesmo handler, sem usuário artificial. |
| `CentralLoginSessionReader` | Extração da resolução já usada pelo login: tenant, `yTenantApplication` vigente, catálogo Central, módulos vazios e `IFinanceiroRepository.ReadRights`. Login convencional e renovação OAuth usam o mesmo código/repositories. Registros excluídos não entram no snapshot. |
| `Program.cs` das APIs / `StaticUsageRights` | Policies existentes verificam origem/aplicativo do token e período de uso; `ApplicationEntry` verifica catálogo antes de abrir sessão. As regras específicas permanecem nos Commands/repositories de cada app. |
| `getMenu` gerado | Catálogo habilita módulos não ADM; troca de sessão existente mapeia identidade Central para identidade local do app. Não é substituído por cópia de usuário. |
| `UseCaseCommand.Scopes`, `yPerfil`, `yPerfilGrant`, `yUserGrant`, `CentralAuthorizationSchema` | Definições/metadata e CRUD existem, mas não há resolução geral efetiva desses perfis por operação no login/policy inspecionados. Não foi criado um resolvedor novo sobre essas tabelas. |

O scope OAuth `application:Nome` é **restrição de protocolo** sobre o catálogo já
resolvido, não permissão de negócio adicional. A emissão/renovação exige que esse
aplicativo ainda pertença ao catálogo do titular. Direitos de uso mantêm os
contratos/claims atuais. A API destino continua decidindo a operação por suas
policies e regras de domínio; OAuth não implementa uma segunda matriz de grants,
não concatena perfis e não interpreta Admin como autoridade delegável.

O comportamento atual do login, inclusive sua validação de senha, não foi
modernizado nesta tarefa. Ela não é uma revisão geral de autenticação/perfis.

## Decisão de infraestrutura OAuth

Adotado OpenIddict 7.9.0 para validar protocolo, PKCE, códigos, refresh, redirects,
assinaturas, discovery e revogação. Seus stores oficiais EF Core persistem
**somente quatro tabelas de protocolo no mesmo banco da Central**:
`OpenIddictApplications`, `OpenIddictAuthorizations`, `OpenIddictScopes`,
`OpenIddictTokens`. Não há ASP.NET Identity nem cópia de usuários, tenants,
perfis/grants ou direitos de uso. Esse store específico do protocolo evita um
emissor criptográfico caseiro e mantém os repositories atuais para negócio.
Não há SQL em receiver nem outro serviço/container.

O DDL aditivo está em [001-openiddict.sql](../../infra/Central/AgentOAuth/001-openiddict.sql),
gerado pelo modelo oficial para SQL Server, sem conexão a banco. Não foi aplicado.
O contexto não executa migrations/`EnsureCreated` no host normal. `EnsureCreated`
é usado exclusivamente nas bases SQLite sintéticas dos testes. Novas versões do
protocolo exigem uma migration revisada; não recriar tabelas existentes.

## Fluxo implementado

1. Cliente público é pré-registrado, com ID, nome, redirects HTTPS exatos e apps
   permitidos. Não há DCR/CIMD, client credentials, password grant ou implicit.
2. Descoberta RFC 9728 informa o issuer; discovery RFC 8414/OIDC e JWKS públicos
   são produzidos pelo OpenIddict. Issuer e resource são fixos, independentes de
   Host/forwarded headers. Resource é `https://<Central>/business/mcp`.
3. `/oauth/authorize` exige `response_type=code`, `resource`, PKCE S256 e redirect
   registrado. Tela identifica cliente, redirect e scopes; login é validado pelo
   handler convencional e o titular escolhe Autorizar ou Negar. CSRF, no-store,
   CSP e proteção contra iframe são aplicados. Credenciais não vão no redirect.
4. Concessão permanente guarda titular, tenant, cliente, scopes e
   `kind=external_agent` nos artefatos oficiais. O código é curto (2 minutos),
   vinculado ao fluxo e de uso único. Negar/CSRF inválido não autentica nem concede.
5. `/oauth/token` exige resource exato no code exchange e refresh. A biblioteca
   valida verifier, cliente, redirect e replay. Antes de emitir, o receiver resolve
   novamente o titular/tenant e o catálogo pelo mesmo código do login. Nesse
   caminho também prepara as identidades/credenciais dos destinos aprovados no
   catálogo confiável. Nenhuma preparação fica para a primeira chamada de negócio.
6. Access token RSA assinado, `typ=at+jwt`, audience MCP única, validade de
   5 minutos e clock skew zero no recurso. Identifica `sub`/`owner_sub`, `tenantId`,
   `client_id`, `delegation_id`, `delegation_kind=external_agent`, scopes e snapshot
   restrito de catálogo/direitos. O claim `application_credentials` carrega o
   snapshot de destinos já preparado, protegido por JWE assinado/criptografado
   com chaves locais de propósito próprio derivadas da raiz JWT existente.
   O cliente não recebe credenciais internas, nome/e-mail ou dados cadastrais em
   claro. O JWT MCP é assinado, autocontido e validado com chave local.
7. Refresh rotativo, criptografado, prazo absoluto de 7 dias e tolerância de
   reutilização zero. Não há sliding expiration. Replay é recusado. Artefatos
   de código armazenam payload protegido; os testes confirmam ausência de senha,
   e-mail e token de refresh do cliente em claro no store.
8. O cliente MCP oficial conecta ao transporte de negócio existente usando o
   token emitido. Não existe bypass para tokens convencionais/administrativos
   nesse recurso. O MCP operacional permanece inalterado.

RSA privada fica em `Apps.Central.AgentOAuth.SigningPrivateKeyPem` no **mesmo**
`credentials.json`. A chave de criptografia do protocolo deriva por HMAC com
propósito próprio da raiz JWT privada atual. Não são gerados certificados de
desenvolvimento nem chaves persistentes durante startup. Guardar/restaurar ambos
os materiais com o arquivo privado é necessário para sobreviver a reinícios.
JWKS expõe somente material RSA público. Os testes usam material sintético.

Os dados internos necessários à troca de sessão ficam no ticket criptografado,
não no access token público. O resolvedor de emissão/renovação já possui o snapshot convencional do titular;
ele prepara as sessões de aplicativo antes de emitir o access token.

## Delegação à API e custo por operação

O caminho anterior fazia uma leitura de identidade e uma troca de sessão na
primeira operação, com cache nas demais. Isso era incompatível com a ordem
aprovada, pois cache vazio/reinício ainda causava I/O de autorização.

`AgentApplicationPreparation` agora roda exclusivamente no code exchange e no
refresh, depois da resolução das permissões atuais e da verificação da concessão.
Reutiliza `getMenu` para mapear identidade Central/local, valida a resposta e
prepara uma credencial assinada por destino, sem fallback Admin. Para a própria
Central, a identidade já é a do titular. Titular/tenant/cliente/concessão seguem
na credencial e na auditoria. O mesmo catálogo confiável fornece app/origem e base de transporte;
não há outra configuração de rotas ou URL fornecida pelo cliente.

As credenciais preparadas ficam em `application_credentials`, parte protegida
do JWT MCP. A proteção usa IdentityModel/JWE padrão, assinatura e criptografia
com propósitos distintos, vinculada a titular, tenant, cliente, concessão,
issuer, audience e validade. O cliente externo não consegue extrair um bearer
de aplicativo desse JWT. O material é autocontido, não uma chave para um cache
ou uma referência que precise ser consultada no banco.

`AgentApplicationSender` possui apenas o cliente HTTP de **entrega de negócio**
e o componente de criptografia local. Não depende de leitor de identidade,
manager de concessão, repository, cache ou serviço de sessão. Valida os claims,
abre a parte protegida localmente, seleciona a credencial já preparada para
app/origem e envia o Command. Ausência, expiração, adulteração ou divergência
nega localmente; não consulta outro serviço nem renova silenciosamente.

O perfil AgentOAuth registra `DelegatedAccess` local sem repository e não
registra o esquema antigo com `Authority`/descoberta remota de chaves. O bearer
do recurso usa issuer/audience/validade/tipo e RSA configurados localmente.
O leitor de grants por requisição foi retirado da composição desse perfil.
O caminho antigo do módulo isolado permanece apenas para compatibilidade e
não é registrado nem escolhido pelo host OAuth desta tarefa.

Há **zero I/O adicional de autorização/delegação**, inclusive na primeira
requisição após emissão/renovação e após reconstruir o componente local. O envio
do Command, I/O normal do domínio e auditoria existentes não são removidos nem
contabilizados como consulta extra de autorização. A API destino continua
validando sua credencial e aplicando policies, período de uso e regras de negócio.

A audience de destino é emitida explicitamente, mas as APIs legadas continuam
com sua validação convencional atual (`ValidateAudience=false` e clock skew
legado). Este complemento não corrige globalmente esse contrato. O token MCP
usa chave/audience próprias; não é repassado nem aceito como credencial convencional.

A emissão depende de os destinos necessários aceitarem a sessão existente.
Falha/negação nessa fase impede emissão, em vez de delegar a resolução à primeira
operação. Toda renovação prepara um snapshot novo, sem reaproveitar a identidade
local ou a autorização do snapshot anterior. Credenciais internas expiram no
máximo junto com a janela preparada de cinco minutos; o prazo do access token
é limitado ao tempo restante dessa preparação.

A parte protegida tem limite de 12 KiB e até oito destinos distintos. Excesso
é negado; o cliente deve pedir um conjunto menor de aplicativos. O JWT cresce:
o ensaio isolado confirma uma linha de bearer sintético assinado maior que 20 KiB
com `large_client_header_buffers 4 32k` nos templates, e nega acima do limite.
A API conserva seu limite total de 32 KiB. Revalidar o tamanho concreto dos tokens
e demais headers na homologação antes de ativar; não há
fallback para lookup externo quando o token não cabe. O catálogo real continua
fechado. `TrustedBusinessCatalog.Source.BaseAddress` aceita HTTPS raiz ou a base canônica
`https://<gateway>/apps/<alias>/`, com barra final, sem `/yapi` duplicado. As rotas
OpenAPI `/yapi/...` são anexadas como relativas a essa base; `getMenu` usa a mesma
base durante emissão/refresh. Não há outro cadastro de rotas. O JWE vincula
`BasePath` à credencial do app/origem; o sender exige correspondência local com
`BasePath + "yapi/"` antes de entregar. Tentativas de raiz, irmão ou prefixo parcial
não usam a credencial nem causam lookup/fallback. Query/fragment/userinfo,
HTTP, encoding/traversal, barras duplicadas e bases não canônicas são recusados.
Tokens antigos sem BasePath continuam limitados à raiz (`/`). O ensaio sintético
prefixado está aprovado; nenhuma origem/operação real do Presença foi cadastrada.

## Revogação mínima e janela residual

- O titular usa sua sessão **convencional Central** para `GET /yapi/agents/grants`
  e `POST /yapi/agents/revoke`, corpo `{"authorizationId":"<id>"}`. No gateway
  atual, usar `/apps/central/yapi/agents/...` para atingir a Central.
- Titular/tenant vêm da sessão; não há esses campos no comando. Outro usuário ou
  tenant recebe 404. Revogar novamente a própria concessão é idempotente.
- Revoga a autorização no store oficial. A renovação/code exchange seguinte é
  recusada, inclusive em outros processos, pois o cache de entidades do protocolo
  está desabilitado. `/oauth/revoke` oferece também revogação padrão de token
  vinculada ao cliente.
- Access tokens já emitidos permanecem válidos **até expirar, no máximo 5 minutos**
  no MCP. Essa é a revogação mínima escolhida: nenhuma consulta SQL extra de
  concessão por operação. O snapshot/credencial interna não permite prolongar
  uso pelo MCP além dessa validade. A API destino ainda pode negar por suas regras.
- O cliente deve apagar credenciais locais ao desconectar. Revogar renovação não
  desfaz operações aceitas nem significa cancelar saga em andamento.

## Preparação e ativação separadas

Perfil de exemplo, sem valores secretos reais:

```json
{
  "Enabled": false,
  "Issuer": "https://central.example/",
  "Resource": "https://central.example/business/mcp",
  "SigningPrivateKeyPem": "<RSA privada PKCS8 de pelo menos 2048 bits>",
  "KnownProxies": ["192.0.2.10"],
  "Clients": [{
    "ClientId": "agente-pre-registrado",
    "DisplayName": "Agente autorizado",
    "RedirectUris": ["https://cliente.example/callback"],
    "Applications": ["Central"]
  }]
}
```

Esse objeto pertence a `Apps.Central.AgentOAuth` no loader privado existente.
O exportador/Compose preserva o JSON em `AgentOAuth__ProfileJson`; não criar outro
arquivo de configuração ou segredo. `Enabled` aceita somente booleano. O perfil
padrão é falso. RSA é obrigatória para habilitar; não copiar a chave dos testes.

Preparação em ambiente autorizado, depois de revisar perfil/backup:

1. Aplicar uma única vez o DDL aditivo na Central existente, pelo processo de
   migration revisado do ambiente. Não usar `EnsureCreated` sobre o banco real.
2. Com o mesmo perfil privado carregado pelo mecanismo existente, a entrada
   explícita da API `--agent-oauth-register-clients` cadastra/atualiza apenas os
   clientes configurados; não executa no startup normal. `--agent-oauth-schema`
   somente exporta DDL e não abre conexão ao banco. Nenhuma dessas ações foi
   executada com credenciais reais nesta tarefa.
3. Habilitar HTTPS. No Docker gerenciado, `load-deploy-env.sh` prepara a rede
   externa existente `yeshua-net`, deriva o endereco IPv4 reservado do Nginx e
   exporta `YESHUA_GATEWAY_IPV4`. O Compose fixa esse endereco no gateway e o
   loader coloca somente ele em `KnownProxies` do perfil entregue aos servicos.
   Nao copiar o IP dinamico observado por `docker inspect` para o arquivo privado.
   A reserva e deterministica dentro da sub-rede real, exclui gateway/auxiliares
   e falha se outro container ocupar esse endereco; nao recria a rede existente.
   Assim, deploy, restart e recriacao do Nginx preservam a identidade confiavel;
   num servidor novo, a configuracao acompanha a sub-rede criada naquele host.
   Fora desse Docker gerenciado, configurar os IPs exatos em `KnownProxies`.
   Só `X-Forwarded-Proto`, de proxies explicitamente conhecidos, é
   processado. Defaults implícitos de rede/loopback são removidos; com lista vazia,
   processamento forwarded fica desligado. Não confiar em qualquer origem nem
   desabilitar HTTPS. A derivacao ocorre somente na preparacao da infraestrutura:
   nao adiciona DNS, SQL, rede ou verificacao de permissoes por chamada do MCP.
   O `credentials.json`, suas chaves e o protocolo OAuth permanecem os mesmos.
4. O deploy oficial reconcilia `15-agent-oauth.conf` a partir do template
   `15-agent-oauth.conf.disabled`, somente quando `Enabled` for booleano `true`
   no perfil exportado pelo loader existente. Exige a configuração HTTPS
   previamente validada por `prepare_https_config`; perfil inválido ou template
   ausente encerra antes de alterar essa rota. Perfil ausente/desativado remove
   somente a rota OAuth ativa. Não ativar por cópia manual como estado permanente.
   Ao final, `health-oauth` exige discovery publico HTTPS com issuer/endpoints
   corretos e PKCE S256. A rejeicao HTTP 400 por esquema incorreto faz o deploy
   falhar, em vez de confirmar sucesso apenas pela saude dos containers.
   Ela inclui somente os endpoints OAuth/discovery e o recurso de negócio;
   não altera `/operational/mcp`. A reconciliação está implementada/testada
   localmente, sem ativação/reload em produção nesta revisão.
   A suíte opt-in validou `nginx -t`, TLS e proxy de verdade com Nginx extraído
   em `/tmp`, sem instalação global ou reload. Docker/Compose e configuração
   efetiva do servidor continuam sem validação neste executor.
5. Homologar com conta/tenant de teste existentes e cliente pré-registrado:
   discovery -> negar/autorizar -> code/PKCE -> MCP -> renovar -> revogar ->
   renovação negada, além das negativas e compatibilidade do login convencional.
   Uma operação real exige autorização adicional e catálogo explícito revisado.

O antiforgery do formulário usa chave efêmera: após reinício, recarregar a tela.
A implantação atual tem um host Central; múltiplas réplicas exigiriam keyring CSRF
compartilhado/protegido ou afinidade, antes da ativação. Isso não afeta a
persistência dos tokens/concessões, que usa as chaves estáveis do perfil.

Clientes guardam access/refresh tokens no keychain/cofre do sistema ou sessão
servidora protegida, validam issuer/state e usam PKCE. Nunca colar senha, código,
verifier ou token em conversa, URL de negócio, Git ou logs. Refresh não é requisito
de recurso e `offline_access` não é anunciado no desafio MCP.

## Limites desta entrega

Diretriz posterior do operador: não criar SQL Server separado de homologação;
sua ausência não bloqueia a conclusão local. A homologação futura será na base
de produção destinada a testes, após confirmar identificação exata, tenant e
escopo **antes de qualquer acesso real**. Esta ordem não autoriza acesso, DDL,
deploy, merge ou operações reais. [Roteiro vigente](PRESENCA_AGENT_OAUTH_VALIDATION_PLAN.md).

Sem SQL Server/homologação externa configurados, sem operação real, sem merge ou
deploy. Há testes reais do protocolo e store SQLite, DDL SQL Server gerado e
testes dos repositories convencionais com fixtures. A regressão ampla original do loader privado teve 26 erros ambientais. A
continuidade isola as fixtures e aprova unidade em filesystem virtual explícito,
Compose parser e negativas físicas, sem alterar o loader. Integração positiva com
permissões reais e testes Windows ainda exigem runners adequados; não confundir
aprovação virtual com homologação física. [Diagnóstico individual](evidencias/issue-76-prefix-loader/LOADER_DIAGNOSIS.md).
A [delegação entre usuários humanos (#77)](tarefas/DELEGACAO_HUMANA_77.md) permanece
somente planejada e não bloqueia este fluxo.
