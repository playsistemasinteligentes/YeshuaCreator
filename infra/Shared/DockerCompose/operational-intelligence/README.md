# Inteligencia Operacional

O container `yeshua-operational-intelligence` reune API .NET, MCP, Codex CLI,
Claude Code, SDK .NET 8, Node 22, Python e Git. A API e o processo principal.
O SDK oficial do Codex cria/retoma uma conversa em processo filho para cada
ordem aceita. Claude continua instalado para uso administrativo; a ponte inicial
executa somente Codex. `yeshua-observability` permanece separado.

## Entradas

Para investigar o uso de disco do host, o agente chama `yeshua_storage_usage`
com `{}` pelo MCP privado, que le `/host-diagnostics/disk-usage.json`.
A consulta nao exige shell. O bloqueio de comandos encontrado originalmente
no Docker foi tratado pelo perfil especifico e pelo executor nativo descritos
em [security](security/README.md); a consulta de disco continua pelo relatorio.
O deploy shared instala um coletor de
metadados no host e uma agenda systemd de 15 minutos. O relatorio separa
ocupacao do filesystem, diretorios do host/storage/Git/logs e categorias Docker.
Somente nomes de diretorios e tamanhos sao publicados; nenhum conteudo de arquivo.
O bind e somente leitura e nao muda as permissoes das pastas originais.
`collectedAtUtc`, `status`, `timedOut` e `truncated` delimitam a evidencia.
Os escopos se sobrepoem e nao devem ser somados. Para tendencia/ocupacao recente,
o agente continua usando `yeshua_metrics_query`. O coletor usa baixa prioridade,
limite total de dois minutos e nao executa limpeza. No host, uma atualizacao
imediata usa `systemctl start yeshua-host-disk-usage.service`.

Homologacao em 13/11/2026: o proprio Codex do container, em `observe` e com
ambiente filtrado, chamou `yeshua_storage_usage` pelo MCP e retornou horario e
valores conferidos contra o relatorio. O teste tambem confirmou a recusa da
ferramenta no MCP publico. A varredura geral de `/` atingiu o prazo nesta VPS;
Docker e os demais escopos foram entregues e a limitacao foi explicitada.

| Entrada | Uso |
| --- | --- |
| `https://playsis.com.br/operational/mcp` | MCP publico: `yeshua_health`, `yeshua_explorer`, `yeshua_app_explore`, `yeshua_source_search` e as tres `yeshua_business_*` (execucao exige OAuth e perfil explicitamente habilitado; catalogo de negocio fechado por padrao). |
| `https://playsis.com.br/operational/api/source-context/search?kind=applications` | GET/POST da mesma pesquisa indexada do MCP; next.arguments preserva filtros e snapshot. |
| `https://playsis.com.br/operational/explorer/apps` | Descoberta atual do Front; application e screen delimitam os arquivos publicos da tela. |
| `https://playsis.com.br/operational/explorer` | GET publico, sem parametros: guia de exploracao para a IA, proposito e arquitetura. |
| `https://playsis.com.br/operational/health?mensagem=teste-gpt-gratis` | GET publico de conectividade; devolve a mensagem de teste, confirmacao e horario UTC. |
| `http://127.0.0.1:5729/mcp` dentro do container | MCP administrativo: consultas internas e tarefas. |
| `http://127.0.0.1:5730/readyz` dentro do container | Prontidao do cliente de tunel, quando configurado. |

`ModelContextProtocol.AspNetCore` fornece Streamable HTTP, negociacao de versao,
schemas e respostas tipadas. Clientes atuais e a inicializacao antiga
`2025-06-18` sao exercitados pelos testes HTTP. Nomes anunciados usam underscores;
nomes antigos com pontos continuam aceitos nas chamadas autorizadas.

O endpoint publico permite trechos de fontes/DSL indexados por decisao explicita
do produto. Nao anuncia nem executa SQL, logs ou tarefas. Esses recursos mantem
loopback na porta privada, que nao e publicada pelo Docker
nem pelo Nginx. Headers `X-Forwarded-*` nao concedem esse acesso.

`yeshua_explorer` recebe `{}` e devolve o guia em `structuredContent.guide`,
acompanhado de texto curto para nao duplicar o conteudo. O GET entrega o mesmo
guia em `text/plain; charset=utf-8`. A fonte unica e `Documentation/Explorer.md` da API,
carregada uma vez na inicializacao. Ela orienta consultas por escopo, explica os
schemas existentes e marca lacunas. A pesquisa encontra candidatos textuais de
telas/acoes/DSL e simbolos tecnicos; nao comprova todo vinculo customizado.
O mapa de apps do documento e orientativo, nao descoberta de runtime nem catalogo
de builds indexados. O documento nao pesquisa apps, nao gera sinopses e nao
substitui autorizacao. GETs de investigacao privada e variantes Business/Arquiteto
continuam futuros. Alteracoes no documento exigem nova compilacao/publicacao.

