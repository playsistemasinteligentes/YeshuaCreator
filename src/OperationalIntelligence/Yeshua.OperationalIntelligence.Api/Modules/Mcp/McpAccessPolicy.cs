using System.Net;
using Microsoft.Extensions.Options;
using Central.AgentOAuth;
using Microsoft.AspNetCore.Authentication;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp;

public sealed class McpAccessPolicy(
    IHttpContextAccessor httpContextAccessor,
    IOptions<McpOptions> options, IServiceProvider services)
{
    // Local process access remains internal for the existing in-container agent.
    // Remote calls require an unmodified token issued by Central: conventional or OAuth.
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

    public async ValueTask<McpAccessDenial?> AuthorizeAdministrationAsync()
    {
        if (HasPrivateAccess) return null;
        var settings = services.GetService<AgentOAuthOptions>();
        var http = httpContextAccessor.HttpContext;
        if (settings is null || http is null) return new(503, null);
        var authentication = await http.AuthenticateAsync(AgentOAuthOptions.ResourceScheme);
        if (authentication.Succeeded && authentication.Principal is { } principal
            && DatacenterDelegation.IsAuthorized(principal)) return null;
        // Conventional Central tokens use their existing HMAC scheme and origin
        // claims. Never promote an application's token or an Admin role.
        var conventional = authentication.Succeeded ? null
            : await http.AuthenticateAsync(AgentResourceAuthentication.CentralSessionScheme);
        if (conventional?.Succeeded == true && conventional.Principal is { } session
            && DatacenterDelegation.IsAuthorized(session)) return null;
        var error = authentication.Succeeded || conventional?.Succeeded == true ? "insufficient_scope" : "invalid_token";
        return new(401, $"Bearer resource_metadata=\"{AgentResourceAuthentication.MetadataUri(settings)}\", error=\"{error}\", scope=\"business:discover {DatacenterDelegation.Scope}\"");
    }
}
public sealed record McpAccessDenial(int Status, string? Challenge);
