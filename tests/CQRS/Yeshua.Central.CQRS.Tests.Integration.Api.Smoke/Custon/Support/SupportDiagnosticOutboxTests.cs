using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using Aplication.Interfaces.Services;
using Central.Diagnostics;
using Central.Infrastructure.OutboxDelivery;
using Command.Diagnostics;
using Command.Interfaces.Patterns.Queue;
using Command.Patterns;
using Command.Patterns.OutBox;
using Command.Patterns.Queue;
using Command.Receivers;
using Command.Receivers.Migration.Saga;
using Dominio.Entitys;
using Dominio.Patterns.Saga;
using IRepository.Read;
using IRepository.Write;
using Repositorio.Outputs;
using RepositoryInterfaces.Diagnostics;
using RepositoryInterfaces.Patterns.UnitOfWork;

namespace Yeshua.Central.CQRS.Tests.Integration.Api.Smoke.Custon.Support;

public sealed class SupportDiagnosticOutboxTests
{
    [Fact]
    public async Task Standard_workers_enqueue_deliver_receive_and_apply_without_nested_transactions()
    {
        var f = new Fixture();
        await f.Prepare();
        Assert.Equal((int)SagaStepStatus.WaitingResponse, f.Step.status);
        Assert.Equal("Consolidating", f.Session.Status);
        Assert.Null(f.Bundle);
        Assert.Equal(0, f.Probe.Calls);
        using (var json = JsonDocument.Parse(f.Outbox!.payload))
        {
            Assert.Equal(f.Session.Id, json.RootElement.GetProperty("sessionId").GetString());
            Assert.False(json.RootElement.TryGetProperty("timeline", out _));
        }
        Assert.Equal("SupportDiagnostics", JsonDocument.Parse(f.Outbox.transportdata).RootElement.GetProperty("DeliveryProvider").GetString());
        await f.Deliver();
        Assert.Equal(1, f.Probe.Calls);
        Assert.NotNull(f.Receipt);
        Assert.Null(f.Bundle); // Receiving is atomic with delivery; domain apply is a separate worker cycle.
        await f.Apply();
        Assert.Equal((int)SagaStatus.Completed, f.Saga!.status);
        Assert.Equal("EvidenceReady", f.Session.Status);
        Assert.NotNull(f.Bundle);
        Assert.Equal(f.Session.Id, f.Bundle.SessionId);
        Assert.False(f.InTransaction);
        Assert.Equal(0, f.NestedTransactions);
        Assert.False(f.Probe.SawTransaction);
        Assert.Equal(0, f.QueueCalls);
    }

    [Fact]
    public async Task Failed_producer_rolls_back_the_request_and_collection_state()
    {
        var f = new Fixture { FailOutboxInsert = true };
        var response = await f.SagaWorker.ExecuteAsync(new Command.Patterns.InputCommand());
        Assert.Equal(1, response.Data.Processed); // The normal worker persists the classified saga retry.
        Assert.Null(f.Outbox);
        Assert.Equal("Draining", f.Session.Status);
        Assert.Equal(0, f.Probe.Calls);
        Assert.Equal((int)SagaStepStatus.Pending, f.Step.status);
        Assert.False(f.InTransaction);
    }

    [Fact]
    public async Task Failed_apply_rolls_back_bundle_and_state_with_the_saga_step()
    {
        var f = new Fixture();
        await f.Prepare(); await f.Deliver();
        f.FailBundleWrite = true;
        await f.Apply();
        Assert.Null(f.Bundle);
        Assert.Equal("Consolidating", f.Session.Status);
        Assert.NotEqual((int)SagaStatus.Completed, f.Saga!.status);
        Assert.False(f.InTransaction);
    }

