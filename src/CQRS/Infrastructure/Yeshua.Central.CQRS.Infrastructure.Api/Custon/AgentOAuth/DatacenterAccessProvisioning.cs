using System.Text.Json;
using Command.Receivers.UseCase;
using Command.UseCase;

namespace Central.AgentOAuth;

public static class DatacenterAccessProvisioning
{
    // Explicit host provisioning, never ordinary API startup or an HTTP endpoint.
    public static async Task<bool> TryHandleAsync(WebApplication app, string[] args)
    {
        if (args.Length == 0 || !args[0].StartsWith("--datacenter-", StringComparison.Ordinal)) return false;
        if (args[0] != "--datacenter-access" || args.Length != 3 || args[1] is not ("grant" or "revoke" or "inspect"))
            throw new ArgumentException("Use --datacenter-access grant|revoke|inspect <email>.");
        var operation = args[1];
        var email = args[2];
        if (string.IsNullOrWhiteSpace(email) || email.Length > 254 || !email.Contains('@'))
            throw new ArgumentException("Email da conta da Central invalido.");
        using var scope = app.Services.CreateScope();
        var receiver = scope.ServiceProvider.GetRequiredService<ConfigurarAcessoDatacenterHandler>();
        var result = await receiver.ExecuteAsync(new ConfigurarAcessoDatacenterInputCommand { Email = email, Operacao = operation });
        if (result.StatusCode != 200) throw new InvalidOperationException("Nao foi possivel configurar o administrador do datacenter. Confira a conta da Central e o banco configurado.");
        Console.WriteLine(JsonSerializer.Serialize(new { permission = "datacenter.administrar", result.Data.CentralUserId, result.Data.Enabled, result.Data.Changed }));
        return true;
    }
}
