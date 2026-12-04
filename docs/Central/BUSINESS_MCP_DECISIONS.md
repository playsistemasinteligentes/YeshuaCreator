# Decisões do MCP de negócio e OAuth

Atualizacao de 04/12/2026: o executor de negocio roda dentro do MCP operacional,
reutilizando o receiver/sender existentes como biblioteca. A chamada HTTP a
Central /yapi/agents/execute saiu do caminho unificado. A Central continua no
login/emissao/refresh; a preparacao getMenu e a execucao vao diretamente para
a API do aplicativo, que decide acesso. Token do app e usado literalmente.
Os contratos, catalogo unico, perfis privados e permissoes administrativas
permanecem. Esta decisao substitui as notas historicas sobre despacho pela
API Central. Nao foi ampliada a coleta de logs.

O executor preserva `httpStatus` e devolve em `data` o corpo recebido da API,
inclusive em 202 e erros 4xx/5xx. JSON conserva campos, listas e mensagens;
texto/XML usam o envelope existente `contentType`/`text`, binario usa `base64`.
Erros ou aceites com JSON malformado conservam o texto recebido. O limite
existente de 1 MiB e a validacao das respostas de sucesso permanecem.
O retorno da API nao provoca retry, reautenticacao automatica nem coleta
adicional de logs. 202 continua sendo aceite, nao conclusao.

DELETE CRUD gerado confirma com o mesmo envelope `State`: HTTP 200,
`statusCode: 200`, `message: "OK"`, `messageList: []` e `data: null`.
O receiver nao devolve a entidade parcial construida com os parametros de
exclusao e nao acrescenta consulta ao banco. O contrato nativo existente ja
aceita esse null; o MCP continua validando respostas pelo mesmo contrato.
Insert/Update e respostas de erro preservam o comportamento existente.
O CRUD do Front usa o status HTTP e o ID da tela; a exclusao no estudio do
Memorias aceita o envelope e recarrega a lista, sem consumir a entidade.

## Contratos nativos da Engine — 03/12/2026

A Engine gera uma definição tipada por operação e o exportador nativo
`--export-api-contract`. O catálogo MCP deixou de consumir a exportação Swagger.
OpenAPI continua sendo o formato estático do pacote, compatível com o adaptador
existente. A exportação usa os tipos da DSL e o binding HTTP/serialização .NET
dos endpoints manuais, somente no build, sem SQL, listener ou Swagger provider.
O Swagger opcional lê a mesma definição tipada para documentar as respostas.

Read e ReadQuery descrevem `State<DataPagination<DTO>>`, conforme o receiver e
o JSON já consumido pela interface. Rotas, payloads, autenticação e regras dos
aplicativos mantêm seu comportamento. Tipos com converter JSON customizado não
representável falham explicitamente na exportação, sem ocultar a operação.
Esta decisão substitui a dependência de geração Swagger descrita no histórico.

Revisão subsequente: [ensaio TLS/Nginx isolado](evidencias/issue-76-gateway/VALIDATION.md)
e [roteiro proposto com Presença](PRESENCA_AGENT_OAUTH_VALIDATION_PLAN.md).
Catálogo real permanece fechado. A [continuidade prefixo/loader](evidencias/issue-76-prefix-loader/VALIDATION.md)
corrigiu o contrato para aceitar a base canônica `/apps/<alias>/` e vinculá-la no
JWE, preservando zero I/O por requisição. Configuração/aceite reais continuam pendentes.

Complemento aprovado #76: a resolução de sessão/permissões sob demanda foi
retirada. Emissão/renovação prepara o snapshot autocontido; requisições usam
somente validação/criptografia local, sem I/O adicional de autorização.
[Provas e custo](evidencias/issue-76-zero-io/VALIDATION.md).

Continuidade da issue #76: [decisão e implementação OAuth atuais](AGENT_OAUTH.md).
A decisão 4 e os impedimentos de protocolo abaixo registram a etapa inicial e
foram superados pelo OpenIddict com persistência apenas de protocolo no banco
Central existente. O catálogo real de operações continua fechado. A #77 permanece
somente planejada; não foi implementada delegação entre usuários humanos.

2026-11-27, base `eb20c50ad50be21b2bc6d36825df2953f98fa616`, branch preparada
`codex/task-85374af22c2449068d7c25b90bb3122e`.

1. **OpenAPI é a fonte dos schemas.** A Engine continua produzindo endpoints e
   tipos; acrescenta nome estável app/grupo/subgrupo/Command, descrição e resposta
   tipada 200. O adapter converte formato, não gera DTOs nem outro catálogo DSL.
   Snapshots reais ainda precisam ser regenerados/validados; nenhum app foi
   regenerado em massa nesta tarefa. Código Custon permanece preservado.