    [Fact]
    public async Task Repeated_delivery_and_receipt_do_not_repeat_the_query_or_bundle()
    {
        var f = new Fixture();
        await f.Prepare(); await f.Deliver();
        var receipt = f.Receipt!;
        f.Work.BeginTran();
        Assert.False(f.Listener.AcceptWithinTransaction(JsonSerializer.Deserialize<InboxInputCommand>(receipt)! with
            { ResultContract = "central.diagnostic.collected" }));
        f.Work.Commit();
        // A recovered claim already has an accepted result.
        f.Outbox!.status = 0;
        await f.Deliver();
        await f.Apply(); await f.Apply();
        Assert.Equal(1, f.Probe.Calls);
        Assert.Equal(1, f.BundleWrites);
        Assert.Equal((int)SagaStatus.Completed, f.Saga!.status);
    }

    [Fact]
    public async Task Terminal_delivery_failure_reaches_the_saga_instead_of_waiting_forever()
    {
        var f = new Fixture();
        await f.Prepare();
        f.CollectorFailure = new OutboxDeliveryException("diagnostic_test_failure", "Synthetic failure.", false);
        await f.Deliver(); await f.Apply();
        Assert.Equal((int)SagaStatus.Failed, f.Saga!.status);
        Assert.Null(f.Bundle);
        Assert.Contains("Nao foi possivel reunir", f.Step.errormessage);
    }

    [Fact]
    public async Task Transient_delivery_retries_the_same_frozen_provider_without_using_the_audio_queue()
    {
        var f = new Fixture();
        await f.Prepare();
        var requestId = f.Outbox!.messageid;
        f.CollectorFailure = new OutboxDeliveryException("temporary", "Synthetic failure.", true);
        await f.Deliver();
        Assert.Null(f.Receipt);
        Assert.Equal(1, f.Outbox.retrycount);
        f.CollectorFailure = null;
        f.Outbox.claimpreviousstatus = 9; // Recovered request must not fall back to Queue.
        await f.Deliver(); await f.Apply();
        Assert.Equal(requestId, f.Outbox.messageid);
        Assert.Equal((int)SagaStatus.Completed, f.Saga!.status);
        Assert.Equal(0, f.QueueCalls);
    }

    [Theory]
    [InlineData("tenant")]
    [InlineData("user")]
    [InlineData("revision")]
    [InlineData("window")]
    [InlineData("session")]
    public async Task Result_for_another_scope_never_changes_the_manifest(string mismatch)
    {
        var f = new Fixture();
        await f.Prepare(); await f.Deliver();
        var receipt = JsonSerializer.Deserialize<InboxInputCommand>(f.Receipt!)!;
        var result = JsonSerializer.Deserialize(receipt.result, SupportDiagnosticJson.Default.DiagnosticCollectionResult)!;
        var request = result.Request;
        request = mismatch switch {
            "tenant" => request with { TenantId = 200 },
            "user" => request with { UserId = 700 },
            "revision" => request with { PolicyRevision = Guid.NewGuid().ToString("N") },
            "window" => request with { ToUtc = request.ToUtc.AddMinutes(1) },
            _ => request with { SessionId = Guid.NewGuid().ToString("N") }
        };
        receipt.result = JsonSerializer.SerializeToElement(result with { Request = request },
            SupportDiagnosticJson.Default.DiagnosticCollectionResult);
        f.Receipt = JsonSerializer.Serialize(receipt);
        await f.Apply();
        Assert.Equal((int)SagaStatus.Failed, f.Saga!.status);
        Assert.Null(f.Bundle);
        Assert.Equal("Consolidating", f.Session.Status);
    }

