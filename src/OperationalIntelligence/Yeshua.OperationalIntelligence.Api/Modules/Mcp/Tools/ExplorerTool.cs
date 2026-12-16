using System.Text.Json;
using Yeshua.OperationalIntelligence.Api.Application;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp.Tools;

public sealed class ExplorerTool(ExplorerDocument document) : IMcpTool
{
    public string Name => "yeshua_explorer";
    public bool IsPublic => true;
    public string Description => "MCP Read: start here to learn Yeshua, discover applications and operations, connect a Central account, read contracts, verify results, navigate versioned sources and prepare support requests. Returns the general guide without querying application data or source code.";
    public object InputSchema => McpToolSchemas.Empty();

    public Task<McpToolResult> CallAsync(JsonElement arguments, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (arguments.ValueKind != JsonValueKind.Object || arguments.EnumerateObject().Any())
            return Task.FromResult(McpToolResult.Error("Explorer não recebe parâmetros nesta versão. Leia o guia para escolher a consulta seguinte."));
        return Task.FromResult(McpToolResult.Ok("Guia de exploracao em structuredContent.guide; siga as ferramentas anunciadas nesta conexao.", new { guide = document.Text }));
    }
}
