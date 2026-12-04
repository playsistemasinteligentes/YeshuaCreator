import { readHelpContext } from './help-prompt.js?v=20261117-support03';

const storageKey = 'yeshua.support.diagnostic.v1';
const identifier = value => /^[a-zA-Z0-9_.-]{1,100}$/.test(String(value ?? '')) ? String(value) : null;
const recordId = value => /^\d{1,12}$/.test(String(value ?? '')) || /^[a-fA-F0-9-]{32,36}$/.test(String(value ?? '')) ? String(value) : null;
const correlation = value => /^[a-zA-Z0-9_.:-]{1,128}$/.test(String(value ?? '')) ? String(value) : null;
const actor = () => { const c = readHelpContext(); return `${c.tenantId}:${c.userId}`; };
const id = () => {
    const bytes = crypto.getRandomValues(new Uint8Array(16));
    return Array.from(bytes, value => value.toString(16).padStart(2, '0')).join('');
};
let state = null, queue = [], flight = null, timer = null, expiryTimer = null, lost = false, lossReported = false;
const label = value => typeof value === 'string' && /^[\p{L}\p{N} ._()\-]{1,160}$/u.test(value) ? value : null;
function safeContext(context, includeFields = false) {
    const fields = includeFields ? (window.yeshuaFront?.crud?.state?.metadata?.formFields || []).slice(0, 50)
        .filter(field => identifier(field.id)).map(field => ({ name: field.id,
            classification: ['IdentifierOnly', 'SafeMetadata', 'UserApproved', 'NeverCapture'].includes(field.classification)
                ? field.classification : 'NeverCapture' })) : null;
    return { module: label(context.module)?.slice(0, 100) ?? null, screenTitle: label(context.title),
        routeTemplate: identifier(context.route), version: state?.frontVersion ?? null, fields };
}

const listeners = new Set();
const emptyMetadata = Object.freeze({});
export const diagnosticCaptureEnabled = () => state?.session.status === 'Recording';

export function diagnosticState() {
    if (state && state.actor !== actor()) { state = null; queue = []; persist(); renderIndicator(); }
    return state;
}
export function onDiagnosticChange(callback) { listeners.add(callback); return () => listeners.delete(callback); }
function persist() {
    try {
        if (state) sessionStorage.setItem(storageKey, JSON.stringify({ actor: state.actor, session: state.session, frontVersion: state.frontVersion, queue, lost, lossReported }));
        else sessionStorage.removeItem(storageKey);
    } catch { lost = true; }
}
function changed() { if (state) state.partial = lost; scheduleExpiry(); persist(); try { renderIndicator(); } catch { lost = true; } for (const listener of listeners) { try { listener(state); } catch { } } }
function active() {
    if (!state) return false;
    if (state.actor !== actor()) { state = null; queue = []; changed(); return false; }
    if (Date.parse(state.session.expiresAtUtc) <= Date.now()) { expireLocal(); return false; }
    return state.session.status === 'Recording';
}

function expireLocal() {
    if (!state || !['Preparing', 'Ready', 'Recording', 'Stopping', 'Draining'].includes(state.session.status)) return;
    state.session.status = 'Expired';
    if (queue.length) { lost = true; queue = []; }
    changed();
}
function scheduleExpiry() {
    if (expiryTimer) clearTimeout(expiryTimer);
    expiryTimer = null;
    if (!state || !['Preparing', 'Ready', 'Recording', 'Stopping', 'Draining'].includes(state.session.status)) return;
    const remaining = Date.parse(state.session.expiresAtUtc) - Date.now();
    if (!Number.isFinite(remaining)) return;
    expiryTimer = setTimeout(expireLocal, Math.max(0, Math.min(remaining, 2147483647)));
}

async function post(operation, extra = {}) {
    const identity = actor();
    const { getAuthenticationApi, getAuthenticationToken } = await import('./application-context.js');
    const token = await getAuthenticationToken();
    if (identity !== actor()) throw new Error('Sua sessão mudou. Abra a Ajuda novamente.');
    const response = await fetch(`${getAuthenticationApi()}/Central/Suporte${operation === 'IniciarDemonstracao' ? 'IniciarDemonstracaoChamado' : operation + 'DiagnosticoChamado'}UseCase`, {
        method: 'POST', headers: { Authorization: `Bearer ${token}`, 'Content-Type': 'application/json' },
        body: JSON.stringify({ diagnosticSessionId: state?.session.id, chamadoId: state?.session.chamadoId, ...extra })
    });
    if (!response.ok) throw new Error('A coleta não foi confirmada. O funcionamento do aplicativo continua disponível.');
    if (identity !== actor()) throw new Error('Sua sessão mudou.');
    const result = await response.json(); const data = result.data ?? result.Data ?? result;
    return { session: JSON.parse(data.sessaoJson), bundle: data.manifestoJson ? JSON.parse(data.manifestoJson) : null };
}

