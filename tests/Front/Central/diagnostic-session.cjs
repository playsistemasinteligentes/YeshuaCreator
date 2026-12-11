const assert = require('node:assert/strict');
const fs = require('node:fs');
const http = require('node:http');
const path = require('node:path');
const { chromium } = require('playwright');
const root = path.resolve(__dirname, '../../../src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Front/wwwroot');
const output = process.env.DIAGNOSTIC_TEST_OUTPUT || path.resolve(__dirname, '../../../docs/operational/evidencias/issue-89/front-diagnostic.json');
const jwt = user => 'fixture.' + Buffer.from(JSON.stringify({ tenantId: 2, nameid: String(user), tokenOrigin: 'Central',
    application: 'Central', userCatalogs: 'Central', exp: Math.floor(Date.now() / 1000) + 3600 })).toString('base64url') + '.SECRET_SIGNATURE';
let server, browser, ready = false, failTelemetry = false, session, held, holdNext = false;
const events = [], business = [], controls = [], results = [];
let imageApprovals = 0, stallDiagnosticCheck = false, openedTickets = 0, audioUploads = 0, stallVersion = false, stallLoginExchange = false;
const openedTicketData = new Map(), historyRequests = [];
let pendingTranscriptReads = 0;
function check(name, action) { action(); results.push({ name, passed: true }); }
(async () => {
    server = http.createServer(async (req, res) => {
        const url = new URL(req.url, 'http://localhost'), endpoint = url.pathname;
        const reply = (value, status = 200, headers = {}) => { res.writeHead(status, { 'Content-Type': 'application/json', ...headers }); res.end(JSON.stringify(value)); };
        if (endpoint === '/fixture') {
            res.setHeader('Content-Type', 'text/html; charset=utf-8');
            res.end(`<!doctype html><html><head><meta name="viewport" content="width=device-width,initial-scale=1"><link rel="stylesheet" href="/spa/styles/yeshua-ui.css"><link rel="stylesheet" href="/spa/styles/help-panel.css"><style>.hidden,[hidden]{display:none!important}.yeshua-shell-header{position:fixed;top:0;left:0;right:0;z-index:50}body{margin:0}</style></head><body>
            <header class="yeshua-shell-header"><div class="yeshua-announcement-bar">Play Sistemas Inteligentes</div><div class="yeshua-app-header"><div class="yeshua-navigation-start">Central</div><div class="yeshua-header-actions"><button id="help">Ajuda</button><aside id="yeshua-diagnostic-indicator" class="yeshua-diagnostic-header" hidden></aside></div></div></header><div class="yeshua-header-spacer"></div><button id="detail">Detalhar</button><button id="navigate">Outra tela</button>
            <section id="crud-container"><h1>Sessões</h1><section id="form-container" hidden><textarea id="clinical">SECRET_CLINICAL</textarea><input type="password" value="SECRET_PASSWORD"><input id="insert-status" value="SECRET_STATUS_VALUE"><input id="insert-id" value="9"></section></section>
            <script>window.environments={authenticationApi:'/apps/central/yapi',urlApi:'/apps/central/yapi'};
            window.yeshuaActiveApplication={application:'Central',title:'Central'};window.yeshuaHelpModule={application:'Central',name:'Administracao'};
            window.yeshuaFront={crud:{state:{metadata:{entityName:'Sessoes',entityDescription:'Sessões',formFields:[{id:'Prontuario',classification:'NeverCapture'},{id:'status',classification:'SafeMetadata'},{id:'id',classification:'IdentifierOnly'},{id:'senha',classification:'NeverCapture'}]},currentAction:'Search',currentRecord:{id:9,prontuario:'SECRET_RECORD'}}}};</script>
            <script type="module">
            import * as diagnostic from '/spa/scripts/diagnostic-session.js?v=20261211-help-history01';
            import {apiFetch} from '/spa/scripts/ServicesGlobal/apiFetch.js';
            import {openHelpPanel} from '/spa/scripts/help-panel.js?v=20261211-help-history01';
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
        if (endpoint === '/apps/central/yapi/version') { if(stallVersion) return; return reply({ version: '1.0.40+fixture' }); }
        if (endpoint === '/apps/central/yapi/getMenu' && stallLoginExchange) return;
        if (endpoint.startsWith('/apps/central/yapi/')) {
            let text = ''; for await (const chunk of req) text += chunk;
            if (endpoint.includes('StarSessionUpload')) return reply({uploadToken:'fixture-audio-upload'});
            if (endpoint.includes('SendFileUseCase2')) { audioUploads++; assert(text.includes('fixture-narration')); return reply({success:true,isFinalized:true,sagaId:71}); }
            const body = text ? JSON.parse(text) : {};
            if (endpoint.includes('Sessoes/ReadSessoes')) {
                business.push({ session: req.headers['x-yeshua-diagnostic-session'], revision: req.headers['x-yeshua-diagnostic-revision'] });
                const finish = () => reply({ data: { items: [{ id: 9, prontuario: 'SECRET_RETURNED_RECORD' }] } }, 200,
                    { 'X-Yeshua-Diagnostic-Applied': 'true', 'X-Yeshua-Trace-Id': 'a'.repeat(32),
                        'X-Yeshua-Root-Operation-Id': 'root-fixture', 'X-Yeshua-Operation-Id': 'operation-fixture', 'X-Yeshua-Execution-Id': 'execution-fixture' });
                if (holdNext) { holdNext = false; held = finish; } else finish(); return;
            }
            controls.push(endpoint);
            if (endpoint.includes('AbrirChamadoSuporte')) { openedTickets++; openedTicketData.set(body.chamadoId,{...body,aplicativo:'Central'});return reply({chamadoId:body.chamadoId,aberto:true}); }
            if (endpoint.includes('ListarMeusChamadosSuporte')) {
                historyRequests.push(body);
                const created=[...openedTicketData.values()].reverse().map(t=>({...t,abertoEmUtc:'2026-12-11T11:00:00Z',evidenciasStatus:'Em preparação'}));
                const items=created.concat(Array.from({length:23},(_,i)=>({chamadoId:(i+1).toString(16).padStart(32,'0'),assunto:`Chamado anterior ${i+1}`,aplicativo:'Clinica',abertoEmUtc:'2026-12-10T11:00:00Z',evidenciasStatus:i?'Concluídas':'Parciais'})));
                return reply({chamadosJson:JSON.stringify(items.slice((body.pagina-1)*body.tamanhoPagina,body.pagina*body.tamanhoPagina)),pagina:body.pagina,tamanhoPagina:body.tamanhoPagina,total:items.length});
            }
            if (endpoint.includes('ConsultarChamadoSuporte')) {
                if(openedTicketData.has(body.chamadoId)) return reply({...openedTicketData.get(body.chamadoId),aberto:true});
                const pending=pendingTranscriptReads>0;if(pending)pendingTranscriptReads--;
                return reply({chamadoId:body.chamadoId,aberto:false,transcricaoStatus:pending?'pending':audioUploads?'completed':'none',transcricao:'Narração preservada para revisão.',sagaId:71});
            }
            if (endpoint.includes('ConsultarColetasDiagnosticasChamado')) return reply({ coletasJson: JSON.stringify([{id:session.id,chamadoId:session.chamadoId,application:'Central',status:session.status,startedAtUtc:session.startedAtUtc}]) });
            if (endpoint.includes('RegistrarEvidenciasDiagnosticoChamado')) {
                const snapshot=JSON.parse(body.snapshotJson); session.snapshots ||= []; session.artifacts ||= [];
                if (!session.snapshots.some(s=>s.id===snapshot.id)) session.snapshots.push(snapshot);
                if (body.imagemRevisada) { imageApprovals++; session.artifacts.push({id:snapshot.id,kind:'Image',classification:'UserApproved',contentType:'image/svg+xml',createdAtUtc:new Date().toISOString(),expiresAtUtc:new Date(Date.now()+604800000).toISOString(),sizeBytes:500,sha256:'f'.repeat(64),approvedBy:7,snapshotId:snapshot.id}); }
            }
            if (endpoint.includes('PrepararChamadoSuporte')) return reply({ chamadoId: body.chamadoId, aberto: false });
            if (endpoint.includes('IniciarDiagnosticoChamado')) session = { id: body.diagnosticSessionId, chamadoId: body.chamadoId,
                application: 'Central', tenantId: 2, userId: 7, policyRevision: 'b'.repeat(32), status: 'Preparing',
                startedAtUtc: new Date().toISOString(), expiresAtUtc: new Date(Date.now() + 600000).toISOString(), readiness: [] };
            if (endpoint.includes('ConsultarDiagnosticoChamado')) {
                if (stallDiagnosticCheck) { stallDiagnosticCheck=false; return; }
                session.readiness = ['API', 'Worker', 'Collector', 'Loki', 'Tempo'].map(layer => ({ layer, ready: ready || layer !== 'Worker', evidence: 'Fixture' }));
                if (['Preparing', 'Ready'].includes(session.status)) session.status = ready ? 'Ready' : 'Preparing';
            }
            if (endpoint.includes('IniciarDemonstracaoChamado')) session.status = 'Recording';
            if (endpoint.includes('EncerrarDiagnosticoChamado')) { session.status = 'Draining'; session.stoppedAtUtc = new Date().toISOString(); session.stopReceipt=JSON.parse(body.eventosJson); }
            if (endpoint.includes('RegistrarEventosDiagnosticoChamado')) {
                if (failTelemetry) return reply({}, 503);
                const batch = JSON.parse(body.eventosJson); for (const event of batch) if (!events.some(existing => existing.id === event.id)) events.push(event);
            }
            const bundle = ['Draining','EvidenceReady'].includes(session?.status) ? { sessionId:session.id,chamadoId:session.chamadoId,completeness:'Partial',conclusion:'HTTP 200 não comprova visibilidade.',
                timeline:events,snapshots:session.snapshots||[],artifacts:session.artifacts||[],classifications:[{code:'VisualMismatch',explanation:'Resultado sem visibilidade.'}],gaps:['Fixture sem backends reais'],
                coverage:events.filter(e=>e.kind==='Http').map(e=>({eventId:e.id,expected:{traceId:'a'.repeat(32),rootOperationId:'root-fixture',operationId:'operation-fixture',executionId:'execution-fixture'},logConfirmed:true,traceConfirmed:true})),lokiQuery:'{service_name="Central"}',tempoQuery:'{span.yeshua.diagnostic_session_id="'+session.id+'"}',summary:{traceIds:['a'.repeat(32)]} } : null;
            return reply({ sessaoJson: JSON.stringify(session), manifestoJson: bundle ? JSON.stringify(bundle) : '' });
        }
        const file = path.resolve(root, '.' + endpoint);
        if (!file.startsWith(root + path.sep) || !fs.existsSync(file) || !fs.statSync(file).isFile()) { res.writeHead(404).end(); return; }
        res.setHeader('Content-Type', file.endsWith('.js') ? 'text/javascript; charset=utf-8' : file.endsWith('.css') ? 'text/css; charset=utf-8' : 'text/html; charset=utf-8');
        res.end(fs.readFileSync(file));
    });
    await new Promise(resolve => server.listen(0, '127.0.0.1', resolve));
    browser = await chromium.launch({ headless: true, channel:process.env.PLAYWRIGHT_CHANNEL === 'default' ? undefined : process.env.PLAYWRIGHT_CHANNEL || 'msedge' });
    const context = await browser.newContext();
    await context.addInitScript(token => localStorage.setItem('token', token), jwt(7));
    const page = await context.newPage();
    await page.goto(`http://127.0.0.1:${server.address().port}/fixture#dashboard`);
    await page.waitForFunction(() => window.fixtureReady);
    await page.evaluate(async () => { await apiFetch('/apps/central/yapi/Sessoes/ReadSessoes', { method: 'POST' }); });
    check('normal path performs only its business request and sends no diagnostic header', () => {
        assert.equal(business.length, 1); assert.equal(controls.length, 0); assert.equal(business[0].session, undefined);
    });
    const previewHash=await page.evaluate(async()=>{
        const {renderSnapshotImage}=await import('/spa/scripts/diagnostic-evidence.js?v=20261211-help-history01');
        const svg=renderSnapshotImage({application:'Central',screen:'Sessoes',view:'Form',visible:false,fields:[]});
        return Array.from(new Uint8Array(await crypto.subtle.digest('SHA-256',new TextEncoder().encode(svg))),b=>b.toString(16).padStart(2,'0')).join('');
    });
    check('review preview bytes match the server image contract',()=>assert.equal(previewHash,'cc2d447c1cec4e4ce36e020a3fecd485a8f777d03f635355731274ea894ceb0b'));
    await page.click('#help'); await page.click('#support-diagnostic-prepare');
    await page.waitForFunction(() => diagnostic.diagnosticState()?.session.status === 'Preparing');
    check('partial readiness identifies Worker and prevents demonstration', () => { assert.equal(session.status, 'Preparing'); });
    assert(await page.locator('#support-diagnostic-start').isHidden());
    await assert.rejects(page.evaluate(() => diagnostic.startDiagnostic()));
    ready = true;
    await page.waitForFunction(() => diagnostic.diagnosticState()?.session.status === 'Ready');
    assert.equal(await page.locator('#support-diagnostic-check').count(),0);
    assert.equal(openedTickets,0);
    results.push({name:'readiness advances automatically without a manual check or premature recording',passed:true});
    await page.click('#support-diagnostic-start');
    await page.waitForFunction(() => diagnostic.diagnosticState()?.session.status === 'Recording');
    assert.equal(await page.locator('#help-panel-dialog').evaluate(d=>d.open),false);
    assert(await page.locator('.yeshua-header-actions #yeshua-diagnostic-indicator').isVisible());
    assert.match(await page.locator('#yeshua-diagnostic-indicator').textContent(),/sem narração/);
    await page.click('#detail');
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
    check('sanitized structural snapshot excludes NeverCapture fields and all original pixels/values',()=> {
        assert.equal(session.snapshots.length,1); assert.equal(session.snapshots[0].visible,false);
        assert.deepEqual(session.snapshots[0].fields.map(f=>f.name),['status','id']); assert(session.snapshots[0].fields.every(f=>!f.visible)); assert(!JSON.stringify(session.snapshots).includes('SECRET'));
    });
    await page.click('#help'); await page.click('#support-evidence-details > summary'); await page.click('[data-evidence="preview"]');
    await page.locator('[data-evidence="review"]').waitFor({state:'visible'});
    assert(await page.locator('[data-evidence="approve"]').isDisabled());
    assert(!(await page.locator('[data-evidence="image"]').evaluate(image=>fetch(image.src).then(r=>r.text()))).includes('SECRET'));
    await page.click('[data-evidence="cancel"]'); assert.equal(imageApprovals,0);
    await page.click('[data-evidence="preview"]');await page.locator('[data-evidence="review"]').waitFor({state:'visible'});
    await page.check('[data-evidence="consent"]');await page.click('[data-evidence="approve"]');
    await page.waitForFunction(()=>document.querySelector('[data-evidence="review"]').hidden);
    check('optional sanitized image requires preview and explicit human approval',()=>assert.equal(imageApprovals,1));
    await page.click('.support-close');

    await page.click('#navigate'); await page.waitForFunction(() => window.yeshuaFront.crud.state.metadata.entityName === 'OutraTela');
    await page.evaluate(() => diagnostic.flushDiagnosticEvents());
    check('SPA navigation remains correlated in the same tab', () => { assert(events.some(event => event.kind === 'Navigation' && event.screen === 'OutraTela')); });
    await page.reload(); await page.waitForFunction(() => window.fixtureReady);
    assert.equal(await page.evaluate(() => diagnostic.diagnosticState()?.session.status), 'Recording');
    const other = await context.newPage(); await other.goto(`http://127.0.0.1:${server.address().port}/fixture#dashboard`);
    await other.waitForFunction(() => window.fixtureReady);
    assert.equal(await other.evaluate(() => diagnostic.diagnosticState()), null); await other.close();
    const popupPromise=page.waitForEvent('popup');
    await page.evaluate(()=>window.open(location.href,'_blank'));
    const popup=await popupPromise;await popup.waitForFunction(()=>window.fixtureReady);
    await popup.waitForFunction(()=>diagnostic.diagnosticState()===null);
    assert.equal(await page.evaluate(()=>diagnostic.diagnosticState()?.tabReady),true);await popup.close();
    results.push({name:'a popup with cloned sessionStorage cannot acquire the originating tab diagnostic lock',passed:true});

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
    await page.click('.support-diagnostic-end');
    await page.waitForFunction(() => diagnostic.diagnosticState()?.session.status === 'Draining');
    assert(await page.locator('#help-panel-dialog').evaluate(d=>d.open));
    assert.equal(openedTickets,0);
    assert(await page.locator('#yeshua-diagnostic-indicator').isHidden());
    assert(await page.locator('#support-diagnostic-section').isHidden());
    assert(await page.locator('#support-submit').isEnabled());
    assert.equal(await page.getByRole('button',{name:/Pausar reprodução/}).count(),0);
    const checksBefore=controls.filter(c=>c.includes('ConsultarDiagnosticoChamado')).length;
    await page.waitForTimeout(2200);
    assert.equal(controls.filter(c=>c.includes('ConsultarDiagnosticoChamado')).length,checksBefore);
    results.push({name:'finishing without voice opens the ticket form, clears the header and requires no evidence polling or extra stop',passed:true});
    assert(Array.isArray(session.stopReceipt.pendingEventIds));
    held(); held = null; await page.evaluate(async () => { await window.pendingBusiness; await diagnostic.flushDiagnosticEvents(); });
    const firstId=session.chamadoId;
    await page.fill('#support-subject','Primeiro chamado');await page.fill('#support-description','Relato revisado.');
    await page.click('#support-submit');
    await page.waitForFunction(()=>document.querySelector('#support-new').hidden===false);
    assert.equal(openedTickets,1);assert.equal(session.status,'Draining');
    assert.match(await page.locator('#support-message').textContent(),/aberto/);
    await page.waitForTimeout(2200);assert.match(await page.locator('#support-message').textContent(),/aberto/);
    assert(await page.locator('#yeshua-diagnostic-indicator').isHidden());
    await page.click('#support-tab-history');
    await page.waitForFunction(()=>document.querySelector('#support-history-list').children.length===10);
    assert.match(await page.locator('#support-history-list li').first().textContent(),/Primeiro chamado.*Em preparação/s);
    await page.click('#support-history-next');await page.waitForFunction(()=>document.querySelector('#support-history-page').textContent==='Página 2 de 3');
    assert.equal(await page.locator('#support-history-list li').count(),10);
    await page.click('#support-history-next');await page.waitForFunction(()=>document.querySelector('#support-history-page').textContent==='Página 3 de 3');
    assert.equal(await page.locator('#support-history-list li').count(),4);assert(await page.locator('#support-history-next').isDisabled());
    await page.click('#support-history-previous');await page.waitForFunction(()=>document.querySelector('#support-history-page').textContent==='Página 2 de 3');
    await page.click('#support-history-previous');await page.waitForFunction(()=>document.querySelector('#support-history-page').textContent==='Página 1 de 3');
    assert(historyRequests.every(r=>r.tamanhoPagina===10&&!('tenantId'in r)&&!('userId'in r)));
    await page.locator('#support-history-list li > button').first().click();
    await page.locator('#support-history-detail').waitFor({state:'visible'});
    await page.click('#support-history-evidence [data-evidence="list"]');
    await page.locator('#support-history-evidence [data-evidence="sessions"] button').first().click();
    await page.locator('#support-history-evidence [data-evidence="bundle"] h4').waitFor();
    await page.locator('#support-history-evidence [data-evidence="bundle"] li button').filter({hasText:'HTTP 200'}).first().click();
    assert.match(await page.locator('[data-correlation]').textContent(),/Loki: confirmado.*Tempo: confirmado/);
    check('ticket navigation opens session evidence and per-request Loki/Tempo correlation',()=>assert.equal(imageApprovals,1));
    await page.click('#support-history-new');
    assert.equal(await page.inputValue('#support-subject'),'');assert.equal(await page.inputValue('#support-description'),'');
    assert(await page.locator('#support-submit').isEnabled());assert(await page.locator('#support-new').isHidden());
    await page.fill('#support-subject','Segundo chamado');await page.fill('#support-description','Outro relato.');await page.click('#support-submit');
    await page.waitForFunction(()=>document.querySelector('#support-new').hidden===false);
    assert.equal(openedTickets,2);assert.equal(openedTicketData.get(firstId).descricao,'Relato revisado.');
    assert.equal(session.status,'Draining');assert.equal(openedTicketData.size,2);
    results.push({name:'opened tickets are paged with evidence status and a new independent ticket opens while the previous collection is draining',passed:true});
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
    await page.click('#help');
    await page.evaluate(token => localStorage.setItem('token', token), jwt(8));
    assert.equal(await page.evaluate(() => diagnostic.diagnosticState()), null);
    assert.equal(await page.locator('#help-panel-dialog').count(),0);
    results.push({ name: 'actor switch clears the prior diagnostic state and private evidence dialog', passed: true });
    const noLocks=await browser.newContext();
    await noLocks.addInitScript(token=>{localStorage.setItem('token',token);Object.defineProperty(navigator,'locks',{value:undefined});},jwt(7));
    const unsupported=await noLocks.newPage();await unsupported.goto(`http://127.0.0.1:${server.address().port}/fixture#dashboard`);
    await unsupported.waitForFunction(()=>window.fixtureReady);const starts=controls.filter(e=>e.includes('IniciarDiagnosticoChamado')).length;
    await unsupported.click('#help');await unsupported.click('#support-diagnostic-prepare');
    await unsupported.waitForFunction(()=>document.querySelector('#support-message').textContent.includes('Web Locks'));
    assert.equal(controls.filter(e=>e.includes('IniciarDiagnosticoChamado')).length,starts);
    assert(await unsupported.locator('#support-diagnostic-start').isHidden());await noLocks.close();
    results.push({name:'missing tab-isolation capability never advertises readiness or creates a diagnostic session',passed:true});

    const timeoutContext=await browser.newContext();await timeoutContext.addInitScript(token=>localStorage.setItem('token',token),jwt(7));
    const timeoutPage=await timeoutContext.newPage();await timeoutPage.goto(`http://127.0.0.1:${server.address().port}/fixture#dashboard`);
    await timeoutPage.waitForFunction(()=>window.fixtureReady);await timeoutPage.click('#help');await timeoutPage.click('#support-diagnostic-prepare');
    await timeoutPage.waitForFunction(()=>diagnostic.diagnosticState()?.session.status==='Ready');
    await timeoutPage.click('#support-diagnostic-stop');
    await timeoutPage.waitForFunction(()=>diagnostic.diagnosticState()?.session.status==='Draining');
    session.status='EvidenceReady';await timeoutPage.evaluate(()=>diagnostic.checkDiagnostic());
    await timeoutPage.clock.install();stallDiagnosticCheck=true;await timeoutPage.click('#support-diagnostic-prepare');
    await timeoutPage.waitForFunction(()=>document.querySelector('#support-reproduction-wait').hidden===false);
    const checkDeadline=Date.now()+10000;while(stallDiagnosticCheck&&Date.now()<checkDeadline)await new Promise(resolve=>setTimeout(resolve,10));
    assert.equal(stallDiagnosticCheck,false,'the diagnostic check must be in flight before advancing its deadline');
    await timeoutPage.clock.runFor(10001);await timeoutPage.waitForFunction(()=>document.querySelector('#support-message').textContent.includes('no prazo'));
    assert.equal(await timeoutPage.evaluate(()=>diagnostic.diagnosticState()?.session.status),'Preparing');
    assert(await timeoutPage.locator('#support-diagnostic-start').isHidden());
    await timeoutPage.click('.support-close');assert(await timeoutPage.locator('#help-panel-dialog').isHidden());await timeoutContext.close();
    results.push({name:'a stalled diagnostic request times out and releases the dialog without blocking the application',passed:true});

    const voiceContext=await browser.newContext();
    await voiceContext.addInitScript(token=>{
        localStorage.setItem('token',token);window.microphoneRequests=0;window.microphoneStops=0;
        Object.defineProperty(navigator,'mediaDevices',{configurable:true,value:{getUserMedia:async()=>{window.microphoneRequests++;return{getTracks:()=>[{stop(){window.microphoneStops++;}}]};}}});
        window.MediaRecorder=class{static isTypeSupported(){return true;}constructor(){this.state='inactive';}start(){this.state='recording';}stop(){this.state='inactive';queueMicrotask(()=>{this.ondataavailable({data:new Blob(['fixture-narration'],{type:'audio/webm'})});this.onstop();});}};
    },jwt(7));
    const voicePage=await voiceContext.newPage();await voicePage.goto(`http://127.0.0.1:${server.address().port}/fixture#dashboard`);
    await voicePage.waitForFunction(()=>window.fixtureReady);await voicePage.click('#help');await voicePage.click('#support-diagnostic-prepare');
    await voicePage.waitForFunction(()=>diagnostic.diagnosticState()?.session.status==='Ready');
    assert.equal(await voicePage.evaluate(()=>window.microphoneRequests),0);
    await voicePage.check('#support-diagnostic-narration');await voicePage.click('#support-diagnostic-start');
    await voicePage.waitForFunction(()=>document.querySelector('#help-panel-dialog').open===false);
    assert.equal(await voicePage.evaluate(()=>window.microphoneRequests),1);
    assert.match(await voicePage.locator('#yeshua-diagnostic-indicator').textContent(),/com narração/);
    await voicePage.click('#navigate');await voicePage.waitForFunction(()=>window.yeshuaFront.crud.state.metadata.entityName==='OutraTela');
    assert.equal(await voicePage.evaluate(()=>window.microphoneStops),0);
    await voicePage.setViewportSize({width:375,height:812});
    const indicatorBox=await voicePage.locator('#yeshua-diagnostic-indicator').boundingBox();
    assert(indicatorBox.x>=0&&indicatorBox.x+indicatorBox.width<=375);
    assert.equal(await voicePage.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true);
    await voicePage.screenshot({path:path.join(path.dirname(output),'reproduction-header-mobile.png')});
    const ticketsBeforeVoice=openedTickets;pendingTranscriptReads=1;
    await voicePage.click('.support-diagnostic-end');
    await voicePage.locator('#yeshua-diagnostic-indicator').waitFor({state:'hidden'});
    await voicePage.waitForFunction(()=>document.querySelector('#support-audio-status').textContent.includes('Transcrevendo'));
    assert(await voicePage.locator('#support-submit').isDisabled());
    await voicePage.waitForFunction(()=>document.querySelector('#support-description').value.includes('Narração preservada'));
    assert.equal(audioUploads,1);assert.equal(await voicePage.evaluate(()=>window.microphoneStops),1);assert.equal(openedTickets,ticketsBeforeVoice);
    assert(await voicePage.locator('#support-submit').isEnabled());
    const submitBox=await voicePage.locator('#support-submit').boundingBox();assert(submitBox.y>=0&&submitBox.y+submitBox.height<=812);
    assert(await voicePage.locator('#help-panel-dialog').evaluate(d=>d.open));
    results.push({name:'optional narration survives modal close and SPA navigation, appears in the mobile header, and stops into the same unsent ticket',passed:true});
    await voiceContext.close();

    ready=false;
    const deadlineContext=await browser.newContext();await deadlineContext.addInitScript(token=>localStorage.setItem('token',token),jwt(7));
    const deadlinePage=await deadlineContext.newPage();await deadlinePage.goto(`http://127.0.0.1:${server.address().port}/fixture#dashboard`);
    await deadlinePage.waitForFunction(()=>window.fixtureReady);await deadlinePage.clock.install();await deadlinePage.click('#help');await deadlinePage.click('#support-diagnostic-prepare');
    await deadlinePage.waitForFunction(()=>diagnostic.diagnosticState()?.session.status==='Preparing');
    await deadlinePage.clock.fastForward(90001);
    await deadlinePage.waitForFunction(()=>document.querySelector('#support-message').textContent.includes('não ficou pronta no prazo'));
    assert(await deadlinePage.locator('#support-submit').isEnabled());
    assert(await deadlinePage.locator('#support-diagnostic-start').isHidden());
    assert.equal(openedTickets,ticketsBeforeVoice);await deadlineContext.close();
    results.push({name:'a Worker that never confirms reaches the preparation deadline and releases ordinary ticket submission',passed:true});

    ready=true;
    const deniedContext=await browser.newContext();
    await deniedContext.addInitScript(token=>{localStorage.setItem('token',token);Object.defineProperty(navigator,'mediaDevices',{configurable:true,value:{getUserMedia:async()=>{throw new Error('Microfone não autorizado.');}}});window.MediaRecorder=class{static isTypeSupported(){return true;}};},jwt(7));
    const deniedPage=await deniedContext.newPage();await deniedPage.goto(`http://127.0.0.1:${server.address().port}/fixture#dashboard`);
    await deniedPage.waitForFunction(()=>window.fixtureReady);await deniedPage.click('#help');await deniedPage.click('#support-diagnostic-prepare');
    await deniedPage.waitForFunction(()=>diagnostic.diagnosticState()?.session.status==='Ready');
    const startedBeforeDenial=controls.filter(e=>e.includes('IniciarDemonstracaoChamado')).length;
    await deniedPage.check('#support-diagnostic-narration');await deniedPage.click('#support-diagnostic-start');
    await deniedPage.waitForFunction(()=>document.querySelector('#support-message').textContent.includes('Microfone não autorizado'));
    assert.equal(controls.filter(e=>e.includes('IniciarDemonstracaoChamado')).length,startedBeforeDenial);
    assert.equal(await deniedPage.evaluate(()=>diagnostic.diagnosticState().session.status),'Ready');
    await deniedPage.uncheck('#support-diagnostic-narration');await deniedPage.click('#support-diagnostic-start');
    await deniedPage.waitForFunction(()=>document.querySelector('#help-panel-dialog').open===false);
    assert.match(await deniedPage.locator('#yeshua-diagnostic-indicator').textContent(),/sem narração/);
    await deniedContext.close();
    results.push({name:'denied microphone does not silently start a reproduction and the user can explicitly continue without narration',passed:true});

    stallVersion=true;
    const metadataContext=await browser.newContext();await metadataContext.addInitScript(token=>localStorage.setItem('token',token),jwt(7));
    const metadataPage=await metadataContext.newPage();await metadataPage.goto(`http://127.0.0.1:${server.address().port}/fixture#dashboard`);
    await metadataPage.waitForFunction(()=>window.fixtureReady);await metadataPage.click('#help');await metadataPage.click('#support-diagnostic-prepare');
    await metadataPage.waitForFunction(()=>diagnostic.diagnosticState()?.session.status==='Ready');
    assert(await metadataPage.locator('#support-diagnostic-start').isVisible());
    await metadataContext.close();stallVersion=false;
    results.push({name:'unavailable optional release metadata cannot keep a ready collection preparing forever',passed:true});

    stallLoginExchange=true;
    const authContext=await browser.newContext();
    const applicationJwt='fixture.'+Buffer.from(JSON.stringify({tenantId:2,nameid:'7',tokenOrigin:'Application',application:'Central',exp:Math.floor(Date.now()/1000)+3600})).toString('base64url')+'.SECRET_SIGNATURE';
    await authContext.addInitScript(token=>localStorage.setItem('token',token),applicationJwt);
    const authPage=await authContext.newPage();await authPage.goto(`http://127.0.0.1:${server.address().port}/fixture#dashboard`);
    await authPage.waitForFunction(()=>window.fixtureReady);await authPage.clock.install();await authPage.click('#help');await authPage.click('#support-diagnostic-prepare');
    await authPage.clock.fastForward(90001);
    await authPage.waitForFunction(()=>document.querySelector('#support-message').textContent.includes('não ficou pronta no prazo'));
    assert(await authPage.locator('#support-ticket-form').isVisible());
    await authContext.close();stallLoginExchange=false;
    results.push({name:'a stalled shared login exchange releases the preparation UI without cancelling or replacing authentication',passed:true});
    fs.writeFileSync(output, JSON.stringify({ passed: results.length, failed: 0, results, eventCount: events.length }, null, 2) + '\n');
    console.log(`Passed ${results.length} browser diagnostic checks; ${events.length} sanitized events.`);
})().catch(error => {
    fs.writeFileSync(output, JSON.stringify({ passed: results.length, failed: 1, results, error: String(error) }, null, 2) + '\n');
    console.error(error); process.exitCode = 1;
}).finally(async () => { if (browser) await browser.close(); if (server) await new Promise(resolve => server.close(resolve)); });
