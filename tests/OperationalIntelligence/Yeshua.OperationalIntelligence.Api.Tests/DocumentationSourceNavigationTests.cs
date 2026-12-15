using System.Text.Json;
using Central.BusinessMcp;
using Json.Schema;
using Yeshua.OperationalIntelligence.Api.Application;
using Yeshua.OperationalIntelligence.Api.Contracts;
using Yeshua.OperationalIntelligence.Api.Modules.Mcp;
using Yeshua.OperationalIntelligence.Api.Repositories;

namespace Yeshua.OperationalIntelligence.Api.Tests;

[TestClass]
public sealed class DocumentationSourceNavigationTests
{
    private const string Commit = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    private const string Key = "Example.Code|M:Example.Run(System.Int32)";
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    [TestMethod]
    public async Task DocumentToExactSymbolAndBackUsesTheExistingToolsAndTheSameCommit()
    {
        var catalog = Catalog(); var repository = new Repository(); var search = new SourceSearch(repository, businessCatalog: catalog);
        var document = JsonSerializer.SerializeToElement(catalog.OperationsPage(JsonSerializer.SerializeToElement(new { application = "Clinica", element = "Clinica/operation/Run" })), Web);
        var arguments = document.GetProperty("element").GetProperty("sourceSymbols")[0].GetProperty("navigation").GetProperty("arguments");
        Assert.IsTrue(JsonSchema.FromText(JsonSerializer.Serialize(McpToolSchemas.SourceSearch())).Evaluate(arguments).IsValid);
        var result = await search.SearchAsync(arguments.Deserialize<SourceExplorationRequest>(Web)!, default);
        Assert.AreEqual(Key, repository.Function!.SymbolKey);
        Assert.AreEqual(Commit, repository.Function.CommitSha);
        Assert.AreEqual("", repository.Function.Function);
        Assert.AreEqual(1, repository.SymbolCalls);
        Assert.AreEqual("operation", result.Documentation.Single().Kind);
        var back = result.Documentation.Single().Navigation.GetProperty("arguments");
        Assert.AreEqual("Clinica/operation/Run", back.GetProperty("element").GetString());
        Assert.IsTrue(BusinessDiscoveryContract.OperationsOutput.Deserialize<JsonSchema>()!.Evaluate(JsonSerializer.SerializeToElement(catalog.OperationsPage(back), Web)).IsValid);
        Assert.IsTrue(JsonSchema.FromText(McpOutputSchemas.For("yeshua_source_search").GetRawText()).Evaluate(JsonSerializer.SerializeToElement(result, Web)).IsValid);
        Assert.IsTrue(result.Next.All(next => next.Arguments.CommitSha == Commit && next.Arguments.BuildId == repository.Build.BuildId));
        var sourceFile = result.Next.First(next => next.Arguments.Kind == "file").Arguments;
        Assert.IsNull(sourceFile.SymbolKey);
        Assert.IsTrue(result.Next.Any(next => next.Arguments.SymbolKey == Repository.CalleeKey && next.Arguments.Query is null));
    }

    [TestMethod]
    public async Task ACodeExcerptCanFindItsDocumentationByDeclarationsAndSemanticReferences()
    {
        var catalog = Catalog(); var repository = new Repository(); var search = new SourceSearch(repository, businessCatalog: catalog);
        var result = await search.SearchAsync(new() { Application = "Clinica", Kind = "file", File = "src/Example.cs", IncludeContent = true }, default);
        Assert.AreEqual(1, repository.RangeCalls);
        Assert.AreEqual("Clinica/operation/Run", result.Documentation.Single().ElementId);
    }

