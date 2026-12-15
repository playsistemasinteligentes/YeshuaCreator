using System.Text.Json;
using Central.BusinessMcp;
using Json.Schema;

namespace Yeshua.Central.BusinessMcp.Tests;

public sealed class DocumentationCorrelationTests
{
    [Fact]
    public void OrdinaryOperationDiscoveryAlreadyContainsExactSourceNavigation()
    {
        var root = System.Text.Json.Nodes.JsonNode.Parse("""
        {"openapi":"3.1.0","paths":{"/run":{"post":{"operationId":"Run","requestBody":{"content":{"application/json":{"schema":{"type":"object","properties":{"value":{"type":"integer"}}}}}},"responses":{"200":{"description":"OK","content":{"application/json":{"schema":{"type":"object"}}}}}}}},
         "x-yeshua-source":{"commitSha":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"},
         "x-yeshua-elements":{"Clinica/operation/Run":{"element":{"id":"Clinica/operation/Run","application":"Clinica","kind":"operation","name":"Run"},"operationId":"Run","description":"Run",
           "documentationSource":{"kind":"function","symbolKey":"Example.Studio|M:Example.DocumentRun"},
           "sourceSymbols":[{"kind":"function","role":"implementation","symbolKey":"Example.Code|M:Example.Run(System.Int32)"}]}}}
        """)!;
        root["paths"]!["/run"]!["post"]!["x-yeshua-documentation"] = root["x-yeshua-elements"]!["Clinica/operation/Run"]!.DeepClone();
        var catalog = new TrustedBusinessCatalog([new("Clinica", new Uri("https://example.test/apps/clinica/"), JsonSerializer.SerializeToElement(root), [])]);
        var original = Assert.Single(catalog.PublicOperations("Clinica"));
        var page = Page(catalog, new { application = "Clinica", operation = "Run" });
        var operation = page.GetProperty("operations")[0];
        var document = operation.GetProperty("documentation");
        var source = document.GetProperty("sourceSymbols")[0].GetProperty("navigation").GetProperty("arguments");
        Assert.Equal("Example.Code|M:Example.Run(System.Int32)", source.GetProperty("symbolKey").GetString());
        Assert.Equal(Commit, source.GetProperty("commitSha").GetString());
        Assert.Equal(Commit, document.GetProperty("sourceCommitSha").GetString());
        Assert.Equal("Example.Studio|M:Example.DocumentRun", document.GetProperty("documentationSource").GetProperty("navigation").GetProperty("arguments").GetProperty("symbolKey").GetString());
        Assert.Equal("Clinica/operation/Run", Assert.Single(catalog.Documentation.ForSymbols("Clinica", Commit,
            ["Example.Studio|M:Example.DocumentRun"])).ElementId);
        Assert.Equal(original.InputSchema.GetRawText(), operation.GetProperty("inputSchema").GetRawText());
        Assert.False(original.Documentation!.Value.TryGetProperty("sourceCommitSha", out _));
        Assert.True(BusinessDiscoveryContract.OperationsOutput.Deserialize<JsonSchema>()!.Evaluate(page).IsValid);
    }

