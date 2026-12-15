using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Dominio;

/// <summary>One documentary model for every DSL element. Evaluated only by the offline export.</summary>
public sealed class Documentacao
{
    private readonly JsonObject data = new();
    public Documentacao Descricao(string texto) => Text("description", texto);
    public Documentacao Objetivo(string texto) => Text("objective", texto);
    public Documentacao MotivacaoEContexto(string texto) => Text("motivation", texto);
    public Documentacao FuncionamentoERegras(string texto) => Text("behavior", texto);
    public Documentacao HistoricoEDecisoes(string texto) => Text("history", texto);
    public Documentacao Formato(string formato) => Text("format", formato);
    public Documentacao Exemplo(string json)
    {
        var value = JsonNode.Parse(json);
        Array("examples").Add(value);
        return this;
    }
    public Documentacao Opcao(int id, string descricao) => Option(JsonValue.Create(id)!, descricao);
    public Documentacao Opcao(bool id, string descricao) => Option(JsonValue.Create(id)!, descricao);
    public Documentacao Opcao(string id, string descricao) => Option(JsonValue.Create(id)!, descricao);
    public Documentacao TermosRelacionados(params string[] termos)
    {
        foreach (var termo in termos) Array("terms").Add(Required(termo));
        return this;
    }
    public Documentacao RelacionarOperacao(string identificador) => Reference("operation", identificador);
    public Documentacao RelacionarEntidade(string entidade) => Reference("entity", entidade);
    public Documentacao RelacionarCampo(string entidade, string campo) => Reference("field", Required(entidade) + "." + Required(campo));
    private Documentacao Reference(string kind, string target)
    {
        Array("references").Add(new JsonObject { ["kind"] = kind, ["target"] = Required(target) });
        return this;
    }
    private Documentacao Option(JsonNode id, string description)
    {
        if (Array("options").Any(item => item!["id"]!.ToJsonString() == id.ToJsonString()))
            throw new InvalidOperationException("Identificador de opcao documental duplicado.");
        Array("options").Add(new JsonObject { ["id"] = id, ["description"] = Required(description) });
        return this;
    }
    private Documentacao Text(string key, string value) { data[key] = Required(value); return this; }
    private JsonArray Array(string key) => (JsonArray)(data[key] ??= new JsonArray());
    private static string Required(string value) => string.IsNullOrWhiteSpace(value)
        ? throw new ArgumentException("Documentacao nao aceita texto vazio.") : value.Trim();
    internal JsonObject Snapshot() => (JsonObject)data.DeepClone();
}

