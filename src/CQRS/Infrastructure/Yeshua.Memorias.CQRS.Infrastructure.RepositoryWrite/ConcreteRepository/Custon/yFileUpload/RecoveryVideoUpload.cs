namespace Input.Repository.yFileUpload;

public partial class yFileUploadWriteRepository
{
    public Repositorio.Outputs.yFileUploadDTO? LockRecoveryVideoUpload(string token, int tenantId, int userId, DateTime minimumCreatedAt)
    {
        const string sql = """
            SELECT u.* FROM yFileUpload u WITH(UPDLOCK,HOLDLOCK)
              JOIN PublicacaoAlbum p ON CONVERT(varchar(20),p.Id)=u.EntityId
             WHERE u.OperationalEntityId=@Token AND u.TenantID=@TenantId AND u.UserId=@UserId
               AND u.Deleted=0 AND u.Status IN(0,1) AND u.Type='memorias.recovery-video' AND u.EntityType='PublicacaoAlbum'
               AND u.CreatedAt>=@MinimumCreatedAt AND p.TenantID=@TenantId AND p.UserId=@UserId AND p.Deleted=0;
            """;
        return _UnitOfWork.Query<Repositorio.Outputs.yFileUploadDTO>(sql, new { Token = token, TenantId = tenantId, UserId = userId, MinimumCreatedAt = minimumCreatedAt }).FirstOrDefault();
    }

    public void SaveRecoveryVideoProgress(int uploadId, string storageKey, long size, bool completed)
    {
        const string sql = """
            UPDATE yFileUpload SET FilePath=@Key, FileSize=@Size, Status=@Status,
              CompletedAt=CASE WHEN @Status=1 THEN SYSUTCDATETIME() ELSE NULL END, Changed=SYSUTCDATETIME()
             WHERE Id=@Id AND Status=0 AND Type='memorias.recovery-video';
            """;
        _UnitOfWork.Execute(sql, new { Id = uploadId, Key = storageKey, Size = size, Status = completed ? 1 : 0 });
    }
}
