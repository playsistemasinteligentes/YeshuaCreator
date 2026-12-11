import { mountDiagnosticEvidence } from './diagnostic-evidence.js?v=20261211-help-history01';
import { diagnosticState, onDiagnosticChange, prepareDiagnostic, checkDiagnostic, startDiagnostic, stopDiagnostic, updateDiagnosticNarration } from './diagnostic-session.js?v=20261211-help-history01';
import { buildHelpPrompt, readHelpContext, copyText } from './help-prompt.js?v=20261211-help-history01';
import { loadInstalledVersion } from './release-footer.js?v=20261117-support03';
import { getAuthenticationApi, getAuthenticationToken } from './application-context.js';
import { SessionRecorder, AudioBufferStore } from './components/recording/session-recorder.js?v=20261028-stream01';

let panel;
const actorKey = context => `${context.tenantId || ''}:${context.userId || ''}`;
const newId = () => {
    if (typeof crypto.randomUUID === 'function') return crypto.randomUUID().replaceAll('-', '');
    // getRandomValues is available on HTTP too; retain UUID v4 entropy and format.
    const bytes = crypto.getRandomValues(new Uint8Array(16));
    bytes[6] = (bytes[6] & 0x0f) | 0x40;
    bytes[8] = (bytes[8] & 0x3f) | 0x80;
    return Array.from(bytes, value => value.toString(16).padStart(2, '0')).join('');
};
const wait = milliseconds => new Promise(resolve => setTimeout(resolve, milliseconds));
// The existing Worker confirmation can take two normal 30-second cycles.
const preparationTimeout = 90000;

export async function openHelpPanel() {
    const context = readHelpContext();
    if (panel && panel.actor !== actorKey(context)) {
        panel.recorder?.dispose(); panel.unsubscribeDiagnostic?.(); panel.evidence?.dispose(); panel.historyEvidence?.dispose(); panel.dialog.remove(); panel = null;
    }
    if (!panel) panel = createPanel(context);
    else if (!panel.prepared && !panel.field('support-subject').value && !panel.field('support-description').value) panel.context = context;
    panel.refreshContext(); updateControls(panel);
    if (!panel.dialog.open) panel.dialog.showModal();
    panel.field(panel.phase === 'ready' ? 'support-diagnostic-start' : 'support-subject').focus();
    await restoreRecording(panel);
}

