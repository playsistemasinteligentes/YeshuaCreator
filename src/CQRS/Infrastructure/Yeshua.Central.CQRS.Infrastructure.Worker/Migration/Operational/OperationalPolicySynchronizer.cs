// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeInfrastructureOperationalControlSynchronizerMigration
// </yeshua>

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

using Shared.Operational;
using Aplication.Interfaces.Services;
using Dominio.Operational;
using Shared.ModuleTransport;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Yeshua.Generated.OperationalControl;

public sealed class OperationalPolicySynchronizer : BackgroundService
{
    private readonly OperationalLoggingPolicyState _state;
    private readonly HttpClient _httpClient;
    private readonly string _endpoint;
    private readonly TimeSpan _refreshInterval;
    private readonly bool _enabled;
    private bool _applicationApiAvailable = true;
    private readonly bool _diagnosticCapable;
    private readonly bool _diagnosticExportReady;
    private readonly IDiagnosticPolicyUpdater _diagnosticUpdater;
    private readonly TimeProvider _clock;
    private string _diagnosticAcknowledgements = "";

    public OperationalPolicySynchronizer(
        OperationalLoggingPolicyState state,
        IConfiguration configuration,
        YeshuaModuleAuthenticationSettings authentication, TimeProvider clock, IDiagnosticPolicyUpdater diagnosticUpdater,
        OperationalTelemetryExportSettings exportSettings)
    {
        _state = state;
        _diagnosticUpdater = diagnosticUpdater;
        _diagnosticExportReady = exportSettings.Mode == OperationalTelemetryExportMode.Otlp && exportSettings.OtlpEndpoint is not null;
        _clock = clock;
        _endpoint = configuration["OperationalControl:ApplicationApiBaseUrl"] is { Length: > 0 } baseUrl
            ? $"{baseUrl.TrimEnd('/')}/yapi/operational/logging-policy"
            : "http://localhost:7214/yapi/operational/logging-policy";
        _enabled = !bool.TryParse(
                configuration["OperationalControl:Enabled"],
                out var enabled) || enabled;
        _refreshInterval = TimeSpan.FromSeconds(
            int.TryParse(configuration["OperationalControl:RefreshSeconds"], out var seconds)
                ? Math.Max(5, seconds)
                : 30);
        _diagnosticCapable = authentication.CanSign &&
            !string.IsNullOrWhiteSpace(configuration["OperationalControl:DiagnosticAuthorityBaseUrl"]);
        _httpClient = _diagnosticCapable
            ? new HttpClient(new YeshuaModuleAuthenticationHandler(authentication, clock)
                { InnerHandler = new HttpClientHandler { AllowAutoRedirect = false } })
                { Timeout = TimeSpan.FromSeconds(5) }
            : new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_enabled)
            return;

        while (!stoppingToken.IsCancellationRequested)
        {
            await RefreshAsync(stoppingToken);
            await Task.Delay(_refreshInterval, stoppingToken);
        }
    }

    private async Task RefreshAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, _endpoint);
            if (_diagnosticCapable && _diagnosticAcknowledgements.Length > 0)
                request.Content = new StringContent(_diagnosticAcknowledgements);
            if (_diagnosticCapable)
            {
                request.Headers.Add(YeshuaModuleAuthenticationHeaders.MessageId, Guid.NewGuid().ToString("N"));
                request.Headers.Add(DiagnosticHeaders.Worker, "v1");
                request.Options.Set(YeshuaModuleAuthenticationHeaders.SignaturePath,
                    "/yapi/operational/logging-policy");
            }
            using var response = await _httpClient.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                MarkApplicationApiUnavailable(
                    $"Application API returned HTTP {(int)response.StatusCode}.");
                return;
            }

            var policy = await response.Content.ReadFromJsonAsync(
                OperationalLoggingJsonContext.Default.OperationalLoggingPolicy,
                cancellationToken);
            if (policy is null)
            {
                MarkApplicationApiUnavailable("Application API returned an empty policy.");
                return;
            }

            _state.Replace(policy);
            if (_diagnosticCapable && _diagnosticExportReady)
            {
                var acknowledgements = new List<string>();
                foreach (var target in policy.Targets.Where(target => target.RequireExplicitSession).Take(8))
                {
                    if (target.DiagnosticSessionId is null || target.PolicyRevision is null ||
                        target.TenantId is null || target.UserId is null || target.StartsAtUtc is null) continue;
                    var lease = await _diagnosticUpdater.EnsureAsync(
                        new DiagnosticRequest(target.DiagnosticSessionId, target.PolicyRevision, target.StartsAtUtc.Value),
                        target.TenantId.Value, target.UserId.Value, true, cancellationToken);
                    if (lease is not null)
                        acknowledgements.Add($"{target.DiagnosticSessionId}.{target.PolicyRevision}.{_clock.GetUtcNow().ToUnixTimeSeconds()}");
                }
                _diagnosticAcknowledgements = string.Join(",", acknowledgements);
            }
            MarkApplicationApiAvailable();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            MarkApplicationApiUnavailable(exception.Message);
        }
    }

    private void MarkApplicationApiUnavailable(string reason)
    {
        if (!_applicationApiAvailable)
            return;

        _applicationApiAvailable = false;
        Console.WriteLine(
            $"[OperationalControl] application API unavailable. Worker local policy remains active. Reason={reason}");
    }

    private void MarkApplicationApiAvailable()
    {
        if (_applicationApiAvailable)
            return;

        _applicationApiAvailable = true;
        Console.WriteLine("[OperationalControl] application API connection restored.");
    }

}

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(OperationalLoggingPolicy))]
internal partial class OperationalLoggingJsonContext : JsonSerializerContext
{
}//Dominio.Schemas.CQRS.SourceCodeInfrastructureOperationalControlSynchronizerMigration