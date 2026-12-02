namespace RepositoryInterfaces.Security.Central;

public interface IDatacenterAccessReadRepository
{
    IReadOnlyList<string> ReadPermissions(int centralUserId);
}

public interface IDatacenterAccessWriteRepository
{
    // Only an explicit administrative host command may grant or revoke authority.
    bool Configure(int centralUserId, string email, bool enabled);
}
