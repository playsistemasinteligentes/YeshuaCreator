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

    // Same private profile/root as Central. No remote Authority, JWKS, grants,
    // identity provider or session preparation is registered in this resource host.
    public static IServiceCollection AddUnifiedBusinessExecution(this IServiceCollection services,
        AgentOAuthOptions options, string jwtRoot)
    {
        options.Validate();
        services.AddSingleton(options);
        services.AddCentralAgentResourceAuthentication(options);
        services.AddCentralSessionResourceAuthentication(jwtRoot);
        services.AddHttpClient<CentralBusinessApiClient>(client => client.Timeout = TimeSpan.FromSeconds(35))
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false });
        return services;
    }
}
