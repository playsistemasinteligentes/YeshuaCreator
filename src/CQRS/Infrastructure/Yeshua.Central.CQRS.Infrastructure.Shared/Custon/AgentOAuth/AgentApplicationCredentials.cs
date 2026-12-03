using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using Central.BusinessMcp;
using Microsoft.IdentityModel.Tokens;

namespace Central.AgentOAuth;

public sealed record PreparedApplicationCredentials(string ProtectedValue, DateTimeOffset ExpiresAt);

// Encrypted Central session owned by the API. The MCP adapter never opens it.
public sealed class AgentApplicationCredentials
{
    public const string ClaimType = "application_credentials";
    private const string SessionClaim = "central_session";
    private const string TokenType = "yeshua-central-session+jwt";
    private readonly AgentOAuthOptions options;
    private readonly TimeProvider clock;
    private readonly SigningCredentials signing;
    private readonly EncryptingCredentials encryption;
    private readonly TokenValidationParameters validation;

    public AgentApplicationCredentials(AgentOAuthOptions options, JwtSettings jwt, TimeProvider clock)
    {
        this.options = options; this.clock = clock;
        var signingKey = AgentOAuthOptions.Key(jwt.SecretKey, "ApplicationCredentials.Signing");
        var encryptionKey = AgentOAuthOptions.Key(jwt.SecretKey, "ApplicationCredentials.Encryption");
        signing = new(signingKey, SecurityAlgorithms.HmacSha256);
        encryption = new(encryptionKey, SecurityAlgorithms.Aes256KW, SecurityAlgorithms.Aes128CbcHmacSha256);
        validation = new()
        {
            ValidateIssuer = true, ValidIssuer = options.Issuer, ValidateAudience = true, ValidAudience = options.Resource,
            ValidateLifetime = true, ClockSkew = TimeSpan.Zero, RequireExpirationTime = true, RequireSignedTokens = true,
            ValidateIssuerSigningKey = true, IssuerSigningKey = signingKey, TokenDecryptionKey = encryptionKey,
            ValidTypes = [TokenType], ValidAlgorithms = [SecurityAlgorithms.HmacSha256, SecurityAlgorithms.Aes256KW, SecurityAlgorithms.Aes128CbcHmacSha256],
            LifetimeValidator = (notBefore, expires, _, _) => expires is not null
                && expires.Value > clock.GetUtcNow().UtcDateTime
                && (notBefore is null || notBefore.Value <= clock.GetUtcNow().UtcDateTime)
        };
    }
    // Stored by Central's API. MCP carries the enclosing bearer opaquely.
    public PreparedApplicationCredentials Protect(string owner, int tenant, string client, string grant,
        string centralToken, DateTimeOffset expiration)
    {
        var claims = new Claim[] { new("sub", owner), new("tenantId", tenant.ToString()), new("client_id", client),
            new("delegation_id", grant), new(SessionClaim, centralToken) };
        var value = new JwtSecurityTokenHandler().CreateEncodedJwt(new SecurityTokenDescriptor
        {
            Issuer = options.Issuer, Audience = options.Resource, Subject = new ClaimsIdentity(claims),
            IssuedAt = clock.GetUtcNow().UtcDateTime, NotBefore = clock.GetUtcNow().UtcDateTime, Expires = expiration.UtcDateTime,
            SigningCredentials = signing, EncryptingCredentials = encryption, TokenType = TokenType
        });
        if (value.Length > 12288) throw new BusinessAccessException("session_too_large");
        return new(value, expiration);
    }
    public string ReadCentralSession(DelegatedIdentity identity)
    {
        var value = identity.Principal?.FindFirst(ClaimType)?.Value;
        if (string.IsNullOrEmpty(value) || value.Length > 12288) throw new BusinessAccessException("session_unavailable");
        try
        {
            var snapshot = new JwtSecurityTokenHandler { MapInboundClaims = false }.ValidateToken(value, validation, out _);
            if (snapshot.FindFirst("sub")?.Value != identity.Subject
                || snapshot.FindFirst("tenantId")?.Value != identity.TenantId.ToString()
                || snapshot.FindFirst("client_id")?.Value != identity.ClientId
                || snapshot.FindFirst("delegation_id")?.Value != identity.DelegationId)
                throw new BusinessAccessException("invalid_token");
            return snapshot.FindFirst(SessionClaim)?.Value ?? throw new BusinessAccessException("session_unavailable");
        }
        catch (Exception error) when (error is SecurityTokenException or ArgumentException)
        { throw new BusinessAccessException("invalid_token"); }
    }
}
