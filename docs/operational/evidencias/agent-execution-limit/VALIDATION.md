# AgentTasks: duracao explicita por execucao

Implementacao local concluida na branch preparada
`codex/task-e8121000bc8e4be8ae6053b3505ab6ee`, sobre o HEAD observado
`786a1f0c4e4011b5db4bd58c6e6a5bc587f80d5e`. Esse SHA identifica a base,
nao as alteracoes ainda nao publicadas. AGENTS.md raiz e do modulo foram lidos
e atualizados. #38 e #89 nao foram retomadas.

## Resultado

- Removidos MaxTurnSeconds=1800 e sua validacao/configuracao. Valor legado
  externo nao e vinculado a nenhuma propriedade e nao limita ordens antigas.
- `executionLimitSeconds` e um campo estruturado opcional do command e da tool
  MCP. Ausencia/null no contrato .NET significa sem limite; no MCP, omitir.
  Inteiro positivo ate 4294967 s, alcance tecnico do temporizador .NET, validado
  antes de aceitar e novamente antes de executar. Nao e extraido do texto.
- Limite persistido por mensagem, incluido na idempotencia e devolvido na leitura.
  Continuacao nao o herda. O prazo inicia na execucao, incluindo preparacao e
  publicacao; tempo de fila nao e descontado. Ha apenas um temporizador de
  duracao, no receiver, criado somente para a ordem que declara um limite.
- Expiracao: `Paused / ExecutionLimitReached`. Interrupcao tecnica:
  `Interrupted` com motivo. Cancelamento manual: `Cancelled / ManualCancellation`.
  Conclusao: `Completed`. `Failed` permanece para precondicao invalida ou
  resultado definitivo de falha, distinguido das interrupcoes recuperaveis.
- Classificacao usa a origem de cancelamento mesmo quando um processo encerrado
  devolve erro de I/O/protocolo em vez de OperationCanceledException. Cancelamento
  manual explicito tem prioridade sobre sinais concorrentes de host/limite.
- Workspace, thread e ultimo progresso nao sao apagados. Retomada exige nova
  ordem/requestId na mesma task, usando a sessao/workspace originais. Uma sessao
  realmente perdida continua bloqueada, sem substituicao silenciosa. Nao ha
  rollback dos efeitos nem replay da ordem interrompida. Ordens distintas ja
  autorizadas e enfileiradas conservam seu processamento normal.
- Falha na publicacao preserva tambem a resposta do turno concluido e devolve
  `Interrupted / PublicationInterruption`, sem afirmar PR publicado ou repetir
  o modelo. Publicacao parcial exige conferir o estado Git antes da retomada.
- Mantidos reserva local de dispatch, exclusao mutua de autenticacao/execucao,
  claim SQL serializado e requestId unico. Complete nao sobrescreve mensagem ja
  finalizada. Recuperacao so marca Running como Interrupted, nunca reencaminha.
- Heartbeat do adaptador a cada 15 s e separado de progresso. Leitura expoe
  startedAtUtc, lastHeartbeatAtUtc, lastProgressAtUtc e heartbeatStale (45 s por
  padrao). E observacao, sem cancelamento automatico e sem inferir travamento.

## Interface e contratos

Nao foi encontrada tela propria de AgentTasks no Front. A interface existente
e o cliente MCP: descricoes das tools, instrucoes do servidor, entrada/saida
anunciadas e instruction retornada na leitura foram atualizadas. O guia de uso
existente em `infra/Shared/DockerCompose/operational-intelligence/README.md`
inclui exemplo, estados, limites, preservacao e retomada. Nao foi criada tela,
rota, runner, banco, mecanismo de autenticacao ou endpoint paralelo.

`SendAgentTaskCommand` e o contrato .NET compartilhado pelo modulo; serializacao
web do novo campo foi testada. A descoberta MCP e o transporte HTTP reais foram
exercitados por cliente SDK oficial contra Kestrel local, com repository/modelo
controlados. O output schema estatico acompanha todos os novos campos de leitura.
Clientes com schema anterior precisam atualizar sua descoberta antes de enviar
uma ordem limitada; o protocolo nao permite omitir o limite para contornar API antiga.

## Persistencia

Migration incremental `006_agent_task_execution_limit.sql`, embutida pelo mesmo
glob de recursos existente, acrescenta limite, motivo e timestamps nullable e
expande a constraint de estados. Nao reescreve ordens antigas nem inventa motivo
historico. Repository inclui limite no INSERT, deduplicacao, claim e leitura,
e grava motivos/timestamps pelo caminho ja existente.

Migration e consultas foram revisadas e compiladas como recursos. **Nao aplicadas
ou executadas contra SQL Server nesta task**. Os ensaios de ciclo de vida usam o
repository de teste existente, atualizado com os novos campos. Nenhuma conexao,
consulta ou escrita foi feita em banco real; isso limita a prova de SQL.

