using System.Text.Json;
using Command.Receivers.Write;
using Command.Write;
using Dominio.Entitys;
using Dominio.Interfaces;
using IRepository.Write;
using static Yeshua.Clinica.CQRS.Tests.Integration.Api.Smoke.Custon.Saga.SessionInsightFlowTests;

namespace Yeshua.Clinica.CQRS.Tests.Integration.Api.Smoke.Custon.Paciente;

public sealed class PacienteDeleteConfirmationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DeleteExecutesOnceWithoutReadingAndOnlyConfirmsSuccessAfterTheRepository(bool fail)
    {
        var calls = 0;
        var repository = Fake<IPacienteWriteRepository>((method, args) =>
        {
            Assert.Equal("Delete", method);
            Assert.Equal(42, ((IPacienteEntity)args![0]!).Id);
            calls++;
            if (fail) throw new InvalidOperationException("Synthetic repository failure");
            return null;
        });
        var receiver = new DeletePacienteReceiver(repository, new Shered.Logger.Logger(),
            Fake<IDomainTrackingPolicy>((_, _) => 0UL), new Context());

        var result = await receiver.ExecuteAsync(new PacienteCrudCommand { Id = 42 });

        Assert.Equal(1, calls);
        Assert.Equal(fail ? 500 : 200, result.StatusCode);
        if (!fail)
        {
            Assert.Equal("OK", result.Message);
            Assert.Empty(result.MessageList);
            Assert.Null(result.Data);
            var json = JsonSerializer.SerializeToElement(result, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            Assert.Equal(JsonValueKind.Null, json.GetProperty("data").ValueKind);
        }
    }
}