    [Fact]
    public async Task Shutdown_cancellation_does_not_create_a_success_receipt()
    {
        var f = new Fixture();
        await f.Prepare();
        using var cancelled = new CancellationTokenSource(); cancelled.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            f.Strategy.DeliverAsync(f.DeliveryRequest(), cancelled.Token));
        Assert.Null(f.Receipt);
        Assert.Null(f.Bundle);
    }

    [Fact]
    public async Task Already_consolidated_session_completes_without_another_external_request()
    {
        var f = new Fixture();
        await f.Prepare(); await f.Deliver(); await f.Apply();
        var bundle = f.Bundle;
        f.Saga!.status = (int)SagaStatus.InProgress;
        f.Step.status = (int)SagaStepStatus.Pending;
        await f.SagaWorker.ExecuteAsync(new Command.Patterns.InputCommand());
        Assert.Equal((int)SagaStatus.Completed, f.Saga.status);
        Assert.Equal(bundle, f.Bundle);
        Assert.Equal(1, f.Probe.Calls);
    }

    private sealed class Fixture : ISupportDiagnosticStore, ISupportDiagnosticCollector
    {
        public SupportDiagnosticSession Session = null!;
        public DiagnosticEvidenceBundle? Bundle;
        public ySagaDTO? Saga;
        public ySagaStepDTO Step => Saga!.Steps.Single();
        public yOutboxDTO? Outbox;
        public string? Receipt;
        public bool InTransaction, FailOutboxInsert, FailBundleWrite;
        public int NestedTransactions, QueueCalls, BundleWrites;
        public Exception? CollectorFailure;
        public readonly IUnitOfWork Work;
        public readonly Probe Probe;
        public readonly SupportDiagnosticWorkflow Workflow;
        public readonly SupportDiagnosticDeliveryStrategy Strategy;
        public readonly SagaWorkerCommandHandler SagaWorker;
        public readonly InboxListenerHandler Listener;
        private readonly SagaInboxWorkerCommandHandler inboxWorker;
        private readonly yOutBoxWorkerHandler outboxWorker;
        private readonly Context context = new();
        private readonly Clock clock = new();
        private string? snapshot;
        private int savedBundleWrites;
        public Fixture()
        {
            Probe = new(() => InTransaction);
            Work = Fake<IUnitOfWork>((name, _) => {
                switch (name) {
                    case "BeginTran":
                        if (InTransaction) { NestedTransactions++; throw new InvalidOperationException("SqlConnection does not support parallel transactions."); }
                        snapshot = JsonSerializer.Serialize(new Snapshot(Session, Bundle, Saga, Outbox, Receipt));
                        savedBundleWrites = BundleWrites;
                        InTransaction = true; break;
                    case "Commit": Assert.True(InTransaction); InTransaction = false; break;
                    case "Rollback":
                        Assert.True(InTransaction);
                        var previous = JsonSerializer.Deserialize<Snapshot>(snapshot!)!;
                        (Session, Bundle, Saga, Outbox, Receipt) = (previous.Session!, previous.Bundle, previous.Saga, previous.Outbox, previous.Receipt);
                        BundleWrites = savedBundleWrites; InTransaction = false; break;
                }
                return null;
            });
            var sagaReads = Fake<IySagaReadRepository>((name, _) => name switch {
                "FirstByCorrelationId" or "FirstById" => Saga,
                "ClaimRunnableSagas" => Saga is { status: 1 } && Step.status is 1 or 4 ? new[] { Saga } : Array.Empty<ySagaDTO>(),
                _ => null
            });
            var sagaWrites = Fake<IySagaWriteRepository>((name, args) => {
                Assert.True(InTransaction);
                if (name == "Save") {
                    var saga = (SagaBase)args![0]!;
                    saga.Id = 71;
                    Saga = new ySagaDTO {
                        id = 71, type = saga.Type, entitytype = saga.EntityType, entityid = saga.EntityId,
                        correlationid = saga.CorrelationId.ToString("D"), status = (int)saga.Status,
                        keycurrentstep = saga.KeyCurrentStep, nextexecutionat = saga.NextExecutionAt,
                        tenantid = 2, userid = 7, processingscope = context.ProcessingScope,
                        Steps = saga.Steps.Select(step => new ySagaStepDTO {
                            id = 72, sagaid = 71, stepkey = step.Key, status = (int)step.Status,
                            correlationid = step.CorrelationId, payload = step.Payload, retrycount = step.RetryCount,
                            executioncount = step.ExecutionCount, errormessage = step.ErrorMessage
                        }).ToList()
                    };
                }
                return null;
            });
            var ticket = new SupportTicketData { Id = Guid.NewGuid().ToString("N"), Aplicativo = "Central" };
            Workflow = new(this, Fake<IChamadoSuporteReadRepository>((_, _) => ticket),
                Work, Probe, sagaWrites, sagaReads, clock);
            Session = Workflow.Start(Guid.NewGuid().ToString("N"), ticket.Id, 2, 7);
            Workflow.Stop(Session.Id, 2, 7);
            clock.Now += TimeSpan.FromSeconds(31);
            var outboxWrites = Fake<IyOutboxWriteRepository>((name, args) => {
                Assert.True(InTransaction);
                if (name == "Insert") {
                    var entity = (IyOutboxEntity)args![0]!;
                    Outbox = new yOutboxDTO {
                        id = 81, messageid = entity.MessageId!, correlationid = entity.CorrelationId!, type = entity.Type,
                        payload = entity.Payload, transportdata = entity.TransportData!, transporttype = entity.TransportType,
                        tenantid = 2, userid = 7, processingscope = context.ProcessingScope,
                        entitytype = entity.EntityType!, entityid = entity.EntityId!
                    };
                    if (FailOutboxInsert) throw new InvalidOperationException("Synthetic insert failure.");
                }
                return null;
            });
            var inboxWrites = Fake<IyInboxWriteRepository>((name, args) => {
                Assert.True(InTransaction);
                if (name == "Insert") Receipt = ((IyInboxEntity)args![0]!).Payload;
                return null;
            });
            var logger = new Shered.Logger.Logger();
            var service = new OutboxService(outboxWrites, inboxWrites, context, logger);
            var handler = new ConsolidarEvidenciaChamadoHandler(Workflow, context, service);
            var registry = new SagaResolverRegistry(new TranscreverAudioSuporteSagaHandlerResolver(null!),
                new ConsolidarEvidenciaDiagnosticaSagaHandlerResolver(handler));
            SagaWorker = new(logger, context, registry, new SagaExecutor(logger), sagaReads, sagaWrites, Work);
            var steps = Fake<IySagaStepReadRepository>((name, args) => {
                if (name == "FirstByCorrelationId") return Step;
                if (name == "CanReceiveResult") return Receipt is null && Step.status == (int)SagaStepStatus.WaitingResponse
                    && args![2] as string == Outbox!.messageid;
                if (name == "SetPendingApply") {
                    if (Receipt is null || Step.status != (int)SagaStepStatus.WaitingResponse) return 0;
                    Step.payload = Receipt; Step.status = (int)SagaStepStatus.PendingApply; return 1;
                }
                return null;
            });
            Listener = new(steps, sagaReads, service, Work, logger, context);
            inboxWorker = new(steps, Work, logger, context);
            var deliveries = Fake<IyOutboxReadRepository>((name, args) => {
                switch (name) {
                    case "ClaimBatch":
                        if (Outbox is null || Outbox.status != 0) return new List<yOutboxDTO>();
                        Outbox.processingat = DateTime.UtcNow; return new List<yOutboxDTO> { Outbox };
                    case "HasAcceptedDeliveryResult": return Receipt is not null;
                    case "IsCurrentDelivery": return Saga!.status == 1 && Step.status == 3;
                    case "MarkDeliveryDone": Assert.True(InTransaction); Outbox!.status = 1; return true;
                    case "MarkDeliveryRetry": Assert.True(InTransaction); Outbox!.retrycount = (int)args![2]!; return true;
                    case "MarkDeliveryDeadLetter": Assert.True(InTransaction); Outbox!.status = 4; return true;
                }
                return null;
            });
            var publisher = Fake<IQueuePublisher>((_, _) => { QueueCalls++; throw new InvalidOperationException("Unexpected broker delivery."); });
            Strategy = new(this, context);
            var factory = new TranscriptionDeliveryFactory(new QueueOutboxDeliveryStrategy(publisher),
                null!, null!, new CentralTranscriptionOptions(), Strategy);
            outboxWorker = new(Work, deliveries, outboxWrites, publisher, logger, context, Listener, factory);
        }
        public async Task Prepare()
        {
            var result = await SagaWorker.ExecuteAsync(new Command.Patterns.InputCommand());
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(0, result.Data.Failed);
            Assert.NotNull(Outbox);
        }
        public Task Deliver() => outboxWorker.ExecuteAsync(new yOutboxInputCommand());
        public async Task Apply() {
            await inboxWorker.ExecuteAsync(new Command.Patterns.InputCommand());
            await SagaWorker.ExecuteAsync(new Command.Patterns.InputCommand());
        }
        public OutboxDeliveryRequest DeliveryRequest() => new(
            new QueueMessage(Outbox!.type, Outbox.payload) { MenssageId = Outbox.messageid, CorrelationId = Outbox.correlationid },
            Outbox.transportdata, Outbox.transporttype, 2, "central.diagnostic.collected");
        public Task<DiagnosticCollectionResult> CollectAsync(DiagnosticCollectionRequest request, CancellationToken token)
            => CollectorFailure is { } failure ? Task.FromException<DiagnosticCollectionResult>(failure) : Workflow.CollectAsync(request, token);
        public void Lock(string id, int tenant, int user) => Assert.True(InTransaction);
        public SupportDiagnosticSession? Load(string id, int tenant, int user) =>
            Session is not null && Session.Id == id && Session.TenantId == tenant && Session.UserId == user
                ? JsonSerializer.Deserialize(JsonSerializer.Serialize(Session, SupportDiagnosticJson.Default.SupportDiagnosticSession),
                    SupportDiagnosticJson.Default.SupportDiagnosticSession) : null;
        public void Save(SupportDiagnosticSession session) { Assert.True(InTransaction); Session = session; }
        public void SaveBundle(SupportDiagnosticSession session, DiagnosticEvidenceBundle bundle) {
            Assert.True(InTransaction); Bundle = bundle; BundleWrites++;
            if (FailBundleWrite) throw new InvalidOperationException("Synthetic final write failure.");
        }
        public DiagnosticEvidenceBundle? LoadBundle(string id, int tenant, int user) => Load(id, tenant, user) is null ? null : Bundle;
        public IReadOnlyList<DiagnosticSessionReference> ListByTicket(string id, int tenant, int user) => [];
    }
    private sealed record Snapshot(SupportDiagnosticSession? Session, DiagnosticEvidenceBundle? Bundle,
        ySagaDTO? Saga, yOutboxDTO? Outbox, string? Receipt);
    private sealed class Clock : TimeProvider {
        public DateTimeOffset Now = DateTimeOffset.UtcNow.AddMinutes(-2);
        public override DateTimeOffset GetUtcNow() => Now;
    }
    private sealed class Probe(Func<bool> inTransaction) : ISupportDiagnosticProbe {
        public int Calls;
        public bool SawTransaction;
        public Task<IReadOnlyList<DiagnosticLayer>> CheckAsync(SupportDiagnosticSession session, CancellationToken token) => Task.FromResult<IReadOnlyList<DiagnosticLayer>>([]);
        public Task<DiagnosticEvidenceSummary> SummarizeAsync(SupportDiagnosticSession session, string loki, string tempo, CancellationToken token) {
            SawTransaction |= inTransaction(); Calls++;
            return Task.FromResult(new DiagnosticEvidenceSummary(0, [], ["Nenhum trace retido confirmado."]));
        }
    }
    private sealed class Context : IExecutionContext {
        public int UserId { get; private set; } = 7;
        public int TenantID { get; private set; } = 2;
        public string TraceId => "support-outbox-test";
        public string ProcessingScope => "support-outbox-test";
        public ExecutionOrigin Origem => (ExecutionOrigin)0;
        public IEnumerable<Claim> Claims => [];
        public void SetTenantId(int id) => TenantID = id;
        public void SetUserId(int id) => UserId = id;
        public void SetTraceId(string id) { }
        public void SetOrigem(ExecutionOrigin origin) { }
    }
    public class Stub<T> : DispatchProxy {
        public Func<string, object?[]?, object?> Call = null!;
        protected override object? Invoke(MethodInfo? method, object?[]? args) => Call(method!.Name, args);
    }
    private static T Fake<T>(Func<string, object?[]?, object?> call) where T : class {
        var proxy = DispatchProxy.Create<T, Stub<T>>(); ((Stub<T>)(object)proxy).Call = call; return proxy;
    }
}
