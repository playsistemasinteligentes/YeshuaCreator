using Central.BusinessMcp;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp;

public sealed class CentralBusinessApiClient(HttpClient client, TrustedBusinessCatalog catalog, IHttpContextAccessor contexts)
{
    private readonly Uri endpoint = new(catalog.ApplicationBaseAddress("Central"), "yapi/agents/execute");
    public async Task<McpToolResult> ExecuteAsync(JsonElement arguments, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
        { Content = JsonContent.Create(arguments) };
        request.Headers.TryAddWithoutValidation("Authorization", contexts.HttpContext!.Request.Headers.Authorization.ToArray());
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        if (response.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
        {
            var challenges = new JsonArray();
            foreach (var challenge in response.Headers.WwwAuthenticate) challenges.Add(challenge.ToString());
            return new([McpContentItem.TextItem("A API da Central exige login.")], IsError: true,
                Meta: challenges.Count == 0 ? null : new JsonObject { ["mcp/www_authenticate"] = challenges });
        }
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Central.BusinessMcp.BusinessResult>(cancellationToken: ct)
            ?? throw new HttpRequestException("Empty Central response.");
        return new([McpContentItem.TextItem(JsonSerializer.Serialize(result, new JsonSerializerOptions(JsonSerializerDefaults.Web)))],
            result, result.Outcome is not ("completed" or "accepted"));
    }
}
