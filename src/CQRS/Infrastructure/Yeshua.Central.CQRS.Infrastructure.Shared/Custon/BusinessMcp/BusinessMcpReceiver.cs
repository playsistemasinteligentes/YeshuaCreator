using System.Diagnostics;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Json.Schema;
using Aplication.Interfaces.Services;

namespace Central.BusinessMcp;

public sealed class BusinessMcpReceiver(TrustedBusinessCatalog catalog, DelegatedAccess access,
    IApplicationDelegationSender sender, IBusinessAuditWriter audit)
{
    public async Task<IReadOnlyList<BusinessApplication>> ApplicationsAsync(ClaimsPrincipal user, CancellationToken ct)
    {
        var operations = await OperationsAsync(user, null, ct);
        return operations.Select(o => o.Application).Distinct(StringComparer.Ordinal).Order()
            .Select(app => new BusinessApplication(app, catalog.Documentation.ApplicationDocument(app))).ToArray();
    }
    public async Task<IReadOnlyList<BusinessOperation>> OperationsAsync(ClaimsPrincipal user, string? application, CancellationToken ct)
    {
        await access.RequireAsync(user, ct);
        return catalog.Entries.Where(e => application is null || e.Contract.Application == application)
            .Select(e => e.Contract).OrderBy(c => c.Application).ThenBy(c => c.Id).ToArray();
    }

    public async Task<object> OperationsPageAsync(ClaimsPrincipal user, JsonElement arguments, CancellationToken ct)
    {
        await access.RequireAsync(user, ct);
        return catalog.OperationsPage(arguments);
    }

    public async Task<BusinessResult> ExecuteAsync(ClaimsPrincipal user, ExecuteBusinessOperation command, CancellationToken ct)
    {
        var correlation = Activity.Current?.TraceId.ToString() ?? ActivityTraceId.CreateRandom().ToString();
        var identity = await access.RequireAsync(user, ct);
        var entry = catalog.Find(command.Application, command.Operation);
        var outcome = "outcome_unknown";
        int? status = null;
        // Write intent before sending. An unavailable audit sink must prevent a side effect.
        // No request/response payload, token, email, name, or exception message is audited.
        await Audit("requested", ct);
        try
        {
            if (entry is null)
            {
                outcome = "operation_not_allowed";
                return new(outcome, correlation);
            }
            if (command.Parameters.ValueKind != JsonValueKind.Object
                || Encoding.UTF8.GetByteCount(command.Parameters.GetRawText()) > 65536
                || !entry.Validator.Evaluate(JsonNode.Parse(command.Parameters.GetRawText()),
                    new EvaluationOptions { RequireFormatValidation = true }).IsValid)
            {
                outcome = "invalid_parameters";
                return new(outcome, correlation);
            }
            HttpRequestMessage request;
            try { request = entry.Http.CreateRequest(command.Parameters); }
            catch (NotSupportedException) { outcome = "unsupported_transport"; return new(outcome, correlation); }
            catch (Exception error) when (error is ArgumentException or FormatException or InvalidOperationException)
            { outcome = "invalid_parameters"; return new(outcome, correlation); }
            using var delivery = request;
            foreach (var format in entry.Http.ResponseTypes.DefaultIfEmpty("application/json"))
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(format));
            request.Headers.TryAddWithoutValidation("traceparent", $"00-{correlation}-{ActivitySpanId.CreateRandom()}-01");
            var executionState = new OperationalExecutionIdentityState(rootOperationId: correlation);
            using var executionScope = executionState.Begin(entry.Contract.Id);
            var execution = executionState.Current;
            request.Headers.TryAddWithoutValidation(OperationalExecutionHeaders.RootOperationId, execution.RootOperationId);
            request.Headers.TryAddWithoutValidation(OperationalExecutionHeaders.OperationId, execution.OperationId);
            request.Headers.TryAddWithoutValidation(OperationalExecutionHeaders.ExecutionId, execution.ExecutionId);
            // Sender must disable redirects/retries and authorize at the destination;
            // this module never reads or forwards the incoming Authorization header.
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
            deadline.CancelAfter(TimeSpan.FromSeconds(30));
            using var response = await sender.SendAsync(identity, entry.Contract.Application, entry.Grant, request, deadline.Token);
            status = (int)response.StatusCode;
            // Keep the destination status and body for rejections as well as success.
            // Accepted is not completion; never execute follow-up URLs or retry here.
            outcome = status switch
            {
                202 => "accepted",
                >= 200 and < 300 => "completed",
                401 or 403 => "destination_denied",
                409 => "conflict",
                400 or 422 => "destination_rejected",
                429 => "rate_limited",
                _ => "destination_failed"
            };
            if (status is 204 or 205 || request.Method == HttpMethod.Head)
            {
                return new(outcome, correlation, status);
            }
            await using var body = await response.Content.ReadAsStreamAsync(deadline.Token);
            using var buffer = new MemoryStream();
            var chunk = new byte[8192];
            int count;
            while ((count = await body.ReadAsync(chunk, deadline.Token)) > 0)
            {
                if (buffer.Length + count > 1048576) throw new JsonException();
                buffer.Write(chunk, 0, count);
            }
            if (buffer.Length == 0) return new(outcome, correlation, status);
            var mediaType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
            JsonElement data;
            if (mediaType == "application/json" || mediaType.EndsWith("+json", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    using var json = JsonDocument.Parse(buffer.ToArray()); data = json.RootElement.Clone();
                }
                catch (JsonException) when (outcome != "completed")
                {
                    // Preserve a destination's malformed error/acceptance body as text.
                    data = JsonSerializer.SerializeToElement(new { contentType = mediaType, text = Encoding.UTF8.GetString(buffer.ToArray()) });
                }
                if (outcome == "completed" && entry.Http.Responses.TryGetValue(status.Value.ToString(), out var output)
                    && !JsonSchema.FromText(output.GetRawText()).Evaluate(JsonNode.Parse(data.GetRawText()),
                        new EvaluationOptions { RequireFormatValidation = true }).IsValid)
                {
                    outcome = "invalid_destination_response"; return new(outcome, correlation, status);
                }
            }
            else if (mediaType.StartsWith("text/", StringComparison.OrdinalIgnoreCase) || mediaType.Contains("xml", StringComparison.OrdinalIgnoreCase))
                data = JsonSerializer.SerializeToElement(new { contentType = mediaType, text = Encoding.UTF8.GetString(buffer.ToArray()) });
            else data = JsonSerializer.SerializeToElement(new { contentType = mediaType, base64 = Convert.ToBase64String(buffer.ToArray()) });
            return new(outcome, correlation, status, data);
        }
        catch (BusinessAccessException) { outcome = "session_unavailable"; throw; }
        catch (Central.AgentOAuth.BusinessDestinationException error)
        {
            outcome = error.Status is 401 or 403 ? "destination_denied" : "destination_failed";
            return new(outcome, correlation, error.Status);
        }
        catch (JsonException) { outcome = "invalid_destination_response"; return new(outcome, correlation, status); }
        catch (HttpRequestException) { outcome = "destination_unavailable"; return new(outcome, correlation); }
        catch (OperationCanceledException)
        {
            // A timeout does not prove that the command failed. Never retry mutations here.
            outcome = "outcome_unknown";
            return new(outcome, correlation);
        }
        catch (Exception)
        {
            // Adapter exceptions can contain private URLs or provider diagnostics.
            // Do not expose them or infer that a mutation is safe to retry.
            outcome = "outcome_unknown";
            return new(outcome, correlation, status);
        }
        finally { await Audit(outcome, CancellationToken.None); }

        Task Audit(string value, CancellationToken token) => audit.WriteAsync(new(identity.Subject, identity.TenantId,
            identity.ClientId, entry?.Contract.Application ?? "unknown", entry?.Contract.Id ?? "unknown", correlation, value, status), token);
    }
}
