# Unificacao MCP e OAuth — issue #79

Atualizacao de 04/12/2026: o executor de negocio roda dentro do MCP operacional,
reutilizando o receiver/sender existentes como biblioteca. A chamada HTTP a
Central /yapi/agents/execute saiu do caminho unificado. A Central continua no
login/emissao/refresh; a preparacao getMenu e a execucao vao diretamente para
a API do aplicativo, que decide acesso. Token do app e usado literalmente.
Os contratos, catalogo unico, perfis privados e permissoes administrativas
permanecem. Esta decisao substitui as notas historicas sobre despacho pela
API Central. Nao foi ampliada a coleta de logs.

Atualizacao de 03/12/2026: o produtor atual do catalogo e o contrato nativo gerado
pela Engine, exportado com `--export-api-contract`. O preparador nao usa mais
`--export-openapi` nem ISwaggerProvider. A definicao tipada e compartilhada com
a documentacao opcional Swagger; OpenAPI permanece somente formato de arquivo.
Read/ReadQuery declaram a pagina de DTOs que ja retornavam. Os trechos abaixo
sobre a antiga exportacao Swagger sao historicos e foram substituidos.

Atualizacao de homologacao em 2026-12-01. A implementacao unificada ja esta na
main (PR #81); esta continuidade completa a alimentacao do catalogo e a preparacao
das duas entradas. Nao equivale a login/consentimento real nem ativa OAuth por si.
Os registros abaixo sobre PR #80 descrevem a etapa anterior, ja integrada.

## Contrato

O mesmo `/mcp`, registry e SDK operacional anuncia as quatro ferramentas publicas
anteriores e mais tres:

| Ferramenta | Entrada | Acesso |
| --- | --- | --- |
| `yeshua_business_applications` | `{}` | Anonimo; IDs com alguma operacao explicitamente publica |
| `yeshua_business_operations` | `application` | Anonimo; contratos OpenAPI explicitamente publicos |
| `yeshua_business_execute` | `application`, `operation`, `parameters` | OAuth Central e autorizacao de negocio |

`BusinessExposure.PublicMetadata` tem default `false`. Somente uma projecao
versionada/revisada do OpenAPI e dos grants pode marcar exposicoes publicas. Nao ha
fetch de Swagger por chamada, URL do cliente, inferencia pelo menu ou liberacao de
todo endpoint HTTP. Metadados nao incluem destino, grants, contas ou configuracao.
O catalogo compartilhado PublishedBusinessCatalog le somente os JSON embutidos de
Custon/BusinessMcp/Catalog no Infrastructure.Shared da Central, uma vez no startup.
A primeira projecao revisada publica Presenca e as consultas ConsultarIdentidades
e ConsultarRedacao, com grant presenca.editorial e scope application:Presenca.
Outros aplicativos indexados nao entram automaticamente no executor. Descoberta
nao concede direito de executar nem afirma que todos os aplicativos foram expostos.

Os contratos sao extraidos do Swagger real pelo modo offline --export-openapi da
API e recortados por scripts/operational/project-business-catalog.py conforme o
manifest revisado. Nao se escrevem schemas de DTO manualmente. A Engine gera ID,
saida tipada e filtro que preserva a descricao DSL e a autorizacao do endpoint;
o filtro nunca declara autenticacao para endpoint anonimo. Regeneracao foi feita
em diretorio de trabalho descartavel e somente EndPoints.cs do Presenca foi
incorporado; Custon permanece preservado.

Execucao exige o scheme `CentralAgentOAuth`, validacao local de assinatura, tipo
`at+jwt`, issuer, audiencia e validade, alem de identidade de agente externo,
escopos, catalogo e tenant. Token legado/Admin, `HttpContext.User`, headers de proxy
e tunel privado nao substituem OAuth. Argumentos adicionais, credenciais e campos
de identidade (inclusive aninhados) sao rejeitados. Entrada/saida da operacao seguem
o schema OpenAPI existente. Operacoes administrativas/internas continuam inelegiveis
no `TrustedBusinessCatalog`; ferramentas administrativas nao entram nesse executor.

O receiver mantem as mesmas autorizacoes de #76 e entrega somente o Command ao
sender existente. O sender abre o JWE localmente e seleciona credencial previamente
emitida e vinculada a titular/tenant/cliente/concessao/app/origem/prefixo. O token
MCP nao e repassado. A API de destino reautoriza a operacao e mantem regras/policies.
Nao ha introspeccao, lookup de grant, cache remoto, leitura de identidade, getMenu ou
renovacao por chamada, inclusive na primeira chamada e apos novo host. Revogacao
impede novas emissoes/refresh, com residual de ate cinco minutos; nao e instantanea.

`accepted` significa aceite, nao conclusao. Timeout pode deixar resultado desconhecido;
a ferramenta e anunciada como mutacao nao idempotente e nao repete automaticamente.

## Reutilizacao e configuracao

Os componentes reutilizados de BusinessMcp e AgentOAuth foram movidos para o
`Yeshua.Central.CQRS.Infrastructure.Shared` existente, preservando namespaces.
Protocolo OpenIddict, EF, emissao, consentimento, refresh, revogacao e endpoint
BusinessMcp continuam no host Central. A API operacional referencia esse Shared;
nao referencia o host Central nem implementa outro executor ou proxy de autorizacao.
O acesso interno da API Central ao catalogo continua limitado ao assembly amigo.
O Dockerfile copia os projetos/fontes transitivos requeridos; seu runtime, tunel,
listener, usuario e mounts permanecem iguais.

A API operacional reconhece `AgentOAuth:ProfileJson` e `JwtSettings:SecretKey`, os
mesmos contratos derivados do provider privado unico da Central. Sem perfil habilitado,
a execucao responde `business_execution_unavailable`. Perfil habilitado invalido falha
na inicializacao. O Compose Shared recebe agora AgentOAuth__ProfileJson e JwtSettings__SecretKey
do mesmo exportador privado ja usado pela Central. Nao existe segundo arquivo de
segredos. Perfil desabilitado segue desabilitado; habilitacao/provisioning real
continuam sendo uma etapa separada, nao um efeito de compilar ou descobrir tools.

O recurso canonico da conexao unificada e https://playsis.com.br/operational/mcp.
O perfil pode escolher explicitamente esse caminho ou o legado /business/mcp,
sempre na origem HTTPS do issuer; uma unica audiencia exata e validada. Token para
o caminho legado e rejeitado quando o perfil escolhe o caminho unificado, sem
fallback. A rota Nginx de metadata aceita os dois caminhos, sem substituir a rota
operacional nem expor ferramentas administrativas.

O listener local publica /.well-known/oauth-protected-resource/mcp com a mesma
metadata fixa da Central quando OAuth esta habilitado. O filho tunnel-client
recebe somente a origem do issuer em MCP_OAUTH_TRUSTED_ORIGINS; nao herda o perfil,
chave RSA ou raiz JWT. A chave de transporte continua sendo somente a do tunel.
O cliente instalado suporta esse parametro. O tunel encaminha bearer, mas a
vinculacao OAuth da conexao e a identidade resource apresentada pelo produto ainda
precisam ser conferidas no ChatGPT real; nao relaxar a audiencia para contornar
uma eventual reescrita pelo tunel. O usuario deixou esse login para depois.

## ChatGPT e dependencia #80

Metadados por ferramenta usam `_meta.securitySchemes` (`noauth` para descoberta,
`oauth2` para execucao). Erros de autenticacao incluem `_meta["mcp/www_authenticate"]`
com `resource_metadata`, `error` e `error_description`. O catalogo publico nao recebe
uma policy global de login. A metadata inclui apenas escopos dos aplicativos
explicitamente publicos; o servidor continua autorizando cada chamada.

Contrato baseado na [autenticacao oficial OpenAI](https://developers.openai.com/plugins/build/auth)
e na [referencia de metadata](https://developers.openai.com/plugins/reference),
consultadas em 2026-12-01. O cliente MCP oficial .NET foi exercitado. Nao foi testada
a UI de vinculacao do ChatGPT nem um conector instalado. Clientes pre-registrados
continuam sendo exigidos por #76; nao foram criados DCR, CIMD ou login tool.

O PR #80 de reconciliacao das rotas e o PR #81 de unificacao estao integrados.
Na verificacao do VPS em 2026-12-01, o checkout instalado ainda era 1c91fabe4
(1.0.26), a descoberta tinha 4 ferramentas publicas e 21 privadas, sem as tres de
negocio. O perfil Apps.Central.AgentOAuth estava ausente no credentials.json local
e no servidor: Central recebia Enabled=false e o host operacional nao recebia o
perfil. As rotas OAuth publicas retornavam 404. Esse diagnostico nao depende de SQL.

O Swagger real do Fiscal tambem retornava 500: duplicidade de POST para a Inbox de
YeshuaModuleEvent, gerada pela DSL e declarada novamente no Custon. A duplicata
customizada e seu bootstrap SQL paralelo foram retirados; permanece a borda DSL
com autenticacao, validacao do contrato e persistencia standard de Inbox.

## Antes de publicar

Homologacao OAuth real deve seguir `docs/Central/PRESENCA_AGENT_OAUTH_VALIDATION_PLAN.md`:
confirmar instancia/base exatas destinadas a testes, tenant, ator, cliente,
operacoes e efeitos de sessao/protocolo antes de qualquer acesso, inclusive SELECT.
Sem SQL Server separado obrigatorio; nao redirecionar suites descartaveis para
producao. Confirmar perfil, chaves, provisioning explicito, contratos e grants,
TLS/metadata, escopos, consentimento humano e comportamento do cliente real.
Nenhum destes acessos ou efeitos foi executado nesta tarefa.

Resultados e limites executados: [evidencias/issue-79/VALIDATION.md](evidencias/issue-79/VALIDATION.md).

## Reproduzir a projecao sem acessar bancos

1. Compilar o Studio e gerar em uma copia de trabalho com os projetos Shared e
   a solucao presentes. Incorporar somente a saida regenerada necessaria.
2. Compilar a API Presenca. Para exportar offline, fornecer uma chave JWT apenas
   sintetica de pelo menos 32 bytes e YeshuaProcessing__Scope=contract-export.
   Executar o DLL com --export-openapi <arquivo.json>. O modo materializa metadata
   de routing sem iniciar o host, workers ou consultar SQL.
3. Executar project-business-catalog.py com --manifest apontando para
   Custon/BusinessMcp/Catalog/manifest.json, --application Presenca e --openapi
   apontando para o export real. O script copia apenas operacoes revisadas e suas
   referencias de schemas; falha para IDs ausentes/ambiguos ou referencias externas.
4. Revisar o diff do JSON projetado e do manifest; executar os testes de catalogo,
   compatibilidade MCP, OAuth e exportacao de configuracao privada.

Nenhum teste descartavel deve ser apontado para as bases reais.
