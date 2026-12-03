namespace Yeshua.OperationalIntelligence.Api.Modules.AgentTasks;

public sealed class ReadAgentTaskReceiver(IAgentTaskRepository repository, AgentTaskExecutionControl control,
    Microsoft.Extensions.Options.IOptions<AgentTaskOptions>? options = null, TimeProvider? timeProvider = null)
{
    public async Task<AgentTaskReadResult> ExecuteAsync(ReadAgentTaskQuery query, CancellationToken cancellationToken)
    {
        if (query.TaskId == Guid.Empty)
            throw new ArgumentException("taskId deve ser valido.");
        if (query.Limit is < 1 or > 20)
            throw new ArgumentException("limit deve estar entre 1 e 20.");
        var result = await repository.ReadAsync(query, cancellationToken);
        var now = (timeProvider ?? TimeProvider.System).GetUtcNow();
        foreach (var message in result.Messages)
            message.HeartbeatStale = message.Status == "Running" &&
                (message.LastHeartbeatAtUtc ?? message.StartedAtUtc) is { } observed &&
                now - observed > TimeSpan.FromSeconds(options?.Value.HeartbeatStaleSeconds ?? 45);
        return result with
        {
            Tasks = result.Tasks.Select((task, index) => task with
            {
                SelectionNumber = query.TaskId.HasValue ? null : index + 1
            }).ToArray(),
            ActiveExecution = control.Read(),
            Instruction = query.TaskId.HasValue
                ? "Leia estado, motivo de parada, progresso e resposta. Paused aguarda retomada explicita; Interrupted indica interrupcao tecnica; Cancelled indica cancelamento manual; Completed confirma conclusao. HeartbeatStale e aviso de observacao, nao prova travamento nem cancela por duracao. Selecione esta taskId apenas nesta conversa. Selecionar nao envia ordem. Para continuar use esta taskId e um novo requestId. Limite de tempo so vale para a ordem que o declara; omitir executionLimitSeconds significa sem limite. Consulte andamento sem reenviar. Nao repetir automaticamente."
                : "Apresente SelectionNumber, titulo e estado na ordem retornada e guarde a correspondencia numero -> taskId desta lista na conversa. O numero vale somente para esta lista, nao e uma identidade permanente. Ao ouvir 'task 3', consulte a taskId correspondente sem refazer a lista ou enviar ordem. Se perdeu a correspondencia ou houver ambiguidade, liste novamente e peca a escolha. Nao existe task selecionada globalmente no servidor."
        };
    }
}
