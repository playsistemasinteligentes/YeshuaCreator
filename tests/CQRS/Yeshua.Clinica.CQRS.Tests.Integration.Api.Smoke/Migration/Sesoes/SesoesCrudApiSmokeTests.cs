// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeIntegrationApiSmokeCrudTestMigration
// </yeshua>

using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace Yeshua.Clinica.CQRS.Tests.Integration.Api.Smoke.Migration.Sesoes;

[SmokeTestOrder(28)]
public partial class SesoesCrudApiSmokeTests : ApiIntegrationTestBase
{
    private const string CreateEndpoint = "yapi/Sesoes/PostSesoes";
    private const string ReadEndpoint = "yapi/Sesoes/ReadSesoes";
    private const string UpdateEndpoint = "yapi/Sesoes/PutSesoes";
    private const string DeleteEndpoint = "yapi/Sesoes/DeleteSesoes";

    public async Task ExecuteAsync()
    {
        using var client = await CreateAuthenticatedClientAsync();
        Task? customExecution = null;
        CustomizeExecution(client, ref customExecution);
        if (customExecution != null) { await customExecution; return; }

        var createPayload = BuildCreatePayload();
        CustomizeCreatePayload(createPayload);
        using var createResponse = await client.PostAsJsonAsync(CreateEndpoint, createPayload, JsonOptions);
        var createState = await ApiResponseAssertions.ReadSuccessStateAsync(createResponse);
        var createdId = ApiJson.GetRequiredProperty(createState, "data", "id");
        ApiResponseAssertions.AssertNodeHasValue(createdId, "created id");
        ApiSmokeTestContext.RegisterCreatedId("Sesoes", createdId);

        var initialDeletePayload = BuildDeletePayload(createPayload, createdId);
        CustomizeDeletePayload(initialDeletePayload);
        ApiSmokeTestContext.RegisterDeletePayload("Sesoes", initialDeletePayload);

        var readPayload = BuildReadByIdPayload(createdId);
        CustomizeReadPayload(readPayload);
        using var readResponse = await client.PostAsJsonAsync(ReadEndpoint, readPayload, JsonOptions);
        var readState = await ApiResponseAssertions.ReadSuccessStateAsync(readResponse);
        var readAssertionHandled = false;
        CustomizeReadAssertion(readState, createdId, ref readAssertionHandled);
        if (!readAssertionHandled)
            ApiResponseAssertions.AssertReadContainsId(readState, createdId, "id");

        var updatePayload = BuildUpdatePayload(createPayload, createdId);
        CustomizeUpdatePayload(updatePayload);
        using var updateResponse = await client.PutAsJsonAsync(UpdateEndpoint, updatePayload, JsonOptions);
        var updateState = await ApiResponseAssertions.ReadSuccessStateAsync(updateResponse);
        var updatedId = ApiJson.GetRequiredProperty(updateState, "data", "id");
        ApiResponseAssertions.AssertSameJsonValue(createdId, updatedId, "updated id");

        var deletePayload = BuildDeletePayload(updatePayload, createdId);
        CustomizeDeletePayload(deletePayload);
        ApiSmokeTestContext.RegisterDeletePayload("Sesoes", deletePayload);
    }

    public async Task DeleteAsync()
    {
        if (!ApiSmokeTestContext.TryGetDeletePayload("Sesoes", out var deletePayload))
            return;

        using var client = await CreateAuthenticatedClientAsync();
        using var deleteResponse = await client.SendJsonAsync(HttpMethod.Delete, DeleteEndpoint, deletePayload, JsonOptions);
        var deleteState = await ApiResponseAssertions.ReadSuccessStateAsync(deleteResponse);
        var deletedId = ApiJson.GetRequiredProperty(deleteState, "data", "id");
        var expectedId = ApiJson.GetRequiredProperty(deletePayload, "Id");
        ApiResponseAssertions.AssertSameJsonValue(expectedId, deletedId, "deleted id");
    }

