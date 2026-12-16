using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Central.BusinessMcp;
using Json.Schema;

namespace Yeshua.OperationalIntelligence.Api.Tests;

[TestClass]
public sealed class MemoriasKnowledgeTests
{
    [TestMethod]
    [TestCategory("OfflineCatalogIntegration")]
    public void NativeMemoriasCatalogGuidesDiscoveryAndSeparatesLegacyOptionsFromReturnedStatus()
    {
        var path = Environment.GetEnvironmentVariable("YESHUA_MEMORIAS_CATALOG");
        var repository = Environment.GetEnvironmentVariable("YESHUA_KNOWLEDGE_REPOSITORY");
        if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(repository))
            Assert.Inconclusive("Export the native Memorias catalog and explicitly provide its path and source repository.");
        using var json = JsonDocument.Parse(File.ReadAllText(path!));
        var catalog = new TrustedBusinessCatalog([new("Memorias", new Uri("https://playsis.com.br/apps/memorias/"), json.RootElement.Clone(), [])]);
        var web = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        JsonElement Page(object arguments) => JsonSerializer.SerializeToElement(catalog.OperationsPage(JsonSerializer.SerializeToElement(arguments)), web);
        foreach (var (query, operation) in new[]
        {
            ("gerar vídeo", "Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum"),
            ("rotacionar imagem", "Memorias.Memorias.Fotos.GirarFoto"),
            ("continuar publicação", "Memorias.Memorias.YouTube.RetomarPublicacaoYouTube"),
            ("listar canais", "Memorias.Memorias.YouTube.ListarConexoesYouTube")
        })
            Assert.IsTrue(Page(new { application = "Memorias", query, limit = 50 }).GetProperty("operations")
                .EnumerateArray().Any(item => item.GetProperty("id").GetString() == operation), query);

        var request = Page(new { application = "Memorias", operation = "Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum" })
            .GetProperty("operations").EnumerateArray().Single().GetProperty("documentation");
        Assert.IsTrue(request.GetProperty("behavior").GetString()!.Contains("PublicacaoAlbumId", StringComparison.Ordinal));
        var relations = request.GetProperty("relations").EnumerateArray().ToArray();
        Assert.IsTrue(relations.Any(relation => relation.GetProperty("target").GetString()!.Contains("ListarConexoesYouTube", StringComparison.Ordinal)));
        foreach (var relation in relations)
        {
            var linked = Page(relation.GetProperty("navigation").GetProperty("arguments"));
            Assert.IsTrue(linked.TryGetProperty("element", out _));
        }

        const string StatusElement = "Memorias/entity/PublicacaoAlbum/field/Status";
        const string ReadPublication = "Memorias.HTTP.POST./yapi/PublicacaoAlbum/ReadPublicacaoAlbum";
        var readDoc = Page(new { application = "Memorias", operation = ReadPublication }).GetProperty("operations")
            .EnumerateArray().Single().GetProperty("documentation");
        var statusRelation = readDoc.GetProperty("relations").EnumerateArray()
            .Single(relation => relation.GetProperty("kind").GetString() == "references"
                && relation.GetProperty("target").GetString() == StatusElement);
        var status = Page(statusRelation.GetProperty("navigation").GetProperty("arguments")).GetProperty("element");
        var optionIds = status.GetProperty("options").EnumerateArray().Select(option => option.GetProperty("id").GetInt32()).Order().ToArray();
        CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, optionIds, "Keep the existing application options.");
        var source = File.ReadAllText(Path.Combine(repository!, "src/CQRS/Application/Yeshua.Memorias.CQRS.Application.Command/Receivers/Custon/Saga/PublicarAlbumYouTube/MemoriasPublicationSupport.cs"));
        var runtimeIds = Regex.Matches(source, @"public const int \w+ = (\d+);")
            .Select(match => int.Parse(match.Groups[1].Value)).Order().ToArray();
        var returnedIds = status.GetProperty("returnedValues").EnumerateArray().Select(value => value.GetProperty("id").GetInt32()).Order().ToArray();
        Assert.IsTrue(runtimeIds.Length > 0);
        CollectionAssert.AreEqual(runtimeIds, returnedIds, "The documentary return values must match the existing saga constants.");

        var operations = catalog.PublicOperations("Memorias");
        var read = operations.Single(operation => operation.Id == ReadPublication);
        var update = operations.Single(operation => operation.Id == "Memorias.HTTP.PUT./yapi/PublicacaoAlbum/PutPublicacaoAlbum");
        JsonElement StatusSchema(BusinessOperation operation, string typeName) => operation.OutputSchema.GetProperty("$defs")
            .EnumerateObject().Single(type => type.Name.StartsWith(typeName + "_", StringComparison.Ordinal))
            .Value.GetProperty("properties").GetProperty("status");
        var updatedEntityStatus = StatusSchema(update, "PublicacaoAlbumEntity");
        Assert.IsTrue(updatedEntityStatus.GetProperty("x-yeshua-documentation").TryGetProperty("returnedValues", out _));
        foreach (var field in new[] { StatusSchema(read, "PublicacaoAlbumDTO"), updatedEntityStatus })
        {
            var responseValue = JsonSchema.FromText(field.GetRawText());
            Assert.IsTrue(responseValue.Evaluate(JsonValue.Create(1)).IsValid, "A historical integer status remains readable.");
            Assert.IsTrue(responseValue.Evaluate(JsonValue.Create(10)).IsValid, "A status written by the saga must be readable.");
            Assert.IsFalse(responseValue.Evaluate(JsonValue.Create("10")).IsValid, "The wire type stays an integer.");
        }

        Assert.IsFalse(catalog.PublicOperations("Memorias").Any(operation => operation.Id.Contains("ReservarCanalStandard", StringComparison.Ordinal)));
        Assert.IsFalse(json.RootElement.GetProperty("x-yeshua-elements").TryGetProperty("Memorias/entity/CanalStandard", out _));
    }
}