`yeshua_app_explore` compartilha o nucleo com GET `/explorer/apps`. Sem parametros,
le o `applications.json` publico; application filtra um app desse catalogo e screen
le os arquivos publicos permitidos para a tela. Os links de cadastro/login sao da
Central. HTML/JavaScript sao lidos a cada pedido, nao copiados para um manual nem
extraidos de Git ou banco. `Mcp:PublicSiteUrl` configura a origem HTTPS publica
(padrao `https://playsis.com.br/`), sem caminho, credenciais, query ou fragmento.
Nao ha encaminhamento de cookies/headers nem redirects; cada fonte tem limite de
128 mil caracteres/bytes declarados e timeout de 10 segundos. A resposta informa
origem, horario e limites da evidencia; nao garante build atomico ou regras backend.

O GET `/health` chama a mesma ferramenta `yeshua_health`, sem login, e devolve
somente uma confirmacao de conectividade. Nao representa a saude dos aplicativos
nem publica os diagnosticos dos backends. `mensagem` e opcional, aceita um unico
valor de ate 200 caracteres e deve conter apenas um marcador de teste, nunca
senhas, tokens ou dados de clientes. A resposta JSON usa `Cache-Control: no-store`;
o marcador e devolvido em `received`, acompanhado de `checkedAtUtc`. Esse acesso
por navegador e independente da instalacao de plugin ou do protocolo MCP e ainda
precisa ser testado na conta gratuita. Nao ha comandos de escrita via GET.

## Agentes E Credenciais

O arquivo privado existente e
`/root/YeshuaPrivate/production/shared/OperationalAgent/integracoes/providers.json`.
Consulte `infra/private/providers.example.json` para a estrutura opcional.
O Compose usa login ChatGPT do operador por padrao
(`YESHUA_AGENT_CHATGPT_AUTHENTICATION=true`), mediado pelo MCP privado abaixo.
O executor versionado envia `model_reasoning_effort = "xhigh"` ao SDK em cada
execucao, inclusive continuacoes. O Dockerfile inclui esse mesmo adaptador na
imagem: deploy e reconstrucao do servidor mantem extra alto, independentemente
do arquivo pessoal no volume. Isso nao altera modelo, login, permissoes ou
historico, nem reinicia uma tarefa em andamento.
Nao e necessario fornecer chave da API OpenAI para executar o Codex nesse modo.
O processo nao recebe `OPENAI_API_KEY` nem troca para cobranca por API como fallback.
O modo anterior por chave exige desativar explicitamente essa opcao e configurar
`OpenAI.ApiKey`. Chaves nao pertencem ao Git, imagem, mensagem ou argumentos.

O workspace nasce da copia do repositorio montado somente leitura em
`/server/YeshuaCreator`; o agente trabalha em `/workspace/YeshuaCreator`.
O entrypoint prepara os volumes e a copia inicial como root para ler checkouts
protegidos do host, sem abrir suas permissoes. A copia pertence a `agent`;
antes de iniciar a API, `gosu` descarta os privilegios. API, Codex e cliente
de tunel executam como `agent`, nunca como root. O deploy aguarda a saude
dos servicos antes de reconciliar o gateway.
Quando o commit publicado muda, `yeshua-agent-sync` cria uma copia Git limpa
sem credenciais, preserva a pasta anterior com sufixo `.preserved-*` e so entao
troca o workspace de consulta. As copias por task permanecem intactas.
`yeshua-agent-health` confere as ferramentas e a API.

No Compose, `YESHUA_AGENT_TASKS_ENABLED=true`. Cada ordem usa `observe` por padrao,
com sandbox somente leitura. `workspace-write` exige
`YESHUA_AGENT_ALLOW_WORKSPACE_WRITE=true` e essa escolha explicita na ordem.
Nao existe full-access. O socket Docker nao e montado. Variaveis SQL, credenciais
da API e chaves do tunel nao sao herdadas pelo processo Codex.

## Autenticacao Pelo Mesmo MCP

```text
Celular / ChatGPT -> MCP privado da Inteligencia Operacional -> Codex local
```

O cliente nao precisa instalar outro MCP nem acessar diretamente o Codex.
`codex app-server` e um processo filho local usado somente para conta/autenticacao,
com JSON-RPC por stdin/stdout, sem porta de rede. A API operacional medeia as
chamadas e retorna somente campos permitidos, nunca senha, token, `auth.json`,
erro bruto OAuth ou stderr. O agente que executa tasks nao recebe as ferramentas
de autenticacao no seu catalogo permitido.

Este fluxo e administrativo, para a instancia pessoal/confiavel do operador.
Nao e login de clientes/tenants, compartilhamento de assinatura nem oferta
comercial de Codex hospedado. A documentacao oficial restringe o uso dessa
autenticacao em servicos hospedados/comerciais; uma oferta desse tipo exige
avaliar o fluxo proprio Sign in with ChatGPT, termos e permissoes correspondentes.