    private static JsonObject BuildCreatePayload()
    {
        return new JsonObject
        {
            ["PacienteId"] = ApiSmokeTestContext.GetRequiredCreatedId("Paciente", "PacienteId"),
            ["DataInicio"] = DateTime.UtcNow,
            ["DataFim"] = DateTime.UtcNow,
            ["StatusAgendamento"] = 0,
            ["StatusProntuario"] = 0,
            ["Prontuario"] = ApiTestData.Text("Sesoes Prontuario", 80),
            ["QueixaPrincipal"] = ApiTestData.Text("Sesoes QueixaPrincipal", 80),
            ["RegistroDocumental"] = ApiTestData.Text("Sesoes RegistroDocumental", 80),
            ["SintomasRelatados"] = ApiTestData.Text("Sesoes SintomasRelatados", 80),
            ["MudancasDesdeUltimaSessaao"] = 1,
            ["ComportamentoObservado"] = ApiTestData.Text("Sesoes ComportamentoObservado", 80),
            ["EstadoEmocionalGeral"] = ApiTestData.Text("Sesoes EstadoEmocionalGeral", 80),
            ["DiscursoPensamentos"] = ApiTestData.Text("Sesoes DiscursoPensamentos", 80),
            ["UsoMedicacao"] = ApiTestData.Text("Sesoes UsoMedicacao", 80),
            ["TecnicasUtilizadas"] = ApiTestData.Text("Sesoes TecnicasUtilizadas", 80),
            ["QuestionamentosReflexoesAbordadas"] = ApiTestData.Text("Sesoes QuestionamentosReflexoesAbordadas", 80),
            ["ExerciciosTarefasSugeridas"] = ApiTestData.Text("Sesoes ExerciciosTarefasSugeridas", 80),
            ["DiagnoosticoHipoteseDiagnoostica"] = ApiTestData.Text("Sesoes DiagnoosticoHipoteseDiagnoostica", 80),
            ["ObjetivosCurtoPrazo"] = ApiTestData.Text("Sesoes ObjetivosCurtoPrazo", 80),
            ["ObjetivosLongoPrazo"] = ApiTestData.Text("Sesoes ObjetivosLongoPrazo", 80),
            ["FrequenciaSugeridaSessooes"] = ApiTestData.Text("Sesoes FrequenciaSugeridaSessooes", 80),
            ["EncaminhamentoOutrosProfissionais"] = ApiTestData.Text("Sesoes EncaminhamentoOutrosProfissionais", 80),
            ["InformacoesRelevantesFuturasConsultas"] = ApiTestData.Text("Sesoes InformacoesRelevantesFuturasConsultas", 80),
            ["FeedbackPacienteSobreProcessoTerapeeutico"] = ApiTestData.Text("Sesoes FeedbackPacienteSobreProcessoTerapeeutico", 80),
            ["ServicoId"] = ApiSmokeTestContext.GetRequiredCreatedId("Servico", "ServicoId"),
            ["MovimentacaoFinanceiraId"] = ApiSmokeTestContext.GetRequiredCreatedId("MovimentacaoFinanceira", "MovimentacaoFinanceiraId"),
            ["ProfissionalId"] = ApiSmokeTestContext.GetRequiredCreatedId("Profissional", "ProfissionalId"),
            ["AtendimentoIniciadoEm"] = DateTime.UtcNow,
            ["AtendimentoEncerradoEm"] = DateTime.UtcNow,
            ["RegistroFinalizadoEm"] = DateTime.UtcNow,
            ["RegistroFinalizadoPorUserId"] = ApiSmokeTestContext.GetRequiredCreatedId("yUser", "RegistroFinalizadoPorUserId"),
            ["SugestoesIncorporadas"] = ApiTestData.Text("Sesoes SugestoesIncorporadas", 80),
            ["ServicoNome"] = ApiTestData.Text("Sesoes ServicoNome", 80),
            ["ModeloConsulta"] = 1,
            ["VersaoModeloConsulta"] = 1,
            ["RecorrenciaId"] = ApiTestData.Text("Sesoes RecorrenciaId", 32),
            ["ModeloResumoId"] = ApiTestData.Text("Sesoes ModeloResumoId", 32),
        };
    }

    private static JsonObject BuildReadByIdPayload(JsonNode id)
    {
        return new JsonObject
        {
            ["Id"] = id.DeepClone(),
            ["Paginacao"] = ApiTestData.Pagination()
        };
    }

