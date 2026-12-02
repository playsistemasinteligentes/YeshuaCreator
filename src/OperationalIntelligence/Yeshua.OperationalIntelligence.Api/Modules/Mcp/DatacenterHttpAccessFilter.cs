namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp;

// The existing HTTP evidence/control adapters use the SAME decision as MCP.
// Public source discovery remains anonymous; operational evidence and writes do not.
public sealed class DatacenterHttpAccessFilter(McpAccessPolicy access) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var denied = await access.AuthorizeAdministrationAsync();
        if (denied is null) return await next(context);
        var challenge = denied.Meta?["mcp/www_authenticate"]?.AsArray().FirstOrDefault()?.GetValue<string>();
        if (challenge is not null) context.HttpContext.Response.Headers.WWWAuthenticate = challenge;
        return Results.Json(new { error = "datacenter_authorization_required" }, statusCode: StatusCodes.Status401Unauthorized);
    }
}
