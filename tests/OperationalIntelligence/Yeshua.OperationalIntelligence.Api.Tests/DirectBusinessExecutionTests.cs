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
    public async Task DestinationStatusAndBodyReachBothMcpEntriesWithoutRetryOrAuthenticationLoop()
    {
        foreach (var status in new[] { HttpStatusCode.BadRequest, HttpStatusCode.UnprocessableEntity,
            HttpStatusCode.Forbidden, HttpStatusCode.InternalServerError, HttpStatusCode.Accepted })
        {
            var fixture = new BusinessFixture();
            fixture.Destination.Status = status;
            fixture.Destination.ResponseBody = """{"message":"Cadastro rejeitado","messageList":["Telefone de Contato deve ser informado."],"data":null}""";
            await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
            var calls = 0;
            foreach (var url in new[] { host.PublicUrl, host.PrivateUrl })
            {
                await using var client = await BusinessConnect(url, fixture.Token("scope"));
                var result = await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments());
                Assert.AreEqual(status != HttpStatusCode.Accepted, result.IsError ?? false);
                var response = result.StructuredContent!.Value;
                Assert.AreEqual((int)status, response.GetProperty("httpStatus").GetInt32());
                Assert.AreEqual(status switch
                {
                    HttpStatusCode.Accepted => "accepted",
                    HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity => "destination_rejected",
                    HttpStatusCode.Forbidden => "destination_denied",
                    _ => "destination_failed"
                }, response.GetProperty("outcome").GetString());
                Assert.AreEqual(fixture.Destination.ResponseBody, response.GetProperty("data").GetRawText());
                Assert.IsNull(result.Meta?["mcp/www_authenticate"]);
                Assert.AreEqual(++calls, fixture.Destination.Calls);
            }
            Assert.AreEqual(1, fixture.Destination.MenuCalls);
        }
    }
}
