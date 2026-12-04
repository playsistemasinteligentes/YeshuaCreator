using ModelContextProtocol.Protocol;
using System.Net;
using System.Net.Http.Json;

namespace Yeshua.OperationalIntelligence.Api.Tests;

public sealed partial class McpCompatibilityTests
{
    [TestMethod]
    public async Task OrdinarySessionWithRequestedAdminScopeUsesAppsButAllAdministrativeToolsDenyWithoutReauthentication()
    {
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
        await using (var client = await BusinessConnect(host.PublicUrl, fixture.Token("ordinary-admin-scope")))
        {
            Assert.AreEqual(false, (await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments())).IsError ?? false);
            var administrative = (await client.ListToolsAsync()).Where(tool =>
                tool.ProtocolTool.Meta?["securitySchemes"]?.ToJsonString().Contains("datacenter:admin") == true).ToArray();
            Assert.AreEqual(17, administrative.Length);
            foreach (var tool in administrative)
            {
                var denied = await client.CallToolAsync(tool.Name, new Dictionary<string, object?>());
                Assert.AreEqual(true, denied.IsError, tool.Name);
                Assert.IsNull(denied.Meta?["mcp/www_authenticate"], tool.Name);
            }
            Assert.AreEqual(false, (await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments())).IsError ?? false);
        }
        Assert.AreEqual(0, host.Repository.AcceptedCount);
        Assert.AreEqual(2, fixture.Destination.Calls);
        using var http = new HttpClient();
        http.DefaultRequestHeaders.Authorization = new("Bearer", fixture.Token("ordinary-admin-scope"));
        using var rejected = await http.PutAsJsonAsync(host.PublicUrl[..^4] + "/api/operational-control/Fixture/Testing",
            new { defaultLevel = "Warning", defaultDepth = "D0", targets = Array.Empty<object>() });
        Assert.AreEqual(HttpStatusCode.Forbidden, rejected.StatusCode);
        Assert.AreEqual(0, rejected.Headers.WwwAuthenticate.Count);
        Assert.IsNull(host.Policies.Get("Fixture", "Testing"));
    }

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
        Assert.IsTrue(fixture.AuthenticatedPaths.Any(path => path == "/mcp"));
        Assert.IsFalse(fixture.AuthenticatedPaths.Any(path => path.StartsWith("/api/operations/", StringComparison.Ordinal)));
        var task = sent.StructuredContent!.Value.GetProperty("taskId").GetString();
        var read = await client.CallToolAsync("yeshua_task_read", new Dictionary<string, object?> { ["taskId"] = task });
        Assert.AreEqual(false, read.IsError ?? false);
        Assert.AreEqual(true, (await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments())).IsError);
        Assert.AreEqual(0, fixture.Destination.Calls);
    }
    [TestMethod]
    public async Task GenericSelfHttpDispatcherIsGoneOnBothListeners()
    {
        await using var host = await McpHost.StartAsync();
        using var http = new HttpClient();
        foreach (var endpoint in new[] { host.PublicUrl, host.PrivateUrl })
        {
            using var response = await http.PostAsJsonAsync(endpoint[..^4] + "/api/operations/yeshua_task_send",
                new { requestId = "must-not-queue", message = "Synthetic" });
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }
        Assert.AreEqual(0, host.Repository.AcceptedCount);
    }

    [TestMethod]
    public async Task ConventionalCentralPermissionAuthorizesLocallyWithoutOAuthAppScopes()
    {
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
        foreach (var defect in new[] { "permission", "application", "origin", "signature", "expired", "tenant", "subject" })
        {
            await using var client = await BusinessConnect(host.PublicUrl, fixture.ConventionalToken(defect));
            var result = await client.CallToolAsync("yeshua_task_send", new Dictionary<string, object?>
                { ["requestId"] = "normal-denied-" + defect, ["message"] = "Synthetic" });
            Assert.AreEqual(true, result.IsError, defect);
            Assert.AreEqual(0, host.Repository.AcceptedCount, defect);
        }
        await using var authorized = await BusinessConnect(host.PublicUrl, fixture.ConventionalToken());
        var allowed = await authorized.CallToolAsync("yeshua_task_send", new Dictionary<string, object?>
            { ["requestId"] = "normal-central-allowed", ["message"] = "Synthetic" });
        Assert.AreEqual(false, allowed.IsError ?? false, ((TextContentBlock)allowed.Content[0]).Text);
        Assert.AreEqual(1, host.Repository.AcceptedCount);
    }

    [TestMethod]
    public async Task SameMcpSessionExecutesAppAndLocalToolsWithoutRewritingItsBearer()
    {
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
        var token = fixture.Token("admin");
        await using var client = await BusinessConnect(host.PublicUrl, token);
        Assert.AreEqual(false, (await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments())).IsError ?? false);
        var sent = await client.CallToolAsync("yeshua_task_send", new Dictionary<string, object?>
            { ["requestId"] = "same-session-admin", ["message"] = "Synthetic" });
        Assert.AreEqual(false, sent.IsError ?? false);
        Assert.AreEqual(false, (await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments())).IsError ?? false);
        Assert.AreEqual(1, host.Repository.AcceptedCount);
        Assert.AreEqual(2, fixture.Destination.Calls);
        Assert.IsTrue(fixture.AuthenticatedBearers.All(bearer => bearer == "Bearer " + token));
    }

    [TestMethod]
    public async Task AppDispatchOnlyForwardsAndDestinationDenialDoesNotBecomeAnAdminChallenge()
    {
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
        var token = fixture.Token("scope"); // Only the normal discovery scope, no datacenter permission.
        await using var client = await BusinessConnect(host.PublicUrl, token);
        Assert.AreEqual(false, (await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments())).IsError ?? false);
        Assert.IsTrue(fixture.AuthenticatedPaths.Any(path => path == "/mcp"));
        Assert.IsTrue(fixture.AuthenticatedBearers.All(bearer => bearer == "Bearer " + token));
        Assert.IsFalse(fixture.Destination.Bearers.Any(bearer => bearer == token));
        fixture.Destination.Status = HttpStatusCode.Forbidden;
        var denied = await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments());
        Assert.AreEqual(true, denied.IsError);
        StringAssert.Contains(denied.StructuredContent!.Value.GetRawText(), "destination_denied");
        Assert.IsNull(denied.Meta?["mcp/www_authenticate"]);
    }

}
