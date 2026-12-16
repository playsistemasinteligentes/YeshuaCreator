using System.Text.Json;
using Central.BusinessMcp;

namespace Yeshua.OperationalIntelligence.Api.Tests;

[TestClass]
public sealed class ClinicaTermDerivationsTests
{
    [TestMethod]
    [TestCategory("OfflineCatalogIntegration")]
    public void NativeClinicaCatalogDistinguishesSchedulingFromStartingAnAppointment()
    {
        var path = Environment.GetEnvironmentVariable("YESHUA_CLINICA_CATALOG");
        if (string.IsNullOrWhiteSpace(path))
            Assert.Inconclusive("Export the native Clinica catalog and provide its path in YESHUA_CLINICA_CATALOG.");

        using var json = JsonDocument.Parse(File.ReadAllText(path!));
        var catalog = new TrustedBusinessCatalog([new("Clinica", new Uri("https://playsis.com.br/apps/clinica/"), json.RootElement, [])]);
        var web = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        JsonElement Page(object arguments) => JsonSerializer.SerializeToElement(catalog.OperationsPage(JsonSerializer.SerializeToElement(arguments)), web);

        const string scheduling = "Clinica.Clinica.Atendimentos.AgendarAtendimento";
        const string starting = "Clinica.Clinica.Atendimentos.IniciarAtendimento";
        foreach (var (query, expected) in new[]
        {
            ("criar sessão", scheduling),
            ("criar consulta", scheduling),
            ("novo agendamento", scheduling),
            ("EU PRECISO CRIAR UMA SESSAO NOVA", scheduling),
            ("iniciar atendimento", starting),
            ("começar a consulta", starting),
            ("iniciar sessão", starting),
            ("ver agenda", "Clinica.Clinica.Atendimentos.ConsultarAtendimentos"),
            ("agendar toda semana", "Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas"),
            ("confirmar série", "Clinica.Clinica.Atendimentos.ConfirmarRecorrenciaConsultas")
        })
        {
            var page = Page(new { application = "Clinica", query });
            var operations = page.GetProperty("operations");
            Assert.IsTrue(operations.GetArrayLength() > 0, query);
            Assert.AreEqual(expected, operations[0].GetProperty("id").GetString(), query);
            if (expected == scheduling)
                Assert.IsFalse(operations.EnumerateArray().Any(operation => operation.GetProperty("id").GetString() == starting), query);
            Console.WriteLine($"{query} → {expected}");
        }

        var schedulingDoc = Page(new { application = "Clinica", operation = scheduling })
            .GetProperty("operations").EnumerateArray().Single().GetProperty("documentation");
        var schedulingTerms = schedulingDoc.GetProperty("termDerivations").EnumerateArray().Single();
        Assert.AreEqual("agendar consulta", schedulingTerms.GetProperty("canonical").GetString());
        CollectionAssert.IsSubsetOf(new[] { "criar sessão", "criar consulta", "novo agendamento" },
            schedulingTerms.GetProperty("variants").EnumerateArray().Select(term => term.GetString()).ToArray());

        var elementPage = Page(new { application = "Clinica", element = "Clinica/entity/Sesoes", limit = 50 });
        var sessions = elementPage.GetProperty("element");
        var entityTerms = sessions.GetProperty("termDerivations").EnumerateArray().Single();
        Assert.AreEqual("sessão", entityTerms.GetProperty("canonical").GetString());
        Assert.IsTrue(entityTerms.GetProperty("variants").EnumerateArray().Any(term => term.GetString() == "consulta"));
        Assert.IsTrue(sessions.GetProperty("terms").EnumerateArray().Any(term => term.GetString() == "agenda"));

        var related = new List<string?>();
        while (true)
        {
            related.AddRange(elementPage.GetProperty("element").GetProperty("relations").EnumerateArray()
                .Select(relation => relation.GetProperty("target").GetString()));
            var next = elementPage.GetProperty("next");
            if (next.ValueKind == JsonValueKind.Null) break;
            elementPage = Page(next.GetProperty("arguments"));
        }
        Assert.AreEqual(1, related.Count(target => target == $"Clinica/operation/{scheduling}"));
        Assert.AreEqual(1, related.Count(target => target == $"Clinica/operation/{starting}"));
    }
}
