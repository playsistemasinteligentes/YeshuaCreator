import { readHelpContext } from './help-prompt.js?v=20261211-help-history01';
import { loadInstalledVersion } from './release-footer.js?v=20261117-support03';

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
let tabLease = null, tabClaimGeneration = 0;
let narration = null;

// Microphone state belongs to this page only. Restoring a diagnostic session
// must never imply that a microphone resumed after a reload.
export function updateDiagnosticNarration(sessionId, recording = null) {
    if (sessionId !== state?.session.id) return;
    narration = recording ? { ...recording, sessionId } : null;
    renderIndicator();
}
function releaseTab() { tabClaimGeneration++; tabLease?.release(); tabLease = null; }
async function claimTab(sessionId) {
    if (tabLease?.id === sessionId) return true;
    if (!globalThis.navigator?.locks?.request) return false;
    releaseTab();
    const generation = tabClaimGeneration;
    return new Promise(resolve => {
        void navigator.locks.request(`yeshua.support.diagnostic.${sessionId}`, { ifAvailable:true }, async lock => {
            if (!lock || generation !== tabClaimGeneration) { resolve(false); return; }
            let release; const held = new Promise(done => { release = done; });
            tabLease = { id:sessionId, release }; resolve(true); await held;
        }).catch(() => resolve(false));
    });
}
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
export const diagnosticCaptureEnabled = () => state?.session.status === 'Recording' && state.tabReady === true;

