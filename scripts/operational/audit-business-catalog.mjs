#!/usr/bin/env node
// Read-only contract inventory. Business operations are never executed here.
import { readFile, writeFile, mkdir } from 'node:fs/promises';
import { resolve, join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { createHash } from 'node:crypto';
import { McpClient, validate } from './validate-mcp.mjs';

const methods = new Set(['get', 'post', 'put', 'patch', 'delete', 'head', 'options', 'trace']);
const protocolRoutes = new Set([
  'GET /.well-known/oauth-protected-resource/operational/mcp',
  'GET /oauth/authorize', 'POST /oauth/authorize', 'POST /oauth/token',
  'POST /yapi/agents/execute', 'GET /yapi/agents/grants', 'POST /yapi/agents/revoke',
]);
const key = (method, path) => `${method.toUpperCase()} ${path}`;
const media = content => Object.keys(content ?? {}).sort().join(',');
function stable(value) {
  if (Array.isArray(value)) return value.map(stable);
  if (value && typeof value === 'object') return Object.fromEntries(Object.keys(value).sort().map(key => [key, stable(value[key])]));
  return value;
}
function requestContract(operation, document) {
  const root = { requestBody: operation.requestBody ?? null, parameters: operation.parameters ?? [] }, schemas = {};
  function visit(value) {
    if (Array.isArray(value)) { value.forEach(visit); return; }
    if (!value || typeof value !== 'object') return;
    const ref = value.$ref;
    if (ref?.startsWith('#/components/schemas/')) {
      const name = ref.slice('#/components/schemas/'.length).replaceAll('~1', '/').replaceAll('~0', '~');
      if (!(name in schemas)) { schemas[name] = document.components.schemas[name]; visit(schemas[name]); }
    }
    Object.values(value).forEach(visit);
  }
  visit(root);
  return JSON.stringify(stable({ root, schemas }));
}

export function compareInventory(inventory, discovered, packaged = {}) {
  const rows = [];
  for (const [application, source] of Object.entries(inventory.applications)) {
    const operations = discovered[application] ?? [];
    const index = new Map();
    for (const operation of operations) {
      const route = key(operation.method, operation.path);
      if (index.has(route)) throw new Error(`Duplicated MCP route: ${application} ${route}`);
      index.set(route, operation);
    }
    const apiRoutes = new Set();
    for (const [path, item] of Object.entries(source.document.paths)) {
      for (const [method, api] of Object.entries(item)) {
        if (!methods.has(method)) continue;
        const route = key(method, path); apiRoutes.add(route);
        const mcp = index.get(route);
        const intentional = !mcp && application === 'Central' && protocolRoutes.has(route);
        const explicit = !mcp && api['x-yeshua-agent-excluded'] === true;
        const differences = [];
        const built = packaged[application]?.paths?.[path]?.[method];
        if (mcp && media(api.requestBody?.content) !== [...(mcp.requestContentTypes ?? [])].sort().join(',')) differences.push('request_content_types');
        if (built && requestContract(api, source.document) !== requestContract(built, packaged[application])) differences.push('swagger_request_documentation');
        const row = {
          application, apiOperationId: api.operationId ?? '', operation: mcp?.id ?? '', method: method.toUpperCase(), path,
          discovery: mcp ? 'discovered' : intentional ? 'protocol_surface' : explicit ? 'explicit_exclusion' : 'missing',
          contractDifferences: differences.join(';'), execution: 'not_tested', httpStatus: '', outcome: '',
          evidence: `api-runtime-inventory.json:${application}:${route}`,
          reason: intentional ? 'OAuth/session protocol and MCP broker; not an application operation. Catalog is built with OAuth disabled. Generic dispatch here would re-enter the authentication/broker.'
            : explicit ? 'Explicit x-yeshua-agent-excluded marker.'
            : !mcp ? 'Published API operation missing from MCP.'
            : method === 'get' ? 'Requires a bounded authorized business context before execution; GET alone is not proof of no side effects.'
            : 'No production mutation or operation with unverified effects is executed by the inventory.',
          correction: !mcp && !intentional && !explicit ? 'required' : differences.length ? 'review_required' : 'none',
        };
        rows.push(row);
      }
    }
    for (const operation of operations) {
      if (!apiRoutes.has(key(operation.method, operation.path))) rows.push({
        application, apiOperationId: '', operation: operation.id, method: operation.method, path: operation.path,
        discovery: 'mcp_only', contractDifferences: '', execution: 'not_tested', httpStatus: '', outcome: '',
        evidence: `mcp-catalog.json:${application}:${operation.id}`, reason: 'MCP advertises a route absent from the running API Swagger.', correction: 'required',
      });
    }
  }
  return rows;
}

export async function collectDiscovery(client) {
  const tool = client.tools.find(t => t.name === 'yeshua_business_operations');
  if (!tool) throw new Error('Business discovery tool missing.');
  for (const name of ['application', 'query', 'operation', 'offset', 'limit']) {
    if (!tool.inputSchema.properties?.[name]) throw new Error(`Published input schema is missing ${name}.`);
  }
  const applications = (await client.rpc('tools/call', { name: 'yeshua_business_applications', arguments: {} })).structuredContent.applications;
  const operations = {}, checks = [], outputViolations = [];
  async function call(arguments_) {
    validate(tool.inputSchema, arguments_);
    const result = await client.rpc('tools/call', { name: tool.name, arguments: arguments_ });
    if (result.isError || !result.structuredContent) throw new Error('Discovery failed.');
    try { validate(tool.outputSchema, result.structuredContent); }
    catch (error) { outputViolations.push({ application: arguments_.application, error: error.message }); }
    return result.structuredContent;
  }
  for (const { id: application } of applications) {
    const found = [], ids = new Set(); let arguments_ = { application, limit: 50 }; let total;
    for (let page = 0; page < 1000; page++) {
      const data = await call(arguments_); total ??= data.total;
      if (total !== data.total || data.offset !== arguments_.offset && !(data.offset === 0 && arguments_.offset === undefined)) throw new Error('Inconsistent discovery page.');
      for (const op of data.operations) {
        if (ids.has(op.id)) throw new Error(`Duplicate operation: ${op.id}`);
        ids.add(op.id); found.push(op);
      }
      if (!data.next) break;
      if (data.next.tool !== tool.name || data.next.arguments.offset !== found.length) throw new Error('Invalid continuation.');
      arguments_ = data.next.arguments;
    }
    if (found.length !== total) throw new Error(`Incomplete application: ${application}`);
    operations[application] = found;
    const search = await call({ application, query: 'GET', limit: 1 });
    let exact = null;
    if (search.operations.length) {
      exact = await call({ application, operation: search.operations[0].id, limit: 1 });
      if (exact.total !== 1 || exact.operations[0].id !== search.operations[0].id) throw new Error('Exact discovery mismatch.');
    }
    checks.push({ application, total, discovered: found.length, search: search.total, exact: exact?.total ?? 0 });
    console.log(`${application}: ${found.length}/${total} contracts; search and exact lookup checked`);
  }
  return { operations, checks, outputViolations };
}

export function csv(rows) {
  const fields = ['application', 'apiOperationId', 'operation', 'method', 'path', 'discovery', 'contractDifferences', 'execution', 'httpStatus', 'outcome', 'evidence', 'reason', 'correction'];
  const quote = value => `"${String(value ?? '').replaceAll('"', '""')}"`;
  return fields.join(',') + '\n' + rows.map(row => fields.map(field => quote(row[field])).join(',')).join('\n') + '\n';
}

if (process.argv[1] && import.meta.url === pathToFileURL(resolve(process.argv[1])).href) {
  const args = {};
  for (let i = 2; i < process.argv.length; i += 2) args[process.argv[i]] = process.argv[i + 1];
  if (!args['--api-inventory'] || !args['--output']) throw new Error('Use --api-inventory <file> --output <directory>.');
  const directory = resolve(args['--output']); await mkdir(directory, { recursive: true });
  const inventory = JSON.parse((await readFile(args['--api-inventory'], 'utf8')).replace(/^\uFEFF/, ''));
  const client = await new McpClient(args['--public-url'] ?? 'https://playsis.com.br/operational/mcp').connect();
  const discovery = await collectDiscovery(client);
  const packaged = {};
  for (const app of Object.keys(inventory.applications)) packaged[app] = JSON.parse(await readFile(new URL(`../../src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Shared/Custon/BusinessMcp/Catalog/${app}.openapi.json`, import.meta.url), 'utf8'));
  const rows = compareInventory(inventory, discovery.operations, packaged);
  await writeFile(join(directory, 'mcp-catalog.json'), JSON.stringify(discovery.operations));
  await writeFile(join(directory, 'matrix.csv'), csv(rows));
  const summary = { checkedAtUtc: new Date().toISOString(), endpoint: client.url,
    apiEvidenceSha256: createHash('sha256').update(JSON.stringify(inventory)).digest('hex'),
    checks: discovery.checks, totalApi: rows.filter(r => r.discovery !== 'mcp_only').length,
    discovered: rows.filter(r => r.discovery === 'discovered').length,
    protocolSurface: rows.filter(r => r.discovery === 'protocol_surface').length,
    divergences: rows.filter(r => ['required', 'review_required'].includes(r.correction)),
    outputViolations: discovery.outputViolations, calls: client.calls };
  await writeFile(join(directory, 'report.json'), JSON.stringify(summary, null, 2));
  console.log(JSON.stringify({ totalApi: summary.totalApi, discovered: summary.discovered, protocolSurface: summary.protocolSurface, divergences: summary.divergences.length, outputViolations: summary.outputViolations.length }));
}
