using System.Text.Json;
using Central.BusinessMcp;
using Json.Schema;

namespace Yeshua.Central.BusinessMcp.Tests;

public sealed class DocumentedDiscoveryTests
{
    [Fact]
    public void PackagedClinicaExplainsTemplatesAndTheReviewRequiredToFinishARecord()
    {
        var catalog = PublishedBusinessCatalog.Load();
        var guide = catalog.Documentation.ApplicationDocument("Clinica")!.Value;
        Assert.Equal("application", guide.GetProperty("element").GetProperty("kind").GetString());
        Assert.Contains("PreverRecorrenciaConsultas", guide.GetProperty("behavior").GetString());
        var guidePage = Page(catalog, new { application = "Clinica", element = "Clinica/application" });
        Assert.True(BusinessDiscoveryContract.OperationsOutput.Deserialize<JsonSchema>()!.Evaluate(guidePage).IsValid);
        JsonElement Operation(string name) => Page(catalog, new { application = "Clinica", operation = "Clinica.Clinica.Atendimentos." + name }).GetProperty("operations")[0];
        var saveTemplate = Operation("SalvarModeloResumo");
        Assert.Contains("Id=0", saveTemplate.GetProperty("documentation").GetProperty("behavior").GetString());
        var templateFields = saveTemplate.GetProperty("inputSchema").GetProperty("properties");
        Assert.Contains("Zero", templateFields.GetProperty("id").GetProperty("description").GetString());
        Assert.Contains("2000", templateFields.GetProperty("campos").GetProperty("items").GetProperty("properties").GetProperty("instrucao").GetProperty("description").GetString());
        var finish = Operation("FinalizarRegistro");
        Assert.Contains("Revisado=true", finish.GetProperty("documentation").GetProperty("behavior").GetString());
        Assert.Contains("CorrigirRegistro", finish.GetProperty("documentation").GetProperty("behavior").GetString());
        Assert.Contains("concorrência", finish.GetProperty("inputSchema").GetProperty("properties").GetProperty("versao").GetProperty("description").GetString());
        var search = Page(catalog, new { application = "Clinica", query = "personalizar resumo", limit = 50 });
        Assert.Contains(search.GetProperty("operations").EnumerateArray(), item => item.GetProperty("id").GetString()!.EndsWith(".SalvarModeloResumo"));
    }