export function diagnosticState() {
    if (state && state.actor !== actor()) { state = null; queue = []; releaseTab(); changed(); }
    return state;
}
export function onDiagnosticChange(callback) { listeners.add(callback); return () => listeners.delete(callback); }
function persist() {
    try {
        if (state) sessionStorage.setItem(storageKey, JSON.stringify({ actor: state.actor, session: state.session, frontVersion: state.frontVersion, snapshotDraft: state.snapshotDraft, queue, lost, lossReported }));
        else sessionStorage.removeItem(storageKey);
    } catch { lost = true; }
}
function changed() { if (state) state.partial = lost; scheduleExpiry(); persist(); try { renderIndicator(); } catch { lost = true; } for (const listener of listeners) { try { listener(state); } catch { } } }
function active() {
    if (!state) return false;
    if (state.actor !== actor()) { state = null; queue = []; releaseTab(); changed(); return false; }
    if (!state.tabReady) return false;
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

async function post(operation, extra = {}, options) {
    const data = await diagnosticCommand(operation === 'IniciarDemonstracao' ? 'IniciarDemonstracaoChamado' : operation + 'DiagnosticoChamado',
        { diagnosticSessionId: state?.session.id, chamadoId: state?.session.chamadoId, ...extra }, options);
    return { session: JSON.parse(data.sessaoJson), bundle: data.manifestoJson ? JSON.parse(data.manifestoJson) : null };
}

export async function diagnosticCommand(operation, body, options = {}) {
    if (!['IniciarDiagnosticoChamado', 'ConsultarDiagnosticoChamado', 'IniciarDemonstracaoChamado',
        'RegistrarEventosDiagnosticoChamado', 'EncerrarDiagnosticoChamado', 'RegistrarEvidenciasDiagnosticoChamado',
        'ConsultarColetasDiagnosticasChamado', 'ConsultarArtefatoDiagnosticoChamado'].includes(operation)) throw new Error('Operação diagnóstica inválida.');
    const identity = actor(), controller = new AbortController();
    const abort = () => controller.abort();
    options.signal?.addEventListener('abort', abort, { once:true });
    if (options.signal?.aborted) controller.abort();
    let timer;
    const expired = () => new Error('Não foi possível confirmar a coleta no prazo. Tente novamente; o aplicativo continua disponível.');
    const deadline = new Promise((_, reject) => {
        timer = setTimeout(() => { reject(expired()); controller.abort(); }, 10000);
    });
    const request = async () => {
        const { getAuthenticationApi, getAuthenticationToken } = await import('./application-context.js');
        const token = await getAuthenticationToken();
        if (controller.signal.aborted) throw expired();
        if (identity !== actor()) throw new Error('Sua sessão mudou. Abra a Ajuda novamente.');
        const response = await fetch(`${getAuthenticationApi()}/Central/Suporte${operation}UseCase`, {
            method: 'POST', headers: { Authorization: `Bearer ${token}`, 'Content-Type': 'application/json' },
            body: JSON.stringify(body), signal:controller.signal
        });
        if (!response.ok) throw new Error('A coleta não foi confirmada. O funcionamento do aplicativo continua disponível.');
        if (identity !== actor()) throw new Error('Sua sessão mudou.');
        const result = await response.json(); const data = result.data ?? result.Data ?? result;
        if (identity !== actor()) throw new Error('Sua sessão mudou.');
        return data;
    };
    try { return await Promise.race([request(), deadline]); }
    finally { clearTimeout(timer); options.signal?.removeEventListener('abort', abort); controller.abort(); }

}

export async function saveDiagnosticSnapshot(snapshot, imageReviewed = false) {
    const current = diagnosticState();
    if (!current) throw new Error('Coleta indisponível.');
    const sessionId = current.session.id;
    const data = await diagnosticCommand('RegistrarEvidenciasDiagnosticoChamado', {
        diagnosticSessionId: sessionId, snapshotJson: JSON.stringify(snapshot), imagemRevisada: imageReviewed });
    if (state?.session.id !== sessionId) return;
    const received = JSON.parse(data.sessaoJson);
    state.session.snapshots = received.snapshots; state.session.artifacts = received.artifacts;
    if (data.manifestoJson) state.bundle = JSON.parse(data.manifestoJson);
    changed(); return state;
}

export async function prepareDiagnostic(chamadoId, options) {
    if (state && ['Recording', 'Stopping'].includes(state.session.status)) throw new Error('Encerre a coleta atual antes de iniciar outra.');
    // A completed reproduction does not hold the next ticket hostage to server consolidation.
    // Deliver its queued client evidence before replacing the active session.
    if (state) await flushDiagnosticEvents();
    if (queue.length) throw new Error('Não foi possível enviar as últimas ações da reprodução anterior. Tente novamente; o chamado por texto continua disponível.');
    const sessionId = id();
    if (!await claimTab(sessionId)) throw new Error('Este navegador não confirmou o isolamento da coleta entre abas. Use um navegador com Web Locks em contexto seguro; o chamado por texto continua disponível.');
    // Confirm this tab can retain its session before asking the user to reproduce.
    sessionStorage.setItem(storageKey + '.probe', sessionId);
    if (sessionStorage.getItem(storageKey + '.probe') !== sessionId) throw new Error('O armazenamento desta aba está indisponível.');
    sessionStorage.removeItem(storageKey + '.probe');
    const result = await post('Iniciar', { chamadoId, diagnosticSessionId: sessionId }, options);
    state = { actor: actor(), session: result.session, bundle: result.bundle, frontVersion:null, tabReady:true }; queue = []; lost = false; lossReported = false; changed();
    // Optional release metadata must not keep an otherwise ready collection waiting.
    void loadInstalledVersion().then(version => {
        if (state?.session.id === sessionId) { state.frontVersion = version; changed(); }
    });
    return checkDiagnostic(options);
}

export async function checkDiagnostic(options) {
    if (!diagnosticState()) return null;
    const sessionId = state.session.id;
    let result;
    try { result = await post('Consultar', {}, options); }
    catch (error) {
        if (state?.session.id === sessionId) {
            if (['Preparing','Ready'].includes(state.session.status)) state.session.status = 'Preparing';
            if (state.session.status === 'Recording') lost = true;
            state.session.readiness = (state.session.readiness || []).map(layer => layer.layer === 'Front' ? layer :
                { ...layer, ready:false, evidence:'Sem confirmação nesta consulta da coleta.' });
            changed();
        }
        throw error;
    }
    if (state?.session.id !== sessionId) return state;
    state = { ...state, ...result };
    state.session.readiness = [{ layer: 'Front', ready: state.tabReady === true, evidence: state.tabReady ? 'Esta aba confirmou armazenamento, isolamento e pontos de captura compartilhados.' : 'Esta aba ainda não confirmou isolamento da coleta.' },
        ...(state.session.readiness || []).filter(layer => layer.layer !== 'Front')];
    changed(); return state;
}

export async function startDiagnostic() {
    if (!state?.tabReady) throw new Error('Esta aba não confirmou o isolamento da coleta.');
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
    if (!state.tabReady) throw new Error('Esta aba não confirmou o isolamento da coleta.');
    // Stop admitting new actions synchronously, before any network operation.
    state.session.status = 'Stopping'; changed();
    const result = await post('Encerrar', { eventosJson:JSON.stringify({ pendingEventIds:queue.map(event => event.id), captureGap:lost }) });
    state = { ...state, ...result }; changed();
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
        const eventId = recordDiagnosticAction('Result', { ...metadata, visible }, 'Visual');
        const context = readHelpContext();
        if (eventId && (state.session.snapshots?.length || 0) < 5) {
            const fields = (window.yeshuaFront?.crud?.state?.metadata?.formFields || []).slice(0, 30)
                .filter(field => identifier(field.id) && ['SafeMetadata', 'IdentifierOnly'].includes(field.classification) &&
                    !/password|senha|token|secret|segredo|prontuario|clinical|clinico|document|transcript|descricao|conteudo/i.test(field.id))
                .map(field => {
                    // Read only structural state of explicitly declared fields, never value/text/HTML.
                    const control = document.getElementById(`insert-${field.id}`);
                    return { name: field.id, classification: field.classification,
                        visible: Boolean(control && element?.contains(control) && control.getClientRects().length),
                        enabled: Boolean(control && !control.disabled) };
                });
            state.snapshotDraft = { id: id(), timestamp: new Date().toISOString(), application: context.application,
                screen: identifier(context.key) || 'dashboard', view: ['Form','List','Dialog','Custom','Dashboard'].includes(metadata.view) ? metadata.view : element?.id === 'form-container' ? 'Form' : 'Custom', visible, fields, causationEventId: eventId };
            persist();
        }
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
        const requestEventId = id();
        enqueue({ ...safeContext(context), id:requestEventId, timestamp, kind:'HttpStarted', application:context.application,
            screen:identifier(context.key) || 'dashboard', action:'Request', endpoint,
            method:['GET','POST','PUT','PATCH','DELETE'].includes(method.toUpperCase()) ? method.toUpperCase() : null,
            causationEventId:/^[a-f0-9]{32}$/.test(causationEventId || '') ? causationEventId : null });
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
                    policyApplied: applied, requestEventId, causationEventId: /^[a-f0-9]{32}$/.test(causationEventId || '') ? causationEventId : null,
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
        const snapshot = state?.snapshotDraft;
        if (snapshot && !state.session.snapshots?.some(s => s.id === snapshot.id)) {
            try { await saveDiagnosticSnapshot(snapshot); }
            catch { lost = true; changed(); }
        }
    })().finally(() => { flight = null; });
    return flight;
}

