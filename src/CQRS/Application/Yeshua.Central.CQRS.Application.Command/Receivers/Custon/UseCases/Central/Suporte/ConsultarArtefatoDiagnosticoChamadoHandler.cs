// <yeshua>
// artifact: DSL_SEEDED_CUSTOM_OWNED_BY_DEV
// createdBy: DSL
// ownership: IA_DEV
// editable: true
// regeneration: NEVER_OVERWRITE
// sourceOfTruth: THIS_FILE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationHandlesAndResolvers
// </yeshua>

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
using Command.UseCase;
using Dominio.Interfaces;
using RepositoryInterfaces.Diagnostics;
using RepositoryInterfaces.Patterns.Command;
using System.Text.Json;

namespace Command.Receivers.UseCase;
public partial class ConsultarArtefatoDiagnosticoChamadoHandler
{
    private readonly SupportDiagnosticWorkflow workflow;
    public ConsultarArtefatoDiagnosticoChamadoHandler(ILogger logger, IExecutionContext context, SupportDiagnosticWorkflow workflow) : base(logger, context)
    { _logger = logger; _executionContext = context; this.workflow = workflow; }
    protected partial Task<State<ConsultarArtefatoDiagnosticoChamadoOutputCommand>> CustomActionHookAsync(
        State<ConsultarArtefatoDiagnosticoChamadoOutputCommand> state, ConsultarArtefatoDiagnosticoChamadoInputCommand comand, CancellationToken cancellationToken)
    {
        var tenant = _executionContext.TenantID; var user = _executionContext.UserId;
        if (tenant <= 0 || user <= 0) return Task.FromResult(ValidationError("Sessao invalida.", new ConsultarArtefatoDiagnosticoChamadoOutputCommand()));
        try
        {
            var artifact = workflow.ReadArtifact(comand.DiagnosticSessionId, comand.ArtifactId, tenant, user);
            return Task.FromResult(Success("OK", new ConsultarArtefatoDiagnosticoChamadoOutputCommand {
                ArtefatoJson = JsonSerializer.Serialize(artifact, SupportDiagnosticJson.Default.DiagnosticArtifactContent) }));
        }
        catch (Exception exception) when (exception is ArgumentException or JsonException)
        { return Task.FromResult(ValidationError("Evidencia indisponivel ou invalida.", new ConsultarArtefatoDiagnosticoChamadoOutputCommand())); }
    }
}
