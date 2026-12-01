using Central.AgentOAuth;
using Central.BusinessMcp;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp;

public static class UnifiedBusinessRegistration
{
    public static IServiceCollection AddUnifiedBusinessTools(this IServiceCollection services)
    {
        // Deliberately closed until a reviewed, versioned OpenAPI projection is supplied.
        services.TryAddSingleton(new TrustedBusinessCatalog([]));
        services.AddScoped<IMcpTool>(sp => new UnifiedBusinessTool("applications", sp));
        services.AddScoped<IMcpTool>(sp => new UnifiedBusinessTool("operations", sp));
        services.AddScoped<IMcpTool>(sp => new UnifiedBusinessTool("execute", sp));
        return services;
    }

    // Same private profile/root as Central. No remote Authority, JWKS, grants,
    // identity provider or session preparation is registered in this resource host.
    public static IServiceCollection AddUnifiedBusinessExecution(this IServiceCollection services,
        AgentOAuthOptions options, string jwtRoot)
    {
        options.Validate();
        _ = AgentOAuthOptions.Key(jwtRoot, "ApplicationCredentials.Signing");
        services.AddSingleton(options);
        services.AddSingleton(new JwtSettings { SecretKey = jwtRoot });
        services.TryAddSingleton(TimeProvider.System);
        services.AddCentralAgentResourceAuthentication(options);
        services.AddScoped<DelegatedAccess>(sp => new(null, sp.GetRequiredService<TimeProvider>(),
            new(UseShortLivedTokenSnapshot: true)));
        services.AddSingleton<AgentApplicationCredentials>();
        services.AddScoped<IBusinessPermissionReader, AgentBusinessPermissionReader>();
        services.AddScoped<IBusinessAuditWriter, AgentBusinessAudit>();
        services.AddHttpClient<IApplicationDelegationSender, AgentApplicationSender>(client => client.Timeout = TimeSpan.FromSeconds(30))
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false });
        services.AddScoped<BusinessMcpReceiver>();
        return services;
    }
}
