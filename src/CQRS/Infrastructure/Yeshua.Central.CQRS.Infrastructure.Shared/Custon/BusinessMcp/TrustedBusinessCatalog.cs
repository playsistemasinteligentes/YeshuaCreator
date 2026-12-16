using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Nodes;
using Json.Schema;
using System.Globalization;
using System.Text;

namespace Central.BusinessMcp;

// No fetching, code generation or client-supplied servers. Feed this adapter only
// versioned HTTP contracts produced by the approved application's Engine export.
public sealed class TrustedBusinessCatalog
{
    internal sealed record Entry(BusinessOperation Contract, Uri BaseAddress, string Grant, JsonSchema Validator,
        BusinessHttpOperation Http, string SearchText, FrozenSet<string> SearchPhrases);
    private readonly FrozenDictionary<(string, string), Entry> entries;
    private readonly FrozenDictionary<string, Uri> applicationAddresses;
    public BusinessDocumentationIndex Documentation { get; }

    public sealed record Source(string Application, Uri BaseAddress, JsonElement OpenApi,
        IReadOnlyList<BusinessExposure> Exposures);

    public TrustedBusinessCatalog(IEnumerable<Source> sources)
    {
        var registered = sources.ToArray();
        Documentation = new(registered);
        applicationAddresses = registered.ToFrozenDictionary(source => source.Application, source => source.BaseAddress, StringComparer.Ordinal);
        var result = new Dictionary<(string, string), Entry>();
        foreach (var source in registered)
        {
            if (string.IsNullOrWhiteSpace(source.Application) || !source.BaseAddress.IsAbsoluteUri
                || source.BaseAddress.Scheme != "https" || !ValidBasePath(source.BaseAddress)
                || source.BaseAddress.Query != "" || source.BaseAddress.Fragment != "" || source.BaseAddress.UserInfo != "")
                throw new ArgumentException("Invalid trusted application origin.");
            var doc = source.OpenApi;
            if (doc.GetProperty("openapi").GetString() is not ("3.0.1" or "3.0.2" or "3.0.3" or "3.1.0"))
                throw new ArgumentException("Only static OpenAPI 3.0/3.1 HTTP contracts are supported.");
            var overrides = source.Exposures.ToDictionary(e => e.OperationId, StringComparer.Ordinal);
            foreach (var path in doc.GetProperty("paths").EnumerateObject())
            foreach (var method in path.Value.EnumerateObject().Where(m => new[] { "get", "post", "put", "delete", "patch", "head", "options", "trace" }.Contains(m.Name)))
            {
                var operation = method.Value;
                if (Flag(operation, "x-yeshua-agent-excluded")) continue;
                if (!path.Name.StartsWith('/') || path.Name.StartsWith("//", StringComparison.Ordinal)
                    || path.Name.Contains('\\') || path.Name.Contains('%') || path.Name.Contains('?') || path.Name.Contains('#')
                    || path.Name.Split('/').Any(p => p is "." or ".."))
                    throw new ArgumentException("Invalid application operation path.");
                var id = operation.TryGetProperty("operationId", out var identity) ? identity.GetString() : null;
                if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Missing stable operation ID.");
                var exposure = overrides.GetValueOrDefault(id);
                var description = operation.TryGetProperty("description", out var d) ? d.GetString() : null;
                var http = new BusinessHttpOperation(doc, path.Value, operation, source.BaseAddress, path.Name, method.Name.ToUpperInvariant());
                var security = operation.TryGetProperty("security", out var ownSecurity) ? ownSecurity
                    : doc.TryGetProperty("security", out var globalSecurity) ? globalSecurity : default;
                var requiresAuthentication = security.ValueKind == JsonValueKind.Array && security.GetArrayLength() > 0
                    && security.EnumerateArray().All(requirement => requirement.EnumerateObject().Any());
                var contract = new BusinessOperation(source.Application, id, string.IsNullOrWhiteSpace(description) ? method.Name.ToUpperInvariant() + " " + path.Name : description,
                    http.Input, http.Output, method.Name.ToUpperInvariant(), path.Name, requiresAuthentication,
                    http.RequestTypes, http.ResponseTypes, http.Wrapped,
                    operation.TryGetProperty("x-yeshua-documentation", out var documentation) ? documentation.Clone() : null);
                result.Add((source.Application, id), new(contract, source.BaseAddress, exposure?.Grant ?? "application:" + source.Application,
                    JsonSchema.FromText(http.Input.GetRawText()), http,
                    Normalize(id + " " + contract.Description + " " + Text(contract.Documentation) + " " + Text(contract.InputSchema) + " " + Text(contract.OutputSchema)),
                    ReadSearchPhrases(contract.Documentation)));
            }
        }
        entries = result.ToFrozenDictionary();
    }
    // Trusted transport base only. OpenAPI paths already contain /yapi; preserve
    // a gateway prefix rather than resolving an absolute path against the origin.
    private static bool ValidBasePath(Uri address)
    {
        var path = address.AbsolutePath;
        if (!path.EndsWith('/') || address.OriginalString.Contains('\\')
            || address.OriginalString.Contains('%') || address.OriginalString.Split('/').Any(segment => segment is "." or "..")) return false;
        var segments = path.Split('/');
        return path == "/" || (segments.Length == 4 && segments[1] == "apps"
            && segments.Skip(2).SkipLast(1).All(segment => segment.Length > 0
            && segment is not ("." or "..") && segment != "yapi"
            && segment.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.')));
    }
    // API contracts only, excluding explicit markers. No account identity or credentials.
    public IReadOnlyList<BusinessOperation> PublicOperations(string? application = null) => entries.Values
        .Where(e => application is null || e.Contract.Application == application)
        .Select(e => e.Contract).OrderBy(c => c.Application).ThenBy(c => c.Id).ToArray();
    // A complete inventory does not require returning every schema in one tool result.
    public object OperationsPage(JsonElement arguments)
    {
        if (arguments.TryGetProperty("element", out _)) return Documentation.Page(arguments, PublicOperations(arguments.GetProperty("application").GetString()));
        var application = arguments.GetProperty("application").GetString()!;
        var query = arguments.TryGetProperty("query", out var q) ? q.GetString() : null;
        var operation = arguments.TryGetProperty("operation", out var exact) ? exact.GetString() : null;
        var offset = arguments.TryGetProperty("offset", out var start) ? start.GetInt32() : 0;
        var limit = arguments.TryGetProperty("limit", out var size) ? size.GetInt32() : 10;
        if (offset < 0 || limit is < 1 or > 50) throw new ArgumentException("Invalid catalog page.");
        var terms = SearchTerms(query ?? "");
        var phrase = string.Join(' ', terms);
        var matches = PublicOperations(application)
            .Where(o => operation is null || o.Id == operation)
            .Select(o =>
            {
                var entry = entries[(o.Application, o.Id)];
                return (Operation: o, DocumentedIntent: entry.SearchPhrases.Contains(phrase), entry.SearchText);
            })
            .Where(match => match.DocumentedIntent || terms.All(term => match.SearchText.Contains(term, StringComparison.Ordinal)))
            .OrderByDescending(match => match.DocumentedIntent)
            .Select(match => match.Operation).ToArray();
        var operations = matches.Skip(offset).Take(limit).Select(Documentation.DescribeOperation).ToArray();
        var continuation = new Dictionary<string, object?> { ["application"] = application,
            ["offset"] = offset + operations.Length, ["limit"] = limit };
        if (query is not null) continuation["query"] = query;
        if (operation is not null) continuation["operation"] = operation;
        object? next = offset + operations.Length < matches.Length ? new {
            tool = "yeshua_business_operations", arguments = continuation } : null;
        return new { operations, total = matches.Length, offset, limit, next };
    }

    private static string[] SearchTerms(string value) => Normalize(value).Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Where(term => term is not ("a" or "o" or "as" or "os" or "de" or "da" or "do" or "das" or "dos" or "e" or "para" or "um" or "uma" or "quero" or "como" or "faco" or "fazer" or "posso" or "preciso" or "eu" or "me" or "por" or "favor")).ToArray();

    private static FrozenSet<string> ReadSearchPhrases(JsonElement? documentation)
    {
        if (documentation is not JsonElement document || document.ValueKind != JsonValueKind.Object
            || !document.TryGetProperty("termDerivations", out var groups) || groups.ValueKind != JsonValueKind.Array)
            return FrozenSet<string>.Empty;

        var phrases = new HashSet<string>(StringComparer.Ordinal);
        foreach (var group in groups.EnumerateArray())
        {
            if (group.ValueKind != JsonValueKind.Object) continue;
            if (group.TryGetProperty("canonical", out var canonical)) Add(canonical);
            if (group.TryGetProperty("variants", out var variants) && variants.ValueKind == JsonValueKind.Array)
                foreach (var variant in variants.EnumerateArray()) Add(variant);
        }
        return phrases.ToFrozenSet(StringComparer.Ordinal);

        void Add(JsonElement value)
        {
            if (value.ValueKind != JsonValueKind.String) return;
            var terms = SearchTerms(value.GetString()!);
            if (terms.Length > 0) phrases.Add(string.Join(' ', terms));
        }
    }

    // Built once with the catalog. Queries only tokenize the user's text; no SQL, source reads or semantic service.
    private static string Normalize(string value)
    {
        var result = new StringBuilder();
        foreach (var character in value.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark) continue;
            result.Append(char.IsLetterOrDigit(character) ? char.ToLowerInvariant(character) : ' ');
        }
        return result.ToString();
    }
    private static string Text(JsonElement? value)
    {
        if (value is null) return "";
        return value.Value.ValueKind switch
        {
            JsonValueKind.String => value.Value.GetString() ?? "",
            JsonValueKind.Object => string.Join(" ", value.Value.EnumerateObject().Select(p => p.Name + " " + Text(p.Value))),
            JsonValueKind.Array => string.Join(" ", value.Value.EnumerateArray().Select(p => Text(p))),
            _ => value.Value.GetRawText()
        };
    }

    // Fixed transport address from the same reviewed catalog, including apps without exposures.
    public Uri ApplicationBaseAddress(string application) => applicationAddresses[application];
    internal IEnumerable<Entry> Entries => entries.Values;
    internal Entry? Find(string app, string operation) => entries.GetValueOrDefault((app, operation));
    private static bool Flag(JsonElement element, string key) => element.TryGetProperty(key, out var value) && value.ValueKind == JsonValueKind.True;

    // Format adapter only: schemas originate in the Engine's native export. Preserve local refs,
    // recursive types, required, enums, arrays and compositions; never resolve network refs.
    internal static JsonElement Schema(JsonElement document, JsonElement schema, bool input, bool multipart = false)
    {
        var definitions = new JsonObject();
        var pending = new Queue<string>();
        JsonNode Convert(JsonElement value)
        {
            var node = JsonNode.Parse(value.GetRawText())!.AsObject();
            if (multipart && node["type"]?.ToString() == "string" && node["format"]?.ToString() == "binary")
                return JsonNode.Parse("""{"type":"object","required":["fileName","base64"],"properties":{"fileName":{"type":"string"},"base64":{"type":"string"},"contentType":{"type":"string"}},"additionalProperties":false}""")!;
            if (node.TryGetPropertyValue("$ref", out var reference))
            {
                var text = reference!.GetValue<string>();
                const string prefix = "#/components/schemas/";
                if (!text.StartsWith(prefix, StringComparison.Ordinal)) throw new ArgumentException("Only local schema references are allowed.");
                pending.Enqueue(text[prefix.Length..]);
                node["$ref"] = "#/$defs/" + text[prefix.Length..];
            }
            foreach (var keyword in new[] { "properties", "additionalProperties", "items", "allOf", "oneOf", "anyOf", "not" })
            {
                if (!node.TryGetPropertyValue(keyword, out var child) || child is null) continue;
                if (keyword == "properties")
                    foreach (var property in child.AsObject().ToArray()) child[property.Key] = Convert(JsonSerializer.SerializeToElement(property.Value));
                else if (child is JsonArray list)
                    for (var i = 0; i < list.Count; i++) list[i] = Convert(JsonSerializer.SerializeToElement(list[i]));
                else if (child is JsonObject) node[keyword] = Convert(JsonSerializer.SerializeToElement(child));
            }
            foreach (var (bound, inclusive) in new[] { ("exclusiveMinimum", "minimum"), ("exclusiveMaximum", "maximum") })
                if (node[bound] is JsonValue flag && flag.TryGetValue<bool>(out var exclusive))
                {
                    node.Remove(bound);
                    if (exclusive)
                    {
                        node[bound] = node[inclusive]?.DeepClone() ?? throw new ArgumentException("Missing exclusive bound.");
                        node.Remove(inclusive);
                    }
                }
            if (node["nullable"]?.GetValue<bool>() == true)
            {
                node.Remove("nullable");
                return new JsonObject { ["anyOf"] = new JsonArray(node, new JsonObject { ["type"] = "null" }) };
            }
            node.Remove("nullable");
            return node;
        }
        var root = Convert(schema).AsObject();
        while (pending.TryDequeue(out var key))
        {
            var decodedKey = key.Replace("~1", "/").Replace("~0", "~");
            if (definitions.ContainsKey(decodedKey)) continue;
            // Reserve before conversion so recursive references terminate.
            definitions[decodedKey] = null;
            definitions[decodedKey] = Convert(document.GetProperty("components").GetProperty("schemas").GetProperty(decodedKey));
        }
        root["$schema"] = "https://json-schema.org/draft/2020-12/schema";
        root["$defs"] = definitions;
        // Parameters follow the actual API schema. Authorization/context belong to the destination.
        if (input)
        {
            var objectSchema = root["$ref"] is JsonValue rootRef
                ? definitions[rootRef.GetValue<string>()["#/$defs/".Length..].Replace("~1", "/").Replace("~0", "~")]!.AsObject() : root;
            if (objectSchema["type"]?.GetValue<string>() != "object")
                throw new ArgumentException("Only object command inputs are supported.");
            // An empty input Command is a valid object contract.
            // It accepts {}, while additionalProperties=false still rejects data.
            objectSchema["properties"] ??= new JsonObject();
            if (objectSchema["properties"] is not JsonObject properties)
                throw new ArgumentException("Invalid object command properties.");
            objectSchema["additionalProperties"] ??= false;
        }
        return JsonSerializer.SerializeToElement(root);
    }
}
