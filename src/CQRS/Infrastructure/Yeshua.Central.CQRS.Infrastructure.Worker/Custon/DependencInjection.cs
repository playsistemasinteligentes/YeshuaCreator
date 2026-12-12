namespace Worker.Custon;

using Central.Infrastructure.OutboxDelivery;
using Command.Patterns.OutBox;
using Shared.Operational;
using Shered.DB.Connection;
using RepositoryInterfaces.Patterns.UnitOfWork;

public static class CustonDependenceInjection
{
    public static void MapCustonDependenceInjection(WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<RepositoryInterfaces.Diagnostics.ISupportDiagnosticStore, Central.Repository.Diagnostics.SupportDiagnosticStore>();
        builder.Services.AddScoped<Command.Diagnostics.SupportDiagnosticWorkflow>();
        builder.Services.AddScoped<RepositoryInterfaces.Diagnostics.ISupportDiagnosticCollector>(sp =>
            sp.GetRequiredService<Command.Diagnostics.SupportDiagnosticWorkflow>());
        builder.Services.AddScoped<Central.Diagnostics.SupportDiagnosticDeliveryStrategy>();
        builder.Services.AddSingleton<Central.BusinessMcp.TrustedBusinessCatalog>(_ => Central.BusinessMcp.PublishedBusinessCatalog.Load());
        builder.Services.AddSingleton<RepositoryInterfaces.Diagnostics.ISupportDiagnosticProbe, Central.Diagnostics.SupportDiagnosticProbe>();
        builder.Services.AddScoped<RepositoryInterfaces.Security.Central.IDatacenterAccessReadRepository, Central.Repository.Security.DatacenterAccessReadRepository>();
        builder.Services.AddKeyedScoped<IUnitOfWork>("Central.Datacenter.Write", (sp, _) =>
            new InstrumentedUnitOfWork(new UnitOfWork(new SqlFactory(EnumSqlConections.SqlServer,
                builder.Configuration["MyConfig:WriteConectionString"] ?? "")), sp.GetRequiredService<RepositoryTelemetry>()));
        builder.Services.AddScoped<RepositoryInterfaces.Security.Central.IDatacenterAccessWriteRepository>(sp =>
            new Central.Repository.Security.DatacenterAccessWriteRepository(sp.GetRequiredKeyedService<IUnitOfWork>("Central.Datacenter.Write")));
        builder.Services.AddSingleton<Command.Patterns.FileUpload.UploadTokenHelper>(_ =>
            new(builder.Configuration["UploadTokens:SigningKey"] ?? string.Empty));
        if (!Enum.TryParse<TranscriptionDeliveryProvider>(
                builder.Configuration["CentralTranscription:Provider"] ?? "OpenAI", true, out var provider)
            || !Enum.IsDefined(provider))
            throw new InvalidOperationException("CentralTranscription:Provider deve ser OpenAI, Queue ou Groq.");
        builder.Services.AddSingleton(new CentralTranscriptionOptions
        {
            Provider = provider,
            ApiKey = builder.Configuration["CentralTranscription:ApiKey"] ?? "",
            Model = builder.Configuration["CentralTranscription:Model"] ?? "gpt-transcribe",
            BaseUrl = builder.Configuration["CentralTranscription:BaseUrl"] ?? "https://api.openai.com/v1",
            Groq = new GroqTranscriptionOptions
            {
                ApiKey = builder.Configuration["CentralTranscription:Groq:ApiKey"] ?? "",
                Model = builder.Configuration["CentralTranscription:Groq:Model"] ?? "whisper-large-v3-turbo",
                BaseUrl = builder.Configuration["CentralTranscription:Groq:BaseUrl"] ?? "https://api.groq.com/openai/v1"
            },
            StorageRoot = builder.Configuration["Storage:Providers:Disk:Root"] ?? "/storage",
            FFmpegExecutable = builder.Configuration["CentralTranscription:FFmpegExecutable"] ?? "ffmpeg"
        });
        builder.Services.AddTransient<QueueOutboxDeliveryStrategy>();
        builder.Services.AddHttpClient<OpenAITranscriptionDeliveryStrategy>(client =>
            client.Timeout = Timeout.InfiniteTimeSpan)
            .AddHttpMessageHandler<OperationalHttpTelemetryHandler>();
        builder.Services.AddHttpClient<GroqTranscriptionDeliveryStrategy>(client =>
            client.Timeout = Timeout.InfiniteTimeSpan)
            .AddHttpMessageHandler<OperationalHttpTelemetryHandler>();
        builder.Services.AddScoped<IOutboxDeliveryFactory, TranscriptionDeliveryFactory>();
    }
}
