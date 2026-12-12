using System.Text.Json;
using System.Text.Json.Serialization;

namespace Clinica.Modelos;

public sealed record CampoResumo(string Chave, string Instrucao);
public sealed record ModeloResumo(string Id, string Nome, string OrientacaoGeral, IReadOnlyList<CampoResumo> Campos,
    bool Sistema = false, bool Ativo = true);
public sealed record CampoResumoPedido(string Key, int MaxLength, string Instruction);
public sealed record ConfiguracaoResumo(string ModeloId, string Nome, string OrientacaoGeral, int ModeloConsulta,
    IReadOnlyList<CampoResumoPedido> Fields);

public static class ModelosResumo
{
    public const string Padrao = "essencial";
    private static readonly IReadOnlyDictionary<string, (string Title, int Limit)> campos =
        new Dictionary<string, (string, int)>(StringComparer.Ordinal) {
            ["Prontuario"] = ("Prontuário", 8000),
            ["QueixaPrincipal"] = ("Queixa principal", 1000),
            ["RegistroDocumental"] = ("Registro documental", 8000),
            ["ObjetivosCurtoPrazo"] = ("Objetivos a curto prazo", 1000),
            ["ObjetivosLongoPrazo"] = ("Objetivos a longo prazo", 1000),
            ["ExerciciosTarefasSugeridas"] = ("Exercícios e tarefas", 1000),
            ["EncaminhamentoOutrosProfissionais"] = ("Encaminhamentos", 1000),
            ["FrequenciaSugeridaSessooes"] = ("Frequência sugerida", 1000),
            ["InformacoesRelevantesFuturasConsultas"] = ("Retomar na próxima consulta", 1000)
        };
    public static IReadOnlyDictionary<string, (string Title, int Limit)> Campos => campos;
    public static bool IdentificadorValido(string? id) => string.IsNullOrEmpty(id) || id is "essencial" or "objetivo" or "detalhado"
        || Guid.TryParseExact(id, "N", out _);
    public static bool PermiteCampo(int modelo, string key) => campos.ContainsKey(key) &&
        (ModelosConsulta.Efetivo(modelo) == ModelosConsulta.PsicologiaCompleta
            || key is "Prontuario" or "InformacoesRelevantesFuturasConsultas");

    public static IReadOnlyList<ModeloResumo> Exemplos { get; } = [
        new(Padrao, "Essencial", "Produza um resumo claro, objetivo e fiel à transcrição, sem acrescentar fatos.",
            [new("Prontuario", "Organize o relato, o que foi trabalhado e a evolução explicitamente observada."),
             new("QueixaPrincipal", "Resuma em uma frase a queixa explicitamente relatada; deixe vazio se ausente."),
             new("RegistroDocumental", "Registre de modo descritivo os fatos e intervenções explicitamente relatados.")], true),
        new("objetivo", "Objetivo e próximos passos", "Seja breve. Prefira tópicos curtos e separe fatos de ações combinadas.",
            [new("Prontuario", "Faça uma síntese breve em tópicos, apenas com os fatos da transcrição."),
             new("QueixaPrincipal", "Identifique a queixa principal relatada, sem inferir diagnóstico."),
             new("RegistroDocumental", "Resuma as intervenções e o que foi explicitamente combinado."),
             new("ObjetivosCurtoPrazo", "Liste somente objetivos de curto prazo explicitamente combinados."),
             new("ExerciciosTarefasSugeridas", "Liste apenas tarefas e exercícios combinados, sem sugerir novos."),
             new("InformacoesRelevantesFuturasConsultas", "Destaque os assuntos e combinações a retomar.")], true),
        new("detalhado", "Detalhado por campos", "Organize o relato por campo, com linguagem descritiva e sem repetir o mesmo conteúdo entre campos.",
            [new("Prontuario", "Descreva o relato e a evolução com o contexto presente na transcrição."),
             new("QueixaPrincipal", "Registre a queixa expressamente relatada."),
             new("RegistroDocumental", "Organize os fatos, as intervenções e os acordos relatados."),
             new("ObjetivosCurtoPrazo", "Registre objetivos de curto prazo explicitamente mencionados."),
             new("ObjetivosLongoPrazo", "Registre objetivos de longo prazo explicitamente mencionados."),
             new("ExerciciosTarefasSugeridas", "Registre tarefas ou exercícios explicitamente combinados."),
             new("EncaminhamentoOutrosProfissionais", "Registre somente encaminhamentos explicitamente relatados."),
             new("FrequenciaSugeridaSessooes", "Registre a frequência apenas quando explicitamente mencionada."),
             new("InformacoesRelevantesFuturasConsultas", "Organize os pontos explicitamente indicados para retomada.")], true)
    ];