export async function prepareDiagnostic(chamadoId) {
    if (state && ['Recording', 'Draining'].includes(state.session.status)) throw new Error('Encerre a coleta atual antes de iniciar outra.');
    const sessionId = id();
    // Confirm this tab can retain its session before asking the user to reproduce.
    sessionStorage.setItem(storageKey + '.probe', sessionId);
    if (sessionStorage.getItem(storageKey + '.probe') !== sessionId) throw new Error('O armazenamento desta aba está indisponível.');
    sessionStorage.removeItem(storageKey + '.probe');
    const result = await post('Iniciar', { chamadoId, diagnosticSessionId: sessionId });
    const { loadInstalledVersion } = await import('./release-footer.js?v=20261117-support03');
    const frontVersion = await loadInstalledVersion();
    state = { actor: actor(), session: result.session, bundle: result.bundle, frontVersion }; queue = []; lost = false; lossReported = false; changed();
    return checkDiagnostic();
}

export async function checkDiagnostic() {
    if (!diagnosticState()) return null;
    const sessionId = state.session.id;
    const result = await post('Consultar');
    if (state?.session.id !== sessionId) return state;
    state = { ...state, ...result };
    state.session.readiness = [{ layer: 'Front', ready: true, evidence: 'Esta aba confirmou armazenamento e pontos de captura compartilhados.' },
        ...(state.session.readiness || []).filter(layer => layer.layer !== 'Front')];
    changed(); return state;
}

export async function startDiagnostic() {
    if (state?.session.status !== 'Ready') throw new Error('A coleta ainda não está pronta. Verifique as camadas pendentes.');
    if (state.actor !== actor()) throw new Error('Sua sessão mudou.');
    // A fresh readiness check prevents starting from an old confirmation.
    await checkDiagnostic();
    if (state?.session.status !== 'Ready') throw new Error('A prontidão deixou de estar completa.');
    const result = await post('IniciarDemonstracao'); // mapped below to the normal command name
    state = { ...state, ...result }; changed();
    recordDiagnosticAction('Navigate', undefined, 'Navigation'); return state;
}

export async function stopDiagnostic() {
    if (!state) return;
    // Stop admitting new actions synchronously, before any network operation.
    state.session.status = 'Stopping'; changed();
    const result = await post('Encerrar'); state = { ...state, ...result }; changed();
    await flushDiagnosticEvents(); return state;
}

export function recordDiagnosticAction(action, metadata = emptyMetadata, kind = 'Action') {
    if (!state) return;
    try {
        if (!active()) return;
        const context = readHelpContext();
        if (context.application !== state.session.application) return;
        const allowedActions = ['Navigate', 'Read', 'Detail', 'Edit', 'New', 'Save', 'Delete', 'DeclaredAction', 'Request', 'ScriptError', 'UnhandledRejection', 'Result'];
        if (!allowedActions.includes(action)) return;
        const eventId = id();
        enqueue({ ...safeContext(context, true), id: eventId, timestamp: new Date().toISOString(), kind, application: context.application,
            screen: identifier(context.key) || 'dashboard', action,
            entity: identifier(metadata.entity ?? context.entity), recordId: recordId(metadata.recordId ?? context.recordId),
            visible: typeof metadata.visible === 'boolean' ? metadata.visible : null,
            tab: label(metadata.tab)?.slice(0, 100) ?? null, actionName: identifier(metadata.actionName),
            causationEventId: /^[a-f0-9]{32}$/.test(metadata.causationEventId || '') ? metadata.causationEventId : null,
            errorCode: ['ScriptError', 'UnhandledRejection', 'NetworkError'].includes(metadata.errorCode) ? metadata.errorCode : null });
        return eventId;
    } catch { lost = true; changed(); }
}

