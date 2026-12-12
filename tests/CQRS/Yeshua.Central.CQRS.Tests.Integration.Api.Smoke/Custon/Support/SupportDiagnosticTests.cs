using Aplication.Interfaces.Services;
using Command.Receivers.UseCase;
using Command.UseCase;
using System.Security.Claims;
using Command.Diagnostics;
using Dominio.Operational;
using Dominio.Patterns.Saga;
using IRepository.Read;
using IRepository.Write;
using Repositorio.Outputs;
using RepositoryInterfaces.Diagnostics;
using RepositoryInterfaces.Patterns.UnitOfWork;
using System.Reflection;
using System.Text.Json;
using Yeshua.Generated.OperationalControl;

namespace Yeshua.Central.CQRS.Tests.Integration.Api.Smoke.Custon.Support;

public sealed class SupportDiagnosticTests
{
    [Fact]
    public async Task Readiness_is_required_and_partial_pipeline_names_the_missing_layer()
    {
        var f = new Fixture(); var session = f.Start();
        Assert.Equal("Preparing", session.Status); Assert.Equal(1, f.Scheduled);
        Assert.Equal(session.ExpiresAtUtc.AddSeconds(15).UtcDateTime, f.ScheduledAt);
        Assert.Throws<ArgumentException>(() => f.Workflow.Record(f.Id, 2, 7));
        f.Probe.Missing = "Tempo";
        session = await f.Workflow.CheckAsync(f.Id, 2, 7, default);
        Assert.Equal("Preparing", session.Status);
        Assert.Contains(session.Readiness, layer => layer.Layer == "Tempo" && !layer.Ready);
        f.Probe.Missing = "";
        Assert.Equal("Ready", (await f.Workflow.CheckAsync(f.Id, 2, 7, default)).Status);
        f.Clock.Now += TimeSpan.FromSeconds(11);
        Assert.Throws<ArgumentException>(() => f.Workflow.Record(f.Id, 2, 7));
        await f.Workflow.CheckAsync(f.Id, 2, 7, default);
        Assert.Equal("Recording", f.Workflow.Record(f.Id, 2, 7).Status);
        Assert.Equal(0, f.Ticket.Status);
    }

    [Fact]
    public async Task Starting_stopping_and_consolidating_are_idempotent_and_do_not_open_the_ticket()
    {
        var f = new Fixture(); var started = f.Start();
        Assert.Equal(started.PolicyRevision, f.Start().PolicyRevision); Assert.Equal(1, f.Scheduled);
        await f.Ready();
        var stopped = f.Workflow.Stop(f.Id, 2, 7);
        Assert.Equal("Draining", stopped.Status); Assert.Equal(f.Clock.Now.AddSeconds(30), stopped.DrainUntilUtc);
        Assert.Equal(stopped.DrainUntilUtc!.Value.AddSeconds(15).UtcDateTime,f.ScheduledAt);
        f.Workflow.Stop(f.Id, 2, 7); Assert.Equal(1, f.Rescheduled); Assert.Equal(1, f.Scheduled);
        await Assert.ThrowsAsync<ArgumentException>(() => f.ConsolidateAsync(f.Id, 2, 7, default));
        f.Clock.Now += TimeSpan.FromSeconds(31);
        Assert.Equal("Consolidating",f.Workflow.Read(f.Id,2,7).Status);
        await f.ConsolidateAsync(f.Id, 2, 7, default);
        await f.ConsolidateAsync(f.Id, 2, 7, default);
        Assert.Equal("EvidenceReady", f.Workflow.Read(f.Id, 2, 7).Status);
        Assert.Equal(1, f.Store.BundleWrites); Assert.Equal(0, f.Ticket.Status);
    }

    [Fact]
    public async Task Tenant_and_actor_isolation_cover_read_record_append_stop_and_policy_fetch()
    {
        var f = new Fixture(); f.Start(); await f.Ready();
        foreach (var actor in new[] { (3, 7), (2, 8) })
        {
            Assert.Throws<ArgumentException>(() => f.Workflow.Read(f.Id, actor.Item1, actor.Item2));
            Assert.Throws<ArgumentException>(() => f.Workflow.Record(f.Id, actor.Item1, actor.Item2));
            Assert.Throws<ArgumentException>(() => f.Workflow.Append(f.Id, actor.Item1, actor.Item2, "[]"));
            Assert.Throws<ArgumentException>(() => f.Workflow.Stop(f.Id, actor.Item1, actor.Item2));
            Assert.Throws<ArgumentException>(() => f.Authorize(actor.Item1, actor.Item2));
        }
        Assert.Equal("Recording", f.Workflow.Read(f.Id, 2, 7).Status);
    }