function createPanel(context) {
    const dialog = document.createElement('dialog');
    dialog.id = 'help-panel-dialog'; dialog.className = 'yeshua-support-dialog';
    dialog.setAttribute('aria-labelledby', 'support-heading');
    dialog.innerHTML = `
        <header class="support-heading"><div><h2 id="support-heading">Ajuda</h2><p>Como podemos ajudar?</p></div><button type="button" class="support-close" aria-label="Fechar ajuda">×</button></header>
        <div class="support-tabs" role="tablist" aria-label="Opções de ajuda">
            <button type="button" role="tab" id="support-tab-ticket" aria-selected="true" aria-controls="support-ticket">Chamado</button>
            <button type="button" role="tab" id="support-tab-history" aria-selected="false" aria-controls="support-history" tabindex="-1">Meus chamados</button>
            <button type="button" role="tab" id="support-tab-ai" aria-selected="false" aria-controls="support-ai" tabindex="-1">Ajuda com IA</button>
            <button type="button" role="tab" id="support-tab-about" aria-selected="false" aria-controls="support-about" tabindex="-1">Sobre</button>
        </div>
        <section id="support-ticket" class="support-body" role="tabpanel" aria-labelledby="support-tab-ticket">
            <p>Descreva sua dúvida ou o que aconteceu. Você também pode gravar um relato e revisar a transcrição antes de enviar.</p>
            <p class="support-context" id="support-context"></p>
            <section id="support-diagnostic-section" aria-label="Coleta diagnóstica" class="support-diagnostic">
                <div id="support-reproduction-intro"><p>Quer mostrar o que acontece? Reproduza o problema com coleta de evidências e, se quiser, narração de voz.</p><button type="button" id="support-diagnostic-prepare">Reproduzir problema</button></div>
                <div id="support-reproduction-wait" class="support-reproduction-stage" hidden><i class="fa-solid fa-hourglass-half" aria-hidden="true"></i><h3>Preparando coleta…</h3><p>Aguarde o sinal do servidor para começar.</p></div>
                <div id="support-reproduction-ready" class="support-reproduction-stage" hidden><i class="fa-solid fa-circle-check" aria-hidden="true"></i><h3>Tudo pronto para reproduzir</h3><p>A coleta foi confirmada. Escolha se deseja narrar e clique em Começar.</p><label class="support-narration-choice"><input type="checkbox" id="support-diagnostic-narration">Gravar minha narração também</label><button type="button" id="support-diagnostic-start" class="support-primary">Começar</button></div>
                <div class="support-actions"><button type="button" id="support-diagnostic-stop" hidden>Finalizar reprodução</button></div>
                <p id="support-diagnostic-status" role="status" aria-live="polite"></p>
                <details id="support-diagnostic-details" hidden><summary>Detalhes da coleta</summary><ul id="support-diagnostic-layers"></ul></details><details id="support-evidence-details" hidden><summary>Evidências da reprodução</summary><section id="support-diagnostic-evidence"></section></details>
            </section>
            <form id="support-ticket-form">
                <label for="support-subject">Assunto</label><input id="support-subject" maxlength="200" required autocomplete="off" placeholder="Um resumo do que você precisa">
                <label for="support-description">Descrição</label><textarea id="support-description" maxlength="20000" required rows="7" placeholder="O que você estava fazendo? O que aconteceu e o que esperava?"></textarea>
                <small>Confira o texto antes de enviar. O aplicativo e a tela serão registrados automaticamente.</small>
                <div class="support-actions"><button type="button" id="support-record">Gravar relato</button><button type="button" id="support-stop" hidden>Parar gravação</button><button type="button" id="support-resend" hidden>Reenviar áudio</button><button type="button" id="support-refresh" hidden>Consultar transcrição</button></div>
                <p id="support-audio-https" class="support-context support-audio-https" hidden>A gravação de voz precisa de HTTPS. Você pode enviar o chamado por texto ou <a id="support-open-https" target="_blank" rel="noopener noreferrer">Abrir em HTTPS para gravar</a> em outra aba.</p>
                <div id="support-audio-status" class="support-recording-status" role="status" aria-live="polite"></div>
                <div class="support-actions support-ticket-actions"><button type="submit" id="support-submit" class="support-primary">Enviar chamado</button><button type="button" id="support-new" hidden>Novo chamado</button></div>
            </form>
            <div id="support-message" class="support-message" role="status" aria-live="polite" hidden></div>
        </section>
        <section id="support-history" class="support-body" role="tabpanel" aria-labelledby="support-tab-history" hidden>
            <div class="support-history-heading"><h3>Meus chamados</h3><button type="button" id="support-history-new">Novo chamado</button><button type="button" id="support-history-refresh">Atualizar</button></div>
            <p id="support-history-status" role="status" aria-live="polite"></p>
            <ul id="support-history-list" class="support-history-list"></ul>
            <nav class="support-actions support-ticket-actions" aria-label="Páginas dos chamados"><button type="button" id="support-history-previous" disabled>Anterior</button><span id="support-history-page"></span><button type="button" id="support-history-next" disabled>Próxima</button></nav>
            <section id="support-history-detail" hidden><h3 id="support-history-subject"></h3><p id="support-history-metadata"></p><p id="support-history-description" class="support-history-description"></p><section id="support-history-evidence"></section></section>
        </section>
        <section id="support-ai" class="support-body" role="tabpanel" aria-labelledby="support-tab-ai" hidden>
            <p>Copie o contexto desta tela e cole na sua conversa com a IA. Acrescente sua dúvida ao texto.</p>
            <label for="support-prompt">Prompt de ajuda</label><textarea id="support-prompt" rows="12" readonly></textarea>
            <div class="support-actions"><button type="button" id="support-copy">Copiar prompt</button></div><p id="support-copy-status" role="status" aria-live="polite"></p>
        </section>
        <section id="support-about" class="support-body" role="tabpanel" aria-labelledby="support-tab-about" hidden>
            <div class="support-about"><p>Play Sistemas Inteligentes · Yeshua</p><p id="support-version" class="support-version" role="status">Consultando versão…</p><p id="support-about-application"></p></div>
        </section>`;
    document.body.append(dialog);
    const diagnostic = diagnosticState();
    const p = { dialog, context, actor: actorKey(context), id: diagnostic?.session.chamadoId || newId(), prepared: Boolean(diagnostic), opened: false, busy: false, transcribing: false, sequence: 0, recorder: null,
        phase: diagnostic?.session.status === 'Ready' ? 'ready' : diagnostic && !['Preparing', 'Recording'].includes(diagnostic.session.status) ? 'review' : '', preparation: null, finishing: null,
        historyPage: 1, historySequence: 0, historyDetailSequence: 0,
        field: id => dialog.querySelector(`#${id}`) };
    p.field('support-audio-https').hidden = isSecureContext;
    if (!isSecureContext) p.field('support-record').setAttribute('aria-describedby', 'support-audio-https');
    const secureUrl = new URL(location.href);
    secureUrl.protocol = 'https:'; secureUrl.search = '';
    p.field('support-open-https').href = secureUrl.href;
    p.refreshContext = () => {
        const c = p.context;
        p.field('support-context').textContent = `${c.applicationTitle || c.application} · ${c.title || 'Página inicial'}`;
        p.field('support-about-application').textContent = c.applicationTitle || c.application;
        p.field('support-prompt').value = buildHelpPrompt(c);
    };
    p.message = (text, error = false) => {
        const target = p.field('support-message'); target.hidden = !text; target.textContent = text; target.dataset.error = String(error);
    };
    const tabs = [...dialog.querySelectorAll('[role="tab"]')];
    function selectTab(tab) {
        tabs.forEach(item => {
            const selected = item === tab; item.setAttribute('aria-selected', String(selected)); item.tabIndex = selected ? 0 : -1;
            p.field(item.getAttribute('aria-controls')).hidden = !selected;
        });
        if (tab.id === 'support-tab-history') void loadTicketHistory(p, p.historyPage);
    }
    p.selectTicket = () => selectTab(p.field('support-tab-ticket'));
    tabs.forEach((tab, index) => {
        tab.addEventListener('click', () => selectTab(tab));
        tab.addEventListener('keydown', event => {
            if (!['ArrowRight', 'ArrowLeft', 'Home', 'End'].includes(event.key)) return;
            event.preventDefault(); const next = event.key === 'Home' ? 0 : event.key === 'End' ? tabs.length - 1 : (index + (event.key === 'ArrowRight' ? 1 : -1) + tabs.length) % tabs.length;
            selectTab(tabs[next]); tabs[next].focus();
        });
    });
    function canClose() { return !p.busy && (!p.recorder?.active || diagnosticState()?.session.status === 'Recording'); }
    dialog.querySelector('.support-close').onclick = () => {
        if (canClose()) { if (!p.recorder?.active) { p.sequence++; p.transcribing = false; } dialog.close(); }
        else p.message('Pare a gravação e aguarde o envio antes de fechar a ajuda.');
    };
    dialog.addEventListener('cancel', event => {
        if (!canClose()) { event.preventDefault(); p.message('Pare a gravação e aguarde o envio antes de fechar a ajuda.'); }
        else if (!p.recorder?.active) { p.sequence++; p.transcribing = false; }
    });
    p.field('support-copy').onclick = async () => {
        const copied = await copyText(p.field('support-prompt').value);
        p.field('support-copy-status').textContent = copied ? 'Prompt copiado. Cole na sua conversa com a IA.' : 'Selecione o texto e copie com Ctrl+C ou pela opção Copiar do celular.';
        if (!copied) { p.field('support-prompt').focus(); p.field('support-prompt').select(); }
    };
    loadInstalledVersion().then(version => { p.field('support-version').textContent = version ? `Versão ${version}` : 'Versão indisponível'; });
    function refreshDiagnostic() {
        if (p.actor !== actorKey(readHelpContext())) {
            p.sequence++; p.recorder?.dispose(); p.unsubscribeDiagnostic?.(); p.evidence?.dispose(); p.historyEvidence?.dispose();
            p.dialog.close(); p.dialog.remove(); if (panel === p) panel = null; return;
        }
        const diagnostic = diagnosticState();
        const d = diagnostic?.session.chamadoId === p.id ? diagnostic : null; const status = d?.session.status;
        if (status !== 'Ready' && p.phase === 'ready') p.phase = '';
        const preparing = p.phase === 'preparing', confirming = p.phase === 'ready' && status === 'Ready', starting = p.phase === 'starting';
        p.field('support-diagnostic-section').hidden = p.opened || p.phase === 'review';
        p.field('support-reproduction-intro').hidden = preparing || confirming || starting || ['Recording', 'Stopping'].includes(status);
        p.field('support-diagnostic-prepare').disabled = p.busy || Boolean(p.preparation) || p.opened || ['Recording', 'Stopping'].includes(status);
        p.field('support-reproduction-wait').hidden = !preparing && !starting;
        p.field('support-reproduction-ready').hidden = !confirming;
        p.field('support-diagnostic-start').disabled = p.busy || !d?.tabReady;
        p.field('support-diagnostic-narration').disabled = !isSecureContext || p.busy || p.recorder?.active || p.recorder?.pending || p.transcribing;
        p.field('support-diagnostic-stop').hidden = !d?.tabReady || !['Preparing', 'Ready', 'Recording', 'Stopping'].includes(status);
        p.field('support-diagnostic-stop').disabled = Boolean(p.finishing);
        p.field('support-diagnostic-stop').textContent = ['Preparing', 'Ready'].includes(status) ? 'Cancelar preparação' : 'Finalizar reprodução';
        p.field('support-ticket-form').hidden = preparing || confirming || starting;
        dialog.querySelector('.support-tabs').hidden = preparing || confirming || starting;
        p.field('support-diagnostic-details').hidden = !d;
        p.field('support-evidence-details').hidden = !d || preparing || confirming || starting;
        const labels = { Preparing: p.preparation ? 'Aguardando a confirmação das camadas necessárias.' : 'Preparação pendente. Clique em Reproduzir problema para verificar novamente.', Ready:'Prontidão confirmada. Confirme para começar.', Recording:'Reprodução ativa. Você pode fechar a Ajuda e navegar nesta aba. Use Finalizar reprodução no cabeçalho quando terminar.', Stopping:'Encerramento ainda não confirmado. Seu relato pode ser enviado.', Expired:'O tempo da coleta terminou. Seu relato foi preservado.' };
        p.field('support-diagnostic-status').textContent = d && !d.tabReady ? 'Verificando isolamento desta aba antes de admitir ações.' : d?.partial && status === 'Recording' ? 'Coleta parcial: uma camada de captura perdeu a confirmação. O aplicativo continua disponível.' : labels[status] || '';
        const layers = p.field('support-diagnostic-layers'); layers.replaceChildren();
        for (const layer of d?.session.readiness || []) {
            const li = document.createElement('li'); li.textContent = `${layer.layer}: ${layer.ready ? 'pronto' : 'sem confirmação'} — ${layer.evidence}`; layers.append(li);
        }
        p.evidence?.render(d?.bundle, d?.session);
        updateControls(p);
        if (status === 'Expired' && p.recorder?.captureActive && !p.finishing) void finishReproduction();
    }
    p.refreshDiagnostic = refreshDiagnostic;
    p.field('support-diagnostic-prepare').onclick = () => void prepareReproduction(p);
    p.field('support-diagnostic-start').onclick = () => void beginReproduction(p);
    p.field('support-diagnostic-stop').onclick = () => void finishReproduction();
    p.evidence = mountDiagnosticEvidence(p.field('support-diagnostic-evidence'), p.id, p.message, async chamadoId => {
        const result = await post(p, '/Central/SuporteConsultarChamadoSuporteUseCase', { chamadoId });
        if (result.chamadoId !== chamadoId) throw new Error('Chamado não confirmado.');
        // Explicit private read in the ticket UI; never sent to diagnostic capture.
        const text = document.createElement('textarea'); text.readOnly = true;
        text.setAttribute('aria-label', 'Relato revisado do chamado'); text.value = result.descricao || '';
        p.field('support-diagnostic-evidence').append(text);
    });
    p.unsubscribeDiagnostic = onDiagnosticChange(refreshDiagnostic); refreshDiagnostic();
    p.field('support-ticket-form').addEventListener('submit', event => { event.preventDefault(); void submit(p); });
    p.field('support-record').onclick = () => void startRecording(p);
    p.field('support-stop').onclick = async () => {
        try { p.field('support-stop').disabled = true; await p.recorder.stop(); }
        catch (error) { p.message(error.message, true); }
        finally { updateControls(p); }
    };
    p.field('support-resend').onclick = async () => {
        try { p.busy = true; updateControls(p); await p.recorder.recover(p.recorder.pending.id); }
        catch (error) { p.message(error.message, true); }
        finally { p.busy = false; updateControls(p); }
    };
    p.field('support-refresh').onclick = () => void readTranscription(p);
    p.field('support-new').onclick = () => {
        if (p.busy || p.recorder?.active || p.transcribing) return;
        p.sequence++; p.recorder?.dispose(); p.recorder = null; p.id = newId(); p.prepared = false; p.opened = false; p.transcribing = false; p.lastTranscript = null; p.phase = '';
        p.field('support-diagnostic-evidence').querySelector('[data-evidence="ticket"]').value = p.id;
        p.field('support-heading').textContent = 'Ajuda';
        p.context = readHelpContext(); p.field('support-ticket-form').reset(); p.field('support-audio-status').textContent = ''; p.message(''); p.refreshContext(); p.refreshDiagnostic();
        p.selectTicket(); p.field('support-subject').focus();
    };
    p.field('support-history-refresh').onclick = () => void loadTicketHistory(p, p.historyPage);
    p.field('support-history-previous').onclick = () => void loadTicketHistory(p, p.historyPage - 1);
    p.field('support-history-next').onclick = () => void loadTicketHistory(p, p.historyPage + 1);
    p.field('support-history-new').onclick = () => {
        if (p.opened) p.field('support-new').click();
        else { p.selectTicket(); p.field('support-subject').focus(); }
    };
    p.refreshContext(); updateControls(p);
    return p;
}