1. Chame `yeshua_codex_status` com `{ "includeLimits": true }`. Ele informa
   conta/plano, estado, pausa da fila, limites disponiveis e `sessionId` de controle.
   Ausencia de limites nao significa zero. Esse sessionId nao e taskId nem threadId.
2. Por pedido explicito do operador, inicie o login/troca:

```json
{
  "action": "login",
  "requestId": "UUID novo para esta operacao",
  "expectedSessionId": "sessionId retornado pelo status",
  "confirm": true
}
```

3. A ferramenta `yeshua_codex_auth` recusa a troca se houver ordem em execucao
   ou sendo retirada da fila. Quando aceita, desconecta a conta anterior e
   retorna `LoginPending`, `loginId`, pagina oficial e codigo temporario.
   Abra essa pagina no navegador, entre na conta desejada e informe o codigo.
   Pode ser necessario habilitar login por codigo nas configuracoes de seguranca
   do ChatGPT. Nao envie senha ou tokens pela conversa. O codigo temporario e
   destinado apenas ao operador; nao o compartilhe com terceiros.
4. Consulte `yeshua_codex_status` ate `Ready` e confirme a conta exibida.
   A espera local de login e limitada a 10 minutos por padrao. Durante ela, as
   ordens continuam `Queued`, sem falhar nem executar na conta anterior.
5. Para cancelar, envie `action: "cancel"` com novo requestId, confirmacao,
   expectedSessionId atual e o loginId pendente. Para sair, use `action: "logout"`
   com os mesmos controles, sem loginId. Logout/cancelamento nao apagam historico.

Repetir exatamente a mesma operacao com o mesmo requestId recupera seu estado,
sem iniciar outro login. Uma chamada atrasada com sessionId antigo e rejeitada;
nao pode desconectar a conta recem-autorizada. A fila permanece pausada apos
falha, cancelamento ou logout, ate concluir um login valido. O marcador tecnico
`.yeshua-reauthentication-required` no CODEX_HOME preserva essa exigencia se a
API reiniciar durante a troca; ele nao contem credenciais nem trabalho pendente.
Nao trocar contas automaticamente ao atingir limite nem usar login/logout
direto no terminal enquanto o worker estiver ativo.

### Mesma Task Entre Contas

Ha uma conta ativa por vez. A troca usa o mesmo `AgentTasks:CodexHomePath`
(`/home/agent/.codex`), volume Codex e workspace; nao cria diretorios por conta,
nao copia tokens e nao altera a identidade da task. O repository preserva a
primeira thread registrada. A continuacao chama `resumeThread` com esse ID.
Ausencia da sessao ou ID inesperado bloqueia a ordem, sem substituir a conversa.
Tasks e respostas SQL continuam pertencendo ao operador, nao ao login OpenAI.

Os testes locais verificam o protocolo com contas simuladas e a comunicacao
com CLI em ambiente vazio. Isso ainda NAO homologa retomada real entre contas.
Para homologar apos deploy:

1. Autorize a conta A e envie uma tarefa contendo uma referencia de teste unica.
2. Aguarde concluir e registre taskId e a resposta; nao altere o workspace.
3. Troque explicitamente para B pelo MCP e confirme a conta em `Ready`.
4. Envie uma ordem nova pelo mesmo taskId pedindo a referencia anterior e a
   continuacao. Confira contexto, arquivos, mesma thread e ausencia de replay.
5. Se o Codex recusar retomar, reporte a limitacao. Nao considerar nova thread
   ou resumo reconstruido como equivalente a continuidade nativa.

Preservacao durante troca nao significa recuperacao apos exclusao do volume:
sessoes/workspace continuam VOLATEIS conforme a politica existente.

Referencias oficiais:
- https://learn.chatgpt.com/docs/app-server#auth-endpoints
- https://learn.chatgpt.com/docs/auth#login-on-headless-devices
- https://learn.chatgpt.com/docs/codex-sdk

## Instalar O Plugin E Testar Voz

1. Publique pelo deploy padrao com build Shared habilitado. A API aplica
   `004_agent_tasks.sql` pelo mecanismo de migrations existente do banco operacional.
2. Para testar a URL publica, em ChatGPT Plugins adicione um MCP personalizado,
   escolha `Server URL`, informe o endereco publico da tabela e selecione
   `No authentication`. A descoberta deve retornar saude, Explorer, descoberta publica de apps e pesquisa indexada de fontes.
3. Crie um Secure MCP Tunnel na organizacao administrativa correta e associe o
   workspace do ChatGPT. Configure as permissoes de uso do tunel para o operador.
   Mantenha o plugin privado para operadores autorizados; esta versao nao possui
   isolamento de tarefas por tenant.
4. Configure `McpTunnel.Id` e `McpTunnel.ApiKey` juntos no providers privado.
   A chave de runtime precisa ter acesso ao tunel. O exportador entrega esses
   campos somente ao container operacional. No proximo deploy, a API inicia o
   `tunnel-client` oficial como processo filho, com a chave por ambiente.