    private static JsonObject BuildUpdatePayload(JsonObject createPayload, JsonNode id)
    {
        var payload = (JsonObject)createPayload.DeepClone();
        payload["Id"] = id.DeepClone();
        payload["PacienteId"] = ApiSmokeTestContext.GetRequiredCreatedId("Paciente", "PacienteId");
        payload["DataInicio"] = DateTime.UtcNow.AddMinutes(1);
        payload["DataFim"] = DateTime.UtcNow.AddMinutes(1);
        payload["StatusAgendamento"] = 0;
        payload["StatusProntuario"] = 0;
        payload["Prontuario"] = ApiTestData.Text("Sesoes Prontuario Update", 80);
        payload["QueixaPrincipal"] = ApiTestData.Text("Sesoes QueixaPrincipal Update", 80);
        payload["RegistroDocumental"] = ApiTestData.Text("Sesoes RegistroDocumental Update", 80);
        payload["SintomasRelatados"] = ApiTestData.Text("Sesoes SintomasRelatados Update", 80);
        payload["MudancasDesdeUltimaSessaao"] = 1;
        payload["ComportamentoObservado"] = ApiTestData.Text("Sesoes ComportamentoObservado Update", 80);
        payload["EstadoEmocionalGeral"] = ApiTestData.Text("Sesoes EstadoEmocionalGeral Update", 80);
        payload["DiscursoPensamentos"] = ApiTestData.Text("Sesoes DiscursoPensamentos Update", 80);
        payload["UsoMedicacao"] = ApiTestData.Text("Sesoes UsoMedicacao Update", 80);
        payload["TecnicasUtilizadas"] = ApiTestData.Text("Sesoes TecnicasUtilizadas Update", 80);
        payload["QuestionamentosReflexoesAbordadas"] = ApiTestData.Text("Sesoes QuestionamentosReflexoesAbordadas Update", 80);
        payload["ExerciciosTarefasSugeridas"] = ApiTestData.Text("Sesoes ExerciciosTarefasSugeridas Update", 80);
        payload["DiagnoosticoHipoteseDiagnoostica"] = ApiTestData.Text("Sesoes DiagnoosticoHipoteseDiagnoostica Update", 80);
        payload["ObjetivosCurtoPrazo"] = ApiTestData.Text("Sesoes ObjetivosCurtoPrazo Update", 80);
        payload["ObjetivosLongoPrazo"] = ApiTestData.Text("Sesoes ObjetivosLongoPrazo Update", 80);
        payload["FrequenciaSugeridaSessooes"] = ApiTestData.Text("Sesoes FrequenciaSugeridaSessooes Update", 80);
        payload["EncaminhamentoOutrosProfissionais"] = ApiTestData.Text("Sesoes EncaminhamentoOutrosProfissionais Update", 80);
        payload["InformacoesRelevantesFuturasConsultas"] = ApiTestData.Text("Sesoes InformacoesRelevantesFuturasConsultas Update", 80);
        payload["FeedbackPacienteSobreProcessoTerapeeutico"] = ApiTestData.Text("Sesoes FeedbackPacienteSobreProcessoTerapeeutico Update", 80);
        payload["ServicoId"] = ApiSmokeTestContext.GetRequiredCreatedId("Servico", "ServicoId");
        payload["MovimentacaoFinanceiraId"] = ApiSmokeTestContext.GetRequiredCreatedId("MovimentacaoFinanceira", "MovimentacaoFinanceiraId");
        payload["ProfissionalId"] = ApiSmokeTestContext.GetRequiredCreatedId("Profissional", "ProfissionalId");
        payload["AtendimentoIniciadoEm"] = DateTime.UtcNow.AddMinutes(1);
        payload["AtendimentoEncerradoEm"] = DateTime.UtcNow.AddMinutes(1);
        payload["RegistroFinalizadoEm"] = DateTime.UtcNow.AddMinutes(1);
        payload["RegistroFinalizadoPorUserId"] = ApiSmokeTestContext.GetRequiredCreatedId("yUser", "RegistroFinalizadoPorUserId");
        payload["SugestoesIncorporadas"] = ApiTestData.Text("Sesoes SugestoesIncorporadas Update", 80);
        payload["ServicoNome"] = ApiTestData.Text("Sesoes ServicoNome Update", 80);
        payload["ModeloConsulta"] = 2;
        payload["VersaoModeloConsulta"] = 2;
        payload["RecorrenciaId"] = ApiTestData.Text("Sesoes RecorrenciaId Update", 32);
        payload["ModeloResumoId"] = ApiTestData.Text("Sesoes ModeloResumoId Update", 32);
        return payload;
    }

    private static JsonObject BuildDeletePayload(JsonObject updatePayload, JsonNode id)
    {
        var payload = (JsonObject)updatePayload.DeepClone();
        payload["Id"] = id.DeepClone();
        return payload;
    }

    partial void CustomizeCreatePayload(JsonObject payload);
    partial void CustomizeExecution(HttpClient client, ref Task? execution);
    partial void CustomizeReadPayload(JsonObject payload);
    partial void CustomizeReadAssertion(JsonObject readState, JsonNode id, ref bool handled);
    partial void CustomizeUpdatePayload(JsonObject payload);
    partial void CustomizeDeletePayload(JsonObject payload);
}
//Dominio.Schemas.CQRS.SourceCodeIntegrationApiSmokeCrudTestMigration