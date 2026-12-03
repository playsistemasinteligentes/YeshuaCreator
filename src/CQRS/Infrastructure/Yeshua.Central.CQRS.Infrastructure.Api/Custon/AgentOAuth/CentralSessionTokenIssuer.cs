using Command.UseCase;
namespace Central.AgentOAuth;
// The conventional login and OAuth API session share this exact issuer.
public static class CentralSessionTokenIssuer
{
    public static (string Token, DateTimeOffset ExpiresAt) Issue(LoginOutputCommand authenticatedUser, JwtSettings jwtSettings, TimeProvider clock)
    {
        var claims = new List<System.Security.Claims.Claim>
        {
            new(System.Security.Claims.ClaimTypes.NameIdentifier, authenticatedUser.UserId.ToString()),
            new(System.Security.Claims.ClaimTypes.Email, authenticatedUser.email),
            new(System.Security.Claims.ClaimTypes.Role, "Admin"),
            new("tenantId", authenticatedUser.tenantId.ToString()),
            new("userModules", string.Join(",", authenticatedUser.modulos)),
            new("userCatalogs", string.Join(",", authenticatedUser.catalogos)),
            new("tokenOrigin", "Central"),
            new("application", "Central"),
            new("tenantDocument", authenticatedUser.tenantDocument),
            new("tenantName", authenticatedUser.tenantName),
            new("userName", authenticatedUser.userName)
        };
        if (authenticatedUser.DatacenterPermissions.Contains(Dominio.Security.Central.DatacenterPermissions.Administer, StringComparer.Ordinal))
            claims.Add(new(DatacenterDelegation.PermissionClaim, Dominio.Security.Central.DatacenterPermissions.Administer));
        var rights = Dominio.Commercial.UsageRightClaims.Read(authenticatedUser.UsageRights);
        Dominio.Commercial.UsageRightClaims.AddTo(claims, rights);
        var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
        {
            Subject = new System.Security.Claims.ClaimsIdentity(claims),
            Expires = clock.GetUtcNow().UtcDateTime.AddMinutes(rights.Count > 0 ? Math.Min(jwtSettings.ExpirationMinutes, 30) : jwtSettings.ExpirationMinutes),
            SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                    System.Text.Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
        };
        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        return (tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor)), new DateTimeOffset(DateTime.SpecifyKind(tokenDescriptor.Expires!.Value, DateTimeKind.Utc)));
    }
}
