using Aplication.Interfaces.Services;
using Command.Patterns.Command;
using Dominio.Interfaces;
using Dominio.Operational;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RepositoryInterfaces.Patterns.Command;
using Shared.ModuleTransport;
using Shared.Operational;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Yeshua.CQRS.Infrastructure.Shared.Tests;

[TestClass]
public sealed class DiagnosticHttpEdgeTests
{
    [TestMethod]
    public async Task Header_is_not_authorization_and_normal_requests_do_not_refresh()
    {
        await using var f = await Fixture.Create();
        using var normal = await f.Call(marked: false);
        Assert.AreEqual(HttpStatusCode.OK, normal.StatusCode); Assert.AreEqual(0, f.Source.Calls);
        using var anonymous = await f.Call(token: null);
        Assert.AreEqual(HttpStatusCode.Unauthorized, anonymous.StatusCode); Assert.AreEqual(0, f.Source.Calls);
        using var alienApp = await f.Call(token: "alien");
        Assert.AreEqual(HttpStatusCode.Forbidden, alienApp.StatusCode); Assert.AreEqual(0, f.Source.Calls);
        using var otherActor = await f.Call(token: "other");
        Assert.AreEqual(HttpStatusCode.OK, otherActor.StatusCode);
        Assert.AreEqual("false", otherActor.Headers.GetValues(DiagnosticHeaders.Applied).Single());
    }

    [TestMethod]
    public async Task Valid_session_applies_d2_to_the_real_receiver_and_failure_preserves_business_result()
    {
        await using var f = await Fixture.Create();
        using var response = await f.Call();
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("true", response.Headers.GetValues(DiagnosticHeaders.Applied).Single());
        Assert.AreEqual(32, response.Headers.GetValues("X-Yeshua-Trace-Id").Single().Length);
        Assert.AreEqual(1, f.Source.Calls);
        Assert.IsTrue(f.Sink.Payloads.Any(payload => payload.Contains(f.Request.SessionId)));
        Assert.IsFalse(f.Sink.Payloads.Any(payload => payload.Contains("SECRET")));
        f.Source.Fail = true;
        using var differentRevision = await f.Call(revision: Guid.NewGuid().ToString("N"));
        Assert.AreEqual(HttpStatusCode.OK, differentRevision.StatusCode);
        Assert.AreEqual("false", differentRevision.Headers.GetValues(DiagnosticHeaders.Applied).Single());
        Assert.IsTrue((await differentRevision.Content.ReadAsStringAsync()).Contains("17"));
    }

