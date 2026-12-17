namespace Input.Repository.PublicacaoAlbum;

public partial class PublicacaoAlbumWriteRepository
{
    public bool CaptureRecoveryMap(int publicationId, string map)
    {
        const string sql = """
            UPDATE PublicacaoAlbum SET MapaRecuperacao=@Map WHERE Id=@Id AND Deleted=0 AND MapaRecuperacao IS NULL;
            SELECT CASE WHEN EXISTS(SELECT 1 FROM PublicacaoAlbum WHERE Id=@Id AND MapaRecuperacao COLLATE Latin1_General_100_BIN2=@Map COLLATE Latin1_General_100_BIN2) THEN 1 ELSE 0 END;
            """;
        return _UnitOfWork.ExecuteScalar<int>(sql, new { Id = publicationId, Map = map }) == 1;
    }

    public void SavePhotoAvailability(int albumId, int tenantId, int userId, int missing, DateTime now)
    {
        const string sql = """
            UPDATE Album SET FotosAusentes=@Missing, FotosVerificadasEmUtc=@Now
             WHERE Id=@AlbumId AND TenantID=@TenantId AND UserId=@UserId AND Deleted=0;
            """;
        _UnitOfWork.Execute(sql, new { AlbumId = albumId, TenantId = tenantId, UserId = userId, Missing = missing, Now = now });
    }

    public bool LockPhotoRecovery(int albumId, int tenantId, int userId, string scope, DateTime now)
    {
        const string sql = """
            DECLARE @Album int;
            SELECT @Album=Id FROM Album WITH(UPDLOCK,HOLDLOCK)
             WHERE Id=@AlbumId AND TenantID=@TenantId AND UserId=@UserId AND Deleted=0 AND Status<>3;
            SELECT CASE WHEN @Album IS NOT NULL AND NOT EXISTS (
              SELECT 1 FROM ySaga s JOIN PublicacaoAlbum p ON s.EntityId=CONVERT(varchar(20),p.Id)
               WHERE p.AlbumId=@AlbumId AND p.TenantID=@TenantId AND p.UserId=@UserId
                 AND s.Type='RecuperarFotosAlbumSaga' AND s.EntityType='PublicacaoAlbumEntity'
                 AND s.TenantID=@TenantId AND s.UserId=@UserId AND s.ProcessingScope=@Scope AND s.Deleted=0
                 AND s.Status IN(0,1)) AND NOT EXISTS (
              SELECT 1 FROM PublicacaoAlbum p JOIN ySaga s ON s.EntityId=CONVERT(varchar(20),p.Id)
               WHERE p.AlbumId=@AlbumId AND p.TenantID=@TenantId AND p.UserId=@UserId AND p.Deleted=0
                 AND p.Status IN(10,20,30) AND s.Type='PublicarAlbumYouTubeSaga' AND s.EntityType='PublicacaoAlbumEntity'
                 AND s.TenantID=@TenantId AND s.UserId=@UserId AND s.Deleted=0 AND s.Status IN(0,1)
            ) THEN 1 ELSE 0 END;
            """;
        return _UnitOfWork.ExecuteScalar<int>(sql, new { AlbumId = albumId, TenantId = tenantId, UserId = userId, Scope = scope }) == 1;
    }

    public bool ApplyRecoveredPhoto(int albumId, int publicationId, int photoId, int uploadId, int tenantId, int userId,
        string previousKey, string recoveredKey, long size, string hash)
    {
        const string sql = """
            IF NOT EXISTS(SELECT 1 FROM AlbumFoto af WITH(UPDLOCK,HOLDLOCK) JOIN Foto f WITH(UPDLOCK,HOLDLOCK) ON f.Id=af.FotoId
              WHERE af.AlbumId=@AlbumId AND af.FotoId=@PhotoId AND af.TenantID=@TenantId AND af.UserId=@UserId AND af.Deleted=0
                AND f.TenantID=@TenantId AND f.UserId=@UserId AND f.Deleted=0 AND f.StorageKey=@PreviousKey)
              BEGIN SELECT 0; RETURN; END;
            UPDATE yFileUpload SET FilePath=@RecoveredKey, FileSize=@Size, Changed=SYSUTCDATETIME()
             WHERE Id=@UploadId AND TenantID=@TenantId AND UserId=@UserId AND Deleted=0 AND Status=1
               AND Type='memorias.photo' AND EntityType='Album' AND EntityId=CONVERT(varchar(20),@AlbumId) AND FilePath=@PreviousKey;
            IF @@ROWCOUNT<>1 BEGIN SELECT 0; RETURN; END;
            UPDATE Foto SET StorageKey=@RecoveredKey, ContentType='image/jpeg', HashArquivo=@Hash,
                   Largura=NULL, Altura=NULL, PublicacaoRecuperacaoId=@PublicationId, Changed=SYSUTCDATETIME()
             WHERE Id=@PhotoId AND TenantID=@TenantId AND UserId=@UserId AND Deleted=0 AND StorageKey=@PreviousKey;
            SELECT @@ROWCOUNT;
            """;
        return _UnitOfWork.ExecuteScalar<int>(sql, new { AlbumId = albumId, PublicationId = publicationId, PhotoId = photoId, UploadId = uploadId,
            TenantId = tenantId, UserId = userId, PreviousKey = previousKey, RecoveredKey = recoveredKey, Size = size, Hash = hash }) == 1;
    }
}
