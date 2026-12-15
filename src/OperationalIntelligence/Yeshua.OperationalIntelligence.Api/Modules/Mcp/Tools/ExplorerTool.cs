using System.Text.Json;
using Yeshua.OperationalIntelligence.Api.Application;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp.Tools;

public sealed class ExplorerTool(ExplorerDocument document) : IMcpTool
{
    public string Name => "yeshua_explorer";
    public bool IsPublic => true;
    public string Description => "Start here to help a user with Yeshua applications: discover operations, complete official login, fill contracts, execute and verify tasks, navigate matching source code or prepare a support ticket. Returns the general guide; application rules come from their operation sheets. Does not query application data or source code.";
    public object InputSchema => McpToolSchemas.Empty();

    public Task<McpToolResult> CallAsync(JsonElement arguments, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (arguments.ValueKind != JsonValueKind.Object || arguments.EnumerateObject().Any())
            return Task.FromResult(McpToolResult.Error("Explorer não recebe parâmetros nesta versão. Leia o guia para escolher a consulta seguinte."));
        return Task.FromResult(McpToolResult.Ok("Guia de exploracao em structuredContent.guide; siga as ferramentas anunciadas nesta conexao.", new { guide = document.Text }));
    }
}
