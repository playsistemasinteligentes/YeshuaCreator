using Command.Receivers;
using Command.Receivers.Migration.Saga;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shered.DB.Connection;
using Command.Patterns.OutBox;
using Central.Diagnostics;
using Microsoft.Extensions.Hosting;

namespace Yeshua.Central.CQRS.Tests.Integration.Api.Smoke.Custon.Support;

public sealed class SupportDiagnosticWorkerCompositionTests
{
    [Fact]
    public void Actual_worker_registration_resolves_consolidation_saga_without_connecting_to_sql_or_broker()
    {
        // Register the actual worker graph, but do not start hosted services or contact a database.
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Testing" });
        builder.Configuration["YeshuaProcessing:Scope"] = "issue89-composition-test";
        builder.Configuration["Storage:Providers:Disk:Root"] = "/tmp/issue89-composition-test";
        Migrations.DependencInjection.MapDependencInjection(builder);
        Migrations.WorkerInfrastructure.MapWorkerInfrastructure(builder);
        Worker.Custon.CustonDependenceInjection.MapCustonDependenceInjection(builder);
        builder.Services.Replace(ServiceDescriptor.Scoped<ISqlFactory>(_ =>
            new SqlFactory(EnumSqlConections.SqlServer, "Server=127.0.0.1;Database=NoConnectionTest;User Id=unused;Password=unused;TrustServerCertificate=true")));
        using var provider = builder.Services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<ConsolidarEvidenciaChamadoHandler>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<ConsolidarEvidenciaDiagnosticaSagaHandlerResolver>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<SagaResolverRegistry>());
        Assert.IsType<SupportDiagnosticDeliveryStrategy>(
            scope.ServiceProvider.GetRequiredService<IOutboxDeliveryFactory>().GetType("SupportDiagnostics"));
    }

    [Fact]
    public void Diagnostic_contract_reuses_existing_queue_names_and_standard_hosted_workers()
    {
        var bindings = Migrations.DependencInjection.GetQueueTopology().Exchanges.SelectMany(e => e.Bindings).ToArray();
        Assert.Equal(new[] { "audio.transcribe.outbox", "central.audio.transcribed.inbox" },
            bindings.Select(b => b.QueueName).Distinct().Order().ToArray());
        Assert.Contains(bindings, b => b.RoutingKey == "support.diagnostic.collect");
        Assert.Contains(bindings, b => b.RoutingKey == "central.diagnostic.collected");
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Testing" });
        var previous = builder.Services.Count(s => s.ServiceType == typeof(IHostedService));
        Migrations.WorkersBuilder.MapWorkersBuilder(builder);
        Assert.Equal(4, builder.Services.Count(s => s.ServiceType == typeof(IHostedService)) - previous);
    }
}
