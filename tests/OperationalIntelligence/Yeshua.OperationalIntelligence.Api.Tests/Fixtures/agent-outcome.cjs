let raw = '';
process.stdin.on('data', chunk => { raw += chunk; });
process.stdin.on('end', () => {
  const input = JSON.parse(raw);
  if (input.executionLimitSeconds !== 60) process.exit(9);
  process.stdout.write(JSON.stringify({ type: 'progress', threadId: 'original-thread', description: 'Checkpoint' }) + '\n');
  process.stdout.write(JSON.stringify({ type: 'heartbeat' }) + '\n');
  const success = input.message === 'complete';
  process.stdout.write(JSON.stringify({ type: 'result', success, response: success ? 'Completed turn evidence' : 'Runtime interrupted' }) + '\n');
  process.exitCode = success ? 0 : 1;
});
