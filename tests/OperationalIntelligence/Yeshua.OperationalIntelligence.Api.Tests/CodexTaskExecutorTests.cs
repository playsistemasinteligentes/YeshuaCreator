using System.Diagnostics;
using Microsoft.Extensions.Options;
using Yeshua.OperationalIntelligence.Api.Modules.AgentTasks;

namespace Yeshua.OperationalIntelligence.Api.Tests;

[TestClass]
public sealed class CodexTaskExecutorTests
{
    [TestMethod]
    public async Task PublicationFaultRetainsCompletedTurnAndWorkspaceWithoutClaimingPublicationOrReplaying()
    {
        var root = Path.Combine(Path.GetTempPath(), "yeshua-publish-outcome-" + Guid.NewGuid().ToString("N"));
        var taskId = Guid.NewGuid();
        var workspace = Path.Combine(root, taskId.ToString("N"));
        Directory.CreateDirectory(Path.Combine(workspace, ".git"));
        var checkpoint = Path.Combine(workspace, "checkpoint.txt");
        await File.WriteAllTextAsync(checkpoint, "work preserved");
        try
        {
            var options = Options.Create(new AgentTaskOptions
            {
                WorkspacePath = root,
                RuntimeScript = Path.Combine(AppContext.BaseDirectory, "Fixtures", "agent-outcome.cjs"),
                Git = new() { Enabled = true, WorkspacesRoot = root }
            });
            var git = new PublicationFaultWorkspace(options, taskId);
            var executor = new CodexTaskExecutor(options, git);
            var result = await executor.ExecuteAsync(new()
                { TaskId = taskId, RequestId = "publication", Mode = "workspace-write", Message = "complete", ExecutionLimitSeconds = 60 },
                (_, _) => Task.CompletedTask, default);
            Assert.IsFalse(result.Success);
            Assert.AreEqual("PublicationInterruption", result.StopReason);
            StringAssert.Contains(result.Response, "Completed turn evidence");
            Assert.IsFalse(result.Response.Contains("private-token"));
            Assert.AreEqual(1, git.PublicationCalls);
            Assert.AreEqual("work preserved", await File.ReadAllTextAsync(checkpoint));
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    private sealed class PublicationFaultWorkspace(IOptions<AgentTaskOptions> options, Guid taskId)
        : AgentGitWorkspace(options, new AgentGitHubClient(new HttpClient(), options))
    {
        public int PublicationCalls { get; private set; }
        protected override Task<string> RunAsync(string directory, AgentGitIdentity? identity, CancellationToken token, params string[] arguments)
        {
            if (arguments[0] == "status")
            {
                PublicationCalls++;
                throw new IOException("private-token");
            }
            return Task.FromResult(arguments[0] switch
            {
                "symbolic-ref" => Branch(taskId),
                "remote" => "https://github.com/playsistemasinteligentes/YeshuaCreator.git",
                "rev-parse" => new string('a', 40),
                _ => ""
            });
        }
    }

    [TestMethod]
    public async Task RuntimeInterruptionPreservesWorkspaceAndThreadAndReportsHeartbeatSeparately()
    {
        var workspace = Path.Combine(Path.GetTempPath(), "yeshua-task-outcome-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workspace);
        var checkpoint = Path.Combine(workspace, "checkpoint.txt");
        await File.WriteAllTextAsync(checkpoint, "work preserved");
        try
        {
            var executor = Create(new AgentTaskOptions
            {
                WorkspacePath = workspace,
                RuntimeScript = Path.Combine(AppContext.BaseDirectory, "Fixtures", "agent-outcome.cjs")
            });
            var observed = new List<AgentTaskProgress>();
            var result = await executor.ExecuteAsync(new()
                { TaskId = Guid.NewGuid(), RequestId = "technical", Message = "Fixture", ExecutionLimitSeconds = 60 },
                (progress, _) => { observed.Add(progress); return Task.CompletedTask; }, default);
            Assert.IsFalse(result.Success);
            Assert.AreEqual("RuntimeInterruption", result.StopReason);
            Assert.AreEqual("original-thread", observed.Single(progress => !progress.Heartbeat).ThreadId);
            Assert.AreEqual(1, observed.Count(progress => progress.Heartbeat));
            Assert.AreEqual("work preserved", await File.ReadAllTextAsync(checkpoint));
        }
        finally { Directory.Delete(workspace, recursive: true); }
    }

    [TestMethod]
    public async Task LostContinuationCannotStartANewConversation()
    {
        var executor = Create(new AgentTaskOptions { NodeExecutable = "must-not-run" });
        await Assert.ThrowsExceptionAsync<ArgumentException>(() => executor.ExecuteAsync(
            new() { TaskId = Guid.NewGuid(), IsContinuation = true }, (_, _) => Task.CompletedTask, default));
    }
    [TestMethod]
    public async Task CancellationStopsAdapterAndItsChildWithoutCallingAnyModel()
    {
        var executor = Create(new AgentTaskOptions
        {
            WorkspacePath = AppContext.BaseDirectory,
            RuntimeScript = Path.Combine(AppContext.BaseDirectory, "Fixtures", "agent-process.cjs"),
            NodeExecutable = "node"
        });
        var started = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var work = executor.ExecuteAsync(new() { TaskId = Guid.NewGuid(), RequestId = "process-test", Message = "Fixture" },
            (progress, _) => { started.TrySetResult(progress.ThreadId!); return Task.CompletedTask; }, stop.Token);
        int[] pids = [];
        try
        {
            var identity = await started.Task.WaitAsync(TimeSpan.FromSeconds(5));
            pids = identity.Split(':').Select(int.Parse).ToArray();
            stop.Cancel();
            try
            {
                await work.WaitAsync(TimeSpan.FromSeconds(8));
                Assert.Fail("Cancellation must interrupt the running adapter.");
            }
            catch (OperationCanceledException) { }
            // Waiting for the adapter only waits for that process. Its killed descendants
            // can still be exiting/reaped when the adapter has already exited.
            var exitDeadline = Stopwatch.StartNew();
            while (pids.Any(IsRunning) && exitDeadline.Elapsed < TimeSpan.FromSeconds(2))
                await Task.Delay(20);
            foreach (var pid in pids)
                Assert.IsFalse(IsRunning(pid), $"Fixture process {pid} must not survive cancellation.");
        }
        finally
        {
            stop.Cancel();
            try { await work.WaitAsync(TimeSpan.FromSeconds(8)); } catch (OperationCanceledException) { }
            foreach (var pid in pids)
                if (IsRunning(pid))
                {
                    using var process = Process.GetProcessById(pid);
                    process.Kill(entireProcessTree: true);
                    await process.WaitForExitAsync();
                }
        }
    }

    private static bool IsRunning(int pid)
    {
        try { using var process = Process.GetProcessById(pid); return !process.HasExited; }
        catch (ArgumentException) { return false; }
    }

    private static CodexTaskExecutor Create(AgentTaskOptions settings)
    {
        var options = Options.Create(settings);
        return new(options, new AgentGitWorkspace(options, new AgentGitHubClient(new HttpClient(), options)));
    }
}
