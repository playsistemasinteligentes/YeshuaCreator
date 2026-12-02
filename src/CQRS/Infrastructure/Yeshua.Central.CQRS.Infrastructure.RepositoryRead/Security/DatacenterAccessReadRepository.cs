using Dominio.Security.Central;
using RepositoryInterfaces.Patterns.UnitOfWork;
using RepositoryInterfaces.Security.Central;

namespace Central.Repository.Security;

public sealed class DatacenterAccessReadRepository(IUnitOfWork work) : IDatacenterAccessReadRepository
{
    // Global authority deliberately has no tenant predicate. Only the identity
    // resolved by the Central login may select a subject; never an MCP argument.
    public IReadOnlyList<string> ReadPermissions(int centralUserId) => centralUserId <= 0 ? [] :
        work.Query<string>("""
            SELECT Permission FROM yDatacenterAccess
            WHERE CentralUserId=@UserId AND Permission=@Permission AND Enabled=1 AND Deleted=0;
            """, new { UserId = centralUserId, Permission = DatacenterPermissions.Administer }).ToArray();
}