/// <summary>Per-export scope, never an application-wide runtime flag.</summary>
public sealed class DocumentacaoExportacao : IDisposable
{
    private static readonly AsyncLocal<DocumentacaoExportacao?> active = new();
    private readonly DocumentacaoExportacao? previous;
    private readonly Dictionary<object, Dictionary<string, Action<Documentacao>>> bindings = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<Action<Documentacao>, JsonObject> evaluated = new();
    internal static DocumentacaoExportacao? Current => active.Value;
    private DocumentacaoExportacao() { previous = active.Value; active.Value = this; }
    public static DocumentacaoExportacao Iniciar() => new();
    public void Dispose() => active.Value = previous;
    internal void Bind(object owner, string path, Action<Documentacao> fill)
    {
        if (!bindings.TryGetValue(owner, out var fields)) bindings[owner] = fields = new(StringComparer.Ordinal);
        if (!fields.TryAdd(path, fill)) throw new InvalidOperationException("Documentacao duplicada para o mesmo elemento: " + path);
    }
    internal JsonObject Read(object owner)
    {
        var result = new JsonObject();
        if (!bindings.TryGetValue(owner, out var fields)) return result;
        foreach (var (path, fill) in fields.OrderBy(item => item.Key, StringComparer.Ordinal))
        {
            if (!evaluated.TryGetValue(fill, out var value))
            {
                DeclarativeMethods.Validate(fill);
                var document = new Documentacao(); fill(document);
                evaluated[fill] = value = document.Snapshot();
            }
            result[path] = value.DeepClone();
        }
        return result;
    }
    internal static void Copy(object source, object target)
    {
        var scope = Current;
        if (scope is null || ReferenceEquals(source, target) || !scope.bindings.TryGetValue(source, out var fields)) return;
        if (!scope.bindings.TryGetValue(target, out var destination)) scope.bindings[target] = destination = new(StringComparer.Ordinal);
        foreach (var (key, value) in fields) destination[key] = value;
    }
    // Static alone does not imply purity. Validate BEFORE calling a documentary method.
    // Allowed IL is deliberately limited to literal data and fluent Documentacao setters.
    private static class DeclarativeMethods
    {
        private static readonly Dictionary<byte, OpCode> codes = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(field => (OpCode)field.GetValue(null)!).Where(code => code.Size == 1).ToDictionary(code => (byte)code.Value);
        internal static void Validate(Action<Documentacao> fill)
        {
            var method = fill.Method;
            if (fill.GetInvocationList().Length != 1 || fill.Target is not null || !method.IsStatic || method.IsDefined(typeof(CompilerGeneratedAttribute), false))
                throw new InvalidOperationException("Documentacao exige um metodo estatico nomeado, sem captura ou lambda.");
            var bytes = method.GetMethodBody()?.GetILAsByteArray() ?? throw new InvalidOperationException("Metodo documental sem corpo gerenciado.");
            for (var i = 0; i < bytes.Length;)
            {
                var value = bytes[i++];
                if (value == 0xfe) throw new InvalidOperationException("Instrucao nao declarativa na documentacao.");
                if (!codes.TryGetValue(value, out var opcode)) throw new InvalidOperationException("Instrucao documental desconhecida.");
                if (opcode == OpCodes.Ldstr) { i += 4; continue; }
                if (opcode == OpCodes.Ldc_I4) { i += 4; continue; }
                if (opcode == OpCodes.Ldc_I4_S) { i++; continue; }
                if (opcode == OpCodes.Nop || opcode == OpCodes.Ldarg_0 || opcode == OpCodes.Pop || opcode == OpCodes.Dup
                    || opcode == OpCodes.Ret || opcode == OpCodes.Stelem_Ref
                    || (opcode.Value >= OpCodes.Ldc_I4_M1.Value && opcode.Value <= OpCodes.Ldc_I4_8.Value)) continue;
                if (opcode == OpCodes.Call || opcode == OpCodes.Callvirt)
                {
                    var called = method.Module.ResolveMethod(BitConverter.ToInt32(bytes, i)); i += 4;
                    if (called?.DeclaringType == typeof(Documentacao) && called.IsPublic && !called.IsStatic
                        && called is MethodInfo info && info.ReturnType == typeof(Documentacao)) continue;
                }
                else if (opcode == OpCodes.Newarr)
                {
                    var type = method.Module.ResolveType(BitConverter.ToInt32(bytes, i)); i += 4;
                    if (type == typeof(string)) continue;
                }
                throw new InvalidOperationException("Metodo documental deve conter somente textos, opcoes e referencias constantes: " + method.Name);
            }
        }
    }
}

public sealed class ElementoDocumentacao
{
    internal static readonly ElementoDocumentacao Inativo = new(new object(), "");
    internal object Owner { get; }
    internal string Path { get; }
    internal ElementoDocumentacao(object owner, string path) { Owner = owner; Path = path; }
    public ElementoDocumentacao Documentacao(Action<Documentacao> preencher)
    {
        DocumentacaoExportacao.Current?.Bind(Owner, Path, preencher);
        return this;
    }
}

public static class DocumentacaoDsl
{
    public static global::Dominio.Migration.MigrationBase Documentacao(this global::Dominio.Migration.MigrationBase migration, Action<Documentacao> preencher)
    { DocumentacaoExportacao.Current?.Bind(migration.Entitys.Last(), "", preencher); return migration; }
    public static UseCaseGroup Documentacao(this UseCaseGroup group, Action<Documentacao> preencher)
    {
        DocumentacaoExportacao.Current?.Bind(group.UseCaseSubGroup.Last().UseCaseCommand.Last(), "", preencher);
        return group;
    }
    public static Entity Documentacao(this Entity entity, Action<Documentacao> preencher)
    { DocumentacaoExportacao.Current?.Bind(entity, "", preencher); return entity; }
    public static Column Documentacao(this Column column, Action<Documentacao> preencher)
    { DocumentacaoExportacao.Current?.Bind(column, "", preencher); return column; }
    // Explicit selectors avoid Entity's fluent AddColumn return type confusing field and entity ownership.
    public static Column Campo(this Entity entity, string name) => entity.AddColumns.Single(field => field.Name == name);
    public static ElementoDocumentacao ParametroEntrada(this UseCaseGroup group, string path) =>
        DocumentacaoExportacao.Current is null ? ElementoDocumentacao.Inativo : new(group.UseCaseSubGroup.Last().UseCaseCommand.Last(), "input." + path);
    public static ElementoDocumentacao ParametroSaida(this UseCaseGroup group, string path) =>
        DocumentacaoExportacao.Current is null ? ElementoDocumentacao.Inativo : new(group.UseCaseSubGroup.Last().UseCaseCommand.Last(), "output." + path);
}
