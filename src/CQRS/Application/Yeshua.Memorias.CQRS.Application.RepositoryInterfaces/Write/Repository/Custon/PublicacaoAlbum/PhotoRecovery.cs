namespace IRepository.Write;

public partial interface IPublicacaoAlbumWriteRepository
{
    bool CaptureRecoveryMap(int publicationId, string map);
    void SavePhotoAvailability(int albumId, int tenantId, int userId, int missing, DateTime now);
    bool LockPhotoRecovery(int albumId, int tenantId, int userId, string scope, DateTime now);
    bool ApplyRecoveredPhoto(int albumId, int publicationId, int photoId, int uploadId, int tenantId, int userId,
        string previousKey, string recoveredKey, long size, string hash);
}