// Explicit semantic result: inspect only visibility, never DOM values or text.
export function recordDiagnosticVisual(element, metadata = emptyMetadata) {
    if (!state || state.session.status !== 'Recording') return;
    try {
        const visible = Boolean(element && !element.hidden && element.getClientRects().length &&
            getComputedStyle(element).visibility !== 'hidden');
        recordDiagnosticAction('Result', { ...metadata, visible }, 'Visual');
    } catch { lost = true; }
}

export function beginDiagnosticHttp(url, method = 'GET', causationEventId = null) {
    if (!state) return null;
    try {
        if (!active()) return null;
        const context = readHelpContext();
        if (context.application !== state.session.application) return null;
        const target = new URL(url, location.href), base = new URL(environments.urlApi, location.href);
        if (target.origin !== base.origin || !target.pathname.startsWith(base.pathname.replace(/\/$/, '') + '/')) return null;
        // Only architectural route names. Query, arbitrary paths, headers and bodies are never recorded.
        const suffix = target.pathname.slice(base.pathname.replace(/\/$/, '').length);
        const endpoint = /^\/[A-Za-z][A-Za-z0-9_.]*\/[A-Za-z][A-Za-z0-9_]*$/.test(suffix) ? suffix : '/Http/Request';
        if (suffix.includes('DiagnosticoChamado') || suffix.startsWith('/operational/')) return null;
        const session = state.session, timestamp = new Date().toISOString(), started = performance.now();
        const headers = { 'X-Yeshua-Diagnostic-Session': session.id, 'X-Yeshua-Diagnostic-Revision': session.policyRevision };
        let finished = false;
        return { headers, finish(response) {
            if (finished) return; finished = true;
            try {
                if (!state || state.session.id !== session.id || state.actor !== actor()) return;
                const applied = response?.headers.get('X-Yeshua-Diagnostic-Applied') === 'true';
                if (!applied) {
                    lost = true;
                    const api = state.session.readiness?.find(layer => layer.layer === 'API');
                    if (api) { api.ready = false; api.evidence = 'Esta execução não confirmou captura D2.'; }
                    changed();
                }
                enqueue({ ...safeContext(context), id: id(), timestamp, kind: 'Http', application: context.application,
                    screen: identifier(context.key) || 'dashboard', action: 'Request', endpoint,
                    method: ['GET', 'POST', 'PUT', 'PATCH', 'DELETE'].includes(method.toUpperCase()) ? method.toUpperCase() : null,
                    status: response?.status ?? 0, durationMs: Math.min(600000, Math.round(performance.now() - started)),
                    traceId: correlation(response?.headers.get('X-Yeshua-Trace-Id')),
                    rootOperationId: correlation(response?.headers.get('X-Yeshua-Root-Operation-Id')),
                    operationId: correlation(response?.headers.get('X-Yeshua-Operation-Id')),
                    executionId: correlation(response?.headers.get('X-Yeshua-Execution-Id')),
                    policyApplied: applied, causationEventId: /^[a-f0-9]{32}$/.test(causationEventId || '') ? causationEventId : null,
                    errorCode: response ? null : 'NetworkError' });
            } catch { lost = true; }
        } };
    } catch { lost = true; changed(); return null; }
}

export function diagnosticFetch(url, options) {
    if (!state) return globalThis.fetch(url, options);
    // Retain the exact native request when diagnostics are absent or the call is anonymous.
    const authorization = options?.headers instanceof Headers ? options.headers.get('Authorization')
        : options?.headers?.Authorization ?? options?.headers?.authorization;
    let capture = null;
    try { capture = state && authorization ? beginDiagnosticHttp(url, options?.method || 'GET', options?.diagnosticActionId) : null; }
    catch { lost = true; }
    if (!capture) return globalThis.fetch(url, options);
    return sendDiagnostic(url, options, capture);
}
async function sendDiagnostic(url, options, capture) {
    let response;
    try {
        const headers = new Headers(options?.headers);
        for (const [key, value] of Object.entries(capture.headers)) headers.set(key, value);
        response = await globalThis.fetch(url, { ...options, headers }); return response;
    } finally { capture.finish(response); }
}

function enqueue(event) {
    if (queue.length >= 100) { lost = true; changed(); return; }
    queue.push(event); persist();
    if (!timer) timer = setTimeout(() => { timer = null; void flushDiagnosticEvents(); }, 1000);
}