    [TestMethod]
    public async Task Readiness_requires_a_signed_module_request_and_recent_worker_capability()
    {
        await using var f = await Fixture.Create();
        using var unsigned = await f.Client.PostAsJsonAsync("yapi/operational/diagnostics/ready", f.Query);
        Assert.AreEqual(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        using var signed = f.SignedClient(rewriteGateway: true);
        async Task<DiagnosticReadinessReceipt?> Probe()
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(f.Client.BaseAddress!, "apps/central/yapi/operational/diagnostics/ready"))
            { Content = JsonContent.Create(f.Query, DiagnosticTransportJson.Default.DiagnosticPolicyQuery) };
            request.Options.Set(YeshuaModuleAuthenticationHeaders.SignaturePath, "/yapi/operational/diagnostics/ready");
            request.Headers.Add(YeshuaModuleAuthenticationHeaders.MessageId, Guid.NewGuid().ToString("N"));
            using var response = await signed.SendAsync(request); Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            return await response.Content.ReadFromJsonAsync(DiagnosticTransportJson.Default.DiagnosticReadinessReceipt);
        }
        var before = await Probe(); Assert.IsTrue(before!.Api); Assert.IsFalse(before.Worker);
        using var heartbeat = new HttpRequestMessage(HttpMethod.Get, new Uri(f.Client.BaseAddress!, "yapi/operational/logging-policy"))
        { Content = new StringContent(f.Request.SessionId + "." + f.Request.PolicyRevision + "." + DateTimeOffset.UtcNow.ToUnixTimeSeconds()) };
        heartbeat.Headers.Add(YeshuaModuleAuthenticationHeaders.MessageId, Guid.NewGuid().ToString("N"));
        heartbeat.Headers.Add(DiagnosticHeaders.Worker, "v1");
        using var observed = await signed.SendAsync(heartbeat); Assert.AreEqual(HttpStatusCode.OK, observed.StatusCode);
        var after = await Probe(); Assert.IsTrue(after!.Api); Assert.IsTrue(after.Worker);
    }

    [TestMethod]
    public async Task Console_only_capture_does_not_claim_pipeline_readiness_even_with_a_valid_policy()
    {
        await using var f = await Fixture.Create(exportReady: false);
        using var signed = f.SignedClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(f.Client.BaseAddress!, "yapi/operational/diagnostics/ready"))
        { Content = JsonContent.Create(f.Query, DiagnosticTransportJson.Default.DiagnosticPolicyQuery) };
        request.Headers.Add(YeshuaModuleAuthenticationHeaders.MessageId, Guid.NewGuid().ToString("N"));
        using var response = await signed.SendAsync(request); Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        var receipt = await response.Content.ReadFromJsonAsync(DiagnosticTransportJson.Default.DiagnosticReadinessReceipt);
        Assert.IsFalse(receipt!.Api); Assert.IsFalse(receipt.Worker); Assert.AreEqual(1, f.Source.Calls);
    }

    private sealed class Fixture : IAsyncDisposable
    {
        public readonly DiagnosticRequest Request = new(Guid.NewGuid().ToString("N"), Guid.NewGuid().ToString("N"), DateTimeOffset.UtcNow);
        public readonly Source Source = new(); public readonly Sink Sink = new();
        public readonly YeshuaModuleAuthenticationSettings Authentication = new("Central", "synthetic-module-key-for-tests-only", 300, 1);
        public WebApplication App = default!; public HttpClient Client = default!;
        private readonly ActivityListener listener = new() { ShouldListenTo = source => source.Name == OperationalActivity.SourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData };
        public DiagnosticPolicyQuery Query => new(Request, 2, 7, "Central", "Test", new string('c', 32), false, "1.0.0", "fixture");
        public static async Task<Fixture> Create(bool exportReady = true)
        {
            var f = new Fixture(); ActivitySource.AddActivityListener(f.listener); f.Source.Expected = f.Request;
            var builder = WebApplication.CreateSlimBuilder(); builder.Logging.ClearProviders();
            builder.WebHost.UseUrls("http://127.0.0.1:0");
            builder.Services.AddAuthentication("fixture").AddScheme<AuthenticationSchemeOptions, FixtureAuthentication>("fixture", _ => { });
            builder.Services.AddAuthorization(options => options.DefaultPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser().RequireClaim("application", "Central").Build());
            builder.Services.AddHttpContextAccessor(); builder.Services.AddSingleton(TimeProvider.System);
            builder.Services.AddSingleton(f.Authentication);
            builder.Services.AddSingleton(new OperationalTelemetryExportSettings(exportReady ? OperationalTelemetryExportMode.Otlp : OperationalTelemetryExportMode.ConsoleJsonl, exportReady ? new Uri("http://127.0.0.1:4317") : null));
            builder.Services.AddSingleton<IYeshuaModuleRequestAuthenticator, YeshuaModuleRequestAuthenticator>();
            builder.Services.AddSingleton<IRuntimeIdentityProvider, Identity>();
            builder.Services.AddSingleton<IDiagnosticPolicySource>(f.Source);
            builder.Services.AddSingleton<IDiagnosticPolicyInstaller, Installer>();
            builder.Services.AddSingleton<IDiagnosticPolicyUpdater, DiagnosticPolicyUpdater>();
            builder.Services.AddSingleton<DiagnosticWorkerReadiness>();
            builder.Services.AddSingleton<IStartupFilter, DiagnosticHttpStartupFilter>();
            builder.Services.AddScoped<IExecutionContext, Context>();
            builder.Services.AddSingleton<Dominio.Interfaces.ILogger>(new Shered.Logger.Logger(new Policy(), f.Sink, new Identity()));
            builder.Services.AddScoped<Receiver>();
            f.App = builder.Build(); f.App.UseAuthentication(); f.App.UseAuthorization();
            f.App.MapPost("/business", async (Receiver receiver) => Results.Ok(await receiver.ExecuteAsync(new DiagnosticCommand("SECRET_PAYLOAD")))).RequireAuthorization();
            f.App.MapGet("/yapi/operational/logging-policy", () => Results.Ok(new { baseline = true })).AllowAnonymous();
            f.App.MapYeshuaDiagnosticReadiness(requiresWorker: true);
            await f.App.StartAsync();
            var address = f.App.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
            f.Client = new HttpClient { BaseAddress = new Uri(address + "/") }; return f;
        }
        public Task<HttpResponseMessage> Call(bool marked = true, string? token = "own", string? revision = null)
        {
            var message = new HttpRequestMessage(HttpMethod.Post, "business");
            if (token is not null) message.Headers.Authorization = new("Bearer", token);
            if (marked) { message.Headers.Add(DiagnosticHeaders.Session, Request.SessionId); message.Headers.Add(DiagnosticHeaders.Revision, revision ?? Request.PolicyRevision); }
            return Client.SendAsync(message);
        }
        public HttpClient SignedClient(bool rewriteGateway = false) => new(new YeshuaModuleAuthenticationHandler(Authentication, TimeProvider.System)
        { InnerHandler = rewriteGateway ? new Gateway { InnerHandler = new HttpClientHandler() } : new HttpClientHandler() });
        public async ValueTask DisposeAsync() { Client.Dispose(); await App.DisposeAsync(); listener.Dispose(); }
    }
    private sealed class Gateway : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        { if (request.RequestUri!.AbsolutePath.StartsWith("/apps/central/")) request.RequestUri = new Uri(request.RequestUri.GetLeftPart(UriPartial.Authority) + request.RequestUri.PathAndQuery[13..]);
            return base.SendAsync(request, token); }
    }
    private sealed class Source : IDiagnosticPolicySource
    {
        public int Calls; public bool Fail; public DiagnosticRequest Expected = default!;
        public Task<DiagnosticLease?> FetchAsync(DiagnosticRequest request, int tenant, int user, bool continuation, CancellationToken token)
        {
            Interlocked.Increment(ref Calls); if (Fail) throw new HttpRequestException("SECRET_PROVIDER_FAILURE");
            return Task.FromResult<DiagnosticLease?>(tenant != 2 || user != 7 || request.SessionId != Expected.SessionId || request.PolicyRevision != Expected.PolicyRevision
                ? null : new(Expected, 2, 7, "Central", Expected.StartedAtUtc.AddMinutes(1), DateTimeOffset.UtcNow.AddSeconds(5), 50, "Recording", null, null));
        }
    }
    private sealed class Installer : IDiagnosticPolicyInstaller { public void Install(DiagnosticLease lease) { } }
    private sealed class Identity : IRuntimeIdentityProvider { public RuntimeIdentity Current { get; } = new("Central", "Test", "1.0.0", "fixture", null); }
    private sealed class Policy : IOperationalTelemetryPolicy
    {
        public OperationalTelemetryDecision Evaluate(string component, string? operation, string? entity, string? recordId) =>
            DiagnosticExecution.Current is { } lease ? new(true, "Information", "D2", lease.Request.SessionId, [], lease.TenantId, lease.UserId) : new(false, "None", "D0");
    }
    private sealed class Sink : IOperationalLogSink
    {
        public readonly ConcurrentQueue<string> Payloads = new();
        public void Write(string level, string category, ReadOnlySpan<byte> payload) => Payloads.Enqueue(System.Text.Encoding.UTF8.GetString(payload));
    }
    private sealed record DiagnosticCommand(string Secret) : ICommand;
    private sealed class Receiver(Dominio.Interfaces.ILogger logger, IExecutionContext context) : ReciverBase<DiagnosticCommand, int>(logger, context)
    { protected override Task<State<int>> ActionAsync(DiagnosticCommand command, CancellationToken token) => Task.FromResult(Success("OK", 17)); }
    private sealed class Context(IHttpContextAccessor http) : IExecutionContext
    {
        private readonly OperationalExecutionIdentityState identity = new();
        public int TenantID => 2;
        public int UserId => int.Parse(http.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        public IEnumerable<Claim> Claims => http.HttpContext!.User.Claims;
        public string TraceId => http.HttpContext!.TraceIdentifier;
        public ExecutionOrigin Origem => ExecutionOrigin.Http; public string ProcessingScope => "Test";
        public OperationalExecutionIdentity OperationalIdentity => identity.Current;
        public bool TryGetOperationalIdentity(out OperationalExecutionIdentity value) => identity.TryGetCurrent(out value);
        public IDisposable BeginOperationalExecution(string operation, string? operationId = null, string? causationId = null) => identity.Begin(operation, operationId, causationId);
        public void SetTenantId(int id) { } public void SetUserId(int id) { } public void SetTraceId(string id) { } public void SetOrigem(ExecutionOrigin origin) { }
    }
    private sealed class FixtureAuthentication(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var token = Request.Headers.Authorization.ToString();
            if (token.Length == 0) return Task.FromResult(AuthenticateResult.NoResult());
            var user = token.EndsWith("other") ? "8" : "7"; var application = token.EndsWith("alien") ? "Clinica" : "Central";
            var identity = new ClaimsIdentity([new(ClaimTypes.NameIdentifier, user), new("tenantId", "2"), new("application", application)], Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(new(new ClaimsPrincipal(identity), Scheme.Name)));
        }
    }
}
