using System.Net;
using Microsoft.Extensions.Options;
using Central.AgentOAuth;
using Microsoft.AspNetCore.Authentication;
using Yeshua.OperationalIntelligence.Api.Modules.Mcp;

namespace Yeshua.OperationalIntelligence.Api.Endpoints;

public sealed class DatacenterAccessPolicy(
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

    public async ValueTask<ApiAccessDenied?> AuthorizeAdministrationAsync()
    {
        if (HasPrivateAccess) return null;
        var settings = services.GetService<AgentOAuthOptions>();
        var http = httpContextAccessor.HttpContext;
        if (settings is null || http is null) return new(503, null);
        var authentication = await http.AuthenticateAsync(AgentOAuthOptions.ResourceScheme);
        if (authentication.Succeeded && authentication.Principal is { } principal
            && DatacenterDelegation.IsAuthorized(principal)) return null;
        var error = authentication.Succeeded ? "insufficient_scope" : "invalid_token";
        return new(401, $"Bearer resource_metadata=\"{AgentResourceAuthentication.MetadataUri(settings)}\", error=\"{error}\", scope=\"business:discover {DatacenterDelegation.Scope}\"");
    }
}
public sealed record ApiAccessDenied(int Status, string? Challenge);
