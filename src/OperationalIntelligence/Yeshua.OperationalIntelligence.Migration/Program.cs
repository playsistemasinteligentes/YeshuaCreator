using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Yeshua.OperationalIntelligence.Api.Configuration;
using Yeshua.OperationalIntelligence.Api.Database;

// One-shot deployment executable. Never starts the API, tasks or the tunnel.
// Reuse the existing SQL resources, transaction and migration history unchanged.
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddOptions<OperationalIntelligenceOptions>()
    .Bind(builder.Configuration.GetSection(OperationalIntelligenceOptions.SectionName));
builder.Services.AddSingleton<OperationalIntelligenceDatabase>();
using var host = builder.Build();
await host.Services.GetRequiredService<OperationalIntelligenceDatabase>().InitializeAsync();
Console.WriteLine("Operational Intelligence database migration completed.");
