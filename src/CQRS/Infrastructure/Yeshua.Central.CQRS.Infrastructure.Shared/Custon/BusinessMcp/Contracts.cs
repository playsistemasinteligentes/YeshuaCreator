using System.Security.Claims;
using System.Text.Json;

namespace Central.BusinessMcp;

// The configured Central owns identity and conventional application sessions.
// Discovery of an API contract never grants execution rights.
public sealed record DelegatedIdentity(string Subject, int TenantId, string ClientId,
    string DelegationId, IReadOnlySet<string> Scopes)
{
    public ClaimsPrincipal? Principal { get; init; }
}
public sealed record DelegationValidationOptions(bool UseShortLivedTokenSnapshot = false);
public sealed record Delegation(string Id, string Subject, int TenantId, string ClientId,
    DateTimeOffset ExpiresAt, bool Revoked, IReadOnlySet<string> Scopes);
public interface IDelegationRepository
{
    Task<Delegation?> FindAsync(string id, CancellationToken cancellationToken);
}
// Compatibility metadata for packaged contracts, never an authorization rule.
// Current discovery includes APIs by default and honors only explicit exclusions.
public sealed record BusinessExposure(string OperationId, string Grant, string Scope, bool PublicMetadata = false);
public sealed record BusinessOperation(string Application, string Id, string Description,
    JsonElement InputSchema, JsonElement OutputSchema, string Method = "POST", string Path = "",
    bool RequiresAuthentication = true, IReadOnlyList<string>? RequestContentTypes = null,
    IReadOnlyList<string>? ResponseContentTypes = null, bool StructuredParameters = false,
    [property: System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] JsonElement? Documentation = null);
public sealed record BusinessApplication(string Id, JsonElement? Documentation = null);
public sealed record ExecuteBusinessOperation(string Application, string Operation, JsonElement Parameters);
public sealed record BusinessResult(string Outcome, string CorrelationId, int? HttpStatus = null,
    JsonElement? Data = null);
public sealed record BusinessAudit(string Subject, int TenantId, string ClientId, string Application,
    string Operation, string CorrelationId, string Outcome, int? HttpStatus);
public interface IBusinessAuditWriter
{
    Task WriteAsync(BusinessAudit audit, CancellationToken cancellationToken);
}
// Uses the normal Central/application session. The OAuth bearer is never sent
// as if it were the destination application token.
public interface IApplicationDelegationSender
{
    Task<HttpResponseMessage> SendAsync(DelegatedIdentity identity, string application,
        string grant, HttpRequestMessage request, CancellationToken cancellationToken);
}
public sealed class BusinessAccessException(string code) : Exception(code);
