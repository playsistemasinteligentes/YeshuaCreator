using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Central.AgentOAuth;
using Central.BusinessMcp;
using Command.UseCase;
using Microsoft.Extensions.Caching.Memory;

namespace Yeshua.Central.BusinessMcp.Tests;

public sealed class AgentApplicationSenderTests
{
    private const string Root = "synthetic-destination-test-root-at-least-32-bytes";
    private static AgentOAuthOptions Options() => new() { Issuer = "https://central.test/", Resource = "https://central.test/operational/mcp" };
    private static TrustedBusinessCatalog Catalog(string address = "https://clinica.test/") => new([new("Clinica", new Uri(address),
        JsonDocument.Parse(BusinessMcpTests.Document).RootElement.Clone(), [new("Sample.Commands.Execute", "existing", "application:Clinica")])]);
    private static LoginOutputCommand Owner() => new() { UserId = 17, tenantId = 7, catalogos = ["Central", "Clinica"], modulos = ["care"], email = "owner@example.test" };
    private static AgentApplicationCredentials Codec() => new(Options(), new JwtSettings { SecretKey = Root }, TimeProvider.System);
    private static DelegatedIdentity Identity(string snapshot, string owner = "17", int tenant = 7, string grant = "grant") => new(owner, tenant, "agent", grant, new HashSet<string>(["business:discover"]))
    {
        Principal = new ClaimsPrincipal(new ClaimsIdentity([new(AgentApplicationCredentials.ClaimType, snapshot),
            new("exp", DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds().ToString())], "verified-api"))
    };
    private static Task<PreparedApplicationCredentials> Prepare(AgentApplicationCredentials codec) =>
        new AgentApplicationPreparation(codec, new JwtSettings { SecretKey = Root }, TimeProvider.System)
            .PrepareAsync(Owner(), "agent", "grant", new HashSet<string>(["business:discover"]), default);

