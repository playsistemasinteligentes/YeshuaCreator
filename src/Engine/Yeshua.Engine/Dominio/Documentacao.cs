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
    public Documentacao Opcao(int id, string descricao) => Option("options", JsonValue.Create(id)!, descricao);
    public Documentacao Opcao(bool id, string descricao) => Option("options", JsonValue.Create(id)!, descricao);
    public Documentacao Opcao(string id, string descricao) => Option("options", JsonValue.Create(id)!, descricao);
    public Documentacao ValorRetornado(int id, string descricao) => Option("returnedValues", JsonValue.Create(id)!, descricao);
    public Documentacao TermosRelacionados(params string[] termos)
    {
        foreach (var termo in termos) Array("terms").Add(Required(termo));
        return this;
    }
    public Documentacao DerivacaoDeTermos(string termoPrincipal, params string[] variantes)
    {
        var canonical = Required(termoPrincipal);
        var equivalents = variantes.Select(Required)
            .Where(value => !StringComparer.OrdinalIgnoreCase.Equals(value, canonical))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if (equivalents.Length == 0)
            throw new ArgumentException("Declare ao menos uma variante do termo principal.", nameof(variantes));
        Array("termDerivations").Add(new JsonObject
        {
            ["canonical"] = canonical,
            ["variants"] = new JsonArray(equivalents.Select(value => (JsonNode)JsonValue.Create(value)!).ToArray())
        });
        return this;
    }
    public Documentacao RelacionarOperacao(string identificador) => Reference("operation", identificador);
    public Documentacao RelacionarEntidade(string entidade) => Reference("entity", entidade);
    public Documentacao RelacionarCampo(string entidade, string campo) => Reference("field", Required(entidade) + "." + Required(campo));
    public Documentacao RelacionarParametroEntrada(string operacao, string caminho) => Reference("parameter", Required(operacao) + "/input/" + Required(caminho));
    public Documentacao RelacionarParametroSaida(string operacao, string caminho) => Reference("parameter", Required(operacao) + "/output/" + Required(caminho));
    private Documentacao Reference(string kind, string target)
    {
        Array("references").Add(new JsonObject { ["kind"] = kind, ["target"] = Required(target) });
        return this;
    }
    private Documentacao Option(string key, JsonNode id, string description)
    {
        var values = Array(key);
        if (values.Any(item => item!["id"]!.ToJsonString() == id.ToJsonString()))
            throw new InvalidOperationException("Identificador de opcao documental duplicado.");
        values.Add(new JsonObject { ["id"] = id, ["description"] = Required(description) });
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
    private readonly Dictionary<object, Dictionary<string, JsonObject>> declarations = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<string, object> operationBindings = new(StringComparer.Ordinal);
    private readonly string sourceRoot;
    internal static DocumentacaoExportacao? Current => active.Value;
    private DocumentacaoExportacao(string? root) { sourceRoot = Path.GetFullPath(root ?? Directory.GetCurrentDirectory()); previous = active.Value; active.Value = this; }
    public static DocumentacaoExportacao Iniciar(string? sourceRoot = null) => new(sourceRoot);
    public void Dispose() => active.Value = previous;
    internal ElementoDocumentacao Operation(string id)
    {
        if (!operationBindings.TryGetValue(id, out var owner)) operationBindings[id] = owner = new object();
        return new(owner, "");
    }
    internal JsonObject OperationDocuments() => new(operationBindings.OrderBy(p => p.Key, StringComparer.Ordinal)
        .Select(p => KeyValuePair.Create(p.Key, Read(p.Value)[""]?.DeepClone())));
    internal void Bind(object owner, string path, Action<Documentacao> fill, string file, int line)
    {
        if (!bindings.TryGetValue(owner, out var fields)) bindings[owner] = fields = new(StringComparer.Ordinal);
        if (!fields.TryAdd(path, fill)) throw new InvalidOperationException("Documentacao duplicada para o mesmo elemento: " + path);
        var relative = string.IsNullOrEmpty(file) ? "" : Path.GetRelativePath(sourceRoot, file).Replace('\\', '/');
        if (relative.Length > 0 && relative != ".." && !relative.StartsWith("../", StringComparison.Ordinal) && !Path.IsPathRooted(relative))
        {
            if (!declarations.TryGetValue(owner, out var sites)) declarations[owner] = sites = new(StringComparer.Ordinal);
            sites[path] = new JsonObject { ["file"] = relative, ["line"] = line };
        }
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
                var declaringType = fill.Method.DeclaringType!;
                value["documentationSource"] = new JsonObject
                {
                    ["kind"] = "function",
                    ["symbolKey"] = declaringType.Assembly.GetName().Name + "|M:" + declaringType.FullName!.Replace('+', '.')
                        + "." + fill.Method.Name + "(Dominio.Documentacao)"
                };
            }
            result[path] = value.DeepClone();
            if (declarations.TryGetValue(owner, out var sites) && sites.TryGetValue(path, out var site)) result[path]!["declaration"] = site.DeepClone();
        }
        return result;
    }
    internal static void Copy(object source, object target)
    {
        var scope = Current;
        if (scope is null || ReferenceEquals(source, target) || !scope.bindings.TryGetValue(source, out var fields)) return;
        if (!scope.bindings.TryGetValue(target, out var destination)) scope.bindings[target] = destination = new(StringComparer.Ordinal);
        foreach (var (key, value) in fields) destination[key] = value;
        if (scope.declarations.TryGetValue(source, out var sourceSites))
        {
            if (!scope.declarations.TryGetValue(target, out var targetSites)) scope.declarations[target] = targetSites = new(StringComparer.Ordinal);
            foreach (var (key, value) in sourceSites) targetSites[key] = (JsonObject)value.DeepClone();
        }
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
    public ElementoDocumentacao Documentacao(Action<Documentacao> preencher, [CallerFilePath] string arquivo = "", [CallerLineNumber] int linha = 0)
    {
        DocumentacaoExportacao.Current?.Bind(Owner, Path, preencher, arquivo, linha);
        return this;
    }
}

