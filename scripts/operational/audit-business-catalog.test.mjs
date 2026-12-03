import test from 'node:test';
import assert from 'node:assert/strict';
import { compareInventory, collectDiscovery, csv } from './audit-business-catalog.mjs';

const inputSchema = { type: 'object', properties: {
  application: { type: 'string' }, query: { type: ['string', 'null'] }, operation: { type: ['string', 'null'] },
  offset: { type: 'integer' }, limit: { type: 'integer' },
}, required: ['application'], additionalProperties: false };
const api = (paths, components = {}) => ({ applications: { Central: { document: { paths, components } } } });
const operation = (id, path = `/items/${id}`, method = 'GET') => ({ id, method, path, requestContentTypes: [] });

test('inventory distinguishes actual omissions, protocol surfaces, explicit exclusions and stale MCP routes', () => {
  const rows = compareInventory(api({ '/found': { get: {} }, '/missing': { get: {} },
    '/oauth/token': { post: {} }, '/excluded': { get: { 'x-yeshua-agent-excluded': true } },
  }), { Central: [operation('found', '/found'), operation('stale', '/stale')] });
  assert.deepEqual(rows.map(row => row.discovery), ['discovered', 'missing', 'protocol_surface', 'explicit_exclusion', 'mcp_only']);
  assert.deepEqual(rows.map(row => row.correction), ['none', 'required', 'none', 'none', 'required']);
  assert.ok(rows.every(row => row.execution === 'not_tested'));
  assert.throws(() => compareInventory(api({}), { Central: [operation('a'), operation('b', '/items/a')] }), /Duplicated MCP route/);
  assert.equal(csv(rows).trimEnd().split('\n').length, 6);
});

test('inventory compares reachable request schemas independently of JSON property order', () => {
  const requestBody = { content: { 'application/json': { schema: { $ref: '#/components/schemas/Input' } } } };
  const inventory = api({ '/items': { post: { requestBody } } }, { schemas: { Input: { type: 'object', properties: { value: { type: 'integer' } } } } });
  const packaged = { Central: { paths: { '/items': { post: { requestBody } } },
    components: { schemas: { Input: { properties: { value: { type: 'integer' } }, type: 'object' } } } } };
  const found = { Central: [{ ...operation('create', '/items', 'POST'), requestContentTypes: ['application/json'] }] };
  assert.equal(compareInventory(inventory, found, packaged)[0].contractDifferences, '');
  packaged.Central.components.schemas.Input.properties.value.type = 'string';
  const mismatch = compareInventory(inventory, found, packaged)[0];
  assert.equal(mismatch.contractDifferences, 'swagger_request_documentation');
  assert.equal(mismatch.correction, 'review_required');
});

function client(mode) {
  const operations = [operation('first'), operation('second'), operation('third')];
  return { tools: [{ name: 'yeshua_business_operations', inputSchema, outputSchema: {} }],
    async rpc(method, params) {
      if (params.name === 'yeshua_business_applications') return { structuredContent: { applications: [{ id: 'Central' }] } };
      assert.equal(method, 'tools/call');
      const args = params.arguments;
      if (args.operation) return { structuredContent: { operations: operations.filter(op => op.id === args.operation), total: 1, offset: 0, limit: 1, next: null } };
      if (args.query) return { structuredContent: { operations: [operations[0]], total: 3, offset: 0, limit: 1, next: null } };
      const offset = args.offset ?? 0;
      return { structuredContent: { operations: mode === 'duplicate' && offset ? [operations[0]] : operations.slice(offset, offset + 2),
        total: operations.length, offset, limit: 2, next: offset ? null : {
          tool: 'yeshua_business_operations', arguments: { application: 'Central', offset: mode === 'wrong-offset' ? 1 : 2, limit: 2 },
        } } };
    } };
}

test('discovery follows server continuations and checks search and exact operation lookup', async () => {
  const result = await collectDiscovery(client());
  assert.equal(result.operations.Central.length, 3);
  assert.equal(result.checks[0].exact, 1);
  assert.deepEqual(result.outputViolations, []);
});

test('discovery stops rather than claiming success for duplicates, invalid continuation or stale input schema', async () => {
  await assert.rejects(collectDiscovery(client('duplicate')), /Duplicate operation/);
  await assert.rejects(collectDiscovery(client('wrong-offset')), /Invalid continuation/);
  const stale = client(); stale.tools = [{ ...stale.tools[0], inputSchema: { properties: { application: {} } } }];
  await assert.rejects(collectDiscovery(stale), /missing query/);
});
