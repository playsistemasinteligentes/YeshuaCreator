using Aplication.Interfaces.Services;
using Dominio.Operational;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shared.Operational;

namespace Yeshua.CQRS.Infrastructure.Shared.Tests;

[TestClass]
public sealed class DiagnosticPolicyUpdaterTests
{
    [TestMethod]
    public async Task Concurrent_requests_share_one_refresh_and_cache_then_renew_after_lease_expiry()
    {
        var f = new Fixture();
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        f.Source.Wait = release.Task;
        var calls = Enumerable.Range(0, 100).Select(_ => f.Updater.EnsureAsync(f.Request, 2, 7, false).AsTask()).ToArray();
        release.SetResult();
        Assert.IsTrue((await Task.WhenAll(calls)).All(lease => lease is not null));
        Assert.AreEqual(1, f.Source.Calls); Assert.AreEqual(1, f.Installer.Calls);
        Assert.IsNotNull(await f.Updater.EnsureAsync(f.Request, 2, 7, false));
        Assert.AreEqual(1, f.Source.Calls);
        f.Clock.Now = f.Clock.Now.AddSeconds(6);
        Assert.IsNotNull(await f.Updater.EnsureAsync(f.Request, 2, 7, false));
        Assert.AreEqual(2, f.Source.Calls);
    }

    [TestMethod]
    public async Task Absent_session_does_not_query_install_or_start_activity()
    {
        var f = new Fixture();
        for (var i = 0; i < 1000; i++) Assert.IsNull(await f.Updater.EnsureAsync(null, 2, 7, false));
        Assert.AreEqual(0, f.Source.Calls); Assert.AreEqual(0, f.Installer.Calls);
        Assert.IsNull(DiagnosticExecution.Current);
    }