public static class DocumentacaoDsl
{
    // Attach the same documentary model to an existing inherited/manual endpoint.
    // This never creates a route, command or permission.
    public static ElementoDocumentacao Operacao(this global::Dominio.Migration.MigrationBase migration, string id) =>
        DocumentacaoExportacao.Current?.Operation(id) ?? ElementoDocumentacao.Inativo;
    public static ElementoDocumentacao Aplicativo(this global::Dominio.Migration.MigrationBase migration) =>
        DocumentacaoExportacao.Current?.Operation("@application") ?? ElementoDocumentacao.Inativo;
    public static global::Dominio.Migration.MigrationBase Documentacao(this global::Dominio.Migration.MigrationBase migration, Action<Documentacao> preencher, [CallerFilePath] string arquivo = "", [CallerLineNumber] int linha = 0)
    { DocumentacaoExportacao.Current?.Bind(migration.Entitys.Last(), "", preencher, arquivo, linha); return migration; }
    public static UseCaseGroup Documentacao(this UseCaseGroup group, Action<Documentacao> preencher, [CallerFilePath] string arquivo = "", [CallerLineNumber] int linha = 0)
    {
        DocumentacaoExportacao.Current?.Bind(group.UseCaseSubGroup.Last().UseCaseCommand.Last(), "", preencher, arquivo, linha);
        return group;
    }
    public static Entity Documentacao(this Entity entity, Action<Documentacao> preencher, [CallerFilePath] string arquivo = "", [CallerLineNumber] int linha = 0)
    { DocumentacaoExportacao.Current?.Bind(entity, "", preencher, arquivo, linha); return entity; }
    public static Column Documentacao(this Column column, Action<Documentacao> preencher, [CallerFilePath] string arquivo = "", [CallerLineNumber] int linha = 0)
    { DocumentacaoExportacao.Current?.Bind(column, "", preencher, arquivo, linha); return column; }
    // Explicit selectors avoid Entity's fluent AddColumn return type confusing field and entity ownership.
    public static Column Campo(this Entity entity, string name) => entity.AddColumns.Concat(entity.AlterColumns).Last(field => field.Name == name);
    public static ElementoDocumentacao ParametroEntrada(this UseCaseGroup group, string path) =>
        DocumentacaoExportacao.Current is null ? ElementoDocumentacao.Inativo : new(group.UseCaseSubGroup.Last().UseCaseCommand.Last(), "input." + path);
    public static ElementoDocumentacao ParametroSaida(this UseCaseGroup group, string path) =>
        DocumentacaoExportacao.Current is null ? ElementoDocumentacao.Inativo : new(group.UseCaseSubGroup.Last().UseCaseCommand.Last(), "output." + path);
}
