using Aplication.Interfaces.Services;
using Command.Receivers.UseCase;
using Command.UseCase;
using Dominio.Security.Central;
using IRepository.Read;
using Moq;
using Repositorio.Outputs;
using RepositoryInterfaces.Security.Central;

namespace Yeshua.Central.BusinessMcp.Tests;

public sealed class DatacenterAccessTests
{
    [Fact]
    public async Task InspectNeverReassignsOrReactivatesAuthority()
    {
        var users = new Mock<IyUserReadRepository>();
        users.Setup(r => r.FirstByEmail("owner@example.test", true)).Returns(new yUserDTO { id = 17, tenantid = 7, email = "owner@example.test" });
        var read = new Mock<IDatacenterAccessReadRepository>();
        read.Setup(r => r.ReadPermissions(17)).Returns(Array.Empty<string>());
        var write = new Mock<IDatacenterAccessWriteRepository>(MockBehavior.Strict);
        var receiver = Receiver(users, read, write);
        var result = await receiver.ExecuteAsync(new ConfigurarAcessoDatacenterInputCommand
            { Email = "owner@example.test", Operacao = "inspect" });
        Assert.Equal(200, result.StatusCode);
        Assert.False(result.Data.Changed);
        Assert.False(result.Data.Enabled);
        Assert.Equal(17, result.Data.CentralUserId);
        write.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("grant", true)]
    [InlineData("revoke", false)]
    public async Task GlobalAssignmentResolvesTheRealCentralIdentityAndUsesTheInternalRepository(
        string action, bool enabled)
    {
        var users = new Mock<IyUserReadRepository>();
        users.Setup(r => r.FirstByEmail("owner@example.test", true)).Returns(new yUserDTO { id = 17, tenantid = 7, email = "owner@example.test" });
        var read = new Mock<IDatacenterAccessReadRepository>();
        read.Setup(r => r.ReadPermissions(17)).Returns(enabled ? new[] { DatacenterPermissions.Administer } : []);
        var write = new Mock<IDatacenterAccessWriteRepository>();
        write.Setup(r => r.Configure(17, "owner@example.test", enabled)).Returns(true);
        var result = await Receiver(users, read, write).ExecuteAsync(new ConfigurarAcessoDatacenterInputCommand
            { Email = "owner@example.test", Operacao = action });
        Assert.Equal(200, result.StatusCode); Assert.Equal(enabled, result.Data.Enabled);
        write.Verify(r => r.Configure(17, "owner@example.test", enabled), Times.Once);
    }

    private static ConfigurarAcessoDatacenterHandler Receiver(Mock<IyUserReadRepository> users,
        Mock<IDatacenterAccessReadRepository> read, Mock<IDatacenterAccessWriteRepository> write) =>
        new(new Mock<Dominio.Interfaces.ILogger>().Object, new Mock<IExecutionContext>().Object, users.Object, read.Object, write.Object);
}
