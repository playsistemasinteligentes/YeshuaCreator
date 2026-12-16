using System.Text.Json;
using System.Text.RegularExpressions;
using Central.BusinessMcp;

namespace Yeshua.OperationalIntelligence.Api.Tests;

[TestClass]
public sealed class MemoriasKnowledgeTests
{
    [TestMethod]
    [TestCategory("OfflineCatalogIntegration")]
    public void NativeMemoriasCatalogGuidesDiscoveryAndKeepsRuntimeStatusIds()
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

        var status = Page(new { application = "Memorias", element = "Memorias/entity/PublicacaoAlbum/field/Status" }).GetProperty("element");
        var optionIds = status.GetProperty("options").EnumerateArray().Select(option => option.GetProperty("id").GetInt32()).Order().ToArray();
        var source = File.ReadAllText(Path.Combine(repository!, "src/CQRS/Application/Yeshua.Memorias.CQRS.Application.Command/Receivers/Custon/Saga/PublicarAlbumYouTube/MemoriasPublicationSupport.cs"));
        var runtimeIds = Regex.Matches(source, @"public const int \w+ = (\d+);")
            .Select(match => int.Parse(match.Groups[1].Value)).Order().ToArray();
        Assert.IsTrue(runtimeIds.Length > 0);
        CollectionAssert.AreEqual(runtimeIds, optionIds, "The documented option IDs must match the existing saga constants.");
        Assert.IsFalse(catalog.PublicOperations("Memorias").Any(operation => operation.Id.Contains("ReservarCanalStandard", StringComparison.Ordinal)));
        Assert.IsFalse(json.RootElement.GetProperty("x-yeshua-elements").TryGetProperty("Memorias/entity/CanalStandard", out _));
    }
}
