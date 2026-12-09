import test from 'node:test';
import assert from 'node:assert/strict';
import { executeTask, codexConfiguration } from './codex-task.mjs';

const input = { message: 'Confira a arquitetura.', mode: 'observe', workspacePath: '/workspace/project', maxResponseChars: 100 };

function runtime(events) {
  const calls = [];
  const thread = { async runStreamed(message) {
    calls.push({ message });
    return { events: (async function* () { yield* events; })() };
  } };
  return {
    calls,
    startThread(options) { calls.push({ start: options }); return thread; },
    resumeThread(threadId, options) { calls.push({ resume: threadId, options }); return thread; },
  };
}

test('creates read-only conversation and emits bounded answer without command payloads', async () => {
  const codex = runtime([
    { type: 'thread.started', thread_id: 'thread-1' },
    { type: 'item.started', item: { type: 'command_execution', command: 'sensitive-command' } },
    { type: 'item.completed', item: { type: 'agent_message', text: 'a'.repeat(200) } },
    { type: 'turn.completed' },
  ]);
  const emitted = [];
  const result = await executeTask(input, codex, event => emitted.push(event));
  assert.equal(codex.calls[0].start.sandboxMode, 'read-only');
  assert.equal(codex.calls[0].start.approvalPolicy, 'never');
  assert.equal(codex.calls[0].start.networkAccessEnabled, false);
  assert.equal(codex.calls[0].start.skipGitRepoCheck, false);
  assert.ok(codex.calls[1].message.startsWith(input.message));
  assert.ok(codex.calls[1].message.includes('/host-diagnostics/disk-usage.json'));
  assert.ok(codex.calls[1].message.includes('yeshua_storage_usage'));
  assert.ok(codex.calls[1].message.includes('nao some seus totais'));
  assert.equal(result.response.length, 100);
  assert.equal(emitted.find(event => event.type === 'progress').threadId, 'thread-1');
  assert.equal(JSON.stringify(emitted).includes('sensitive-command'), false);
});

test('continues the exact thread using the requested bounded workspace mode', async () => {
  const codex = runtime([
    { type: 'thread.started', thread_id: 'thread-existing' },
    { type: 'item.completed', item: { type: 'agent_message', text: 'Pronto.' } },
    { type: 'turn.completed' },
  ]);
  await executeTask({ ...input, mode: 'workspace-write', threadId: 'thread-existing' }, codex, () => {});
  assert.equal(codex.calls[0].resume, 'thread-existing');
  assert.equal(codex.calls[0].options.sandboxMode, 'workspace-write');
  assert.equal(codex.calls.length, 2);
});

test('development networking requires server opt-in and never changes observe', async () => {
  for (const [mode, allowDevelopmentNetwork, expected] of [
    ['workspace-write', true, true], ['workspace-write', false, false],
    ['workspace-write', 'true', false], ['observe', true, false],
  ]) {
    const codex = runtime([
      { type: 'thread.started', thread_id: 'fixture' }, { type: 'turn.completed' },
    ]);
    await executeTask({ ...input, mode, allowDevelopmentNetwork }, codex, () => {});
    assert.equal(codex.calls[0].start.networkAccessEnabled, expected);
    assert.equal(codex.calls[0].start.approvalPolicy, 'never');
    if (mode === 'workspace-write') assert.ok(codex.calls[1].message.includes('Nao execute git commit'));
    if (mode === 'workspace-write') {
      assert.ok(codex.calls[1].message.includes('credentials.py studio --target'));
      assert.ok(codex.calls[1].message.includes('migrations explicitamente autorizadas'));
      assert.ok(codex.calls[1].message.includes('sem ler credentials.json'));
    } else {
      assert.equal(codex.calls[1].message.includes('credentials.py studio'), false);
    }
  }
});

test('development authorizes application publication without permitting Git protection bypass or claiming success', async () => {
  const codex = runtime([
    { type: 'thread.started', thread_id: 'publication-contract' }, { type: 'turn.completed' },
  ]);
  await executeTask({ ...input, mode: 'workspace-write' }, codex, () => {});
  const prompt = codex.calls[1].message;
  assert.ok(prompt.includes('Commit, push e criacao/atualizacao de PR em rascunho estao autorizados pelo mecanismo do aplicativo'));
  assert.ok(prompt.includes('quando a publicacao estiver habilitada'));
  assert.ok(prompt.includes('depois que este turno termina'));
  assert.ok(prompt.includes('nao a publicacao pelo aplicativo'));
  assert.ok(prompt.includes('Nao execute git commit, git push, merge ou deploy pelo terminal'));
  assert.ok(prompt.includes('nem contorne a protecao de .git'));
  assert.ok(prompt.includes('informe URL de PR somente com evidencia verificada'));
  assert.ok(prompt.includes('nao presuma falha ou bloqueio'));
});

test('continuation without the original conversation is blocked before starting any thread', async () => {
  const codex = runtime([]);
  await assert.rejects(executeTask({ ...input, isContinuation: true }, codex, () => {}), /Original task/);
  assert.deepEqual(codex.calls, []);
});

