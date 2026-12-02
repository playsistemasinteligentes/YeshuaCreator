using Dominio.Migration;
using Migration.Dominio.Schemas.CQRS;

namespace Yeshua.Studio.Central.Migrations;

[Migration(000005)]
public sealed class M000005 : MigrationBase
{
    public override void Up()
    {
        // Infrastructure authority is global, not a tenant profile or app grant.
        // The internal owner prevents generation of CRUD, menu or public metadata.
        AddEntity("yDatacenterAccess").Global()
            .InternalToUseCase("Central", "Datacenter", "ConfigurarAcessoDatacenter")
            .AddColumn("Id", "Concessao").Varchar(100).Key()
            .AddColumn("CentralUserId", "Usuario da Central").Int().NotNull()
            .AddColumn("Permission", "Permissao global").Varchar(100).NotNull()
            .AddColumn("SubjectEmail", "Email na concessao inicial").Varchar(254).NotNull()
            .AddColumn("Enabled", "Habilitado").Boolean().NotNull()
            .AddColumn("GrantedAtUtc", "Concedido em UTC").DateTime().NotNull()
            .AddColumn("RevokedAtUtc", "Revogado em UTC").DateTime()
            .AddColumn("ChangedBy", "Origem da alteracao").Varchar(100).NotNull();

        AddUsecaseGroup("Central").AddUseCaseSubGrup("Datacenter")
            .AddCommand("ConfigurarAcessoDatacenter", new DatacenterAccessInput(), new DatacenterAccessOutput())
            .Internal();
    }
}

public sealed class DatacenterAccessInput
{
    public string Email { get; set; } = "";
    public string Operacao { get; set; } = "";
}

public sealed class DatacenterAccessOutput
{
    public int CentralUserId { get; set; }
    public bool Enabled { get; set; }
    public bool Changed { get; set; }
}
