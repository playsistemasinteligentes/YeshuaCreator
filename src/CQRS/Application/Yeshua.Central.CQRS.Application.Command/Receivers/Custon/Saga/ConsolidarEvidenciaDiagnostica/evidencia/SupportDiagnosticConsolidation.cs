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
using Command.Patterns.OutBox;
using Dominio.Patterns.Saga;
using RepositoryInterfaces.Diagnostics;
using System.Text.Json;
namespace Command.Receivers;
public partial class ConsolidarEvidenciaChamadoHandler
{
    private readonly SupportDiagnosticWorkflow workflow;
    private readonly IExecutionContext context;
    private readonly OutboxService outbox;
    public ConsolidarEvidenciaChamadoHandler(SupportDiagnosticWorkflow workflow, IExecutionContext context, OutboxService outbox)
        => (this.workflow, this.context, this.outbox) = (workflow, context, outbox);
    partial void CustomExecute(SagaBase saga, SagaStepBase step)
    {
        var request = workflow.PrepareCollectionWithinTransaction(saga.EntityId, context.TenantID, context.UserId);
        if (request is null) { saga.CompleteCurrentStep(step.Payload); return; }
        // Freeze the provider when persisting the request, including recovered deliveries.
        outbox.AddOutBoxEvent("support.diagnostic.collect",
            JsonSerializer.SerializeToElement(request, SupportDiagnosticJson.Default.DiagnosticCollectionRequest),
            saga.EntityType, saga.EntityId, $"{step.CorrelationId}:{step.ExecutionCount}", step.CorrelationId, 2,
            new { DeliveryProvider = "SupportDiagnostics" }, saga.Id, step.Id);
    }

    partial void CustomApplyResponse(SagaBase saga, SagaStepBase step, string payload)
    {
        using var document = JsonDocument.Parse(payload);
        var receipt = document.RootElement;
        if (receipt.GetProperty("status").GetString() != "support.diagnostic.collected"
            || receipt.GetProperty("error").ValueKind != JsonValueKind.Null)
            throw new SagaStepExecutionException("Nao foi possivel reunir as evidencias.", retryable: false);
        var result = JsonSerializer.Deserialize(receipt.GetProperty("result"),
            SupportDiagnosticJson.Default.DiagnosticCollectionResult)
            ?? throw new SagaStepExecutionException("Retorno da coleta invalido.", retryable: false);
        try { workflow.ApplyCollectionWithinTransaction(result, saga.EntityId, context.TenantID, context.UserId); }
        catch (ArgumentException)
        { throw new SagaStepExecutionException("Retorno fora do escopo da coleta.", retryable: false); }
    }
}
