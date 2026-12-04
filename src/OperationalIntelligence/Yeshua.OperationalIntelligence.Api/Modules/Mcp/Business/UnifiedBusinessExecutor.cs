using Central.AgentOAuth;
using Central.BusinessMcp;
using Microsoft.AspNetCore.Authentication;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp;

// Run the shared executor here. Central remains the issuer, not a dispatch hop.
public sealed class UnifiedBusinessExecutor(BusinessMcpReceiver receiver,
    IHttpContextAccessor contexts, AgentOAuthOptions options)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    public async Task<McpToolResult> ExecuteAsync(JsonElement arguments, CancellationToken ct)
    {
        var http = contexts.HttpContext;
        var authentication = http is null ? null : await http.AuthenticateAsync(AgentOAuthOptions.ResourceScheme);
        if (authentication?.Succeeded != true || authentication.Principal is null) return Challenge();
        try
        {
            var command = new ExecuteBusinessOperation(arguments.GetProperty("application").GetString()!,
                arguments.GetProperty("operation").GetString()!, arguments.GetProperty("parameters"));
            var result = await receiver.ExecuteAsync(authentication.Principal, command, ct);
            return new([McpContentItem.TextItem(JsonSerializer.Serialize(result, JsonOptions))],
                result, result.Outcome is not ("completed" or "accepted"));
        }
        catch (BusinessAccessException) { return Challenge(); }
    }
    private McpToolResult Challenge() => new(
        [McpContentItem.TextItem("Entre com sua conta da Central para executar operacoes.")],
        IsError: true, Meta: new JsonObject
        {
            ["mcp/www_authenticate"] = new JsonArray(
                $"Bearer resource_metadata=\"{AgentResourceAuthentication.MetadataUri(options)}\", error=\"invalid_token\", scope=\"business:discover\"")
        });
}
