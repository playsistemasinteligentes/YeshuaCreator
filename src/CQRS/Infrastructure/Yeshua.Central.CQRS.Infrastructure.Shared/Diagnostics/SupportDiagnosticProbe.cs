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
using System.Text.Json;

namespace Central.Diagnostics;

public sealed class SupportDiagnosticProbe : ISupportDiagnosticProbe, IDisposable
{
    private readonly HttpClient signed;
    private readonly HttpClient pipeline;
    private readonly TrustedBusinessCatalog catalog;
    private readonly Uri loki, tempo, collector;
    public SupportDiagnosticProbe(TrustedBusinessCatalog catalog, YeshuaModuleAuthenticationSettings authentication,
        TimeProvider clock, IConfiguration configuration)
    {
        this.catalog = catalog;
        signed = new(new YeshuaModuleAuthenticationHandler(authentication, clock)
            { InnerHandler = new HttpClientHandler { AllowAutoRedirect = false } }) { Timeout = TimeSpan.FromSeconds(5) };
        pipeline = new(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(5) };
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
            using var response = await signed.SendAsync(request, token);
            var receipt = response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync(
                DiagnosticTransportJson.Default.DiagnosticReadinessReceipt, token) : null;
            return [new("API", receipt?.Api == true && receipt.Application == session.Application,
                receipt?.Api == true ? "A instancia aplicou uma concessao D2 validada para esta sessao." : "A API nao confirmou a revisao e a exportacao OTLP para o pipeline."),
                new("Worker", receipt?.Worker == true,
                    receipt?.Worker == true ? "Worker confirmou esta sessao/revisao validada na autoridade nos ultimos 90s, ou o aplicativo nao possui saga."
                        : "Worker sem confirmacao recente da capacidade diagnostica.")];
        }
        catch { return [new("API", false, "API sem confirmacao de prontidao."), new("Worker", false, "Worker nao verificado.")]; }
    }
    private async Task<DiagnosticLayer[]> CheckReadyAsync(string layer, Uri address, CancellationToken token)
    {
        try
        {
            using var response = await pipeline.GetAsync(new Uri(address, "ready"), token);
            return [new(layer, response.IsSuccessStatusCode, response.IsSuccessStatusCode ? "Endpoint de prontidao respondeu com sucesso." : "Endpoint de prontidao recusou a verificacao.")];
        }
        catch { return [new(layer, false, "Servico indisponivel para verificacao.")]; }
    }

    public async Task<DiagnosticEvidenceSummary> SummarizeAsync(SupportDiagnosticSession session, string lokiQuery,
        string tempoQuery, CancellationToken token)
    {
        var end = session.DrainUntilUtc ?? session.ExpiresAtUtc;
        var startNanos = session.StartedAtUtc.ToUnixTimeMilliseconds() * 1_000_000;
        var endNanos = end.ToUnixTimeMilliseconds() * 1_000_000;
        var gaps = new List<string>(); int? count = null; string[] traces = [];
        try
        {
            using var response = await pipeline.GetAsync(new Uri(loki,
                $"loki/api/v1/query_range?query={Uri.EscapeDataString(lokiQuery)}&start={startNanos}&end={endNanos}&limit=1000"), HttpCompletionOption.ResponseHeadersRead, token);
            response.EnsureSuccessStatusCode();
            using var json = await ReadLimitedAsync(response, token);
            count = json.RootElement.GetProperty("data").GetProperty("result").EnumerateArray()
                .Sum(stream => stream.GetProperty("values").GetArrayLength());
            if (count >= 1000) gaps.Add("Consulta Loki atingiu o limite de 1000 registros.");
            if (count == 0) gaps.Add("Loki nao retornou logs correlacionados retidos.");
        }
        catch { gaps.Add("Loki nao confirmou a consulta limitada da sessao."); }
        try
        {
            using var response = await pipeline.GetAsync(new Uri(tempo,
                $"api/search?q={Uri.EscapeDataString(tempoQuery)}&start={session.StartedAtUtc.ToUnixTimeSeconds()}&end={end.ToUnixTimeSeconds()}&limit=20"), HttpCompletionOption.ResponseHeadersRead, token);
            response.EnsureSuccessStatusCode();
            using var json = await ReadLimitedAsync(response, token);
            traces = json.RootElement.GetProperty("traces").EnumerateArray()
                .Select(trace => trace.GetProperty("traceID").GetString() ?? "")
                .Where(id => id.Length == 32 && id.All(char.IsAsciiHexDigit)).Distinct().Take(20).ToArray();
            if (traces.Length >= 20) gaps.Add("Consulta Tempo atingiu o limite de 20 traces.");
        }
        catch { gaps.Add("Tempo nao confirmou a consulta limitada da sessao."); }
        return new(count, traces, gaps.ToArray());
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
