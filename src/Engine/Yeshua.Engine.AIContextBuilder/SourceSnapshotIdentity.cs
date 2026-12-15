using System.Diagnostics;

internal static class SourceSnapshotIdentity
{
    // A claimed commit describes the actual checkout, not just a label in a manifest.
    internal static async Task VerifyAsync(string solution, string? commit)
    {
        if (commit is null) return;
        if (commit.Length is not (40 or 64) || !commit.All(Uri.IsHexDigit))
            throw new InvalidOperationException("Indexacao versionada exige commitSha Git completo no manifesto.");
        var directory = Path.GetDirectoryName(Path.GetFullPath(solution))!;
        var head = await Git(directory, "rev-parse", "HEAD");
        if (!head.Trim().Equals(commit, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("O commit do manifesto nao e o HEAD do checkout. Use o checkout da versao que pretende indexar.");
        var status = await Git(directory, "status", "--porcelain", "--untracked-files=normal");
        if (!string.IsNullOrWhiteSpace(status))
            throw new InvalidOperationException("O checkout contem alteracoes nao commitadas. Indexacao com commit exige fontes limpos; use um checkout dessa versao ou uma carga explicitamente sem commitSha.");
    }

    private static async Task<string> Git(string directory, params string[] arguments)
    {
        var start = new ProcessStartInfo("git") { WorkingDirectory = directory, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
        foreach (var argument in arguments) start.ArgumentList.Add(argument);
        using var process = Process.Start(start) ?? throw new InvalidOperationException("Nao foi possivel verificar o checkout do indice.");
        var output = process.StandardOutput.ReadToEndAsync(); var error = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();
        if (process.ExitCode != 0) throw new InvalidOperationException("Git nao confirmou a identidade do checkout do indice.");
        _ = await error;
        return await output;
    }
}
