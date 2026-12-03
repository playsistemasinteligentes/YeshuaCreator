using System.Net.Http.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Central.AgentOAuth;
using Central.BusinessMcp;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using Yeshua.OperationalIntelligence.Api.Modules.Mcp;

namespace Yeshua.OperationalIntelligence.Api.Tests;

public sealed partial class McpCompatibilityTests
{
    [TestMethod]
    public async Task DiscoveryContractIncludesEveryFilterAndValidatesEveryReturnedPage()
    {
        await using var host = await McpHost.StartAsync(productionCatalog: true);
        foreach (var url in new[] { host.PublicUrl, host.PrivateUrl })
        {
            await using var client = await ConnectAsync(url);
            var tool = (await client.ListToolsAsync()).Single(t => t.Name == "yeshua_business_operations").ProtocolTool;
            CollectionAssert.AreEquivalent(new[] { "application", "query", "operation", "offset", "limit" },
                tool.InputSchema.GetProperty("properties").EnumerateObject().Select(p => p.Name).ToArray());
            var input = global::Json.Schema.JsonSchema.FromText(tool.InputSchema.GetRawText());
            var output = global::Json.Schema.JsonSchema.FromText(tool.OutputSchema!.Value.GetRawText());
            var arguments = new Dictionary<string, object?> { ["application"] = "Memorias", ["limit"] = 50 };
            var ids = new HashSet<string>(); int? total = null;
            while (true)
            {
                var result = await client.CallToolAsync("yeshua_business_operations", arguments);
                Assert.AreEqual(false, result.IsError ?? false);
                var data = result.StructuredContent!.Value;
                Assert.IsTrue(output.Evaluate(System.Text.Json.Nodes.JsonNode.Parse(data.GetRawText())).IsValid,
                    "The advertised output schema must describe metadata, transport and pagination.");
                total ??= data.GetProperty("total").GetInt32();
                foreach (var op in data.GetProperty("operations").EnumerateArray()) Assert.IsTrue(ids.Add(op.GetProperty("id").GetString()!));
                if (data.GetProperty("next").ValueKind == JsonValueKind.Null) break;
                var next = data.GetProperty("next").GetProperty("arguments");
                Assert.IsTrue(input.Evaluate(System.Text.Json.Nodes.JsonNode.Parse(next.GetRawText())).IsValid);
                Assert.IsFalse(next.TryGetProperty("query", out _));
                arguments = next.EnumerateObject().ToDictionary(p => p.Name, p => (object?)p.Value.Clone());
            }
            Assert.AreEqual(total!.Value, ids.Count);
            var search = await client.CallToolAsync("yeshua_business_operations", new Dictionary<string, object?> {
                ["application"] = "Memorias", ["query"] = "GET", ["offset"] = 0, ["limit"] = 1 });
            Assert.IsTrue(search.StructuredContent!.Value.GetProperty("total").GetInt32() > 1);
            var id = search.StructuredContent.Value.GetProperty("operations")[0].GetProperty("id").GetString();
            var exact = await client.CallToolAsync("yeshua_business_operations", new Dictionary<string, object?> {
                ["application"] = "Memorias", ["operation"] = id, ["limit"] = 1 });
            Assert.AreEqual(1, exact.StructuredContent!.Value.GetProperty("total").GetInt32());
        }
    }

