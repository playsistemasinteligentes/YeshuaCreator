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

using Central.BusinessMcp;
using Dominio.Operational;
using Microsoft.Extensions.Configuration;
using RepositoryInterfaces.Diagnostics;
using Shared.ModuleTransport;
using Shared.Operational;
using System.Net.Http.Json;
using System.Globalization;
using System.Text.Json;

namespace Central.Diagnostics;

public sealed class SupportDiagnosticProbe : ISupportDiagnosticProbe, IDisposable
{
    private readonly HttpClient signed;
    private readonly HttpClient pipeline;
    private readonly TrustedBusinessCatalog catalog;
    private readonly Uri loki, tempo, collector;
    private readonly TimeSpan requestTimeout;
    public SupportDiagnosticProbe(TrustedBusinessCatalog catalog, YeshuaModuleAuthenticationSettings authentication,
        TimeProvider clock, IConfiguration configuration)
        : this(catalog, authentication, clock, configuration,
            new HttpClientHandler { AllowAutoRedirect = false }, new HttpClientHandler { AllowAutoRedirect = false }, TimeSpan.FromSeconds(5)) { }

    // Explicit clients/deadline allow exercising the concrete parser and transport without remote services.
    public SupportDiagnosticProbe(TrustedBusinessCatalog catalog, YeshuaModuleAuthenticationSettings authentication,
        TimeProvider clock, IConfiguration configuration, HttpMessageHandler signedHandler,
        HttpMessageHandler pipelineHandler, TimeSpan requestTimeout)
    {
        this.catalog = catalog;
        if (requestTimeout <= TimeSpan.Zero || requestTimeout > TimeSpan.FromSeconds(5)) throw new ArgumentOutOfRangeException(nameof(requestTimeout));
        this.requestTimeout = requestTimeout;
        signed = new(new YeshuaModuleAuthenticationHandler(authentication, clock) { InnerHandler = signedHandler }) { Timeout = requestTimeout };
        pipeline = new(pipelineHandler) { Timeout = Timeout.InfiniteTimeSpan };
        loki = Address(configuration["SupportDiagnostics:LokiBaseUrl"], "http://yeshua-observability:3100/");
        tempo = Address(configuration["SupportDiagnostics:TempoBaseUrl"], "http://yeshua-observability:3200/");
        collector = Address(configuration["SupportDiagnostics:CollectorBaseUrl"], "http://yeshua-observability:13133/");
    }
    private static Uri Address(string? configured, string fallback)
    {
        var address = new Uri((configured ?? fallback).TrimEnd('/') + "/");
        if (address.Scheme is not ("https" or "http") || address.UserInfo != "" || address.Query != "" || address.Fragment != "")
            throw new ArgumentException("Endereco de telemetria invalido.");
        return address;
    }

