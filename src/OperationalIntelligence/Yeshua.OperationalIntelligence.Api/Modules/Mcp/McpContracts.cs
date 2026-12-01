using System.Text.Json;
using System.Text.Json.Nodes;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp;

public sealed record McpContentItem(string Type, string Text)
{
    public static McpContentItem TextItem(string text) => new("text", text);
}

public sealed record McpToolResult(
    IReadOnlyList<McpContentItem> Content,
    object? StructuredContent = null,
    bool IsError = false,
    JsonObject? Meta = null)
{
    public static McpToolResult Ok(string text, object? structuredContent = null) =>
        new([McpContentItem.TextItem(text)], structuredContent);

    public static McpToolResult Error(string text, object? structuredContent = null) =>
        new([McpContentItem.TextItem(text)], structuredContent, true);
}

public sealed record RawTelemetryResult(
    string Source,
    string Query,
    DateTimeOffset? FromUtc,
    DateTimeOffset? ToUtc,
    int? HttpStatusCode,
    JsonElement? Data,
    IReadOnlyList<string> Warnings);

public interface IMcpTool
{
    string Name { get; }
    string Description { get; }
    object InputSchema { get; }
    bool IsPublic => false;
    bool IsReadOnly => true;
    bool IsOpenWorld => !IsReadOnly;
    bool IsIdempotent => true;
    JsonObject? Metadata => null;
    Task<McpToolResult> CallAsync(JsonElement arguments, CancellationToken cancellationToken);
}
