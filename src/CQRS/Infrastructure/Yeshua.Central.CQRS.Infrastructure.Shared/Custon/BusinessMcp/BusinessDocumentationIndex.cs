using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Central.BusinessMcp;

// A projection of the SAME build catalog, not another database, source index or authoring model.
public sealed class BusinessDocumentationIndex
{
    private sealed record Element(string Application, string? CommitSha, JsonElement Document);
    private readonly FrozenDictionary<(string Application, string Id), Element> elements;
    private readonly FrozenDictionary<(string Application, string Symbol), string[]> bySymbol;
    private readonly FrozenDictionary<string, string?> commits;
    private readonly FrozenDictionary<(string Application, string File), (string Id, int Line)[]> byDeclaration;

    internal BusinessDocumentationIndex(IEnumerable<TrustedBusinessCatalog.Source> sources)
    {
        var all = new Dictionary<(string, string), Element>();
        var symbols = new Dictionary<(string, string), HashSet<string>>();
        var locations = new Dictionary<(string, string), List<(string, int)>>();
        foreach (var source in sources)
        {
            if (!source.OpenApi.TryGetProperty("x-yeshua-elements", out var nodes)) continue;
            string? commit = null;
            if (source.OpenApi.TryGetProperty("x-yeshua-source", out var version)
                && version.TryGetProperty("commitSha", out var sha) && sha.ValueKind == JsonValueKind.String
                && Regex.IsMatch(sha.GetString()!, "\\A(?:[a-fA-F0-9]{40}|[a-fA-F0-9]{64})\\z")) commit = sha.GetString()!.ToLowerInvariant();
            foreach (var node in nodes.EnumerateObject())
            {
                var target = node.Value.GetProperty("element");
                if (target.GetProperty("id").GetString() != node.Name || target.GetProperty("application").GetString() != source.Application
                    || !node.Name.StartsWith(source.Application + "/", StringComparison.Ordinal)
                    || target.GetProperty("kind").GetString() is not ("application" or "entity" or "field" or "operation" or "parameter")
                    || (target.TryGetProperty("hidden", out var hidden) && hidden.GetBoolean())) throw new ArgumentException("Invalid public documentary element.");
                all.Add((source.Application, node.Name), new(source.Application, commit, node.Value.Clone()));
                if (node.Value.TryGetProperty("declaration", out var declaration))
                {
                    var file = declaration.GetProperty("file").GetString()!;
                    var line = declaration.GetProperty("line").GetInt32();
                    if (file.StartsWith('/') || file.Contains('\\') || file.Contains(':') || file.Split('/').Any(part => part is "." or "..") || line < 1)
                        throw new ArgumentException("Invalid relative DSL declaration.");
                    if (!locations.TryGetValue((source.Application, file), out var positions)) locations[(source.Application, file)] = positions = [];
                    positions.Add((node.Name, line));
                }
                if (node.Value.TryGetProperty("sourceSymbols", out var references))
                foreach (var symbol in references.EnumerateArray())
                {
                    var key = (source.Application, symbol.GetProperty("symbolKey").GetString()!);
                    if (!symbols.TryGetValue(key, out var ids)) symbols[key] = ids = new(StringComparer.Ordinal);
                    ids.Add(node.Name);
                }
                if (node.Value.TryGetProperty("documentationSource", out var author))
                {
                    var key = (source.Application, author.GetProperty("symbolKey").GetString()!);
                    if (!symbols.TryGetValue(key, out var ids)) symbols[key] = ids = new(StringComparer.Ordinal);
                    ids.Add(node.Name);
                }
            }
        }
        foreach (var (key, entry) in all)
        {
            if (!entry.Document.TryGetProperty("relations", out var relations)) continue;
            foreach (var relation in relations.EnumerateArray())
                if (!all.ContainsKey((key.Item1, relation.GetProperty("target").GetString()!))) throw new ArgumentException("Dangling documentary relation.");
        }
        // Prepare the SAME documents once. Both operation discovery and element
        // navigation expose ready source arguments, without a SQL lookup.
        foreach (var key in all.Keys.ToArray())
            all[key] = all[key] with { Document = Prepare(all[key]) };
        elements = all.ToFrozenDictionary();
        bySymbol = symbols.ToFrozenDictionary(p => p.Key, p => p.Value.OrderBy(id => id, StringComparer.Ordinal).ToArray());
        commits = all.Values.GroupBy(e => e.Application).ToFrozenDictionary(g => g.Key, g => g.First().CommitSha, StringComparer.Ordinal);
        byDeclaration = locations.ToFrozenDictionary(p => p.Key, p => p.Value.OrderBy(location => location.Item2).ThenBy(location => location.Item1, StringComparer.Ordinal).ToArray());
    }

    public bool MatchesCommit(string application, string? commit) => commit is not null
        && commits.TryGetValue(application, out var expected) && expected is not null && expected.Equals(commit, StringComparison.OrdinalIgnoreCase);

    public JsonElement? ApplicationDocument(string application) => elements.TryGetValue((application, application + "/application"), out var entry)
        ? entry.Document : null;

    public BusinessOperation DescribeOperation(BusinessOperation operation)
    {
        if (operation.Documentation is not { } document || !document.TryGetProperty("element", out var target)
            || !target.TryGetProperty("id", out var id) || !elements.TryGetValue((operation.Application, id.GetString()!), out var entry))
            return operation;
        return operation with { Documentation = entry.Document };
    }

