using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Yeshua.OperationalIntelligence.Api.Modules.AgentTasks;

namespace Yeshua.OperationalIntelligence.Api.Tests;

[TestClass]
public sealed class AgentTaskExecutionLimitTests
{
    [TestMethod]
    public async Task OldOrderRunsBeyondThirtyMinutesWithoutTimerOrReplayAndCompletes()
    {
        var clock = new ManualClock();
        var repository = new AgentTaskTestRepository();
        // Historical prose is not a structured execution policy.
        const string historicalMessage = "O timeout antigo era 30 minutos; continue a implementacao.";
        var receipt = await repository.AcceptAsync(new("old", historicalMessage), 10, default);
        var executor = new CheckpointExecutor();
        var control = new AgentTaskExecutionControl();
        var running = new ProcessAgentTaskReceiver(repository, executor, Options.Create(new AgentTaskOptions()), control, clock)
            .ExecuteAsync((await repository.ClaimAsync(default))!, default);
        await executor.Started.Task;
        clock.Advance(TimeSpan.FromDays(2));
        Assert.AreEqual(0, clock.TimerCount);
        Assert.IsFalse(running.IsCompleted);
        Assert.IsNull(await repository.ClaimAsync(default));
        var duplicate = await repository.AcceptAsync(new("old", historicalMessage), 10, default);
        Assert.IsTrue(duplicate.Duplicate);
        Assert.AreEqual("Running", duplicate.Status);
        executor.Release.TrySetResult();
        await running.WaitAsync(TimeSpan.FromSeconds(5));
        var message = (await repository.ReadAsync(new(receipt.TaskId), default)).Messages.Single();
        Assert.AreEqual("Completed", message.Status);
        Assert.IsNull(message.ExecutionLimitSeconds);
        Assert.IsNull(message.StopReason);
        Assert.AreEqual(1, executor.Calls);
    }

    [TestMethod]
    public async Task ExplicitLimitPausesAndExplicitContinuationPreservesThreadCheckpointAndHasNoInheritedLimit()
    {
        var clock = new ManualClock();
        var repository = new AgentTaskTestRepository();
        var command = new SendAgentTaskCommand("limited", "Work", ExecutionLimitSeconds: 90);
        var receipt = await repository.AcceptAsync(command, 10, default);
        var executor = new CheckpointExecutor();
        var control = new AgentTaskExecutionControl();
        var processor = new ProcessAgentTaskReceiver(repository, executor, Options.Create(new AgentTaskOptions()), control, clock);
        var running = processor.ExecuteAsync((await repository.ClaimAsync(default))!, default);
        await executor.Started.Task;
        clock.Advance(TimeSpan.FromSeconds(89));
        Assert.IsFalse(running.IsCompleted);
        clock.Advance(TimeSpan.FromSeconds(1));
        await running.WaitAsync(TimeSpan.FromSeconds(5));
        var message = (await repository.ReadAsync(new(receipt.TaskId), default)).Messages.Single();
        Assert.AreEqual("Paused", message.Status);
        Assert.AreEqual("ExecutionLimitReached", message.StopReason);
        Assert.AreEqual(90, message.ExecutionLimitSeconds);
        Assert.AreEqual("Checkpoint preserved", message.Progress);
        Assert.IsNull(control.Read());
        Assert.IsNull(await repository.ClaimAsync(default));
        Assert.IsTrue((await repository.AcceptAsync(command, 10, default)).Duplicate);
        Assert.IsNull(await repository.ClaimAsync(default));
        await repository.AcceptAsync(new("resume", "Continue from checkpoint", receipt.TaskId), 10, default);
        var continuation = (await repository.ClaimAsync(default))!;
        Assert.IsTrue(continuation.IsContinuation);
        Assert.AreEqual("original-thread", continuation.ThreadId);
        Assert.IsNull(continuation.ExecutionLimitSeconds);
        executor.Release.TrySetResult();
        await processor.ExecuteAsync(continuation, default);
        Assert.AreEqual(2, executor.Calls);
        Assert.AreEqual(1, clock.TimerCount);
        Assert.AreEqual("Completed", (await repository.ReadAsync(new(receipt.TaskId), default)).Messages[0].Status);
    }