    [TestMethod]
    public async Task UnifiedCatalogIsAnonymousExplicitAndDoesNotGrantAdministrativeAccess()
    {
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
        await using var client = await ConnectAsync(host.PublicUrl);
        var tools = await client.ListToolsAsync();
        Assert.AreEqual(24, tools.Count);
        var execute = tools.Single(t => t.Name == "yeshua_business_execute").ProtocolTool;
        Assert.AreEqual(false, execute.Annotations!.ReadOnlyHint);
        Assert.AreEqual(false, execute.Annotations.IdempotentHint);
        Assert.IsTrue(execute.Meta!.ToJsonString().Contains("oauth2"));
        var delegatedScopes = execute.Meta["securitySchemes"]![0]!["scopes"]!.AsArray();
        Assert.AreEqual(1, delegatedScopes.Count);
        Assert.AreEqual("business:discover", delegatedScopes[0]!.GetValue<string>());
        var anonymousNames = new[] { "yeshua_health", "yeshua_explorer", "yeshua_app_explore", "yeshua_source_search", "yeshua_business_applications", "yeshua_business_operations" };
        foreach (var anonymousTool in tools.Where(t => anonymousNames.Contains(t.Name)))
        {
            var schemes = anonymousTool.ProtocolTool.Meta!["securitySchemes"]!.AsArray();
            Assert.AreEqual(1, schemes.Count, anonymousTool.Name);
            Assert.AreEqual("noauth", schemes[0]!["type"]!.GetValue<string>(), anonymousTool.Name);
        }
        var apps = await client.CallToolAsync("yeshua_business_applications");
        Assert.AreEqual("Sample", apps.StructuredContent!.Value.GetProperty("applications")[0].GetProperty("id").GetString());
        var methods = await client.CallToolAsync("yeshua_business_operations", new Dictionary<string, object?> { ["application"] = "Sample" });
        var publicMethods = methods.StructuredContent!.Value.GetProperty("operations");
        Assert.AreEqual(1, publicMethods.GetArrayLength());
        Assert.AreEqual("Sample.Execute", publicMethods[0].GetProperty("id").GetString());
        Assert.IsFalse(methods.StructuredContent.Value.ToString().Contains("sample.test"));
        var denied = await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments());
        Assert.AreEqual(true, denied.IsError);
        Assert.IsTrue(denied.Meta!.ToJsonString().Contains("mcp/www_authenticate"));
        Assert.IsTrue(denied.Meta.ToJsonString().Contains("resource_metadata"));
        Assert.IsTrue(denied.Meta.ToJsonString().Contains("business:discover"));
        var unknown = BusinessFixture.Arguments(); unknown["application"] = "Unknown\" scope=injected";
        var unknownDenied = await client.CallToolAsync("yeshua_business_execute", unknown);
        Assert.IsFalse(unknownDenied.Meta!.ToJsonString().Contains("injected"));
        Assert.AreEqual(true, (await client.CallToolAsync("yeshua_task_read", new Dictionary<string, object?>())).IsError);
        Assert.AreEqual(0, fixture.Destination.Calls);
        StringAssert.Contains(client.ServerInstructions!, "yeshua_business_applications");
        StringAssert.Contains(client.ServerInstructions!, "yeshua_business_operations");
        StringAssert.Contains(client.ServerInstructions!, "yeshua_business_execute");
        // The administrative listener does not substitute for Central OAuth.
        await using var admin = await ConnectAsync(host.PrivateUrl);
        Assert.AreEqual(true, (await admin.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments())).IsError);
        Assert.AreEqual(0, fixture.Destination.Calls);
    }

    [TestMethod]
    public async Task UnifiedPublishedCatalogDiscoversRealContractsAndRejectsCredentials()
    {
        await using var host = await McpHost.StartAsync(productionCatalog: true);
        await using var client = await ConnectAsync(host.PublicUrl);
        var apps = await client.CallToolAsync("yeshua_business_applications");
        Assert.AreEqual(false, apps.IsError ?? false, apps.Content.OfType<TextContentBlock>().First().Text);
        var applications = apps.StructuredContent!.Value.GetProperty("applications");
        CollectionAssert.AreEquivalent(new[] { "APS.ADM", "Central", "Clinica", "Fiscal", "Memorias", "Presenca" },
            applications.EnumerateArray().Select(app => app.GetProperty("id").GetString()).ToArray());
        var page = await client.CallToolAsync("yeshua_business_operations", new Dictionary<string, object?> { ["application"] = "Presenca" });
        Assert.IsTrue(page.StructuredContent!.Value.GetProperty("total").GetInt32() > 10);
        Assert.AreEqual(10, page.StructuredContent.Value.GetProperty("operations").GetArrayLength());
        Assert.AreEqual("yeshua_business_operations", page.StructuredContent.Value.GetProperty("next").GetProperty("tool").GetString());
        var contracts = await client.CallToolAsync("yeshua_business_operations", new Dictionary<string, object?> {
            ["application"] = "Presenca", ["query"] = "Presenca.Presenca.Editorial.Consultar" });
        var operations = contracts.StructuredContent!.Value.GetProperty("operations");
        Assert.IsTrue(operations.GetArrayLength() >= 2);
        Assert.IsTrue(operations.EnumerateArray().Any(op => op.GetProperty("id").GetString() == "Presenca.Presenca.Editorial.ConsultarIdentidades"));
        Assert.IsTrue(operations.EnumerateArray().Any(op => op.GetProperty("id").GetString() == "Presenca.Presenca.Editorial.ConsultarRedacao"));
        Assert.IsTrue(operations.EnumerateArray().All(op => op.GetProperty("id").GetString()!.StartsWith("Presenca.Presenca.Editorial.Consultar", StringComparison.Ordinal)));
        Assert.IsFalse(contracts.StructuredContent.Value.GetRawText().Contains("https://playsis.com.br/apps/"));
        Assert.IsFalse(contracts.StructuredContent.Value.GetRawText().Contains("presenca.editorial"));
        await using var privateClient = await ConnectAsync(host.PrivateUrl);
        var privateApps = await privateClient.CallToolAsync("yeshua_business_applications");
        Assert.AreEqual(apps.StructuredContent.Value.GetRawText(), privateApps.StructuredContent!.Value.GetRawText());
        var args = BusinessFixture.Arguments();
        args["token"] = "must-not-be-accepted";
        Assert.AreEqual(true, (await client.CallToolAsync("yeshua_business_execute", args)).IsError);
        args.Remove("token");
        args["parameters"] = new { nested = new { access_token = "must-not-be-accepted" } };
        Assert.AreEqual(true, (await client.CallToolAsync("yeshua_business_execute", args)).IsError);
        Assert.AreEqual(true, (await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments())).IsError);
    }

    [TestMethod]
    public async Task UnifiedPrivateExecutionUsesTheSameOAuthWithoutTurningItIntoAdministrativeAccess()
    {
        var fixture = new BusinessFixture();
        await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
        await using var anonymous = await ConnectAsync(host.PrivateUrl);
        using var http = new HttpClient();
        var metadata = JsonDocument.Parse(await http.GetStringAsync(new Uri(new Uri(host.PrivateUrl), "/.well-known/oauth-protected-resource/mcp"))).RootElement;
        Assert.AreEqual("https://central.test/operational/mcp", metadata.GetProperty("resource").GetString());
        Assert.AreEqual("https://central.test/", metadata.GetProperty("authorization_servers")[0].GetString());
        Assert.IsFalse(metadata.GetRawText().Contains("PRIVATE KEY"));
        Assert.AreEqual(true, (await anonymous.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments())).IsError);
        Assert.AreEqual(0, fixture.Destination.Calls);
        await using var authorized = await BusinessConnect(host.PrivateUrl, fixture.Token());
        var result = await authorized.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments());
        Assert.AreEqual(false, result.IsError ?? false, result.Content.OfType<TextContentBlock>().First().Text);
        Assert.AreEqual("completed", result.StructuredContent!.Value.GetProperty("outcome").GetString());
        Assert.AreEqual(1, fixture.Destination.Calls);
    }

    [TestMethod]
    public async Task UnifiedExecutionValidatesTokensAndTenantsLocallyAcrossFreshHosts()
    {
        var fixture = new BusinessFixture();
        var validToken = fixture.Token();
        for (var restart = 0; restart < 2; restart++)
        {
            await using var host = await McpHost.StartAsync(productionCatalog: true, businessSetup: fixture.Configure);
            foreach (var scenario in new[] { "expired", "audience", "issuer", "signature", "type", "legacy", "tenant", "client", "owner", "grant", "corrupt-jwe" })
            {
                await using var invalid = await BusinessConnect(host.PublicUrl, fixture.Token(scenario));
                var denied = await invalid.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments());
                Assert.AreEqual(true, denied.IsError, scenario);
                // Public tools stay anonymous even with an invalid bearer header.
                Assert.AreEqual(false, (await invalid.CallToolAsync("yeshua_business_applications")).IsError ?? false, scenario);
            }
            Assert.AreEqual(restart, fixture.Destination.Calls);
            await using var client = await BusinessConnect(host.PublicUrl, validToken);
            var executed = await client.CallToolAsync("yeshua_business_execute", BusinessFixture.Arguments());
            Assert.AreEqual(false, executed.IsError ?? false, executed.Content.OfType<TextContentBlock>().First().Text);
            Assert.AreEqual("completed", executed.StructuredContent!.Value.GetProperty("outcome").GetString());
            Assert.AreEqual(restart + 1, fixture.Destination.Calls);
            // A business bearer never grants private operational capabilities.
            Assert.AreEqual(true, (await client.CallToolAsync("yeshua_storage_usage")).IsError);
            var args = BusinessFixture.Arguments(); args["operation"] = "yeshua_deploy";
            Assert.AreEqual(true, (await client.CallToolAsync("yeshua_business_execute", args)).IsError);
            args["operation"] = "Sample.Execute"; args["parameters"] = new { tenantId = 8 };
            Assert.AreEqual(true, (await client.CallToolAsync("yeshua_business_execute", args)).IsError);
            Assert.AreEqual(restart + 1, fixture.Destination.Calls);
        }
    }

    private static Task<McpClient> BusinessConnect(string url, string token) => McpClient.CreateAsync(new HttpClientTransport(new()
    {
        Endpoint = new Uri(url), TransportMode = HttpTransportMode.StreamableHttp,
        AdditionalHeaders = new Dictionary<string, string> { ["Authorization"] = "Bearer " + token }
    }));

    private sealed class BusinessFixture
    {
        internal const string Root = "synthetic-unified-business-root-at-least-32-bytes";
        private readonly AgentOAuthOptions options;
        public readonly BusinessDestination Destination = new();
        public readonly System.Collections.Concurrent.ConcurrentQueue<string> ForwardedBearers = new();
        public readonly System.Collections.Concurrent.ConcurrentQueue<string> AuthenticatedPaths = new();
        public BusinessFixture()
        {
            using var rsa = RSA.Create(2048);
            options = new() { Enabled = true, Issuer = "https://central.test/", Resource = "https://central.test/operational/mcp",
                SigningPrivateKeyPem = rsa.ExportRSAPrivateKeyPem(), Clients = [new() { ClientId = "fixture", DisplayName = "Fixture",
                    Applications = ["Sample"], RedirectUris = ["https://client.test/callback"], AllowDatacenterAdministration = true }] };
        }
        private static JsonElement Json(string value) => JsonDocument.Parse(value).RootElement.Clone();
        public void Configure(IServiceCollection services)
        {
            services.AddUnifiedBusinessExecution(options, Root);
            services.PostConfigure<Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerOptions>(AgentOAuthOptions.ResourceScheme,
                bearer => bearer.Events.OnMessageReceived = context =>
                {
                    AuthenticatedPaths.Enqueue(context.Request.Path.Value!);
                    return Task.CompletedTask;
                });
            services.AddSingleton<IDelegationRepository, ForbiddenGrantRepository>();
            services.AddSingleton(new TrustedBusinessCatalog([new("Central", new Uri("https://central.test/apps/central/"), Json("{\"openapi\":\"3.0.1\",\"paths\":{}}"), []), new("Sample", new Uri("https://sample.test/apps/sample/"), Json("""
                {
                  "openapi": "3.0.1",
                  "paths": {
                    "/yapi/Sample/Execute": {
                      "post": {
                        "operationId": "Sample.Execute",
                        "description": "Public synthetic command",
                        "security": [
                          {
                            "Bearer": []
                          }
                        ],
                        "requestBody": {
                          "content": {
                            "application/json": {
                              "schema": {
                                "type": "object",
                                "properties": {
                                  "quantity": {
                                    "type": "integer",
                                    "minimum": 1
                                  }
                                },
                                "required": [
                                  "quantity"
                                ]
                              }
                            }
                          }
                        },
                        "responses": {
                          "200": {
                            "content": {
                              "application/json": {
                                "schema": {
                                  "type": "object",
                                  "properties": {
                                    "ok": {
                                      "type": "boolean"
                                    }
                                  },
                                  "required": [
                                    "ok"
                                  ]
                                }
                              }
                            }
                          }
                        }
                      }
                    },
                    "/yapi/Sample/Hidden": {
                      "post": {
                        "operationId": "Sample.Hidden",
                        "x-yeshua-agent-excluded": true,
                        "description": "Private metadata",
                        "security": [
                          {
                            "Bearer": []
                          }
                        ],
                        "requestBody": {
                          "content": {
                            "application/json": {
                              "schema": {
                                "type": "object",
                                "properties": {
                                  "quantity": {
                                    "type": "integer",
                                    "minimum": 1
                                  }
                                },
                                "required": [
                                  "quantity"
                                ]
                              }
                            }
                          }
                        },
                        "responses": {
                          "200": {
                            "content": {
                              "application/json": {
                                "schema": {
                                  "type": "object",
                                  "properties": {
                                    "ok": {
                                      "type": "boolean"
                                    }
                                  },
                                  "required": [
                                    "ok"
                                  ]
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
                """), [new("Sample.Execute", "existing-policy", "application:Sample", PublicMetadata: true),
                    new("Sample.Hidden", "existing-policy", "application:Sample")]) ]));
            services.AddHttpClient<CentralBusinessApiClient>()
                .ConfigurePrimaryHttpMessageHandler(sp => new BusinessApiBackend(options, sp.GetRequiredService<TrustedBusinessCatalog>(), Destination, token => ForwardedBearers.Enqueue(token)));
        }
        public string Token(string scenario = "valid")
        {
            var expiration = DateTimeOffset.UtcNow.AddMinutes(4);
            var credentials = new AgentApplicationCredentials(options, new JwtSettings { SecretKey = Root }, TimeProvider.System);
            var envelope = credentials.Protect("17", 7, "fixture", "grant-1",
                "synthetic-central-session", expiration);
            var claims = new List<Claim> { new("sub", scenario == "owner" ? "18" : "17"), new("tenantId", scenario == "tenant" ? "8" : "7"),
                new("client_id", scenario == "client" ? "other" : "fixture"), new("delegation_id", scenario == "grant" ? "other" : "grant-1"),
                new("token_kind", scenario == "legacy" ? "legacy" : "delegated"), new("delegation_kind", "external_agent"),
                new("scope", scenario == "scope" ? "business:discover" : scenario == "admin" ? "business:discover datacenter:admin" : "business:discover application:Sample"),
                new("userCatalogs", scenario == "catalog" ? "Other" : "Sample"),
                new(AgentApplicationCredentials.ClaimType, scenario == "corrupt-jwe" ? "invalid" : envelope.ProtectedValue) };
            if (scenario == "admin")
            {
                claims.Add(new("owner_sub", "17"));
                claims.Add(new(DatacenterDelegation.PermissionClaim, "datacenter.administrar"));
            }
            using var other = RSA.Create(2048);
            return new JwtSecurityTokenHandler().CreateEncodedJwt(new SecurityTokenDescriptor
            {
                Issuer = scenario == "issuer" ? "https://other.test/" : options.Issuer,
                Audience = scenario == "audience" ? "https://central.test/business/mcp" : options.Resource, Subject = new ClaimsIdentity(claims),
                NotBefore = DateTime.UtcNow.AddMinutes(-10), Expires = scenario == "expired" ? DateTime.UtcNow.AddMinutes(-1) : expiration.UtcDateTime,
                SigningCredentials = new(scenario == "signature" ? new RsaSecurityKey(other) : options.SigningKey(), SecurityAlgorithms.RsaSha256),
                TokenType = scenario == "type" ? "JWT" : "at+jwt"
            });
        }
        public static Dictionary<string, object?> Arguments() => new() { ["application"] = "Sample", ["operation"] = "Sample.Execute", ["parameters"] = new { quantity = 1 } };

        public string ConventionalToken(string defect = "")
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, defect == "subject" ? "0" : "17"),
                new("tenantId", defect == "tenant" ? "0" : "7"), new(ClaimTypes.Role, "Admin"),
                new("tokenOrigin", defect == "origin" ? "Application" : "Central"),
                new("application", defect == "application" ? "Sample" : "Central")
            };
            if (defect != "permission") claims.Add(new(DatacenterDelegation.PermissionClaim, "datacenter.administrar"));
            return new JwtSecurityTokenHandler().CreateEncodedJwt(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims), NotBefore = DateTime.UtcNow.AddMinutes(-10),
                Expires = DateTime.UtcNow.AddMinutes(defect == "expired" ? -1 : 5),
                SigningCredentials = new(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(defect == "signature" ? Root + "wrong" : Root)), SecurityAlgorithms.HmacSha256)
            });
        }

        public string AdministrativeToken(string defect = "")
        {
            var claims = new List<Claim>
            {
                new("sub", "17"), new("owner_sub", defect == "owner" ? "18" : "17"), new("tenantId", "7"), new("client_id", "fixture"), new("delegation_id", "admin-grant"),
                new("token_kind", defect == "kind" ? "legacy" : "delegated"), new("delegation_kind", "external_agent"),
                new("scope", defect == "scope" ? "business:discover" : "business:discover " + DatacenterDelegation.Scope),
                new("role", "Admin") // A tenant administrator alone never suffices.
            };
            if (defect != "permission") claims.Add(new(DatacenterDelegation.PermissionClaim, "datacenter.administrar"));
            using var other = RSA.Create(2048);
            return new JwtSecurityTokenHandler().CreateEncodedJwt(new SecurityTokenDescriptor
            {
                Issuer = defect == "issuer" ? "https://other.test/" : options.Issuer,
                Audience = defect == "audience" ? "https://other.test/mcp" : options.Resource,
                Subject = new ClaimsIdentity(claims), NotBefore = DateTime.UtcNow.AddMinutes(-10),
                Expires = DateTime.UtcNow.AddMinutes(defect == "expired" ? -1 : 4),
                SigningCredentials = new(defect == "signature" ? new RsaSecurityKey(other) : options.SigningKey(), SecurityAlgorithms.RsaSha256),
                TokenType = defect == "type" ? "JWT" : "at+jwt"
            });
        }
    }
    private sealed class ForbiddenGrantRepository : IDelegationRepository
    {
        public Task<Delegation?> FindAsync(string id, CancellationToken cancellationToken) =>
            throw new AssertFailedException("Authorization repository I/O is forbidden after issuance.");
    }
    // Normal API boundary fixture: authentication is performed here, never by MCP.
    private sealed class BusinessApiBackend : HttpMessageHandler
    {
        private readonly AgentOAuthOptions options;
        private readonly Action<string> onBearer;
        private readonly BusinessMcpReceiver receiver;
        private readonly MemoryCache cache = new(new MemoryCacheOptions());
        public BusinessApiBackend(AgentOAuthOptions options, TrustedBusinessCatalog catalog, BusinessDestination destination, Action<string> onBearer)
        {
            this.options = options; this.onBearer = onBearer;
            var codec = new AgentApplicationCredentials(options, new JwtSettings { SecretKey = BusinessFixture.Root }, TimeProvider.System);
            var sender = new AgentApplicationSender(new HttpClient(destination), codec, catalog, cache);
            receiver = new(catalog, new DelegatedAccess(null, TimeProvider.System, new(true)), sender,
                new AgentBusinessAudit(NullLogger<AgentBusinessAudit>.Instance));
        }
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Assert.AreEqual("https://central.test/apps/central/yapi/agents/execute", request.RequestUri!.AbsoluteUri);
            onBearer(request.Headers.Authorization?.Parameter ?? "");
            try
            {
                var principal = new JwtSecurityTokenHandler { MapInboundClaims = false }.ValidateToken(request.Headers.Authorization?.Parameter,
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true, ValidIssuer = options.Issuer, ValidateAudience = true, ValidAudience = options.Resource,
                        ValidateLifetime = true, ClockSkew = TimeSpan.Zero, IssuerSigningKey = options.SigningKey(), ValidTypes = ["at+jwt"]
                    }, out _);
                var command = await request.Content!.ReadFromJsonAsync<ExecuteBusinessOperation>(cancellationToken: ct);
                var result = await receiver.ExecuteAsync(principal, command!, ct);
                return new(HttpStatusCode.OK) { Content = JsonContent.Create(result) };
            }
            catch (Exception error) when (error is BusinessAccessException or SecurityTokenException or ArgumentException)
            {
                var response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
                response.Headers.TryAddWithoutValidation("WWW-Authenticate", "Bearer resource_metadata=\"" + AgentResourceAuthentication.MetadataUri(options) + "\", scope=\"business:discover\"");
                return response;
            }
        }
        protected override void Dispose(bool disposing) { if (disposing) cache.Dispose(); base.Dispose(disposing); }
    }
    private sealed class BusinessDestination : HttpMessageHandler
    {
        public int Calls;
        public HttpStatusCode Status = HttpStatusCode.OK;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Method == HttpMethod.Get)
            {
                Assert.AreEqual("https://sample.test/apps/sample/yapi/getMenu", request.RequestUri!.AbsoluteUri);
                Assert.AreEqual("synthetic-central-session", request.Headers.Authorization!.Parameter);
                var session = new HttpResponseMessage(HttpStatusCode.OK);
                session.Headers.Add("X-Yeshua-Application-Token", "prepared-only-for-tenant-7");
                return Task.FromResult(session);
            }
            Assert.AreEqual("https://sample.test/apps/sample/yapi/Sample/Execute", request.RequestUri!.AbsoluteUri);
            Assert.AreEqual("prepared-only-for-tenant-7", request.Headers.Authorization!.Parameter);
            Calls++;
            return Task.FromResult(new HttpResponseMessage(Status) { Content = new StringContent("{\"ok\":true}", Encoding.UTF8, "application/json") });
        }
        protected override void Dispose(bool disposing) { }
    }
}
