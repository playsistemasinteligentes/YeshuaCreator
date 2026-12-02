using Dominio.Security.Central;
using RepositoryInterfaces.Patterns.UnitOfWork;
using RepositoryInterfaces.Security.Central;

namespace Central.Repository.Security;

public sealed class DatacenterAccessWriteRepository(IUnitOfWork work) : IDatacenterAccessWriteRepository
{
    public bool Configure(int centralUserId, string email, bool enabled)
    {
        if (centralUserId <= 0 || string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Usuario da Central obrigatorio.");
        return work.ExecuteScalar<int>("""
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;
            IF EXISTS (SELECT 1 FROM yDatacenterAccess WITH (UPDLOCK,HOLDLOCK) WHERE Id=@Id)
                UPDATE yDatacenterAccess SET Enabled=@Enabled, Deleted=0,
                    Changed=SYSUTCDATETIME(), ChangedBy=@ChangedBy,
                    GrantedAtUtc=CASE WHEN @Enabled=1 THEN SYSUTCDATETIME() ELSE GrantedAtUtc END,
                    RevokedAtUtc=CASE WHEN @Enabled=1 THEN NULL ELSE SYSUTCDATETIME() END
                WHERE Id=@Id;
            ELSE
                INSERT yDatacenterAccess
                    (Id,CentralUserId,Permission,SubjectEmail,Enabled,GrantedAtUtc,RevokedAtUtc,ChangedBy,
                     Deleted,Changed,UserId,OperationalEntityId)
                VALUES (@Id,@UserId,@Permission,@Email,@Enabled,SYSUTCDATETIME(),
                    CASE WHEN @Enabled=1 THEN NULL ELSE SYSUTCDATETIME() END,@ChangedBy,
                    0,SYSUTCDATETIME(),@UserId,@OperationalEntityId);
            COMMIT;
            SELECT 1;
            """, new
        {
            Id = DatacenterPermissions.Administer + ":" + centralUserId,
            UserId = centralUserId, Permission = DatacenterPermissions.Administer,
            Email = email.Trim().ToLowerInvariant(), Enabled = enabled,
            ChangedBy = "host-command",
            OperationalEntityId = Guid.NewGuid().ToString("N")
        }) == 1;
    }
}
