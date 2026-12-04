using Central.Repository.Diagnostics;
using Command.Patterns.Queue;
using Dominio.Operational;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Shared.InterfacesConcrete.Queue.RabbitMQ;
using Shered.ConcretInterfaces.Queue.RabbitMQ;
using Shered.DB.Connection;

namespace Yeshua.Central.CQRS.Tests.Integration.Api.Smoke.Custon.Support;

// These are opt-in proofs against explicitly identified, existing resources.
// No CREATE/DROP, migrations, topology declarations, service configuration or cleanup.
public sealed class SupportDiagnosticInfrastructureTests
{
    private static string Required(string key) => Environment.GetEnvironmentVariable(key) is { Length: > 0 } value
        ? value : throw new InvalidOperationException("Missing approved integration setting: " + key);
    private static int Number(string key) => int.TryParse(Required(key),out var value) && value>0 ? value : throw new ArgumentException("Invalid integration identity.");

    [ExistingDiagnosticDatabaseFact]
    [Trait("Category","ExistingDiagnosticDatabase")]
    public void Existing_SQL_repository_preserves_actor_scope_bundle_and_all_four_async_records()
    {
        var connection = new SqlConnectionStringBuilder(Required("YESHUA_TEST_SQL"));
        Assert.Equal(Required("YESHUA_DIAGNOSTIC_SQL_SERVER"),connection.DataSource);
        Assert.Equal(Required("YESHUA_DIAGNOSTIC_SQL_DATABASE"),connection.InitialCatalog);
        Assert.False(string.IsNullOrWhiteSpace(connection.InitialCatalog));
        var tenant=Number("YESHUA_DIAGNOSTIC_TEST_TENANT");var user=Number("YESHUA_DIAGNOSTIC_TEST_ACTOR");
        var id=Required("YESHUA_DIAGNOSTIC_TEST_SESSION");var ticket=Required("YESHUA_DIAGNOSTIC_TEST_TICKET");
        Assert.True(Guid.TryParseExact(id,"N",out _));Assert.True(Guid.TryParseExact(ticket,"N",out _));
        using var work=new UnitOfWork(new SqlFactory(EnumSqlConections.SqlServer,connection.ConnectionString));
        var repository=new SupportDiagnosticStore(work);
        var session=repository.Load(id,tenant,user);Assert.NotNull(session);Assert.Equal(ticket,session.ChamadoId);
        Assert.Equal(tenant,session.TenantId);Assert.Equal(user,session.UserId);
        Assert.Contains(repository.ListByTicket(ticket,tenant,user),s=>s.Id==id);
        var bundle=repository.LoadBundle(id,tenant,user);Assert.NotNull(bundle);Assert.Equal(id,bundle.SessionId);
        Assert.Equal(session.PolicyRevision,bundle.PolicyRevision);Assert.NotEmpty(bundle.Coverage);
        Assert.Null(repository.Load(id,tenant+1,user));Assert.Null(repository.LoadBundle(id,tenant,user+1));
        Assert.Empty(repository.ListByTicket(ticket,tenant+1,user));
        var expectedSha=Required("YESHUA_DIAGNOSTIC_EXPECTED_COMMIT");
        Assert.NotEmpty(bundle.Builds);Assert.All(bundle.Builds,b=>Assert.Equal(expectedSha,b.CommitSha));
        UnitOfWork? applicationWork=null;
        try
        {
            if (session.Application!="Central")
            {
                // Explicit target application read connection; never infer/fall back to another database.
                var target=new SqlConnectionStringBuilder(Required("YESHUA_DIAGNOSTIC_APPLICATION_SQL"));
                Assert.Equal(Required("YESHUA_DIAGNOSTIC_APPLICATION_SQL_SERVER"),target.DataSource);
                Assert.Equal(Required("YESHUA_DIAGNOSTIC_APPLICATION_SQL_DATABASE"),target.InitialCatalog);
                applicationWork=new(new SqlFactory(EnumSqlConections.SqlServer,target.ConnectionString));
            }
            var asyncReader=applicationWork??work;
            // Exactly these standard internal tables; no user-controlled SQL identifiers.
            foreach(var table in new[]{"ySaga","ySagaStep","yInbox","yOutbox"})
            {
                var rows=asyncReader.Query<AsyncRow>($"SELECT TOP(20) DiagnosticPolicyRevision Revision,DiagnosticStartedAtUtc Started FROM [{table}] WHERE DiagnosticSessionId=@id AND TenantID=@tenant AND UserId=@user AND Deleted=0",new{id,tenant,user}).ToArray();
                Assert.NotEmpty(rows);Assert.All(rows,r=>{Assert.Equal(session.PolicyRevision,r.Revision);Assert.NotNull(r.Started);});
            }
        }
        finally {applicationWork?.Dispose();}

    }
    public sealed class AsyncRow { public string Revision {get;set;}="";public DateTime? Started {get;set;} }

