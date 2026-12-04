// Explicitly approved existing deployment only. No mocks, migrations, deploy,
// audio, screenshots, trace dumps, browser recordings or destructive CRUD actions.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const { chromium } = require('playwright');
const required = name => { const value = process.env[name]; if (!value) throw new Error(`Missing ${name}`); return value; };
(async () => {
    if (process.env.YESHUA_DIAGNOSTIC_LIVE_APPROVAL !== 'approved-scoped-session') {
        console.log('SKIPPED: requires approved existing Front/API/Worker deployment, exact tenant/actor/record/route and token. No network performed.'); return;
    }
    const front = new URL(required('YESHUA_DIAGNOSTIC_FRONT_URL'));
    assert.equal(front.search, ''); assert.equal(front.hash, ''); assert(front.pathname.endsWith('/spa/'));
    assert(!front.username && !front.password); assert(['https:','http:'].includes(front.protocol));
    const token = required('YESHUA_DIAGNOSTIC_TEST_TOKEN');
    const claims = JSON.parse(Buffer.from(token.split('.')[1], 'base64url').toString());
    const tenant = required('YESHUA_DIAGNOSTIC_TEST_TENANT'), actor = required('YESHUA_DIAGNOSTIC_TEST_ACTOR');
    assert.equal(String(claims.tenantId), tenant); assert.equal(String(claims.nameid), actor);
    assert(Number(claims.exp) > Date.now()/1000); // Server still verifies signature and authorization.
    const application = required('YESHUA_DIAGNOSTIC_TEST_APPLICATION'); assert(/^[A-Za-z0-9.]{1,100}$/.test(application));
    const route = required('YESHUA_DIAGNOSTIC_TEST_ROUTE'); assert(/^[A-Za-z0-9_/-]{1,150}$/.test(route));
    const record = required('YESHUA_DIAGNOSTIC_TEST_RECORD'); assert(/^\d{1,12}$/.test(record));
    const api = new URL(required('YESHUA_DIAGNOSTIC_APPLICATION_API_URL'));
    assert.equal(api.origin,front.origin);assert(/^\/apps\/[A-Za-z0-9_.-]+\/yapi\/?$/.test(api.pathname));
    const preflight=await fetch(api.href.replace(/\/$/,'')+'/operational/identity');
    assert(preflight.ok);const expectedIdentity=await preflight.json();
    assert.equal(expectedIdentity.application,application);
    assert.equal(expectedIdentity.commitSha,required('YESHUA_DIAGNOSTIC_EXPECTED_COMMIT'));
    const browser = await chromium.launch({ headless:true, channel:process.env.PLAYWRIGHT_CHANNEL === 'default' ? undefined : process.env.PLAYWRIGHT_CHANNEL });
    let page;
    try {
        const context = await browser.newContext();
        await context.addInitScript(({ token, application }) => { localStorage.setItem('token', token); localStorage.setItem('yeshua.activeApplication', application); }, { token, application });
        page = await context.newPage(); front.hash = route; await page.goto(front.href);
        await page.locator('#help-prompt-copy').waitFor();
        const identity = await page.evaluate(async () => {
            const response = await fetch(environments.urlApi + '/operational/identity'); if (!response.ok) throw new Error('Identity unavailable'); return response.json();
        });
        assert.equal(identity.application, application); assert.equal(identity.commitSha, required('YESHUA_DIAGNOSTIC_EXPECTED_COMMIT'));
        const moduleUrl = new URL('scripts/diagnostic-session.js?v=20261204-diag02', front).href;
        await page.evaluate(async url => { window.liveDiagnostic = await import(url); }, moduleUrl);
        await page.click('#help-prompt-copy'); await page.click('#support-diagnostic-prepare');
        await page.waitForFunction(() => window.liveDiagnostic.diagnosticState());
        const until = Date.now()+120000;
        while (await page.evaluate(() => liveDiagnostic.diagnosticState()?.session.status) !== 'Ready') {
            assert(Date.now()<until, 'Readiness not confirmed in observation window; existing polling was not changed.');
            await page.waitForTimeout(2000); await page.click('#support-diagnostic-check');
        }
        await page.click('#support-diagnostic-start'); await page.waitForFunction(() => liveDiagnostic.diagnosticState()?.session.status === 'Recording');
        await page.click('.support-close');
        // This action only reads and displays an explicitly approved existing record.
        await page.locator(`tr[data-id="${record}"] button[title="Detalhar"]`).click();
        await page.waitForFunction(() => liveDiagnostic.diagnosticState()?.snapshotDraft);
        await page.evaluate(() => liveDiagnostic.flushDiagnosticEvents());
        await page.click('#help-prompt-copy'); await page.click('#support-diagnostic-stop');
        const end = Date.now()+120000;
        while (await page.evaluate(() => liveDiagnostic.diagnosticState()?.session.status) !== 'EvidenceReady') {
            assert(Date.now()<end, 'Evidence not consolidated by existing worker in observation window.');
            await page.waitForTimeout(2000); await page.click('#support-diagnostic-check');
        }
        const result = await page.evaluate(() => {
            const d=liveDiagnostic.diagnosticState(); return { sessionId:d.session.id, chamadoId:d.session.chamadoId,
                status:d.session.status, completeness:d.bundle?.completeness, httpCount:d.bundle?.coverage.length,
                correlated:d.bundle?.coverage.every(c=>c.logConfirmed&&c.traceConfirmed), traceCount:d.bundle?.summary.traceIds.length,
                snapshotCount:d.bundle?.snapshots.length, gapCount:d.bundle?.gaps.length };
        });
        if (process.env.DIAGNOSTIC_TEST_OUTPUT) fs.writeFileSync(process.env.DIAGNOSTIC_TEST_OUTPUT,JSON.stringify(result,null,2)+'\n');
        assert(result.httpCount>0); assert(result.correlated); assert(result.traceCount>0); assert(result.snapshotCount>0);
        assert.equal(result.completeness,'Complete'); console.log('PASSED: existing Front/API/Worker plus retained scoped Loki/Tempo evidence. SQL/broker identity probes remain separate.');
    } catch {
        // Never dump browser state, token, private transcript, HTTP payload or locator text.
        console.error('FAILED: live diagnostic chain did not satisfy its assertions; no automatic replay or cleanup.'); process.exitCode=1;
    } finally { await browser.close(); }
})().catch(() => {console.error('FAILED: invalid live-test preconditions; no credentials disclosed.');process.exitCode=1;});
