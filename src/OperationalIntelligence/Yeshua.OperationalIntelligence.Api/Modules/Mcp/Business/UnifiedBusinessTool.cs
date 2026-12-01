using System.Text.Json;
using System.Text.Json.Nodes;
using Central.AgentOAuth;
using Central.BusinessMcp;
using Json.Schema;
using Microsoft.AspNetCore.Authentication;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp;

// Adapter into the existing receiver, not a second business executor or proxy.
public sealed class UnifiedBusinessTool(string action, IServiceProvider services) : IMcpTool
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    public string Name => "yeshua_business_" + action;
    public bool IsPublic => true;
    public bool IsReadOnly => action != "execute";
    public bool IsIdempotent => IsReadOnly;
    public string Description => action switch
    {
        "applications" => "Descobre aplicativos com metadados explicitamente publicos, sem dados de contas.",
        "operations" => "Descobre metodos e contratos OpenAPI explicitamente publicos de um aplicativo.",
        _ => "Executa Command de negocio com OAuth da Central. Nunca envie credenciais nos argumentos. accepted indica somente aceite; nao repita automaticamente apos timeout."
    };
    private static readonly IReadOnlyDictionary<string, JsonElement> Schemas = new Dictionary<string, JsonElement>
    {
        ["applications"] = Schema("""{"type":"object","properties":{},"additionalProperties":false}"""),
        ["operations"] = Schema("""{"type":"object","properties":{"application":{"type":"string","minLength":1,"maxLength":100}},"required":["application"],"additionalProperties":false}"""),
        ["execute"] = Schema("""{"type":"object","properties":{"application":{"type":"string","minLength":1,"maxLength":100},"operation":{"type":"string","minLength":1,"maxLength":300},"parameters":{"type":"object"}},"required":["application","operation","parameters"],"additionalProperties":false}""")
    };
    private static readonly IReadOnlyDictionary<string, JsonSchema> Validators = Schemas.ToDictionary(p => p.Key, p => JsonSchema.FromText(p.Value.GetRawText()));
    private static readonly HashSet<string> ReservedArguments = new(StringComparer.OrdinalIgnoreCase)
    {
        "authorization", "credentials", "password", "secret", "secretKey", "token", "jwt", "bearer", "apiKey", "api_key",
        "accessToken", "refreshToken", "access_token", "refresh_token", "client_secret", "tenantId", "userId", "clientId", "delegationId"
    };
    public object InputSchema => Schemas[action];
    private static JsonElement Schema(string value)
    {
        using var document = JsonDocument.Parse(value);
        return document.RootElement.Clone();
    }
    public JsonObject Metadata => new()
    {
        ["securitySchemes"] = IsReadOnly
            ? JsonNode.Parse("""[{"type":"noauth"}]""")
            : JsonSerializer.SerializeToNode(new[] { new { type = "oauth2", scopes = new[] { "business:discover" }
                .Concat(services.GetRequiredService<TrustedBusinessCatalog>().PublicOperations()
                    .Select(o => AgentOAuthOptions.ApplicationScope(o.Application)).Distinct(StringComparer.Ordinal).Order()).ToArray() } })
    };

    public async Task<McpToolResult> CallAsync(JsonElement arguments, CancellationToken ct)
    {
        if (arguments.ValueKind != JsonValueKind.Object || arguments.GetRawText().Length > 131072
            || !Validators[action].Evaluate(JsonNode.Parse(arguments.GetRawText())).IsValid)
            return McpToolResult.Error("invalid_arguments");
        var catalog = services.GetRequiredService<TrustedBusinessCatalog>();
        if (action == "applications") return Result(new { applications = catalog.PublicOperations()
            .Select(o => o.Application).Distinct(StringComparer.Ordinal).Order().Select(id => new BusinessApplication(id)).ToArray() });
        var application = arguments.GetProperty("application").GetString()!;
        if (action == "operations") return Result(new { operations = catalog.PublicOperations(application) });
        if (ContainsCredentials(arguments.GetProperty("parameters"))) return McpToolResult.Error("credentials_in_arguments");
        var options = services.GetService<AgentOAuthOptions>();
        if (options is null) return McpToolResult.Error("business_execution_unavailable");
        var http = services.GetRequiredService<IHttpContextAccessor>().HttpContext;
        if (http is null) return Challenge(options, catalog, application);
        // Explicit scheme: a private tunnel, legacy JWT, HttpContext.User or Admin role
        // is never an OAuth delegation. Invalid bearer does not block anonymous tools.
        var authentication = await http.AuthenticateAsync(AgentOAuthOptions.ResourceScheme);
        if (!authentication.Succeeded || authentication.Principal is not { } principal
            || principal.FindFirst("delegation_kind")?.Value != "external_agent") return Challenge(options, catalog, application);
        var scopes = (principal.FindFirst("scope")?.Value ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (!scopes.Contains("business:discover", StringComparer.Ordinal)
            || !scopes.Contains(AgentOAuthOptions.ApplicationScope(application), StringComparer.Ordinal))
            return Challenge(options, catalog, application, "insufficient_scope");
        try
        {
            var receiver = services.GetRequiredService<BusinessMcpReceiver>();
            var result = await receiver.ExecuteAsync(principal, new(application,
                arguments.GetProperty("operation").GetString()!, arguments.GetProperty("parameters")), ct);
            return Result(result, result.Outcome is not ("completed" or "accepted"));
        }
        catch (BusinessAccessException) { return Challenge(options, catalog, application); }
    }
    private static McpToolResult Challenge(AgentOAuthOptions options, TrustedBusinessCatalog catalog,
        string application, string error = "invalid_token")
    {
        // Only reviewed public app IDs can be reflected into an OAuth challenge.
        var scope = "business:discover" + (catalog.PublicOperations(application).Count > 0
            ? " " + AgentOAuthOptions.ApplicationScope(application) : "");
        return new(
        [McpContentItem.TextItem("OAuth da Central necessario para executar este metodo.")],
        IsError: true, Meta: new JsonObject { ["mcp/www_authenticate"] = new JsonArray(
            $"Bearer resource_metadata=\"{AgentResourceAuthentication.MetadataUri(options)}\", error=\"{error}\", error_description=\"Central OAuth authorization required\", scope=\"{scope}\"") });
    }
    private static McpToolResult Result(object value, bool error = false) => new(
        [McpContentItem.TextItem(JsonSerializer.Serialize(value, JsonOptions))], value, error);
    private static bool ContainsCredentials(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.Object => value.EnumerateObject().Any(p => ReservedArguments.Contains(p.Name) || ContainsCredentials(p.Value)),
        JsonValueKind.Array => value.EnumerateArray().Any(ContainsCredentials),
        _ => false
    };
}
