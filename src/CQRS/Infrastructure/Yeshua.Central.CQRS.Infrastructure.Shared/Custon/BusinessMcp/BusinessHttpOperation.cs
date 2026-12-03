using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Central.BusinessMcp;

// Static HTTP contract adapter, prepared once with the catalog. Authorization remains
// entirely at the API destination. There is no user-supplied target or method.
internal sealed class BusinessHttpOperation
{
    private readonly Uri origin;
    private readonly string path;
    private readonly string method;
    private readonly JsonElement[] parameters;
    private readonly string? mediaType;
    private readonly JsonElement bodySchema;
    internal bool Wrapped { get; }
    internal JsonElement Input { get; }
    internal JsonElement Output { get; }
    internal IReadOnlyList<string> RequestTypes { get; }
    internal IReadOnlyList<string> ResponseTypes { get; }
    internal IReadOnlyDictionary<string, JsonElement> Responses { get; }

    public BusinessHttpOperation(JsonElement document, JsonElement pathItem, JsonElement operation,
        Uri origin, string path, string method)
    {
        this.origin = origin; this.path = path; this.method = method;
        static IEnumerable<JsonElement> Parameters(JsonElement item) => item.TryGetProperty("parameters", out var list)
            ? list.EnumerateArray() : Enumerable.Empty<JsonElement>();
        parameters = Parameters(pathItem).Concat(Parameters(operation))
            .GroupBy(p => (p.GetProperty("in").GetString(), p.GetProperty("name").GetString()))
            .Select(g => g.Last()).ToArray();
        var content = operation.TryGetProperty("requestBody", out var body) && body.TryGetProperty("content", out var types) ? types : default;
        RequestTypes = content.ValueKind == JsonValueKind.Object ? content.EnumerateObject().Select(p => p.Name).ToArray() : [];
        mediaType = RequestTypes.Contains("application/json") ? "application/json" : RequestTypes.FirstOrDefault();
        bodySchema = mediaType is not null && content.GetProperty(mediaType).TryGetProperty("schema", out var schema)
            ? TrustedBusinessCatalog.Schema(document, schema, false) : JsonSerializer.SerializeToElement(new { });
        Wrapped = parameters.Length > 0 || mediaType is not (null or "application/json")
            || (mediaType is not null && !IsObject(bodySchema));
        if (!Wrapped)
        {
            Input = mediaType is null ? JsonSerializer.SerializeToElement(new { type = "object", additionalProperties = false })
                : TrustedBusinessCatalog.Schema(document, content.GetProperty(mediaType).GetProperty("schema"), true);
        }
        else
        {
            var properties = new JsonObject(); var required = new JsonArray();
            foreach (var group in parameters.GroupBy(p => p.GetProperty("in").GetString()!))
            {
                var fields = new JsonObject(); var mandatory = new JsonArray();
                foreach (var p in group)
                {
                    var name = p.GetProperty("name").GetString()!;
                    fields[name] = p.TryGetProperty("schema", out var fieldSchema)
                        ? JsonNode.Parse(fieldSchema.GetRawText()) : new JsonObject();
                    if (p.TryGetProperty("required", out var flag) && flag.GetBoolean()) mandatory.Add(name);
                }
                var key = group.Key == "header" ? "headers" : group.Key;
                properties[key] = new JsonObject { ["type"] = "object", ["properties"] = fields,
                    ["required"] = mandatory, ["additionalProperties"] = false };
                if (mandatory.Count > 0) required.Add(key);
            }
            if (mediaType is not null)
            {
                var original = content.GetProperty(mediaType).TryGetProperty("schema", out var rawSchema) ? rawSchema : JsonSerializer.SerializeToElement(new { });
                properties["body"] = JsonNode.Parse(original.GetRawText());
                if (body.TryGetProperty("required", out var flag) && flag.GetBoolean()) required.Add("body");
            }
            Input = TrustedBusinessCatalog.Schema(document, JsonSerializer.SerializeToElement(new JsonObject { ["type"] = "object", ["properties"] = properties,
                ["required"] = required, ["additionalProperties"] = false }), false, mediaType == "multipart/form-data");
        }
        var responses = new Dictionary<string, JsonElement>(); var formats = new HashSet<string>(); var outputSchemas = new List<JsonElement>();
        if (operation.TryGetProperty("responses", out var declared))
            foreach (var response in declared.EnumerateObject().Where(r => r.Name.StartsWith('2')))
            {
                if (!response.Value.TryGetProperty("content", out var representations)) continue;
                foreach (var representation in representations.EnumerateObject()) formats.Add(representation.Name);
                if (representations.TryGetProperty("application/json", out var json) && json.TryGetProperty("schema", out var value))
                {
                    responses[response.Name] = TrustedBusinessCatalog.Schema(document, value, false);
                    outputSchemas.Add(value);
                }
            }
        Responses = responses; ResponseTypes = formats.Order().ToArray();
        Output = responses.Count == 1 ? responses.Values.Single() : responses.Count == 0
            ? JsonSerializer.SerializeToElement(new { }) : TrustedBusinessCatalog.Schema(document, JsonSerializer.SerializeToElement(new { anyOf = outputSchemas }), false);
    }