    [TestMethod]
    public async Task ExpiredLimitRemainsPausedEvenWhenTerminatedRuntimeThrowsIoError()
    {
        var repository = new AgentTaskTestRepository();
        var receipt = await repository.AcceptAsync(new("limit-io", "Work", ExecutionLimitSeconds: 10), 10, default);
        var clock = new ManualClock();
        var executor = new CancellationIoExecutor();
        var running = new ProcessAgentTaskReceiver(repository, executor, Options.Create(new AgentTaskOptions()),
            new AgentTaskExecutionControl(), clock).ExecuteAsync((await repository.ClaimAsync(default))!, default);
        await executor.Started.Task;
        clock.Advance(TimeSpan.FromSeconds(10));
        await running.WaitAsync(TimeSpan.FromSeconds(5));
        var message = (await repository.ReadAsync(new(receipt.TaskId), default)).Messages.Single();
        Assert.AreEqual("Paused", message.Status);
        Assert.AreEqual("ExecutionLimitReached", message.StopReason);
        Assert.IsFalse(message.Response!.Contains("private-token"));
    }

    private sealed class CancellationIoExecutor : IAgentTaskExecutor
    {
        public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public async Task<AgentTaskExecutionResult> ExecuteAsync(AgentTaskWorkItem item,
            Func<AgentTaskProgress, CancellationToken, Task> progress, CancellationToken cancellationToken)
        {
            Started.TrySetResult();
            try { await Task.Delay(Timeout.Infinite, cancellationToken); }
            catch (OperationCanceledException) { throw new IOException("private-token"); }
            return new("Unreachable", true);
        }
    }