5. Dentro do container confira `curl -fsS http://127.0.0.1:5730/readyz`.
   Essa prontidao nao substitui a verificacao de autorizacao na conta.
6. Em ChatGPT Plugins adicione um MCP personalizado com `Connection: Tunnel`,
   escolha o mesmo tunel e `No authentication` para o servidor interno. A conexao
   privada e autenticada pelo tunel/organizacao/workspace.
7. Confira as ferramentas e chame `yeshua_health`, `yeshua_task_send` e
   `yeshua_task_read`. Homologue somente depois de uma chamada real no ChatGPT.

Sem ID e chave de tunel a API sobe normalmente, sem iniciar o cliente de tunel.
O uso por voz depende de o aplicativo/conta do celular disponibilizar essas
ferramentas na conversa. Criar o plugin nao garante essa disponibilidade.

Referencias oficiais:

- https://developers.openai.com/plugins/deploy/connect-chatgpt
- https://developers.openai.com/api/docs/guides/secure-mcp-tunnels
- https://learn.chatgpt.com/docs/codex-sdk

## Protocolo Minimo

`yeshua_task_send` devolve um recibo sem esperar a execucao. Omita `taskId` para
criar uma tarefa; informe-o para continuar. Cada ordem nova precisa de outro
`requestId`; reutilize esse identificador apenas para repetir o mesmo pedido
e recuperar seu recibo. Conteudo diferente com o mesmo identificador e erro.

```json
{
  "requestId": "d810bb8c-9f21-41ca-a6fa-7862585d2366",
  "message": "Confira a arquitetura do Memorias e explique a renderizacao.",
  "title": "Arquitetura do Memorias",
  "mode": "observe"
}
```

`yeshua_task_read` sem argumentos lista tarefas recentes. Com `taskId`, retorna
estado, progresso e ultimas mensagens/respostas. `limit` aceita 1 a 20.
Cada item listado inclui `selectionNumber`. O ChatGPT apresenta uma lista como:

```text
1. Memorias: qualidade dos videos (Completed)
2. Fiscal: investigar retorno (Running)
3. Central: revisar login (Queued)
```

Ao ouvir "quero falar com a task 3", o cliente consulta a `taskId` que estava
na posicao 3 dessa lista. Selecionar so carrega o contexto; nao executa nada.
Na proxima ordem, "continue a revisao", envia o mesmo `taskId` com outro
`requestId`. "Como ficou?" apenas consulta. "Crie outra task" omite `taskId`.

O numero vale somente para a lista exibida. Nao e identidade permanente e pode
mudar em uma nova listagem. A correspondencia numero -> UUID e a selecao ficam
na conversa do cliente, nunca em um singleton global compartilhado entre chats.
Se o cliente perdeu a lista ou a escolha ficou ambigua, deve listar novamente e
pedir a escolha. As instrucoes MCP orientam esse comportamento; a compreensao
real das frases por voz ainda precisa ser homologada no cliente.

```json
{ "taskId": "UUID recebido no recibo", "limit": 10 }
```

Nao ha duracao maxima por padrao. Ordens antigas sem limite estruturado tambem
executam sem limite total. `MaxTurnSeconds` foi removido; eventual valor legado
em configuracao externa e ignorado. Mencionar um prazo em `message` nao configura
o executor: o cliente deve enviar `executionLimitSeconds` somente quando o usuario
solicitar um limite. Confira que o schema em execucao anuncia esse campo antes
de enviar uma ordem limitada; nao remova o campo para contornar servidor antigo.

```json
{
  "requestId": "ordem-com-limite-explicito",
  "message": "Revise esta mudanca; pause apos dez minutos se ainda faltar trabalho.",
  "mode": "observe",
  "executionLimitSeconds": 600
}
```

O campo opcional e inteiro positivo em segundos, de 1 a 4294967 (alcance tecnico
do temporizador .NET). Ausente ou null no contrato .NET significa sem limite;
clientes MCP omitem campos opcionais. Nao existe zero como sentinela. O prazo
comeca ao iniciar a execucao, incluindo preparacao e publicacao, nao na fila.
E persistido por ordem e participa da idempotencia: alterar o limite com o mesmo
`requestId` e erro. Uma nova ordem na mesma task nao herda o limite anterior.

| Status | StopReason | Comportamento |
| --- | --- | --- |
| Queued | null | Aguarda a vez. |
| Running | null | Uma unica execucao ativa. |
| Completed | null | Turno concluido e publicacao configurada retornou. |
| Paused | ExecutionLimitReached | Limite solicitado expirou; aguarda retomada. |
| Interrupted | TechnicalInterruption / RuntimeInterruption / PublicationInterruption / HostShutdown / HostInterruption | Interrupcao tecnica; conferir estado antes da retomada. |
| Cancelled | ManualCancellation | Operador interrompeu a ordem exata. |
| Failed | InvalidExecution ou null legado | Rejeicao de configuracao/precondicao ou falha definitiva declarada. |

