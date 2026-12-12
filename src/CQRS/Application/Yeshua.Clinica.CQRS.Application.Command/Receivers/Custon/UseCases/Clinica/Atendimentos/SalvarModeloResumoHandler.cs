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

public partial class SalvarModeloResumoHandler
{
    private readonly ISesoesWriteRepository modelos;
    private readonly IUnitOfWork work;
    public SalvarModeloResumoHandler(ILogger logger, IExecutionContext context, ISesoesWriteRepository write, IUnitOfWork work) : base(logger, context)
        => (modelos, this.work) = (write, work);
    protected partial Task<State<SalvarModeloResumoOutputCommand>> CustomActionHookAsync(
        State<SalvarModeloResumoOutputCommand> state, SalvarModeloResumoInputCommand command, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (command.Campos?.Any(f => f is null) == true)
            return Task.FromResult(ValidationError("Informe campos válidos para o template.", new SalvarModeloResumoOutputCommand()));
        var request = new ModeloResumo(command.Id ?? "", command.Nome ?? "", command.OrientacaoGeral ?? "",
            (command.Campos ?? []).Select(f => new CampoResumo(f.Chave ?? "", f.Instrucao ?? "")).ToArray(), false, command.Ativo);
        try { request = ModelosResumo.Validar(request); }
        catch (ArgumentException e) { return Task.FromResult(ValidationError(e.Message, new SalvarModeloResumoOutputCommand())); }
        work.BeginTran();
        try {
            var model = modelos.SalvarModeloResumo(request); work.Commit();
            var info = ModeloResumoMapping.ToInfo(model);
            return Task.FromResult(Success("Template salvo.", new SalvarModeloResumoOutputCommand {
                Id = info.Id, Nome = info.Nome, OrientacaoGeral = info.OrientacaoGeral, Campos = info.Campos,
                Sistema = false, Ativo = info.Ativo
            }));
        } catch (AtendimentoException e) { work.Rollback(); return Task.FromResult(new State<SalvarModeloResumoOutputCommand>(e.Status, e.Message, new())); }
        catch (ArgumentException e) { work.Rollback(); return Task.FromResult(ValidationError(e.Message, new SalvarModeloResumoOutputCommand())); }
        catch { work.Rollback(); throw; }
    }
}

