using Command.UseCase;
namespace Central.AgentOAuth;

// OAuth opens the normal Central session. Application entry happens lazily in the API.
public sealed class AgentApplicationPreparation(AgentApplicationCredentials credentials, JwtSettings jwt, TimeProvider clock)
{
    public Task<PreparedApplicationCredentials> PrepareAsync(LoginOutputCommand owner, string clientId,
        string grantId, IReadOnlySet<string> scopes, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var session = CentralSessionTokenIssuer.Issue(owner, jwt, clock);
        var expiration = new[] { clock.GetUtcNow().AddMinutes(5), session.ExpiresAt }.Min();
        return Task.FromResult(credentials.Protect(owner.UserId.ToString(), owner.tenantId, clientId, grantId, session.Token, expiration));
    }
}