export async function flushDiagnosticEvents() {
    if (!state) return;
    if (lost && !lossReported && queue.length < 100) {
        queue.push({ id: id(), timestamp: state.session.stoppedAtUtc || new Date().toISOString(), kind: 'Error',
            application: state.session.application, screen: 'diagnostic', action: 'Result', errorCode: 'CaptureGap' });
        lossReported = true; persist();
    }
    if (!queue.length) return;
    if (flight) return flight;
    flight = (async () => {
        while (state && queue.length) {
            let batch = queue.slice(0, 25);
            while (batch.length > 1 && JSON.stringify(batch).length > 60000) batch.pop();
            const sessionId = state.session.id;
            try {
                await post('RegistrarEventos', { eventosJson: JSON.stringify(batch) });
                if (state?.session.id !== sessionId) return;
                queue.splice(0, batch.length); persist();
            } catch { lost = true; changed(); return; }
        }
    })().finally(() => { flight = null; });
    return flight;
}

function renderIndicator() {
    if (typeof document === 'undefined' || !document.body) return;
    let indicator = document.getElementById('yeshua-diagnostic-indicator');
    if (!state) { indicator?.remove(); return; }
    if (!indicator) {
        indicator = document.createElement('aside'); indicator.id = 'yeshua-diagnostic-indicator';
        indicator.setAttribute('role', 'status');
        indicator.style.cssText = 'position:fixed;bottom:12px;right:12px;z-index:1000;padding:12px;background:#173b54;color:white;max-width:340px;border-radius:8px';
        const text = document.createElement('span'); indicator.append(text);
        const button = document.createElement('button'); button.type = 'button'; button.textContent = 'Abrir coleta';
        button.style.cssText = 'display:block;text-decoration:underline;margin-top:6px';
        button.onclick = async () => { const { openHelpPanel } = await import('./help-panel.js?v=20261117-support03'); await openHelpPanel(); };
        indicator.append(button); document.body.append(indicator);
    }
    const labels = { Preparing: 'Preparando coleta. Aguarde a prontidão.', Ready: 'Prontidão confirmada. Inicie a demonstração pela Ajuda.',
        Recording: 'Coleta ativa. Pode reproduzir o problema.', Stopping: 'Encerramento sem confirmação. Consulte ou tente encerrar novamente.', Draining: 'Demonstração encerrada. Drenando operações iniciadas.',
        Consolidating: 'Consolidando evidências.', EvidenceReady: 'Pacote de evidências disponível na Ajuda.', Expired: 'Coleta expirada.' };
    indicator.firstElementChild.textContent = (lost && state.session.status === 'Recording'
        ? 'Coleta parcial. A captura D2 está sem confirmação.' : labels[state.session.status] || 'Coleta indisponível.') +
        ` Aplicativo: ${state.session.application}.` +
        (lost ? ' Captura parcial: há evidências sem confirmação; consulte a Ajuda.' : '');
}

if (typeof window !== 'undefined') {
    try {
        const saved = JSON.parse(sessionStorage.getItem(storageKey) || 'null');
        if (saved?.actor === actor() && /^[a-f0-9]{32}$/.test(saved.session?.id)) {
            state = { actor: saved.actor, session: saved.session, bundle: null, frontVersion: /^\d+\.\d+\.\d+$/.test(saved.frontVersion || '') ? saved.frontVersion : null }; queue = saved.queue?.slice(0, 100) || []; lost = saved.lost === true; lossReported = saved.lossReported === true;
        } else sessionStorage.removeItem(storageKey);
    } catch { }
    if (state && Date.parse(state.session.expiresAtUtc) <= Date.now()) expireLocal();
    scheduleExpiry();
    window.yeshuaFront = window.yeshuaFront || {};
    window.yeshuaFront.diagnostics = Object.freeze({ recordAction: recordDiagnosticAction, recordVisual: recordDiagnosticVisual });
    window.addEventListener('error', () => recordDiagnosticAction('ScriptError', { errorCode: 'ScriptError' }, 'Error'));
    window.addEventListener('unhandledrejection', () => recordDiagnosticAction('UnhandledRejection', { errorCode: 'UnhandledRejection' }, 'Error'));
    window.addEventListener('DOMContentLoaded', renderIndicator);
}
