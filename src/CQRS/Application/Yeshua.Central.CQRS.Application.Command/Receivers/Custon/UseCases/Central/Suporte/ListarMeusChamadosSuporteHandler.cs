using Aplication.Interfaces.Services;
using Command.UseCase;
using Dominio.Interfaces;
using IRepository.Read;
using RepositoryInterfaces.Patterns.Command;
using System.Text.Json;

namespace Command.Receivers.UseCase;

public partial class ListarMeusChamadosSuporteHandler
{
    private readonly IChamadoSuporteReadRepository _tickets;
    public ListarMeusChamadosSuporteHandler(ILogger logger, IExecutionContext context,
        IChamadoSuporteReadRepository tickets) : base(logger, context)
    { _logger = logger; _executionContext = context; _tickets = tickets; }

    protected partial Task<State<ListarMeusChamadosSuporteOutputCommand>> CustomActionHookAsync(
        State<ListarMeusChamadosSuporteOutputCommand> state, ListarMeusChamadosSuporteInputCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (_executionContext.TenantID <= 0 || _executionContext.UserId <= 0)
            return Task.FromResult(ValidationError("Sessao invalida.", new ListarMeusChamadosSuporteOutputCommand()));
        if (command.Pagina is < 1 or > 100000 || command.TamanhoPagina is < 1 or > 50)
            return Task.FromResult(ValidationError("Paginacao invalida. Use pagina positiva e de 1 a 50 chamados por pagina.", new ListarMeusChamadosSuporteOutputCommand()));
        var total = _tickets.ContarAbertosDoUsuario();
        var lastPage = Math.Max(1, (int)Math.Ceiling((double)total / command.TamanhoPagina));
        var page = Math.Min(command.Pagina, lastPage);
        var items = _tickets.ListarAbertosDoUsuario(page, command.TamanhoPagina).Select(ticket => new {
            chamadoId = ticket.ChamadoId, assunto = ticket.Assunto, aplicativo = ticket.Aplicativo,
            tituloTela = ticket.TituloTela, abertoEmUtc = DateTime.SpecifyKind(ticket.AbertoEmUtc, DateTimeKind.Utc),
            evidenciasStatus = EvidenceStatus(ticket), coletaId = ticket.ColetaId
        });
        return Task.FromResult(Success("OK", new ListarMeusChamadosSuporteOutputCommand {
            ChamadosJson = JsonSerializer.Serialize(items), Pagina = page, TamanhoPagina = command.TamanhoPagina, Total = total
        }));
    }

    private static string EvidenceStatus(SupportTicketSummary ticket) => ticket.ColetaCompletude switch {
        "Complete" => "Concluídas", "Partial" => "Parciais", "Inconclusive" => "Inconclusivas",
        _ => ticket.ColetaId is null ? "Sem coleta" : ticket.ColetaEstado switch {
            "Expired" or "Failed" => "Não concluídas", _ => "Em preparação"
        }
    };
}
