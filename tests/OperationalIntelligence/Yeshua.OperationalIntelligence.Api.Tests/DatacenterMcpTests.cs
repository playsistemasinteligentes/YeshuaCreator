using ModelContextProtocol.Protocol;
using System.Net;
using System.Net.Http.Json;

namespace Yeshua.OperationalIntelligence.Api.Tests;

public sealed partial class McpCompatibilityTests
{
    [TestMethod]
    public async Task DirectHttpControlCannotBypassTheSameDatacenterPermission()
    {
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
        var url = host.PublicUrl[..^4] + "/api/operational-control/Fixture/Testing";
        var update = new { defaultLevel = "Warning", defaultDepth = "D0", targets = Array.Empty<object>() };
        using var http = new HttpClient();
        using var denied = await http.PutAsJsonAsync(url, update);
        Assert.AreEqual(HttpStatusCode.Unauthorized, denied.StatusCode);
        Assert.IsNull(host.Policies.Get("Fixture", "Testing"));
        http.DefaultRequestHeaders.Authorization = new("Bearer", fixture.AdministrativeToken());
        using var allowed = await http.PutAsJsonAsync(url, update);
        Assert.AreEqual(HttpStatusCode.OK, allowed.StatusCode);
        Assert.IsNotNull(host.Policies.Get("Fixture", "Testing"));
        http.DefaultRequestHeaders.Authorization = new("Bearer", fixture.Token());
        using var ordinary = await http.DeleteAsync(url + "/override");
        Assert.AreEqual(HttpStatusCode.Unauthorized, ordinary.StatusCode);
        Assert.IsNotNull(host.Policies.Get("Fixture", "Testing"));
        http.DefaultRequestHeaders.Authorization = null;
        using var localAgent = await http.PutAsJsonAsync(host.PrivateUrl[..^4] + "/api/operational-control/Local/Testing", update);
        Assert.AreEqual(HttpStatusCode.OK, localAgent.StatusCode);
    }

    [TestMethod]
    public async Task AllAdministrativeToolsAreDiscoverableButAnonymousCallsNeverReachTheirBackends()
    {
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
        await using var client = await ConnectAsync(host.PublicUrl);
        var tools = await client.ListToolsAsync();
        var administrative = tools.Where(tool => tool.ProtocolTool.Meta?["securitySchemes"]?.ToJsonString().Contains("datacenter:admin") == true).ToArray();
        Assert.AreEqual(17, administrative.Length);
        foreach (var tool in administrative)
        {
            var denied = await client.CallToolAsync(tool.Name, new Dictionary<string, object?>());
            Assert.AreEqual(true, denied.IsError, tool.Name);
            StringAssert.Contains(denied.Meta!.ToJsonString(), "mcp/www_authenticate");
            StringAssert.Contains(denied.Meta.ToJsonString(), "datacenter:admin");
        }
        Assert.AreEqual(0, host.Repository.AcceptedCount);
        Assert.AreEqual(0, fixture.Destination.Calls);
    }

    [TestMethod]
    public async Task DatacenterAccessRequiresGlobalPermissionScopeAndValidCentralOAuthSignature()
    {
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
        foreach (var defect in new[] { "permission", "scope", "kind", "owner", "issuer", "audience", "expired", "signature", "type" })
        {
            await using var deniedClient = await BusinessConnect(host.PublicUrl, fixture.AdministrativeToken(defect));
            var denied = await deniedClient.CallToolAsync("yeshua_task_send", new Dictionary<string, object?>
                { ["requestId"] = "admin-denied-" + defect, ["message"] = "Synthetic test" });
            Assert.AreEqual(true, denied.IsError, defect);
            Assert.AreEqual(0, host.Repository.AcceptedCount, defect);
            var publicDiscovery = await deniedClient.CallToolAsync("yeshua_business_applications");
            Assert.AreEqual(false, publicDiscovery.IsError ?? false, defect);
        }
    }

    [TestMethod]
    public async Task AuthorizedDatacenterOperatorUsesThePublicMcpWithoutBypassingBusinessPermissions()
    {
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
        await using var client = await BusinessConnect(host.PublicUrl, fixture.AdministrativeToken());
        var sent = await client.CallToolAsync("yeshua_task_send", new Dictionary<string, object?>
            { ["requestId"] = "authorized-admin-order", ["message"] = "Synthetic test" });
        Assert.AreEqual(false, sent.IsError ?? false, ((TextContentBlock)sent.Content[0]).Text);
        Assert.AreEqual(1, host.Repository.AcceptedCount);
        Assert.IsTrue(fixture.AuthenticatedPaths.Any(path => path.StartsWith("/api/operations/", StringComparison.Ordinal)));
        Assert.IsFalse(fixture.AuthenticatedPaths.Any(path => path == "/mcp"));
        var task = sent.StructuredContent!.Value.GetProperty("taskId").GetString();
        var read = await client.CallToolAsync("yeshua_task_read", new Dictionary<string, object?> { ["taskId"] = task });
        Assert.AreEqual(false, read.IsError ?? false);
        Assert.AreEqual(true, (await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments())).IsError);
        Assert.AreEqual(0, fixture.Destination.Calls);
    }
}