    [Fact]
    public async Task Draining_preserves_only_chains_admitted_before_stop_and_expiration_closes_d2()
    {
        var f = new Fixture(); var session = f.Start(); await f.Ready();
        Assert.NotNull(f.Authorize());
        var request = new DiagnosticRequest(f.Id, session.PolicyRevision, f.Clock.Now);
        f.Workflow.Stop(f.Id, 2, 7); f.Clock.Now += TimeSpan.FromSeconds(1);
        Assert.Null(f.Authorize(continuation: false)); Assert.NotNull(f.Authorize(continuation: true, request: request));
        Assert.Null(f.Authorize(continuation: true, request: request with { StartedAtUtc = f.Clock.Now }));
        f.Clock.Now += TimeSpan.FromSeconds(30); Assert.Null(f.Authorize(continuation: true, request: request));
        f.Clock.Now = session.ExpiresAtUtc;
        Assert.Null(f.Authorize()); Assert.Equal("Consolidating", f.Workflow.Read(f.Id, 2, 7).Status);
        var expired=new Fixture();var fresh=expired.Start();expired.Clock.Now=fresh.ExpiresAtUtc;
        Assert.Null(expired.Authorize());Assert.Equal("Expired",expired.Workflow.Read(expired.Id,2,7).Status);
    }

    [Fact]
    public async Task Capture_limits_bound_front_events_and_process_allocations_without_reset_on_retry()
    {
        var f = new Fixture(); f.Start(); await f.Ready();
        var duplicate = f.Event(); var json = JsonSerializer.Serialize(new List<DiagnosticTimelineEvent> { duplicate }, SupportDiagnosticJson.Default.ListDiagnosticTimelineEvent);
        f.Workflow.Append(f.Id, 2, 7, json); f.Workflow.Append(f.Id, 2, 7, json);
        Assert.Single(f.Workflow.Read(f.Id, 2, 7).Timeline);
        for (var i = 0; i < 5; i++) f.Append(Enumerable.Range(0, 25).Select(_ => f.Event()).ToList());
        Assert.Equal(100, f.Workflow.Read(f.Id, 2, 7).FrontCapturedCount);
        Assert.True(f.Workflow.Read(f.Id, 2, 7).CaptureLimitReached);
        for (var i = 0; i < 8; i++) Assert.NotNull(f.Authorize(instance: Guid.NewGuid().ToString("N")));
        Assert.Null(f.Authorize(instance: Guid.NewGuid().ToString("N")));
        Assert.Equal(400, f.Workflow.Read(f.Id, 2, 7).BackendCaptureBudgetAllocated);
    }

    [Fact]
    public async Task Timeline_is_an_allowlist_and_does_not_retain_payloads_queries_or_error_messages()
    {
        var f = new Fixture(); f.Start(); await f.Ready();
        var raw = JsonSerializer.Serialize(new[] { new {
            id = Guid.NewGuid().ToString("N"), timestamp = f.Clock.Now, kind = "Error", application = "Central",
            screen = "Sessoes", action = "ScriptError", errorCode = "ScriptError", message = "SECRET_NOTE",
            password = "SECRET_PASSWORD", headers = new { Authorization = "SECRET_TOKEN" }, payload = "SECRET_PAYLOAD"
        } });
        f.Workflow.Append(f.Id, 2, 7, raw);
        var saved = JsonSerializer.Serialize(f.Workflow.Read(f.Id, 2, 7), SupportDiagnosticJson.Default.SupportDiagnosticSession);
        Assert.DoesNotContain("SECRET", saved);
        Assert.Throws<ArgumentException>(() => f.Append([f.Event() with { Endpoint = "/Sessoes/Read?token=SECRET" }]));
        Assert.Throws<ArgumentException>(() => f.Append([f.Event() with { RecordId = "patient@example.invalid" }]));
        Assert.Throws<ArgumentException>(() => f.Append([f.Event() with { ErrorCode = "SECRET_NOTE" }]));
    }

