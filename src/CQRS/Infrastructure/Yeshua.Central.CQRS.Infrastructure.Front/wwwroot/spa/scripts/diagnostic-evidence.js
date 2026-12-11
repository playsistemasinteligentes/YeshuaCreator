import { diagnosticState, diagnosticCommand, flushDiagnosticEvents, saveDiagnosticSnapshot } from './diagnostic-session.js?v=20261211-help-history01';

// The optional image contains only this explicit structural model. No source image,
// DOM serialization, form value, user text or screen pixel can enter the renderer.
export function renderSnapshotImage(snapshot) {
    const escape = value => String(value).replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&apos;'}[c]));
    const rows = ['Yeshua - snapshot sanitizado v1', `${snapshot.application} / ${snapshot.screen}`,
        `${snapshot.view} | visible=${snapshot.visible}`,
        ...snapshot.fields.map(f => `${f.name} | ${f.classification} | visible=${f.visible} | enabled=${f.enabled}`)];
    return `<svg xmlns="http://www.w3.org/2000/svg" width="800" height="${rows.length * 24 + 32}" role="img" aria-label="Snapshot sanitizado"><rect width="100%" height="100%" fill="white"/>` +
        rows.map((row, i) => `<text x="16" y="${i * 24 + 24}" fill="black" font-family="monospace" font-size="14">${escape(row)}</text>`).join('') + '</svg>';
}