async function prepareReproduction(p) {
    if (p.preparation || p.busy || p.opened || p.recorder?.active || p.transcribing) return;
    const run = { cancelled: false, controller: new AbortController(), done: null };
    p.preparation = run; p.phase = 'preparing'; p.message(''); p.selectTicket(); p.refreshDiagnostic();
    const deadline = Date.now() + preparationTimeout;
    const timeout = setTimeout(() => run.controller.abort(), preparationTimeout);
    run.done = (async () => {
        try {
            await prepare(p, run.controller.signal);
            if (run.cancelled || panel !== p) return;
            const current = diagnosticState();
            if (current?.session.chamadoId === p.id && ['Preparing', 'Ready'].includes(current.session.status))
                await checkDiagnostic({ signal: run.controller.signal });
            else await prepareDiagnostic(p.id, { signal: run.controller.signal });
            while (!run.cancelled && panel === p) {
                assertActor(p);
                if (run.controller.signal.aborted || Date.now() >= deadline) throw new Error('PREPARATION_TIMEOUT');
                const d = diagnosticState();
                if (d?.session.status === 'Ready' && d.tabReady) {
                    p.phase = 'ready'; p.refreshDiagnostic();
                    if (p.dialog.open) p.field('support-diagnostic-start').focus();
                    return;
                }
                if (d?.session.status !== 'Preparing') throw new Error('A preparação foi interrompida. Seu chamado foi preservado.');
                await wait(Math.min(2000, Math.max(0, deadline - Date.now())));
                if (!run.cancelled && !run.controller.signal.aborted) await checkDiagnostic({ signal: run.controller.signal });
            }
        } catch (error) {
            if (!run.cancelled && panel === p) {
                p.phase = '';
                const pending = diagnosticState()?.session.readiness?.filter(layer => !layer.ready).map(layer => layer.layer).join(', ');
                p.message(run.controller.signal.aborted || error.message === 'PREPARATION_TIMEOUT'
                    ? `A coleta não ficou pronta no prazo${pending ? `: falta confirmação de ${pending}` : ''}. Você pode tentar novamente ou enviar o chamado sem reprodução.`
                    : error.message, true);
            }
        } finally {
            clearTimeout(timeout);
            if (p.preparation === run) p.preparation = null;
            if (panel === p) p.refreshDiagnostic();
        }
    })();
    await run.done;
}

