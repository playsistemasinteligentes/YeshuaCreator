using Dominio.Migration;

namespace Migration.Dominio.Migration;

[Migration(000011)]
public sealed class S000011 : MigrationBase
{
    public override void Up()
    {
        var tenant = AlterEntity("yTenant").AddColumn("SystemRole", "Papel interno do tenant")
            .Varchar(50).DefaultValue("#null").Immutable().EditFront(false).VisivelFront(false);
        tenant.AddColumns.Last().IsBackEndField = true;
        DataMigration("CREATE UNIQUE INDEX UX_yTenant_SystemRole ON yTenant(SystemRole) WHERE SystemRole IS NOT NULL;");
    }
}
