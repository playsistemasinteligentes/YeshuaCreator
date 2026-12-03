using System.Text.Json;
using System.Text.Json.Nodes;
using Central.AgentOAuth;
using Central.BusinessMcp;
using Json.Schema;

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
        "applications" => "Descobre aplicativos com operacoes publicadas nas APIs, sem dados de contas.",
        "operations" => "Descobre todas as operacoes da API, exceto exclusoes explicitas. Use query para buscar, operation para um contrato exato e next.arguments para continuar a paginacao.",
        _ => "Executa uma operacao da API com a sessao da Central, respeitando o metodo e o schema retornados pelo catalogo. Nunca envie credenciais nos argumentos. accepted indica somente aceite; nao repita automaticamente apos timeout."
    };
    private static readonly IReadOnlyDictionary<string, JsonElement> Schemas = new Dictionary<string, JsonElement>
    {
        ["applications"] = Schema("""{"type":"object","properties":{},"additionalProperties":false}"""),
        ["operations"] = Schema("""{"type":"object","properties":{"application":{"type":"string","minLength":1,"maxLength":100},"query":{"type":["string","null"],"maxLength":200},"operation":{"type":["string","null"],"maxLength":300},"offset":{"type":"integer","minimum":0},"limit":{"type":"integer","minimum":1,"maximum":50}},"required":["application"],"additionalProperties":false}"""),
        ["execute"] = Schema("""{"type":"object","properties":{"application":{"type":"string","minLength":1,"maxLength":100},"operation":{"type":"string","minLength":1,"maxLength":300},"parameters":{"type":"object"}},"required":["application","operation","parameters"],"additionalProperties":false}""")
    };
    private static readonly IReadOnlyDictionary<string, JsonSchema> Validators = Schemas.ToDictionary(p => p.Key, p => JsonSchema.FromText(p.Value.GetRawText()));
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
            // The first login must not demand access to every published app.
            : JsonSerializer.SerializeToNode(new[] { new { type = "oauth2", scopes = new[] { "business:discover" } } })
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
        if (action == "operations") return Result(catalog.OperationsPage(arguments));
        var client = services.GetService<CentralBusinessApiClient>();
        return client is null ? McpToolResult.Error("business_execution_unavailable")
            : await client.ExecuteAsync(arguments, ct);
    }
    private static McpToolResult Result(object value, bool error = false) => new(
        [McpContentItem.TextItem(JsonSerializer.Serialize(value, JsonOptions))], value, error);
}
