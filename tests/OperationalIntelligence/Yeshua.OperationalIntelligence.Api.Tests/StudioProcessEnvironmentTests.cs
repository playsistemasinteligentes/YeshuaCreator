using System.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Yeshua.OperationalIntelligence.Api.Modules.AgentTasks;

namespace Yeshua.OperationalIntelligence.Api.Tests;

[TestClass]
[DoNotParallelize]
public sealed class StudioProcessEnvironmentTests
{
    [DataTestMethod]
    [DataRow(false, false)]
    [DataRow(false, true)]
    [DataRow(true, false)]
    [DataRow(true, true)]
    public void SqlProjectionReachesOnlyExplicitDevelopmentTaskProcesses(bool development, bool requested)
    {
        const string key = "YESHUA_AGENT_STUDIO_CONNECTIONS_JSON";
        var previous = Environment.GetEnvironmentVariable(key);
        try
        {
            Environment.SetEnvironmentVariable(key, "fixture-sql-projection");
            var start = new ProcessStartInfo("node");
            start.Environment["AgentTasks__Git__Token"] = "fixture-git-secret";
            start.Environment["JwtSettings__SecretKey"] = "fixture-jwt-secret";
            CodexProcessEnvironment.Apply(start, new() { AllowWorkspaceWrite = development }, requested);
            Assert.AreEqual(development && requested, start.Environment.ContainsKey(key));
            if (development && requested) Assert.AreEqual("fixture-sql-projection", start.Environment[key]);
            Assert.IsFalse(start.Environment.ContainsKey("AgentTasks__Git__Token"));
            Assert.IsFalse(start.Environment.ContainsKey("JwtSettings__SecretKey"));
            Assert.AreEqual(0, start.ArgumentList.Count);
        }
        finally { Environment.SetEnvironmentVariable(key, previous); }
    }
}