2. **Visibilidade HTTP não significa exposição a agentes.** Grants existentes da
   Central são a fonte de autorização; a relação com operações delegáveis ainda
   não existe de forma suficiente. A composição exige adaptadores de repository,
   auditoria e envio delegado. Não registrar adapters permissivos/in-memory em
   produção. Sem eles o mapeamento do módulo falha antes de expor rota.
3. **MCP administrativo continua isolado.** Reutilizar SDK oficial e transporte
   adotado, sem registry comum, credencial operacional, nova porta/container ou
   túnel público para negócio. O módulo opt-in pertence à API Central existente.
4. **Resource server não é authorization server.** Implementar validação dedicada
   e RFC 9728 primeiro. Não ativar JWT legado para agentes nem construir um
   emissor OAuth parcial. Authorization code/PKCE, consentimento e stores são
   impedimentos de integração documentados, não funcionalidades concluídas.
5. **Delegação humana não é identidade de máquina.** Aceitar apenas tipo delegado
   com usuário, tenant, client e consentimento coincidentes. Autonomia exige
   contrato próprio. Scope é interseção com consentimento e permissão atual.
6. **A API destino mantém a autoridade.** O token recebido no MCP não cruza a
   fronteira. A integração sintética valida uma segunda assinatura/audience e
   permissões; não comprova integração das APIs legadas. Não usar `getMenu` como
   troca implícita de credencial nem ampliar permissões por conveniência.
7. **Execução tem resultado incerto.** Intenção e resultado auditados na borda,
   sem payload; timeout não prova falha e não gera retry. 202 não prova conclusão.
   Acompanhamento de saga usa futuramente projeção/Command já existentes, não
   um runner paralelo. Persistência/retomada de auditoria ainda exige adapter.

Os descritores separados contêm critérios e impedimentos:
[MCP central](tarefas/MCP_CENTRAL_NEGOCIO.md) e
[OAuth externo](tarefas/OAUTH_AGENTES_EXTERNOS.md). A entrega global permanece
incompleta enquanto esses critérios de integração estiverem pendentes.

## Sessão convencional — decisão de 02/12/2026

O fluxo vigente está em AGENT_OAUTH.md: MCP transporta, Central abre a sessão
normal e a API de cada app decide acessos. Isso substitui os filtros por scopes
de app e a emissão antecipada de tokens documentados no histórico. Não há novo
provedor, banco de sessões nem mudança em SSH.

A equivalência é com o login atual: CentralLoginSessionReader ainda retorna
modulos=[] e o emissor convencional usa o papel Admin. Esses comportamentos
anteriores não são ampliados nem corrigidos nesta alteração. Sua evolução deve
ocorrer no login/API compartilhados, com o mesmo efeito em navegador e agente.

## Organização local do MCP aprovada em 02/12/2026

O MCP permanece único. Ferramentas públicas e protegidas compartilham catálogo.
A implementação local chama o verificador de token/permissão compartilhado e
executa diretamente. A ponte HTTP genérica para o próprio processo foi removida.
Para negócio, a sessão oficial e a decisão das APIs dos aplicativos permanecem.
getMenu continua podendo emitir token de aplicativo, utilizado integralmente.
A permissão global é emitida pela Central no login normal e no OAuth consentido.
Essa decisão substitui a intermediação da revisão anterior.


## Catálogo por inclusão padrão e login lembrado — 03/12/2026

A revisão vigente em AGENT_OAUTH.md substitui o opt-in histórico: todas as
operações HTTP exportadas pelo Swagger entram no catálogo único, salvo
ExcludeFromAgents() explícito. Não há exclusões nos aplicativos atuais.
A Engine mantém os IDs anteriores e descreve os demais contratos sem criar
endpoints novos. CRUD/consultas/anônimos permanecem visíveis e a API de destino
continua decidindo acessos. O preparador oficial validou 2.693 contratos de
seis aplicativos, com descoberta paginada e busca; isso não equivale a executar
2.693 operações reais de negócio.

A autorização OAuth pode lembrar a identidade no navegador por 90 dias,
mediante opção explícita. O cookie é criptografado, Secure/HttpOnly e não contém
senha, bearer de API nem snapshot de permissões. A cada novo consentimento a
Central resolve a conta e seus acessos atuais; a aprovação continua obrigatória.
Trocar de conta, prompt=login, expiração e conta indisponível não reaproveitam o
login. Chaves vêm do mesmo provider privado e suportam recriação do container.
Não houve alteração de SSH, banco ou credenciais, merge ou deploy nesta revisão.
