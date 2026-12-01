# Unificacao MCP e OAuth — issue #79

Implementacao local na branch preparada para a task. Nao ativa perfil, catalogo,
rota, cliente, banco ou publicacao. Nao altera o PR #80 nem incorpora seus commits.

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
O catalogo real permanece vazio, como em #76. Descoberta vazia nao prova que nao
existem aplicativos. A descoberta publica nao concede direito de executar.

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
na inicializacao. Nenhum novo arquivo de segredos, provider, env export ou alteracao
de Compose/deploy foi introduzido. Nao ativar essas variaveis manualmente para contornar
a etapa operacional de homologacao. A futura preparacao do ambiente deve reutilizar o
loader privado existente e exigir ordem explicita.

O `Resource` canonico de #76 (`/business/mcp`) continua sendo a audiencia exata,
sem aceitar `/mcp` ou outra audiencia como fallback. O desafio aponta para a mesma
metadata canonica da Central. Nao houve migracao silenciosa de clientes/tokens.
A compatibilidade do alias publico `/operational/mcp` com essa identidade de recurso
precisa ser verificada no cliente real antes da publicacao; se o cliente exigir
identidade diferente, a mudanca de protocolo/audiencia exige revisao especifica.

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

O [PR #80](https://github.com/playsistemasinteligentes/YeshuaCreator/pull/80)
estava **open**, nao integrado, HEAD `702f58afc1efe548992f289ea15162ffd008322a`
na consulta. Ele altera a entrada de deploy, testes e documentacao/evidencias de
ativacao OAuth. Nao altera os adapters de runtime usados nesta implementacao.
Portanto nao impede implementacao/testes sinteticos locais. Publicacao real depende
da revisao desse caminho de ativacao e da homologacao separada de #76, antes de
publicar a unificacao. Nao foi feito cherry-pick, merge, deploy ou alteracao do PR.

## Antes de publicar

Homologacao OAuth real deve seguir `docs/Central/PRESENCA_AGENT_OAUTH_VALIDATION_PLAN.md`:
confirmar instancia/base exatas destinadas a testes, tenant, ator, cliente,
operacoes e efeitos de sessao/protocolo antes de qualquer acesso, inclusive SELECT.
Sem SQL Server separado obrigatorio; nao redirecionar suites descartaveis para
producao. Confirmar perfil, chaves, provisioning explicito, contratos e grants,
TLS/metadata, escopos, consentimento humano e comportamento do cliente real.
Nenhum destes acessos ou efeitos foi executado nesta tarefa.

Resultados e limites executados: [evidencias/issue-79/VALIDATION.md](evidencias/issue-79/VALIDATION.md).
