using System.Security.Claims;
using Dominio.Security.Central;

namespace Central.AgentOAuth;

public static class DatacenterDelegation
{
    public const string Scope = "datacenter:admin";
    public const string PermissionClaim = "datacenter_permissions";

    // Call only AFTER the matching Central bearer scheme validates the signature,
    // format and lifetime. Permission comes exclusively from Central's signed claims.
    public static bool IsAuthorized(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true
            || !principal.HasClaim(PermissionClaim, DatacenterPermissions.Administer)
            || !int.TryParse(principal.FindFirst("tenantId")?.Value, out var tenant) || tenant <= 0)
            return false;
        if (principal.HasClaim("tokenOrigin", "Central") && principal.HasClaim("application", "Central"))
        {
            var subject = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? principal.FindFirst("nameid")?.Value ?? principal.FindFirst("sub")?.Value;
            return int.TryParse(subject, out var user) && user > 0;
        }
        return principal.HasClaim("token_kind", "delegated")
            && principal.HasClaim("delegation_kind", "external_agent")
            && int.TryParse(principal.FindFirst("sub")?.Value, out var owner) && owner > 0
            && principal.FindFirst("owner_sub")?.Value == principal.FindFirst("sub")?.Value
            && !string.IsNullOrWhiteSpace(principal.FindFirst("client_id")?.Value)
            && !string.IsNullOrWhiteSpace(principal.FindFirst("delegation_id")?.Value)
            && HasScope(principal, "business:discover") && HasScope(principal, Scope);
    }

    private static bool HasScope(ClaimsPrincipal principal, string scope) =>
        (principal.FindFirst("scope")?.Value ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Contains(scope, StringComparer.Ordinal);
}
