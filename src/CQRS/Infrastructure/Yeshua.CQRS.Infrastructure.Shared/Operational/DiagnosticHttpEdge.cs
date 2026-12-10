// <operational-spec>
// standard: OPERATIONAL_SUPPORT_ADOPTION_STANDARD
// gates: G7
// depths: D2
// severities: Information,Warning,Error
// modes: notApplicable
// dataClassification: SafeMetadata,IdentifierOnly,NeverCapture
// identities: Application,TenantId,UserId,DiagnosticSessionId,PolicyRevision,TraceId,RootOperationId,OperationId,ExecutionId
// technicalOutcomes: Success,Failure
// businessOutcomes: notApplicable
// evidence: docs/operational/evidencias/issue-89/VALIDATION.md
// </operational-spec>

using Aplication.Interfaces.Services;
using Dominio.Operational;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.ModuleTransport;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Collections.Concurrent;

namespace Shared.Operational;

public static class DiagnosticHeaders
{
    public const string Session = "X-Yeshua-Diagnostic-Session";
    public const string Revision = "X-Yeshua-Diagnostic-Revision";
    public const string Applied = "X-Yeshua-Diagnostic-Applied";
    public const string Worker = "X-Yeshua-Diagnostic-Worker";
}

public sealed class DiagnosticWorkerReadiness(TimeProvider clock)
{
    private static readonly object VerifiedWorkerRequest = new();
    private readonly ConcurrentDictionary<string, (string Revision, DateTimeOffset ValidatedAt)> revisions = new();
    public void Observe(HttpContext http, string acknowledgements)
    {
        http.Items[VerifiedWorkerRequest] = true;
        foreach (var encoded in acknowledgements.Split(',', StringSplitOptions.RemoveEmptyEntries).Take(8))
        {
            var fields = encoded.Split('.');
            if (fields.Length != 3 || !Guid.TryParseExact(fields[0], "N", out _) || !Guid.TryParseExact(fields[1], "N", out _) ||
                !long.TryParse(fields[2], out var seconds) || seconds <= 0 || seconds > 253402300799) continue;
            var validated = DateTimeOffset.FromUnixTimeSeconds(seconds);
            if (validated > clock.GetUtcNow().AddSeconds(5) || validated < clock.GetUtcNow().AddSeconds(-90)) continue;
            if (revisions.Count >= 256)
                foreach (var stale in revisions.Where(pair => pair.Value.ValidatedAt < clock.GetUtcNow().AddSeconds(-90)).Select(pair => pair.Key))
                    revisions.TryRemove(stale, out _);
            if (revisions.Count < 256 || revisions.ContainsKey(fields[0])) revisions[fields[0]] = (fields[1], validated);
        }
    }
    public static bool IsVerifiedWorkerRequest(HttpContext http) => http.Items.ContainsKey(VerifiedWorkerRequest);
    public bool ReadyFor(string sessionId, string revision) => revisions.TryGetValue(sessionId, out var acknowledgement) &&
        acknowledgement.Revision == revision && acknowledgement.ValidatedAt >= clock.GetUtcNow().AddSeconds(-90);
}

public static class DiagnosticModuleRequest
{
    public static async Task<string?> ReadAsync(HttpContext context, IYeshuaModuleRequestAuthenticator authenticator,
        string? expectedSource = null)
    {
        try
        {
            if (context.Request.ContentLength > 8192) return null;
            using var buffer = new MemoryStream();
            var chunk = new byte[1024];
            while (true)
            {
                var read = await context.Request.Body.ReadAsync(chunk, context.RequestAborted);
                if (read == 0) break;
                if (buffer.Length + read > 8192) return null;
                buffer.Write(chunk, 0, read);
            }
            var body = Encoding.UTF8.GetString(buffer.ToArray());
            var headers = context.Request.Headers;
            var result = authenticator.Authenticate(context.Request.Method,
                context.Request.PathBase + context.Request.Path + context.Request.QueryString,
                headers[YeshuaModuleAuthenticationHeaders.SourceModule].ToString(),
                headers[YeshuaModuleAuthenticationHeaders.MessageId].ToString(),
                headers[YeshuaModuleAuthenticationHeaders.Timestamp].ToString(),
                headers[YeshuaModuleAuthenticationHeaders.Signature].ToString(), body);
            return result.Succeeded && (expectedSource is null || result.SourceModule == expectedSource) ? body : null;
        }
        catch { return null; }
    }
}