async function beginReproduction(p) {
    if (p.busy || p.preparation || p.phase !== 'ready') return;
    let startedAudio = false;
    p.busy = true; p.phase = 'starting'; p.message(''); p.refreshDiagnostic();
    try {
        assertActor(p);
        if (readHelpContext().application !== diagnosticState()?.session.application)
            throw new Error('Volte ao aplicativo da coleta antes de começar a reprodução.');
        if (p.field('support-diagnostic-narration').checked) {
            if (!isSecureContext) throw new Error('Abra a página em HTTPS para incluir a narração.');
            // Same recorder, upload and transcription saga as the ordinary help narrative.
            await createRecorder(p).start(); startedAudio = true;
        }
        // Reconfirm after the microphone prompt, which may have remained open for a while.
        await startDiagnostic();
        assertActor(p); p.phase = ''; p.dialog.close();
    } catch (error) {
        if (startedAudio) {
            try { await p.recorder.stop(); } catch { /* Recorder retains pending chunks for recovery. */ }
        }
        p.phase = diagnosticState()?.session.status === 'Ready' ? 'ready' : '';
        p.message(`${error.message}${startedAudio ? ' O relato já gravado foi preservado para revisão.' : ''}`, true);
    } finally {
        p.busy = false; if (panel === p) p.refreshDiagnostic();
    }
}