## Outros limites investigados

- `codex-task.mjs`: sem timeout de duracao; o novo setInterval so emite heartbeat
  e e liberado no sucesso/falha. Uma unica chamada runStreamed, sem retry/replay.
- SDK `@openai/codex-sdk` **0.164.0**, instalado a partir do lockfile: inspecionados
  Thread.runStreamedInternal e CodexExec.run em `dist/index.js`. Encaminham signal
  opcional ao subprocesso e aguardam eventos/exit; nao criam temporizador total.
  O host controla a parada e encerra a arvore de processos pelo caminho existente.
- CLI instalada do mesmo pacote: `codex exec --help` consultado sem iniciar
  modelo/login; nao anuncia opcao de timeout total. O guia confirma retomada por
  sessao e persistencia padrao (ephemeral e opt-in e nao e usado pelo runtime).
  Isso nao e auditoria integral dos limites internos do binario/provedor.
- CodexAccountClient: RPC de conta 30 s; login 600 s (opcoes limitadas a 120/900).
  Sao prazos de autenticacao, fora da duracao das tarefas.
- Cliente GitHub: timeout de 30 s **por chamada HTTP**, nao por turno.
  Persistencia de conclusao tem 10 s; espera de encerramento do processo, 5 s.
  SQL conserva o commandTimeout existente, sem ser usado como duracao da tarefa.
- Compose conserva stop_grace_period=45s para desligamento do container.
  Healthcheck tem prazo proprio, sem cortar turnos. Reinicio forca recuperacao
  tecnica, sem replay. Nenhuma configuracao operacional foi aplicada.
- `evaluate-mcp-agent.mjs` tem prazo de seis minutos somente para avaliacao
  isolada; nao e o executor de ordens AgentTasks e nao foi alterado.
- Limites de volume (mensagem/resposta/fila), cota, conectividade, contexto do
  modelo e falhas internas da CLI/provedor continuam possiveis. Nao sao promessa
  de execucao infinita nem foram homologados com modelo/conta real neste ensaio.

## Verificacoes executadas

Comandos completos, contadores, nomes/resultados e duracoes em `tests.json`.

| Rodada | Resultado |
| --- | --- |
| Suite .NET completa, apos mudanca inicial | 139 aprovados, 4 ignorados, 0 falhas (143 total) |
| .NET dirigida AgentTask/CodexTaskExecutor/McpCompatibility, com subprocesso e publicacao | 47 aprovados, 2 ignorados, 0 falhas (49 total) |
| .NET final AgentTask/CodexTaskExecutor, apos correcao de classificacao de erro de I/O | 24 aprovados, 0 falhas |
| Node final, todos os arquivos `*.test.mjs` do runtime | 26 aprovados, 0 falhas |
| `node --check .../codex-task.mjs` e `git diff --check` | aprovados |

As rodadas se sobrepoem; nao somar seus totais. A suite completa antecede os
ultimos testes adicionados; as rodadas dirigidas verificam as mudancas finais.
Os quatro skips da suite completa sao probe nativo Codex opt-in, dois ensaios
Nginx opt-in e integracao SQL opt-in. Os builds apresentaram warnings nullable
preexistentes em Shared/Central, sem erro de compilacao.

Cobertura: mais de 30 minutos/dois dias simulados sem cancelamento implicito;
limite explicito/validacao/idempotencia; pausa e retomada na mesma thread;
nao herdar limites; cancelamento manual separado de shutdown; erro de I/O apos
expiracao; heartbeat sem alterar progresso/cancelar; falta de contexto; morte
do adaptador e filhos; preservacao de arquivo de checkpoint; falha de publicacao
sem perder resposta; cliente MCP oficial confirma Paused, deduplicacao e retomada.

Uma primeira tentativa da suite ampla foi interrompida pelo agente durante a
atualizacao das expectativas antigas de Interrupted para cancelamento manual;
nao e contada como suite aprovada. A rodada completa posterior acima terminou.
`npm ci` inicialmente falhou ao escrever cache no home somente leitura; repetido
com `--cache /tmp/yeshua-agent-limit-npm`, sem alterar HOME/permissoes/lockfile,
foi aprovado. Nenhuma falha dos testes das rodadas concluidas permanece aberta.

## Publicacao e limites de aceite

Implementacao e verificacoes locais concluidas. Arquivos exatos em `files.txt`.
Sem merge/deploy, migration real, restart de servico, limpeza ou retomada #38/#89.
Esta alteracao local nao modifica o timeout da execucao ja iniciada no servidor.

Commit/push/PR em rascunho permanecem autorizados pelo mecanismo do aplicativo
apos este turno. **Publicacao pelo aplicativo ainda nao verificada**; nao ha
novo SHA ou URL de PR confirmados neste checkpoint. Isso nao e evidencia de
falha/bloqueio da publicacao. Nao foi executado Git de escrita pelo terminal.
