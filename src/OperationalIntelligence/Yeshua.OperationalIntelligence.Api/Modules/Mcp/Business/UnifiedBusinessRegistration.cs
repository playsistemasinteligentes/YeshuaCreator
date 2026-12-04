using Central.AgentOAuth;
using Central.BusinessMcp;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp;

public static class UnifiedBusinessRegistration
{
    public static IServiceCollection AddUnifiedBusinessTools(this IServiceCollection services)
    {
        services.TryAddSingleton(PublishedBusinessCatalog.Load());
        services.AddScoped<IMcpTool>(sp => new UnifiedBusinessTool("applications", sp));
        services.AddScoped<IMcpTool>(sp => new UnifiedBusinessTool("operations", sp));
        services.AddScoped<IMcpTool>(sp => new UnifiedBusinessTool("execute", sp));
        return services;
    }

    // Same issuer/profile and session codec. No remote grants or identity SQL.
    // The shared executor calls the destination app directly from this host.
    public static IServiceCollection AddUnifiedBusinessExecution(this IServiceCollection services,
        AgentOAuthOptions options, string jwtRoot)
    {
        options.Validate();
        services.AddSingleton(options);
        services.AddCentralAgentResourceAuthentication(options);
        services.AddCentralSessionResourceAuthentication(jwtRoot);
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton(new JwtSettings { SecretKey = jwtRoot });
        services.AddSingleton<AgentApplicationCredentials>();
        services.AddMemoryCache();
        services.AddScoped<DelegatedAccess>(sp => new(null, sp.GetRequiredService<TimeProvider>(),
            new DelegationValidationOptions(UseShortLivedTokenSnapshot: true)));
        services.AddScoped<IBusinessAuditWriter, AgentBusinessAudit>();
        services.AddScoped<BusinessMcpReceiver>();
        services.AddHttpClient<IApplicationDelegationSender, AgentApplicationSender>(client => client.Timeout = TimeSpan.FromSeconds(30))
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false });
        services.AddScoped<UnifiedBusinessExecutor>();
        return services;
    }
}
