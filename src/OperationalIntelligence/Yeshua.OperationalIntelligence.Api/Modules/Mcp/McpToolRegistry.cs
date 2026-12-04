using System.Text.Json;
using System.Text.Json.Nodes;
using ModelContextProtocol.Protocol;
using Central.AgentOAuth;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp;

public sealed class McpToolRegistry
{
    private readonly Dictionary<string, IMcpTool> _tools;
    private readonly McpAccessPolicy _access;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public McpToolRegistry(IEnumerable<IMcpTool> tools, McpAccessPolicy access)
    {
        _access = access;
        _tools = tools.ToDictionary(
            tool => NormalizeName(tool.Name),
            StringComparer.OrdinalIgnoreCase);
    }

    public IList<Tool> List() =>
        _tools.Values
            .OrderBy(tool => tool.Name, StringComparer.OrdinalIgnoreCase)
            .Select(tool => new Tool
            {
                Name = NormalizeName(tool.Name),
                Title = NormalizeName(tool.Name).Replace('_', ' '),
                Description = tool.Description,
                InputSchema = JsonSerializer.SerializeToElement(tool.InputSchema, JsonOptions),
                OutputSchema = McpOutputSchemas.For(tool.Name),
                Meta = tool.Metadata ?? (tool.IsPublic ? new JsonObject
                {
                    ["securitySchemes"] = new JsonArray(new JsonObject { ["type"] = "noauth" })
                } : new JsonObject
                {
                    ["securitySchemes"] = new JsonArray(new JsonObject
                    {
                        ["type"] = "oauth2", ["scopes"] = new JsonArray("business:discover", DatacenterDelegation.Scope)
                    })
                }),
                Annotations = new ToolAnnotations
                {
                    ReadOnlyHint = tool.IsReadOnly,
                    DestructiveHint = !tool.IsReadOnly,
                    IdempotentHint = tool.IsIdempotent,
                    OpenWorldHint = tool.IsOpenWorld
                }
            })
            .ToArray();

    public async Task<CallToolResult> CallAsync(
        string name, JsonElement arguments, CancellationToken cancellationToken)
    {
        if (!_tools.TryGetValue(NormalizeName(name), out var tool))
            return Error("Ferramenta desconhecida.");
        // The executor owns authorization. Only local protected tools use this
        // shared verifier; public tools and app execution pass through unchanged.
        if (!tool.IsPublic && await _access.AuthorizeAdministrationAsync() is { } denied)
            return new CallToolResult
            {
                IsError = true, Content = [new TextContentBlock { Text = denied.Status switch
                {
                    503 => "Autenticacao da Central indisponivel.",
                    403 => "Sua conta nao possui autorizacao de datacenter para esta ferramenta administrativa. Um novo login nao concede essa permissao.",
                    _ => "Esta operacao local exige token da Central e permissao datacenter.administrar."
                } }],
                Meta = denied.Challenge is null ? null : new JsonObject
                { ["mcp/www_authenticate"] = new JsonArray(denied.Challenge) }
            };
        try
        {
            var result = await tool.CallAsync(arguments, cancellationToken);
            var structured = result.StructuredContent is null
                ? JsonSerializer.SerializeToElement(new Dictionary<string, string>())
                : JsonSerializer.SerializeToElement(result.StructuredContent, JsonOptions);
            return new CallToolResult
            {
                Content = result.Content.Select(item => (ContentBlock)new TextContentBlock { Text = item.Text }).ToArray(),
                StructuredContent = structured,
                Meta = result.Meta,
                IsError = result.IsError
            };
        }
        catch (ArgumentException exception)
        {
            return Error(exception.Message);
        }
        catch (KeyNotFoundException exception)
        {
            return Error(exception.Message);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
            return Error("Nao foi possivel concluir a ferramenta. Consulte a saude do servico e tente novamente.");
        }
    }

    private static string NormalizeName(string name) => name.Replace('.', '_');

    private static CallToolResult Error(string message) => new()
    {
        IsError = true,
        Content = [new TextContentBlock { Text = message }]
    };
}