export function refreshDiagnosticIndicator() { renderIndicator(); }

function renderIndicator() {
    if (typeof document === 'undefined') return;
    const indicator = document.getElementById('yeshua-diagnostic-indicator');
    if (!indicator) return;
    const status = state?.session.status;
    const visible = Boolean(state && ['Preparing', 'Ready', 'Recording'].includes(status));
    indicator.hidden = !visible;
    document.documentElement.classList.toggle('yeshua-has-diagnostic', visible);
    if (!visible) return;
    if (!indicator.children.length) {
        indicator.innerHTML = `<button type="button" class="support-diagnostic-summary"><i aria-hidden="true"></i><span aria-live="polite"></span><time></time></button><button type="button" class="support-diagnostic-end">Finalizar reprodução</button>`;
        indicator.querySelector('.support-diagnostic-summary').onclick = async () => {
            const { openHelpPanel } = await import('./help-panel.js?v=20261211-help-history01'); await openHelpPanel();
        };
        indicator.querySelector('.support-diagnostic-end').onclick = async () => {
            const { finishReproduction } = await import('./help-panel.js?v=20261211-help-history01'); await finishReproduction();
        };
    }
    const voice = narration?.sessionId === state.session.id ? narration : null;
    const recording = voice?.state === 'recording';
    const labels = { Preparing: 'Preparando coleta…', Ready: 'Pronto para reproduzir', Recording: recording ? 'Em reprodução com narração' : voice?.state === 'paused' ? 'Em reprodução · narração pausada' : 'Em reprodução sem narração',
        Stopping: 'Encerramento pendente', Draining: 'Concluindo reprodução…', Consolidating: 'Reunindo evidências…' };
    const label = !state.tabReady ? 'Verificando esta aba…' : lost && status === 'Recording' ? 'Em reprodução · coleta parcial' : labels[status];
    const summary = indicator.querySelector('.support-diagnostic-summary');
    if (summary.querySelector('span').textContent !== label) summary.querySelector('span').textContent = label;
    summary.setAttribute('aria-label', `${label}. Aplicativo ${state.session.application}. Abrir ajuda.`);
    summary.title = `${label} · ${state.session.application}`;
    summary.querySelector('i').className = `fa-solid ${recording ? 'fa-microphone' : status === 'Recording' ? 'fa-circle-play' : 'fa-hourglass-half'}`;
    const time = summary.querySelector('time');
    time.hidden = !voice?.active;
    const elapsed = Math.max(0, Math.floor(voice?.elapsed || 0));
    time.textContent = `${String(Math.floor(elapsed / 60)).padStart(2, '0')}:${String(elapsed % 60).padStart(2, '0')}`;
    const end = indicator.querySelector('.support-diagnostic-end');
    end.hidden = !state.tabReady || !['Preparing', 'Ready', 'Recording', 'Stopping'].includes(status);
    end.disabled = false;
}

if (typeof window !== 'undefined') {
    try {
        const saved = JSON.parse(sessionStorage.getItem(storageKey) || 'null');
        if (saved?.actor === actor() && /^[a-f0-9]{32}$/.test(saved.session?.id)) {
            state = { actor: saved.actor, session: saved.session, bundle: null, frontVersion: /^\d+\.\d+\.\d+$/.test(saved.frontVersion || '') ? saved.frontVersion : null, snapshotDraft: saved.snapshotDraft ?? null, tabReady:false }; queue = saved.queue?.slice(0, 100) || []; lost = saved.lost === true; lossReported = saved.lossReported === true;
            const restoring = state.session.id;
            void claimTab(restoring).then(owned => {
                if (state?.session.id !== restoring) return;
                if (owned) state.tabReady = true;
                else { state = null; queue = []; }
                changed();
            });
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