    [TestMethod]
    public async Task AnotherSourceVersionNeverReceivesCurrentDocumentationAndWrongSnapshotIsRejected()
    {
        var repository = new Repository { CommitSha = new string('b', 40) };
        var search = new SourceSearch(repository, businessCatalog: Catalog());
        var result = await search.SearchAsync(new() { Application = "Clinica", Kind = "function", SymbolKey = Key }, default);
        Assert.AreEqual(0, result.Documentation.Count);
        Assert.IsTrue(result.Warnings.Any(w => w.Contains("outra versao")));
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => search.SearchAsync(new() { Application = "Clinica", Kind = "function", SymbolKey = Key, CommitSha = Commit }, default));
    }

    private static TrustedBusinessCatalog Catalog()
    {
        using var doc = JsonDocument.Parse("""
        {"openapi":"3.1.0","paths":{},"x-yeshua-source":{"commitSha":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"},"x-yeshua-elements":{
          "Clinica/operation/Run":{"element":{"id":"Clinica/operation/Run","application":"Clinica","kind":"operation","name":"Run"},"declaration":{"file":"src/Example.cs","line":2},"sourceSymbols":[{"kind":"function","role":"implementation","symbolKey":"Example.Code|M:Example.Run(System.Int32)"}]}
        }}
        """);
        return new([new("Clinica", new Uri("https://example.test/apps/clinica/"), doc.RootElement.Clone(), [])]);
    }

    private sealed class Repository : ISourceContextRepository
    {
        public const string CalleeKey = "Example.Code|M:Example.Save(System.String)";
        public string CommitSha { get; set; } = Commit;
        public BuildSummary Build => new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Clinica", "1", CommitSha, "Yeshua.sln", new DateTime(2026, 12, 15));
        public FunctionSearchRequest? Function;
        public int SymbolCalls;
        public int RangeCalls;
        public Task<SourceContextResponse> SearchFunctionAsync(FunctionSearchRequest request, CancellationToken token)
        {
            SymbolCalls++; Function = request;
            return Task.FromResult(new SourceContextResponse(Build,
                [new(Guid.NewGuid(), "EXACT_SYMBOL", "METHOD", "Example.Run(int)", "src/Example.cs", 2, 3, Key)], [],
                [new("DOWNSTREAM", 1, "Run -> Save", "src/Example.cs", 3, false, CalleeKey)], [new() { File = "src/Example.cs" }], []));
        }
        public Task<SourceContextResponse> DiscoverFilesAsync(SourceDiscoveryRequest request, CancellationToken token) => Task.FromResult(new SourceContextResponse(Build, [], [], [], [new() { File = "src/Example.cs" }], []));
        public Task<IReadOnlyList<string>> GetSymbolKeysInRangeAsync(Guid buildId, string file, int start, int end, CancellationToken token)
        { RangeCalls++; return Task.FromResult<IReadOnlyList<string>>([Key]); }
        public Task<IReadOnlyList<SourceFileContent>> GetSourceContentsAsync(Guid build, IReadOnlyList<string> files, CancellationToken token) => Task.FromResult<IReadOnlyList<SourceFileContent>>([new("src/Example.cs", "SOURCE", "USE_CASE", "APPLICATION", true, "THIS_FILE", "class Example {\nvoid Run(int i) {\nSave(i.ToString());\n}\n}")]);
        public Task<IReadOnlyList<ApplicationSummary>> GetApplicationsAsync(CancellationToken token) => throw new NotSupportedException();
        public Task<IReadOnlyList<BuildSummary>> GetBuildsAsync(string application, CancellationToken token) => throw new NotSupportedException();
        public Task<SourceContextResponse> SearchFieldAsync(FieldSearchRequest request, CancellationToken token) => throw new NotSupportedException();
        public Task<SourceContextResponse> SearchClassAsync(ClassSearchRequest request, CancellationToken token) => throw new NotSupportedException();
        public Task<SourceContextResponse> SearchFilesAsync(FileSearchRequest request, CancellationToken token) => throw new NotSupportedException();
        public Task<IReadOnlyList<SourceFileHistory>> GetFileHistoryAsync(Guid buildId, IReadOnlyList<string> files, CancellationToken token) => throw new NotSupportedException();
    }
}