export async function finishReproduction() {
    if (!panel) await openHelpPanel();
    const p = panel;
    if (!p || p.finishing) return p?.finishing;
    const reproduced = ['Recording', 'Stopping', 'Draining', 'Consolidating', 'EvidenceReady', 'Expired'].includes(diagnosticState()?.session.status);
    const preparation = p.preparation;
    if (preparation) { preparation.cancelled = true; preparation.controller.abort(); }
    p.phase = reproduced ? 'review' : ''; p.busy = true; p.selectTicket();
    p.field('support-heading').textContent = reproduced ? 'Revisar chamado' : 'Ajuda';
    if (!p.dialog.open) p.dialog.showModal();
    p.field('support-subject').focus();
    p.message('Concluindo a reprodução. O chamado ainda não foi enviado.');
    const work = (async () => {
        try {
            if (preparation) await preparation.done;
            assertActor(p);
            const status = diagnosticState()?.session.status;
            // stopDiagnostic stops admitting actions synchronously. Audio finalization
            // proceeds even when the technical stop cannot be confirmed, and vice versa.
            const ending = ['Preparing', 'Ready', 'Recording', 'Stopping'].includes(status) ? stopDiagnostic() : Promise.resolve();
            const audio = p.recorder?.active ? p.recorder.stop() : Promise.resolve();
            const outcomes = await Promise.allSettled([ending, audio]);
            if (panel !== p) return;
            if (outcomes.some(result => result.status === 'rejected'))
                p.message('Uma parte do encerramento ficou sem confirmação. Seu relato foi preservado; confira o áudio antes de enviar.', true);
            else p.message(reproduced ? 'Reprodução finalizada. Preencha o assunto e revise o relato para enviar o chamado.' : 'Preparação cancelada. Você pode enviar o chamado por texto ou preparar outra reprodução.');
            if (p.recorder?.state === 'completed' && !p.transcribing) void readTranscription(p);
        } catch (error) { if (panel === p) p.message(error.message, true); }
        finally { p.busy = false; p.finishing = null; if (panel === p) p.refreshDiagnostic(); }
    })();
    p.finishing = work; p.refreshDiagnostic();
    return work;
}