test('a resumed conversation must be confirmed before returning success', async () => {
  const codex = runtime([{ type: 'turn.completed' }]);
  await assert.rejects(executeTask({ ...input, threadId: 'original' }, codex, () => {}), /unconfirmed/);
  assert.equal(codex.calls.some(call => call.start), false);
});

test('ChatGPT authentication is forced and the agent cannot invoke its own authentication tools', () => {
  const config = codexConfiguration({ chatGptAuthentication: true }, { OPERATIONAL_INTELLIGENCE_MCP_URL: 'http://127.0.0.1:5729/mcp' });
  assert.equal(config.forced_login_method, 'chatgpt');
  assert.equal(config.cli_auth_credentials_store, 'file');
  assert.ok(config.mcp_servers.yeshua_operational.enabled_tools.includes('yeshua_storage_usage'));
  assert.equal(config.mcp_servers.yeshua_operational.enabled_tools.some(name => /codex_auth|codex_status|task_send|restart/.test(name)), false);
});

test('failure never retries or replaces a missing conversation', async () => {
  const codex = runtime([{ type: 'turn.failed', error: { message: 'secret detail' } }]);
  const emitted = [];
  await assert.rejects(executeTask({ ...input, threadId: 'gone' }, codex, event => emitted.push(event)), /did not complete/);
  assert.equal(codex.calls.length, 2);
  assert.equal(JSON.stringify(emitted).includes('secret detail'), false);
});

test('rejects unrestricted sandbox requests and incomplete turns', async () => {
  await assert.rejects(executeTask({ ...input, mode: 'full-access' }, runtime([]), () => {}), /Invalid/);
  await assert.rejects(executeTask(input, runtime([]), () => {}), /Incomplete/);
});

test('a resumed task cannot silently switch to another conversation', async () => {
  const codex = runtime([{ type: 'thread.started', thread_id: 'unexpected-new-thread' }]);
  const emitted = [];
  await assert.rejects(executeTask({ ...input, threadId: 'expected-thread' }, codex, event => emitted.push(event)), /context is unavailable/);
  assert.deepEqual(emitted, [{ type: 'heartbeat' }]);
});

test('even a new task cannot replace its first confirmed conversation', async () => {
  const codex = runtime([
    { type: 'thread.started', thread_id: 'original' },
    { type: 'thread.started', thread_id: 'replacement' },
  ]);
  await assert.rejects(executeTask(input, codex, () => {}), /context is unavailable/);
});

test('extra-high reasoning is supplied in both authentication modes without changing the model', () => {
  for (const chatGptAuthentication of [false, true]) {
    const config = codexConfiguration({ chatGptAuthentication }, {});
    assert.equal(config.model_reasoning_effort, 'xhigh');
    assert.equal('model' in config, false);
  }
});

test('only a valid structured per-order limit is conveyed to Codex; no implicit deadline', async () => {
  for (const executionLimitSeconds of [undefined, null, 60]) {
    const codex = runtime([{ type: 'thread.started', thread_id: 'limited' }, { type: 'turn.completed' }]);
    await executeTask({ ...input, executionLimitSeconds }, codex, () => {});
    const prompt = codex.calls[1].message;
    assert.ok(prompt.includes(executionLimitSeconds == null
      ? 'nao tem limite de duracao total' : 'Limite estruturado desta ordem: 60 segundos'));
  }
  for (const executionLimitSeconds of [0, -1, 1.5, '60', true, 4294968]) {
    const codex = runtime([]);
    await assert.rejects(executeTask({ ...input, executionLimitSeconds }, codex, () => {}), /Invalid executionLimit/);
    assert.deepEqual(codex.calls, []);
  }
});

test('heartbeat continues during long silent work without cancelling or replaying and stops after completion', async t => {
  t.mock.timers.enable({ apis: ['setInterval'] });
  let release;
  const waiting = new Promise(resolve => { release = resolve; });
  let calls = 0;
  const thread = { async runStreamed() {
    calls++;
    return { events: (async function* () {
      yield { type: 'thread.started', thread_id: 'silent-work' };
      await waiting;
      yield { type: 'turn.completed' };
    })() };
  } };
  const emitted = [];
  const working = executeTask(input, { startThread: () => thread }, event => emitted.push(event));
  t.mock.timers.tick(2 * 60 * 60 * 1000);
  assert.ok(emitted.filter(event => event.type === 'heartbeat').length > 1);
  assert.equal(emitted.some(event => event.type === 'result'), false);
  assert.equal(calls, 1);
  release();
  await working;
  const count = emitted.length;
  t.mock.timers.tick(60000);
  assert.equal(emitted.length, count);
});

test('heartbeat timer is disposed after a technical interruption without a retry', async t => {
  t.mock.timers.enable({ apis: ['setInterval'] });
  const emitted = [];
  const codex = runtime([{ type: 'thread.started', thread_id: 'same-thread' }, { type: 'turn.failed' }]);
  await assert.rejects(executeTask(input, codex, event => emitted.push(event)), /did not complete/);
  const count = emitted.length;
  t.mock.timers.tick(60000);
  assert.equal(emitted.length, count);
  assert.equal(codex.calls.length, 2);
});
