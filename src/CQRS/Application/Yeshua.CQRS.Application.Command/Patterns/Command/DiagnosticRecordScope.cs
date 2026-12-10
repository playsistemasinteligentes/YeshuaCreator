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

namespace Command.Patterns.Command;

public static class DiagnosticRecordScope
{
    public static IDisposable Begin(IExecutionContext context, DiagnosticRequest? request, int tenant, int user)
    {
        if (request is null)
            return DiagnosticExecution.Current is { } parent && (parent.TenantId != tenant || parent.UserId != user)
                ? DiagnosticExecution.Begin(null) : Empty.Instance;
        if (DiagnosticExecution.Current is { } current && current.TenantId == tenant && current.UserId == user)
        {
            if (current.Allows(current.Request, tenant, user, current.Application, DateTimeOffset.UtcNow, true))
                return Empty.Instance;
            request = current.Request;
        }
        DiagnosticLease? lease = null;
        try
        {
            if (context.DiagnosticPolicyUpdater is { } updater)
                lease = updater.EnsureAsync(request, tenant, user, true).AsTask().GetAwaiter().GetResult();
        }
        catch { }
        // Persisted record metadata is trusted for correlation, never for D2 authorization.
        return DiagnosticExecution.Begin(lease, request);
    }
    private sealed class Empty : IDisposable
    {
        public static readonly Empty Instance = new();
        public void Dispose() { }
    }
}