function assertActor(p) {
    if (actorKey(readHelpContext()) !== p.actor || !localStorage.getItem('token')) throw new Error('Sua sessão mudou. Entre novamente e abra a ajuda.');
}

async function post(p, endpoint, body, multipart = false, signal) {
    assertActor(p);
    const token = await getAuthenticationToken();
    if (signal?.aborted) throw new Error('A preparação foi interrompida.');
    assertActor(p);
    const response = await fetch(`${getAuthenticationApi()}${endpoint}`, {
        method: 'POST', headers: { Authorization: `Bearer ${token}`, ...(multipart ? {} : { 'Content-Type': 'application/json' }) },
        body: multipart ? body : JSON.stringify(body), signal
    }).catch(() => { throw new Error('Não foi possível concluir. Seu texto foi preservado; tente novamente.'); });
    const result = await response.json().catch(() => null);
    assertActor(p);
    if (!response.ok || !result) throw new Error(response.status === 401 ? 'Sua sessão expirou. Entre novamente.' : 'Não foi possível concluir. Seu texto foi preservado; tente novamente.');
    return result.data ?? result.Data ?? result;
}

function requestContext(p) {
    const c = p.context;
    return { chamadoId: p.id, aplicativo: c.application, modulo: c.module || c.application, tela: c.key, tituloTela: c.title,
        rota: c.route ? '#' + c.route : '', caminho: c.path, fusoHorario: c.timeZone, momentoClienteUtc: c.timestampUtc };
}

async function prepare(p, signal) {
    if (p.prepared) return;
    const request = post(p, '/Central/SuportePrepararChamadoSuporteUseCase', requestContext(p), false, signal);
    let abort;
    const cancelled = signal ? new Promise((_, reject) => {
        abort = () => reject(new Error('A preparação foi interrompida.'));
        signal.addEventListener('abort', abort, { once:true });
        if (signal.aborted) abort();
    }) : null;
    let result;
    try { result = await (cancelled ? Promise.race([request, cancelled]) : request); }
    finally { if (abort) signal.removeEventListener('abort', abort); }
    if (result.chamadoId !== p.id) throw new Error('O servidor não confirmou o rascunho. Tente novamente.');
    p.prepared = true;
}

async function submit(p) {
    if (p.busy || p.preparation || p.transcribing || p.recorder?.active || p.recorder?.pending || p.opened ||
        diagnosticState()?.session.chamadoId === p.id && (diagnosticState().session.status === 'Recording' || ['preparing', 'ready', 'starting'].includes(p.phase))) return;
    if (p.field('support-description').value.length > 20000) { p.message('Reduza a descrição para até 20.000 caracteres antes de enviar.', true); return; }
    p.busy = true; p.message(''); updateControls(p);
    try {
        await prepare(p);
        const result = await post(p, '/Central/SuporteAbrirChamadoSuporteUseCase', {
            chamadoId: p.id, assunto: p.field('support-subject').value.trim(), descricao: p.field('support-description').value.trim()
        });
        if (!result.aberto || result.chamadoId !== p.id) throw new Error('O servidor ainda não confirmou a abertura. Tente novamente.');
        p.opened = true;
        if (diagnosticState()?.session.chamadoId === p.id) {
            // Refresh the existing private references without delaying the protocol or replacing it with collection progress.
            void checkDiagnostic().catch(() => {});
        }
        p.refreshDiagnostic();
        p.message(`Chamado ${result.chamadoId.toUpperCase()} aberto. Seu texto e o contexto da tela foram registrados.`);
    } catch (error) { p.message(error.message, true); }
    finally { p.busy = false; updateControls(p); }
}

function updateControls(p) {
    const capturing = Boolean(p.recorder?.captureActive), active = Boolean(p.recorder?.active), pending = Boolean(p.recorder?.pending);
    const d = diagnosticState();
    const reproducing = d?.session.chamadoId === p.id && (d.session.status === 'Recording' || ['preparing', 'ready', 'starting'].includes(p.phase));
    p.field('support-submit').disabled = p.busy || Boolean(p.preparation) || reproducing || active || pending || p.transcribing || p.opened;
    p.field('support-description').readOnly = active || p.transcribing || p.opened;
    p.field('support-subject').readOnly = p.opened;
    p.field('support-record').hidden = capturing || pending || p.opened;
    p.field('support-record').disabled = !isSecureContext || p.busy || active || p.transcribing;
    p.field('support-stop').hidden = !capturing; p.field('support-stop').disabled = p.recorder?.state === 'stopping';
    p.field('support-resend').hidden = !pending || active; p.field('support-resend').disabled = p.busy;
    p.field('support-refresh').hidden = !p.prepared || p.opened || capturing || pending;
    p.field('support-refresh').disabled = p.busy || p.transcribing;
    p.field('support-new').hidden = !p.opened;
}

