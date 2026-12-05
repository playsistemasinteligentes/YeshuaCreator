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
using Command.UseCase;
using Dominio.Interfaces;
using RepositoryInterfaces.Patterns.Command;
namespace Command.Receivers.UseCase;
public partial class RegistrarEventosDiagnosticoChamadoHandler
{
    private readonly ExecutarDiagnosticoChamadoHandler executor;
    public RegistrarEventosDiagnosticoChamadoHandler(ILogger logger, IExecutionContext context, ExecutarDiagnosticoChamadoHandler executor) : base(logger, context)
    { _logger = logger; _executionContext = context; this.executor = executor; }
    protected partial async Task<State<RegistrarEventosDiagnosticoChamadoOutputCommand>> CustomActionHookAsync(
        State<RegistrarEventosDiagnosticoChamadoOutputCommand> state, RegistrarEventosDiagnosticoChamadoInputCommand comand, CancellationToken cancellationToken)
    {
        var result = await executor.ExecuteAsync(new ExecutarDiagnosticoChamadoInputCommand {
            Operacao = "Append", ChamadoId = comand.ChamadoId,
            DiagnosticSessionId = comand.DiagnosticSessionId, EventosJson = comand.EventosJson
        }, cancellationToken);
        return new(result.StatusCode, result.Message, new() {
            SessaoJson = result.Data?.SessaoJson ?? "", ManifestoJson = result.Data?.ManifestoJson ?? ""
        }, false);
    }
}
