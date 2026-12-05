using Aplication.Interfaces.Services;
using Command.Patterns.Queue;
using Dominio.Operational;
using Dominio.Patterns.Saga;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Json;

namespace Yeshua.CQRS.Infrastructure.Shared.Tests;

[TestClass]
public sealed class DiagnosticPropagationTests
{
    [TestMethod]
    public void Saga_step_and_queue_envelope_keep_the_admitted_session_across_serialization()
    {
        var request = new DiagnosticRequest(Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N"), DateTimeOffset.UtcNow);
        var lease = Lease(request);
        string serialized;
        var saga = new Saga();
        using (DiagnosticExecution.Begin(lease))
        {
            saga.Start("record-1", "Fixture");
            Assert.AreEqual(request, saga.Diagnostic); Assert.AreEqual(request, saga.GetCurrent().Diagnostic);
            var identity = new OperationalExecutionIdentityState();
            using var scope = identity.Begin("Submit");
            serialized = JsonSerializer.Serialize(new QueueMessage("fixture", "opaque-business-payload", identity.Current));
        }
        var recovered = JsonSerializer.Deserialize<QueueMessage>(serialized)!;
        Assert.AreEqual(request, recovered.OperationalIdentity.Diagnostic);
        var worker = new OperationalExecutionIdentityState();
        using (worker.BeginFrom(recovered.OperationalIdentity, "Deliver"))
        {
            Assert.AreEqual(request, worker.Current.Diagnostic);
            Assert.AreEqual(recovered.ExecutionId, worker.Current.CausationId);
        }
        Assert.IsNull(DiagnosticExecution.Current);
    }

    [TestMethod]
    public void A_new_validated_reproduction_takes_precedence_over_a_previous_diagnostic_context()
    {
        var old = new DiagnosticRequest(Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N"), DateTimeOffset.UtcNow);
        var current = new DiagnosticRequest(Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N"), DateTimeOffset.UtcNow);
        var parent = new OperationalExecutionIdentity("root", "operation", "execution", null, old);
        using (DiagnosticExecution.Begin(Lease(current)))
        {
            var identity = new OperationalExecutionIdentityState();
            using var execution = identity.BeginFrom(parent, "ManualReproduction");
            Assert.AreEqual(current, identity.Current.Diagnostic);
            Assert.AreEqual("root", identity.Current.RootOperationId);
            Assert.AreEqual(current, new QueueMessage("fixture", "opaque", parent).Diagnostic);
        }
    }

    [TestMethod]
    public async Task Parallel_diagnostic_scopes_do_not_mix_tenants_sessions_or_normal_work()
    {
        var requests = Enumerable.Range(0, 24).Select(_ => new DiagnosticRequest(Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N"), DateTimeOffset.UtcNow)).ToArray();
        await Task.WhenAll(requests.Select(async (request, index) =>
        {
            using var diagnostic = DiagnosticExecution.Begin(Lease(request) with { TenantId = index + 1 });
            await Task.Yield();
            var identity = new OperationalExecutionIdentityState(); using var execution = identity.Begin("Work");
            Assert.AreEqual(request, identity.Current.Diagnostic); Assert.AreEqual(index + 1, DiagnosticExecution.Current!.TenantId);
        }));
        Assert.IsNull(DiagnosticExecution.Current);
        var normal = new OperationalExecutionIdentityState(); using var normalExecution = normal.Begin("Normal");
        Assert.IsNull(normal.Current.Diagnostic);
    }

    [TestMethod]
    public void A_suppressed_record_boundary_does_not_inherit_diagnostics_from_its_parent_identity()
    {
        var request = new DiagnosticRequest(Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N"), DateTimeOffset.UtcNow);
        var parent = new OperationalExecutionIdentity("root", "operation", "execution", null, request);
        using (DiagnosticExecution.Begin(Lease(request)))
        {
            using (DiagnosticExecution.Begin(null))
            {
                var identity = new OperationalExecutionIdentityState(); using var execution = identity.BeginFrom(parent, "OtherTenant");
                Assert.IsNull(identity.Current.Diagnostic); Assert.IsNull(new QueueMessage("fixture", "opaque", parent).Diagnostic);
            }
            Assert.AreEqual(request, DiagnosticExecution.Current!.Request);
        }
    }

    [TestMethod]
    public void An_unavailable_capture_lease_preserves_trusted_async_correlation_without_authorizing_d2()
    {
        var request = new DiagnosticRequest(Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N"), DateTimeOffset.UtcNow);
        using (DiagnosticExecution.Begin(null, request))
        {
            Assert.IsNull(DiagnosticExecution.Current); Assert.IsFalse(DiagnosticExecution.Applied);
            var state = new OperationalExecutionIdentityState(); using var execution = state.Begin("PersistedRecord");
            var message = new QueueMessage("fixture", "opaque", state.Current);
            Assert.AreEqual(request, message.OperationalIdentity.Diagnostic);
            var saga = new Saga(); saga.Start("record-1", "Fixture");
            Assert.AreEqual(request, saga.Diagnostic); Assert.AreEqual(request, saga.GetCurrent().Diagnostic);
        }
        Assert.IsNull(DiagnosticExecution.Current);
    }

    private static DiagnosticLease Lease(DiagnosticRequest request) => new(request, 2, 7, "Fixture",
        DateTimeOffset.UtcNow.AddMinutes(1), DateTimeOffset.UtcNow.AddSeconds(5), 50, "Recording", null, null);
    private sealed class Saga : SagaBase { public Saga() => AddStep(new Step()); }
    private sealed class Step : SagaStepBase { public Step() : base("step") { } }
}