Pausa/interrupcao/cancelamento nao apagam arquivos, thread ou checkpoint, nao
revertem efeitos e nao publicam automaticamente trabalho parcial. Consulte a
mesma task, confira o checkpoint e envie uma nova ordem explicita com o mesmo
`taskId` e outro `requestId` para retomar. Sem novo limite, a retomada nao tem
limite temporal. Perda real de sessao/workspace continua bloqueando a retomada,
sem criar outra conversa silenciosamente. Repetir o requestId antigo apenas
devolve seu recibo; nunca reexecuta. Ordens ja enfileiradas continuam na fila.

`startedAtUtc`, `lastHeartbeatAtUtc` e `lastProgressAtUtc` sao evidencias
separadas. O adaptador Node emite heartbeat a cada 15 s; ele observa o processo
adaptador, nao comprova progresso do modelo/ferramentas. `heartbeatStale` avisa
apos `AgentTasks:HeartbeatStaleSeconds` (45 s por padrao), somente em Running.
Ausencia de heartbeat ou progresso exige investigacao; nao cancela nem prova
travamento. Nao ha watchdog de duracao total. O ultimo progresso e preservado
quando a execucao para.

Ha uma execucao por vez; esta versao exige uma unica instancia operacional.
Permanecem 100 mensagens pendentes, 16 mil caracteres por pedido e 64 mil por
resposta. Esses limites de volume e os prazos de autenticacao/rede nao sao
limites de duracao da tarefa. Falhas nao repetem automaticamente as ordens.

O ChatGPT pode responder por voz "pedido recebido" e consultar o resultado
quando voce perguntar "como ficou?". O MCP nao inicia notificacao, conversa ou
fala no celular. `taskId` pertence a esta API, nao a um chat do Codex desktop.

## Git Do Agente

A integracao de desenvolvimento usa uma conta GitHub dedicada, nao um GitHub App.
A conta definida pelo operador e `agpsi0001-lgtm`, com email de autoria
`agpsi0001@gmail.com`. A conta do Codex/ChatGPT e independente dessa identidade:
trocar o login do Codex nao troca o autor dos commits nem a task.

O fluxo preparado usa uma copia Git por task em `/workspace/tasks/<taskId>`,
branch `codex/task-<taskId>`, commit e PR em rascunho para `main`. O aplicativo
faz as operacoes Git depois da resposta do agente. O token nao e gravado no
remote, no workspace ou na imagem, nem enviado ao modelo; somente as chamadas
Git/GitHub feitas pelo aplicativo recebem a credencial. Antes de publicar,
o aplicativo confere o login retornado pelo GitHub e o acesso ao repositorio.
Nenhum metodo dessa integracao executa merge ou deploy.

Preparacao da conta:

1. Na conta proprietaria de `playsistemasinteligentes/YeshuaCreator`, adicionar
   `agpsi0001-lgtm` em **Settings > Collaborators** com acesso de escrita.
2. Entrar como `agpsi0001-lgtm` e aceitar o convite. Confirmar que
   `agpsi0001@gmail.com` esta verificado nessa conta para atribuicao dos commits.
3. Criar um token dessa conta em **Settings > Developer settings > Personal
   access tokens**. O proprietario atual do repositorio e uma conta pessoal;
   o GitHub ainda nao permite fine-grained PAT para colaborar no repositorio de
   outra conta pessoal. Nesse caso, usar token **classic** com escopo `repo`
   e validade definida. Nao usar token da conta pessoal do operador ou da empresa.
4. Guardar o token somente no campo `AgentDevelopment.GitHub.Token` do arquivo
   privado existente
   `/root/YeshuaPrivate/production/shared/OperationalAgent/integracoes/providers.json`.
   Mesclar o bloco `AgentDevelopment` do exemplo `infra/private/providers.example.json`,
   preservando as configuracoes OpenAI/Anthropic/tunel. Nao enviar o token no chat.
5. Depois da homologacao do isolamento de comandos, habilitar `Enabled` e
   `PublishPullRequests`. `AllowNetwork` habilita rede somente nas tarefas de
   desenvolvimento, por exemplo para restaurar pacotes .NET; `observe` continua
   sem rede no terminal. O cofre e exportado pelo deploy padrao Shared.

Sem esse bloco, desenvolvimento/envio permanecem desabilitados. Habilitar
publicacao com credencial incompleta falha na validacao da configuracao.
O contrato MCP continua sendo `yeshua_task_send`/`yeshua_task_read`, sem novos
metodos Git. Uma continuacao reutiliza o workspace original; sua perda bloqueia
o desenvolvimento naquela task, preservando as respostas ja gravadas em SQL.

A protecao de `.git` impede escrita pelo terminal do agente, mas nao cancela a
autorizacao de publicacao pelo aplicativo. Apos o termino bem-sucedido do turno,
`CodexTaskExecutor` chama `AgentGitWorkspace.PublishAsync`, que faz commit, push
da branch da task e cria/reutiliza a PR em rascunho quando habilitado. O resultado
da publicacao e acrescentado a resposta persistida da task. A mensagem final do
agente, isoladamente, nao confirma nem descarta essa etapa posterior: conferir
o resultado em `yeshua_task_read` ou a PR no GitHub antes de afirmar publicacao
ou bloqueio. Nao invocar outro runner nem contornar `.git` para antecipar a etapa.

