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
using Microsoft.Extensions.Configuration;
using Shared.ModuleTransport;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Shared.Operational;

public sealed record DiagnosticPolicyQuery(DiagnosticRequest Request, int TenantId, int UserId,
    string Application, string Environment, string InstanceId, bool Continuation, string Version, string CommitSha);
public sealed record DiagnosticReadinessReceipt(bool Api, bool Worker, string Application, string Version, string CommitSha);

public sealed class DiagnosticPolicyHttpSource : IDiagnosticPolicySource, IDisposable
{
    private readonly HttpClient client;
    private readonly Uri? endpoint;
    private readonly IRuntimeIdentityProvider identity;
    private readonly string instanceId = Guid.NewGuid().ToString("N");

    public DiagnosticPolicyHttpSource(IConfiguration configuration, IRuntimeIdentityProvider identity,
        YeshuaModuleAuthenticationSettings authentication, TimeProvider clock)
    {
        this.identity = identity;
        // Deployment configuration, never a browser URL, session field or forwarded header.
        var configured = configuration["OperationalControl:DiagnosticAuthorityBaseUrl"];
        if (authentication.CanSign && Uri.TryCreate(configured, UriKind.Absolute, out var address) &&
            address.Scheme is "http" or "https" && address.UserInfo == "" && address.Query == "" && address.Fragment == "")
            endpoint = new Uri(address.AbsoluteUri.TrimEnd('/') + "/yapi/diagnostics/policy");
        client = new HttpClient(new YeshuaModuleAuthenticationHandler(authentication, clock)
            { InnerHandler = new HttpClientHandler { AllowAutoRedirect = false } }) { Timeout = TimeSpan.FromSeconds(2) };
    }

    public async Task<DiagnosticLease?> FetchAsync(DiagnosticRequest request, int tenantId, int userId,
        bool continuation, CancellationToken cancellationToken)
    {
        if (endpoint is null) return null;
        var runtime = identity.Current;
        var query = new DiagnosticPolicyQuery(request, tenantId, userId, runtime.Application, runtime.Environment,
            instanceId, continuation, runtime.Version, runtime.CommitSha);
        using var message = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = JsonContent.Create(query, DiagnosticTransportJson.Default.DiagnosticPolicyQuery)
        };
        message.Headers.Add(YeshuaModuleAuthenticationHeaders.MessageId, Guid.NewGuid().ToString("N"));
        using var response = await client.SendAsync(message, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync(DiagnosticTransportJson.Default.DiagnosticLease, cancellationToken).ConfigureAwait(false);
    }
    public void Dispose() => client.Dispose();
}

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(DiagnosticPolicyQuery))]
[JsonSerializable(typeof(DiagnosticLease))]
[JsonSerializable(typeof(DiagnosticReadinessReceipt))]
public partial class DiagnosticTransportJson : JsonSerializerContext { }