    private const string Commit = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    private const string Key = "Example.Domain|P:Example.SesoesEntity.RecorrenciaId";
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    [Fact]
    public void TheSameSheetNavigatesTypedDocumentsForeignKeysAndExactSourceSnapshots()
    {
        var catalog = Catalog();
        var first = Page(catalog, new { application = "Clinica", element = "Clinica/entity/Sesoes", limit = 1 });
        Assert.True(BusinessDiscoveryContract.OperationsOutput.Deserialize<JsonSchema>()!.Evaluate(first).IsValid);
        Assert.Equal("entity", first.GetProperty("element").GetProperty("element").GetProperty("kind").GetString());
        Assert.Equal("relations", first.GetProperty("paginationTarget").GetString());
        var fieldArguments = first.GetProperty("element").GetProperty("relations")[0].GetProperty("navigation").GetProperty("arguments");
        Assert.True(JsonSchema.FromText(BusinessDiscoveryContract.OperationsInput).Evaluate(fieldArguments).IsValid);
        var field = JsonSerializer.SerializeToElement(catalog.OperationsPage(fieldArguments), Web).GetProperty("element");
        Assert.Equal("RecorrenciaId", field.GetProperty("element").GetProperty("name").GetString());
        var source = field.GetProperty("sourceSymbols")[0].GetProperty("navigation").GetProperty("arguments");
        Assert.Equal(Key, source.GetProperty("symbolKey").GetString());
        Assert.Equal(Commit, source.GetProperty("commitSha").GetString());
        Assert.False(source.TryGetProperty("query", out _));
        var back = Assert.Single(catalog.Documentation.ForSymbols("Clinica", Commit, [Key]));
        Assert.Equal(fieldArguments.GetProperty("element").GetString(), back.Navigation.GetProperty("arguments").GetProperty("element").GetString());
        Assert.Equal("field", back.Kind);
        var byFile = Assert.Single(catalog.Documentation.ForSourceRange("Clinica", Commit, "src/Studio/M000009.cs", 10, 12));
        Assert.Equal(back.ElementId, byFile.ElementId);
        Assert.Empty(catalog.Documentation.ForSourceRange("Clinica", Commit, "src/Studio/M000009.cs", 13, 20));
        var foreignKey = field.GetProperty("relations").EnumerateArray().Single(r => r.GetProperty("kind").GetString() == "foreignKey");
        var target = JsonSerializer.SerializeToElement(catalog.OperationsPage(foreignKey.GetProperty("navigation").GetProperty("arguments")), Web);
        Assert.Equal("Id", target.GetProperty("element").GetProperty("element").GetProperty("name").GetString());
    }

    [Fact]
    public void AnotherApplicationCommitOrOverloadIsNeverSubstitutedForTheExactReference()
    {
        var catalog = Catalog();
        Assert.Empty(catalog.Documentation.ForSymbols("Clinica", new string('b', 40), [Key]));
        Assert.Empty(catalog.Documentation.ForSymbols("Other", Commit, [Key]));
        Assert.Empty(catalog.Documentation.ForSymbols("Clinica", null, [Key]));
        Assert.Empty(catalog.Documentation.ForSymbols("Clinica", Commit, [Key.Replace("RecorrenciaId", "OtherField")]));
        Assert.Throws<ArgumentException>(() => catalog.OperationsPage(JsonSerializer.SerializeToElement(new { application = "Other", element = "Clinica/entity/Sesoes" })));
        Assert.Throws<ArgumentException>(() => catalog.OperationsPage(JsonSerializer.SerializeToElement(new { application = "Clinica", element = "Clinica/entity/Sesoes", operation = "Other" })));
    }

    private static JsonElement Page(TrustedBusinessCatalog catalog, object request) => JsonSerializer.SerializeToElement(catalog.OperationsPage(JsonSerializer.SerializeToElement(request)), Web);
    private static TrustedBusinessCatalog Catalog()
    {
        using var document = JsonDocument.Parse("""
        {"openapi":"3.1.0","paths":{},"x-yeshua-source":{"commitSha":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"},"x-yeshua-elements":{
          "Clinica/entity/Sesoes":{"element":{"id":"Clinica/entity/Sesoes","application":"Clinica","kind":"entity","name":"Sesoes"},"relations":[{"kind":"contains","target":"Clinica/entity/Sesoes/field/RecorrenciaId"}]},
          "Clinica/entity/Sesoes/field/RecorrenciaId":{"element":{"id":"Clinica/entity/Sesoes/field/RecorrenciaId","application":"Clinica","kind":"field","name":"RecorrenciaId","parent":"Clinica/entity/Sesoes"},"declaration":{"file":"src/Studio/M000009.cs","line":11},"sourceSymbols":[{"kind":"field","role":"contract","symbolKey":"Example.Domain|P:Example.SesoesEntity.RecorrenciaId"}],"relations":[{"kind":"belongsTo","target":"Clinica/entity/Sesoes"},{"kind":"foreignKey","target":"Clinica/entity/Series/field/Id"}]},
          "Clinica/entity/Series/field/Id":{"element":{"id":"Clinica/entity/Series/field/Id","application":"Clinica","kind":"field","name":"Id"},"relations":[{"kind":"inverse:foreignKey","target":"Clinica/entity/Sesoes/field/RecorrenciaId"}]}
        }}
        """);
        return new([new("Clinica", new Uri("https://example.test/apps/clinica/"), document.RootElement.Clone(), [])]);
    }
}
