using Yeshua.OperationalIntelligence.Api.Contracts;
using Yeshua.OperationalIntelligence.Api.Repositories;
using Yeshua.OperationalIntelligence.Api.Configuration;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Yeshua.OperationalIntelligence.Api.Application;

// Coordinates existing indexed evidence; no second index, graph or generated app manual.
public sealed class SourceSearch(ISourceContextRepository repository, IOptions<OperationalIntelligenceOptions>? options = null,
    Central.BusinessMcp.TrustedBusinessCatalog? businessCatalog = null)
{
    private readonly string _searchUrl = SearchUrl(options?.Value ?? new());

    public async Task<SourceExplorationResponse> SearchAsync(SourceExplorationRequest input, CancellationToken token)
    {
        var request = Normalize(input);
        if (request.Kind == "applications")
        {
            var all = (await repository.GetApplicationsAsync(token))
                .Where(app => request.Query is null || app.Name.Contains(request.Query, StringComparison.OrdinalIgnoreCase))
                .Where(app => request.Application is null || app.Name.Equals(request.Application, StringComparison.OrdinalIgnoreCase))
                .OrderBy(app => app.Name, StringComparer.Ordinal).ToArray();
            var page = all.Skip(request.Offset).Take(request.MaxResults).ToArray();
            var next = page.Select(app => new SourceSearchNext("Consultar versões indexadas.",
                request with { Kind = "builds", Application = app.Name, Query = null, Offset = 0 })).ToList();
            AddPage(next, request, all.Length);
            return new(request.Kind, null, page, [], [], [], [], [], [], WithUrls(next),
                page.Length == 0 ? ["Nenhum aplicativo indexado corresponde ao filtro. O catálogo não comprova acesso de uma conta."] : []);
        }
        if (request.Kind == "builds")
        {
            var all = (await repository.GetBuildsAsync(request.Application!, token))
                .Where(build => (request.Version is null || build.Version == request.Version)
                    && (request.CommitSha is null || string.Equals(build.CommitSha, request.CommitSha, StringComparison.OrdinalIgnoreCase))
                    && (request.Query is null || build.Version.Contains(request.Query, StringComparison.OrdinalIgnoreCase))
                    && (!request.BuildId.HasValue || build.BuildId == request.BuildId))
                .OrderByDescending(build => build.GeneratedAtUtc).ThenBy(build => build.BuildId).ToArray();
            var page = all.Skip(request.Offset).Take(request.MaxResults).ToArray();
            var next = page.Select(build => new SourceSearchNext("Explorar a DSL deste snapshot.",
                request with { Kind = "dsl", Application = build.Application, Version = build.Version,
                    BuildId = build.BuildId, Query = null, Offset = 0, IncludeContent = true })).ToList();
            AddPage(next, request, all.Length);
            return new(request.Kind, null, [], page, [], [], [], [], [], WithUrls(next),
                page.Length == 0 ? ["Nenhum build indexado corresponde ao filtro; não há fonte confirmado para esta consulta."] : []);
        }

        var context = request.Kind switch
        {
            "field" => await repository.SearchFieldAsync(new FieldSearchRequest
            {
                Application = request.Application!, Version = request.Version, BuildId = request.BuildId, CommitSha = request.CommitSha, SymbolKey = request.SymbolKey,
                Field = request.Query ?? "", IncludeSameName = request.SymbolKey is null, MaxDepth = request.MaxDepth, MaxResults = request.MaxResults
            }, token),
            "class" => await repository.SearchClassAsync(new ClassSearchRequest
            {
                Application = request.Application!, Version = request.Version, BuildId = request.BuildId, CommitSha = request.CommitSha, SymbolKey = request.SymbolKey,
                Class = request.Query ?? "", IncludeSameName = request.SymbolKey is null, MaxDepth = request.MaxDepth, MaxResults = request.MaxResults
            }, token),
            "function" => await repository.SearchFunctionAsync(new FunctionSearchRequest
            {
                Application = request.Application!, Version = request.Version, BuildId = request.BuildId, CommitSha = request.CommitSha, SymbolKey = request.SymbolKey,
                Function = request.Query ?? "", File = request.File, Line = request.Line,
                MaxDepth = request.MaxDepth, Direction = request.Direction, MaxResults = request.MaxResults
            }, token),
            _ => await repository.DiscoverFilesAsync(new SourceDiscoveryRequest
            {
                Application = request.Application!, Version = request.Version, BuildId = request.BuildId, CommitSha = request.CommitSha,
                Kind = request.Kind, Query = request.Query, File = request.File,
                MaxResults = request.MaxResults, Offset = request.Offset
            }, token)
        };
        // Every continuation pins the actual build, even when the first search asked for latest.
        if (request.CommitSha is not null && !string.Equals(request.CommitSha, context.Build.CommitSha, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("O indice retornou outro commit; a navegacao foi interrompida.");
        request = request with { Application = context.Build.Application, Version = context.Build.Version, BuildId = context.Build.BuildId,
            CommitSha = context.Build.CommitSha is { Length: 40 or 64 } sha && sha.All(Uri.IsHexDigit) ? sha.ToLowerInvariant() : null };
        var warnings = context.Warnings.ToList();
        if (context.Build.CorrelationVersion < 2)
            warnings.Add("Snapshot do indice legado: usos de tipos em assinaturas e referencias de metodos podem estar incompletos. Reindexar com CorrelationVersion=2 para ampliar a cobertura.");
        if (request.Kind is "screen" or "action" or "metadata")
            warnings.Add("Arquivos candidatos por caminho/referência textual; não comprovam vínculo semântico de botão, regra ou execução. Leia a DSL/metadados e o código.");
        if (request.Kind == "dsl")
            warnings.Add("DSL original das migrations; representa declarações e alterações, não um novo manifesto consolidado nem o estado runtime.");
        var files = context.SourceFiles.DistinctBy(file => file.File, StringComparer.OrdinalIgnoreCase)
            .Take(request.MaxResults).ToArray();
        var nextSteps = files.Take(request.MaxFiles).Select(file => new SourceSearchNext("Ler trecho deste arquivo na mesma versão.",
            request with { Kind = "file", Query = null, File = file.File, Line = FirstLine(context, file.File),
                EndLine = DeclarationEnd(context, file.File, request.Kind is "function" or "class"), SymbolKey = null,
                IncludeContent = true, Offset = 0, MaxFiles = 1 })).ToList();
        if (context.NextOffset.HasValue)
            nextSteps.Add(new("Próxima página, com os mesmos filtros e snapshot.", request with { Offset = context.NextOffset.Value }));
        if (request.Kind is "field" or "class" or "function")
        {
            if (context.Matches.Count == 0)
            {
                warnings.Add("Nenhum simbolo foi resolvido neste snapshot. Siga sourceSymbols.navigation da ficha; documentationSource e o autor do texto e declaration pode apontar a DSL, nao o arquivo da implementacao.");
                var marker = request.SymbolKey?.Split('|').ElementAtOrDefault(1);
                var expectedKind = marker?.StartsWith("T:", StringComparison.Ordinal) == true ? "class"
                    : marker?.StartsWith("M:", StringComparison.Ordinal) == true ? "function"
                    : marker is not null && new[] { "P:", "F:", "E:" }.Any(prefix => marker.StartsWith(prefix, StringComparison.Ordinal)) ? "field" : null;
                if (expectedKind is not null && request.Kind != expectedKind)
                    warnings.Add($"Essa chave exige kind={expectedKind}; a identidade nao foi convertida nem substituida.");
            }
            if (context.Matches.Select(match => match.SymbolId).Distinct().Skip(1).Any())
                warnings.Add("Mais de um simbolo corresponde ao nome. Compare assinatura/arquivo e continue pelo symbolKey escolhido; as sobrecargas nao foram unificadas.");
            foreach (var symbol in context.Chains.Select(chain => chain.SymbolKey).OfType<string>().Distinct(StringComparer.Ordinal).Where(key => key != request.SymbolKey).Take(request.MaxResults))
                nextSteps.Add(new("Navegar para este simbolo da cadeia no mesmo snapshot.", request with
                {
                    Kind = "function", SymbolKey = symbol, Query = null, File = null, Line = null, EndLine = null, MaxDepth = 0, IncludeContent = true, Offset = 0
                }));
            if (request.MaxDepth < 3)
                nextSteps.Add(new("Aprofundar relações técnicas; não é evidência de execução.", request with { MaxDepth = request.MaxDepth + 1 }));
            if (request.Kind == "function" && request.Direction == "both" && request.MaxDepth > 0)
            {
                nextSteps.Add(new("Consultar somente chamadores.", request with { Direction = "upstream" }));
                nextSteps.Add(new("Consultar somente funções chamadas.", request with { Direction = "downstream" }));
            }
            warnings.Add("Relações limitadas durante a busca, com um caminho representativo por função; não é enumeração de todos os caminhos possíveis.");
            if (context.Matches.Count >= request.MaxResults || context.References.Count >= request.MaxResults || context.Chains.Count >= request.MaxResults)
                warnings.Add("Uma lista atingiu maxResults. Refine o símbolo/arquivo ou aumente maxResults; resultados limitados não significam ausência de outras relações.");
        }

        var snippets = new List<SourceSnippet>();
        if (request.IncludeContent)
        {
            var selected = files.Take(request.MaxFiles).ToArray();
            var contents = await repository.GetSourceContentsAsync(context.Build.BuildId, selected.Select(file => file.File).ToArray(), token);
            var remaining = request.MaxContentChars;
            foreach (var file in selected)
            {
                var source = contents.FirstOrDefault(item => item.File.Equals(file.File, StringComparison.OrdinalIgnoreCase));
                if (source is null)
                {
                    warnings.Add($"Conteúdo não encontrado no snapshot: {file.File}.");
                    continue;
                }
                var lines = source.Content.Replace("\r\n", "\n").Split('\n');
                var start = request.Line ?? FirstLine(context, file.File);
                var declaration = context.Matches.FirstOrDefault(match => SameFile(match.File, file.File) && match.StartLine == start);
                var declarationEnd = DeclarationEnd(context, file.File, request.Kind is "function" or "class");
                var targetEnd = request.EndLine ?? declarationEnd ?? Math.Min(lines.Length, start + request.MaxLines - 1);
                if (request.Kind is "function" or "class" && declaration is not null && declarationEnd is null)
                    warnings.Add("O indice delimita somente a linha do identificador neste arquivo. O trecho foi ampliado por linhas para permitir ler o corpo; complete indica somente o intervalo entregue.");
                if (request.Kind == "function" && file.Reason == "FUNCTION_SOURCE")
                    warnings.Add("FUNCTION_SOURCE identifica arquivos por referencias semanticas pertencentes ao metodo. Assinaturas parciais tambem podem aparecer; confira o trecho e as continuacoes para localizar a implementacao e delimitar seu corpo.");
                if (start > lines.Length)
                {
                    warnings.Add($"Linha {start} não existe em {file.File} ({lines.Length} linhas).");
                    continue;
                }
                targetEnd = Math.Min(targetEnd, lines.Length);
                var end = Math.Min(targetEnd, start + request.MaxLines - 1);
                var builder = new System.Text.StringBuilder();
                var includedEnd = start - 1;
                for (var line = start; line <= end; line++)
                {
                    var hasPreviousLine = includedEnd >= start;
                    var cost = lines[line - 1].Length + (hasPreviousLine ? 1 : 0);
                    if (cost > remaining - builder.Length) break;
                    if (hasPreviousLine) builder.Append('\n');
                    builder.Append(lines[line - 1]);
                    includedEnd = line;
                }
                if (includedEnd < start)
                {
                    warnings.Add($"Orçamento de conteúdo insuficiente para a linha {start} de {file.File}; consulte esse arquivo separadamente ou aumente maxContentChars.");
                    continue;
                }
                remaining -= builder.Length;
                var complete = includedEnd >= targetEnd;
                snippets.Add(new(file.File, start, includedEnd, lines.Length, builder.ToString(), complete));
                var bodyWithoutBoundary = request.Kind is "function" or "class" && declarationEnd is null;
                if (!complete || ((request.Kind == "file" || bodyWithoutBoundary) && includedEnd < lines.Length && !request.EndLine.HasValue))
                    nextSteps.Add(new("Continuar trecho, sem perder a versão.", request with
                    {
                        Kind = "file", Query = null, SymbolKey = null, File = file.File, Line = includedEnd + 1,
                        EndLine = complete ? null : targetEnd, IncludeContent = true, MaxFiles = 1, Offset = 0
                    }));
            }
        }
        var symbols = context.Matches.Select(match => match.SymbolKey).Concat(context.Chains.Select(chain => chain.SymbolKey)).OfType<string>().ToList();
        if (businessCatalog is not null && request.Kind == "file")
            foreach (var snippet in snippets)
                symbols.AddRange(await repository.GetSymbolKeysInRangeAsync(context.Build.BuildId, snippet.File, snippet.StartLine, snippet.EndLine, token));
        var documentation = (businessCatalog?.Documentation.ForSymbols(context.Build.Application, context.Build.CommitSha, symbols) ?? [])
            .Concat(snippets.SelectMany(snippet => businessCatalog?.Documentation.ForSourceRange(context.Build.Application, context.Build.CommitSha, snippet.File, snippet.StartLine, snippet.EndLine) ?? []))
            .DistinctBy(link => link.ElementId).OrderBy(link => link.ElementId, StringComparer.Ordinal).ToArray();
        if (documentation.Length > request.MaxResults)
            warnings.Add("Os vinculos documentais atingiram maxResults; refine o arquivo/intervalo para navegar nos demais.");
        if (request.SymbolKey is not null && context.Matches.All(match => match.File is null))
            warnings.Add("Nao ha declaracao desse simbolo no snapshot. A cobertura de projetos/fontes pode estar incompleta; nenhum nome semelhante foi usado como substituto.");
        if (businessCatalog is not null && !businessCatalog.Documentation.MatchesCommit(context.Build.Application, context.Build.CommitSha))
            warnings.Add("Nao ha documentacao desse mesmo commit no catalogo carregado. Nao foram vinculadas fichas de outra versao.");
        return new(request.Kind, context.Build, [], [], context.Matches.Take(request.MaxResults).ToArray(),
            context.References.Take(request.MaxResults).ToArray(), context.Chains.Take(request.MaxResults).ToArray(),
            files, snippets, WithUrls(nextSteps), warnings.Distinct(StringComparer.Ordinal).ToArray()) { Documentation = documentation.Take(request.MaxResults).ToArray() };
    }

    private SourceSearchNext[] WithUrls(List<SourceSearchNext> next)
    {
        var linked = new SourceSearchNext[next.Count];
        for (var index = 0; index < next.Count; index++)
        {
            var arguments = JsonSerializer.SerializeToElement(next[index].Arguments,
                SourceExplorationJson.Default.SourceExplorationRequest);
            var pairs = new List<string>();
            foreach (var field in arguments.EnumerateObject())
            {
                if (field.Value.ValueKind == JsonValueKind.Null) continue;
                var value = field.Value.ValueKind == JsonValueKind.String
                    ? field.Value.GetString()! : field.Value.GetRawText();
                pairs.Add(Uri.EscapeDataString(field.Name) + "=" + Uri.EscapeDataString(value));
            }
            linked[index] = next[index] with { Url = _searchUrl + "?" + string.Join("&", pairs) };
        }
        return linked;
    }

    private static string SearchUrl(OperationalIntelligenceOptions options)
    {
        if (!OperationalIntelligenceOptions.IsValidPublicBaseUrl(options.PublicBaseUrl))
            throw new ArgumentException("Configure OperationalIntelligence:PublicBaseUrl com a URL pública da API.");
        return new Uri(new Uri(options.PublicBaseUrl.TrimEnd('/') + "/"), "api/source-context/search").AbsoluteUri;
    }

    private static int FirstLine(SourceContextResponse context, string file)
    {
        var declaration = context.Matches.FirstOrDefault(match => SameFile(match.File, file) && match.StartLine.HasValue);
        if (declaration?.StartLine is int start) return Math.Max(1, start);
        var reference = context.References.FirstOrDefault(reference => SameFile(reference.File, file));
        var owned = context.SourceFiles.FirstOrDefault(candidate => SameFile(candidate.File, file) && candidate.Reason == "FUNCTION_SOURCE");
        return Math.Max(1, (owned?.EvidenceLine ?? reference?.Line ?? 1) - (owned is not null || reference?.Kind == "FUNCTION_SOURCE" ? 5 : 0));
    }

    private static int? DeclarationEnd(SourceContextResponse context, string file, bool readingBody)
    {
        var declaration = context.Matches.FirstOrDefault(match => SameFile(match.File, file));
        return readingBody && declaration?.EndLine <= declaration?.StartLine ? null : declaration?.EndLine;
    }

    private static bool SameFile(string? left, string right) => string.Equals(left, right, StringComparison.OrdinalIgnoreCase);

    private static void AddPage(List<SourceSearchNext> next, SourceExplorationRequest request, int total)
    {
        if (request.Offset + request.MaxResults < total)
            next.Add(new("Próxima página do catálogo.", request with { Offset = request.Offset + request.MaxResults }));
    }

    private static SourceExplorationRequest Normalize(SourceExplorationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Kind)) throw new ArgumentException("kind deve ser informado como texto não vazio.");
        request = request with { Kind = request.Kind.Trim().ToLowerInvariant(), Application = Clean(request.Application),
            Version = Clean(request.Version), Query = Clean(request.Query), File = Clean(request.File),
            CommitSha = Clean(request.CommitSha)?.ToLowerInvariant(), SymbolKey = Clean(request.SymbolKey),
            Direction = request.Direction?.Trim().ToLowerInvariant() ?? "" };
        // Cached clients can carry the SAME exact index identity through their existing query field.
        // No XML/CLR name conversion, fuzzy match or cross-snapshot fallback is involved.
        if (request.Kind is "field" or "class" or "function" && request.Query?.Contains('|') == true && request.SymbolKey is null)
            request = request with { SymbolKey = request.Query, Query = null };
        if (request.Kind is not ("applications" or "builds" or "dsl" or "metadata" or "screen" or "action" or "file" or "field" or "class" or "function"))
            throw new ArgumentException("kind: applications, builds, dsl, metadata, screen, action, file, field, class ou function.");
        if (request.Kind != "applications" && request.Application is null)
            throw new ArgumentException("application é obrigatório; comece por kind=applications para descobrir os nomes.");
        if (request.Kind is "field" or "class" or "function" && request.Query is null && request.SymbolKey is null)
            throw new ArgumentException("query ou symbolKey é obrigatório para campo, classe ou função.");
        if (request.SymbolKey is not null && (request.Kind is not ("field" or "class" or "function") || request.Query is not null || request.SymbolKey.Length > 4096 || !request.SymbolKey.Contains('|')))
            throw new ArgumentException("symbolKey exige campo/classe/funcao, uma identidade exata e ausencia de query; limite 4096.");
        if (request.CommitSha is not null && !System.Text.RegularExpressions.Regex.IsMatch(request.CommitSha, "\\A(?:[a-f0-9]{40}|[a-f0-9]{64})\\z"))
            throw new ArgumentException("commitSha deve ser um SHA Git completo.");
        if (request.Kind is "field" or "class" or "function" && request.Offset != 0)
            throw new ArgumentException("offset pagina catálogos/arquivos. Para símbolos, refine query/file ou maxResults.");
        if (request.Kind is "field" or "class" && request.File is not null)
            throw new ArgumentException("file delimita busca de função ou descoberta de arquivos; para campo/classe use o nome qualificado em query.");
        if (request.BuildId == Guid.Empty) throw new ArgumentException("buildId deve identificar um snapshot válido.");
        if (request.Direction is not ("both" or "upstream" or "downstream")) throw new ArgumentException("direction: both, upstream ou downstream.");
        if (request.Kind is "applications" or "builds" && request.File is not null)
            throw new ArgumentException("file não se aplica a catálogos; escolha kind=file, dsl, screen, action ou metadata.");
        var queryLimit = request.Kind is "field" or "class" or "function" ? 4096 : 200;
        if (request.Application?.Length > 100 || request.Version?.Length > 200 || request.Query?.Length > queryLimit || request.File?.Length > 1000)
            throw new ArgumentException("Filtros excedem o tamanho maximo (application 100, version 200, query de simbolo 4096, demais query 200, file 1000).");
        if (request.MaxDepth is < 0 or > 3 || request.MaxResults is < 1 or > 50 || request.Offset is < 0 or > 10000
            || request.MaxFiles is < 1 or > 5 || request.MaxLines is < 1 or > 400 || request.MaxContentChars is < 100 or > 50000)
            throw new ArgumentException("Limites: maxDepth 0..3, maxResults 1..50, offset 0..10000, maxFiles 1..5, maxLines 1..400, maxContentChars 100..50000.");
        if (request.Line is <= 0 || request.EndLine is <= 0 || (request.EndLine.HasValue && (!request.Line.HasValue || request.EndLine < request.Line)))
            throw new ArgumentException("Use line/endLine positivos, com endLine >= line.");
        if (request.Line.HasValue && request.File is null)
            throw new ArgumentException("Informe file ao selecionar line, para manter o recorte explícito.");
        return request;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
