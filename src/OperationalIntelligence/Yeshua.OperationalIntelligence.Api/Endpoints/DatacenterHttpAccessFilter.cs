using Yeshua.OperationalIntelligence.Api.Modules.Mcp;

namespace Yeshua.OperationalIntelligence.Api.Endpoints;

// The existing HTTP evidence/control adapters use the SAME decision as MCP.
// Public source discovery remains anonymous; operational evidence and writes do not.
public sealed class DatacenterHttpAccessFilter(McpAccessPolicy access) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var denied = await access.AuthorizeAdministrationAsync();
        if (denied is null) return await next(context);
        if (denied.Challenge is not null) context.HttpContext.Response.Headers.WWWAuthenticate = denied.Challenge;
        return Results.Json(new { error = "datacenter_authorization_required" }, statusCode: denied.Status);
    }
}
