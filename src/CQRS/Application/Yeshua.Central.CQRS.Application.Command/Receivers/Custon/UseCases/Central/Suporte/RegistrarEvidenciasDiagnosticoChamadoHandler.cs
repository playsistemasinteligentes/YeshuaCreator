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
public partial class RegistrarEvidenciasDiagnosticoChamadoHandler
{
    private readonly SupportDiagnosticWorkflow workflow;
    public RegistrarEvidenciasDiagnosticoChamadoHandler(ILogger logger, IExecutionContext context, SupportDiagnosticWorkflow workflow) : base(logger, context)
    { _logger = logger; _executionContext = context; this.workflow = workflow; }
    protected partial Task<State<RegistrarEvidenciasDiagnosticoChamadoOutputCommand>> CustomActionHookAsync(
        State<RegistrarEvidenciasDiagnosticoChamadoOutputCommand> state, RegistrarEvidenciasDiagnosticoChamadoInputCommand comand, CancellationToken cancellationToken)
    {
        var tenant = _executionContext.TenantID; var user = _executionContext.UserId;
        if (tenant <= 0 || user <= 0) return Task.FromResult(ValidationError("Sessao invalida.", new RegistrarEvidenciasDiagnosticoChamadoOutputCommand()));
        try
        {
            var session = workflow.Enrich(comand.DiagnosticSessionId, tenant, user, comand.SnapshotJson, comand.ImagemRevisada);
            var bundle = workflow.RefreshEvidence(session.Id, tenant, user);
            return Task.FromResult(Success("OK", new RegistrarEvidenciasDiagnosticoChamadoOutputCommand {
                SessaoJson = JsonSerializer.Serialize(session, SupportDiagnosticJson.Default.SupportDiagnosticSession),
                ManifestoJson = bundle is null ? "" : JsonSerializer.Serialize(bundle, SupportDiagnosticJson.Default.DiagnosticEvidenceBundle) }));
        }
        catch (Exception exception) when (exception is ArgumentException or JsonException)
        { return Task.FromResult(ValidationError("Evidencia indisponivel ou invalida.", new RegistrarEvidenciasDiagnosticoChamadoOutputCommand())); }
    }
}
