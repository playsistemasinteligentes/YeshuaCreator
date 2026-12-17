// <yeshua>
// artifact: DSL_SEEDED_CUSTOM_OWNED_BY_DEV
// createdBy: DSL
// ownership: IA_DEV
// editable: true
// regeneration: NEVER_OVERWRITE
// sourceOfTruth: THIS_FILE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationRepositoryInterfacesWriteMigration
// </yeshua>

namespace IRepository.Write;

public partial interface IyFileUploadWriteRepository
{
    Repositorio.Outputs.yFileUploadDTO? LockRecoveryVideoUpload(string token, int tenantId, int userId, DateTime minimumCreatedAt);
    void SaveRecoveryVideoProgress(int uploadId, string storageKey, long size, bool completed);
    bool TryCompletePhotoUpload(
        int uploadId, int albumId, int tenantId, int userId,
        string storageKey, long fileSize, DateTime completedAt, DateTime minimumCreatedAt);
}
