import { Codex } from '@openai/codex-sdk';
import { pathToFileURL } from 'node:url';

export async function executeTask(input, codex, emit) {
  if (!input || typeof input.message !== 'string' || !input.message.trim() ||
      !['observe', 'workspace-write'].includes(input.mode) || typeof input.workspacePath !== 'string') {
    throw new Error('Invalid task protocol input.');
  }
  if (input.executionLimitSeconds != null && (!Number.isInteger(input.executionLimitSeconds)
      || input.executionLimitSeconds < 1 || input.executionLimitSeconds > 4294967)) {
    throw new Error('Invalid executionLimitSeconds.');
  }
  if (input.isContinuation && !input.threadId) throw new Error('Original task conversation is unavailable.');
  const options = {
    workingDirectory: input.workspacePath,
    sandboxMode: input.mode === 'workspace-write' ? 'workspace-write' : 'read-only',
    approvalPolicy: 'never',
    networkAccessEnabled: input.mode === 'workspace-write' && input.allowDevelopmentNetwork === true,
    skipGitRepoCheck: false,
  };
  const thread = input.threadId
    ? codex.resumeThread(input.threadId, options)
    : codex.startThread(options);
  // The host owns the optional execution deadline. This timer only reports liveness;
  // it never cancels a turn and does not imply model/tool progress.
  const heartbeat = setInterval(() => emit({ type: 'heartbeat' }), 15000);
  try {
    emit({ type: 'heartbeat' });
    const { events } = await thread.runStreamed(input.message
      + (input.executionLimitSeconds != null
        ? `\nLimite estruturado desta ordem: ${input.executionLimitSeconds} segundos desde o inicio da execucao. Preserve checkpoints cedo; ao expirar o host pausara esta ordem e aguardara retomada explicita na mesma task.\n`
        : '\nEsta ordem nao tem limite de duracao total. Preserve checkpoints de trabalho e continue ate concluir ou precisar de retomada explicita.\n')
      + '\n\nContexto do ambiente operacional: '
      + 'para investigar consumo de disco do servidor, chame yeshua_storage_usage com {} pelo MCP. '
      + 'A ferramenta le /host-diagnostics/disk-usage.json sem exigir comandos de terminal. '
      + 'Esse relatorio de tamanhos e diretorios vem do host, e somente leitura e atualiza a cada 15 minutos. '
      + 'Confira collectedAtUtc, status, timedOut e truncated antes de concluir. Os escopos se sobrepoem; nao some seus totais. '
      + 'Use yeshua_metrics_query para ocupacao e tendencia atuais. df/du no container nao detalham automaticamente o host. '
      + 'Se o relatorio estiver ausente, antigo ou parcial, informe a limitacao. Limpeza exige ordem explicita. '
      + (input.mode === 'workspace-write'
        ? 'Esta e uma tarefa de desenvolvimento. Leia AGENTS.md, altere somente o necessario e execute verificacoes adequadas. '
          + 'No checkout desta task, use o lancador instalado python3 /opt/yeshua-private/credentials.py studio --target <aplicativo> --studio-mode codegen para gerar codigo, mesmo se a branch for antiga. '
          + 'Para migrations explicitamente autorizadas, confirme o destino e use o mesmo comando com --studio-mode database; isso tambem projeta autorizacoes na Central. '
          + 'A configuracao SQL e fornecida pelo ambiente privado do agente, sem ler credentials.json. Nao imprima nem grave YESHUA_AGENT_STUDIO_CONNECTIONS_JSON ou conexoes. '
          + 'O comando codegen nao acessa SQL. Executar sem esse modo nao substitui uma autorizacao para alterar o banco. '
          + 'Conclua a implementacao e as verificacoes na branch preparada para esta task. '
          + 'Commit, push e criacao/atualizacao de PR em rascunho estao autorizados pelo mecanismo do aplicativo, '
          + 'quando a publicacao estiver habilitada; o aplicativo executa essa etapa depois que este turno termina. '
          + 'A protecao de .git restringe somente comandos Git de escrita pelo terminal do agente, nao a publicacao pelo aplicativo. '
          + 'Nao execute git commit, git push, merge ou deploy pelo terminal nem contorne a protecao de .git. '
          + 'Nao trate o fim do turno como confirmacao de publicacao: informe URL de PR somente com evidencia verificada. '
          + 'Sem confirmacao, informe que a publicacao pelo aplicativo ainda nao foi verificada; nao presuma falha ou bloqueio. '
          + 'Informe os arquivos alterados e os testes realmente executados. Uma falha de teste deve ser informada com clareza. '
        : 'Esta e uma tarefa de consulta. Nao altere fontes, Git ou configuracoes. '));
    let response = '';
    let completed = false;
    let confirmedThread = false;
    let currentThreadId = input.threadId;
    let lastProgress = 0;
    const limit = Math.min(Math.max(input.maxResponseChars ?? 64000, 1), 256000);
    for await (const event of events) {
      if (event.type === 'thread.started') {
        if (!event.thread_id || (currentThreadId && currentThreadId !== event.thread_id)) {
          throw new Error('Codex conversation context is unavailable.');
        }
        currentThreadId = event.thread_id;
        confirmedThread = true;
        emit({ type: 'progress', threadId: event.thread_id, description: 'Conversa do Codex iniciada.' });
      } else if (event.type === 'item.completed' && event.item.type === 'agent_message') {
        response = event.item.text.slice(0, limit);
      } else if (event.type === 'turn.completed') {
        completed = true;
      } else if (event.type === 'turn.failed' || event.type === 'error') {
        throw new Error('Codex did not complete the turn.');
      } else if (event.type === 'item.started' && Date.now() - lastProgress > 1000) {
        lastProgress = Date.now();
        emit({ type: 'progress', description: 'Codex trabalhando na tarefa.' });
      }
    }
    if (!completed || !confirmedThread) throw new Error('Incomplete Codex turn or unconfirmed conversation.');
    const result = { type: 'result', success: true, response: response || 'Tarefa concluida sem resposta textual.' };
    emit(result);
    return result;
  } finally {
    clearInterval(heartbeat);
  }
}

