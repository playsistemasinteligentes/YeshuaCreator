using Microsoft.Extensions.Options;

namespace Yeshua.OperationalIntelligence.Api.Modules.AgentTasks;

public sealed class ProcessAgentTaskReceiver(
    IAgentTaskRepository repository, IAgentTaskExecutor executor, IOptions<AgentTaskOptions> options,
    AgentTaskExecutionControl control, TimeProvider? timeProvider = null)
{
    public async Task ExecuteAsync(AgentTaskWorkItem item, CancellationToken cancellationToken)
    {
        using var execution = control.Begin(item, cancellationToken);
        using var limit = new CancellationTokenSource();
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(execution.Token, limit.Token);
        ITimer? timer = null;
        string status;
        string response;
        string? stopReason = null;
        try
        {
            AgentTaskExecutionLimit.Validate(item.ExecutionLimitSeconds);
            if (item.ExecutionLimitSeconds is { } seconds)
                timer = (timeProvider ?? TimeProvider.System).CreateTimer(_ => limit.Cancel(), null,
                    TimeSpan.FromSeconds(seconds), Timeout.InfiniteTimeSpan);
            if (item.Mode == "workspace-write" && !options.Value.AllowWorkspaceWrite)
                throw new ArgumentException("Escrita no workspace foi desativada antes da execucao.");
            var result = await executor.ExecuteAsync(item,
                (progress, token) => repository.ProgressAsync(item, progress, token), deadline.Token);
            deadline.Token.ThrowIfCancellationRequested();
            status = result.Success ? "Completed" : result.StopReason is not null ? "Interrupted" : "Failed";
            stopReason = result.StopReason;
            response = result.Response;
        }
        catch (OperationCanceledException)
        {
            status = "Interrupted";
            stopReason = "TechnicalInterruption";
            response = "Interrupcao tecnica recuperavel. Contexto e workspace preservados; confira o estado e solicite retomada explicita. Nenhum replay automatico.";
        }
        catch (ArgumentException exception)
        {
            status = "Failed";
            stopReason = "InvalidExecution";
            response = exception.Message;
        }
        catch
        {
            status = "Interrupted";
            stopReason = "TechnicalInterruption";
            response = "O agente nao concluiu a tarefa. Confira a disponibilidade do Codex, autenticacao e workspace no servidor. O pedido nao sera repetido automaticamente.";
        }
        finally
        {
            if (timer is not null) await timer.DisposeAsync();
        }
        // A terminated subprocess can surface an I/O/protocol error instead of OCE.
        // Classify by the host's cancellation source, never by that incidental error.
        if (cancellationToken.IsCancellationRequested)
        {
            status = "Interrupted";
            stopReason = "HostShutdown";
            response = "O servidor interrompeu a execucao. Contexto e workspace preservados; aguarde retomada explicita, sem repeticao automatica.";
        }
        else if (limit.IsCancellationRequested)
        {
            status = "Paused";
            stopReason = "ExecutionLimitReached";
            response = "Limite explicito desta ordem atingido. Execucao pausada, aguardando retomada; contexto e workspace preservados. Continue na mesma task com nova ordem e novo requestId. Nenhum replay automatico.";
        }
        if (execution.Finish())
        {
            status = "Cancelled";
            stopReason = "ManualCancellation";
            response = "O operador interrompeu esta execucao para recuperar o agente. Confira o workspace antes de enviar outra ordem. O pedido nao foi repetido automaticamente.";
        }
        response = response[..Math.Min(response.Length, options.Value.MaxResponseChars)];
        using var saveDeadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await repository.CompleteAsync(item, status, response, saveDeadline.Token, stopReason);
    }
}