async function loadTicketHistory(p, page = 1) {
    const sequence = ++p.historySequence;
    const status = p.field('support-history-status'); status.textContent = 'Consultando seus chamados…';
    for (const name of ['previous', 'next', 'refresh']) p.field(`support-history-${name}`).disabled = true;
    try {
        const result = await post(p, '/Central/SuporteListarMeusChamadosSuporteUseCase', { pagina: page, tamanhoPagina: 10 });
        if (panel !== p || sequence !== p.historySequence) return;
        const items = JSON.parse(result.chamadosJson);
        p.historyPage = result.pagina;
        const list = p.field('support-history-list'); list.replaceChildren();
        for (const item of items) {
            const li = document.createElement('li'), button = document.createElement('button'), metadata = document.createElement('p');
            button.type = 'button'; button.textContent = item.assunto;
            button.onclick = () => void showTicketHistoryDetail(p, item.chamadoId);
            const date = new Date(item.abertoEmUtc).toLocaleString('pt-BR');
            metadata.textContent = `${item.aplicativo} · ${date}`;
            const evidence = document.createElement('span'); evidence.className = 'support-evidence-status';
            evidence.textContent = `Evidências: ${item.evidenciasStatus}`;
            const protocol = document.createElement('small'); protocol.textContent = `Protocolo ${item.chamadoId.toUpperCase()}`;
            li.append(button, protocol, metadata, evidence); list.append(li);
        }
        const pages = Math.max(1, Math.ceil(result.total / result.tamanhoPagina));
        p.field('support-history-page').textContent = `Página ${result.pagina} de ${pages}`;
        status.textContent = result.total ? `${result.total} ${result.total === 1 ? 'chamado aberto' : 'chamados abertos'}.` : 'Você ainda não abriu chamados.';
        p.field('support-history-previous').disabled = result.pagina <= 1;
        p.field('support-history-next').disabled = result.pagina >= pages;
    } catch {
        if (panel === p && sequence === p.historySequence) status.textContent = 'Não foi possível consultar seus chamados. Tente Atualizar; o rascunho foi preservado.';
    } finally {
        if (panel === p && sequence === p.historySequence) p.field('support-history-refresh').disabled = false;
    }
}

async function showTicketHistoryDetail(p, chamadoId) {
    const sequence = ++p.historyDetailSequence;
    try {
        const result = await post(p, '/Central/SuporteConsultarChamadoSuporteUseCase', { chamadoId });
        if (panel !== p || sequence !== p.historyDetailSequence) return;
        if (result.chamadoId !== chamadoId || !result.aberto) throw new Error('Chamado não confirmado.');
        p.field('support-history-subject').textContent = result.assunto;
        p.field('support-history-metadata').textContent = `${result.aplicativo} · Protocolo ${chamadoId.toUpperCase()}`;
        p.field('support-history-description').textContent = result.descricao;
        p.field('support-history-detail').hidden = false;
        p.historyEvidence?.dispose();
        p.historyEvidence = mountDiagnosticEvidence(p.field('support-history-evidence'), chamadoId,
            text => { p.field('support-history-status').textContent = text; },
            async () => { p.field('support-history-description').scrollIntoView({ block: 'nearest' }); }, { readOnly: true });
        p.field('support-history-detail').scrollIntoView({ block: 'nearest' });
    } catch {
        if (panel === p && sequence === p.historyDetailSequence) p.field('support-history-status').textContent = 'Não foi possível abrir esse chamado. Tente novamente.';
    }
}

async function startRecording(p) {
    if (p.busy || p.opened || p.transcribing || p.recorder?.active) return;
    if (!isSecureContext) { p.message('Abra a página em HTTPS para gravar. O chamado por texto continua disponível.'); return; }
    p.busy = true; p.message(''); updateControls(p);
    try {
        await prepare(p);
        createRecorder(p);
        await p.recorder.start();
    } catch (error) { p.message(error.message, true); }
    finally { p.busy = false; updateControls(p); }
}

