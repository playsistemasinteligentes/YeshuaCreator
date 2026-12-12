using Command.UseCase;
using RepositoryInterfaces.Patterns.Command;

namespace Command.Receivers.UseCase;

// Compatibility response only: no consultation state is changed by this retired operation.
public partial class SelecionarModeloResumoConsultaHandler
{
    protected partial Task<State<SelecionarModeloResumoConsultaOutputCommand>> CustomActionHookAsync(
        State<SelecionarModeloResumoConsultaOutputCommand> state, SelecionarModeloResumoConsultaInputCommand command, CancellationToken cancellationToken)
        => Task.FromResult(new State<SelecionarModeloResumoConsultaOutputCommand>(410,
            "Escolha o template no envio do áudio. A consulta não armazena essa seleção.", new()));
}