Referencia: [tokens e limitacoes documentadas pelo GitHub](https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/managing-your-personal-access-tokens).

### Base explicita de desenvolvimento

`yeshua_task_send` aceita `baseRef` opcional somente em `workspace-write`.
O campo e estruturado: citar uma branch ou SHA em `message` nao altera a base.
Exemplo de continuacao do trabalho da M00 em uma **nova task**:

```json
{
  "requestId": "identificador-unico-da-ordem",
  "mode": "workspace-write",
  "baseRef": "8d628fcc7d9f02aa9c14a4e4e3195766c787a4d1",
  "message": "Implementar a proxima alteracao sobre a M00, preservando o trabalho existente."
}
```

Tambem aceita `feature/m00`, `refs/heads/feature/m00`, `refs/pull/63/head`
e tags qualificadas (`refs/tags/...`). SHA exige os 40 caracteres; expressoes
como `HEAD~1`, refspecs e URLs sao recusadas. O fetch busca somente a ref
necessaria no repositorio configurado, sem tags/submodulos automaticos, com
credencial do aplicativo quando configurada. Tokens permanecem no ambiente do
processo Git, nunca em argumentos, remote, config ou respostas de erro. Helpers
de credenciais e redirects HTTP estao desabilitados nesse processo.

O preparador usa staging e clone/checkout proprio da task, valida `rev-parse
--verify ...^{commit}` e `merge-base --is-ancestor` antes de executar o agente.
O SHA validado fica em `refs/yeshua/base`; `refs/yeshua/fetched-base` identifica
a ultima busca, que pode ter sido recusada por ancestralidade. Na nova task,
omitir `baseRef` mantem `BaseBranch` (`main` por padrao), buscada no remoto.
Na retomada, a omissao busca e valida o SHA fixado, mesmo se a branch remota
avancou. Workspaces antigos sem marcador validam `BaseBranch` e passam a fixar
o commit. Uma base explicita na retomada so e aceita se ja for ancestral de
HEAD; nao ha reset, rebase, merge, reaplicacao da M00 ou troca de workspace.
Base ausente/inacessivel bloqueia antes do agente, sem fallback para main.

A migration aditiva `005_agent_task_base_ref.sql` adiciona `BaseRef` nullable
por pedido, sem reescrever historico. Repetir requestId com outra base e
conflito, nao outra execucao. O read devolve a base solicitada. O PR permanece
em rascunho e aponta para `Git.BaseBranch`; uma base de trabalho SHA/ref nao
e um novo destino de PR. A publicacao compara commits com a base fixada para
nao publicar somente os commits herdados. As protecoes de `.git`, branch da
task e origem Git permanecem vigentes.

Evidencia local desta correcao (2026-11-20):

- Branch preparada: `codex/task-4a5dce144ce841c289c511440c798b00`.
  HEAD anterior as alteracoes: `0ee78f46dc0bcd0b85750e75e55ecf157d792b2f`.
  Nao e o SHA de um novo commit desta correcao; publicacao cabe ao aplicativo.
- Preparador real: `Modules/AgentTasks/AgentGitWorkspace.cs`. Contratos, tool e
  receiver no mesmo modulo; persistencia em `Repositories/AgentTaskRepository.cs`,
  migration `Database/Migrations/005_agent_task_base_ref.sql` e schema de leitura
  em `Modules/Mcp/McpOutputSchemas.cs`, relativos ao projeto da API.
- Testes: `AgentGitWorkspaceTests.cs`, `AgentTaskReceiverTests.cs` e suporte
  `AgentTaskTestRepository.cs` no projeto de testes da API. Git real 2.39.5,
  .NET SDK 8.0.428, repositorios temporarios e HTTP GitHub simulado, sem producao.
  Apenas o transporte Git e redirecionado na fixture; resolucao, checkout,
  ancestralidade, isolamento, configuracao e preservacao usam Git real.
- Comando final executado a partir da raiz:
  `dotnet test tests/OperationalIntelligence/Yeshua.OperationalIntelligence.Api.Tests --no-restore --verbosity minimal --logger 'trx;LogFileName=workspace-preparer.trx' --results-directory /tmp/yeshua-workspace-preparer-results`.
  Resultado: **116 aprovados, 0 falhas, 2 ignorados**, 118 no total. Ignorados:
  `OptionalNativeCodexProbeUsesEmptyHomeAndDoesNotStartLoginOrModel` e
  `SqlDiscoveryPinsBuildsReadsStoredCodeAndBoundsCyclicRelations`.
  `git diff --check` tambem passou.
