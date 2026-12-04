using System.Net;

namespace Yeshua.OperationalIntelligence.Api.Tests;

public sealed partial class McpCompatibilityTests
{
    [TestMethod]
    public async Task BusinessExecutionUsesAppSessionDirectlyWithoutAnyCentralDispatch()
    {
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
        foreach (var url in new[] { host.PublicUrl, host.PrivateUrl })
        {
            await using var client = await BusinessConnect(url, fixture.Token("scope"));
            var result = await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments());
            Assert.AreEqual(false, result.IsError ?? false);
            Assert.AreEqual("completed", result.StructuredContent!.Value.GetProperty("outcome").GetString());
        }
        Assert.AreEqual(2, fixture.Destination.Calls);
        Assert.AreEqual(1, fixture.Destination.MenuCalls);
        Assert.IsTrue(fixture.Destination.Paths.All(path => path.StartsWith("https://sample.test/apps/sample/", StringComparison.Ordinal)));
        CollectionAssert.AreEqual(new[] { "synthetic-central-session", "prepared-only-for-tenant-7", "prepared-only-for-tenant-7" }, fixture.Destination.Bearers.ToArray());
    }

    [TestMethod]
    public async Task DestinationRejectionIsReturnedOnceWithoutAnAuthenticationLoop()
    {
        foreach (var status in new[] { HttpStatusCode.BadRequest, HttpStatusCode.Forbidden })
        {
            var fixture = new BusinessFixture();
            fixture.Destination.Status = status;
            await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
            await using var client = await BusinessConnect(host.PublicUrl, fixture.Token("scope"));
            var result = await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments());
            Assert.AreEqual(true, result.IsError);
            Assert.AreEqual((int)status, result.StructuredContent!.Value.GetProperty("httpStatus").GetInt32());
            Assert.AreEqual(status == HttpStatusCode.BadRequest ? "destination_rejected" : "destination_denied",
                result.StructuredContent.Value.GetProperty("outcome").GetString());
            Assert.IsNull(result.Meta?["mcp/www_authenticate"]);
            Assert.AreEqual(1, fixture.Destination.Calls);
            Assert.AreEqual(1, fixture.Destination.MenuCalls);
        }
    }
}