public sealed class DiagnosticHttpStartupFilter : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.Use(async (http, invoke) =>
        {
            // No DI resolution, authentication, clock, payload or network on this path.
            if (!http.Request.Headers.ContainsKey(DiagnosticHeaders.Session) &&
                !http.Request.Headers.ContainsKey(DiagnosticHeaders.Worker))
            {
                await invoke(); return;
            }
            if (http.Request.Method == "GET" && http.Request.Path == "/yapi/operational/logging-policy" &&
                http.Request.Headers[DiagnosticHeaders.Worker] == "v1")
            {
                var services = http.RequestServices;
                var appName = services.GetRequiredService<IRuntimeIdentityProvider>().Current.Application;
                var acknowledgements = await DiagnosticModuleRequest.ReadAsync(http,
                    services.GetRequiredService<IYeshuaModuleRequestAuthenticator>(), appName);
                if (acknowledgements is not null)
                    services.GetRequiredService<DiagnosticWorkerReadiness>().Observe(http, acknowledgements);
                await invoke(); return;
            }
            DiagnosticLease? lease = null;
            try
            {
                var authenticated = await http.AuthenticateAsync();
                if (authenticated.Succeeded && authenticated.Principal is { } principal)
                {
                    var policies = http.RequestServices.GetRequiredService<IAuthorizationPolicyProvider>();
                    var authorized = await http.RequestServices.GetRequiredService<IAuthorizationService>()
                        .AuthorizeAsync(principal, http, await policies.GetDefaultPolicyAsync());
                    var session = http.Request.Headers[DiagnosticHeaders.Session].ToString();
                    var revision = http.Request.Headers[DiagnosticHeaders.Revision].ToString();
                    if (authorized.Succeeded && session.Length == 32 && revision.Length == 32 &&
                        int.TryParse(principal.FindFirst("tenantId")?.Value, out var tenant) &&
                        int.TryParse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? principal.FindFirst("nameid")?.Value, out var user))
                        lease = await http.RequestServices.GetRequiredService<IDiagnosticPolicyUpdater>()
                            .EnsureAsync(new(session, revision, DateTimeOffset.UtcNow), tenant, user, false, http.RequestAborted);
                }
            }
            catch { /* Best effort capture; authorization still belongs to the endpoint. */ }
            http.Response.Headers[DiagnosticHeaders.Applied] = lease is null ? "false" : "true";
            using var scope = DiagnosticExecution.Begin(lease);
            if (lease is not null) http.Response.OnStarting(() =>
            {
                http.Response.Headers[DiagnosticHeaders.Applied] = DiagnosticExecution.Applied ? "true" : "false";
                var evidence = DiagnosticExecution.Correlations;
                if (evidence.TraceId is not null) http.Response.Headers["X-Yeshua-Trace-Id"] = evidence.TraceId;
                if (evidence.Identity.RootOperationId is not null) http.Response.Headers[OperationalExecutionHeaders.RootOperationId] = evidence.Identity.RootOperationId;
                if (evidence.Identity.OperationId is not null) http.Response.Headers[OperationalExecutionHeaders.OperationId] = evidence.Identity.OperationId;
                if (evidence.Identity.ExecutionId is not null) http.Response.Headers[OperationalExecutionHeaders.ExecutionId] = evidence.Identity.ExecutionId;
                return Task.CompletedTask;
            });
            await invoke();
        });
        next(app);
    };
}

public static class DiagnosticRegistration
{
    public static void MapYeshuaDiagnosticReadiness(this WebApplication app, bool requiresWorker)
    {
        app.MapPost("/yapi/operational/diagnostics/ready", async (HttpContext http,
            IYeshuaModuleRequestAuthenticator authenticator, IDiagnosticPolicyUpdater updater,
            IRuntimeIdentityProvider identity, DiagnosticWorkerReadiness workers,
            [Microsoft.AspNetCore.Mvc.FromServices] OperationalTelemetryExportSettings exportSettings) =>
        {
            var body = await DiagnosticModuleRequest.ReadAsync(http, authenticator, "Central");
            if (body is null) return Results.Unauthorized();
            try
            {
                var query = JsonSerializer.Deserialize(body, DiagnosticTransportJson.Default.DiagnosticPolicyQuery);
                var runtime = identity.Current;
                if (query is null || query.Application != runtime.Application) return Results.BadRequest();
                var lease = await updater.EnsureAsync(query.Request, query.TenantId, query.UserId, false, http.RequestAborted);
                return Results.Json(new DiagnosticReadinessReceipt(lease is not null && exportSettings.Mode == OperationalTelemetryExportMode.Otlp && exportSettings.OtlpEndpoint is not null,
                    !requiresWorker || workers.ReadyFor(query.Request.SessionId, query.Request.PolicyRevision),
                    runtime.Application, runtime.Version, runtime.CommitSha), DiagnosticTransportJson.Default.DiagnosticReadinessReceipt);
            }
            catch { return Results.BadRequest(); }
        }).AllowAnonymous(); // A verified module signature is required inside the edge.
    }

    public static IServiceCollection AddYeshuaDiagnosticUpdates(this IServiceCollection services, bool httpEdge)
    {
        services.AddSingleton<IDiagnosticPolicySource, DiagnosticPolicyHttpSource>();
        services.AddSingleton<IDiagnosticPolicyUpdater, DiagnosticPolicyUpdater>();
        services.AddSingleton<DiagnosticWorkerReadiness>();
        if (httpEdge) services.AddSingleton<IStartupFilter, DiagnosticHttpStartupFilter>();
        return services;
    }
}