    [Fact]
    public async Task Bundle_contains_scoped_queries_counts_ids_and_visual_evidence_without_copying_logs()
    {
        var f = new Fixture(); f.Start(); await f.Ready();
        var admitted=f.Event() with { Kind="HttpStarted",Action="Request" };
        f.Append([admitted,f.Event() with { Kind = "Http", Action = "Request", Status = 200, PolicyApplied = true, TraceId = new string('a',32), RootOperationId = "root", OperationId = "operation", ExecutionId = "execution", RequestEventId=admitted.Id },
            f.Event() with { Kind = "Visual", Action = "Result", Visible = false }]);
        f.Workflow.Stop(f.Id, 2, 7,"{\"pendingEventIds\":[],\"captureGap\":false}"); f.Clock.Now += TimeSpan.FromSeconds(31);
        await f.ConsolidateAsync(f.Id, 2, 7, default);
        var bundle = f.Store.LoadBundle(f.Id, 2, 7)!;
        Assert.Equal("Complete", bundle.Completeness);
        Assert.Contains("Data.DiagnosticSessionId", bundle.LokiQuery);
        Assert.Contains("tenant=\"2\"", bundle.LokiQuery); Assert.Contains("actor=\"7\"", bundle.LokiQuery);
        Assert.Contains(f.Id, bundle.TempoQuery); Assert.Equal(3, bundle.Summary.LogCount);
        Assert.Single(bundle.Summary.TraceIds); Assert.Contains(bundle.Timeline, item => item.Visible == false);
        Assert.DoesNotContain("rawLog", JsonSerializer.Serialize(bundle, SupportDiagnosticJson.Default.DiagnosticEvidenceBundle));
    }

    [Fact]
    public async Task Pipeline_failure_consolidates_as_partial_and_does_not_fail_the_ticket()
    {
        var f = new Fixture(); f.Start(); await f.Ready(); f.Append([f.Event()]);
        f.Probe.FailSummary = true; f.Workflow.Stop(f.Id, 2, 7); f.Clock.Now += TimeSpan.FromSeconds(31);
        await f.ConsolidateAsync(f.Id, 2, 7, default);
        var bundle = f.Store.LoadBundle(f.Id, 2, 7)!;
        Assert.Equal("Partial", bundle.Completeness); Assert.NotEmpty(bundle.Gaps); Assert.Equal(0, f.Ticket.Status);
    }

