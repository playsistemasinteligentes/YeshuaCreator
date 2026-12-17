namespace IRepository.Read;

public partial interface IPublicacaoAlbumReadRepository
{
    RecoveryPublication? GetRecoveryPublication(int albumId, int publicationId, int tenantId, int userId);
    string? GetRecoveryMap(int publicationId);
    IReadOnlyList<RecoveryPhoto> GetRecoveryPhotos(int albumId, int tenantId, int userId);
    RecoveryJob? GetRecoveryJob(int albumId, int tenantId, int userId, string scope);
}

public sealed class RecoveryPublication
{
    public int Id { get; set; }
    public int AlbumId { get; set; }
    public string? Map { get; set; }
    public string? VideoKey { get; set; }
}

public sealed class RecoveryPhoto
{
    public int Id { get; set; }
    public int UploadId { get; set; }
    public string StorageKey { get; set; } = "";
    public int? RecoveredFrom { get; set; }
}

public sealed class RecoveryJob
{
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
