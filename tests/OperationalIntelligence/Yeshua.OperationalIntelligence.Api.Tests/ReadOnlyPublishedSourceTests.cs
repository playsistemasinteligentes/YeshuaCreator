using System.Reflection;
using System.Text.Json;
using Central.BusinessMcp;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Yeshua.OperationalIntelligence.Api.Application;
using Yeshua.OperationalIntelligence.Api.Configuration;
using Yeshua.OperationalIntelligence.Api.Contracts;
using Yeshua.OperationalIntelligence.Api.Database;
using Yeshua.OperationalIntelligence.Api.Repositories;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Yeshua.OperationalIntelligence.Api.Tests;

[TestClass]
public sealed class ReadOnlyPublishedSourceTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    [TestCategory("ReadOnlyIndexIntegration")]
    public async Task PublishedMethodPointersResolveNamesAndReachPartialBodies()
    {
        var catalogPath = Environment.GetEnvironmentVariable("YESHUA_SOURCE_PROBE_CATALOG_ASSEMBLY");
        var commit = Environment.GetEnvironmentVariable("YESHUA_SOURCE_PROBE_COMMIT");
        var application = Environment.GetEnvironmentVariable("YESHUA_SOURCE_PROBE_APPLICATION");
        var operation = Environment.GetEnvironmentVariable("YESHUA_SOURCE_PROBE_OPERATION");
        var buildText = Environment.GetEnvironmentVariable("YESHUA_SOURCE_PROBE_BUILD_ID");
        if (new[] { catalogPath, commit, application, operation, buildText }.Any(string.IsNullOrWhiteSpace))
            Assert.Inconclusive("Read-only index probe is opt-in: set catalog assembly, commit, application, operation and build ID explicitly.");
        var buildId = Guid.Parse(buildText!);
        var connectionString = Environment.GetEnvironmentVariable("YESHUA_SOURCE_PROBE_CONNECTION")
            ?? Environment.GetEnvironmentVariable("Mcp__DatabaseQuery__Connections__OperationalIntelligence")
            ?? throw new InvalidOperationException("The configured index query connection is unavailable.");
        if (new SqlConnectionStringBuilder(connectionString).InitialCatalog != "YESHUA_OPERATIONAL_INTELLIGENCE")
            throw new InvalidOperationException("Unexpected index database.");

        // Read the installed catalog as data; do not start its hosts or invoke its code.
        var assembly = Assembly.LoadFile(Path.GetFullPath(catalogPath!));
        var resource = assembly.GetManifestResourceNames().Single(name => name.EndsWith("." + application + ".openapi.json", StringComparison.Ordinal));
        using var stream = assembly.GetManifestResourceStream(resource)!;
        using var contract = JsonDocument.Parse(stream);
        if (contract.RootElement.GetProperty("x-yeshua-source").GetProperty("commitSha").GetString() != commit)
            throw new InvalidOperationException("Installed catalog/source commit mismatch.");
        var catalog = new TrustedBusinessCatalog([new(application!, new Uri("https://playsis.com.br/"), contract.RootElement.Clone(), [])]);
        var web = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var sheet = JsonSerializer.SerializeToElement(catalog.OperationsPage(JsonSerializer.SerializeToElement(new { application, operation })), web)
            .GetProperty("operations").EnumerateArray().Single().GetProperty("documentation");
        if (sheet.GetProperty("sourceCommitSha").GetString() != commit)
            throw new InvalidOperationException("The operation sheet is not pinned to the installed commit.");
        var options = Options.Create(new OperationalIntelligenceOptions { RunMigrations = false, CommandTimeoutSeconds = 30 });
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:OperationalIntelligence"] = connectionString
        }).Build();
        var database = new OperationalIntelligenceDatabase(configuration, options, NullLogger<OperationalIntelligenceDatabase>.Instance);
        // OpenConnectionAsync is used only by the existing queries; InitializeAsync is deliberately never called.
        var search = new SourceSearch(new SourceContextRepository(database, options), businessCatalog: catalog);
        var checks = new List<object>();
        foreach (var symbol in sheet.GetProperty("sourceSymbols").EnumerateArray().Where(symbol => symbol.GetProperty("kind").GetString() == "function"))
        {
            var arguments = symbol.GetProperty("navigation").GetProperty("arguments").Deserialize<SourceExplorationRequest>(web)!;
            var key = symbol.GetProperty("symbolKey").GetString()!;
            var author = sheet.GetProperty("documentationSource").GetProperty("symbolKey").GetString() == key;
            var request = arguments with { BuildId = buildId, MaxFiles = 1, MaxLines = 40, MaxDepth = 0 };
            var exact = await search.SearchAsync(request, default);
            TestContext.WriteLine(JsonSerializer.Serialize(new { phase = "exact-source", symbolKey = key, matches = exact.Matches,
                files = exact.SourceFiles, snippets = exact.Snippets.Select(snippet => new { snippet.File, snippet.StartLine,
                    snippet.EndLine, snippet.TotalLines, snippet.Complete, hasAwait = snippet.Content.Contains("await", StringComparison.Ordinal) }),
                warnings = exact.Warnings }, web));
            Require(exact.Matches.Any(match => match.SymbolKey == key), "Exact method identity was not resolved.");
            // The installed sheet may also correlate its synchronous documentation author.
            var bodyMarker = author ? ".Descricao(" : "await";
            Require(exact.Snippets.Any(snippet => snippet.Content.Contains(bodyMarker, StringComparison.Ordinal)),
                author ? "The returned source does not reach the documentation body." : "The returned source does not reach the async method body.");
            Require(exact.Documentation.Any(link => link.ElementId == sheet.GetProperty("element").GetProperty("id").GetString()), "Missing reciprocal same-commit documentation.");
            var cached = await search.SearchAsync(request with { Query = key, SymbolKey = null }, default);
            Require(cached.Matches.Any(match => match.SymbolKey == key), "The cached-client query lost the XML identity.");
            var signature = exact.Matches.First(match => match.SymbolKey == key).QualifiedName.Split('(')[0];
            var shortName = string.Join('.', signature.Split('.').TakeLast(2));
            var named = await search.SearchAsync(request with { Query = shortName, SymbolKey = null }, default);
            Require(named.Matches.Any(match => match.SymbolKey == key), "Type.Method did not resolve the indexed declaration.");
            var wrongPrefix = await search.SearchAsync(request with { Query = shortName[..^1], SymbolKey = null }, default);
            Require(wrongPrefix.Matches.Count == 0, "An incomplete method prefix resolved a different identity.");
            if (key.Contains("CustomActionHookAsync", StringComparison.Ordinal))
            {
                var body = exact.Snippets.Single();
                Require(body.File.Contains("/Custon/", StringComparison.Ordinal), "The generated partial signature hid the custom implementation.");
                var narrowed = await search.SearchAsync(request with { File = body.File }, default);
                Require(narrowed.Matches.Any(match => match.SymbolKey == key) && narrowed.Snippets.Any(snippet => snippet.File == body.File), "The implementation file hint rejected its owning symbol.");
            }
            checks.Add(new { symbolKey = key, role = author ? "documentation-author" : "implementation", exact = true, cachedQuery = true, shortName = true, wrongPrefixRejected = true,
                snippet = exact.Snippets.Select(snippet => new { snippet.File, snippet.StartLine, snippet.EndLine, characters = snippet.Content.Length }).ToArray(), reciprocalDocumentation = true });
        }
        Require(checks.Count > 0, "No implementation methods were checked.");
        var rejected = false;
        try
        {
            await search.SearchAsync(new() { Application = application, BuildId = buildId, CommitSha = new string('f', 40), Kind = "dsl" }, default);
        }
        catch (KeyNotFoundException) { rejected = true; }
        Require(rejected, "A different commit was silently substituted.");
        TestContext.WriteLine(JsonSerializer.Serialize(new { application, operation, commitSha = commit, buildId, databaseMode = "read-only probe", migrationsStarted = false,
            consumer = "candidate build; production service unchanged", wrongCommitRejected = true, checks }, web));

        static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