    public async Task<IReadOnlyList<DiagnosticLayer>> CheckAsync(SupportDiagnosticSession session, CancellationToken token)
    {
        var checks = await Task.WhenAll(CheckApiAsync(session, token), CheckReadyAsync("Collector", collector, token),
            CheckReadyAsync("Loki", loki, token), CheckReadyAsync("Tempo", tempo, token));
        return checks.SelectMany(result => result).ToArray();
    }
    private async Task<DiagnosticLayer[]> CheckApiAsync(SupportDiagnosticSession session, CancellationToken token)
    {
        try
        {
            var query = new DiagnosticPolicyQuery(new(session.Id, session.PolicyRevision, DateTimeOffset.UtcNow),
                session.TenantId, session.UserId, session.Application, "", session.Id, false, "", "");
            using var request = new HttpRequestMessage(HttpMethod.Post,
                new Uri(catalog.ApplicationBaseAddress(session.Application), "yapi/operational/diagnostics/ready"))
            { Content = JsonContent.Create(query, DiagnosticTransportJson.Default.DiagnosticPolicyQuery) };
            request.Options.Set(YeshuaModuleAuthenticationHeaders.SignaturePath, "/yapi/operational/diagnostics/ready");
            request.Headers.Add(YeshuaModuleAuthenticationHeaders.MessageId, Guid.NewGuid().ToString("N"));
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
            deadline.CancelAfter(requestTimeout);
            using var response = await signed.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, deadline.Token);
            using var json = response.IsSuccessStatusCode ? await ReadLimitedAsync(response, deadline.Token) : null;
            var receipt = json is null ? null : JsonSerializer.Deserialize(json.RootElement, DiagnosticTransportJson.Default.DiagnosticReadinessReceipt);
            var sameApplication = receipt?.Application == session.Application;
            return [new("API", receipt?.Api == true && sameApplication,
                receipt?.Api == true && sameApplication ? "A instancia aplicou uma concessao D2 validada para esta sessao." : "A API nao confirmou a revisao e a exportacao OTLP para o pipeline."),
                new("Worker", receipt?.Worker == true && sameApplication,
                    receipt?.Worker == true && sameApplication ? "Worker confirmou esta sessao/revisao validada na autoridade nos ultimos 90s, ou o aplicativo nao possui saga."
                        : "Worker sem confirmacao recente da capacidade diagnostica.")];
        }
        catch { return [new("API", false, "API sem confirmacao de prontidao."), new("Worker", false, "Worker nao verificado.")]; }
    }
    private async Task<DiagnosticLayer[]> CheckReadyAsync(string layer, Uri address, CancellationToken token)
    {
        try
        {
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
            deadline.CancelAfter(requestTimeout);
            using var response = await pipeline.GetAsync(new Uri(address, "ready"), HttpCompletionOption.ResponseHeadersRead, deadline.Token);
            return [new(layer, response.IsSuccessStatusCode, response.IsSuccessStatusCode ? "Endpoint de prontidao respondeu com sucesso." : "Endpoint de prontidao recusou a verificacao.")];
        }
        catch { return [new(layer, false, "Servico indisponivel para verificacao.")]; }
    }

    public async Task<DiagnosticEvidenceSummary> SummarizeAsync(SupportDiagnosticSession session, string lokiQuery,
        string tempoQuery, CancellationToken token)
    {
        using var total = CancellationTokenSource.CreateLinkedTokenSource(token);
        total.CancelAfter(TimeSpan.FromSeconds(15));
        var end = session.DrainUntilUtc ?? session.ExpiresAtUtc;
        var startNanos = session.StartedAtUtc.ToUnixTimeMilliseconds() * 1_000_000;
        var endNanos = end.ToUnixTimeMilliseconds() * 1_000_000;
        var gaps = new List<string>(); int? count = null;
        var logs = new HashSet<DiagnosticCorrelation>(); var spans = new HashSet<DiagnosticCorrelation>();
        var admittedAsync = new HashSet<string>(); var finishedAsync = new HashSet<string>();
        var discovered = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            using var json = await GetJsonAsync(new Uri(loki,
                $"loki/api/v1/query_range?query={Uri.EscapeDataString(lokiQuery)}&start={startNanos}&end={endNanos}&limit=1000"), total.Token);
            if (json.RootElement.GetProperty("status").GetString() != "success" ||
                json.RootElement.GetProperty("data").GetProperty("resultType").GetString() != "streams") throw new JsonException();
            count = 0; var scanned = 0;
            foreach (var stream in json.RootElement.GetProperty("data").GetProperty("result").EnumerateArray())
                foreach (var value in stream.GetProperty("values").EnumerateArray())
                {
                    scanned++;
                    if (scanned > 1000) throw new JsonException();
                    // Query filtering is not a security boundary. Validate each envelope again and discard its content.
                    using var entry = JsonDocument.Parse(value[1].GetString() ?? "", new JsonDocumentOptions { MaxDepth = 32 });
                    var root = entry.RootElement;
                    var data = root.GetProperty("Data");
                    if (Text(root, "Application") != session.Application || Text(data, "DiagnosticSessionId") != session.Id ||
                        Text(data, "DiagnosticPolicyRevision") != session.PolicyRevision ||
                        Text(data, "TenantId") != session.TenantId.ToString(CultureInfo.InvariantCulture) ||
                        Text(data, "UserId") != session.UserId.ToString(CultureInfo.InvariantCulture))
                    { gaps.Add("Loki retornou envelope fora do escopo; conteudo descartado."); continue; }
                    count++;
                    var correlation = Correlation(Text(data, "TraceId"), Text(data, "RootOperationId"), Text(data, "OperationId"), Text(data, "ExecutionId"));
                    if (correlation is not null) logs.Add(correlation);
                    var component = Text(root, "Category"); var phase = Text(data, "Phase");
                    if (component is "Saga" or "Inbox" or "Outbox")
                    {
                        if (correlation is null) gaps.Add("Transicao assincrona sem identidade causal completa.");
                        var message = Text(data, "MessageId") ?? Text(data, "CorrelationId");
                        if (Identity(message))
                        {
                            var step = component == "Saga" ? Text(data, "Step") : null;
                            if (step is not null && !Identity(step)) { gaps.Add("Step sem identificador operacional valido."); continue; }
                            var sagaWide = component == "Saga" && phase is "SagaStarted" or "SagaCompleted";
                            var key = component + ":" + message + ":" + (sagaWide ? "whole-saga" : step);
                            if (phase is "Stored" or "Started" or "SagaStarted" or "StepStarted" or "Waiting" or "WaitingUsageRight" or "RetryScheduled") admittedAsync.Add(key);
                            if (phase is "Delivered" or "Consumed" or "Completed" or "SagaCompleted" or "StepCompleted" or "Failed" or "Cancelled") finishedAsync.Add(key);
                            if (component == "Saga" && phase is "Failed" or "Cancelled") finishedAsync.Add(component + ":" + message + ":whole-saga");
                        }
                        else gaps.Add("Transicao assincrona sem identificador de continuidade verificavel.");
                    }
                }
            if (scanned >= 1000) gaps.Add("Consulta Loki atingiu o limite de 1000 registros.");
            if (count == 0) gaps.Add("Loki nao retornou logs correlacionados retidos.");
        }
        catch { gaps.Add("Loki nao confirmou a consulta limitada da sessao."); }
        if (admittedAsync.Except(finishedAsync).Any())
            gaps.Add("Ha continuidade assincrona admitida sem encerramento confirmado no periodo retido. O negocio pode continuar apos a janela; captura integral nao foi comprovada.");
        try
        {
            using var json = await GetJsonAsync(new Uri(tempo,
                $"api/search?q={Uri.EscapeDataString(tempoQuery)}&start={session.StartedAtUtc.ToUnixTimeSeconds()}&end={end.ToUnixTimeSeconds()}&limit=20"), total.Token);
            foreach (var trace in json.RootElement.GetProperty("traces").EnumerateArray())
            {
                var id = Text(trace, "traceID");
                if (!TraceId(id)) { gaps.Add("Tempo retornou identificador invalido."); continue; }
                if (discovered.Count < 20) discovered.Add(id.ToLowerInvariant());
                else gaps.Add("Consulta Tempo atingiu o limite de 20 traces.");
            }
            if (discovered.Count >= 20) gaps.Add("Consulta Tempo atingiu o limite de 20 traces.");
        }
        catch { gaps.Add("Tempo nao confirmou a consulta limitada da sessao."); }
        // Search alone proves no span. Inspect explicit HTTP IDs as well, including search-index delay.
        var expected = session.Timeline.Where(e => e.Kind == "Http" && TraceId(e.TraceId)).Select(e => e.TraceId!.ToLowerInvariant());
        var selected = expected.Concat(logs.Select(c => c.TraceId)).Concat(discovered).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if (selected.Length > 20) gaps.Add("Mais de 20 traces esperados; verificacao limitada.");
        var confirmed = new List<string>();
        foreach (var id in selected.Take(20))
        {
            try
            {
                using var json = await GetJsonAsync(new Uri(tempo, "api/traces/" + id), total.Token);
                var found = false;
                foreach (var batch in json.RootElement.GetProperty("batches").EnumerateArray())
                {
                    var resource = Attributes(batch.GetProperty("resource"));
                    if (resource.GetValueOrDefault("service.name") != session.Application) continue;
                    // Tempo versions use scopeSpans or the older instrumentationLibrarySpans name.
                    if (!batch.TryGetProperty("scopeSpans", out var scopes) && !batch.TryGetProperty("instrumentationLibrarySpans", out scopes)) continue;
                    foreach (var scope in scopes.EnumerateArray()) foreach (var span in scope.GetProperty("spans").EnumerateArray())
                    {
                        var attributes = Attributes(span);
                        if (!SameTrace(Text(span, "traceId"), id) || attributes.GetValueOrDefault("yeshua.diagnostic_session_id") != session.Id ||
                            attributes.GetValueOrDefault("yeshua.diagnostic_policy_revision") != session.PolicyRevision ||
                            attributes.GetValueOrDefault("yeshua.tenant_id") != session.TenantId.ToString(CultureInfo.InvariantCulture) ||
                            attributes.GetValueOrDefault("enduser.id") != session.UserId.ToString(CultureInfo.InvariantCulture)) continue;
                        var correlation = Correlation(id, attributes.GetValueOrDefault("yeshua.root_operation_id"),
                            attributes.GetValueOrDefault("yeshua.operation_id"), attributes.GetValueOrDefault("yeshua.execution_id"));
                        if (correlation is not null) { spans.Add(correlation); found = true; }
                    }
                }
                if (found) confirmed.Add(id); else gaps.Add("Tempo nao confirmou spans no escopo da sessao; identificadores nao confirmados descartados.");
            }
            catch { gaps.Add("Tempo nao confirmou spans no escopo da sessao; identificadores nao confirmados descartados."); }
        }
        return new(count, confirmed.ToArray(), gaps.Distinct().ToArray())
            { LogCorrelations = logs.Take(1000).ToArray(), TraceCorrelations = spans.Take(1000).ToArray() };
    }

    private async Task<JsonDocument> GetJsonAsync(Uri address, CancellationToken token)
    {
        // ResponseHeadersRead ends HttpClient.Timeout at the headers: this deadline also covers the body.
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
        deadline.CancelAfter(requestTimeout);
        using var request = new HttpRequestMessage(HttpMethod.Get, address);
        request.Headers.Accept.ParseAdd("application/json");
        using var response = await pipeline.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, deadline.Token);
        response.EnsureSuccessStatusCode();
        return await ReadLimitedAsync(response, deadline.Token);
    }
    private static string? Text(JsonElement json, string key) => json.TryGetProperty(key, out var value) &&
        value.ValueKind is JsonValueKind.String or JsonValueKind.Number ? value.ToString() : null;
    private static bool TraceId(string? id) => id is { Length: 32 } && id.Any(c => c != '0') && id.All(char.IsAsciiHexDigit);
    private static bool Identity(string? id) => id is { Length: > 0 and <= 128 } && id.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.' or ':');
    private static DiagnosticCorrelation? Correlation(string? trace, string? root, string? operation, string? execution) =>
        TraceId(trace) && Identity(root) && Identity(operation) && Identity(execution) ? new(trace!.ToLowerInvariant(), root!, operation!, execution!) : null;
    private static bool SameTrace(string? encoded, string hex)
    {
        if (string.Equals(encoded, hex, StringComparison.OrdinalIgnoreCase)) return true;
        try { return Convert.ToHexString(Convert.FromBase64String(encoded ?? "")).Equals(hex, StringComparison.OrdinalIgnoreCase); }
        catch (FormatException) { return false; }
    }
    private static Dictionary<string, string> Attributes(JsonElement element)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        if (element.TryGetProperty("attributes", out var attributes)) foreach (var attribute in attributes.EnumerateArray())
        {
            var key = Text(attribute, "key"); var value = attribute.GetProperty("value");
            var scalar = Text(value, "stringValue") ?? Text(value, "intValue");
            if (key is not null && scalar is not null) result[key] = scalar;
        }
        return result;
    }
    private static async Task<JsonDocument> ReadLimitedAsync(HttpResponseMessage response, CancellationToken token)
    {
        await using var input = await response.Content.ReadAsStreamAsync(token);
        using var buffer = new MemoryStream(); var chunk = new byte[4096];
        while (true)
        {
            var count = await input.ReadAsync(chunk, token); if (count == 0) break;
            if (buffer.Length + count > 2_000_000) throw new InvalidOperationException("Resposta de telemetria extensa.");
            buffer.Write(chunk, 0, count);
        }
        return JsonDocument.Parse(buffer.ToArray(), new JsonDocumentOptions { MaxDepth = 32 });
    }
    public void Dispose() { signed.Dispose(); pipeline.Dispose(); }
}
