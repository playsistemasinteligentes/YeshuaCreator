using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using Central.BusinessMcp;

namespace Central.AgentOAuth;

public sealed class AgentBusinessAudit(Microsoft.Extensions.Logging.ILogger<AgentBusinessAudit> logger) : IBusinessAuditWriter
{
    public Task WriteAsync(BusinessAudit record, CancellationToken ct)
    {
        logger.LogInformation("AgentCommand Owner={OwnerId} Tenant={TenantId} Client={ClientId} Application={Application} Operation={Operation} Outcome={Outcome} Status={Status} Correlation={CorrelationId}",
            record.Subject, record.TenantId, record.ClientId, record.Application, record.Operation, record.Outcome, record.HttpStatus, record.CorrelationId);
        return Task.CompletedTask;
    }
}

// API session adapter: Central token -> getMenu -> literal application token.
// Destination APIs alone decide application/module/function authorization.
public sealed class AgentApplicationSender(HttpClient client, AgentApplicationCredentials credentials,
    TrustedBusinessCatalog catalog, Microsoft.Extensions.Caching.Memory.IMemoryCache sessions) : IApplicationDelegationSender
{
    private static readonly object EntryLock = new();
    public async Task<HttpResponseMessage> SendAsync(DelegatedIdentity identity, string application, string grant,
        HttpRequestMessage request, CancellationToken ct)
    {
        var central = credentials.ReadCentralSession(identity);
        var entry = catalog.Entries.First(e => e.Contract.Application == application);
        var digest = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(central)));
        var key = (typeof(AgentApplicationSender), identity.Subject, identity.TenantId, identity.ClientId, identity.DelegationId, application, digest);
        Lazy<Task<string>> session;
        lock (EntryLock)
        {
            if (!sessions.TryGetValue(key, out var cached))
            {
                session = new(() => OpenAsync(entry.BaseAddress, central), LazyThreadSafetyMode.ExecutionAndPublication);
                var expiration = DateTimeOffset.FromUnixTimeSeconds(long.Parse(identity.Principal!.FindFirst("exp")!.Value));
                sessions.Set(key, session, expiration);
            }
            else session = (Lazy<Task<string>>)cached!;
        }
        string token;
        try { token = await session.Value.WaitAsync(ct); }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { sessions.Remove(key); throw; }
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized) sessions.Remove(key);
        // No retry of the business command, including after a 401 or timeout.
        return response;
    }
    private async Task<string> OpenAsync(Uri baseAddress, string central)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(baseAddress, "yapi/getMenu"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", central);
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, deadline.Token);
        if (!response.IsSuccessStatusCode) throw new BusinessDestinationException((int)response.StatusCode);
        // Like the front: an already-current Central session may return no new token.
        if (!response.Headers.TryGetValues("X-Yeshua-Application-Token", out var values)) return central;
        var tokens = values.ToArray();
        if (tokens.Length != 1 || string.IsNullOrWhiteSpace(tokens[0])) throw new BusinessDestinationException(502);
        return tokens[0];
    }
}
public sealed class BusinessDestinationException(int status) : Exception
{
    public int Status { get; } = status;
}
