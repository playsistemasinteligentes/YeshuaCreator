using System.Security.Claims;
using Dominio.Security.Central;

namespace Central.AgentOAuth;

public static class DatacenterDelegation
{
    public const string Scope = "datacenter:admin";
    public const string PermissionClaim = "datacenter_permissions";

    // Call only after validation by the explicit Central OAuth bearer scheme.
    // Neither a tenant Admin role nor an application's own token is sufficient.
    public static bool IsAuthorized(ClaimsPrincipal principal) =>
        principal.Identity?.IsAuthenticated == true
        && principal.HasClaim("token_kind", "delegated")
        && principal.HasClaim("delegation_kind", "external_agent")
        && int.TryParse(principal.FindFirst("sub")?.Value, out var owner) && owner > 0
        && principal.FindFirst("owner_sub")?.Value == principal.FindFirst("sub")?.Value
        && int.TryParse(principal.FindFirst("tenantId")?.Value, out var tenant) && tenant > 0
        && !string.IsNullOrWhiteSpace(principal.FindFirst("client_id")?.Value)
        && !string.IsNullOrWhiteSpace(principal.FindFirst("delegation_id")?.Value)
        && principal.HasClaim(PermissionClaim, DatacenterPermissions.Administer)
        && HasScope(principal, "business:discover") && HasScope(principal, Scope);

    private static bool HasScope(ClaimsPrincipal principal, string scope) =>
        (principal.FindFirst("scope")?.Value ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Contains(scope, StringComparer.Ordinal);
}
