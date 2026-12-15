using System.Text.Json.Serialization;
using System.Text.Json;

namespace Yeshua.OperationalIntelligence.Api.Contracts;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SourceExplorationRequest
{
    // Setters preserve omitted-property defaults in .NET 8's source-generated JSON reader.
    public string Kind { get; set; } = "applications";
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Application { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Version { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? BuildId { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CommitSha { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SymbolKey { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Query { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? File { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Line { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EndLine { get; set; }
    public int MaxDepth { get; set; }
    public string Direction { get; set; } = "both";
    public int MaxResults { get; set; } = 10;
    public int Offset { get; set; }
    public bool IncludeContent { get; set; }
    public int MaxFiles { get; set; } = 3;
    public int MaxLines { get; set; } = 100;
    public int MaxContentChars { get; set; } = 12000;
}

public sealed record SourceSnippet(string File, int StartLine, int EndLine, int TotalLines,
    string Content, bool Complete);

public sealed record SourceSearchNext(string Reason, SourceExplorationRequest Arguments)
{
    public string Url { get; init; } = string.Empty;
}

// Same evidence envelope for HTTP GET/POST and MCP. Existing symbol result fields remain at the root.
public sealed record SourceExplorationResponse(string Kind, BuildSummary? Build,
    IReadOnlyList<ApplicationSummary> Applications, IReadOnlyList<BuildSummary> Builds,
    IReadOnlyList<SymbolMatch> Matches, IReadOnlyList<ReferenceEvidence> References,
    IReadOnlyList<FunctionChain> Chains, IReadOnlyList<SourceFileCandidate> SourceFiles,
    IReadOnlyList<SourceSnippet> Snippets, IReadOnlyList<SourceSearchNext> Next,
    IReadOnlyList<string> Warnings)
{
    public IReadOnlyList<Central.BusinessMcp.BusinessDocumentationReference> Documentation { get; init; } = [];
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(SourceExplorationRequest))]
[JsonSerializable(typeof(SourceExplorationResponse))]
internal partial class SourceExplorationJson : JsonSerializerContext;
