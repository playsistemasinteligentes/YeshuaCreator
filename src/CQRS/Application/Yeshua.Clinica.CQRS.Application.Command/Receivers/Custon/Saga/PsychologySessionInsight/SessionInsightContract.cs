using System.Text.Json;
using Dominio.Patterns.Saga;
using Clinica.Modelos;
namespace Command.Receivers;

public static class SessionInsightContract
{
    public static JsonElement ReadResult(string payload, string expectedStatus)
        => Command.Patterns.Transcription.AudioTranscriptionResult.ReadResult(payload, expectedStatus);
    public static string ReadTranscript(string payload)
        => Command.Patterns.Transcription.AudioTranscriptionResult.ReadText(payload);
    public static IReadOnlyDictionary<string, string> ReadSummary(string payload, ConfiguracaoResumo? configuration = null)
    {
        try
        {
            var result = ReadResult(payload, "text.summarize.completed");
            if (configuration is not null) ModelosResumo.ValidarConfiguracao(configuration);
            var expected = configuration?.Fields.ToDictionary(f => f.Key, f => f.MaxLength, StringComparer.Ordinal)
                ?? new Dictionary<string, int>(StringComparer.Ordinal) { ["Prontuario"] = 8000, ["QueixaPrincipal"] = 1000, ["RegistroDocumental"] = 8000 };
            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var field in result.GetProperty("fields").EnumerateArray())
            {
                var key = field.GetProperty("key").GetString() ?? "";
                var value = field.GetProperty("value").GetString();
                var limit = expected.GetValueOrDefault(key);
                if (limit == 0 || value is null || value.Length > limit || !values.TryAdd(key, value))
                    throw new SagaStepExecutionException("Campos inesperados, repetidos ou extensos no resumo.", retryable: false);
            }
            if (values.Count != expected.Count || values.TryGetValue("Prontuario", out var prontuario) && string.IsNullOrWhiteSpace(prontuario)
                || configuration is null && string.IsNullOrWhiteSpace(values["RegistroDocumental"]))
                throw new SagaStepExecutionException("Resumo incompleto.", retryable: false);
            return values;
        }
        catch (SagaStepExecutionException) { throw; }
        catch (Exception) { throw new SagaStepExecutionException("Resumo invalido.", retryable: false); }
    }
}