export function codexConfiguration(input, environment = process.env) {
  const config = {
    model_reasoning_effort: 'xhigh',
    ...(input.chatGptAuthentication
      ? { forced_login_method: 'chatgpt', cli_auth_credentials_store: 'file' } : {}),
  };
  if (environment.OPERATIONAL_INTELLIGENCE_MCP_URL) {
    config.mcp_servers = {
      yeshua_operational: {
        url: environment.OPERATIONAL_INTELLIGENCE_MCP_URL,
        enabled_tools: [
          'yeshua_health', 'yeshua_database_select', 'yeshua_errors_query', 'yeshua_logs_query',
          'yeshua_logs_source_context', 'yeshua_traces_query', 'yeshua_metrics_query', 'yeshua_source_search',
          'yeshua_storage_usage',
        ],
      },
    };
  }
  return config;
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  try {
    let raw = '';
    for await (const chunk of process.stdin) {
      raw += chunk;
      if (raw.length > 400000) throw new Error('Task input too large.');
    }
    const input = JSON.parse(raw);
    const codex = new Codex({
      config: codexConfiguration(input),
      ...(process.env.CODEX_BINARY_PATH ? { codexPathOverride: process.env.CODEX_BINARY_PATH } : {}),
    });
    await executeTask(input, codex, event => process.stdout.write(`${JSON.stringify(event)}\n`));
  } catch {
    process.stdout.write(`${JSON.stringify({ type: 'result', success: false, stopReason: 'RuntimeInterruption', response: 'Interrupcao tecnica do Codex. Contexto e workspace preservados; confira autenticacao, conversa e limites da conta antes de solicitar retomada explicita. Nenhuma repeticao automatica foi iniciada.' })}\n`);
    process.exitCode = 1;
  }
}
