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

namespace Shared.Operational;

// One in-flight refresh per session/revision/actor on this instance. Bounded cache,
// short leases and negative caching also bound failures and untrusted header load.
public sealed class DiagnosticPolicyUpdater(
    IDiagnosticPolicySource source, IDiagnosticPolicyInstaller installer,
    IRuntimeIdentityProvider identity, TimeProvider clock) : IDiagnosticPolicyUpdater
{
    private readonly object gate = new();
    private readonly Dictionary<Key, Entry> entries = new();
    private readonly record struct Key(string Session, string Revision, int Tenant, int User);
    private sealed class Entry
    {
        public Task<DiagnosticLease?>? Flight;
        public DiagnosticLease? Lease;
        public DateTimeOffset Until;
    }

    public ValueTask<DiagnosticLease?> EnsureAsync(DiagnosticRequest? request, int tenantId, int userId,
        bool continuation, CancellationToken cancellationToken = default)
    {
        if (request is null) return ValueTask.FromResult<DiagnosticLease?>(null);
        return EnsureMarkedAsync(request, tenantId, userId, continuation, cancellationToken);
    }

    private ValueTask<DiagnosticLease?> EnsureMarkedAsync(DiagnosticRequest request, int tenantId, int userId,
        bool continuation, CancellationToken cancellationToken)
    {
        if (!ValidId(request.SessionId) || !ValidId(request.PolicyRevision) || tenantId <= 0 || userId <= 0)
            return ValueTask.FromResult<DiagnosticLease?>(null);
        var now = clock.GetUtcNow();
        var key = new Key(request.SessionId, request.PolicyRevision, tenantId, userId);
        Task<DiagnosticLease?> flight;
        lock (gate)
        {
            if (!entries.TryGetValue(key, out var entry))
            {
                if (entries.Count >= 256)
                {
                    foreach (var stale in entries.Where(pair => pair.Value.Flight is null && pair.Value.Until <= now).Select(pair => pair.Key).ToArray())
                        entries.Remove(stale);
                    if (entries.Count >= 256) return ValueTask.FromResult<DiagnosticLease?>(null);
                }
                entries[key] = entry = new Entry();
            }
            if (entry.Until > now)
            {
                if (entry.Lease?.Allows(request, tenantId, userId, identity.Current.Application, now, continuation) != true)
                    return ValueTask.FromResult<DiagnosticLease?>(null);
                try
                {
                    // A reconciliation snapshot may temporarily omit this target.
                    // Reuse the validated lease; the installer preserves the capture ledger.
                    if (!installer.IsReady(entry.Lease)) installer.Install(entry.Lease);
                    return ValueTask.FromResult(installer.IsReady(entry.Lease) ? entry.Lease with { Request = request } : null);
                }
                catch { return ValueTask.FromResult<DiagnosticLease?>(null); }
            }
            if (entry.Flight is null)
            {
                var completion = new TaskCompletionSource<DiagnosticLease?>(TaskCreationOptions.RunContinuationsAsynchronously);
                entry.Flight = completion.Task;
                _ = RefreshAsync(entry, completion, request, tenantId, userId, continuation);
            }
            flight = entry.Flight;
        }
        return WaitAsync(flight, request, tenantId, userId, continuation, cancellationToken);
    }

    private async ValueTask<DiagnosticLease?> WaitAsync(Task<DiagnosticLease?> flight, DiagnosticRequest request,
        int tenant, int user, bool continuation, CancellationToken cancellationToken)
    {
        try
        {
            var lease = await flight.WaitAsync(cancellationToken).ConfigureAwait(false);
            return lease?.Allows(request, tenant, user, identity.Current.Application, clock.GetUtcNow(), continuation) == true ? lease with { Request = request } : null;
        }
        catch { return null; } // Capture failure never changes the business operation.
    }

    private async Task RefreshAsync(Entry entry, TaskCompletionSource<DiagnosticLease?> completion,
        DiagnosticRequest request, int tenant, int user, bool continuation)
    {
        await Task.Yield();
        DiagnosticLease? lease = null;
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            lease = await source.FetchAsync(request, tenant, user, continuation, timeout.Token)
                .WaitAsync(timeout.Token).ConfigureAwait(false);
            var now = clock.GetUtcNow();
            if (lease?.Allows(request, tenant, user, identity.Current.Application, now, continuation) != true ||
                lease.LeaseUntilUtc > now.AddSeconds(5) || lease.MaximumCaptures > 50)
                lease = null;
            if (lease is not null) installer.Install(lease);
            if (lease is not null && !installer.IsReady(lease)) lease = null;
        }
        catch { lease = null; }
        lock (gate)
        {
            entry.Lease = lease;
            entry.Until = lease?.LeaseUntilUtc ?? clock.GetUtcNow().AddSeconds(2);
            completion.TrySetResult(lease);
            entry.Flight = null;
        }
    }

    private static bool ValidId(string? value) => value?.Length == 32 && Guid.TryParseExact(value, "N", out _);
}
