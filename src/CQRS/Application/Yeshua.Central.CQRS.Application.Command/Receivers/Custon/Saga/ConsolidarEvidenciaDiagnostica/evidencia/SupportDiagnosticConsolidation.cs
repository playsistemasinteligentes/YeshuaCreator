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
using Command.Diagnostics;
using Dominio.Patterns.Saga;
namespace Command.Receivers;
public partial class ConsolidarEvidenciaChamadoHandler
{
    private readonly SupportDiagnosticWorkflow workflow;
    private readonly IExecutionContext context;
    public ConsolidarEvidenciaChamadoHandler(SupportDiagnosticWorkflow workflow, IExecutionContext context)
        => (this.workflow, this.context) = (workflow, context);
    partial void CustomExecute(SagaBase saga, SagaStepBase step)
    {
        workflow.ConsolidateAsync(saga.EntityId, context.TenantID, context.UserId, CancellationToken.None).GetAwaiter().GetResult();
    }
}
