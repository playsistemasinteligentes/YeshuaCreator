using Aplication.Interfaces.Services;
using Command.UseCase;
using Dominio.Interfaces;
using RepositoryInterfaces.Patterns.Command;
namespace Command.Receivers.UseCase;
public partial class IniciarDemonstracaoChamadoHandler
{
    private readonly ExecutarDiagnosticoChamadoHandler executor;
    public IniciarDemonstracaoChamadoHandler(ILogger logger, IExecutionContext context, ExecutarDiagnosticoChamadoHandler executor) : base(logger, context)
    { _logger = logger; _executionContext = context; this.executor = executor; }
    protected partial async Task<State<IniciarDemonstracaoChamadoOutputCommand>> CustomActionHookAsync(
        State<IniciarDemonstracaoChamadoOutputCommand> state, IniciarDemonstracaoChamadoInputCommand comand, CancellationToken cancellationToken)
    {
        var result = await executor.ExecuteAsync(new ExecutarDiagnosticoChamadoInputCommand {
            Operacao = "Record", ChamadoId = comand.ChamadoId,
            DiagnosticSessionId = comand.DiagnosticSessionId, EventosJson = comand.EventosJson
        }, cancellationToken);
        return new(result.StatusCode, result.Message, new() {
            SessaoJson = result.Data?.SessaoJson ?? "", ManifestoJson = result.Data?.ManifestoJson ?? ""
        }, false);
    }
}