- TRX local: `/tmp/yeshua-workspace-preparer-results/workspace-preparer.trx`;
  SHA-256: `81bdf16dd7b54e09d373c1be829e45b5531319cc96fb7e25752bb2e250699977`.
  Esse arquivo temporario nao e um artefato persistente do servidor.
- Houve falhas intermediarias nas fixtures, corrigidas: nove por redirect de
  URL interferindo na validacao de origem/branch preexistente, depois uma por
  esperar acesso remoto ao buscar SHA ja disponivel localmente. O ensaio final
  de indisponibilidade busca a branch `main`; o resultado final acima passou.
- O objeto real `8d628fcc7d9f02aa9c14a4e4e3195766c787a4d1` nao existe neste
  checkout (`git cat-file -t` falhou). Nao houve fetch desse objeto no workspace
  desta task nem validacao remota da PR #63; o comportamento equivalente foi
  comprovado com commits de fixture fora de main. Migration SQL compilada como
  recurso, mas nao aplicada nem homologada contra SQL Server nesta execucao.
- M01/M02, producao, deploy e merge nao foram alterados/executados. Nao houve
  commit ou push pelo terminal no repositorio desta task. A publicacao pelo
  aplicativo ainda nao foi verificada; nao ha URL de PR confirmada nesta evidencia.

## Persistencia E Recuperacao

`OI_AgentTasks` e `OI_AgentTaskMessages` guardam os pedidos, recibos, progresso,
respostas e referencia da conversa no banco operacional existente, pelo repository.
Esses dados entram no backup SQL normal; nao ha banco ou arquivo de fila novo.
Sessoes, tokens e historicos internos das CLIs nao sao copiados para SQL.

`operational-agent-workspace`, `operational-agent-codex` e
`operational-agent-claude` continuam VOLATEIS, fora do backup. Perder uma sessao
do Codex impede sua continuacao; o operador cria uma nova tarefa com o contexto
necessario. Pedidos e respostas anteriores continuam consultaveis. No reinicio,
execucoes em andamento viram `Interrupted`, sem repeticao automatica.

### Recuperar O Agente

`yeshua_agent_restart` exige a conexao privada e um pedido explicito do operador.
Primeiro consulte `yeshua_task_read`: `activeExecution` traz `taskId`, `requestId`
e `restartRequested` da ordem atual. Use esses identificadores, nao os de uma
mensagem antiga ou apenas o numero da lista:

```json
{
  "taskId": "UUID de activeExecution",
  "requestId": "requestId de activeExecution",
  "confirm": true
}
```

O retorno `RestartRequested` confirma o pedido de interrupcao, nao sua conclusao.
Consulte ate a ordem aparecer como `Cancelled` com `ManualCancellation`. `AlreadyRequested` nao envia
outra interrupcao. `NotRunning` significa que aquela ordem ja nao esta ativa;
nenhuma outra e interrompida, mesmo se uma nova ordem da mesma task comecou.
Uma resposta ou log sugerindo restart nao substitui o pedido do operador.

Cada ordem executa um processo Codex separado. A recuperacao encerra o adaptador
e seus filhos; o worker permanece disponivel e usa um processo novo na proxima
ordem. Historico, sessoes e arquivos nao sao apagados. Alteracoes ja realizadas
nao sao desfeitas: confira o workspace antes de continuar. Ordens enfileiradas
nao sao canceladas e continuam seu processamento normal. A ordem interrompida
nunca e reenviada automaticamente. Nao ha reinicio da API ou de containers por
essa ferramenta.

### Recuperar O Container Pelo Host

Se API ou tunel nao respondem, o proprio MCP nao pode receber uma ordem para
se recuperar. A entrada externa continua sendo o SSH administrativo existente;
nao foi criado outro servico, endpoint publico, acesso Docker ou sudo para o
agente. No host, a partir do checkout implantado:

```bash
bash infra/Shared/DockerCompose/restart-operational-intelligence.sh --confirm
```

O script valida os labels do projeto `playsis-shared` e do servico
`operational-intelligence`, reinicia somente `yeshua-operational-intelligence`
e aguarda seu healthcheck. Nao aceita outros destinos, nao recria container,
nao faz deploy, nao apaga volumes e nao reinicia o daemon Docker, banco ou outros
aplicativos. Falha de saude e reportada sem tentar novos restarts. Um healthcheck
aprovado nao comprova autenticacao do tunel ou do Codex; teste a conexao e leia
as tasks depois. A politica Docker `unless-stopped` cobre saida do processo;
um container apenas `unhealthy` nao e reiniciado automaticamente por ela.

Este comando foi preparado e testado com Docker simulado. Nao foi executado no
VPS. Reiniciar por voz quando o MCP inteiro estiver indisponivel ainda depende
de uma futura entrada externa autorizada; nao e fornecido por esse MCP.

## Studio no agente de desenvolvimento

