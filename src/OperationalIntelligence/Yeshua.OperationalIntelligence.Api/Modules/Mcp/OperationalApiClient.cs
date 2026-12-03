using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp;

// MCP transport only: opaque bearer and arguments go to the normal API.
// It neither authenticates the bearer nor inspects roles, scopes or permissions.
public sealed class OperationalApiClient(HttpClient client, IHttpContextAccessor contexts)
{
    public async Task<McpToolResult> CallAsync(string name, JsonElement arguments, CancellationToken ct)
    {
        var context = contexts.HttpContext ?? throw new InvalidOperationException("HTTP context required.");
        var port = context.Connection.LocalPort;
        using var request = new HttpRequestMessage(HttpMethod.Post,
            new Uri($"http://127.0.0.1:{port}/api/operations/{Uri.EscapeDataString(name)}"))
        { Content = JsonContent.Create(arguments) };
        request.Headers.TryAddWithoutValidation("Authorization", context.Request.Headers.Authorization.ToArray());
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        if (response.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
        {
            var challenges = new JsonArray();
            foreach (var challenge in response.Headers.WwwAuthenticate) challenges.Add(challenge.ToString());
            return new([McpContentItem.TextItem("A API exige autorizacao para esta operacao.")], IsError: true,
                Meta: challenges.Count == 0 ? null : new JsonObject { ["mcp/www_authenticate"] = challenges });
        }
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<McpToolResult>(cancellationToken: ct)
            ?? throw new HttpRequestException("Empty API response.");
    }
}