    public static ModeloResumo Validar(ModeloResumo modelo)
    {
        if (!IdentificadorValido(modelo.Id) || string.IsNullOrWhiteSpace(modelo.Nome) || modelo.Nome.Trim().Length > 150
            || modelo.OrientacaoGeral is null || modelo.OrientacaoGeral.Length > 4000
            || modelo.Campos is null || modelo.Campos.Count is < 1 or > 9)
            throw new ArgumentException("Informe nome, orientação e de um a nove campos válidos para o template.");
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var field in modelo.Campos)
            if (field is null || !campos.ContainsKey(field.Chave) || !seen.Add(field.Chave)
                || string.IsNullOrWhiteSpace(field.Instrucao) || field.Instrucao.Length > 2000)
                throw new ArgumentException("Cada campo deve existir, aparecer uma vez e ter uma instrução de até 2.000 caracteres.");
        return modelo with { Nome = modelo.Nome.Trim(), OrientacaoGeral = modelo.OrientacaoGeral.Trim(),
            Campos = modelo.Campos.Select(f => f with { Instrucao = f.Instrucao.Trim() }).ToArray() };
    }
    public static ConfiguracaoResumo Preparar(ModeloResumo modelo, int modeloConsulta)
    {
        modelo = Validar(modelo);
        if (!modelo.Ativo) throw new ArgumentException("O template está inativo. Escolha outro para esta consulta.");
        if (!ModelosConsulta.Suporta(ModelosConsulta.Efetivo(modeloConsulta)))
            throw new ArgumentException("Modelo de consulta não suportado.");
        var fields = modelo.Campos.Where(f => PermiteCampo(modeloConsulta, f.Chave))
            .Select(f => new CampoResumoPedido(f.Chave, campos[f.Chave].Limit, f.Instrucao)).ToArray();
        if (fields.Length == 0) throw new ArgumentException("Este template não possui campos compatíveis com a consulta.");
        return new(modelo.Id, modelo.Nome, modelo.OrientacaoGeral, ModelosConsulta.Efetivo(modeloConsulta), fields);
    }
    public static void ValidarConfiguracao(ConfiguracaoResumo value)
    {
        if (value is null || !IdentificadorValido(value.ModeloId) || string.IsNullOrEmpty(value.ModeloId)
            || !ModelosConsulta.Suporta(value.ModeloConsulta) || value.Fields is null || value.Fields.Count is < 1 or > 9
            || value.OrientacaoGeral is null || value.OrientacaoGeral.Length > 4000
            || value.Fields.Any(f => f is null || f.Key is null)
            || value.Fields.Select(f => f.Key).Distinct(StringComparer.Ordinal).Count() != value.Fields.Count)
            throw new ArgumentException("Configuração do resumo inválida.");
        foreach (var field in value.Fields)
            if (!PermiteCampo(value.ModeloConsulta, field.Key) || field.MaxLength != campos[field.Key].Limit
                || string.IsNullOrWhiteSpace(field.Instruction) || field.Instruction.Length > 2000)
                throw new ArgumentException("Campo incompatível com a configuração do resumo.");
    }
    public static ConfiguracaoResumo? LerConfiguracao(string? payload)
    {
        if (string.IsNullOrWhiteSpace(payload)) return null;
        using var document = JsonDocument.Parse(payload);
        if (!document.RootElement.TryGetProperty("summaryConfiguration", out var source) || source.ValueKind == JsonValueKind.Null)
            return null;
        var value = JsonSerializer.Deserialize(source, ModelosResumoJson.Default.ConfiguracaoResumo)
            ?? throw new ArgumentException("Configuração do resumo ausente.");
        ValidarConfiguracao(value); return value;
    }
}

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(ModeloResumo))]
[JsonSerializable(typeof(ConfiguracaoResumo))]
[JsonSerializable(typeof(IReadOnlyList<CampoResumo>))]
public partial class ModelosResumoJson : JsonSerializerContext { }