    [TestMethod]
    public async Task InvalidStructuredLimitsNeverQueueAndLimitParticipatesInIdempotency()
    {
        var repository = new AgentTaskTestRepository();
        var options = Options.Create(new AgentTaskOptions { Enabled = true });
        var receiver = new SendAgentTaskReceiver(repository, options);
        var tool = new SendAgentTaskTool(receiver, options);
        foreach (var literal in new[] { "0", "-1", "4294968", "2147483648", "0.5", "\"60\"", "true", "{}", "null" })
        {
            using var json = JsonDocument.Parse($$"""{"requestId":"invalid","message":"Work","executionLimitSeconds":{{literal}}} """);
            await Assert.ThrowsExceptionAsync<ArgumentException>(() => tool.CallAsync(json.RootElement, default));
        }
        Assert.AreEqual(0, repository.AcceptedCount);
        using var valid = JsonDocument.Parse("""{"requestId":"valid","message":"Work","executionLimitSeconds":60}""");
        await tool.CallAsync(valid.RootElement, default);
        var command = new SendAgentTaskCommand("valid", "Work", ExecutionLimitSeconds: 60);
        Assert.IsTrue((await receiver.ExecuteAsync(command, default)).Duplicate);
        await Assert.ThrowsExceptionAsync<ArgumentException>(() => receiver.ExecuteAsync(command with { ExecutionLimitSeconds = null }, default));
        await Assert.ThrowsExceptionAsync<ArgumentException>(() => receiver.ExecuteAsync(command with { ExecutionLimitSeconds = 61 }, default));
        Assert.AreEqual(60, (await repository.ClaimAsync(default))!.ExecutionLimitSeconds);
        var schema = JsonSerializer.SerializeToElement(tool.InputSchema);
        Assert.IsFalse(schema.GetProperty("required").EnumerateArray().Any(value => value.GetString() == "executionLimitSeconds"));
        Assert.IsFalse(schema.GetProperty("properties").GetProperty("executionLimitSeconds").TryGetProperty("default", out _));
        var fromApi = JsonSerializer.Deserialize<SendAgentTaskCommand>(valid.RootElement, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.AreEqual(60, fromApi!.ExecutionLimitSeconds);
    }

    [TestMethod]
    public void LegacyGlobalTimeoutConfigurationCannotLimitAnyOrder()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        { ["AgentTasks:MaxTurnSeconds"] = "1800" }).Build();
        var services = new ServiceCollection().AddSingleton<IConfiguration>(configuration);
        services.AddLogging();
        services.AddAgentTasks();
        using var provider = services.BuildServiceProvider();
        Assert.AreEqual(45, provider.GetRequiredService<IOptions<AgentTaskOptions>>().Value.HeartbeatStaleSeconds);
    }

    [TestMethod]
    public async Task HostShutdownAndManualCancellationHaveDifferentReasonsAndNeverReplay()
    {
        foreach (var manual in new[] { false, true })
        {
            var repository = new AgentTaskTestRepository();
            var receipt = await repository.AcceptAsync(new("interrupt", "Work"), 10, default);
            var control = new AgentTaskExecutionControl();
            var executor = new CheckpointExecutor();
            using var shutdown = new CancellationTokenSource();
            var running = new ProcessAgentTaskReceiver(repository, executor, Options.Create(new AgentTaskOptions()), control)
                .ExecuteAsync((await repository.ClaimAsync(default))!, shutdown.Token);
            await executor.Started.Task;
            if (manual) await control.RequestRestartAsync(new(receipt.TaskId, "interrupt", true));
            else shutdown.Cancel();
            await running.WaitAsync(TimeSpan.FromSeconds(5));
            var message = (await repository.ReadAsync(new(receipt.TaskId), default)).Messages.Single();
            Assert.AreEqual(manual ? "Cancelled" : "Interrupted", message.Status);
            Assert.AreEqual(manual ? "ManualCancellation" : "HostShutdown", message.StopReason);
            Assert.IsNull(await repository.ClaimAsync(default));
        }
    }

    [TestMethod]
    public async Task HeartbeatStalenessNeverCancelsAndHeartbeatDoesNotReplaceProgress()
    {
        var repository = new AgentTaskTestRepository();
        var receipt = await repository.AcceptAsync(new("observe", "Work"), 10, default);
        var item = (await repository.ClaimAsync(default))!;
        await repository.ProgressAsync(item, new("thread", "Building"), default);
        await repository.ProgressAsync(item, new(null, "", Heartbeat: true), default);
        var clock = new ManualClock();
        var reader = new ReadAgentTaskReceiver(repository, new AgentTaskExecutionControl(), timeProvider: clock);
        clock.Advance(TimeSpan.FromDays(2));
        var message = (await reader.ExecuteAsync(new(receipt.TaskId), default)).Messages.Single();
        Assert.IsTrue(message.HeartbeatStale);
        Assert.AreEqual("Running", message.Status);
        Assert.AreEqual("Building", message.Progress);
        Assert.IsNotNull(message.LastHeartbeatAtUtc);
        Assert.IsNotNull(message.LastProgressAtUtc);
        Assert.IsNull(await repository.ClaimAsync(default));
    }

    private sealed class CheckpointExecutor : IAgentTaskExecutor
    {
        public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public int Calls { get; private set; }
        public async Task<AgentTaskExecutionResult> ExecuteAsync(AgentTaskWorkItem item,
            Func<AgentTaskProgress, CancellationToken, Task> progress, CancellationToken cancellationToken)
        {
            Calls++;
            await progress(new("original-thread", "Checkpoint preserved"), cancellationToken);
            Started.TrySetResult();
            await Release.Task.WaitAsync(cancellationToken);
            return new("Done", true);
        }
    }

    private sealed class ManualClock : TimeProvider
    {
        private DateTimeOffset _now = DateTimeOffset.UtcNow;
        private ManualTimer? _timer;
        public int TimerCount { get; private set; }
        public override DateTimeOffset GetUtcNow() => _now;
        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            TimerCount++;
            return _timer = new ManualTimer(callback, state, _now + dueTime);
        }
        public void Advance(TimeSpan elapsed)
        {
            _now += elapsed;
            _timer?.Fire(_now);
        }
        private sealed class ManualTimer(TimerCallback callback, object? state, DateTimeOffset due) : ITimer
        {
            private bool _disposed;
            public void Fire(DateTimeOffset now) { if (!_disposed && now >= due) { _disposed = true; callback(state); } }
            public bool Change(TimeSpan dueTime, TimeSpan period) => throw new NotSupportedException();
            public void Dispose() => _disposed = true;
            public ValueTask DisposeAsync() { Dispose(); return ValueTask.CompletedTask; }
        }
    }
}
