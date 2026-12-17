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
    public string? YouTubeVideoId { get; set; }
    public string? ChannelId { get; set; }
    public int? Privacy { get; set; }
    public int Status { get; set; }

    public bool CanDownloadDirect => Status is 50 or 60 && Privacy is 2 or 3
        && System.Text.RegularExpressions.Regex.IsMatch(YouTubeVideoId ?? "", "\\A[A-Za-z0-9_-]{11}\\z")
        && System.Text.RegularExpressions.Regex.IsMatch(ChannelId ?? "", "\\AUC[A-Za-z0-9_-]{22}\\z");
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
