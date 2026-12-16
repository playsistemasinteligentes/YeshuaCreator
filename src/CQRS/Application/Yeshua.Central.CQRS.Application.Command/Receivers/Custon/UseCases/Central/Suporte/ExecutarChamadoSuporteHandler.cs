using Aplication.Interfaces.Services;
using Command.Patterns.Transcription;
using Command.UseCase;
using Dominio.Interfaces;
using IRepository.Read;
using IRepository.Write;
using RepositoryInterfaces.Patterns.Command;
using RepositoryInterfaces.Patterns.UnitOfWork;
using System.Reflection;

namespace Command.Receivers.UseCase;

public partial class ExecutarChamadoSuporteHandler
{
    private static readonly string InstalledVersion = typeof(ExecutarChamadoSuporteHandler).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0] ?? "0.0.0";
    private readonly IUnitOfWork _work;
    private readonly IChamadoSuporteReadRepository _tickets;
    private readonly IChamadoSuporteWriteRepository _write;

    public ExecutarChamadoSuporteHandler(ILogger logger, IExecutionContext context, IUnitOfWork work,
        IChamadoSuporteReadRepository tickets, IChamadoSuporteWriteRepository write) : base(logger, context)
    { _logger = logger; _executionContext = context; _work = work; _tickets = tickets; _write = write; }

    protected partial Task<State<ExecutarChamadoSuporteOutputCommand>> CustomActionHookAsync(
        State<ExecutarChamadoSuporteOutputCommand> state, ExecutarChamadoSuporteInputCommand comand, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (_executionContext.TenantID <= 0 || _executionContext.UserId <= 0)
            return Invalid("Sessão inválida. Entre na Central antes de usar os chamados.");

        Guid identifier;
        if (comand.Operacao == "Preparar" && string.IsNullOrWhiteSpace(comand.ChamadoId))
            identifier = Guid.NewGuid();
        else if (!Guid.TryParse(comand.ChamadoId, out identifier) || identifier == Guid.Empty)
            return Invalid(comand.Operacao == "Preparar"
                ? "Omita chamadoId para a Central gerar o identificador ou informe um GUID válido e diferente de zero."
                : "Informe em chamadoId o GUID devolvido ao preparar o rascunho.");

        var id = identifier.ToString("N");
        if (comand.Operacao is "Consultar" or "AutorizarGravacao")
        {
            var ticket = _tickets.BuscarDoUsuario(id);
            if (ticket is null || comand.Operacao == "AutorizarGravacao" && ticket.Status != 0)
                return Task.FromResult(ValidationError("Rascunho nao encontrado para o usuario atual.", new ExecutarChamadoSuporteOutputCommand()));
            return Task.FromResult(Success("OK", Output(ticket)));
        }
        if (comand.Operacao is not ("Preparar" or "Abrir"))
            return Task.FromResult(ValidationError("Operacao invalida.", new ExecutarChamadoSuporteOutputCommand()));
        if (comand.Operacao == "Abrir")
        {
            if (string.IsNullOrWhiteSpace(comand.Assunto) || comand.Assunto.Length > 200)
                return Invalid("Preencha assunto com até 200 caracteres.");
            if (string.IsNullOrWhiteSpace(comand.Descricao) || comand.Descricao.Length > 20000)
                return Invalid("Preencha descricao com até 20000 caracteres.");
        }
        _work.BeginTran();
        try
        {
            _write.Travar(id, _executionContext.TenantID, _executionContext.UserId);
            var ticket = _tickets.BuscarDoUsuario(id);
            if (ticket is null && comand.Operacao == "Preparar")
            {
                ticket = new SupportTicketData {
                    Id = id, Aplicativo = Trim(comand.Aplicativo), Modulo = Trim(comand.Modulo),
                    Tela = Trim(comand.Tela), TituloTela = Trim(comand.TituloTela),
                    Rota = Trim(comand.Rota), Caminho = Trim(comand.Caminho),
                    FusoHorario = Trim(comand.FusoHorario), MomentoClienteUtc = Trim(comand.MomentoClienteUtc),
                    Versao = InstalledVersion
                };
                var error = ValidateDraftContext(ticket);
                if (error is not null)
                {
                    _work.Rollback();
                    return Invalid(error);
                }
                _write.InserirRascunho(ticket, _executionContext.TenantID, _executionContext.UserId);
            }
            if (ticket is null)
            {
                _work.Rollback();
                return Task.FromResult(ValidationError("Chamado nao encontrado para o usuario atual.", new ExecutarChamadoSuporteOutputCommand()));
            }
            if (comand.Operacao == "Abrir" && ticket.Status == 0)
            {
                if (!_write.Abrir(id, comand.Assunto.Trim(), comand.Descricao.Trim(), _executionContext.TenantID, _executionContext.UserId))
                    throw new InvalidOperationException("O chamado mudou. Consulte e tente novamente.");
                ticket.Status = 1; ticket.Assunto = comand.Assunto.Trim(); ticket.Descricao = comand.Descricao.Trim();
            }
            _work.Commit();
            return Task.FromResult(Success(ticket.Status == 1 ? "Chamado aberto." : "Rascunho preparado.", Output(ticket)));
        }
        catch { _work.Rollback(); throw; }
    }

    private static Task<State<ExecutarChamadoSuporteOutputCommand>> Invalid(string message) =>
        Task.FromResult(ValidationError(message, new ExecutarChamadoSuporteOutputCommand()));

    private static string Trim(string? value) => value?.Trim() ?? "";

    private static string? ValidateDraftContext(SupportTicketData ticket)
    {
        if (ticket.Aplicativo.Length == 0)
            return "Informe em aplicativo o identificador do aplicativo relacionado ao chamado.";
        if (ticket.Caminho.Length > 0 && (!ticket.Caminho.StartsWith('/') || ticket.Caminho.IndexOfAny(['?', '#']) >= 0))
            return "Em caminho, informe somente o caminho iniciado por /, sem ? nem #. Omita o campo se não houver uma tela.";
        if (ticket.Rota.Contains('?'))
            return "Em rota, informe somente a rota, sem ? nem parâmetros de URL.";

        (string Name, string Value, int Limit)[] fields = [
            ("aplicativo", ticket.Aplicativo, 100), ("modulo", ticket.Modulo, 100), ("tela", ticket.Tela, 100),
            ("tituloTela", ticket.TituloTela, 160), ("rota", ticket.Rota, 150), ("caminho", ticket.Caminho, 300),
            ("fusoHorario", ticket.FusoHorario, 100), ("momentoClienteUtc", ticket.MomentoClienteUtc, 40)
        ];
        foreach (var (name, value, limit) in fields)
        {
            if (value.Length > limit) return $"O campo {name} aceita até {limit} caracteres.";
            if (value.Any(char.IsControl)) return $"Remova os caracteres de controle do campo {name}.";
        }
        return null;
    }

    private static ExecutarChamadoSuporteOutputCommand Output(SupportTicketData ticket)
    {
        var output = new ExecutarChamadoSuporteOutputCommand {
            ChamadoId = ticket.Id, Aberto = ticket.Status == 1, Assunto = ticket.Assunto, Descricao = ticket.Descricao,
            Aplicativo = ticket.Aplicativo, Modulo = ticket.Modulo, Tela = ticket.Tela, Versao = ticket.Versao,
            SagaId = ticket.SagaId ?? 0, TranscricaoStatus = ticket.UploadId is null ? "none" : "pending"
        };
        if (ticket.UploadStatus == 0) output.TranscricaoStatus = "uploading";
        else if (ticket.SagaStatus == 3 || ticket.StepStatus == 6)
        {
            output.TranscricaoStatus = "failed";
            output.ErroTranscricao = "A transcricao nao foi concluida. Voce pode escrever o relato ou gravar novamente.";
        }
        else if (ticket.StepStatus == 5 && !string.IsNullOrWhiteSpace(ticket.TranscriptPayload))
        {
            output.Transcricao = AudioTranscriptionResult.ReadText(ticket.TranscriptPayload);
            output.TranscricaoStatus = "completed";
        }
        return output;
    }
}