export function mountDiagnosticEvidence(container, ticketId, message, readNarration, options = {}) {
    container.innerHTML = `<h3>Evidências do chamado</h3>
        <p>Snapshots registram estrutura e visibilidade. Imagens usam somente esse conteúdo sanitizado, com revisão e acesso privado por sete dias.</p>
        <button type="button" data-evidence="preview">Revisar imagem sanitizada</button>
        <section data-evidence="review" hidden><img data-evidence="image" alt="Prévia da imagem sanitizada" style="max-width:100%">
            <p>Confira a prévia. Valores dos campos e pixels da tela original foram excluídos.</p>
            <label><input type="checkbox" data-evidence="consent">Revisei e autorizo incluir esta imagem sanitizada no chamado.</label>
            <button type="button" data-evidence="approve" disabled>Incluir imagem revisada</button>
            <button type="button" data-evidence="cancel">Cancelar prévia</button></section>
        <label>Identificador do chamado <input data-evidence="ticket" maxlength="32" autocomplete="off"></label>
        <button type="button" data-evidence="list">Consultar coletas deste chamado</button>
        <ul data-evidence="sessions"></ul><section data-evidence="bundle"></section>`;
    const field = name => container.querySelector(`[data-evidence="${name}"]`);
    field('ticket').value = ticketId;
    field('ticket').readOnly = options.readOnly === true;
    field('preview').hidden = options.readOnly === true;
    let preview = null, objectUrl = null, generation = 0, busy = false, disposed = false;
    const closePreview = () => { preview = null; field('review').hidden = true; field('consent').checked = false; field('consent').disabled = true; field('approve').disabled = true;
        field('image').removeAttribute('src'); if (objectUrl) URL.revokeObjectURL(objectUrl); objectUrl = null; };
    const showImage = content => { if (objectUrl) URL.revokeObjectURL(objectUrl);
        objectUrl = URL.createObjectURL(new Blob([content], { type:'image/svg+xml' }));
        const expected = objectUrl; field('consent').disabled = true;
        field('image').onload = () => { if (!disposed && objectUrl === expected) field('consent').disabled = false; };
        field('image').onerror = () => { if (!disposed && objectUrl === expected) { closePreview(); message('A prévia não foi exibida. A imagem não foi confirmada.', true); } };
        field('image').src = objectUrl; field('review').hidden = false; };
    async function action(work) {
        if (busy || disposed) return;
        const current = ++generation; busy = true;
        try { await work(() => current === generation); }
        catch { if (current === generation) message('Não foi possível confirmar a evidência. Consulte novamente; o aplicativo continua disponível.', true); }
        finally { busy = false; }
    }
    field('preview').onclick = () => void action(async valid => {
        await flushDiagnosticEvents(); if (!valid()) return;
        const d = diagnosticState(); preview = d?.snapshotDraft ?? d?.session.snapshots?.at(-1);
        if (!preview) { message('Reproduza uma ação com resultado visual para criar o snapshot sanitizado.'); return; }
        field('consent').checked = false; field('approve').disabled = true;
        showImage(renderSnapshotImage(preview));
    });
    field('consent').onchange = () => { field('approve').disabled = !preview || !field('consent').checked; };
    field('cancel').onclick = closePreview;
    field('approve').onclick = () => void action(async valid => {
        if (!preview || !field('consent').checked) return;
        await saveDiagnosticSnapshot(preview, true); if (!valid()) return;
        closePreview(); message('Imagem sanitizada revisada vinculada ao chamado.');
    });
    field('list').onclick = () => void action(async valid => {
        closePreview(); const ticket = field('ticket').value.trim().toLowerCase();
        if (!/^[a-f0-9]{32}$/.test(ticket)) { message('Informe o identificador completo do chamado.'); return; }
        const data = await diagnosticCommand('ConsultarColetasDiagnosticasChamado', { chamadoId:ticket });
        if (!valid()) return;
        const list = field('sessions'); list.replaceChildren();
        for (const session of JSON.parse(data.coletasJson)) {
            const li = document.createElement('li'), button = document.createElement('button'); button.type = 'button';
            button.textContent = `${session.application} · ${session.status} · ${session.startedAtUtc}`;
            button.onclick = () => void action(async isCurrent => {
                const result = await diagnosticCommand('ConsultarDiagnosticoChamado', { diagnosticSessionId:session.id, chamadoId:ticket });
                if (isCurrent()) renderBundle(result.manifestoJson ? JSON.parse(result.manifestoJson) : null, session);
            }); li.append(button); list.append(li);
        }
        if (!list.children.length) list.textContent = 'Nenhuma coleta disponível para este chamado e usuário.';
    });
    function renderBundle(bundle, session) {
        const root = field('bundle'); root.replaceChildren();
        if (!bundle) { root.textContent = session ? `Coleta ${session.status}: pacote ainda indisponível.` : ''; return; }
        const add = (tag, text, target = root) => { const node = document.createElement(tag); node.textContent = text; target.append(node); return node; };
        add('h4', `Chamado ${bundle.chamadoId} · ${bundle.completeness}`);
        add('p', `Período do pacote: ${bundle.fromUtc || 'não informado'} — ${bundle.toUtc || 'não informado'}. Manifesto atualizado: ${bundle.updatedAtUtc || 'não informado'}.`);
        for (const build of bundle.builds || []) add('p', `${build.application} · ${build.environment} · versão ${build.version} · commit ${build.commitSha}`);
        add('p', bundle.conclusion);
        for (const classification of bundle.classifications || []) add('p', `${classification.code}: ${classification.explanation}`);
        for (const gap of bundle.gaps || []) add('p', `Lacuna: ${gap}`);
        const timeline = add('ol', '');
        for (const event of bundle.timeline || []) {
            const row = add('li', '', timeline), button = add('button', `${event.timestamp} · ${event.screen} · ${event.action}${event.status ? ` · HTTP ${event.status}` : ''}`, row);
            button.type = 'button';
            button.onclick = () => {
                root.querySelector('[data-correlation]')?.remove(); const detail = add('section', ''); detail.dataset.correlation = event.id;
                const coverage = bundle.coverage?.find(c => c.eventId === event.id);
                const linked = bundle.timeline.filter(e => e.id === event.causationEventId || e.causationEventId === (event.causationEventId || event.id));
                add('h5', 'Ação e evidências correlacionadas', detail);
                add('p', linked.map(e => `${e.kind}: ${e.action}${e.visible === false ? ' (sem visibilidade)' : ''}`).join(' · ') || 'Sem ligação causal recebida.', detail);
                add('p', coverage ? `Loki: ${coverage.logConfirmed ? 'confirmado' : 'lacuna'} · Tempo: ${coverage.traceConfirmed ? 'confirmado' : 'lacuna'}` : 'Evento de interface; selecione a chamada HTTP para verificar Loki/Tempo.', detail);
                if (coverage?.expected) add('pre', JSON.stringify(coverage.expected, null, 2), detail);
                for (const snapshot of bundle.snapshots?.filter(s => s.causationEventId === event.id) || []) add('pre', JSON.stringify(snapshot, null, 2), detail);
            };
        }
        for (const artifact of bundle.artifacts || []) {
            const button = add('button', Date.parse(artifact.expiresAtUtc) <= Date.now() ? 'Imagem expirada' : 'Abrir imagem revisada'); button.type = 'button';
            button.disabled = Date.parse(artifact.expiresAtUtc) <= Date.now();
            button.onclick = () => void action(async valid => {
                const data = await diagnosticCommand('ConsultarArtefatoDiagnosticoChamado', { diagnosticSessionId:bundle.sessionId, artifactId:artifact.id });
                if (!valid()) return;
                closePreview(); showImage(JSON.parse(data.artefatoJson).content); field('consent').closest('label').hidden = true;
            });
            add('p', `Imagem privada · ${artifact.sizeBytes} bytes · SHA-256 ${artifact.sha256} · expira ${artifact.expiresAtUtc}`);
        }
        if (bundle.narration) {
            add('p', 'Narração revisada disponível no chamado privado. Não copiada para logs ou manifesto.');
            const button = add('button', 'Abrir relato revisado'); button.type = 'button';
            button.onclick = () => void action(() => readNarration(bundle.chamadoId));
        }
        const references = add('details', ''); add('summary', 'Referências técnicas restritas da sessão', references);
        add('p', 'Consultas para investigação autorizada. Não concedem acesso aos backends.', references);
        add('pre', `Loki: ${bundle.lokiQuery}\nTempo: ${bundle.tempoQuery}\nTraceIds: ${(bundle.summary?.traceIds || []).join(', ')}`, references);
    }
    return {
        render(bundle, session) { if (disposed) return; field('preview').disabled = !diagnosticState()?.snapshotDraft && !session?.snapshots?.length;
            field('consent').closest('label').hidden = false; renderBundle(bundle, session); },
        dispose() { if (disposed) return; disposed = true; generation++; closePreview(); container.replaceChildren(); }
    };
}