    public IReadOnlyList<BusinessDocumentationReference> ForSourceRange(string application, string? commit, string file, int start, int end)
    {
        if (!MatchesCommit(application, commit)) return [];
        return (byDeclaration.GetValueOrDefault((application, file.Replace('\\', '/'))) ?? [])
            .Where(location => location.Line >= start && location.Line <= end).OrderBy(location => location.Id, StringComparer.Ordinal).Select(location =>
            {
                var target = elements[(application, location.Id)].Document.GetProperty("element");
                return new BusinessDocumentationReference(location.Id, target.GetProperty("kind").GetString()!, target.GetProperty("name").GetString()!, commit!,
                    JsonSerializer.SerializeToElement(new { tool = "yeshua_business_operations", arguments = new { application, element = location.Id } }));
            }).ToArray();
    }

    public IReadOnlyList<BusinessDocumentationReference> ForSymbols(string application, string? commit, IEnumerable<string> symbols)
    {
        if (!MatchesCommit(application, commit)) return [];
        return symbols.Distinct(StringComparer.Ordinal).SelectMany(symbol => bySymbol.GetValueOrDefault((application, symbol)) ?? [])
            .Distinct(StringComparer.Ordinal).OrderBy(id => id, StringComparer.Ordinal).Select(id =>
            {
                var target = elements[(application, id)].Document.GetProperty("element");
                return new BusinessDocumentationReference(id, target.GetProperty("kind").GetString()!, target.GetProperty("name").GetString()!, commit!,
                    JsonSerializer.SerializeToElement(new { tool = "yeshua_business_operations", arguments = new { application, element = id } }));
            }).ToArray();
    }

    internal object Page(JsonElement arguments, IReadOnlyList<BusinessOperation> operations)
    {
        var application = arguments.GetProperty("application").GetString()!;
        var id = arguments.GetProperty("element").GetString()!;
        if (arguments.TryGetProperty("operation", out _) || arguments.TryGetProperty("query", out _)) throw new ArgumentException("Use element alone for exact documentation navigation.");
        var offset = arguments.TryGetProperty("offset", out var start) ? start.GetInt32() : 0;
        var limit = arguments.TryGetProperty("limit", out var count) ? count.GetInt32() : 10;
        if (offset < 0 || limit is < 1 or > 50) throw new ArgumentException("Invalid documentation page.");
        if (!elements.TryGetValue((application, id), out var entry)) throw new ArgumentException("Unknown documentary element for this application.");
        var node = JsonNode.Parse(entry.Document.GetRawText())!.AsObject();
        var relations = (node["relations"] as JsonArray ?? new()).Where(r => elements.ContainsKey((application, r!["target"]!.GetValue<string>()))).ToArray();
        node["relations"] = new JsonArray(relations.Skip(offset).Take(limit).Select(relation =>
        {
            var copy = relation!.DeepClone().AsObject();
            copy["navigation"] = JsonSerializer.SerializeToNode(new { tool = "yeshua_business_operations", arguments = new { application, element = copy["target"]!.GetValue<string>() } });
            return (JsonNode)copy;
        }).ToArray());
        var ownOperation = node["operationId"]?.GetValue<string>();
        object? next = offset + limit < relations.Length ? new { tool = "yeshua_business_operations", arguments = new { application, element = id, offset = offset + limit, limit } } : null;
        return new { operations = operations.Where(o => o.Id == ownOperation).Select(DescribeOperation).ToArray(), element = node, paginationTarget = "relations", total = relations.Length, offset, limit, next };
    }

    private static JsonElement Prepare(Element entry)
    {
        var application = entry.Application;
        var node = JsonNode.Parse(entry.Document.GetRawText())!.AsObject();
        if (node["relations"] is JsonArray relations)
            foreach (var relation in relations)
                relation!["navigation"] = JsonSerializer.SerializeToNode(new { tool = "yeshua_business_operations", arguments = new { application, element = relation["target"]!.GetValue<string>() } });
        node["sourceCommitSha"] = entry.CommitSha;
        node["sourceStatus"] = entry.CommitSha is null ? "version-unspecified" : "requires-matching-indexed-commit";
        if (node["declaration"] is JsonObject declaration && entry.CommitSha is not null)
            declaration["navigation"] = JsonSerializer.SerializeToNode(new { tool = "yeshua_source_search", arguments = new
            {
                application, commitSha = entry.CommitSha, kind = "file", file = declaration["file"]!.GetValue<string>(), line = Math.Max(1, declaration["line"]!.GetValue<int>() - 3), includeContent = true
            } });
        if (node["sourceSymbols"] is JsonArray sourceSymbols && entry.CommitSha is not null)
        foreach (var symbol in sourceSymbols)
            symbol!["navigation"] = JsonSerializer.SerializeToNode(new { tool = "yeshua_source_search", arguments = new
            {
                application, commitSha = entry.CommitSha, kind = symbol["kind"]!.GetValue<string>(), symbolKey = symbol["symbolKey"]!.GetValue<string>(), includeContent = true
            } });
        if (node["documentationSource"] is JsonObject author && entry.CommitSha is not null)
            author["navigation"] = JsonSerializer.SerializeToNode(new { tool = "yeshua_source_search", arguments = new
            {
                application, commitSha = entry.CommitSha, kind = "function", symbolKey = author["symbolKey"]!.GetValue<string>(), includeContent = true
            } });
        return JsonSerializer.SerializeToElement(node);
    }
}

public sealed record BusinessDocumentationReference(string ElementId, string Kind, string Name, string CommitSha, JsonElement Navigation);
