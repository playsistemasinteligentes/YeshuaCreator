# Execucao de negocio direta no MCP — 04/12/2026

## Caminho implementado

Antes: MCP -> POST Central /yapi/agents/execute -> API do aplicativo.
Depois: MCP (receiver/sender compartilhados em memoria) -> API do aplicativo.

UnifiedBusinessExecutor autentica a sessao OAuth emitida pela Central no proprio
host, resolve BusinessMcpReceiver como biblioteca e devolve o mesmo BusinessResult.
AgentApplicationSender recupera o token convencional emitido pela Central,
chama getMenu do aplicativo quando precisa preparar a sessao e utiliza literalmente
o token retornado, como o front. O Command segue direto ao destino, que autoriza.
Central continua responsavel pelo login, consentimento, emissao e refresh.
Nao ha filtro de permissoes de aplicativo/modulo/funcao no adaptador MCP.

CentralBusinessApiClient foi removido do host operacional. O endpoint antigo da
Central permanece compativel para outros consumidores, mas saiu do caminho do
MCP unificado. Nao foram alterados schema das tools, recursos/audiencias, perfil
privado, credenciais, migrations, Engine ou coleta de logs. A auditoria existente
e reutilizada com o mesmo receiver; nao foi criada nova telemetria.

## Verificacoes

- Suite McpCompatibilityTests: 26 aprovados e 2 inicialmente ignorados (Nginx opt-in).
- Os dois testes opt-in de TLS/Nginx foram entao executados: 2 aprovados, zero skips.
  Total: 28 testes aprovados, sem falha pendente.
- Cliente MCP oficial exerce entradas publica/privada, 24 ferramentas, descoberta
  anonima, autenticacao OAuth, vinculacao de identidade/tenant/cliente/concessao,
  acesso administrativo separado e fonte de permissoes bloqueada apos emissao.
- O destino sintetico aceita somente URLs do aplicativo: getMenu recebe a sessao
  Central e a operacao recebe o token do app literalmente. Confere method/path/body.
  Duas chamadas de negocio reutilizam a preparacao, sem despacho na Central.
- Respostas 400/403 do destino sao devolvidas sem retry nem desafio de login/admin.
- Teste TLS com Nginx real usa rotas versionadas e API sintetica; endpoint antigo
  de despacho responde 500 se chamado. A operacao conclui e o contador desse
  intermediario permanece zero. O teste administrativo nega elevacao por headers.
- git diff --check aprovado. Os builds reportam warnings nullable preexistentes.

A primeira compilacao encontrou duas referencias de namespace ambiguas no novo
teste de gateway; foram corrigidas para global::Central.AgentOAuth. A primeira
rodada TLS no processo restrito do Windows falhou no Schannel antes do MCP; a
rodada no contexto normal passou mantendo a validacao/pin do certificado.
Essas tentativas nao foram contabilizadas como homologacoes bem-sucedidas.

Os destinos, tokens, tarefas e chamadas de escrita dos ensaios sao sinteticos.
Nenhum paciente foi criado/alterado por esta validacao. Login no celular e
execucao real apos deploy ainda nao foram verificados com este codigo.
Nao foi executado deploy nesta alteracao.
