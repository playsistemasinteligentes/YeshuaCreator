using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace Central.AgentOAuth;

// A remembered browser identity, not an API credential or permission snapshot.
// Every consent resolves the current account through the conventional Central reader.
public sealed class AgentBrowserSession
{
    public const string CookieName = "__Host-Yeshua-Agent-Session";
    private const string TokenType = "yeshua-browser-session+jwt";
    private readonly AgentOAuthOptions options;
    private readonly TimeProvider clock;
    private readonly SigningCredentials signing;
    private readonly EncryptingCredentials encryption;
    private readonly TokenValidationParameters validation;

    public AgentBrowserSession(AgentOAuthOptions options, string root, TimeProvider clock)
    {
        this.options = options; this.clock = clock;
        var signature = AgentOAuthOptions.Key(root, "BrowserSession.Signing");
        var cipher = AgentOAuthOptions.Key(root, "BrowserSession.Encryption");
        signing = new(signature, SecurityAlgorithms.HmacSha256);
        encryption = new(cipher, SecurityAlgorithms.Aes256KW, SecurityAlgorithms.Aes128CbcHmacSha256);
        validation = new()
        {
            ValidIssuer = options.Issuer, ValidAudience = options.Issuer + "oauth/authorize",
            ValidateIssuer = true, ValidateAudience = true, ValidateIssuerSigningKey = true,
            IssuerSigningKey = signature, TokenDecryptionKey = cipher,
            RequireSignedTokens = true, RequireExpirationTime = true, ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero, ValidTypes = [TokenType],
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256, SecurityAlgorithms.Aes256KW, SecurityAlgorithms.Aes128CbcHmacSha256],
            LifetimeValidator = (notBefore, expires, _, _) => expires > clock.GetUtcNow().UtcDateTime
                && (notBefore is null || notBefore <= clock.GetUtcNow().UtcDateTime)
        };
    }

    public ClaimsPrincipal? Read(HttpContext http)
    {
        if (!http.Request.Cookies.TryGetValue(CookieName, out var value) || value.Length > 4096) return null;
        try
        {
            var principal = new JwtSecurityTokenHandler { MapInboundClaims = false }.ValidateToken(value, validation, out _);
            return int.TryParse(principal.FindFirst("sub")?.Value, out var owner) && owner > 0
                && int.TryParse(principal.FindFirst("tenantId")?.Value, out var tenant) && tenant > 0 ? principal : null;
        }
        catch (Exception error) when (error is SecurityTokenException or ArgumentException) { return null; }
    }

    public void Remember(HttpContext http, ClaimsPrincipal principal)
    {
        var expiration = clock.GetUtcNow().AddDays(90);
        var value = new JwtSecurityTokenHandler().CreateEncodedJwt(new SecurityTokenDescriptor
        {
            Issuer = options.Issuer, Audience = options.Issuer + "oauth/authorize", TokenType = TokenType,
            Subject = new ClaimsIdentity(new Claim[] {
                new("sub", principal.FindFirst("sub")!.Value), new("tenantId", principal.FindFirst("tenantId")!.Value),
                new("login", principal.FindFirst("email")?.Value ?? principal.FindFirst("sub")!.Value) }),
            IssuedAt = clock.GetUtcNow().UtcDateTime, NotBefore = clock.GetUtcNow().UtcDateTime, Expires = expiration.UtcDateTime,
            SigningCredentials = signing, EncryptingCredentials = encryption
        });
        http.Response.Cookies.Append(CookieName, value, new CookieOptions {
            Secure = true, HttpOnly = true, SameSite = SameSiteMode.Lax, Path = "/", Expires = expiration, IsEssential = true });
    }

    public void Forget(HttpContext http) => http.Response.Cookies.Delete(CookieName,
        new CookieOptions { Secure = true, HttpOnly = true, SameSite = SameSiteMode.Lax, Path = "/" });
}
