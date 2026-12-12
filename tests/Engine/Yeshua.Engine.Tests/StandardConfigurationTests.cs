using System.Reflection;
using Dominio;
using Dominio.Migration;
using Dominio.Schemas;
using Dominio.Schemas.CQRS;
using Migration.Dominio.Migration;
using Migration.Dominio;
using Migration.Dominio.Schemas.CQRS;

namespace TestMigration;

[TestClass]
public sealed class StandardConfigurationTests
{
    private static Entity Configuration()
    {
        var entity=new Entity("Setting") { create=true };
        entity.SharedConfiguration().AddColumn("Id","ID").Int().Incremento().Key()
            .AddColumn("Nome","Nome").Varchar(150)
            .AddColumn("TenantID","Tenant").Int().DefaultValue("#_executionContext.TenantID").NeedBeWhere()
            .AddColumn("Deleted","Deleted").Boolean().DefaultValue("0").NeedBeWhere();
        return entity;
    }
    private static string Generate(SourceCodeBase generator) => (string)typeof(SourceCodeBase)
        .GetMethod("GenerateCode",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(generator,null)!.ToString()!;

    [TestMethod]
    public void List_exists_and_first_use_the_same_tenant_scope_and_deleted_filter()
    {
        var code=Generate(new SourceCodeInfraestructureQueryReadMigration(Configuration(),false));
        StringAssert.Contains(code,"OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0)");
        StringAssert.Contains(code,"[Deleted] = @Deleted");
        StringAssert.Contains(code,"ExistsByIdQuery"); StringAssert.Contains(code,"FirstByIdQuery");
        Assert.IsFalse(code.Contains("IS NULL",StringComparison.Ordinal));
        var normal=new Entity("Ordinary"); normal.AddColumn("Id","ID").Int().Key()
            .AddColumn("TenantID","Tenant").Int().DefaultValue("#_executionContext.TenantID").NeedBeWhere();
        var plain=Generate(new SourceCodeInfraestructureQueryReadMigration(normal,false));
        StringAssert.Contains(plain,"[TenantID] = @TenantID"); Assert.IsFalse(plain.Contains("SystemRole",StringComparison.Ordinal));
    }

    [TestMethod]
    public void Every_write_is_owner_scoped_and_cannot_set_a_seed_key_or_move_a_record()
    {
        var code=Generate(new SourceCodeInfraestructureQueryWriteMigration(Configuration(),false,"Fixture"));
        StringAssert.Contains(code,"WHERE [Id] = @Id AND TenantID = @__OwnerTenant");
        StringAssert.Contains(code,"NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard')");
        StringAssert.Contains(code,"AND @TenantID=@__OwnerTenant");
        StringAssert.Contains(code,"StandardKey = (string)null");
        Assert.IsFalse(code.Contains("UpdateStandardKey",StringComparison.Ordinal));
        StringAssert.Contains(code,"OUTPUT INSERTED.[Id]");
    }

    [TestMethod]
    public void Foreign_key_search_includes_standards_but_writing_rejects_a_third_tenant()
    {
        var config=Configuration();
        var owner=new Entity("Owner"); owner.AddColumn("Id","ID").Int().Incremento().Key()
            .AddColumn("SettingId","Setting").Int().FK("Setting","Id")
            .AddColumn("TenantID","Tenant").Int().DefaultValue("#_executionContext.TenantID").NeedBeWhere();
        owner.AddColumns.Single(c=>c.Name=="SettingId").EntityFK=config;
        var read=Generate(new SourceCodeInfraestructureQueryReadMigration(owner,false));
        StringAssert.Contains(read,"configuration.standard");
        var write=Generate(new SourceCodeInfraestructureQueryWriteMigration(owner,false,"Fixture"));
        StringAssert.Contains(write,"IF @SettingId IS NOT NULL AND NOT EXISTS(SELECT 1 FROM [Setting] r");
        StringAssert.Contains(write,"r.TenantID = @__OwnerTenant OR r.TenantID = (SELECT Id FROM yTenant");
        Assert.IsTrue(write.IndexOf("this.Query = \"IF @SettingId",StringComparison.Ordinal)<write.IndexOf("this.Parameters = new",StringComparison.Ordinal));
    }

    [TestMethod]
    public void Seed_is_parameterized_and_updates_only_the_pinned_standard_tenant_and_key()
    {
        var migration=new Fixture();migration.Up();
        var record=migration.StandardRecords.Single();
        var query=SqlServerSchema.BuildStandardRecord(record,581);
        StringAssert.Contains(query.Query,"WHERE TenantID=@StandardTenant AND StandardKey=@StandardKey");
        StringAssert.Contains(query.Query,"WITH(UPDLOCK,SERIALIZABLE)");
        Assert.IsFalse(query.Query.Contains("O'Brien",StringComparison.Ordinal));
        Assert.AreEqual(581,((IReadOnlyDictionary<string,object?>)query.Parameters)["StandardTenant"]);
        Assert.IsFalse(query.Query.Contains("IDENTITY_INSERT",StringComparison.Ordinal));
        Assert.IsFalse(query.Query.Contains("INSERT [Setting]([Id]",StringComparison.Ordinal));
        MigrationBuilder.ValidateStandardConfiguration([migration]);
    }

    [TestMethod]
    public void Backend_marker_never_enters_the_crud_command_or_receiver()
    {
        var entity=Configuration();
        var command=Generate(new SourceCodeAplicationCommandReceiversMigration(entity,CommandType.Insert,"Command.Receivers.Write",""));
        Assert.IsFalse(command.Contains("c.StandardKey",StringComparison.Ordinal));
        Assert.IsFalse(command.Contains("setting.StandardKey",StringComparison.Ordinal));
    }

    [TestMethod]
    public void Standard_role_is_explicit_backend_metadata_and_has_no_customer_user()
    {
        var migration=new S000011();migration.SetID(nameof(S000011));migration.Up();
        var column=migration.Entitys.Single().AddColumns.Single();
        Assert.AreEqual("SystemRole",column.Name);Assert.IsTrue(column.IsBackEndField);Assert.IsTrue(column.IsImmutable);
        var schema=new SqlServerSchema(null!,"Central");
        var queries=schema.ApplyMigration(migration);
        Assert.IsTrue(queries.Any(q=>q.Query.Contains("NEXT VALUE FOR yTenantIdGlobalSequence",StringComparison.Ordinal)));
        Assert.IsTrue(queries.Any(q=>q.Query.Contains("NULL,0,SYSUTCDATETIME(),@Role",StringComparison.Ordinal)));
        Assert.IsFalse(new SqlServerSchema(null!,"Other").ApplyMigration(migration).Any(q=>q.Query.Contains("NEXT VALUE FOR",StringComparison.Ordinal)));
    }

    private sealed class Fixture:MigrationBase
    {
        public override void Up()
        {
            AddEntity(Configuration());
            StandardRecord("Setting","base",new{Nome="O'Brien"});
        }
    }
}