    private static bool IsObject(JsonElement schema)
    {
        if (schema.TryGetProperty("$ref", out var reference))
            schema = schema.GetProperty("$defs").GetProperty(reference.GetString()!["#/$defs/".Length..].Replace("~1", "/").Replace("~0", "~"));
        return schema.TryGetProperty("type", out var type) && type.GetString() == "object";
    }

    internal HttpRequestMessage CreateRequest(JsonElement input)
    {
        var route = path; var query = new List<KeyValuePair<string, string>>();
        var headers = new List<KeyValuePair<string, string>>();
        foreach (var p in parameters)
        {
            var location = p.GetProperty("in").GetString()!; var name = p.GetProperty("name").GetString()!;
            var style = p.TryGetProperty("style", out var declaredStyle) ? declaredStyle.GetString() : location == "query" ? "form" : "simple";
            if (style != (location == "query" ? "form" : "simple")) throw new NotSupportedException("Unsupported parameter style.");
            var key = location == "header" ? "headers" : location;
            if (!input.TryGetProperty(key, out var values) || !values.TryGetProperty(name, out var value)) continue;
            if (location == "path")
            {
                var text = Scalar(value);
                if (text is "." or "..") throw new ArgumentException("Invalid path segment.");
                route = route.Replace("{" + name + "}", Uri.EscapeDataString(text), StringComparison.Ordinal);
            }
            else if (location == "query")
            {
                if (value.ValueKind == JsonValueKind.Array)
                {
                    var explode = !p.TryGetProperty("explode", out var flag) || flag.GetBoolean();
                    if (explode) query.AddRange(value.EnumerateArray().Select(v => new KeyValuePair<string, string>(name, Scalar(v))));
                    else query.Add(new(name, string.Join(',', value.EnumerateArray().Select(Scalar))));
                }
                else query.Add(new(name, Scalar(value)));
            }
            else if (location == "header")
            {
                if (name.Equals("Authorization", StringComparison.OrdinalIgnoreCase) || name.Equals("Host", StringComparison.OrdinalIgnoreCase)
                    || name.Equals("Cookie", StringComparison.OrdinalIgnoreCase) || name.StartsWith("Content-", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Session/transport headers cannot be supplied as parameters.");
                headers.Add(new(name, Scalar(value)));
            }
            else throw new NotSupportedException("Unsupported parameter binding.");
        }
        if (route.Contains('{')) throw new ArgumentException("Missing path parameter.");
        if (query.Count > 0) route += "?" + string.Join('&', query.Select(p => Uri.EscapeDataString(p.Key) + "=" + Uri.EscapeDataString(p.Value)));
        var target = new Uri(origin, route.TrimStart('/'));
        if (!origin.IsBaseOf(target)) throw new ArgumentException("Invalid application path.");
        var request = new HttpRequestMessage(new HttpMethod(method), target);
        try
        {
            foreach (var header in headers) request.Headers.Add(header.Key, header.Value);
            if (mediaType is null) return request;
            var payload = input;
            if (Wrapped && !input.TryGetProperty("body", out payload)) return request;
            if (mediaType == "application/json" || mediaType.EndsWith("+json", StringComparison.OrdinalIgnoreCase)) request.Content = new StringContent(payload.GetRawText(), Encoding.UTF8, mediaType);
            else if (mediaType == "application/x-www-form-urlencoded")
                request.Content = new FormUrlEncodedContent(payload.EnumerateObject().Select(p => new KeyValuePair<string, string>(p.Name, Scalar(p.Value))));
            else if (mediaType == "multipart/form-data")
            {
                var multipart = new MultipartFormDataContent(); request.Content = multipart;
                foreach (var field in payload.EnumerateObject())
                    foreach (var item in field.Value.ValueKind == JsonValueKind.Array ? field.Value.EnumerateArray().ToArray() : [field.Value])
                        if (item.ValueKind == JsonValueKind.Object && item.TryGetProperty("base64", out var bytes))
                        {
                            var file = new ByteArrayContent(Convert.FromBase64String(bytes.GetString()!));
                            file.Headers.ContentType = new MediaTypeHeaderValue(item.TryGetProperty("contentType", out var type) ? type.GetString()! : "application/octet-stream");
                            multipart.Add(file, field.Name, item.GetProperty("fileName").GetString()!);
                        }
                        else multipart.Add(new StringContent(Scalar(item)), field.Name);
            }
            else if (mediaType.StartsWith("text/", StringComparison.OrdinalIgnoreCase) || mediaType.Contains("xml", StringComparison.OrdinalIgnoreCase))
                request.Content = new StringContent(payload.GetString()!, Encoding.UTF8, mediaType);
            else
            {
                request.Content = new ByteArrayContent(Convert.FromBase64String(payload.GetString()!));
                request.Content.Headers.ContentType = new MediaTypeHeaderValue(mediaType);
            }
            return request;
        }
        catch { request.Dispose(); throw; }
    }

    private static string Scalar(JsonElement value) => value.ValueKind switch {
        JsonValueKind.String => value.GetString()!, JsonValueKind.Null => "",
        JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => value.GetRawText(),
        _ => throw new NotSupportedException("Unsupported compound parameter serialization.") };
}