    [Fact]
    public void PackagedClinicaCatalogExplainsTheActualAgendaToRecurrenceJourney()
    {
        var catalog = PublishedBusinessCatalog.Load();
        var page = Page(catalog, new { application = "Clinica", query = "repetir consultas", limit = 50 });
        var found = page.GetProperty("operations").EnumerateArray().ToArray();
        var preview = Assert.Single(found, o => o.GetProperty("id").GetString()!.EndsWith(".PreverRecorrenciaConsultas"));
        var confirm = Assert.Single(found, o => o.GetProperty("id").GetString()!.EndsWith(".ConfirmarRecorrenciaConsultas"));
        var document = preview.GetProperty("documentation");
        Assert.Contains("ConsultarAtendimentos", document.GetProperty("behavior").GetString());
        Assert.Contains("ConsultarServicosAgendamento", document.GetProperty("behavior").GetString());
        Assert.Contains("ConfirmarRecorrenciaConsultas", document.GetProperty("behavior").GetString());
        Assert.Contains("30 minutos", document.GetProperty("behavior").GetString());
        var fields = preview.GetProperty("inputSchema").GetProperty("properties");
        Assert.Equal("2027-01-05T14:00", fields.GetProperty("dataInicio").GetProperty("examples")[0].GetString());
        Assert.Contains("sem segundos", fields.GetProperty("dataInicio").GetProperty("x-yeshua-documentation").GetProperty("behavior").GetString());
        Assert.Equal(7, fields.GetProperty("intervaloDias").GetProperty("enum")[0].GetInt32());
        Assert.Equal(14, fields.GetProperty("intervaloDias").GetProperty("enum")[1].GetInt32());
        Assert.Contains("modeloConsulta", fields.GetProperty("servicoId").GetProperty("x-yeshua-documentation").GetProperty("behavior").GetString(), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("MESMAS escolhas", confirm.GetProperty("documentation").GetProperty("behavior").GetString());
        Assert.True(preview.GetProperty("requiresAuthentication").GetBoolean());
        Assert.True(BusinessDiscoveryContract.OperationsOutput.Deserialize<JsonSchema>()!.Evaluate(page).IsValid);
        foreach (var reference in document.GetProperty("references").EnumerateArray().Where(r => r.GetProperty("kind").GetString() == "operation"))
            Assert.Single(Page(catalog, new { application = "Clinica", operation = reference.GetProperty("target").GetString() }).GetProperty("operations").EnumerateArray());
    }

    [Fact]
    public void ExistingDiscoveryFindsTheSameOperationsByBusinessTermsAccentsAndWords()
    {
        var catalog = Catalog();
        foreach (var query in new[] { "repetir consultas", "RECORRÊNCIA", "quero agendar toda semana", "consulta quinzenal", "como faço para repetir consultas" })
        {
            var page = Page(catalog, new { application = "Clinica", query, limit = 1 });
            Assert.Equal(2, page.GetProperty("total").GetInt32());
            Assert.Single(page.GetProperty("operations").EnumerateArray());
            var next = page.GetProperty("next").GetProperty("arguments");
            Assert.True(JsonSchema.FromText(BusinessDiscoveryContract.OperationsInput).Evaluate(next).IsValid);
            var second = JsonSerializer.SerializeToElement(catalog.OperationsPage(next), Web);
            Assert.Equal(JsonValueKind.Null, second.GetProperty("next").ValueKind);
            Assert.NotEqual(page.GetProperty("operations")[0].GetProperty("id").GetString(), second.GetProperty("operations")[0].GetProperty("id").GetString());
        }
    }

    [Fact]
    public void ExactDiscoveryReturnsTheCompleteDocumentAndTheActualInputContractWithoutExecutingAnything()
    {
        var catalog = Catalog();
        var page = Page(catalog, new { application = "Clinica", operation = "Clinica.Preview" });
        Assert.True(BusinessDiscoveryContract.OperationsOutput.Deserialize<JsonSchema>()!.Evaluate(page).IsValid);
        var operation = page.GetProperty("operations")[0];
        Assert.Equal("Revisar antes de confirmar", operation.GetProperty("documentation").GetProperty("objective").GetString());
        var input = operation.GetProperty("inputSchema").GetProperty("properties").GetProperty("intervaloDias");
        Assert.Equal("integer", input.GetProperty("type").GetString());
        Assert.Equal(7, input.GetProperty("enum")[0].GetInt32());
        Assert.Equal("Semanal", input.GetProperty("x-yeshua-options")[0].GetProperty("description").GetString());
        Assert.Equal("Clinica.Confirm", operation.GetProperty("documentation").GetProperty("references")[0].GetProperty("target").GetString());
    }

    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);
    private static JsonElement Page(TrustedBusinessCatalog catalog, object args) => JsonSerializer.SerializeToElement(catalog.OperationsPage(JsonSerializer.SerializeToElement(args, Web)), Web);
    private static TrustedBusinessCatalog Catalog()
    {
        using var document = JsonDocument.Parse("""
        {"openapi":"3.1.0","paths":{
          "/preview":{"post":{"operationId":"Clinica.Preview","description":"Previsão de consultas",
            "x-yeshua-documentation":{"objective":"Revisar antes de confirmar","terms":["repetir consultas","recorrência","agendar toda semana","consulta quinzenal"],"references":[{"kind":"operation","target":"Clinica.Confirm"}]},
            "requestBody":{"content":{"application/json":{"schema":{"type":"object","properties":{
              "intervaloDias":{"type":"integer","enum":[7,14],"x-yeshua-options":[{"id":7,"description":"Semanal"},{"id":14,"description":"Quinzenal"}]}
            }}}}},"responses":{"200":{"content":{"application/json":{"schema":{"type":"object"}}}}}}},
          "/confirm":{"post":{"operationId":"Clinica.Confirm","description":"Confirmar consultas",
            "x-yeshua-documentation":{"terms":["repetir consultas","recorrência","agendar toda semana","consulta quinzenal"]},
            "requestBody":{"content":{"application/json":{"schema":{"type":"object","properties":{}}}}},
            "responses":{"200":{"content":{"application/json":{"schema":{"type":"object"}}}}}}}
        }}
        """);
        return new([new("Clinica", new Uri("https://catalog.test/apps/clinica/"), document.RootElement.Clone(), [])]);
    }
}
