using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Central.AgentOAuth;

public static class AgentResourceAuthentication
{
    public const string CentralSessionScheme = "CentralConventionalSession";
    // The SAME token format emitted by the conventional Central login.
    // API-specific application tokens are not an administrative Central session.
    public static IServiceCollection AddCentralSessionResourceAuthentication(this IServiceCollection services, string jwtRoot)
    {
        services.AddAuthentication().AddJwtBearer(CentralSessionScheme, bearer =>
        {
            bearer.MapInboundClaims = false;
            bearer.TokenValidationParameters = new()
            {
                ValidateIssuer = false, ValidateAudience = false,
                ValidateLifetime = true, ClockSkew = TimeSpan.Zero,
                RequireExpirationTime = true, RequireSignedTokens = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtRoot)),
                ValidAlgorithms = [Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256], ValidTypes = ["JWT"]
            };
        });
        return services;
    }

    public static IServiceCollection AddCentralAgentResourceAuthentication(this IServiceCollection services, AgentOAuthOptions options)
    {
        services.AddAuthentication().AddJwtBearer(AgentOAuthOptions.ResourceScheme, bearer =>
        {
            bearer.MapInboundClaims = false;
            bearer.Configuration = new OpenIdConnectConfiguration { Issuer = options.Issuer };
            bearer.TokenValidationParameters = new()
            {
                ValidateIssuer = true, ValidIssuer = options.Issuer,
                ValidateAudience = true, ValidAudience = options.Resource,
                ValidateLifetime = true, ClockSkew = TimeSpan.Zero,
                RequireExpirationTime = true, RequireSignedTokens = true, ValidateIssuerSigningKey = true,
                IssuerSigningKey = options.SigningKey(), ValidTypes = ["at+jwt"]
            };
            bearer.Events = new JwtBearerEvents { OnChallenge = context =>
            {
                context.HandleResponse(); context.Response.StatusCode = 401;
                context.Response.Headers.WWWAuthenticate = $"Bearer resource_metadata=\"{MetadataUri(options)}\", scope=\"business:discover\"";
                return Task.CompletedTask;
            } };
        });
        return services;
    }
    public static string MetadataUri(AgentOAuthOptions options) => new Uri(options.Resource).GetLeftPart(UriPartial.Authority)
        + "/.well-known/oauth-protected-resource" + new Uri(options.Resource).AbsolutePath;
    public static object Metadata(AgentOAuthOptions options) => new
    {
        resource = options.Resource, authorization_servers = new[] { options.Issuer },
        bearer_methods_supported = new[] { "header" }, scopes_supported = options.SupportedScopes
    };
}