O agente usa o mesmo `credentials.json` privado do deploy, sem abrir esse arquivo
como usuario `agent` nem mudar suas permissoes. Com `AgentDevelopment.Enabled=true`
no provider existente, o leitor privado projeta somente as conexoes SQL dos
aplicativos e a conexao de autorizacao da Central. O Compose entrega a projecao
em `YESHUA_AGENT_STUDIO_CONNECTIONS_JSON`; somente o processo de uma task
`workspace-write`, com desenvolvimento habilitado, recebe essa variavel.
Processos de login, publicacao Git e tarefas `observe` nao a recebem.

A projecao e derivada em memoria; nao e outro arquivo de segredos, nao entra
nas mensagens ou argumentos da task e nao exporta JWT, `Shared.SqlServer.AdminPassword`,
RabbitMQ ou tokens de provedores. O agente administrativo de desenvolvimento
tem acesso as conexoes projetadas: isto nao isola segredos do codigo que ele
executa. Nao imprimir a variavel, gravar conexoes no workspace ou publica-las.

No checkout da propria task, para gerar codigo:

```bash
python3 /opt/yeshua-private/credentials.py studio --target central --studio-mode codegen
```

Esse modo e o padrao e funciona sem configuracao SQL, sem ler o JSON protegido
e sem executar migrations. O comando corrige `MYCONFIG__SOURCE` para o checkout
da task, em vez do caminho Windows presente nos appsettings versionados.
O lancador pertence a imagem instalada e usa o diretorio atual; tambem atende
tasks cuja branch ainda nao contem esse comando, sem trocar a base da tarefa.
O codigo do lancador e instalado como `root:agent 0640`, com diretorio `0755`.
O Python precisa le-lo; o agente nao precisa ser dono nem ter escrita no arquivo.
O Dockerfile fixa essas permissoes independentemente do `umask 077` do checkout
e testa `studio --help` como `agent` durante o build, sem ler credenciais ou SQL.
Isso nao altera as permissoes do arquivo privado `credentials.json`.

Para aplicar migrations, somente com ordem explicita e destino confirmado:

```bash
python3 /opt/yeshua-private/credentials.py studio --target central --studio-mode database
```

Esse modo executa o Studio existente com `--database-only`, usando apenas as
conexoes do aplicativo selecionado e da projecao de autorizacao da Central.
Falha antes de iniciar o Studio se essas conexoes estiverem ausentes; nao usa
outro aplicativo nem a conexao somente de leitura do MCP como alternativa.
O Studio filho nao herda o bundle completo. Acesso de rede requer o
`AgentDevelopment.AllowNetwork` existente; os privilegios SQL sao os da conexao
configurada, sem novos usuarios ou GRANTs. O Studio pode criar um banco ausente;
confirmar tambem a conexao da Central antes da aplicacao.

Destinos: `central`, `clinica`, `aps-adm`, `fiscal`, `memorias` e `presenca`.
Os exemplos nao executam deploy, nao iniciam a API nem retomam outra task.
O proximo deploy Shared instala o ajuste usando o mesmo perfil privado; a
reconstrucao reproduz a configuracao desde que esse perfil seja restaurado.

## Validacao Local

```text
dotnet test tests/OperationalIntelligence/Yeshua.OperationalIntelligence.Api.Tests/Yeshua.OperationalIntelligence.Api.Tests.csproj
npm ci --prefix infra/Shared/DockerCompose/operational-intelligence/agent
npm test --prefix infra/Shared/DockerCompose/operational-intelligence/agent
python -m unittest discover -s tests/Infrastructure/PrivateConfig
python -m unittest discover -s tests/Infrastructure/Backup
```

Os testes MCP abrem HTTP local e usam o cliente oficial. O executor do modelo
e substituido nos testes; eles nao consomem credenciais nem comprovam chamada
real ao modelo, instalacao no ChatGPT ou uso por voz no iPhone.
O probe nativo opcional e habilitado por `YESHUA_CODEX_AUTH_SMOKE_BINARY`, caminho
do executavel Codex. Ele usa CODEX_HOME temporario vazio e chama apenas initialize
e account/read, sem login ou modelo. O probe local foi executado em
`0.162.0-alpha.17.2`; a imagem fixa `0.164.0` e ainda exige build e teste no Docker.

## Preparacao do banco no deploy

A API nao cria banco nem executa migrations ao iniciar. O deploy Shared compila
os executaveis da API e de `Yeshua.OperationalIntelligence.Migration`, sobe as
dependencias, executa o migrador e somente entao substitui a API. Falha nessa
etapa encerra o deploy antes da subida da nova API.

O migrador reutiliza os recursos SQL e `OI_SchemaMigrations` existentes e encerra
apos a preparacao, sem iniciar HTTP, agentes ou tunel. Sua publicacao fica em
`/app/migration`; a API permanece em `/app`. O comando pertence ao script
versionado `infra/Shared/DockerCompose/deploy.sh`, chamado pelo deploy oficial.
Nao executar DDL pelo startup HTTP. Migrations de aplicativos pelo Studio do
agente exigem ordem explicita e destino confirmado conforme a secao acima;
disponibilidade de conexoes nao autoriza sua aplicacao nem substitui o deploy.