function createRecorder(p) {
    if (!p.recorder) p.recorder = new SessionRecorder({ actor: p.actor, sessionId: `support:${p.id}`,
            startSession: async () => (await post(p, '/FileUpload/InfraStarSessionUploadUseCase', { entityType: 'ChamadoSuporte', entityId: p.id })).uploadToken,
            sendChunk: async (token, blob, index, final) => {
                const form = new FormData(); form.append('token', token); form.append('chunkIndex', String(index)); form.append('isFinalChunk', String(final));
                form.append('fileName', `audio_chunk_${index}.webm`); form.append('contentType', 'audio/webm'); form.append('fileStream', blob, `audio_chunk_${index}.webm`);
                return post(p, '/FileUpload/InfraSendFileUseCase2', form, true);
            },
            changed: state => {
                if (panel !== p) return;
                const minutes = String(Math.floor(state.elapsed / 60)).padStart(2, '0'), seconds = String(state.elapsed % 60).padStart(2, '0');
                const labels = { starting: 'Preparando microfone…', recording: `Gravando · ${minutes}:${seconds}`, paused: 'Gravação pausada. Aguardando os envios pendentes.', stopping: 'Concluindo gravação…', uploading: 'Enviando áudio…', completed: 'Áudio enviado. Aguardando transcrição…', error: state.error || 'O áudio ficou pendente. Tente reenviar.' };
                p.field('support-audio-status').textContent = state.error || labels[state.state] || '';
                const diagnostic = diagnosticState();
                if (diagnostic?.session.chamadoId === p.id) updateDiagnosticNarration(diagnostic.session.id, { state: state.state, elapsed: state.elapsed, active: p.recorder?.active === true });
                updateControls(p);
                if (state.state === 'completed' && !p.transcribing) void readTranscription(p);
            }
        });
    return p.recorder;
}

async function restoreRecording(p) {
    if (p.prepared || p.busy || p.opened || p.field('support-subject').value || p.field('support-description').value) return;
    try {
        const saved = (await new AudioBufferStore().all()).filter(x => x.actor === p.actor && /^support:[a-f0-9]{32}$/.test(x.sessionId))
            .sort((a,b) => b.created.localeCompare(a.created))[0];
        if (!saved || panel !== p) return;
        p.busy = true; updateControls(p);
        const result = await post(p, '/Central/SuporteConsultarChamadoSuporteUseCase', { chamadoId: saved.sessionId.slice(8) });
        if (result.aberto) { p.message('Há um áudio local de um chamado já enviado. O texto enviado permanece registrado.'); return; }
        p.id = result.chamadoId; p.prepared = true;
        p.context = { ...p.context, application: result.aplicativo, applicationTitle: result.aplicativo, module: result.modulo, key: result.tela, title: result.tela };
        p.refreshContext(); createRecorder(p).pending = saved;
        p.field('support-audio-status').textContent = 'Há um áudio pendente guardado neste navegador. Clique em Reenviar áudio para recuperá-lo.';
    } catch { p.message('Não foi possível verificar gravações pendentes. Os áudios locais foram preservados.', true); }
    finally { p.busy = false; updateControls(p); }
}

async function readTranscription(p) {
    if (p.transcribing || !p.prepared || p.opened) return;
    const sequence = ++p.sequence, originalText = p.field('support-description').value;
    p.transcribing = true; updateControls(p);
    try {
        // Bounded refresh for this explicitly requested recording only; no background application polling.
        for (let attempt = 0; attempt < 90 && sequence === p.sequence && p.dialog.open; attempt++) {
            const result = await post(p, '/Central/SuporteConsultarChamadoSuporteUseCase', { chamadoId: p.id });
            if (sequence !== p.sequence || !p.dialog.open) return;
            if (result.transcricaoStatus === 'completed') {
                const text = result.transcricao || '';
                if (!text.trim()) throw new Error('A transcrição retornou vazia. Tente uma nova gravação.');
                if (p.lastTranscript !== result.sagaId) {
                    const combined = [originalText.trimEnd(), text].filter(Boolean).join('\n\n');
                    p.field('support-description').value = combined; p.lastTranscript = result.sagaId;
                    if (combined.length > 20000) p.message('A transcrição foi preservada. Reduza a descrição para até 20.000 caracteres antes de enviar.', true);
                }
                p.field('support-audio-status').textContent = 'Transcrição recebida. Revise o texto antes de enviar o chamado.';
                p.field('support-description').focus(); return;
            }
            if (result.transcricaoStatus === 'failed') throw new Error(result.erroTranscricao || 'A transcrição não foi concluída. Você pode escrever o relato ou tentar outra gravação.');
            if (result.transcricaoStatus === 'none') { p.field('support-audio-status').textContent = 'Nenhuma gravação enviada para este rascunho.'; return; }
            p.field('support-audio-status').textContent = 'Transcrevendo o relato…'; await wait(2000);
        }
        if (sequence === p.sequence && p.dialog.open) p.field('support-audio-status').textContent = 'A transcrição continua em processamento. Use Consultar transcrição para acompanhar.';
    } catch (error) { if (sequence === p.sequence) p.message(error.message, true); }
    finally { if (sequence === p.sequence) { p.transcribing = false; updateControls(p); } }
}

// Another tab can change the active actor while this dialog contains a private artifact.
window.addEventListener('storage', event => {
    if (event.key !== 'token' || !panel || panel.actor === actorKey(readHelpContext())) return;
    diagnosticState();
    if (!panel) return;
    panel.sequence++; panel.recorder?.dispose(); panel.unsubscribeDiagnostic?.(); panel.evidence?.dispose();
    panel.dialog.close(); panel.dialog.remove(); panel = null;
});
