using IRepository.Read;

namespace Read.Repository;

public partial class PublicacaoAlbumReadRepository
{
    public RecoveryPublication? GetRecoveryPublication(int albumId, int publicationId, int tenantId, int userId)
    {
        const string sql = """
            SELECT TOP (1) Id, AlbumId, MapaRecuperacao AS Map, VideoStorageKey AS VideoKey,
                   YouTubeVideoId, CanalYouTubeId AS ChannelId, PrivacidadeYouTube AS Privacy, Status
              FROM PublicacaoAlbum
             WHERE AlbumId = @AlbumId AND TenantID = @TenantId AND UserId = @UserId AND Deleted = 0
               AND Status IN (40,45,50,60) AND MapaRecuperacao IS NOT NULL
               AND (@PublicationId = 0 OR Id = @PublicationId)
             ORDER BY Id DESC;
            """;
        return _unitOfWork.Query<RecoveryPublication>(sql, new { AlbumId = albumId, PublicationId = publicationId, TenantId = tenantId, UserId = userId }).FirstOrDefault();
    }

    public string? GetRecoveryMap(int publicationId)
    {
        const string sql = "SELECT MapaRecuperacao FROM PublicacaoAlbum WHERE Id=@Id AND TenantID=@Tenant AND UserId=@User AND Deleted=0;";
        return _unitOfWork.Query<string>(sql, new { Id = publicationId, Tenant = _executionContext.TenantID, User = _executionContext.UserId }).FirstOrDefault();
    }

    public IReadOnlyList<RecoveryPhoto> GetRecoveryPhotos(int albumId, int tenantId, int userId)
    {
        const string sql = """
            SELECT DISTINCT f.Id, f.StorageKey, f.PublicacaoRecuperacaoId AS RecoveredFrom, ISNULL(u.Id,0) AS UploadId
              FROM AlbumFoto af JOIN Foto f ON f.Id=af.FotoId
              LEFT JOIN yFileUpload u ON u.TenantID=f.TenantID AND u.UserId=f.UserId AND u.FilePath=f.StorageKey
               AND u.Type='memorias.photo' AND u.EntityType='Album' AND u.EntityId=CONVERT(varchar(20),af.AlbumId)
               AND u.Status=1 AND u.Deleted=0
             WHERE af.AlbumId=@AlbumId AND af.TenantID=@TenantId AND af.UserId=@UserId AND af.Deleted=0
               AND f.TenantID=@TenantId AND f.UserId=@UserId AND f.Deleted=0;
            """;
        return _unitOfWork.Query<RecoveryPhoto>(sql, new { AlbumId = albumId, TenantId = tenantId, UserId = userId }).ToArray();
    }

    public RecoveryJob? GetRecoveryJob(int albumId, int tenantId, int userId, string scope)
    {
        const string sql = """
            SELECT TOP (1) s.Status, s.CreatedAt FROM ySaga s
              JOIN PublicacaoAlbum p ON s.EntityId=CONVERT(varchar(20),p.Id)
             WHERE p.AlbumId=@AlbumId AND p.TenantID=@TenantId AND p.UserId=@UserId AND p.Deleted=0
               AND s.Type='RecuperarFotosAlbumSaga' AND s.EntityType='PublicacaoAlbumEntity'
               AND s.TenantID=@TenantId AND s.UserId=@UserId AND s.ProcessingScope=@Scope AND s.Deleted=0
             ORDER BY s.Id DESC;
            """;
        return _unitOfWork.Query<RecoveryJob>(sql, new { AlbumId = albumId, TenantId = tenantId, UserId = userId, Scope = scope }).FirstOrDefault();
    }
}
