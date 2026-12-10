using Aplication.Interfaces.Services;
using Command.Interfaces.Patterns.FileStore;
using Command.Interfaces.Patterns.Queue;
using RepositoryInterfaces.Patterns.UnitOfWork;
using Shared.InterfacesConcrete.Queue.RabbitMQ;
using Shered.ConcretInterfaces.Queue.RabbitMQ;
using Shered.DB.Connection;
using Shered.Patterns.FileStore;
using Shered.Services;

namespace Migrations;

public static class DependenceInjectionCuston
{
    public static void MapDependenceInjection(WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<RepositoryInterfaces.Diagnostics.ISupportDiagnosticStore, Central.Repository.Diagnostics.SupportDiagnosticStore>();
        builder.Services.AddScoped<Command.Diagnostics.SupportDiagnosticWorkflow>();
        builder.Services.AddSingleton<Central.BusinessMcp.TrustedBusinessCatalog>(_ => Central.BusinessMcp.PublishedBusinessCatalog.Load());
        builder.Services.AddSingleton<RepositoryInterfaces.Diagnostics.ISupportDiagnosticProbe, Central.Diagnostics.SupportDiagnosticProbe>();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<RepositoryInterfaces.Security.Central.IDatacenterAccessReadRepository, Central.Repository.Security.DatacenterAccessReadRepository>();
        builder.Services.AddKeyedScoped<IUnitOfWork>("Central.Datacenter.Write", (sp, _) =>
            new InstrumentedUnitOfWork(new UnitOfWork(new SqlFactory(EnumSqlConections.SqlServer,
                builder.Configuration["MyConfig:WriteConectionString"] ?? "")), sp.GetRequiredService<RepositoryTelemetry>()));
        builder.Services.AddScoped<RepositoryInterfaces.Security.Central.IDatacenterAccessWriteRepository>(sp =>
            new Central.Repository.Security.DatacenterAccessWriteRepository(sp.GetRequiredKeyedService<IUnitOfWork>("Central.Datacenter.Write")));
        builder.Services.AddScoped<RepositoryInterfaces.Commercial.Central.IFinanceiroRepository, Central.Repository.Commercial.FinanceiroRepository>();
        builder.Services.AddSingleton<RepositoryInterfaces.Commercial.ICommercialTokenIssuer, YourNamespace.Services.CommercialTokenIssuer>();
        builder.Services.AddSingleton(new Dominio.Commercial.Central.BillingPrototypeOptions
            { SandboxEnabled = builder.Configuration.GetValue<bool>("Billing:SandboxEnabled") });
        builder.Services.AddSingleton<Command.Patterns.FileUpload.UploadTokenHelper>(_ =>
            new(builder.Configuration["UploadTokens:SigningKey"] ?? string.Empty));
        builder.Services.AddScoped<IExecutionContext, executionContextHttp>();

        builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection("RabbitMq"));
        builder.Services.AddSingleton<RabbitMqConnectionManager>();
        builder.Services.AddSingleton<IQueueTopologyInitializer, RabbitMqTopologyInitializer>();
        builder.Services.AddSingleton<IQueuePublisher, RabbitMQQueuePublisher>();
        builder.Services.AddSingleton<IQueueListener, RabbitMQQueueListener>();

        builder.Services.Configure<StorageSettings>(builder.Configuration.GetSection("Storage"));
        builder.Services.AddScoped<IFileStorage, StorageService>();
        builder.Services.AddScoped<IStorageProvider, DiskStorageProvider>();
        builder.Services.AddScoped<StorageResolver>();

        builder.Services.AddScoped<ISqlFactory>(_ =>
            new SqlFactory(EnumSqlConections.SqlServer, GS.I.MYC.ReadConectionString));
    }
}
