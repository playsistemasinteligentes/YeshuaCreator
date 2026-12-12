using Aplication.Interfaces.Services;
using Clinica.Atendimentos;
using Clinica.Modelos;
using Command.UseCase;
using Dominio.Interfaces;
using IRepository.Read;
using IRepository.Write;
using RepositoryInterfaces.Patterns.Command;
using RepositoryInterfaces.Patterns.UnitOfWork;

namespace Command.Receivers.UseCase;

public partial class SelecionarModeloResumoConsultaHandler
{
    private readonly ISesoesReadRepository read;
    private readonly ISesoesWriteRepository write;
    private readonly IUnitOfWork work;
    public SelecionarModeloResumoConsultaHandler(ILogger logger, IExecutionContext context, ISesoesReadRepository read,
        ISesoesWriteRepository write, IUnitOfWork work) : base(logger, context)
        => (this.read, this.write, this.work) = (read, write, work);
    protected partial Task<State<SelecionarModeloResumoConsultaOutputCommand>> CustomActionHookAsync(
        State<SelecionarModeloResumoConsultaOutputCommand> state, SelecionarModeloResumoConsultaInputCommand command, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var selected = command.ModeloResumoId ?? "";
        if (command.SessaoId <= 0 || command.Versao < 0 || !ModelosResumo.IdentificadorValido(selected))
            return Task.FromResult(ValidationError("Escolha uma consulta e um template válidos.", new SelecionarModeloResumoConsultaOutputCommand()));
        work.BeginTran();
        try {
            var session = read.ExigirAtendimento(command.SessaoId);
            if (session.Versao != command.Versao || session.StatusProntuario == 3 || !string.IsNullOrEmpty(session.RegistroFinalizadoEm))
                throw new AtendimentoException("A consulta mudou ou o registro já foi finalizado.", 409);
            var effective = string.IsNullOrEmpty(selected)
                ? string.IsNullOrEmpty(session.ModeloResumoPadraoId) ? ModelosResumo.Padrao : session.ModeloResumoPadraoId : selected;
            ModelosResumo.Preparar(read.ExigirModeloResumo(effective), session.ModeloConsulta);
            var version = write.SelecionarModeloResumoConsulta(command.SessaoId, command.Versao, selected);
            work.Commit();
            return Task.FromResult(Success("Template selecionado para os próximos processamentos.", new SelecionarModeloResumoConsultaOutputCommand {
                Versao = version, ModeloResumoId = selected, ModeloResumoEfetivoId = effective
            }));
        } catch (AtendimentoException e) { work.Rollback(); return Task.FromResult(new State<SelecionarModeloResumoConsultaOutputCommand>(e.Status, e.Message, new())); }
        catch (ArgumentException e) { work.Rollback(); return Task.FromResult(ValidationError(e.Message, new SelecionarModeloResumoConsultaOutputCommand())); }
        catch { work.Rollback(); throw; }
    }
}
