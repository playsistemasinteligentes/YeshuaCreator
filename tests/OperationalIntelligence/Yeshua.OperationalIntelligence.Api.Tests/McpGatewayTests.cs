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
    public async Task ActualNginxRoutesDirectlyToApplicationWithoutCentralRelay()
    {
        var binary = Environment.GetEnvironmentVariable("YESHUA_TEST_NGINX");
        if (string.IsNullOrWhiteSpace(binary)) Assert.Inconclusive("Set YESHUA_TEST_NGINX for the isolated TLS gateway test.");
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(server => server.Listen(IPAddress.Loopback, 0));
        await using var application = builder.Build();
        string? receivedBearer = null;
        var relayCalls = 0;
        application.MapPost("/yapi/agents/execute", () =>
        {
            Interlocked.Increment(ref relayCalls);
            return Results.StatusCode(500);
        });
        application.MapGet("/yapi/getMenu", (HttpContext http) =>
        {
            Assert.AreEqual("Bearer synthetic-central-session", http.Request.Headers.Authorization.ToString());
            http.Response.Headers["X-Yeshua-Application-Token"] = "gateway-application-session";
            return Results.Json(new { });
        });
        application.MapPost("/yapi/Sample/Execute", (HttpContext http, JsonElement body) =>
        {
            receivedBearer = http.Request.Headers.Authorization.ToString();
            Assert.AreEqual(1, body.GetProperty("quantity").GetInt32());
            return Results.Json(new { ok = true });
        });
        await application.StartAsync();
        HttpClient? routed = null;
        var fixture = new BusinessFixture { DestinationBaseAddress = new("https://destination.test/apps/clinica/") };
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: services =>
        {
            fixture.Configure(services);
            services.AddScoped<IApplicationDelegationSender>(sp => new global::Central.AgentOAuth.AgentApplicationSender(
                routed!, sp.GetRequiredService<global::Central.AgentOAuth.AgentApplicationCredentials>(),
                sp.GetRequiredService<TrustedBusinessCatalog>(), sp.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>()));
        });
        var upstream = new Uri(host.PublicUrl).GetLeftPart(UriPartial.Authority);
        await using var gateway = await IsolatedNginxGateway.Start(binary!, application.Urls.Single(), upstream);
        using var businessHttp = gateway.Client(); routed = businessHttp;
        using var http = gateway.Client();
        var token = fixture.Token("scope");
        http.DefaultRequestHeaders.Authorization = new("Bearer", token);
        await using var client = await McpClient.CreateAsync(new HttpClientTransport(new HttpClientTransportOptions
            { Endpoint = new Uri("https://central.test/operational/mcp"), TransportMode = HttpTransportMode.StreamableHttp },
            http, ownsHttpClient: false));
        var result = await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments());
        Assert.AreEqual(false, result.IsError ?? false, ((ModelContextProtocol.Protocol.TextContentBlock)result.Content[0]).Text);
        Assert.AreEqual("Bearer gateway-application-session", receivedBearer);
        Assert.AreEqual(0, relayCalls);
        Assert.IsTrue(fixture.AuthenticatedPaths.Any(path => path == "/mcp"));
        Assert.IsTrue(fixture.AuthenticatedBearers.All(bearer => bearer == "Bearer " + token));
    }

}
