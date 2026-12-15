using Yeshua.OperationalIntelligence.Api.Contracts;

namespace Yeshua.OperationalIntelligence.Api.Repositories;

public interface ISourceContextRepository
{
    Task<IReadOnlyList<ApplicationSummary>> GetApplicationsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<BuildSummary>> GetBuildsAsync(string application, CancellationToken cancellationToken);
    Task<SourceContextResponse> SearchFieldAsync(FieldSearchRequest request, CancellationToken cancellationToken);
    Task<SourceContextResponse> SearchClassAsync(ClassSearchRequest request, CancellationToken cancellationToken);
    Task<SourceContextResponse> SearchFunctionAsync(FunctionSearchRequest request, CancellationToken cancellationToken);
    Task<SourceContextResponse> SearchFilesAsync(FileSearchRequest request, CancellationToken cancellationToken);
    Task<SourceContextResponse> DiscoverFilesAsync(SourceDiscoveryRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<string>> GetSymbolKeysInRangeAsync(Guid buildId, string file, int startLine, int endLine, CancellationToken cancellationToken)
        => Task.FromResult<IReadOnlyList<string>>([]);
    Task<IReadOnlyList<SourceFileContent>> GetSourceContentsAsync(
        Guid buildId,
        IReadOnlyList<string> files,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<SourceFileHistory>> GetFileHistoryAsync(
        Guid buildId,
        IReadOnlyList<string> files,
        CancellationToken cancellationToken);
}
