using Central.BusinessMcp;
using Central.Diagnostics;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using RepositoryInterfaces.Diagnostics;
using Shared.ModuleTransport;
using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Yeshua.Central.CQRS.Tests.Integration.Api.Smoke.Custon.Support;

public sealed class SupportDiagnosticProbeTests
{
    internal static readonly string Trace = new('a',32);
    internal static SupportDiagnosticSession Session() => new() { Id=new string('b',32),ChamadoId=new string('c',32),TenantId=2,UserId=7,
        Application="Central",PolicyRevision=new string('d',32),StartedAtUtc=DateTimeOffset.UtcNow.AddMinutes(-1),ExpiresAtUtc=DateTimeOffset.UtcNow };
    internal static SupportDiagnosticProbe Create(HttpMessageHandler handler, TimeSpan? timeout=null, string? address=null)
    {
        using var json=JsonDocument.Parse("{\"openapi\":\"3.0.1\",\"paths\":{}}");
        var catalog=new TrustedBusinessCatalog([new("Central",new Uri("https://app.example/apps/central/"),json.RootElement,[])]);
        var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?> {
            ["SupportDiagnostics:LokiBaseUrl"]=address??"http://pipeline.example/",
            ["SupportDiagnostics:TempoBaseUrl"]=address??"http://pipeline.example/" }).Build();
        return new(catalog,new("Central","synthetic-key-not-a-secret",300,7),TimeProvider.System,config,
            new Handler(_=>new(HttpStatusCode.ServiceUnavailable)),handler,timeout??TimeSpan.FromSeconds(5));
    }
    internal static string Logs(SupportDiagnosticSession s,int tenant=2) => JsonSerializer.Serialize(new {
        status="success",data=new { resultType="streams",result=new[] {new {stream=new {service_name="Central"},values=new[] {
            new[] {"1",JsonSerializer.Serialize(new { Application="Central",Data=new { DiagnosticSessionId=s.Id,DiagnosticPolicyRevision=s.PolicyRevision,TenantId=tenant,UserId=7,
                TraceId=Trace,RootOperationId="root",OperationId="operation",ExecutionId="execution",Payload="SECRET_NEVER_COPY" }})} }}}}});
    internal static string Spans(SupportDiagnosticSession s,int tenant=2) => JsonSerializer.Serialize(new {batches=new[] {
        new {resource=new {attributes=new[] {new {key="service.name",value=new {stringValue="Central"}}}},scopeSpans=new[] {new {spans=new[] {
            new {traceId=Convert.ToBase64String(Convert.FromHexString(Trace)),attributes=new[] {
                new {key="yeshua.diagnostic_session_id",value=new {stringValue=s.Id}},new {key="yeshua.diagnostic_policy_revision",value=new {stringValue=s.PolicyRevision}},new {key="yeshua.tenant_id",value=new {stringValue=tenant.ToString()}},
                new {key="enduser.id",value=new {stringValue="7"}},new {key="yeshua.root_operation_id",value=new {stringValue="root"}},
                new {key="yeshua.operation_id",value=new {stringValue="operation"}},new {key="yeshua.execution_id",value=new {stringValue="execution"}},
                new {key="secret",value=new {stringValue="SECRET_NEVER_COPY"}} }}}}}}}});
    internal static HttpResponseMessage Json(string text) => new(HttpStatusCode.OK) {Content=new StringContent(text,Encoding.UTF8,"application/json")};

    [Fact]
    public async Task Concrete_client_validates_spans_and_log_envelopes_and_discards_all_payloads()
    {
        var session=Session();var paths=new List<string>();
        using var probe=Create(new Handler(request=> {
            paths.Add(request.RequestUri!.PathAndQuery);Assert.Contains("application/json",request.Headers.Accept.ToString());
            return Json(request.RequestUri.AbsolutePath.Contains("query_range")?Logs(session):
                request.RequestUri.AbsolutePath.Contains("search")?"{\"traces\":[{\"traceID\":\""+Trace+"\"}]}":Spans(session)); }));
        var summary=await probe.SummarizeAsync(session,"scoped-loki","scoped-tempo",default);
        Assert.Empty(summary.Gaps);Assert.Equal(1,summary.LogCount);Assert.Equal(Trace,Assert.Single(summary.TraceIds));
        Assert.Equal(Assert.Single(summary.LogCorrelations),Assert.Single(summary.TraceCorrelations));
        Assert.Contains(paths,p=>p.Contains("query=scoped-loki"));Assert.Contains(paths,p=>p.StartsWith("/api/traces/"));
        Assert.DoesNotContain("SECRET",JsonSerializer.Serialize(summary));
    }

    [Fact]
    public async Task Query_results_from_another_tenant_are_not_accepted_as_evidence()
    {
        var session=Session();
        using var probe=Create(new Handler(request=>Json(request.RequestUri!.AbsolutePath.Contains("query_range")?Logs(session,3):
            request.RequestUri.AbsolutePath.Contains("search")?"{\"traces\":[{\"traceID\":\""+Trace+"\"}]}":Spans(session,3))));
        var summary=await probe.SummarizeAsync(session,"loki","tempo",default);
        Assert.Empty(summary.LogCorrelations);Assert.Empty(summary.TraceCorrelations);Assert.Empty(summary.TraceIds);Assert.NotEmpty(summary.Gaps);
        Assert.Equal(0,summary.LogCount);Assert.DoesNotContain(Trace,JsonSerializer.Serialize(summary));
    }

    [Fact]
    public async Task Concrete_http_transport_bounds_a_body_that_stalls_after_successful_headers()
    {
        var builder=WebApplication.CreateBuilder();builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
        await using var app=builder.Build();
        app.MapGet("/loki/api/v1/query_range",async http=> {
            http.Response.ContentType="application/json";
            await http.Response.StartAsync();await http.Response.Body.FlushAsync();
            try {await Task.Delay(TimeSpan.FromSeconds(10),http.RequestAborted);} catch(OperationCanceledException) {} });
        app.MapGet("/api/search",()=>Microsoft.AspNetCore.Http.Results.Json(new {traces=Array.Empty<object>()}));
        await app.StartAsync();
        var address=app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        using var probe=Create(new HttpClientHandler(),TimeSpan.FromMilliseconds(150),address);
        var watch=Stopwatch.StartNew();var summary=await probe.SummarizeAsync(Session(),"loki","tempo",CancellationToken.None);
        Assert.True(watch.Elapsed<TimeSpan.FromSeconds(3),watch.Elapsed.ToString());
        Assert.Contains(summary.Gaps,g=>g.Contains("Loki"));await app.StopAsync();
    }

    [Theory]
    [InlineData("malformed")]
    [InlineData("oversized")]
    [InlineData("failure")]
    public async Task Unavailable_malformed_and_oversized_responses_are_explicit_gaps(string failure)
    {
        using var probe=Create(new Handler(_=>failure=="failure"?new(HttpStatusCode.ServiceUnavailable):
            Json(failure=="oversized"?new string('x',2_000_001):"{bad")));
        var summary=await probe.SummarizeAsync(Session(),"loki","tempo",default);
        Assert.Null(summary.LogCount);Assert.Empty(summary.TraceIds);Assert.Equal(2,summary.Gaps.Length);
    }
    [ReadOnlyPipelineFact]
    [Trait("Category","ReadOnlyPipeline")]
    public async Task Existing_Loki_and_Tempo_accept_actor_scoped_queries_without_inserting_data()
    {
        var session=Session();session.Id=Guid.NewGuid().ToString("N");
        var address=Environment.GetEnvironmentVariable("YESHUA_DIAGNOSTIC_READONLY_PIPELINE_URL")??"http://yeshua-observability:3100/";
        using var json=JsonDocument.Parse("{\"openapi\":\"3.0.1\",\"paths\":{}}");
        var catalog=new TrustedBusinessCatalog([new("Central",new Uri("https://app.example/apps/central/"),json.RootElement,[])]);
        var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?> {
            ["SupportDiagnostics:LokiBaseUrl"]=address,
            ["SupportDiagnostics:TempoBaseUrl"]=Environment.GetEnvironmentVariable("YESHUA_DIAGNOSTIC_READONLY_TEMPO_URL")??"http://yeshua-observability:3200/" }).Build();
        using var probe=new SupportDiagnosticProbe(catalog,new("Central","synthetic",300,7),TimeProvider.System,config);
        var loki="{service_name=\"Central\"} | json diagnostic_session=\"Data.DiagnosticSessionId\", tenant=\"Data.TenantId\", actor=\"Data.UserId\" | diagnostic_session=\""+session.Id+"\" | tenant=\"2\" | actor=\"7\"";
        var tempo="{ span.yeshua.diagnostic_session_id = \""+session.Id+"\" && span.yeshua.tenant_id = 2 && span.enduser.id = 7 }";
        var summary=await probe.SummarizeAsync(session,loki,tempo,default);
        Assert.Equal(0,summary.LogCount);Assert.Empty(summary.TraceIds);
        Assert.DoesNotContain(summary.Gaps,g=>g.Contains("nao confirmou"));
    }
    [Fact]
    public async Task An_async_admission_without_terminal_evidence_is_never_silently_complete()
    {
        var session=Session();
        var log=JsonSerializer.Serialize(new {Application="Central",Category="Outbox",Data=new {
            DiagnosticSessionId=session.Id,DiagnosticPolicyRevision=session.PolicyRevision,TenantId=2,UserId=7,
            Phase="Stored",MessageId="message-1",TraceId=Trace,RootOperationId="root",OperationId="operation",ExecutionId="execution" }});
        var response=JsonSerializer.Serialize(new {status="success",data=new {resultType="streams",result=new[] {new { values=new[] {new[]{"1",log}}}}}});
        using var probe=Create(new Handler(request=>Json(request.RequestUri!.AbsolutePath.Contains("query_range")?response:
            request.RequestUri.AbsolutePath.Contains("search")?"{\"traces\":[{\"traceID\":\""+Trace+"\"}]}":Spans(session))));
        var summary=await probe.SummarizeAsync(session,"loki","tempo",default);
        Assert.Single(summary.TraceIds);Assert.Contains(summary.Gaps,g=>g.Contains("continuidade assincrona admitida"));
    }
    internal sealed class Handler(Func<HttpRequestMessage,HttpResponseMessage> send):HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token) => Task.FromResult(send(request));
    }
}

public sealed class ReadOnlyPipelineFactAttribute : FactAttribute
{
    public ReadOnlyPipelineFactAttribute() { if (Environment.GetEnvironmentVariable("YESHUA_DIAGNOSTIC_READONLY_PIPELINE") != "1")
        Skip="Requires explicit YESHUA_DIAGNOSTIC_READONLY_PIPELINE=1; performs only scoped GET queries against existing Loki/Tempo."; }
}
