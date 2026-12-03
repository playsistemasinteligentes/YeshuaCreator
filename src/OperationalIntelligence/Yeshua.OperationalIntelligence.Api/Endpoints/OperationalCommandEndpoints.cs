using System.Text.Json;
using Yeshua.OperationalIntelligence.Api.Modules.Mcp;

namespace Yeshua.OperationalIntelligence.Api.Endpoints;

// Single API execution path, shared by HTTP clients and the MCP transport.
public sealed class OperationalCommandReceiver(IEnumerable<IMcpTool> operations)
{
    private readonly Dictionary<string, IMcpTool> operations = operations.ToDictionary(
        operation => operation.Name.Replace('.', '_'), StringComparer.OrdinalIgnoreCase);
    public IMcpTool? Find(string name) => operations.GetValueOrDefault(name.Replace('.', '_'));
    public Task<McpToolResult> ExecuteAsync(IMcpTool operation, JsonElement arguments, CancellationToken ct) =>
        operation.CallAsync(arguments, ct);
}
public static class OperationalCommandEndpoints
{
    public static void MapOperationalCommands(this WebApplication app) =>
        app.MapPost("/api/operations/{name}", async (string name, JsonElement arguments,
            HttpContext http, OperationalCommandReceiver receiver, DatacenterAccessPolicy access, CancellationToken ct) =>
        {
            http.Response.Headers.CacheControl = "no-store";
            var operation = receiver.Find(name);
            if (operation is null) return Results.NotFound();
            if (!operation.IsPublic && await access.AuthorizeAdministrationAsync() is { } denied)
            {
                if (denied.Challenge is not null) http.Response.Headers.WWWAuthenticate = denied.Challenge;
                return Results.Json(new { error = "datacenter_authorization_required" }, statusCode: denied.Status);
            }
            try { return Results.Json(await receiver.ExecuteAsync(operation, arguments, ct)); }
            catch (ArgumentException error) { return Results.Json(McpToolResult.Error(error.Message)); }
            catch (KeyNotFoundException error) { return Results.Json(McpToolResult.Error(error.Message)); }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch { return Results.Json(McpToolResult.Error("Nao foi possivel concluir a operacao.")); }
        }).AllowAnonymous();
}
