# Homologacao MCP publico e privado — 2026-12-01

## Diagnostico confirmado do VPS

- Checkout instalado: 1c91fabe40ea6e4be7e8fe885462ce0cf0d1e2e9, versao 1.0.26.
- MCP: 4 tools publicas e 21 privadas; nenhuma das tres de negocio instalada.
- Apps.Central.AgentOAuth ausente nos arquivos privados local/servidor.
- Central com Enabled=false; Operational sem perfil. Metadata OAuth publica 404.
- MCP, Loki, Tempo e Prometheus saudaveis; nenhuma ordem do agente em execucao
  na consulta anterior a preparacao da publicacao.
- Swagger Fiscal 500: POST /yapi/Fiscal/Inbox/YeshuaModuleEvent duplicado.

## Correcao e verificacao

- Catalogo real embutido e compartilhado entre os dois hosts: Presenca, duas
  consultas explicitamente revisadas. Schemas extraidos do Swagger real, nao
  de fixtures ou escritos manualmente. Projecao sem credenciais/dados de contas.
- Engine e Studio compilados; EndPoints.cs regenerado em copia de trabalho,
  preservando Custon. Descricoes DSL e autenticacao efetiva chegam ao Swagger.
- Presenca: export Swagger offline com 165 paths/166 operacoes.
- Fiscal: retirado endpoint custom duplicado e seu bootstrap paralelo. Export
  Swagger offline com 384 paths/385 operacoes e uma unica rota de Inbox.
- Testes Central: 115 aprovados, 2 pulados por falta de Nginx local.
- Compatibilidade MCP: 14 aprovados, 1 pulado por falta de Nginx local. Abrange
  descoberta publica/privada, OAuth privado valido, ausencia de OAuth no privado,
  tokens invalidos, tenant, escopo, audiencia legada rejeitada, novo host e
  ferramentas administrativas inacessiveis pela entrada publica.
- Rechecagem da metadata OAuth: 1 aprovado. Emissor anuncia identificacao iss;
  resource metadata inclui os escopos configurados de aplicacao.
- Rechecagem do catalogo real embutido em startup: 1 aprovado.
- Engine/contrato: 1 aprovado. Exportador privado: 3 aprovados, incluindo mesmo
  perfil e raiz JWT nos destinos Central, Shared e All.
- Nginx instalado no servidor aceitou nginx -t da nova rota em arquivo temporario
  descartavel. Nenhum reload nem alteracao da configuracao ativa nesse teste.
- Builds com warnings preexistentes de nulabilidade; sem erros de compilacao.
- Contadores TRX: tests.json. Logs completos ficam em .artifacts/business-mcp.

## Limites reais

Nenhum teste sintetico foi direcionado a SQL real. Nao houve leitura de registros
editoriais, concessao de privilegios, consentimento, login convencional ou OAuth,
DDL/provisioning de cliente ou alteracao de arquivo privado nesta etapa.
O usuario optou por fazer o login no ChatGPT depois. Portanto nao ha prova ainda
de conector atualizado/instalado, autorizacao no produto, voz, nem do resource
que o tunel apresentara ao cliente real. O codigo continua rejeitando audiencias
nao configuradas; nao existe fallback de Admin ou tunel para OAuth.

A instalacao precisa usar o deploy oficial da main. Ativar o OAuth real depende
de confirmar o cliente/callback mostrado pelo produto, o perfil privado, os
objetos oficiais do OpenIddict na Central, os proxies conhecidos e o binding da
conta/tenant/consultas conforme o roteiro de homologacao. Sao etapas diferentes
da mera descoberta das tools.
