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

using Dominio.Operational;

namespace Aplication.Interfaces.Services;

public interface IDiagnosticPolicyUpdater
{
    ValueTask<DiagnosticLease?> EnsureAsync(DiagnosticRequest? request, int tenantId, int userId,
        bool continuation, CancellationToken cancellationToken = default);
}

public interface IDiagnosticPolicySource
{
    Task<DiagnosticLease?> FetchAsync(DiagnosticRequest request, int tenantId, int userId,
        bool continuation, CancellationToken cancellationToken);
}

public interface IDiagnosticPolicyInstaller
{
    void Install(DiagnosticLease lease);
    bool IsReady(DiagnosticLease lease) => true;
}
