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

using Command.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Shared.ModuleTransport;
using Shared.Operational;
using System.Text.Json;

namespace Central.Diagnostics;

public static class SupportDiagnosticEndpoints
{
    public static void MapSupportDiagnosticAuthority(this WebApplication app)
    {
        app.MapPost("/yapi/diagnostics/policy", async (HttpContext http,
            [FromServices] IYeshuaModuleRequestAuthenticator authentication,
            [FromServices] SupportDiagnosticWorkflow workflow) =>
        {
            var body = await DiagnosticModuleRequest.ReadAsync(http, authentication);
            if (body is null) return Results.Unauthorized();
            try
            {
                var query = JsonSerializer.Deserialize(body, DiagnosticTransportJson.Default.DiagnosticPolicyQuery);
                if (query is null || query.Request is null || query.Application != http.Request.Headers[YeshuaModuleAuthenticationHeaders.SourceModule])
                    return Results.BadRequest();
                var lease = workflow.Authorize(query.Request, query.TenantId, query.UserId, query.Application,
                    query.InstanceId, query.Environment, query.Version, query.CommitSha, query.Continuation);
                return lease is null ? Results.NotFound() : Results.Json(lease, DiagnosticTransportJson.Default.DiagnosticLease);
            }
            catch (ArgumentException) { return Results.NotFound(); }
            catch (JsonException) { return Results.BadRequest(); }
        }).AllowAnonymous(); // Existing inter-module HMAC authentication, never the browser's session header.
    }
}
