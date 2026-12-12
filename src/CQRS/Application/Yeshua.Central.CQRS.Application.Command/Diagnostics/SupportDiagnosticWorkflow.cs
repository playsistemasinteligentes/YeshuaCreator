// <operational-spec>
// standard: OPERATIONAL_SUPPORT_ADOPTION_STANDARD
// gates: G7
// depths: D2
// severities: Information,Warning,Error
// modes: notApplicable
// dataClassification: SafeMetadata,IdentifierOnly,NeverCapture
// identities: Application,TenantId,UserId,DiagnosticSessionId,PolicyRevision,TraceId,RootOperationId,OperationId,ExecutionId
// technicalOutcomes: Success,Failure
// businessOutcomes: notApplicable
// evidence: docs/operational/evidencias/issue-89/VALIDATION.md
// </operational-spec>

using Aplication.Interfaces.Services;
using Dominio.Operational;
using Dominio.Saga;
using IRepository.Read;
using IRepository.Write;
using RepositoryInterfaces.Diagnostics;
using RepositoryInterfaces.Patterns.UnitOfWork;
using System.Text.Json;

namespace Command.Diagnostics;

// Application orchestration only. SQL belongs to ISupportDiagnosticStore's repository.
public sealed partial class SupportDiagnosticWorkflow(ISupportDiagnosticStore store, IChamadoSuporteReadRepository tickets,
    IUnitOfWork work, ISupportDiagnosticProbe probe, IySagaWriteRepository sagas, IySagaReadRepository sagaReads, TimeProvider clock, IyFileUploadReadRepository? uploads = null) : ISupportDiagnosticCollector
{
    public SupportDiagnosticSession Start(string id, string chamadoId, int tenant, int user)
    {
        ValidateId(id); ValidateId(chamadoId);
        if (tenant <= 0 || user <= 0) throw new ArgumentException("Sessao invalida.");
        var ticket = tickets.BuscarDoUsuario(chamadoId) ?? throw new ArgumentException("Chamado nao encontrado.");
        if (!Token(ticket.Aplicativo, 100)) throw new ArgumentException("Aplicativo invalido.");
        return Change(id, tenant, user, current =>
        {
            if (current is not null)
            {
                if (current.ChamadoId != chamadoId) throw new ArgumentException("Sessao ja vinculada.");
                return current;
            }
            var now = clock.GetUtcNow();
            var created = new SupportDiagnosticSession {
                Id = id, ChamadoId = chamadoId, TenantId = tenant, UserId = user, Application = ticket.Aplicativo,
                PolicyRevision = Guid.NewGuid().ToString("N"), StartedAtUtc = now, ExpiresAtUtc = now.AddMinutes(10),
                Readiness = [new("Front", false, "Aguardando a verificacao da aba e do armazenamento de sessao."),
                    new("API", false, "Aguardando aplicacao da politica."), new("Worker", false, "Aguardando sincronizador."),
                    new("Collector", false, "Nao verificado."), new("Loki", false, "Nao verificado."), new("Tempo", false, "Nao verificado.")],
                Audit = [new("Started", now, user)]
            };
            Schedule(created, created.ExpiresAtUtc.AddSeconds(15));
            return created;
        });
    }

    public async Task<SupportDiagnosticSession> CheckAsync(string id, int tenant, int user, CancellationToken token)
    {
        var session = Read(id, tenant, user);
        if (session.Status == "EvidenceReady") { RefreshEvidence(id, tenant, user); return session; }
        if (session.Status is not ("Preparing" or "Ready")) return session;
        IReadOnlyList<DiagnosticLayer> readiness;
        try { readiness = await probe.CheckAsync(session, token); }
        catch { readiness = [new("Pipeline", false, "Falha ao verificar prontidao. A operacao normal permanece disponivel.")]; }
        return Change(id, tenant, user, current =>
        {
            current = Required(current);
            if (current.Status is not ("Preparing" or "Ready")) return current;
            current.Readiness = readiness.Take(8).ToList();
            if (new[] { "API", "Worker", "Collector", "Loki", "Tempo" }.All(layer =>
                current.Readiness.Any(item => item.Layer == layer && item.Ready)))
            {
                current.Status = "Ready"; current.ReadyAtUtc = clock.GetUtcNow();
            }
            else current.Status = "Preparing";
            return current;
        });
    }

    public SupportDiagnosticSession Record(string id, int tenant, int user) => Change(id, tenant, user, current =>
    {
        current = Required(current);
        if (current.Status == "Recording") return current;
        if (current.Status != "Ready" || current.ReadyAtUtc < clock.GetUtcNow().AddSeconds(-10))
            throw new ArgumentException("A prontidao precisa ser confirmada antes da demonstracao.");
        current.Readiness.RemoveAll(layer => layer.Layer == "Front");
        current.Readiness.Add(new("Front", true, "A aba confirmou suporte e armazenamento antes de solicitar a demonstracao."));
        current.Status = "Recording"; current.RecordingAtUtc = clock.GetUtcNow();
        current.Audit.Add(new("Recording", clock.GetUtcNow(), user));
        return current;
    });

    public SupportDiagnosticSession Append(string id, int tenant, int user, string eventsJson)
    {
        if (eventsJson is null || eventsJson.Length > 65536) throw new ArgumentException("Lote diagnostico extenso.");
        var events = JsonSerializer.Deserialize(eventsJson, SupportDiagnosticJson.Default.ListDiagnosticTimelineEvent)
            ?? throw new ArgumentException("Lote invalido.");
        if (events.Count > 25) throw new ArgumentException("Lote diagnostico extenso.");
        return Change(id, tenant, user, current =>
        {
            current = Required(current);
            if (current.Status is not ("Recording" or "Draining")) return current;
            foreach (var item in events)
            {
                ValidateEvent(item, current);
                if (current.Timeline.Any(existing => existing.Id == item.Id)) continue;
                if (current.Timeline.Count >= 100) { current.CaptureLimitReached = true; break; }
                if (current.Status == "Draining" && item.Timestamp > current.StoppedAtUtc) continue;
                current.Timeline.Add(item);
            }
            return current;
        });
    }

    public SupportDiagnosticSession Stop(string id, int tenant, int user, string? receiptJson = null)
    {
        DiagnosticStopReceipt? receipt = null;
        if (!string.IsNullOrEmpty(receiptJson))
        {
            if (receiptJson.Length > 4096) throw new ArgumentException("Recibo extenso.");
            receipt = JsonSerializer.Deserialize(receiptJson, SupportDiagnosticJson.Default.DiagnosticStopReceipt)
                ?? throw new ArgumentException("Recibo invalido.");
            if (receipt.PendingEventIds is null || receipt.PendingEventIds.Count > 100 ||
                receipt.PendingEventIds.Any(value => !Guid.TryParseExact(value,"N",out _))) throw new ArgumentException("Recibo invalido.");
        }
        return Change(id, tenant, user, current =>
    {
        current = Required(current);
        if (current.Status is "Draining" or "Consolidating" or "EvidenceReady" or "Expired") return current;
        var now = clock.GetUtcNow();
        current.StopReceipt = receipt;
        current.Status = "Draining"; current.StoppedAtUtc = now;
        current.DrainUntilUtc = now.AddSeconds(30) < current.ExpiresAtUtc ? now.AddSeconds(30) : current.ExpiresAtUtc;
        current.Audit.Add(new("Stopped", now, user));
        var scheduled = sagaReads.FirstByCorrelationId(Guid.Parse(current.Id).ToString("D"));
        // Collector tail sampling waits 10s, then batches for up to 2s. This is
        // ingestion grace, not additional D2 admission/draining or faster polling.
        if (scheduled is not null) sagas.UpdateNextExecutionAt(scheduled.id, current.DrainUntilUtc.Value.AddSeconds(15).UtcDateTime);
        else Schedule(current, current.DrainUntilUtc.Value.AddSeconds(15));
        return current;
    });
    }

    public SupportDiagnosticSession Read(string id, int tenant, int user) => Change(id, tenant, user, Required);

    public DiagnosticLease? Authorize(DiagnosticRequest request, int tenant, int user, string application,
        string instanceId, string environment, string version, string commit, bool continuation)
    {
        ValidateId(request.SessionId); ValidateId(request.PolicyRevision); ValidateId(instanceId);
        DiagnosticLease? lease = null;
        Change(request.SessionId, tenant, user, current =>
        {
            current = Required(current);
            var now = clock.GetUtcNow();
            if (current.PolicyRevision != request.PolicyRevision || current.Application != application ||
                request.StartedAtUtc < current.StartedAtUtc || request.StartedAtUtc > now ||
                current.Status is not ("Preparing" or "Ready" or "Recording" or "Draining") ||
                current.Status == "Draining" && (!continuation || request.StartedAtUtc > current.StoppedAtUtc || now >= current.DrainUntilUtc))
                return current;
            if (!current.Participants.Any(p => p.InstanceId == instanceId))
            {
                // 100 Front events + at most 8 process allocations of 50 captures = 500.
                if (current.Participants.Count >= 8) { current.CaptureLimitReached = true; return current; }
                if (!Token(environment, 100) || !Token(version, 100) || !Token(commit, 128)) return current;
                current.Participants.Add(new(instanceId, application, environment, version, commit));
            }
            var until = now.AddSeconds(5);
            if (until > current.ExpiresAtUtc) until = current.ExpiresAtUtc;
            if (current.DrainUntilUtc is { } drain && until > drain) until = drain;
            lease = new(new(current.Id, current.PolicyRevision, current.StartedAtUtc), tenant, user, application,
                current.ExpiresAtUtc, until, 50, current.Status, current.StoppedAtUtc, current.DrainUntilUtc);
            return current;
        });
        return lease;
    }

    // The standard saga worker owns this transaction; never begin/commit a second one.
    public DiagnosticCollectionRequest? PrepareCollectionWithinTransaction(string id, int tenant, int user)
    {
        var session = ChangeWithinTransaction(id, tenant, user, current =>
        {
            current = Required(current);
            if (current.Status == "EvidenceReady") return current;
            if (current.Status != "Expired" && (current.Status is not ("Draining" or "Consolidating") ||
                current.DrainUntilUtc > clock.GetUtcNow())) throw new ArgumentException("Drenagem em andamento.");
            current.Status = "Consolidating"; return current;
        });
        return session.Status == "EvidenceReady" ? null : CollectionRequest(session);
    }

    // Only Outbox delivery calls this method, outside its SQL transaction.
    public async Task<DiagnosticCollectionResult> CollectAsync(DiagnosticCollectionRequest request, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        ValidateId(request.SessionId);
        var session = Required(store.Load(request.SessionId, request.TenantId, request.UserId));
        ValidateCollection(request, session);
        if (session.Status is not ("Consolidating" or "EvidenceReady"))
            throw new ArgumentException("Coleta nao preparada.");
        var (loki, tempo) = CollectionQueries(session);
        DiagnosticEvidenceSummary summary;
        try { summary = await probe.SummarizeAsync(session, loki, tempo, token); }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
        catch { summary = new(null, [], ["Loki/Tempo nao confirmaram evidencias retidas."]); }
        token.ThrowIfCancellationRequested();
        return new(request, summary);
    }

    private static DiagnosticCollectionRequest CollectionRequest(SupportDiagnosticSession session)
        => new(session.Id, session.ChamadoId, session.PolicyRevision, session.TenantId, session.UserId,
            session.StartedAtUtc, session.DrainUntilUtc ?? session.ExpiresAtUtc);

    private static void ValidateCollection(DiagnosticCollectionRequest request, SupportDiagnosticSession session)
    {
        if (request != CollectionRequest(session)) throw new ArgumentException("Retorno fora do escopo da coleta.");
    }

    private static (string Loki, string Tempo) CollectionQueries(SupportDiagnosticSession session)
    {
        // JSON operational envelopes have identity under Data; extract only the scoped metadata.
        var loki = "{service_name=\"" + session.Application + "\"} | json diagnostic_session=\"Data.DiagnosticSessionId\", tenant=\"Data.TenantId\", actor=\"Data.UserId\" | diagnostic_session=\"" + session.Id +
            "\" | tenant=\"" + session.TenantId + "\" | actor=\"" + session.UserId + "\"";
        var tempo = "{ span.yeshua.diagnostic_session_id = \"" + session.Id + "\" && span.yeshua.tenant_id = " + session.TenantId + " && span.enduser.id = " + session.UserId + " }";
        return (loki, tempo);
    }

    public void ApplyCollectionWithinTransaction(DiagnosticCollectionResult result, string id, int tenant, int user)
        => ChangeWithinTransaction(id, tenant, user, current =>
        {
            var session = Required(current);
            ValidateCollection(result.Request, session);
            if (session.Status == "EvidenceReady") return session;
            if (session.Status != "Consolidating") throw new ArgumentException("Coleta nao preparada.");
            var (loki, tempo) = CollectionQueries(session);
            var summary = result.Summary ?? throw new ArgumentException("Retorno da coleta invalido.");
            var gaps = summary.Gaps.ToList();
            if (session.StoppedAtUtc is null) gaps.Add("Sessao expirou sem encerramento confirmado; eventos finais podem estar ausentes.");
            if (session.StoppedAtUtc is not null && session.StopReceipt is null) gaps.Add("Encerramento sem recibo dos eventos pendentes do Front.");
            if (session.StopReceipt is { } receipt)
            {
                if (receipt.CaptureGap) gaps.Add("Front informou perda de captura no encerramento.");
                if (receipt.PendingEventIds.Except(session.Timeline.Select(e => e.Id)).Any())
                    gaps.Add("Eventos declarados no encerramento nao foram recebidos antes da consolidacao.");
            }
            if (!session.Readiness.Any(layer => layer.Layer == "Front" && layer.Ready)) gaps.Add("Demonstracao nao foi iniciada com prontidao completa.");
            if (session.Timeline.Any(item => item.PolicyApplied == false)) gaps.Add("Houve chamadas sem confirmacao de aplicacao da politica D2.");
            if (session.Timeline.Any(item => item.ErrorCode == "CaptureGap")) gaps.Add("O Front informou falha ou perda na captura.");
            if (session.CaptureLimitReached) gaps.Add("Limite de captura atingido.");
            if (session.Timeline.Count == 0) gaps.Add("Nenhuma acao do Front foi recebida.");
            if (summary.TraceIds.Length == 0) gaps.Add("Nenhum trace retido confirmado.");
            var coverage = session.Timeline.Where(item => item.Kind == "Http").Select(item =>
            {
                var expected = ExpectedCorrelation(item);
                return new DiagnosticCoverage(item.Id, expected, expected is not null && summary.LogCorrelations.Contains(expected),
                    expected is not null && summary.TraceCorrelations.Contains(expected));
            }).ToArray();
            foreach (var item in coverage)
            {
                if (item.Expected is null) gaps.Add("Chamada sem identidade causal completa: " + item.EventId);
                if (!item.LogConfirmed) gaps.Add("Log correlacionado nao confirmado para chamada: " + item.EventId);
                if (!item.TraceConfirmed) gaps.Add("Span correlacionado nao confirmado para chamada: " + item.EventId);
            }
            // A stray search hit can never turn an unobserved/uncorrelated reproduction into Complete.
            if (coverage.Length == 0) gaps.Add("Nenhuma chamada HTTP com cobertura verificavel foi observada.");
            foreach (var admitted in session.Timeline.Where(e => e.Kind == "HttpStarted"))
                if (!session.Timeline.Any(e => e.Kind == "Http" && e.RequestEventId == admitted.Id))
                    gaps.Add("Chamada admitida sem termino confirmado dentro da coleta: " + admitted.Id);
            foreach (var completed in session.Timeline.Where(e => e.Kind == "Http"))
                if (!session.Timeline.Any(e => e.Kind == "HttpStarted" && e.Id == completed.RequestEventId))
                    gaps.Add("Admissao da chamada nao confirmada: " + completed.Id);
            foreach (var correlation in summary.LogCorrelations.Except(summary.TraceCorrelations))
                gaps.Add("Execucao presente em Loki sem span confirmado: " + correlation.ExecutionId);
            foreach (var correlation in summary.TraceCorrelations.Except(summary.LogCorrelations))
                gaps.Add("Execucao presente em Tempo sem log confirmado: " + correlation.ExecutionId);
            var completeness = gaps.Count == 0 ? "Complete" : session.Timeline.Count == 0 ? "Inconclusive" : "Partial";
            var bundle = new DiagnosticEvidenceBundle(2, session.Id, session.ChamadoId, session.StartedAtUtc,
                session.DrainUntilUtc ?? session.ExpiresAtUtc, completeness,
                $"{session.Timeline.Count} eventos do Front; {session.Timeline.Count(item => item.Kind == "Http")} chamadas HTTP; " +
                    $"{session.Timeline.Count(item => item.Kind == "Error")} erros do Front; {session.Timeline.Count(item => item.Visible == false)} resultados sem visibilidade. " +
                    "Causa ainda nao determinada; HTTP 200 nao comprova resultado visual.",
                session.Timeline.OrderBy(item => item.Timestamp).ToArray(), session.Participants, loki, tempo,
                summary, gaps.Distinct().ToArray())
                { PolicyRevision = session.PolicyRevision, Narration = NarrationReference(session), Coverage = coverage,
                    UpdatedAtUtc = clock.GetUtcNow(), Snapshots = session.Snapshots, Artifacts = session.Artifacts,
                    Classifications = Classify(session, gaps) };
            // The session/enrichment were re-read under the same lock as the final saga write.
            store.SaveBundle(session, bundle); session.Status = "EvidenceReady";
            session.Audit.Add(new("EvidenceReady", clock.GetUtcNow(), user)); return session;
        });

    private static DiagnosticCorrelation? ExpectedCorrelation(DiagnosticTimelineEvent item)
    {
        if (item.TraceId is not { Length: 32 } || !item.TraceId.All(char.IsAsciiHexDigit) ||
            item.TraceId.All(c => c == '0') || string.IsNullOrEmpty(item.RootOperationId) ||
            string.IsNullOrEmpty(item.OperationId) || string.IsNullOrEmpty(item.ExecutionId)) return null;
        return new(item.TraceId.ToLowerInvariant(), item.RootOperationId, item.OperationId, item.ExecutionId);
    }

    public DiagnosticEvidenceBundle? RefreshEvidence(string id, int tenant, int user)
    {
        DiagnosticEvidenceBundle? result = null;
        Change(id, tenant, user, current =>
        {
            current = Required(current); result = store.LoadBundle(id, tenant, user);
            if (result is null) return current;
            var narration = NarrationReference(current);
            var legacyComplete = result.ContractVersion < 2 && result.Completeness == "Complete";
            if (legacyComplete)
                result = result with { Completeness = "Partial", Gaps = result.Gaps.Append("Manifesto anterior sem verificacao causal por chamada; cobertura integral nao comprovada.").Distinct().ToArray() };
            if (legacyComplete || result.Narration != narration || !result.Snapshots.Select(s => s.Id).SequenceEqual(current.Snapshots.Select(s => s.Id)) ||
                !result.Artifacts.SequenceEqual(current.Artifacts))
            {
                result = result with { Narration = narration, Snapshots = current.Snapshots.ToArray(),
                    Artifacts = current.Artifacts.ToArray(), UpdatedAtUtc = clock.GetUtcNow(),
                    Classifications = Classify(current, result.Gaps) };
                store.SaveBundle(current, result);
            }
            return current;
        });
        return result;
    }

    private DiagnosticNarrationReference? NarrationReference(SupportDiagnosticSession session)
    {
        var ticket = tickets.BuscarDoUsuario(session.ChamadoId);
        // Sending the ticket is the existing explicit human review. The report and
        // transcript remain NeverCapture; the manifest contains only this private reference.
        if (ticket is not { Status: 1, UploadId: not null, StepStatus: 5 }) return null;
        var upload = uploads?.FirstById(ticket.UploadId.Value);
        if (upload is not null && (upload.tenantid != session.TenantId || upload.userid != session.UserId ||
            upload.entitytype != "ChamadoSuporte" || upload.entityid != session.ChamadoId)) return null;
        DateTimeOffset? expiry = upload is not null && upload.createdat > DateTime.MinValue
            ? new DateTimeOffset(DateTime.SpecifyKind(upload.createdat, DateTimeKind.Utc)).AddDays(7) : null;
        return new(session.ChamadoId, ticket.UploadId.Value, "IdentifierOnly",
            "Consulta privada do chamado pelo mesmo tenant e usuario; texto revisado NeverCapture permanece no chamado.",
            expiry, upload?.filesize > 0 ? upload.filesize : null, "NotInspected");
    }

    private void Schedule(SupportDiagnosticSession session, DateTimeOffset at)
    {
        var saga = new ConsolidarEvidenciaDiagnosticaSaga();
        saga.Start(session.Id, "SessaoDiagnosticaChamado"); saga.SetCorrelationId(session.Id);
        saga.NextExecutionAt = at.UtcDateTime; saga.GetCurrent()?.SetPending(saga.NextExecutionAt);
        sagas.Save(saga);
    }

    private SupportDiagnosticSession Change(string id, int tenant, int user,
        Func<SupportDiagnosticSession?, SupportDiagnosticSession> change)
    {
        ValidateId(id);
        work.BeginTran();
        try
        {
            var result = ChangeWithinTransaction(id, tenant, user, change);
            work.Commit(); return result;
        }
        catch { work.Rollback(); throw; }
    }

    private SupportDiagnosticSession ChangeWithinTransaction(string id, int tenant, int user,
        Func<SupportDiagnosticSession?, SupportDiagnosticSession> change)
    {
        ValidateId(id);
        store.Lock(id, tenant, user);
        var current = store.Load(id, tenant, user);
        if (current is not null && (current.TenantId != tenant || current.UserId != user)) throw new ArgumentException("Sessao nao encontrada.");
        if (current is not null && current.Status is not ("Expired" or "Consolidating" or "EvidenceReady") && current.ExpiresAtUtc <= clock.GetUtcNow())
        {
            current.Status = "Expired"; current.Audit.Add(new("Expired", clock.GetUtcNow(), user));
        }
        if (current?.Status == "Draining" && current.DrainUntilUtc <= clock.GetUtcNow())
        {
            current.Status = "Consolidating"; current.Audit.Add(new("Drained", clock.GetUtcNow(), user));
        }
        current = change(current); store.Save(current); return current;
    }

    private static SupportDiagnosticSession Required(SupportDiagnosticSession? session) => session ?? throw new ArgumentException("Sessao nao encontrada.");
    private static void ValidateId(string id) { if (id is null || id.Length != 32 || !Guid.TryParseExact(id, "N", out _)) throw new ArgumentException("Identificador invalido."); }
    private static bool Token(string? value, int length) => value is { Length: > 0 } && value.Length <= length &&
        value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.' or ':' or '/' or '{' or '}');
    private static bool Label(string value, int limit) => value.Length <= limit &&
        value.All(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) && !char.IsControl(c) || c is '-' or '_' or '.' or '(' or ')');
    private void ValidateEvent(DiagnosticTimelineEvent item, SupportDiagnosticSession session)
    {
        if (item is null) throw new ArgumentException("Evento invalido.");
        ValidateId(item.Id);
        if (item.Application != session.Application || !Token(item.Screen, 100) ||
            item.Kind is not ("Navigation" or "Action" or "HttpStarted" or "Http" or "Error" or "Visual") ||
            item.Action is not ("Navigate" or "Read" or "Detail" or "Edit" or "New" or "Save" or "Delete" or "DeclaredAction" or "Request" or "ScriptError" or "UnhandledRejection" or "Result") ||
            item.Timestamp < session.StartedAtUtc || item.Timestamp > clock.GetUtcNow().AddSeconds(30) ||
            item.Entity is not null && !Token(item.Entity, 100) ||
            item.RecordId is not null && !(long.TryParse(item.RecordId, out _) || Guid.TryParse(item.RecordId, out _)) ||
            item.Endpoint is not null && !Token(item.Endpoint, 200) ||
            item.Method is not null && item.Method is not ("GET" or "POST" or "PUT" or "PATCH" or "DELETE") ||
            item.Status is < 0 or > 599 || item.DurationMs is < 0 or > 600000 ||
            item.ErrorCode is not null && item.ErrorCode is not ("ScriptError" or "UnhandledRejection" or "NetworkError" or "CaptureGap") ||
            item.Version is not null && !Token(item.Version, 100) ||
            item.Tab is not null && !Label(item.Tab, 100) ||
            item.ActionName is not null && !Token(item.ActionName, 100) ||
            item.Module is not null && !Label(item.Module, 100) ||
            item.ScreenTitle is not null && !Label(item.ScreenTitle, 160) ||
            item.RouteTemplate is not null && !Token(item.RouteTemplate, 150) ||
            item.CausationEventId is not null && !Guid.TryParseExact(item.CausationEventId, "N", out _) ||
            item.RequestEventId is not null && !Guid.TryParseExact(item.RequestEventId, "N", out _) ||
            item.Fields is not null && (item.Fields.Count > 50 || item.Fields.Any(field => field is null || !Token(field.Name, 100) ||
                field.Classification is not ("NeverCapture" or "IdentifierOnly" or "SafeMetadata" or "UserApproved"))) ||
            new[] { item.TraceId, item.RootOperationId, item.OperationId, item.ExecutionId }.Any(value => value is not null &&
                (value.Length > 128 || !value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.' or ':'))))
            throw new ArgumentException("Evento diagnostico invalido. Valores de campos e mensagens brutas nao sao aceitos.");
    }
}