    [TestMethod]
    public void Absent_session_does_not_allocate_per_execution()
    {
        var f = new Fixture();
        for (var i = 0; i < 100; i++) f.Updater.EnsureAsync(null, 2, 7, false).GetAwaiter().GetResult();
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 10000; i++) f.Updater.EnsureAsync(null, 2, 7, false).GetAwaiter().GetResult();
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        Assert.AreEqual(0L, allocated);
    }

    [TestMethod]
    public async Task Http_and_continuation_requests_share_the_same_revision_flight()
    {
        var f = new Fixture(); var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        f.Source.Wait = release.Task;
        var calls = Enumerable.Range(0, 80).Select(i => f.Updater.EnsureAsync(f.Request, 2, 7, i % 2 == 0).AsTask()).ToArray();
        release.SetResult(); Assert.IsTrue((await Task.WhenAll(calls)).All(lease => lease is not null));
        Assert.AreEqual(1, f.Source.Calls);
    }

    [TestMethod]
    public async Task A_source_that_ignores_cancellation_cannot_hold_the_business_execution_indefinitely()
    {
        var f = new Fixture(); var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        f.Source.Wait = release.Task; f.Source.IgnoreCancellation = true;
        Assert.IsNull(await f.Updater.EnsureAsync(f.Request, 2, 7, false).AsTask().WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.AreEqual(0, f.Installer.Calls); release.SetResult();
    }

    [TestMethod]
    public async Task Failure_is_shared_and_negatively_cached_without_throwing_into_business_execution()
    {
        var f = new Fixture(); f.Source.Fail = true;
        var results = await Task.WhenAll(Enumerable.Range(0, 50)
            .Select(_ => f.Updater.EnsureAsync(f.Request, 2, 7, false).AsTask()));
        Assert.IsTrue(results.All(lease => lease is null)); Assert.AreEqual(1, f.Source.Calls);
        Assert.IsNull(await f.Updater.EnsureAsync(f.Request, 2, 7, false));
        Assert.AreEqual(1, f.Source.Calls); Assert.AreEqual(0, f.Installer.Calls);
        f.Clock.Now = f.Clock.Now.AddSeconds(3); f.Source.Fail = false;
        Assert.IsNotNull(await f.Updater.EnsureAsync(f.Request, 2, 7, false));
        Assert.AreEqual(2, f.Source.Calls);
    }

    [TestMethod]
    public async Task A_cancelled_waiter_does_not_cancel_the_shared_refresh()
    {
        var f = new Fixture(); var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        f.Source.Wait = release.Task;
        using var cancellation = new CancellationTokenSource();
        var cancelled = f.Updater.EnsureAsync(f.Request, 2, 7, false, cancellation.Token).AsTask();
        var survivor = f.Updater.EnsureAsync(f.Request, 2, 7, false).AsTask();
        cancellation.Cancel(); Assert.IsNull(await cancelled); release.SetResult();
        Assert.IsNotNull(await survivor); Assert.AreEqual(1, f.Source.Calls);
    }

    [TestMethod]
    public async Task Tenant_user_revision_application_and_expiration_are_validated_after_fetch()
    {
        foreach (var mode in new[] { "tenant", "user", "revision", "application", "expired", "unbounded", "budget" })
        {
            var f = new Fixture(); f.Source.Mode = mode;
            Assert.IsNull(await f.Updater.EnsureAsync(f.Request, 2, 7, false), mode);
            Assert.AreEqual(0, f.Installer.Calls, mode);
        }
    }

    [TestMethod]
    public void Draining_accepts_only_an_existing_chain_before_stop_and_before_the_deadline()
    {
        var f = new Fixture(); var now = f.Clock.Now;
        var lease = f.Source.Lease(f.Request, 2, 7) with { Status = "Draining", StoppedAtUtc = now,
            DrainUntilUtc = now.AddSeconds(3), LeaseUntilUtc = now.AddSeconds(3) };
        Assert.IsTrue(lease.Allows(f.Request, 2, 7, "Clinica", now, true));
        Assert.IsFalse(lease.Allows(f.Request, 2, 7, "Clinica", now, false));
        Assert.IsFalse(lease.Allows(f.Request with { StartedAtUtc = now.AddSeconds(1) }, 2, 7, "Clinica", now.AddSeconds(1), true));
        Assert.IsFalse(lease.Allows(f.Request, 2, 7, "Clinica", now.AddSeconds(3), true));
    }

    private sealed class Fixture
    {
        public Clock Clock = new();
        public Source Source;
        public Installer Installer = new();
        public DiagnosticPolicyUpdater Updater;
        public DiagnosticRequest Request;
        public Fixture()
        {
            Source = new(Clock); Updater = new(Source, Installer, new Identity(), Clock);
            Request = new(Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N"), Clock.Now);
        }
    }
    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => Now;
    }
    private sealed class Identity : IRuntimeIdentityProvider
    { public RuntimeIdentity Current { get; } = new("Clinica", "Test", "1.0.0", "fixture", null); }
    private sealed class Installer : IDiagnosticPolicyInstaller
    { public int Calls; public void Install(DiagnosticLease lease) => Interlocked.Increment(ref Calls); }
    private sealed class Source(Clock clock) : IDiagnosticPolicySource
    {
        public int Calls; public bool Fail, IgnoreCancellation; public string Mode = ""; public Task? Wait;
        public DiagnosticLease Lease(DiagnosticRequest request, int tenant, int user) => new(request,
            tenant, user, "Clinica", clock.Now.AddMinutes(1), clock.Now.AddSeconds(5), 50, "Recording", null, null);
        public async Task<DiagnosticLease?> FetchAsync(DiagnosticRequest request, int tenantId, int userId,
            bool continuation, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref Calls);
            if (Wait is not null) { if (IgnoreCancellation) await Wait; else await Wait.WaitAsync(cancellationToken); }
            if (Fail) throw new HttpRequestException("Synthetic failure");
            var lease = Lease(request, tenantId, userId);
            return Mode switch {
                "tenant" => lease with { TenantId = 3 }, "user" => lease with { UserId = 8 },
                "revision" => lease with { Request = request with { PolicyRevision = Guid.NewGuid().ToString("N") } },
                "application" => lease with { Application = "Memorias" },
                "expired" => lease with { ExpiresAtUtc = clock.Now },
                "unbounded" => lease with { LeaseUntilUtc = clock.Now.AddHours(1) },
                "budget" => lease with { MaximumCaptures = 100000 }, _ => lease };
        }
    }
}
