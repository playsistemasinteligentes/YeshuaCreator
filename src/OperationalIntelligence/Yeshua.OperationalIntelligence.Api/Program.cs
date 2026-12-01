using Microsoft.OpenApi.Models;
using Yeshua.OperationalIntelligence.Api.Application;
using Yeshua.OperationalIntelligence.Api.Collectors;
using Yeshua.OperationalIntelligence.Api.Configuration;
using Yeshua.OperationalIntelligence.Api.Database;
using Yeshua.OperationalIntelligence.Api.Endpoints;
using Yeshua.OperationalIntelligence.Api.OpenApi;
using Yeshua.OperationalIntelligence.Api.Repositories;
using Yeshua.OperationalIntelligence.Api.Modules.OperationalControl;
using Yeshua.OperationalIntelligence.Api.Modules.Mcp;
using Yeshua.OperationalIntelligence.Api.Modules.AgentTasks;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<OperationalIntelligenceOptions>()
    .Bind(builder.Configuration.GetSection(OperationalIntelligenceOptions.SectionName))
    .Validate(options => options.CommandTimeoutSeconds > 0, "Command timeout must be positive.")
    .Validate(options => options.MaximumMaxDepth > 0, "Maximum graph depth must be positive.")
    .Validate(options => options.MaximumMaxResults > 0, "Maximum result count must be positive.")
    .Validate(options => OperationalIntelligenceOptions.IsValidPublicBaseUrl(options.PublicBaseUrl),
        "Public base URL must be an absolute HTTP(S) URL without credentials, query or fragment.")
    .ValidateOnStart();

builder.Services.AddSingleton<OperationalIntelligenceDatabase>();
builder.Services.AddScoped<ISourceContextRepository, SourceContextRepository>();
builder.Services.AddScoped<IContextCollector, SourceCodeContextCollector>();
builder.Services.AddScoped<IRuntimeEvidenceProvider, LokiRuntimeEvidenceProvider>();
builder.Services.AddScoped<IContextCollector, RuntimeContextCollector>();
builder.Services.AddScoped<OperationalContextOrchestrator>();
builder.Services.AddScoped<QuestionContextBuilder>();
builder.Services.AddScoped<SourceBundleBuilder>();
builder.Services
    .AddOptions<OperationalControlOptions>()
    .Bind(builder.Configuration.GetSection(OperationalControlOptions.SectionName));
builder.Services.AddSingleton<OperationalPolicyState>();
var agentOAuthJson = builder.Configuration["AgentOAuth:ProfileJson"];
var agentOAuth = string.IsNullOrWhiteSpace(agentOAuthJson) ? null
    : System.Text.Json.JsonSerializer.Deserialize<Central.AgentOAuth.AgentOAuthOptions>(agentOAuthJson);
if (agentOAuth is { Enabled: true })
    builder.Services.AddUnifiedBusinessExecution(agentOAuth, builder.Configuration["JwtSettings:SecretKey"] ?? "");
builder.Services.AddYeshuaMcp();
builder.Services.AddAgentTasks();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Yeshua Operational Intelligence API",
        Version = "v1"
    });
    options.OperationFilter<InvestigationRequestExampleOperationFilter>();
});

var app = builder.Build();

await app.Services.GetRequiredService<OperationalIntelligenceDatabase>()
    .InitializeAsync(app.Lifetime.ApplicationStopping);

app.UseSwagger();
app.UseSwaggerUI();
app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapOperationalIntelligenceEndpoints();
app.MapOperationalControlEndpoints();
app.MapMcpEndpoints();

app.Run();

public partial class Program;