    [Fact]
    public void Explicit_d2_is_session_bound_and_quota_survives_snapshot_reconciliation()
    {
        var now = DateTimeOffset.UtcNow; var request = new DiagnosticRequest(Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N"), now);
        var lease = new DiagnosticLease(request, 2, 7, "Central", now.AddMinutes(1), now.AddSeconds(5), 3, "Recording", null, null);
        var state = new OperationalLoggingPolicyState("Central", "Test"); state.Install(lease);
        var exposed = ((IOperationalLoggingPolicyAccessor)state).ForSynchronization(false);
        Assert.Empty(exposed.Targets); Assert.Empty(exposed.DiagnosticAudit);
        Assert.Single(((IOperationalLoggingPolicyAccessor)state).ForSynchronization(true).Targets);
        Assert.Equal("D0", state.Evaluate(new("Command", "Read", null, null) { TenantId = 2, UserId = 7 }).Depth);
        using (DiagnosticExecution.Begin(lease))
        {
            Assert.Equal("D0", state.Evaluate(new("Command", "Read", null, null) { TenantId = 3, UserId = 7 }).Depth);
            Assert.Equal("D2", state.Evaluate(new("Command", "Read", null, null) { TenantId = 2, UserId = 7 }).Depth);
            state.Replace(state.Current with { Targets = [] }); state.Install(lease);
            Assert.Equal("D2", state.Evaluate(new("Command", "Read", null, null) { TenantId = 2, UserId = 7 }).Depth);
            Assert.Equal("D2", state.Evaluate(new("Command", "Read", null, null) { TenantId = 2, UserId = 7 }).Depth);
            Assert.False(state.IsReady(lease));
            Assert.Equal("D0", state.Evaluate(new("Command", "Read", null, null) { TenantId = 2, UserId = 7 }).Depth);
        }
    }

    [Fact]
    public void Normal_policy_evaluation_does_not_allocate_or_scan_explicit_sessions()
    {
        var state = new OperationalLoggingPolicyState("Central", "Test");
        for (var i = 0; i < 100; i++)
        {
            var now = DateTimeOffset.UtcNow;
            state.Install(new(new(Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N"), now),
                2, 7, "Central", now.AddMinutes(1), now.AddSeconds(5), 50, "Recording", null, null));
        }
        var context = new OperationalLoggingContext("Command", "Read", null, null) { TenantId = 2, UserId = 7 };
        for (var i = 0; i < 1000; i++) state.Evaluate(context);
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 10000; i++) state.Evaluate(context);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.Equal(0, allocated); Assert.Equal("D0", state.Evaluate(context).Depth);
        var publicJson = JsonSerializer.Serialize(((IOperationalLoggingPolicyAccessor)state).ForSynchronization(false));
        Assert.DoesNotContain(state.Current.Targets[0].DiagnosticSessionId!, publicJson);
    }

    [Fact]
    public async Task Reviewed_narration_is_a_private_reference_and_never_copies_report_content()
    {
        var f = new Fixture(); f.Start(); await f.Ready();
        f.Ticket.Status = 1; f.Ticket.UploadId = 3; f.Ticket.StepStatus = 5;
        f.Ticket.Descricao = "SECRET_REVIEWED_REPORT"; f.Ticket.TranscriptPayload = "SECRET_TRANSCRIPT";
        f.Workflow.Stop(f.Id, 2, 7); f.Clock.Now += TimeSpan.FromSeconds(31);
        await f.ConsolidateAsync(f.Id, 2, 7, default);
        var bundle = f.Store.LoadBundle(f.Id, 2, 7)!;
        Assert.Equal(f.TicketId, bundle.Narration!.ChamadoId); Assert.Equal(3, bundle.Narration.UploadId);
        Assert.Equal("NotInspected", bundle.Narration.Integrity); Assert.Null(bundle.Narration.SizeBytes);
        Assert.DoesNotContain("SECRET", JsonSerializer.Serialize(bundle, SupportDiagnosticJson.Default.DiagnosticEvidenceBundle));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("wrong-root")]
    [InlineData("no-log")]
    public async Task A_search_hit_does_not_prove_coverage_of_each_http_execution(string failure)
    {
        var f = new Fixture(); f.Start(); await f.Ready();
        var http = f.Event() with { Kind = "Http", Action = "Request", Status = 200, PolicyApplied = true,
            TraceId = new string('a',32), RootOperationId = "root", OperationId = "operation", ExecutionId = "execution" };
        f.Append([http, http with { Id = Guid.NewGuid().ToString("N"), TraceId = failure == "missing" ? null : new string('b',32),
            RootOperationId = failure == "wrong-root" ? "another-root" : "root" }]);
        if (failure == "no-log") f.Probe.Summary = new(3,[new string('a',32)],[]) { TraceCorrelations = [new(new string('a',32),"root","operation","execution")] };
        f.Workflow.Stop(f.Id,2,7); f.Clock.Now += TimeSpan.FromSeconds(31);
        await f.ConsolidateAsync(f.Id,2,7,default);
        var bundle = f.Store.LoadBundle(f.Id,2,7)!;
        Assert.Equal("Partial",bundle.Completeness); Assert.Equal(2,bundle.Coverage.Length);
        Assert.Contains(bundle.Coverage,c => !c.LogConfirmed || !c.TraceConfirmed);
        Assert.Contains(bundle.Classifications,c => c.Code == "CaptureIncomplete");
    }

    [Fact]
    public async Task Narration_reviewed_after_consolidation_is_refreshed_without_copying_content_or_requerying_telemetry()
    {
        var f = new Fixture(); f.Start(); await f.Ready(); f.Workflow.Stop(f.Id,2,7);
        f.Clock.Now += TimeSpan.FromSeconds(31); await f.ConsolidateAsync(f.Id,2,7,default);
        Assert.Null(f.Store.LoadBundle(f.Id,2,7)!.Narration);
        f.Ticket.Status=1; f.Ticket.UploadId=3; f.Ticket.StepStatus=5; f.Ticket.Descricao="SECRET_REVISED";
        f.Probe.FailSummary=true; await f.Workflow.CheckAsync(f.Id,2,7,default);
        var updated = f.Store.LoadBundle(f.Id,2,7)!;
        Assert.Equal(3,updated.Narration!.UploadId); Assert.Equal(2,f.Store.BundleWrites);
        await f.Workflow.CheckAsync(f.Id,2,7,default); Assert.Equal(2,f.Store.BundleWrites);
        Assert.DoesNotContain("SECRET",JsonSerializer.Serialize(updated,SupportDiagnosticJson.Default.DiagnosticEvidenceBundle));
    }

    [Fact]
    public async Task Snapshot_is_structural_image_is_reviewed_private_hashed_and_expiring_and_history_is_actor_scoped()
    {
        var f = new Fixture(); f.Start(); await f.Ready();
        var snapshot = new DiagnosticScreenSnapshot(Guid.NewGuid().ToString("N"),f.Clock.Now,"Central","Sessoes","Form",false,
            [new("Id","IdentifierOnly",true,true), new("Status","SafeMetadata",true,false)]);
        string Json(DiagnosticScreenSnapshot value) => JsonSerializer.Serialize(value,SupportDiagnosticJson.Default.DiagnosticScreenSnapshot);
        var session=f.Workflow.Enrich(f.Id,2,7,Json(snapshot),true);
        Assert.Single(session.Snapshots); Assert.Single(session.Artifacts);
        var artifact=f.Workflow.ReadArtifact(f.Id,snapshot.Id,2,7);
        Assert.Contains("visible=false",artifact.Content); Assert.Equal(64,artifact.Metadata.Sha256.Length);
        Assert.Equal(System.Text.Encoding.UTF8.GetByteCount(artifact.Content),artifact.Metadata.SizeBytes);
        Assert.Throws<ArgumentException>(()=>f.Workflow.ReadArtifact(f.Id,snapshot.Id,3,7));
        Assert.Throws<ArgumentException>(()=>f.Workflow.ReadArtifact(f.Id,snapshot.Id,2,8));
        Assert.Single(f.Workflow.ListByTicket(f.TicketId,2,7)); Assert.Empty(f.Workflow.ListByTicket(f.TicketId,3,7));
        var secret=snapshot with { Id=Guid.NewGuid().ToString("N"),Fields=[new("Senha","SafeMetadata",true,true)] };
        Assert.Throws<ArgumentException>(()=>f.Workflow.Enrich(f.Id,2,7,Json(secret),true));
        Assert.Throws<ArgumentException>(()=>f.Workflow.Enrich(f.Id,2,7,Json(secret with { Fields=[new("Nome","NeverCapture",true,true)] }),false));
        var json=Json(snapshot with { Id=Guid.NewGuid().ToString("N") });
        json=json[..^1]+",\"password\":\"SECRET_VALUE\",\"html\":\"SECRET_DOM\"}";
        session=f.Workflow.Enrich(f.Id,2,7,json,false);
        Assert.DoesNotContain("SECRET",JsonSerializer.Serialize(session,SupportDiagnosticJson.Default.SupportDiagnosticSession));
        f.Clock.Now+=TimeSpan.FromDays(7); Assert.Throws<ArgumentException>(()=>f.Workflow.ReadArtifact(f.Id,snapshot.Id,2,7));
    }

    [Fact]
    public async Task Classification_requires_the_same_causation_and_enrichment_after_bundle_updates_navigation()
    {
        var f=new Fixture();f.Start();await f.Ready();var action=f.Event();
        var visual=f.Event() with { Kind="Visual",Action="Result",Visible=false,CausationEventId=action.Id };
        f.Append([action,f.Event() with { Kind="Http",Action="Request",Status=200,CausationEventId=action.Id },visual]);
        var snapshot=new DiagnosticScreenSnapshot(Guid.NewGuid().ToString("N"),f.Clock.Now,"Central","Sessoes","Form",false,[],visual.Id);
        f.Workflow.Stop(f.Id,2,7);f.Clock.Now+=TimeSpan.FromSeconds(31);await f.ConsolidateAsync(f.Id,2,7,default);
        f.Workflow.Enrich(f.Id,2,7,JsonSerializer.Serialize(snapshot,SupportDiagnosticJson.Default.DiagnosticScreenSnapshot),true);
        var bundle=f.Store.LoadBundle(f.Id,2,7)!;
        Assert.Single(bundle.Snapshots);Assert.Single(bundle.Artifacts);
        Assert.Contains(bundle.Classifications,c=>c.Code=="VisualMismatch" && c.Confidence=="Observed");
        f.Workflow.RefreshEvidence(f.Id,2,7);Assert.Equal(2,f.Store.BundleWrites);
    }

    [Fact]
    public async Task Additional_async_executions_and_legacy_bundles_cannot_claim_complete_without_both_backends()
    {
        var f=new Fixture();f.Start();await f.Ready();
        var correlation=new DiagnosticCorrelation(new string('a',32),"root","operation","execution");
        f.Append([f.Event() with {Kind="Http",Action="Request",Status=200,PolicyApplied=true,TraceId=correlation.TraceId,
            RootOperationId=correlation.RootOperationId,OperationId=correlation.OperationId,ExecutionId=correlation.ExecutionId}]);
        f.Probe.Summary=new(3,[correlation.TraceId],[]) { LogCorrelations=[correlation,correlation with {ExecutionId="async-execution"}],TraceCorrelations=[correlation] };
        f.Workflow.Stop(f.Id,2,7);f.Clock.Now+=TimeSpan.FromSeconds(31);await f.ConsolidateAsync(f.Id,2,7,default);
        var bundle=f.Store.LoadBundle(f.Id,2,7)!;Assert.Equal("Partial",bundle.Completeness);
        Assert.Contains(bundle.Gaps,g=>g.Contains("async-execution"));
        f.Store.SaveBundle(f.Workflow.Read(f.Id,2,7),bundle with { ContractVersion=1,Completeness="Complete",Gaps=[] });
        f.Probe.FailSummary=true;var legacy=f.Workflow.RefreshEvidence(f.Id,2,7)!;
        Assert.Equal("Partial",legacy.Completeness);Assert.Contains(legacy.Gaps,g=>g.Contains("Manifesto anterior"));
    }

    [Fact]
    public void Reviewed_image_uses_the_same_versioned_bytes_as_the_browser_preview()
    {
        var snapshot=new DiagnosticScreenSnapshot(new string('a',32),DateTimeOffset.UnixEpoch,"Central","Sessoes","Form",false,[]);
        var svg=SupportDiagnosticWorkflow.RenderSnapshotImage(snapshot);
        var hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(svg))).ToLowerInvariant();
        Assert.Equal("cc2d447c1cec4e4ce36e020a3fecd485a8f777d03f635355731274ea894ceb0b",hash);
    }

    [Fact]
    public async Task An_admitted_http_without_a_completion_is_a_gap_even_if_other_traces_are_retained()
    {
        var f=new Fixture();f.Start();await f.Ready();
        var admitted=f.Event() with {Kind="HttpStarted",Action="Request"};f.Append([admitted]);
        f.Workflow.Stop(f.Id,2,7);f.Clock.Now+=TimeSpan.FromSeconds(31);await f.ConsolidateAsync(f.Id,2,7,default);
        var bundle=f.Store.LoadBundle(f.Id,2,7)!;Assert.Equal("Partial",bundle.Completeness);
        Assert.Contains(bundle.Gaps,g=>g.Contains(admitted.Id) && g.Contains("sem termino"));
    }

    [Fact]
    public async Task Generated_public_command_adapters_use_the_same_workflow_and_never_return_another_actors_artifact()
    {
        var f=new Fixture();f.Start();await f.Ready();var context=new Context();var logger=new Shered.Logger.Logger();
        var snapshot=new DiagnosticScreenSnapshot(Guid.NewGuid().ToString("N"),f.Clock.Now,"Central","Sessoes","Form",false,[]);
        var register=new RegistrarEvidenciasDiagnosticoChamadoHandler(logger,context,f.Workflow);
        var saved=await register.ExecuteAsync(new RegistrarEvidenciasDiagnosticoChamadoInputCommand {DiagnosticSessionId=f.Id,
            SnapshotJson=JsonSerializer.Serialize(snapshot,SupportDiagnosticJson.Default.DiagnosticScreenSnapshot),ImagemRevisada=true});
        Assert.Equal(200,saved.StatusCode);
        var read=new ConsultarArtefatoDiagnosticoChamadoHandler(logger,context,f.Workflow);
        var artifact=await read.ExecuteAsync(new ConsultarArtefatoDiagnosticoChamadoInputCommand {DiagnosticSessionId=f.Id,ArtifactId=snapshot.Id});
        Assert.Equal(200,artifact.StatusCode);Assert.Equal("image/svg+xml",JsonSerializer.Deserialize(artifact.Data.ArtefatoJson,SupportDiagnosticJson.Default.DiagnosticArtifactContent)!.Metadata.ContentType);
        var history=new ConsultarColetasDiagnosticasChamadoHandler(logger,context,f.Workflow);
        Assert.Contains(f.Id,(await history.ExecuteAsync(new ConsultarColetasDiagnosticasChamadoInputCommand {ChamadoId=f.TicketId})).Data.ColetasJson);
        context.SetUserId(8);
        Assert.Equal(400,(await read.ExecuteAsync(new ConsultarArtefatoDiagnosticoChamadoInputCommand {DiagnosticSessionId=f.Id,ArtifactId=snapshot.Id})).StatusCode);
        Assert.DoesNotContain(f.Id,(await history.ExecuteAsync(new ConsultarColetasDiagnosticasChamadoInputCommand {ChamadoId=f.TicketId})).Data.ColetasJson);
    }
    private sealed class Context:IExecutionContext
    {
        public int UserId {get;private set;}=7;public int TenantID {get;private set;}=2;
        public string TraceId=>"diagnostic-command-test";public string ProcessingScope=>"diagnostic-command-test";
        public ExecutionOrigin Origem=>(ExecutionOrigin)0;public IEnumerable<Claim> Claims=>[];
        public void SetTenantId(int id)=>TenantID=id;public void SetUserId(int id)=>UserId=id;
        public void SetTraceId(string id){}public void SetOrigem(ExecutionOrigin origin){}
    }

    [Fact]
    public async Task Stop_receipt_prevents_pending_or_lost_front_batches_from_being_silently_complete()
    {
        var f=new Fixture();f.Start();await f.Ready();var missing=Guid.NewGuid().ToString("N");
        f.Append([f.Event()]);
        var receipt=new DiagnosticStopReceipt([missing],true);
        f.Workflow.Stop(f.Id,2,7,JsonSerializer.Serialize(receipt,SupportDiagnosticJson.Default.DiagnosticStopReceipt));
        f.Clock.Now+=TimeSpan.FromSeconds(31);await f.ConsolidateAsync(f.Id,2,7,default);
        var bundle=f.Store.LoadBundle(f.Id,2,7)!;Assert.Equal("Partial",bundle.Completeness);
        Assert.Contains(bundle.Gaps,g=>g.Contains("declarados no encerramento"));Assert.Contains(bundle.Gaps,g=>g.Contains("perda de captura no encerramento"));
    }

    private sealed class Fixture
    {
        public readonly string Id = Guid.NewGuid().ToString("N"), TicketId = Guid.NewGuid().ToString("N");
        public readonly Clock Clock = new(); public readonly Store Store = new(); public readonly Probe Probe = new();
        public readonly SupportTicketData Ticket = new() { Aplicativo = "Central" };
        public readonly SupportDiagnosticWorkflow Workflow;
        public int Scheduled, Rescheduled; public DateTime ScheduledAt;
        private readonly object sync = new(); private bool transaction;
        private readonly IUnitOfWork work;
        public Fixture()
        {
            Ticket.Id = TicketId;
            work = Fake<IUnitOfWork>((name, _) => { if (name == "BeginTran") { Monitor.Enter(sync); if (transaction) { Monitor.Exit(sync); throw new InvalidOperationException("Nested transaction."); } transaction = true; }
                if (name is "Commit" or "Rollback") { transaction = false; Monitor.Exit(sync); } return null; });
            var read = Fake<IChamadoSuporteReadRepository>((_, args) => (string)args![0]! == TicketId ? Ticket : null);
            var write = Fake<IySagaWriteRepository>((name, args) => {
                if (name == "Save") { Scheduled++; var saga = (SagaBase)args![0]!; saga.Id = 1; ScheduledAt = saga.NextExecutionAt; }
                if (name == "UpdateNextExecutionAt") { Rescheduled++; ScheduledAt = (DateTime)args![1]!; } return null; });
            var sagaRead = Fake<IySagaReadRepository>((_, _) => Scheduled == 0 ? null : new ySagaDTO { id = 1 });
            Probe.AssertOutsideTransaction = () => Assert.False(transaction);
            Workflow = new(Store, read, work, Probe, write, sagaRead, Clock);
        }
        public async Task ConsolidateAsync(string id, int tenant, int user, CancellationToken token)
        {
            DiagnosticCollectionRequest? request;
            work.BeginTran();
            try { request = Workflow.PrepareCollectionWithinTransaction(id, tenant, user); work.Commit(); }
            catch { work.Rollback(); throw; }
            if (request is null) return;
            var result = await Workflow.CollectAsync(request, token);
            work.BeginTran();
            try { Workflow.ApplyCollectionWithinTransaction(result, id, tenant, user); work.Commit(); }
            catch { work.Rollback(); throw; }
        }
        public SupportDiagnosticSession Start() => Workflow.Start(Id, TicketId, 2, 7);
        public async Task Ready() { await Workflow.CheckAsync(Id, 2, 7, default); Workflow.Record(Id, 2, 7); }
        public DiagnosticTimelineEvent Event() => new(Guid.NewGuid().ToString("N"), Clock.Now, "Action", "Central", "Sessoes", "Detail");
        public void Append(List<DiagnosticTimelineEvent> events) => Workflow.Append(Id, 2, 7,
            JsonSerializer.Serialize(events, SupportDiagnosticJson.Default.ListDiagnosticTimelineEvent));
        public DiagnosticLease? Authorize(int tenant = 2, int user = 7, bool continuation = false, DiagnosticRequest? request = null, string? instance = null)
            => Workflow.Authorize(request ?? new(Id, Workflow.Read(Id, 2, 7).PolicyRevision, Clock.Now), tenant, user,
                "Central", instance ?? Id, "Test", "1.0.0", "fixture", continuation);
    }
    private sealed class Clock : TimeProvider { public DateTimeOffset Now = DateTimeOffset.UtcNow; public override DateTimeOffset GetUtcNow() => Now; }
    private sealed class Probe : ISupportDiagnosticProbe
    {
        public string Missing = ""; public bool FailSummary; public DiagnosticEvidenceSummary? Summary; public Action? AssertOutsideTransaction;
        public Task<IReadOnlyList<DiagnosticLayer>> CheckAsync(SupportDiagnosticSession session, CancellationToken token)
        { AssertOutsideTransaction?.Invoke(); return Task.FromResult<IReadOnlyList<DiagnosticLayer>>(new[] { "API", "Worker", "Collector", "Loki", "Tempo" }
            .Select(layer => new DiagnosticLayer(layer, layer != Missing, "Fixture")).ToArray()); }
        public Task<DiagnosticEvidenceSummary> SummarizeAsync(SupportDiagnosticSession session, string loki, string tempo, CancellationToken token)
        { AssertOutsideTransaction?.Invoke(); if (FailSummary) throw new HttpRequestException(); return Task.FromResult(Summary ?? new DiagnosticEvidenceSummary(3, [new string('a', 32)], []) { LogCorrelations = [new(new string('a',32), "root", "operation", "execution")], TraceCorrelations = [new(new string('a',32), "root", "operation", "execution")] }); }
    }
    private sealed class Store : ISupportDiagnosticStore
    {
        private readonly Dictionary<(string, int, int), string> sessions = new();
        private readonly Dictionary<(string, int, int), DiagnosticEvidenceBundle> bundles = new();
        public int BundleWrites;
        public void Lock(string id, int tenant, int user) { }
        public SupportDiagnosticSession? Load(string id, int tenant, int user) => sessions.TryGetValue((id, tenant, user), out var json)
            ? JsonSerializer.Deserialize(json, SupportDiagnosticJson.Default.SupportDiagnosticSession) : null;
        public void Save(SupportDiagnosticSession session) => sessions[(session.Id, session.TenantId, session.UserId)] = JsonSerializer.Serialize(session, SupportDiagnosticJson.Default.SupportDiagnosticSession);
        public void SaveBundle(SupportDiagnosticSession session, DiagnosticEvidenceBundle bundle) { bundles[(session.Id, session.TenantId, session.UserId)] = bundle; BundleWrites++; }
        public IReadOnlyList<DiagnosticSessionReference> ListByTicket(string ticket, int tenant, int user) => sessions.Keys.Where(k => k.Item2 == tenant && k.Item3 == user)
            .Select(k => Load(k.Item1,tenant,user)!).Where(s => s.ChamadoId == ticket).Select(s => new DiagnosticSessionReference(s.Id,s.ChamadoId,s.Application,s.Status,s.StartedAtUtc,LoadBundle(s.Id,tenant,user)?.Completeness)).ToArray();
        public DiagnosticEvidenceBundle? LoadBundle(string id, int tenant, int user) => bundles.GetValueOrDefault((id, tenant, user));
    }
    public class Stub<T> : DispatchProxy
    { public Func<string, object?[]?, object?> Call = default!; protected override object? Invoke(MethodInfo? method, object?[]? args) => Call(method!.Name, args); }
    private static T Fake<T>(Func<string, object?[]?, object?> call) where T : class
    { var result = DispatchProxy.Create<T, Stub<T>>(); ((Stub<T>)(object)result).Call = call; return result; }
}
