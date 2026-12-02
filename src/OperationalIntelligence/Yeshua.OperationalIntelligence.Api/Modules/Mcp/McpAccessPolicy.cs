using System.Net;
using Microsoft.Extensions.Options;
using Central.AgentOAuth;
using Microsoft.AspNetCore.Authentication;
using ModelContextProtocol.Protocol;
using System.Text.Json.Nodes;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp;

public sealed class McpAccessPolicy(
    IHttpContextAccessor httpContextAccessor,
    IOptions<McpOptions> options, IServiceProvider services)
{
    // Local process access remains internal for the existing in-container agent.
    // Remote administrative access is exclusively delegated Central OAuth.
    public bool HasPrivateAccess
    {
        get
        {
            var connection = httpContextAccessor.HttpContext?.Connection;
            return connection is not null &&
                   connection.LocalPort == options.Value.PrivatePort &&
                   connection.LocalIpAddress is not null &&
                   connection.RemoteIpAddress is not null &&
                   IPAddress.IsLoopback(connection.LocalIpAddress) &&
                   IPAddress.IsLoopback(connection.RemoteIpAddress);
        }
    }

    public async ValueTask<CallToolResult?> AuthorizeAdministrationAsync()
    {
        if (HasPrivateAccess) return null;
        var settings = services.GetService<AgentOAuthOptions>();
        var http = httpContextAccessor.HttpContext;
        if (settings is null || http is null)
            return new() { IsError = true, Content = [new TextContentBlock { Text = "Autenticacao administrativa da Central indisponivel." }] };
        var authentication = await http.AuthenticateAsync(AgentOAuthOptions.ResourceScheme);
        if (authentication.Succeeded && authentication.Principal is { } principal
            && DatacenterDelegation.IsAuthorized(principal)) return null;
        var error = authentication.Succeeded ? "insufficient_scope" : "invalid_token";
        return new()
        {
            IsError = true,
            Content = [new TextContentBlock { Text = "Esta ferramenta exige OAuth e a permissao global datacenter.administrar na Central." }],
            Meta = new JsonObject { ["mcp/www_authenticate"] = new JsonArray(
                $"Bearer resource_metadata=\"{AgentResourceAuthentication.MetadataUri(settings)}\", error=\"{error}\", scope=\"business:discover {DatacenterDelegation.Scope}\"") }
        };
    }
}
