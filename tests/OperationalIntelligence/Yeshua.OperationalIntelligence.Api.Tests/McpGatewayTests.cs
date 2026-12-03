using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System.Net;
using Central.BusinessMcp;
using Yeshua.OperationalIntelligence.Api.Modules.Mcp;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ModelContextProtocol.Client;
using Yeshua.Central.BusinessMcp.Tests;

namespace Yeshua.OperationalIntelligence.Api.Tests;

public sealed partial class McpCompatibilityTests
{
    [TestMethod]
    public async Task NginxPublicRouteCannotPromoteBearerOrForwardedHeadersToAdministrativeMcp()
    {
        var binary = Environment.GetEnvironmentVariable("YESHUA_TEST_NGINX");
        if (string.IsNullOrWhiteSpace(binary)) Assert.Inconclusive("Set YESHUA_TEST_NGINX for the isolated TLS gateway test.");
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
        var upstream = new Uri(host.PublicUrl).GetLeftPart(UriPartial.Authority);
        await using var gateway = await IsolatedNginxGateway.Start(binary!, upstream, upstream);
        using var http = gateway.Client();
        // Untrusted signature and spoofed proxy headers cannot grant a local
        // administrative permission. Discovery stays unified and public.
        using var rsa = RSA.Create(2048);
        static string B64(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        var header = B64(Encoding.UTF8.GetBytes("{\"alg\":\"RS256\",\"typ\":\"at+jwt\"}"));
        var payload = B64(JsonSerializer.SerializeToUtf8Bytes(new { iss = "https://central.test/", aud = "https://central.test/business/mcp",
            sub = "17", tenantId = "7", client_id = "synthetic-agent", token_kind = "delegated", delegation_kind = "external_agent",
            exp = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds() }));
        var token = header + "." + payload;
        token += "." + B64(rsa.SignData(Encoding.ASCII.GetBytes(token), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        http.DefaultRequestHeaders.Add("X-Forwarded-For", "127.0.0.1");
        http.DefaultRequestHeaders.Add("X-Forwarded-Proto", "https");
        http.DefaultRequestHeaders.Add("X-Forwarded-Host", "localhost");
        await using var client = await McpClient.CreateAsync(new HttpClientTransport(new HttpClientTransportOptions
            { Endpoint = new Uri("https://central.test/operational/mcp"), TransportMode = HttpTransportMode.StreamableHttp }, http, ownsHttpClient: false));
        Assert.AreEqual(24, (await client.ListToolsAsync()).Count);
        var denied = await client.CallToolAsync("yeshua_task_send", new Dictionary<string, object?> { ["requestId"] = "synthetic-gateway-denied", ["message"] = "synthetic" });
        Assert.AreEqual(true, denied.IsError);
        Assert.AreEqual(0, host.Repository.AcceptedCount);
        http.DefaultRequestHeaders.Authorization = new("Bearer", fixture.AdministrativeToken());
        var authorized = await client.CallToolAsync("yeshua_task_send", new Dictionary<string, object?>
            { ["requestId"] = "gateway-authorized", ["message"] = "synthetic" });
        Assert.AreEqual(false, authorized.IsError ?? false);
        Assert.AreEqual(1, host.Repository.AcceptedCount);
        http.DefaultRequestHeaders.Authorization = new("Bearer", fixture.ConventionalToken());
        var read = await client.CallToolAsync("yeshua_task_read");
        Assert.AreEqual(false, read.IsError ?? false);
        await using var privateClient = await ConnectAsync(host.PrivateUrl);
        Assert.IsTrue((await privateClient.ListToolsAsync()).Any(t => t.Name == "yeshua_task_send"));
    }
    [TestMethod]
    public async Task ActualNginxRoutesBusinessExecutionToCentralPrefixAndKeepsBearerIntact()
    {
        var binary = Environment.GetEnvironmentVariable("YESHUA_TEST_NGINX");
        if (string.IsNullOrWhiteSpace(binary)) Assert.Inconclusive("Set YESHUA_TEST_NGINX for the isolated TLS gateway test.");
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(server => server.Listen(IPAddress.Loopback, 0));
        await using var central = builder.Build();
        string? receivedBearer = null;
        central.MapPost("/yapi/agents/execute", (HttpContext http, JsonElement arguments) =>
        {
            receivedBearer = http.Request.Headers.Authorization.ToString();
            Assert.AreEqual("Sample", arguments.GetProperty("application").GetString());
            Assert.AreEqual("Sample.Execute", arguments.GetProperty("operation").GetString());
            return Results.Json(new BusinessResult("completed", "synthetic", 200, JsonSerializer.SerializeToElement(new { ok = true })));
        });
        await central.StartAsync();
        HttpClient? routed = null;
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: services =>
        {
            fixture.Configure(services);
            services.AddScoped<CentralBusinessApiClient>(sp => new(routed!, sp.GetRequiredService<TrustedBusinessCatalog>(),
                sp.GetRequiredService<IHttpContextAccessor>()));
        });
        var upstream = new Uri(host.PublicUrl).GetLeftPart(UriPartial.Authority);
        await using var gateway = await IsolatedNginxGateway.Start(binary!, central.Urls.Single(), upstream);
        using var businessHttp = gateway.Client(); routed = businessHttp;
        using var http = gateway.Client();
        var token = fixture.Token("scope");
        http.DefaultRequestHeaders.Authorization = new("Bearer", token);
        await using var client = await McpClient.CreateAsync(new HttpClientTransport(new HttpClientTransportOptions
            { Endpoint = new Uri("https://central.test/operational/mcp"), TransportMode = HttpTransportMode.StreamableHttp },
            http, ownsHttpClient: false));
        var result = await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments());
        Assert.AreEqual(false, result.IsError ?? false, ((ModelContextProtocol.Protocol.TextContentBlock)result.Content[0]).Text);
        Assert.AreEqual("Bearer " + token, receivedBearer);
        Assert.AreEqual(0, fixture.AuthenticatedPaths.Count);
    }

}
