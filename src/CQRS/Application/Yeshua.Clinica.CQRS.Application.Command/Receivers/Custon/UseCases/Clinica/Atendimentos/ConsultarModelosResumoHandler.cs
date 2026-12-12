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

public partial class ConsultarModelosResumoHandler
{
    private readonly ISesoesReadRepository modelos;
    public ConsultarModelosResumoHandler(ILogger logger, IExecutionContext context, ISesoesReadRepository read) : base(logger, context)
        => modelos = read;
    protected partial Task<State<ConsultarModelosResumoOutputCommand>> CustomActionHookAsync(
        State<ConsultarModelosResumoOutputCommand> state, ConsultarModelosResumoInputCommand command, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try {
            return Task.FromResult(Success("Templates consultados.", new ConsultarModelosResumoOutputCommand {
                Modelos = modelos.ConsultarModelosResumo().Select(ModeloResumoMapping.ToInfo).ToList(),
                CamposDisponiveis = ModelosResumo.Campos.Select(f => new CampoResumoDisponivelInfo {
                    Chave = f.Key, Titulo = f.Value.Title, MaximoCaracteres = f.Value.Limit
                }).ToList()
            }));
        } catch (AtendimentoException e) { return Task.FromResult(new State<ConsultarModelosResumoOutputCommand>(e.Status, e.Message, new())); }
    }
}

