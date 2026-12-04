const assert = require('node:assert/strict');
const fs = require('node:fs');
const http = require('node:http');
const path = require('node:path');
const { chromium } = require('playwright');
const root = path.resolve(__dirname, '../../../src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Front/wwwroot');
const output = path.resolve(__dirname, '../../../docs/operational/evidencias/issue-89/front-diagnostic.json');
const jwt = user => 'fixture.' + Buffer.from(JSON.stringify({ tenantId: 2, nameid: String(user), tokenOrigin: 'Central',
    application: 'Central', userCatalogs: 'Central', exp: Math.floor(Date.now() / 1000) + 3600 })).toString('base64url') + '.SECRET_SIGNATURE';
let server, browser, ready = false, failTelemetry = false, session, held, holdNext = false;
const events = [], business = [], controls = [], results = [];
function check(name, action) { action(); results.push({ name, passed: true }); }
(async () => {
    server = http.createServer(async (req, res) => {
        const url = new URL(req.url, 'http://localhost'), endpoint = url.pathname;
        const reply = (value, status = 200, headers = {}) => { res.writeHead(status, { 'Content-Type': 'application/json', ...headers }); res.end(JSON.stringify(value)); };
        if (endpoint === '/fixture') {
            res.setHeader('Content-Type', 'text/html; charset=utf-8');
            res.end(`<!doctype html><html><head><style>.hidden,[hidden]{display:none!important}</style></head><body>
            <button id="help">Ajuda</button><button id="detail">Detalhar</button><button id="navigate">Outra tela</button>
            <section id="crud-container"><h1>Sessões</h1><section id="form-container" hidden><textarea id="clinical">SECRET_CLINICAL</textarea><input type="password" value="SECRET_PASSWORD"></section></section>
            <script>window.environments={authenticationApi:'/apps/central/yapi',urlApi:'/apps/central/yapi'};
            window.yeshuaActiveApplication={application:'Central',title:'Central'};window.yeshuaHelpModule={application:'Central',name:'Administracao'};
            window.yeshuaFront={crud:{state:{metadata:{entityName:'Sessoes',entityDescription:'Sessões',formFields:[{id:'Prontuario',classification:'NeverCapture'}]},currentAction:'Search',currentRecord:{id:9,prontuario:'SECRET_RECORD'}}}};</script>
            <script type="module">
            import * as diagnostic from '/spa/scripts/diagnostic-session.js?v=20261203-diag01';
            import {apiFetch} from '/spa/scripts/ServicesGlobal/apiFetch.js';
            import {openHelpPanel} from '/spa/scripts/help-panel.js';
            import {handleRouting} from '/spa/scripts/router.js';
            window.diagnostic=diagnostic;window.apiFetch=apiFetch;
            document.getElementById('help').onclick=openHelpPanel;
            document.getElementById('detail').onclick=async()=>{
                const action=diagnostic.recordDiagnosticAction('Detail',{entity:'Sessoes',recordId:9});
                const response=await apiFetch('/apps/central/yapi/Sessoes/ReadSessoes?token=SECRET_QUERY',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({id:9,payload:'SECRET_PAYLOAD'}),diagnosticActionId:action});
                const result=await response.json();document.getElementById('clinical').value=result.data.items[0].prontuario;
                diagnostic.recordDiagnosticVisual(document.getElementById('form-container'),{entity:'Sessoes',recordId:9,causationEventId:action});
                window.detailDone=(window.detailDone||0)+1;
            };
            window.yeshuaExtensions={pages:{'diagnostic-next':async()=>{window.yeshuaFront.crud.state.metadata.entityName='OutraTela';window.yeshuaFront.crud.state.metadata.entityDescription='Outra tela';}}};
            document.getElementById('navigate').onclick=()=>handleRouting('#diagnostic-next');window.fixtureReady=true;
            </script></body></html>`); return;
        }
        if (endpoint.endsWith('/applications.json')) return reply([{ application: 'Central', title: 'Central', apiBasePath: '/apps/central/yapi' }]);
        if (endpoint === '/apps/central/yapi/version') return reply({ version: '1.0.40+fixture' });
        if (endpoint.startsWith('/apps/central/yapi/')) {
            let text = ''; for await (const chunk of req) text += chunk;
            const body = text ? JSON.parse(text) : {};
            if (endpoint.includes('Sessoes/ReadSessoes')) {
                business.push({ session: req.headers['x-yeshua-diagnostic-session'], revision: req.headers['x-yeshua-diagnostic-revision'] });
                const finish = () => reply({ data: { items: [{ id: 9, prontuario: 'SECRET_RETURNED_RECORD' }] } }, 200,
                    { 'X-Yeshua-Diagnostic-Applied': 'true', 'X-Yeshua-Trace-Id': 'a'.repeat(32),
                        'X-Yeshua-Root-Operation-Id': 'root-fixture', 'X-Yeshua-Operation-Id': 'operation-fixture', 'X-Yeshua-Execution-Id': 'execution-fixture' });
                if (holdNext) { holdNext = false; held = finish; } else finish(); return;
            }
            controls.push(endpoint);
            if (endpoint.includes('PrepararChamadoSuporte')) return reply({ chamadoId: body.chamadoId, aberto: false });
            if (endpoint.includes('IniciarDiagnosticoChamado')) session = { id: body.diagnosticSessionId, chamadoId: body.chamadoId,
                application: 'Central', tenantId: 2, userId: 7, policyRevision: 'b'.repeat(32), status: 'Preparing',
                startedAtUtc: new Date().toISOString(), expiresAtUtc: new Date(Date.now() + 600000).toISOString(), readiness: [] };
            if (endpoint.includes('ConsultarDiagnosticoChamado')) {
                session.readiness = ['API', 'Worker', 'Collector', 'Loki', 'Tempo'].map(layer => ({ layer, ready: ready || layer !== 'Tempo', evidence: 'Fixture' }));
                if (['Preparing', 'Ready'].includes(session.status)) session.status = ready ? 'Ready' : 'Preparing';
            }
            if (endpoint.includes('IniciarDemonstracaoChamado')) session.status = 'Recording';
            if (endpoint.includes('EncerrarDiagnosticoChamado')) { session.status = 'Draining'; session.stoppedAtUtc = new Date().toISOString(); }
            if (endpoint.includes('RegistrarEventosDiagnosticoChamado')) {
                if (failTelemetry) return reply({}, 503);
                const batch = JSON.parse(body.eventosJson); for (const event of batch) if (!events.some(existing => existing.id === event.id)) events.push(event);
            }
            return reply({ sessaoJson: JSON.stringify(session), manifestoJson: '' });
        }
        const file = path.resolve(root, '.' + endpoint);
        if (!file.startsWith(root + path.sep) || !fs.existsSync(file) || !fs.statSync(file).isFile()) { res.writeHead(404).end(); return; }
        res.setHeader('Content-Type', file.endsWith('.js') ? 'text/javascript; charset=utf-8' : 'text/html; charset=utf-8');
        res.end(fs.readFileSync(file));
    });
    await new Promise(resolve => server.listen(0, '127.0.0.1', resolve));
    browser = await chromium.launch({ headless: true });
    const context = await browser.newContext();
    await context.addInitScript(token => localStorage.setItem('token', token), jwt(7));
    const page = await context.newPage();
    await page.goto(`http://127.0.0.1:${server.address().port}/fixture#dashboard`);
    await page.waitForFunction(() => window.fixtureReady);
    await page.evaluate(async () => { await apiFetch('/apps/central/yapi/Sessoes/ReadSessoes', { method: 'POST' }); });
    check('normal path performs only its business request and sends no diagnostic header', () => {
        assert.equal(business.length, 1); assert.equal(controls.length, 0); assert.equal(business[0].session, undefined);
    });
    await page.click('#help'); await page.click('#support-diagnostic-prepare');
    await page.waitForFunction(() => diagnostic.diagnosticState()?.session.status === 'Preparing');
    check('partial readiness identifies Tempo and prevents demonstration', () => { assert.equal(session.status, 'Preparing'); });
    assert(await page.locator('#support-diagnostic-start').isHidden());
    await assert.rejects(page.evaluate(() => diagnostic.startDiagnostic()));
    ready = true; await page.click('#support-diagnostic-check');
    await page.waitForFunction(() => diagnostic.diagnosticState()?.session.status === 'Ready');
    await page.click('#support-diagnostic-start');
    await page.waitForFunction(() => diagnostic.diagnosticState()?.session.status === 'Recording');
    await page.click('.support-close'); await page.click('#detail');
    await page.waitForFunction(() => window.detailDone === 1);
    await page.evaluate(() => diagnostic.flushDiagnosticEvents());
    check('HTTP 200 and the hidden visual result are captured with an explicit semantic cause', () => {
        const action = events.find(event => event.action === 'Detail');
        const request = events.find(event => event.kind === 'Http'); const visual = events.find(event => event.kind === 'Visual');
        assert(action); assert.equal(request.status, 200); assert.equal(request.traceId, 'a'.repeat(32));
        assert.equal(visual.visible, false); assert.equal(request.causationEventId, action.id); assert.equal(visual.causationEventId, action.id);
        assert.equal(request.version, '1.0.40'); assert.equal(action.module, 'Administracao');
        assert.equal(action.fields[0].classification, 'NeverCapture');
    });
    assert(await page.locator('#form-container').isHidden());
    await page.click('#navigate'); await page.waitForFunction(() => window.yeshuaFront.crud.state.metadata.entityName === 'OutraTela');
    await page.evaluate(() => diagnostic.flushDiagnosticEvents());
    check('SPA navigation remains correlated in the same tab', () => { assert(events.some(event => event.kind === 'Navigation' && event.screen === 'OutraTela')); });
    await page.reload(); await page.waitForFunction(() => window.fixtureReady);
    assert.equal(await page.evaluate(() => diagnostic.diagnosticState()?.session.status), 'Recording');
    const other = await context.newPage(); await other.goto(`http://127.0.0.1:${server.address().port}/fixture#dashboard`);
    await other.waitForFunction(() => window.fixtureReady);
    assert.equal(await other.evaluate(() => diagnostic.diagnosticState()), null); await other.close();
    results.push({ name: 'session survives reload and is absent from a separate tab', passed: true });
    await page.evaluate(() => { setTimeout(() => { throw new Error('SECRET_SCRIPT_ERROR'); }, 0); Promise.reject(new Error('SECRET_REJECTION')); });
    await page.waitForTimeout(100); await page.evaluate(() => diagnostic.flushDiagnosticEvents());
    check('global errors and rejections are codes only', () => { assert(events.some(event => event.action === 'ScriptError')); assert(events.some(event => event.action === 'UnhandledRejection')); });
    failTelemetry = true; await page.click('#detail'); await page.waitForFunction(() => window.detailDone === 1);
    await page.evaluate(() => diagnostic.flushDiagnosticEvents());
    check('capture failure preserves HTTP 200 and the application action result', () => { assert.equal(business.at(-1).session, session.id); });
    failTelemetry = false; await page.evaluate(() => diagnostic.flushDiagnosticEvents());
    await page.evaluate(() => {
        window.metadataBackup = window.yeshuaFront.crud.state.metadata;
        window.yeshuaFront.crud.state.metadata = new Proxy(window.metadataBackup, { get(target, key) {
            if (key === 'entityName') throw new Error('SECRET_CAPTURE_FAILURE'); return Reflect.get(target, key);
        } });
    });
    await page.click('#detail'); await page.waitForFunction(() => window.detailDone === 2);
    await page.evaluate(() => { window.yeshuaFront.crud.state.metadata = window.metadataBackup; });
    await page.evaluate(() => diagnostic.flushDiagnosticEvents());
    check('a synchronous context-provider failure also preserves the application result', () => {
        assert.equal(business.at(-1).session, undefined); assert(events.some(event => event.errorCode === 'CaptureGap'));
    });
    holdNext = true;
    await page.evaluate(() => { window.pendingBusiness = apiFetch('/apps/central/yapi/Sessoes/ReadSessoes', { method: 'POST' }); });
    while (!held) await new Promise(resolve => setTimeout(resolve, 10));
    await page.click('#help'); await page.click('#support-diagnostic-stop');
    await page.waitForFunction(() => diagnostic.diagnosticState()?.session.status === 'Draining');
    held(); held = null; await page.evaluate(async () => { await window.pendingBusiness; await diagnostic.flushDiagnosticEvents(); });
    const count = events.length;
    await page.evaluate(async () => { diagnostic.recordDiagnosticAction('Detail'); await apiFetch('/apps/central/yapi/Sessoes/ReadSessoes', { method: 'POST' }); await diagnostic.flushDiagnosticEvents(); });
    check('draining keeps the admitted request and does not admit new actions or requests', () => {
        assert(events.some(event => event.kind === 'Http' && Date.parse(event.timestamp) <= Date.parse(session.stoppedAtUtc)));
        assert.equal(events.length, count); assert.equal(business.at(-1).session, undefined);
    });
    check('no DOM values, request data, query strings, credentials or raw errors enter events', () => {
        assert(!JSON.stringify(events).includes('SECRET')); assert(events.every(event => !event.endpoint?.includes('?')));
        assert(!controls.some(endpoint => endpoint.includes('FileUpload')));
    });
    await page.evaluate(() => {
        const saved = JSON.parse(sessionStorage.getItem('yeshua.support.diagnostic.v1'));
        saved.session.expiresAtUtc = new Date(Date.now() - 1000).toISOString();
        sessionStorage.setItem('yeshua.support.diagnostic.v1', JSON.stringify(saved));
    });
    await page.reload(); await page.waitForFunction(() => window.fixtureReady);
    assert.equal(await page.evaluate(() => diagnostic.diagnosticState()?.session.status), 'Expired');
    assert.equal(await page.evaluate(() => diagnostic.diagnosticState()?.session.chamadoId), session.chamadoId);
    results.push({ name: 'expiry stops admission while preserving the same ticket for evidence consultation', passed: true });
    await page.evaluate(token => localStorage.setItem('token', token), jwt(8));
    assert.equal(await page.evaluate(() => diagnostic.diagnosticState()), null);
    results.push({ name: 'actor switch clears the prior diagnostic state', passed: true });
    fs.writeFileSync(output, JSON.stringify({ passed: results.length, failed: 0, results, eventCount: events.length }, null, 2) + '\n');
    console.log(`Passed ${results.length} browser diagnostic checks; ${events.length} sanitized events.`);
})().catch(error => {
    fs.writeFileSync(output, JSON.stringify({ passed: results.length, failed: 1, results, error: String(error) }, null, 2) + '\n');
    console.error(error); process.exitCode = 1;
}).finally(async () => { if (browser) await browser.close(); if (server) await new Promise(resolve => server.close(resolve)); });