    [ApprovedDiagnosticBrokerFact]
    [Trait("Category","ApprovedDiagnosticBroker")]
    public async Task Concrete_publisher_and_broker_preserve_diagnostic_identity_on_an_existing_isolated_queue()
    {
        var queue=Required("YESHUA_DIAGNOSTIC_TEST_QUEUE");
        Assert.False(string.IsNullOrWhiteSpace(queue)); // Operator explicitly approves this existing queue and guarantees exclusive use.
        var options=new RabbitMqOptions { HostName=Required("YESHUA_TEST_RABBITMQ_HOST"),Port=Number("YESHUA_TEST_RABBITMQ_PORT"),
            UserName=Required("YESHUA_TEST_RABBITMQ_USER"),Password=Required("YESHUA_TEST_RABBITMQ_PASSWORD"),VirtualHost=Required("YESHUA_TEST_RABBITMQ_VHOST") };
        using var manager=new RabbitMqConnectionManager(Options.Create(options));using var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var connection=await manager.GetConnectionAsync(deadline.Token);
        await using var inspection=await connection.CreateChannelAsync(cancellationToken:deadline.Token);
        var before=await inspection.QueueDeclarePassiveAsync(queue,deadline.Token);
        Assert.Equal(0u,before.MessageCount);Assert.Equal(0u,before.ConsumerCount);
        var now=DateTimeOffset.UtcNow;var request=new DiagnosticRequest(Guid.NewGuid().ToString("N"),Guid.NewGuid().ToString("N"),now);
        using var diagnostic=DiagnosticExecution.Begin(new DiagnosticLease(request,Number("YESHUA_DIAGNOSTIC_TEST_TENANT"),Number("YESHUA_DIAGNOSTIC_TEST_ACTOR"),"Central",now.AddMinutes(1),now.AddSeconds(5),50,"Recording",null,null));
        var identity=new OperationalExecutionIdentity("root-issue89","operation-issue89","execution-issue89",null,request);
        var message=new QueueMessage("SupportDiagnosticTransportProbe",new{Marker="Issue89Synthetic"},identity) {ProcessingScope=Required("YESHUA_DIAGNOSTIC_PROCESSING_SCOPE")};
        Assert.True(await new RabbitMQQueuePublisher(manager).PublishAsync("issue89-test","",queue,message,deadline.Token));
        var delivery=await inspection.BasicGetAsync(queue,false,deadline.Token);
        Assert.NotNull(delivery);
        var delivered=System.Text.Json.JsonSerializer.Deserialize<QueueMessage>(delivery.Body.Span);
        if (delivered?.Id!=message.Id)
        {
            await inspection.BasicNackAsync(delivery.DeliveryTag,false,true,deadline.Token);
            Assert.Fail("Approved queue was not isolated; unexpected envelope requeued without disclosure.");
        }
        try
        {
            Assert.Equal(request,delivered!.Diagnostic);Assert.Equal(identity,delivered.OperationalIdentity);
            Assert.Equal(message.ProcessingScope,delivered.ProcessingScope);
        }
        finally {await inspection.BasicAckAsync(delivery.DeliveryTag,false,deadline.Token);}
        var after=await inspection.QueueDeclarePassiveAsync(queue,deadline.Token);Assert.Equal(0u,after.MessageCount);

    }
}
public sealed class ExistingDiagnosticDatabaseFactAttribute:FactAttribute
{
    public ExistingDiagnosticDatabaseFactAttribute() {if(Environment.GetEnvironmentVariable("YESHUA_DIAGNOSTIC_SQL_APPROVAL")!="approved-existing-session-readonly")
        Skip="Needs exact SQL instance/database, actor/tenant/ticket/session and explicit read-only approval; no migrations.";}
}
public sealed class ApprovedDiagnosticBrokerFactAttribute:FactAttribute
{
    public ApprovedDiagnosticBrokerFactAttribute() {if(Environment.GetEnvironmentVariable("YESHUA_DIAGNOSTIC_BROKER_APPROVAL")!="approved-isolated-existing-queue")
        Skip="Needs explicitly approved existing isolated test queue and broker credentials; publishes/consumes one synthetic envelope; creates no topology.";}
}
