using Dapper;
using Microsoft.Extensions.Options;
using Yeshua.OperationalIntelligence.Api.Configuration;
using Yeshua.OperationalIntelligence.Api.Contracts;
using Yeshua.OperationalIntelligence.Api.Database;
using System.IO.Compression;
using System.Text;

namespace Yeshua.OperationalIntelligence.Api.Repositories;

public sealed class SourceContextRepository : ISourceContextRepository
{
    private readonly OperationalIntelligenceDatabase _database;
    private readonly OperationalIntelligenceOptions _options;

    public SourceContextRepository(
        OperationalIntelligenceDatabase database,
        IOptions<OperationalIntelligenceOptions> options)
    {
        _database = database;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<ApplicationSummary>> GetApplicationsAsync(
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT a.ApplicationId, a.Name, COUNT(b.BuildId) AS BuildCount
            FROM OI_Applications a
            LEFT JOIN OI_Builds b ON b.ApplicationId = a.ApplicationId
            GROUP BY a.ApplicationId, a.Name
            ORDER BY a.Name;
            """;

        await using var connection = await _database.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<ApplicationSummary>(Command(sql, cancellationToken));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<BuildSummary>> GetBuildsAsync(
        string application,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT b.BuildId, a.Name AS Application, b.Version, b.CommitSha,
                   b.SourceSolution, b.GeneratedAtUtc, b.CorrelationVersion
            FROM OI_Builds b
            JOIN OI_Applications a ON a.ApplicationId = b.ApplicationId
            WHERE a.Name = @Application
            ORDER BY b.GeneratedAtUtc DESC;
            """;

        await using var connection = await _database.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<BuildSummary>(
            Command(sql, new { Application = application }, cancellationToken));
        return rows.AsList();
    }

    public async Task<SourceContextResponse> SearchFieldAsync(
        FieldSearchRequest request,
        CancellationToken cancellationToken)
    {
        var build = await ResolveBuildAsync(request.Application, request.Version, cancellationToken, request.BuildId, request.CommitSha);
        var maxDepth = NormalizeMaxDepth(request.MaxDepth);
        var maxResults = NormalizeMaxResults(request.MaxResults);

        await using var connection = await _database.OpenConnectionAsync(cancellationToken);
        using var result = await connection.QueryMultipleAsync(Command(
            FieldSql,
            new
            {
                build.BuildId,
                FieldSearch = request.Field,
                request.IncludeSameName, request.SymbolKey,
                MaxDepth = maxDepth,
                MaxResults = maxResults
            },
            cancellationToken));

        var matches = (await result.ReadAsync<SymbolMatch>()).AsList();
        var references = (await result.ReadAsync<ReferenceEvidence>()).AsList();
        var chains = (await result.ReadAsync<FunctionChain>()).AsList();
        var files = (await result.ReadAsync<SourceFileCandidate>()).AsList();
        return Response(build, matches, references, chains, files);
    }

    public async Task<SourceContextResponse> SearchClassAsync(
        ClassSearchRequest request,
        CancellationToken cancellationToken)
    {
        var build = await ResolveBuildAsync(request.Application, request.Version, cancellationToken, request.BuildId, request.CommitSha);
        var maxDepth = NormalizeMaxDepth(request.MaxDepth);
        var maxResults = NormalizeMaxResults(request.MaxResults);

        await using var connection = await _database.OpenConnectionAsync(cancellationToken);
        using var result = await connection.QueryMultipleAsync(Command(
            ClassSql,
            new
            {
                build.BuildId,
                ClassSearch = request.Class,
                request.IncludeSameName, request.SymbolKey,
                MaxDepth = maxDepth,
                MaxResults = maxResults
            },
            cancellationToken));

        var matches = (await result.ReadAsync<SymbolMatch>()).AsList();
        var references = (await result.ReadAsync<ReferenceEvidence>()).AsList();
        var chains = (await result.ReadAsync<FunctionChain>()).AsList();
        var files = (await result.ReadAsync<SourceFileCandidate>()).AsList();
        return Response(build, matches, references, chains, files);
    }

    public async Task<SourceContextResponse> SearchFunctionAsync(
        FunctionSearchRequest request,
        CancellationToken cancellationToken)
    {
        var build = await ResolveBuildAsync(request.Application, request.Version, cancellationToken, request.BuildId, request.CommitSha);
        var maxDepth = NormalizeMaxDepth(request.MaxDepth);
        var maxResults = NormalizeMaxResults(request.MaxResults);

        await using var connection = await _database.OpenConnectionAsync(cancellationToken);
        using var result = await connection.QueryMultipleAsync(Command(
            FunctionSql,
            new
            {
                build.BuildId,
                FunctionSearch = request.Function, request.SymbolKey,
                Direction = request.Direction?.ToUpperInvariant() ?? "BOTH",
                FilePath = request.File,
                request.Line,
                MaxDepth = maxDepth,
                MaxResults = maxResults
            },
            cancellationToken));

        var matches = (await result.ReadAsync<SymbolMatch>()).AsList();
        var references = (await result.ReadAsync<ReferenceEvidence>()).AsList();
        var chains = (await result.ReadAsync<FunctionChain>()).AsList();
        var files = (await result.ReadAsync<SourceFileCandidate>()).AsList();
        return Response(build, matches, references, chains, files);
    }

    public async Task<SourceContextResponse> SearchFilesAsync(
        FileSearchRequest request,
        CancellationToken cancellationToken)
    {
        var build = await ResolveBuildAsync(request.Application, request.Version, cancellationToken, request.BuildId, request.CommitSha);
        var maxResults = NormalizeMaxResults(request.MaxResults);
        var fileHints = request.Files
            .Where(file => !string.IsNullOrWhiteSpace(file))
            .Select(NormalizePathHint)
            .Where(file => !string.IsNullOrWhiteSpace(file))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(Math.Min(maxResults, 25))
            .ToArray();

        if (fileHints.Length == 0)
            return Response(build, [], [], [], []);

        await using var connection = await _database.OpenConnectionAsync(cancellationToken);
        var files = new List<SourceFileCandidate>();

        foreach (var file in fileHints)
        {
            var rows = await connection.QueryAsync<SourceFileCandidate>(Command(
                FileSql,
                new
                {
                    build.BuildId,
                    FilePath = file,
                    Suffix = "%" + EscapeLike(file),
                    MaxResults = Math.Max(1, maxResults)
                },
                cancellationToken));
            files.AddRange(rows);

            if (files.Count >= maxResults)
                break;
        }

        var distinctFiles = files
            .GroupBy(file => file.File, StringComparer.OrdinalIgnoreCase)
            .Select(group => group
                .OrderBy(file => file.Reason, StringComparer.Ordinal)
                .First())
            .OrderBy(file => file.File, StringComparer.OrdinalIgnoreCase)
            .Take(maxResults)
            .ToArray();

        return Response(build, [], [], [], distinctFiles);
    }

    public async Task<SourceContextResponse> DiscoverFilesAsync(
        SourceDiscoveryRequest request, CancellationToken cancellationToken)
    {
        var build = await ResolveBuildAsync(request.Application, request.Version, cancellationToken, request.BuildId, request.CommitSha);
        var limit = NormalizeMaxResults(request.MaxResults);
        const string sql = """
            SELECT f.RelativePath AS [File], f.ArtifactKind, f.SourceRole, f.Ownership,
                   f.Editable, f.SourceOfTruth, hit.Line AS MatchLine
            FROM OI_Files f
            OUTER APPLY
            (
                SELECT TOP (1) tr.Line
                FROM OI_TextReferences tr
                WHERE tr.BuildId = f.BuildId AND tr.FileId = f.FileId
                  AND @Search IS NOT NULL
                  AND (tr.Token COLLATE Latin1_General_100_CI_AI LIKE @Search ESCAPE '\'
                    OR tr.ContextSnippet COLLATE Latin1_General_100_CI_AI LIKE @Search ESCAPE '\')
                ORDER BY tr.Line, tr.ColumnNumber
            ) hit
            WHERE f.BuildId = @BuildId
              AND (@File IS NULL OR REPLACE(f.RelativePath, '\', '/') = @File)
              AND (@Search IS NULL OR hit.Line IS NOT NULL
                   OR f.RelativePath COLLATE Latin1_General_100_CI_AI LIKE @Search ESCAPE '\')
              AND (@Kind = 'file'
                OR (@Kind = 'dsl' AND f.ArtifactKind = 'DSL_SPECIFICATION')
                OR (@Kind = 'screen' AND (f.SourceRole = 'FRONTEND_SOURCE' OR f.ArtifactKind = 'DSL_SPECIFICATION'))
                OR (@Kind = 'action' AND (f.SourceRole IN ('USE_CASE', 'FRONTEND_SOURCE', 'ARCHITECTURE_BORDER')
                     OR f.ArtifactKind = 'DSL_SPECIFICATION'))
                OR (@Kind = 'metadata' AND f.SourceRole = 'ARCHITECTURE_BORDER'
                     AND (f.RelativePath LIKE '%EndPoints%' OR f.RelativePath LIKE '%Modules%')))
            ORDER BY CASE WHEN hit.Line IS NOT NULL THEN 0 ELSE 1 END, f.RelativePath, f.FileId
            OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY;
            """;
        await using var connection = await _database.OpenConnectionAsync(cancellationToken);
        var rows = (await connection.QueryAsync<DiscoveryFileRow>(Command(sql, new
        {
            build.BuildId, request.Kind,
            Search = string.IsNullOrWhiteSpace(request.Query) ? null : "%" + EscapeLike(request.Query.Trim()) + "%",
            File = string.IsNullOrWhiteSpace(request.File) ? null : NormalizePathHint(request.File),
            request.Offset, Limit = limit + 1
        }, cancellationToken))).ToArray();
        var selected = rows.Take(limit).ToArray();
        var files = selected.Select(row => new SourceFileCandidate
        {
            File = row.File, ArtifactKind = row.ArtifactKind, SourceRole = row.SourceRole,
            Ownership = row.Ownership, Editable = row.Editable, SourceOfTruth = row.SourceOfTruth,
            Reason = row.MatchLine.HasValue ? "TEXT_REFERENCE" : "FILE_DISCOVERY"
        }).ToArray();
        var references = selected.Where(row => row.MatchLine.HasValue)
            .Select(row => new ReferenceEvidence("TEXT_REFERENCE", request.Query!, null, null,
                row.File, row.MatchLine!.Value, 0)).ToArray();
        return Response(build, [], references, [], files) with
        {
            NextOffset = rows.Length > limit ? request.Offset + limit : null
        };
    }

    private sealed record DiscoveryFileRow(string File, string ArtifactKind, string SourceRole,
        string Ownership, bool Editable, string SourceOfTruth, int? MatchLine);

    public async Task<IReadOnlyList<SourceFileContent>> GetSourceContentsAsync(
        Guid buildId,
        IReadOnlyList<string> files,
        CancellationToken cancellationToken)
    {
        if (files.Count == 0)
            return [];

        const string sql = """
            SELECT f.RelativePath AS [File], f.ArtifactKind, f.SourceRole, f.Ownership,
                   f.Editable, f.SourceOfTruth, c.Compression, c.Content
            FROM OI_Files f
            JOIN OI_SourceContents c ON c.HashSha256 = f.HashSha256
            WHERE f.BuildId = @BuildId AND f.RelativePath IN @Files;
            """;

        await using var connection = await _database.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<SourceContentRow>(
            Command(sql, new { BuildId = buildId, Files = files }, cancellationToken));
        return rows.Select(row => new SourceFileContent(
                row.File,
                row.ArtifactKind,
                row.SourceRole,
                row.Ownership,
                row.Editable,
                row.SourceOfTruth,
                Decompress(row.Content, row.Compression)))
            .ToArray();
    }

    public async Task<IReadOnlyList<SourceFileHistory>> GetFileHistoryAsync(
        Guid buildId,
        IReadOnlyList<string> files,
        CancellationToken cancellationToken)
    {
        if (files.Count == 0)
            return [];

        const string sql = """
            WITH RankedHistory AS
            (
                SELECT COALESCE(c.NewPath, c.OldPath) AS [File], gc.CommitSha,
                       gc.CommittedAtUtc, gc.AuthorName, gc.Message, c.ChangeType,
                       ROW_NUMBER() OVER
                       (
                           PARTITION BY COALESCE(c.NewPath, c.OldPath)
                           ORDER BY gc.CommittedAtUtc DESC
                       ) AS RowNumber
                FROM OI_Builds b
                JOIN OI_GitRepositories r ON r.ApplicationId = b.ApplicationId
                JOIN OI_GitCommits gc ON gc.RepositoryId = r.RepositoryId
                JOIN OI_GitFileChanges c ON c.CommitId = gc.CommitId
                WHERE b.BuildId = @BuildId
                  AND COALESCE(c.NewPath, c.OldPath) IN @Files
            )
            SELECT [File], CommitSha, CommittedAtUtc, AuthorName, Message, ChangeType
            FROM RankedHistory
            WHERE RowNumber <= 5
            ORDER BY [File], CommittedAtUtc DESC;
            """;

        await using var connection = await _database.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<SourceFileHistory>(
            Command(sql, new { BuildId = buildId, Files = files }, cancellationToken));
        return rows.AsList();
    }

    private static string Decompress(byte[] content, string compression)
    {
        if (!string.Equals(compression, "GZIP", StringComparison.OrdinalIgnoreCase))
            return Encoding.UTF8.GetString(content);

        using var input = new MemoryStream(content);
        using var gzip = new GZipStream(input, CompressionMode.Decompress);
        using var reader = new StreamReader(gzip, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    public async Task<IReadOnlyList<string>> GetSymbolKeysInRangeAsync(Guid buildId, string file, int startLine, int endLine, CancellationToken cancellationToken)
    {
        const string sql = """
            ;WITH SourceSymbols AS (
                SELECT d.SymbolId FROM OI_Declarations d JOIN OI_Files f ON f.FileId=d.FileId
                WHERE d.BuildId=@BuildId AND f.RelativePath=@File AND d.StartLine<=@EndLine AND d.EndLine>=@StartLine
                UNION
                SELECT r.FieldSymbolId FROM OI_FieldReferences r JOIN OI_Files f ON f.FileId=r.FileId
                WHERE r.BuildId=@BuildId AND f.RelativePath=@File AND r.Line BETWEEN @StartLine AND @EndLine
                UNION
                SELECT i.ClassSymbolId FROM OI_ClassInstantiations i JOIN OI_Files f ON f.FileId=i.FileId
                WHERE i.BuildId=@BuildId AND f.RelativePath=@File AND i.Line BETWEEN @StartLine AND @EndLine
                UNION
                SELECT sr.TargetSymbolId FROM OI_SymbolReferences sr JOIN OI_Files f ON f.FileId=sr.FileId
                WHERE sr.BuildId=@BuildId AND f.RelativePath=@File AND sr.Line BETWEEN @StartLine AND @EndLine
                UNION
                SELECT c.CalledFunctionId FROM OI_FunctionCalls c JOIN OI_Files f ON f.FileId=c.FileId
                WHERE c.BuildId=@BuildId AND f.RelativePath=@File AND c.Line BETWEEN @StartLine AND @EndLine
            )
            SELECT DISTINCT s.SymbolKey FROM SourceSymbols r JOIN OI_Symbols s ON s.SymbolId=r.SymbolId AND s.BuildId=@BuildId
            ORDER BY s.SymbolKey;
            """;
        await using var connection = await _database.OpenConnectionAsync(cancellationToken);
        return (await connection.QueryAsync<string>(Command(sql, new { BuildId = buildId, File = file, StartLine = startLine, EndLine = endLine }, cancellationToken))).AsList();
    }

    private async Task<BuildSummary> ResolveBuildAsync(
        string application,
        string? version,
        CancellationToken cancellationToken,
        Guid? buildId = null, string? commitSha = null)
    {
        const string sql = """
            SELECT TOP (1) b.BuildId, a.Name AS Application, b.Version, b.CommitSha,
                   b.SourceSolution, b.GeneratedAtUtc, b.CorrelationVersion
            FROM OI_Builds b
            JOIN OI_Applications a ON a.ApplicationId = b.ApplicationId
            WHERE a.Name = @Application
              AND (@Version IS NULL OR b.Version = @Version)
              AND (@BuildId IS NULL OR b.BuildId = @BuildId)
              AND (@CommitSha IS NULL OR b.CommitSha = @CommitSha)
            ORDER BY b.GeneratedAtUtc DESC, b.BuildId;
            """;

        await using var connection = await _database.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<BuildSummary>(
                   Command(sql, new { Application = application, Version = version, BuildId = buildId, CommitSha = commitSha }, cancellationToken))
               ?? throw new KeyNotFoundException(
                   $"No indexed build was found for application '{application}', version '{version ?? "latest"}' and commit '{commitSha ?? "unspecified"}'.");
    }

    private int NormalizeMaxDepth(int? requested)
        => Math.Clamp(
            requested ?? _options.DefaultMaxDepth,
            0,
            Math.Max(1, _options.MaximumMaxDepth));

    private int NormalizeMaxResults(int? requested)
        => Math.Clamp(
            requested ?? _options.DefaultMaxResults,
            1,
            Math.Max(1, _options.MaximumMaxResults));

    private CommandDefinition Command(string sql, CancellationToken cancellationToken)
        => new(
            sql,
            commandTimeout: _database.CommandTimeoutSeconds,
            cancellationToken: cancellationToken);

    private CommandDefinition Command(string sql, object parameters, CancellationToken cancellationToken)
        => new(
            sql,
            parameters,
            commandTimeout: _database.CommandTimeoutSeconds,
            cancellationToken: cancellationToken);

    private static SourceContextResponse Response(
        BuildSummary build,
        IReadOnlyList<SymbolMatch> matches,
        IReadOnlyList<ReferenceEvidence> references,
        IReadOnlyList<FunctionChain> chains,
        IReadOnlyList<SourceFileCandidate> files)
    {
        var warnings = matches.Count == 0 && references.Count == 0 && files.Count == 0
            ? new[] { "No matching source symbol was found in the selected build." }
            : Array.Empty<string>();
        return new SourceContextResponse(build, matches, references, chains, files, warnings);
    }

    private static string NormalizePathHint(string value)
    {
        var normalized = value.Trim().Trim('"').Replace('\\', '/');
        var srcIndex = normalized.IndexOf("/src/", StringComparison.OrdinalIgnoreCase);
        if (srcIndex >= 0)
            normalized = normalized[(srcIndex + 1)..];

        return normalized;
    }

    private static string EscapeLike(string value) =>
        value.Replace(@"\", @"\\", StringComparison.Ordinal)
            .Replace("%", @"\%", StringComparison.Ordinal)
            .Replace("_", @"\_", StringComparison.Ordinal)
            .Replace("[", @"\[", StringComparison.Ordinal);

    private const string BoundedCallersSql = """

        DECLARE @Level INT = 0, @Remaining INT;
        WHILE @Level < @MaxDepth
        BEGIN
            SET @Remaining = @MaxResults - (SELECT COUNT(*) FROM #Chains);
            IF @Remaining <= 0 BREAK;
            ;WITH Neighbors AS
            (
                SELECT c.ReferenceId, fc.CallerFunctionId AS FunctionId, caller.QualifiedName,
                       caller.QualifiedName + N' -> ' + c.FunctionPath AS FunctionPath,
                       ROW_NUMBER() OVER (PARTITION BY fc.CallerFunctionId ORDER BY c.FunctionId, fc.FunctionCallId) AS Choice
                FROM #Chains c
                JOIN OI_FunctionCalls fc ON fc.BuildId = @BuildId AND fc.CalledFunctionId = c.FunctionId
                JOIN OI_Symbols caller ON caller.SymbolId = fc.CallerFunctionId
                WHERE c.Depth = @Level
                  AND NOT EXISTS (SELECT 1 FROM #Chains visited WHERE visited.FunctionId = fc.CallerFunctionId)
            )
            INSERT INTO #Chains
            SELECT TOP (@Remaining) ReferenceId, FunctionId, @Level + 1, FunctionPath, ''
            FROM Neighbors WHERE Choice = 1 ORDER BY QualifiedName, FunctionId;
            SET @Level = @Level + 1;
        END;

        """;

    private const string FieldSql = """
        DECLARE @FieldName NVARCHAR(500) = RIGHT(@FieldSearch, CHARINDEX('.', REVERSE(@FieldSearch) + '.') - 1);
        CREATE TABLE #Targets
        (
            SymbolId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            MatchKind NVARCHAR(30) NOT NULL
        );

        INSERT INTO #Targets
        SELECT SymbolId, N'EXACT_SYMBOL'
        FROM OI_Symbols
        WHERE BuildId = @BuildId
          AND Kind IN (N'FIELD', N'PROPERTY')
          AND ((@SymbolKey IS NOT NULL AND SymbolKey COLLATE Latin1_General_100_BIN2 = @SymbolKey) OR (@SymbolKey IS NULL AND QualifiedName = @FieldSearch));

        IF @SymbolKey IS NULL AND @IncludeSameName = 1
        BEGIN
            INSERT INTO #Targets
            SELECT s.SymbolId, N'SAME_NAME_CANDIDATE'
            FROM OI_Symbols s
            WHERE s.BuildId = @BuildId
              AND s.Kind IN (N'FIELD', N'PROPERTY')
              AND s.Name = @FieldName
              AND NOT EXISTS (SELECT 1 FROM #Targets t WHERE t.SymbolId = s.SymbolId);
        END;

        SELECT TOP (@MaxResults) s.SymbolId, t.MatchKind, s.Kind AS SymbolKind,
               s.QualifiedName, f.RelativePath AS [File], d.StartLine, d.EndLine, s.SymbolKey
        FROM #Targets t
        JOIN OI_Symbols s ON s.SymbolId = t.SymbolId
        LEFT JOIN OI_Declarations d ON d.BuildId = @BuildId AND d.SymbolId = s.SymbolId
        LEFT JOIN OI_Files f ON f.FileId = d.FileId
        ORDER BY t.MatchKind, s.QualifiedName, f.RelativePath, d.StartLine;

        SELECT TOP (@MaxResults) evidence.Kind, evidence.Symbol, evidence.AccessKind,
               evidence.ContainingFunction, evidence.[File], evidence.Line, evidence.[Column]
        FROM
        (
            SELECT N'FIELD_REFERENCE' AS Kind, s.QualifiedName AS Symbol,
                   r.AccessKind, owner.QualifiedName AS ContainingFunction,
                   f.RelativePath AS [File], r.Line, r.ColumnNumber AS [Column]
            FROM #Targets t
            JOIN OI_Symbols s ON s.SymbolId = t.SymbolId
            JOIN OI_FieldReferences r ON r.BuildId = @BuildId AND r.FieldSymbolId = t.SymbolId
            JOIN OI_Files f ON f.FileId = r.FileId
            LEFT JOIN OI_Symbols owner ON owner.SymbolId = r.ContainingFunctionId
            UNION ALL
            SELECT N'TEXT_REFERENCE', tr.Token, tr.ReferenceKind,
                   CAST(NULL AS NVARCHAR(MAX)), f.RelativePath, tr.Line, tr.ColumnNumber
            FROM OI_TextReferences tr
            JOIN OI_Files f ON f.FileId = tr.FileId
            WHERE tr.BuildId = @BuildId AND tr.Token = @FieldName
        ) evidence
        ORDER BY evidence.[File], evidence.Line;

        CREATE TABLE #Chains
        (
            ReferenceId UNIQUEIDENTIFIER NOT NULL,
            FunctionId UNIQUEIDENTIFIER NOT NULL,
            Depth INT NOT NULL,
            FunctionPath NVARCHAR(MAX) NOT NULL,
            VisitedIds VARCHAR(MAX) NOT NULL
        );

        ;WITH Seeds AS
        (
            SELECT r.FieldReferenceId AS ReferenceId, r.ContainingFunctionId AS FunctionId, 0 AS Depth,
                   CAST(fn.QualifiedName AS NVARCHAR(MAX)) AS FunctionPath,
                   ROW_NUMBER() OVER (PARTITION BY r.ContainingFunctionId ORDER BY r.FileId, r.Line, r.FieldReferenceId) AS Choice
            FROM OI_FieldReferences r
            JOIN #Targets t ON t.SymbolId = r.FieldSymbolId
            JOIN OI_Symbols fn ON fn.SymbolId = r.ContainingFunctionId
            WHERE r.BuildId = @BuildId AND r.ContainingFunctionId IS NOT NULL

        )
        INSERT INTO #Chains
        SELECT TOP (@MaxResults) ReferenceId, FunctionId, Depth, FunctionPath, '' FROM Seeds
        WHERE Choice = 1 ORDER BY FunctionId;
        """ + BoundedCallersSql + """

        SELECT TOP (@MaxResults) N'UPSTREAM' AS Direction, c.Depth, c.FunctionPath AS [Path],
               f.RelativePath AS ReferenceFile, r.Line AS ReferenceLine,
               CONVERT(BIT, CASE WHEN NOT EXISTS
               (
                   SELECT 1 FROM OI_FunctionCalls parent
                   WHERE parent.BuildId = @BuildId AND parent.CalledFunctionId = c.FunctionId
               ) THEN 1 ELSE 0 END) AS IsRoot, (SELECT endpoint.SymbolKey FROM OI_Symbols endpoint WHERE endpoint.SymbolId=c.FunctionId AND endpoint.BuildId=@BuildId) AS SymbolKey
        FROM #Chains c
        JOIN OI_FieldReferences r ON r.FieldReferenceId = c.ReferenceId
        JOIN OI_Files f ON f.FileId = r.FileId
        ORDER BY f.RelativePath, r.Line, c.Depth DESC, c.FunctionPath;

        ;WITH RelevantFiles AS
        (
            SELECT d.FileId, N'FIELD_DECLARATION' AS Reason
            FROM #Targets t JOIN OI_Declarations d ON d.SymbolId = t.SymbolId AND d.BuildId = @BuildId
            UNION
            SELECT r.FileId, N'FIELD_REFERENCE'
            FROM #Targets t JOIN OI_FieldReferences r ON r.FieldSymbolId = t.SymbolId AND r.BuildId = @BuildId
            UNION
            SELECT d.FileId, N'CALLER_CHAIN'
            FROM #Chains c JOIN OI_Declarations d ON d.SymbolId = c.FunctionId AND d.BuildId = @BuildId
            UNION
            SELECT tr.FileId, N'TEXT_REFERENCE'
            FROM OI_TextReferences tr
            WHERE tr.BuildId = @BuildId AND tr.Token = @FieldName
        )
        SELECT TOP (@MaxResults) f.RelativePath AS [File], rf.Reason,
               f.ArtifactKind, f.SourceRole, f.Ownership, f.Editable, f.SourceOfTruth
        FROM RelevantFiles rf JOIN OI_Files f ON f.FileId = rf.FileId
        ORDER BY f.RelativePath, rf.Reason;
        """;

    private const string ClassSql = """
        DECLARE @ClassName NVARCHAR(500) = RIGHT(@ClassSearch, CHARINDEX('.', REVERSE(@ClassSearch) + '.') - 1);
        CREATE TABLE #Targets
        (
            SymbolId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            MatchKind NVARCHAR(30) NOT NULL
        );

        INSERT INTO #Targets
        SELECT SymbolId, N'EXACT_SYMBOL'
        FROM OI_Symbols
        WHERE BuildId = @BuildId AND Kind IN (N'CLASS',N'INTERFACE',N'STRUCT',N'ENUM',N'DELEGATE') AND ((@SymbolKey IS NOT NULL AND SymbolKey COLLATE Latin1_General_100_BIN2 = @SymbolKey) OR (@SymbolKey IS NULL AND QualifiedName = @ClassSearch));

        IF @SymbolKey IS NULL AND @IncludeSameName = 1
        BEGIN
            INSERT INTO #Targets
            SELECT s.SymbolId, N'SAME_NAME_CANDIDATE'
            FROM OI_Symbols s
            WHERE s.BuildId = @BuildId AND s.Kind IN (N'CLASS',N'INTERFACE',N'STRUCT',N'ENUM',N'DELEGATE') AND s.Name = @ClassName
              AND NOT EXISTS (SELECT 1 FROM #Targets t WHERE t.SymbolId = s.SymbolId);
        END;

        SELECT TOP (@MaxResults) s.SymbolId, t.MatchKind, s.Kind AS SymbolKind,
               s.QualifiedName, f.RelativePath AS [File], d.StartLine, d.EndLine, s.SymbolKey
        FROM #Targets t
        JOIN OI_Symbols s ON s.SymbolId = t.SymbolId
        LEFT JOIN OI_Declarations d ON d.BuildId = @BuildId AND d.SymbolId = s.SymbolId
        LEFT JOIN OI_Files f ON f.FileId = d.FileId
        ORDER BY t.MatchKind, s.QualifiedName, f.RelativePath, d.StartLine;

        SELECT TOP (@MaxResults) evidence.Kind, evidence.Symbol, evidence.AccessKind,
               evidence.ContainingFunction, evidence.[File], evidence.Line, evidence.[Column]
        FROM
        (
            SELECT N'CLASS_INSTANTIATION' AS Kind, s.QualifiedName AS Symbol,
                   CAST(NULL AS NVARCHAR(50)) AS AccessKind, owner.QualifiedName AS ContainingFunction,
                   f.RelativePath AS [File], i.Line, i.ColumnNumber AS [Column]
            FROM #Targets t
            JOIN OI_Symbols s ON s.SymbolId = t.SymbolId
            JOIN OI_ClassInstantiations i ON i.BuildId = @BuildId AND i.ClassSymbolId = t.SymbolId
            JOIN OI_Files f ON f.FileId = i.FileId
            LEFT JOIN OI_Symbols owner ON owner.SymbolId = i.ContainingFunctionId
            UNION ALL
            SELECT sr.ReferenceKind, target.QualifiedName, sr.ResolutionKind, owner.QualifiedName,
                   f.RelativePath, sr.Line, sr.ColumnNumber
            FROM #Targets t JOIN OI_SymbolReferences sr ON sr.TargetSymbolId=t.SymbolId AND sr.BuildId=@BuildId
            JOIN OI_Symbols target ON target.SymbolId=t.SymbolId
            JOIN OI_Files f ON f.FileId=sr.FileId
            LEFT JOIN OI_Symbols owner ON owner.SymbolId=sr.ContainingFunctionId
            UNION ALL
            SELECT N'TEXT_REFERENCE', tr.Token, tr.ReferenceKind,
                   CAST(NULL AS NVARCHAR(MAX)), f.RelativePath, tr.Line, tr.ColumnNumber
            FROM OI_TextReferences tr
            JOIN OI_Files f ON f.FileId = tr.FileId
            WHERE tr.BuildId = @BuildId AND tr.Token = @ClassName
        ) evidence
        ORDER BY evidence.[File], evidence.Line;

        CREATE TABLE #Chains
        (
            ReferenceId UNIQUEIDENTIFIER NOT NULL,
            FunctionId UNIQUEIDENTIFIER NOT NULL,
            Depth INT NOT NULL,
            FunctionPath NVARCHAR(MAX) NOT NULL,
            VisitedIds VARCHAR(MAX) NOT NULL
        );

        ;WITH Seeds AS
        (
            SELECT i.InstantiationId AS ReferenceId, i.ContainingFunctionId AS FunctionId, 0 AS Depth,
                   CAST(fn.QualifiedName AS NVARCHAR(MAX)) AS FunctionPath,
                   ROW_NUMBER() OVER (PARTITION BY i.ContainingFunctionId ORDER BY i.FileId, i.Line, i.InstantiationId) AS Choice
            FROM OI_ClassInstantiations i
            JOIN #Targets t ON t.SymbolId = i.ClassSymbolId
            JOIN OI_Symbols fn ON fn.SymbolId = i.ContainingFunctionId
            WHERE i.BuildId = @BuildId AND i.ContainingFunctionId IS NOT NULL

        )
        INSERT INTO #Chains
        SELECT TOP (@MaxResults) ReferenceId, FunctionId, Depth, FunctionPath, '' FROM Seeds
        WHERE Choice = 1 ORDER BY FunctionId;
        """ + BoundedCallersSql + """

        SELECT TOP (@MaxResults) N'UPSTREAM' AS Direction, c.Depth, c.FunctionPath AS [Path],
               f.RelativePath AS ReferenceFile, i.Line AS ReferenceLine,
               CONVERT(BIT, CASE WHEN NOT EXISTS
               (
                   SELECT 1 FROM OI_FunctionCalls parent
                   WHERE parent.BuildId = @BuildId AND parent.CalledFunctionId = c.FunctionId
               ) THEN 1 ELSE 0 END) AS IsRoot, (SELECT endpoint.SymbolKey FROM OI_Symbols endpoint WHERE endpoint.SymbolId=c.FunctionId AND endpoint.BuildId=@BuildId) AS SymbolKey
        FROM #Chains c
        JOIN OI_ClassInstantiations i ON i.InstantiationId = c.ReferenceId
        JOIN OI_Files f ON f.FileId = i.FileId
        ORDER BY f.RelativePath, i.Line, c.Depth DESC, c.FunctionPath;

        ;WITH RelevantFiles AS
        (
            SELECT d.FileId, N'CLASS_DECLARATION' AS Reason
            FROM #Targets t JOIN OI_Declarations d ON d.SymbolId = t.SymbolId AND d.BuildId = @BuildId
            UNION
            SELECT i.FileId, N'CLASS_INSTANTIATION'
            FROM #Targets t JOIN OI_ClassInstantiations i ON i.ClassSymbolId = t.SymbolId AND i.BuildId = @BuildId
            UNION
            SELECT d.FileId, N'CALLER_CHAIN'
            FROM #Chains c JOIN OI_Declarations d ON d.SymbolId = c.FunctionId AND d.BuildId = @BuildId
            UNION
            SELECT sr.FileId, sr.ReferenceKind FROM #Targets t
            JOIN OI_SymbolReferences sr ON sr.TargetSymbolId=t.SymbolId AND sr.BuildId=@BuildId
            UNION
            SELECT tr.FileId, N'TEXT_REFERENCE'
            FROM OI_TextReferences tr
            WHERE tr.BuildId = @BuildId AND tr.Token = @ClassName
        )
        SELECT TOP (@MaxResults) f.RelativePath AS [File], rf.Reason,
               f.ArtifactKind, f.SourceRole, f.Ownership, f.Editable, f.SourceOfTruth
        FROM RelevantFiles rf JOIN OI_Files f ON f.FileId = rf.FileId
        ORDER BY f.RelativePath, rf.Reason;
        """;

    private const string FunctionSql = """
        DECLARE @FunctionName NVARCHAR(500) = RIGHT(@FunctionSearch, CHARINDEX('.', REVERSE(@FunctionSearch) + '.') - 1);
        CREATE TABLE #Targets
        (
            SymbolId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
            MatchKind NVARCHAR(30) NOT NULL
        );

        INSERT INTO #Targets
        SELECT DISTINCT s.SymbolId,
               CASE WHEN @SymbolKey IS NOT NULL OR s.QualifiedName = @FunctionSearch THEN N'EXACT_SYMBOL' ELSE N'NAME_MATCH' END
        FROM OI_Symbols s
        WHERE s.BuildId = @BuildId
          AND s.Kind IN (N'METHOD', N'CONSTRUCTOR', N'ACCESSOR', N'LOCAL_FUNCTION', N'LAMBDA')
          AND ((@SymbolKey IS NOT NULL AND s.SymbolKey COLLATE Latin1_General_100_BIN2 = @SymbolKey) OR (@SymbolKey IS NULL AND (s.QualifiedName = @FunctionSearch
            OR (CHARINDEX('.', @FunctionSearch) = 0 AND s.Name = @FunctionName)
            OR (CHARINDEX('(', @FunctionSearch) = 0
                AND (LEFT(s.QualifiedName, CHARINDEX('(', s.QualifiedName + '(') - 1) = @FunctionSearch
                  OR RIGHT(LEFT(s.QualifiedName, CHARINDEX('(', s.QualifiedName + '(') - 1), LEN(@FunctionSearch) + 1) = N'.' + @FunctionSearch)))));

        -- Older snapshots can register only the generated signature of a partial
        -- method. Body sites retain its EXACT enclosing symbol, not a text match.
        ;WITH SelectedTargets AS
        (
            SELECT TOP (CASE WHEN @FilePath IS NULL THEN @MaxResults ELSE 2147483647 END) t.SymbolId
            FROM #Targets t JOIN OI_Symbols s ON s.SymbolId=t.SymbolId
            ORDER BY t.MatchKind,s.QualifiedName,t.SymbolId
        ), OwnedSites AS
        (
            SELECT t.SymbolId,c.FileId,c.Line,c.ColumnNumber,N'CALL' AS Origin
            FROM SelectedTargets t JOIN OI_FunctionCalls c ON c.BuildId=@BuildId AND c.CallerFunctionId=t.SymbolId
            UNION ALL
            SELECT t.SymbolId,r.FileId,r.Line,r.ColumnNumber,N'FIELD_REFERENCE'
            FROM SelectedTargets t JOIN OI_FieldReferences r ON r.BuildId=@BuildId AND r.ContainingFunctionId=t.SymbolId
            UNION ALL
            SELECT t.SymbolId,i.FileId,i.Line,i.ColumnNumber,N'CLASS_INSTANTIATION'
            FROM SelectedTargets t JOIN OI_ClassInstantiations i ON i.BuildId=@BuildId AND i.ContainingFunctionId=t.SymbolId
            UNION ALL
            SELECT t.SymbolId,r.FileId,r.Line,r.ColumnNumber,r.ReferenceKind
            FROM SelectedTargets t JOIN OI_SymbolReferences r ON r.BuildId=@BuildId AND r.ContainingFunctionId=t.SymbolId
        ), RankedSites AS
        (
            SELECT b.*,ROW_NUMBER() OVER (PARTITION BY b.SymbolId,b.FileId ORDER BY b.Line,b.ColumnNumber,b.Origin) AS Choice
            FROM OwnedSites b JOIN OI_Files f ON f.FileId=b.FileId AND f.BuildId=@BuildId
            WHERE b.Line IS NOT NULL
              AND (@FilePath IS NULL OR CHARINDEX(REPLACE(@FilePath,'\','/'),REPLACE(f.RelativePath,'\','/'))>0)
              AND (@Line IS NULL OR b.Line=@Line)
        )
        SELECT SymbolId,FileId,Line,ColumnNumber,Origin INTO #FunctionSites FROM RankedSites WHERE Choice=1;

        IF @FilePath IS NOT NULL
            DELETE t FROM #Targets t WHERE NOT EXISTS
            (
                SELECT 1 FROM OI_Declarations d JOIN OI_Files f ON f.FileId=d.FileId
                WHERE d.BuildId=@BuildId AND d.SymbolId=t.SymbolId
                  AND CHARINDEX(REPLACE(@FilePath,'\','/'),REPLACE(f.RelativePath,'\','/'))>0
                  AND (@Line IS NULL OR @Line BETWEEN d.StartLine AND d.EndLine)
            ) AND NOT EXISTS (SELECT 1 FROM #FunctionSites b WHERE b.SymbolId=t.SymbolId);

        SELECT TOP (@MaxResults) s.SymbolId, t.MatchKind, s.Kind AS SymbolKind,
               s.QualifiedName, f.RelativePath AS [File], d.StartLine, d.EndLine, s.SymbolKey
        FROM #Targets t
        JOIN OI_Symbols s ON s.SymbolId = t.SymbolId
        LEFT JOIN OI_Declarations d ON d.BuildId = @BuildId AND d.SymbolId = s.SymbolId
        LEFT JOIN OI_Files f ON f.FileId = d.FileId
        ORDER BY t.MatchKind, s.QualifiedName, f.RelativePath, d.StartLine;

        SELECT TOP (@MaxResults) evidence.Kind, evidence.Symbol, evidence.AccessKind,
               evidence.ContainingFunction, evidence.[File], evidence.Line, evidence.[Column]
        FROM
        (
            SELECT N'FUNCTION_DECLARATION' AS Kind, s.QualifiedName AS Symbol,
                   CAST(NULL AS NVARCHAR(50)) AS AccessKind, s.QualifiedName AS ContainingFunction,
                   f.RelativePath AS [File], d.StartLine AS Line, d.StartColumn AS [Column]
            FROM #Targets t
            JOIN OI_Symbols s ON s.SymbolId = t.SymbolId
            JOIN OI_Declarations d ON d.BuildId = @BuildId AND d.SymbolId = t.SymbolId
            JOIN OI_Files f ON f.FileId = d.FileId
            UNION ALL
            SELECT N'FUNCTION_SOURCE',s.QualifiedName,b.Origin,s.QualifiedName,f.RelativePath,b.Line,b.ColumnNumber
            FROM #FunctionSites b JOIN #Targets t ON t.SymbolId=b.SymbolId
            JOIN OI_Symbols s ON s.SymbolId=b.SymbolId JOIN OI_Files f ON f.FileId=b.FileId
            UNION ALL
            SELECT sr.ReferenceKind, target.QualifiedName, sr.ResolutionKind, owner.QualifiedName,
                   f.RelativePath, sr.Line, sr.ColumnNumber
            FROM #Targets t JOIN OI_SymbolReferences sr ON sr.TargetSymbolId=t.SymbolId AND sr.BuildId=@BuildId
            JOIN OI_Symbols target ON target.SymbolId=t.SymbolId
            JOIN OI_Files f ON f.FileId=sr.FileId
            LEFT JOIN OI_Symbols owner ON owner.SymbolId=sr.ContainingFunctionId
            UNION ALL
            SELECT N'TEXT_REFERENCE', tr.Token, tr.ReferenceKind,
                   CAST(NULL AS NVARCHAR(MAX)), f.RelativePath, tr.Line, tr.ColumnNumber
            FROM OI_TextReferences tr
            JOIN OI_Files f ON f.FileId = tr.FileId
            WHERE tr.BuildId = @BuildId AND tr.Token = @FunctionName
        ) evidence
        ORDER BY CASE WHEN evidence.Kind=N'FUNCTION_SOURCE' THEN 0 ELSE 1 END,evidence.[File],evidence.Line;

        CREATE TABLE #Closure
        (
            Direction NVARCHAR(20) NOT NULL,
            FunctionId UNIQUEIDENTIFIER NOT NULL,
            Depth INT NOT NULL,
            FunctionPath NVARCHAR(MAX) NOT NULL,
            VisitedIds VARCHAR(MAX) NOT NULL
        );

        INSERT INTO #Closure
        SELECT TOP (@MaxResults) N'UPSTREAM', t.SymbolId, 0, s.QualifiedName, ''
        FROM #Targets t JOIN OI_Symbols s ON s.SymbolId = t.SymbolId
        ORDER BY t.MatchKind, s.QualifiedName, s.SymbolId;
        INSERT INTO #Closure
        SELECT N'DOWNSTREAM', FunctionId, Depth, FunctionPath, VisitedIds FROM #Closure;

        -- Breadth-first, one representative path per node/direction. Budget applies
        -- during expansion, rather than after enumerating every possible path.
        DECLARE @Level INT = 0, @Remaining INT;
        WHILE @Level < @MaxDepth
        BEGIN
            SET @Remaining = @MaxResults - (SELECT COUNT(*) FROM #Closure WHERE Direction = 'UPSTREAM');
            ;WITH Neighbors AS
            (
                SELECT fc.CallerFunctionId AS FunctionId, caller.QualifiedName,
                       caller.QualifiedName + N' -> ' + c.FunctionPath AS FunctionPath,
                       ROW_NUMBER() OVER (PARTITION BY fc.CallerFunctionId ORDER BY c.FunctionId, fc.FunctionCallId) AS Choice
                FROM #Closure c
                JOIN OI_FunctionCalls fc ON fc.BuildId = @BuildId AND fc.CalledFunctionId = c.FunctionId
                JOIN OI_Symbols caller ON caller.SymbolId = fc.CallerFunctionId
                WHERE c.Direction = 'UPSTREAM' AND c.Depth = @Level
                  AND NOT EXISTS (SELECT 1 FROM #Closure visited WHERE visited.Direction = 'UPSTREAM' AND visited.FunctionId = fc.CallerFunctionId)
            )
            INSERT INTO #Closure
            SELECT TOP (@Remaining) 'UPSTREAM', FunctionId, @Level + 1, FunctionPath, ''
            FROM Neighbors WHERE Choice = 1 ORDER BY QualifiedName, FunctionId;

            SET @Remaining = @MaxResults - (SELECT COUNT(*) FROM #Closure WHERE Direction = 'DOWNSTREAM');
            ;WITH Neighbors AS
            (
                SELECT fc.CalledFunctionId AS FunctionId, called.QualifiedName,
                       c.FunctionPath + N' -> ' + called.QualifiedName AS FunctionPath,
                       ROW_NUMBER() OVER (PARTITION BY fc.CalledFunctionId ORDER BY c.FunctionId, fc.FunctionCallId) AS Choice
                FROM #Closure c
                JOIN OI_FunctionCalls fc ON fc.BuildId = @BuildId AND fc.CallerFunctionId = c.FunctionId
                JOIN OI_Symbols called ON called.SymbolId = fc.CalledFunctionId
                WHERE c.Direction = 'DOWNSTREAM' AND c.Depth = @Level
                  AND NOT EXISTS (SELECT 1 FROM #Closure visited WHERE visited.Direction = 'DOWNSTREAM' AND visited.FunctionId = fc.CalledFunctionId)
            )
            INSERT INTO #Closure
            SELECT TOP (@Remaining) 'DOWNSTREAM', FunctionId, @Level + 1, FunctionPath, ''
            FROM Neighbors WHERE Choice = 1 ORDER BY QualifiedName, FunctionId;
            SET @Level = @Level + 1;
        END;

        SELECT TOP (@MaxResults) c.Direction, c.Depth, c.FunctionPath AS [Path],
               CAST(NULL AS NVARCHAR(2000)) AS ReferenceFile,
               CAST(NULL AS INT) AS ReferenceLine,
               CONVERT(BIT, CASE WHEN c.Direction = N'UPSTREAM' AND NOT EXISTS
               (
                   SELECT 1 FROM OI_FunctionCalls parent
                   WHERE parent.BuildId = @BuildId AND parent.CalledFunctionId = c.FunctionId
               ) THEN 1 ELSE 0 END) AS IsRoot, (SELECT endpoint.SymbolKey FROM OI_Symbols endpoint WHERE endpoint.SymbolId=c.FunctionId AND endpoint.BuildId=@BuildId) AS SymbolKey
        FROM #Closure c
        WHERE @Direction = 'BOTH' OR c.Direction = @Direction
        ORDER BY c.Depth, c.Direction, c.FunctionPath;

        ;WITH RelevantFiles AS
        (
            SELECT d.FileId,
                   CASE c.Direction WHEN N'UPSTREAM' THEN N'UPSTREAM_CALL_CHAIN' ELSE N'DOWNSTREAM_CALL_CHAIN' END AS Reason
            FROM #Closure c
            JOIN OI_Declarations d ON d.BuildId = @BuildId AND d.SymbolId = c.FunctionId
            WHERE @Direction = 'BOTH' OR c.Direction = @Direction
            UNION
            SELECT sr.FileId, sr.ReferenceKind FROM #Targets t
            JOIN OI_SymbolReferences sr ON sr.TargetSymbolId=t.SymbolId AND sr.BuildId=@BuildId
            UNION
            SELECT b.FileId,N'FUNCTION_SOURCE' FROM #FunctionSites b JOIN #Targets t ON t.SymbolId=b.SymbolId
            UNION
            SELECT tr.FileId, N'TEXT_REFERENCE'
            FROM OI_TextReferences tr
            WHERE tr.BuildId = @BuildId AND tr.Token = @FunctionName
        )
        SELECT TOP (@MaxResults) f.RelativePath AS [File], rf.Reason,
               f.ArtifactKind, f.SourceRole, f.Ownership, f.Editable, f.SourceOfTruth,
               (SELECT MIN(site.Line) FROM #FunctionSites site JOIN #Targets target ON target.SymbolId=site.SymbolId WHERE site.FileId=f.FileId) AS EvidenceLine
        FROM RelevantFiles rf
        JOIN OI_Files f ON f.FileId = rf.FileId
        ORDER BY CASE WHEN rf.Reason=N'FUNCTION_SOURCE' THEN 0 ELSE 1 END,
                 CASE WHEN f.ArtifactKind=N'APPLICATION_SOURCE' THEN 0 ELSE 1 END,f.RelativePath,Reason;
        """;

    private const string FileSql = """
        SELECT TOP (@MaxResults) f.RelativePath AS [File],
               CASE
                   WHEN REPLACE(f.RelativePath, '\', '/') = @FilePath THEN N'LOG_FILE_EXACT'
                   ELSE N'LOG_FILE_SUFFIX'
               END AS Reason,
               f.ArtifactKind, f.SourceRole, f.Ownership, f.Editable, f.SourceOfTruth
        FROM OI_Files f
        WHERE f.BuildId = @BuildId
          AND
          (
              REPLACE(f.RelativePath, '\', '/') = @FilePath
              OR REPLACE(f.RelativePath, '\', '/') LIKE @Suffix ESCAPE '\'
          )
        ORDER BY
            CASE WHEN REPLACE(f.RelativePath, '\', '/') = @FilePath THEN 0 ELSE 1 END,
            LEN(f.RelativePath),
            f.RelativePath;
        """;

    private sealed class SourceContentRow
    {
        public string File { get; init; } = string.Empty;
        public string ArtifactKind { get; init; } = string.Empty;
        public string SourceRole { get; init; } = string.Empty;
        public string Ownership { get; init; } = string.Empty;
        public bool Editable { get; init; }
        public string SourceOfTruth { get; init; } = string.Empty;
        public string Compression { get; init; } = string.Empty;
        public byte[] Content { get; init; } = [];
    }
}