    [Fact]
    public async Task FirstUseOpensNormalSessionAndForwardsLiteralTokenWithoutApplicationScope()
    {
        using var destination = new Destination(); using var http = new HttpClient(destination);
        using var cache = new MemoryCache(new MemoryCacheOptions()); var codec = Codec();
        var prepared = await Prepare(codec);
        Assert.Equal(0, destination.Exchanges);
        var sender = new AgentApplicationSender(http, codec, Catalog(), cache);
        var identity = Identity(prepared.ProtectedValue);
        using var first = await sender.SendAsync(identity, "Clinica", "existing", new(HttpMethod.Post, "https://clinica.test/yapi/test"), default);
        using var second = await sender.SendAsync(identity, "Clinica", "existing", new(HttpMethod.Post, "https://clinica.test/yapi/test"), default);
        Assert.Equal(1, destination.Exchanges); Assert.Equal(2, destination.Commands);
        Assert.Equal(destination.ApplicationToken, destination.LastBearer);
        var normal = CentralSessionTokenIssuer.Issue(Owner(), new JwtSettings { SecretKey = Root }, TimeProvider.System).Token;
        var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var expected = handler.ReadJwtToken(normal).Claims.Where(c => c.Type is not ("iat" or "nbf" or "exp")).Select(c => (c.Type, c.Value));
        var actual = handler.ReadJwtToken(destination.CentralToken).Claims.Where(c => c.Type is not ("iat" or "nbf" or "exp")).Select(c => (c.Type, c.Value));
        Assert.Equal(expected, actual);
        Assert.DoesNotContain("owner@example.test", prepared.ProtectedValue);
    }
    [Fact]
    public async Task ParallelFirstUseSharesEntryAndRestartReopensThroughApi()
    {
        using var destination = new Destination(); using var http = new HttpClient(destination);
        using var cache = new MemoryCache(new MemoryCacheOptions()); var codec = Codec();
        var identity = Identity((await Prepare(codec)).ProtectedValue);
        var sender = new AgentApplicationSender(http, codec, Catalog(), cache);
        var calls = Enumerable.Range(0, 8).Select(_ => sender.SendAsync(identity, "Clinica", "existing", new(HttpMethod.Post, "https://clinica.test/yapi/test"), default));
        foreach (var response in await Task.WhenAll(calls)) response.Dispose();
        Assert.Equal(1, destination.Exchanges);
        using var fresh = new MemoryCache(new MemoryCacheOptions());
        using var after = await new AgentApplicationSender(http, Codec(), Catalog(), fresh).SendAsync(identity, "Clinica", "existing", new(HttpMethod.Post, "https://clinica.test/yapi/test"), default);
        Assert.Equal(2, destination.Exchanges);
    }
    [Theory]
    [InlineData(401)]
    [InlineData(403)]
    [InlineData(500)]
    public async Task DestinationDenialsAreReturnedWithoutAutomaticRetry(int status)
    {
        using var destination = new Destination { Status = status }; using var http = new HttpClient(destination);
        using var cache = new MemoryCache(new MemoryCacheOptions()); var codec = Codec();
        var identity = Identity((await Prepare(codec)).ProtectedValue);
        using var response = await new AgentApplicationSender(http, codec, Catalog(), cache).SendAsync(identity, "Clinica", "existing", new(HttpMethod.Post, "https://clinica.test/yapi/test"), default);
        Assert.Equal(status, (int)response.StatusCode); Assert.Equal(1, destination.Commands);
    }
    [Theory]
    [InlineData("owner")]
    [InlineData("tenant")]
    [InlineData("grant")]
    [InlineData("tamper")]
    public async Task ApiSessionCannotBeTransferredBetweenIdentities(string defect)
    {
        var codec = Codec(); var value = (await Prepare(codec)).ProtectedValue;
        if (defect == "tamper") value = value[..^8] + "tampered";
        var identity = Identity(value, defect == "owner" ? "18" : "17", defect == "tenant" ? 8 : 7, defect == "grant" ? "other" : "grant");
        Assert.Throws<BusinessAccessException>(() => codec.ReadCentralSession(identity));
    }
    [Fact]
    public async Task NewSessionDoesNotReuseAnotherGrantsApplicationToken()
    {
        using var destination = new Destination(); using var http = new HttpClient(destination);
        using var cache = new MemoryCache(new MemoryCacheOptions()); var codec = Codec();
        var first = await Prepare(codec);
        var next = await new AgentApplicationPreparation(codec, new JwtSettings { SecretKey = Root }, TimeProvider.System)
            .PrepareAsync(Owner(), "agent", "another-grant", new HashSet<string>(), default);
        var sender = new AgentApplicationSender(http, codec, Catalog(), cache);
        using var a = await sender.SendAsync(Identity(first.ProtectedValue), "Clinica", "existing", new(HttpMethod.Post, "https://clinica.test/yapi/test"), default);
        using var b = await sender.SendAsync(Identity(next.ProtectedValue, grant: "another-grant"), "Clinica", "existing", new(HttpMethod.Post, "https://clinica.test/yapi/test"), default);
        Assert.Equal(2, destination.Exchanges);
    }
    [Fact]
    public async Task GatewayPrefixIsPreserved()
    {
        using var destination = new Destination { SessionPath = "/apps/clinica/yapi/getMenu" }; using var http = new HttpClient(destination);
        using var cache = new MemoryCache(new MemoryCacheOptions()); var codec = Codec();
        using var response = await new AgentApplicationSender(http, codec, Catalog("https://clinica.test/apps/clinica/"), cache)
            .SendAsync(Identity((await Prepare(codec)).ProtectedValue), "Clinica", "existing", new(HttpMethod.Post, "https://clinica.test/apps/clinica/yapi/test"), default);
        Assert.Equal(1, destination.Exchanges);
    }
    private sealed class Destination : HttpMessageHandler
    {
        public int Exchanges, Commands, Status = 200;
        public string ApplicationToken = "opaque-api-token-with-original-roles-and-permissions", LastBearer = "", CentralToken = "", SessionPath = "/yapi/getMenu";
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            if (request.Method == HttpMethod.Get)
            {
                Assert.Equal(SessionPath, request.RequestUri!.AbsolutePath);
                CentralToken = request.Headers.Authorization!.Parameter!;
                Interlocked.Increment(ref Exchanges); await Task.Delay(10, ct);
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Headers.Add("X-Yeshua-Application-Token", ApplicationToken); return response;
            }
            LastBearer = request.Headers.Authorization!.Parameter!;
            Assert.Equal(ApplicationToken, LastBearer);
            Interlocked.Increment(ref Commands); return new HttpResponseMessage((HttpStatusCode)Status);
        }
    }
}
