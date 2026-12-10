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
public partial class ExecutarDiagnosticoChamadoHandler
{
    private readonly SupportDiagnosticWorkflow workflow;
    private readonly ISupportDiagnosticStore store;
    public ExecutarDiagnosticoChamadoHandler(ILogger logger, IExecutionContext context,
        SupportDiagnosticWorkflow workflow, ISupportDiagnosticStore store) : base(logger, context)
    { _logger = logger; _executionContext = context; this.workflow = workflow; this.store = store; }
    protected partial async Task<State<ExecutarDiagnosticoChamadoOutputCommand>> CustomActionHookAsync(
        State<ExecutarDiagnosticoChamadoOutputCommand> state, ExecutarDiagnosticoChamadoInputCommand comand, CancellationToken cancellationToken)
    {
        var tenant = _executionContext.TenantID; var user = _executionContext.UserId;
        if (tenant <= 0 || user <= 0) return ValidationError("Sessao invalida.", new());
        try
        {
            var session = comand.Operacao switch {
                "Start" => workflow.Start(comand.DiagnosticSessionId, comand.ChamadoId, tenant, user),
                "Check" => await workflow.CheckAsync(comand.DiagnosticSessionId, tenant, user, cancellationToken),
                "Record" => workflow.Record(comand.DiagnosticSessionId, tenant, user),
                "Append" => workflow.Append(comand.DiagnosticSessionId, tenant, user, comand.EventosJson),
                "Stop" => workflow.Stop(comand.DiagnosticSessionId, tenant, user, comand.EventosJson),
                _ => throw new ArgumentException("Operacao invalida.") };
            var bundle = store.LoadBundle(session.Id, tenant, user);
            return Success("OK", new() {
                SessaoJson = JsonSerializer.Serialize(session, SupportDiagnosticJson.Default.SupportDiagnosticSession),
                ManifestoJson = bundle is null ? "" : JsonSerializer.Serialize(bundle, SupportDiagnosticJson.Default.DiagnosticEvidenceBundle) });
        }
        catch (Exception exception) when (exception is ArgumentException or JsonException)
        { return ValidationError("Nao foi possivel validar a sessao diagnostica.", new()); }
    }
}
