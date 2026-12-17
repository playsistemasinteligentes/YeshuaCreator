using System.Reflection;
using Dominio;
using Dominio.Schemas.CQRS;
using Migration.Dominio;

namespace TestMigration;

[TestClass]
public sealed class ReadOnDemandTests
{
    [TestMethod]
    public void DeferredInternalColumnIsNotFetchedByNormalReadQueries()
    {
        var entity=new Entity("Publication");entity.AddColumn("Id","ID").Int().Key()
            .AddColumn("Snapshot","Internal snapshot").VarcharMax(false).DefaultValue("#null").Immutable();
        entity.AddColumns.Last().IsBackEndField=true;
        entity.AddColumns.Last().ReadOnDemand=true;
        var generator=new SourceCodeInfraestructureQueryReadMigration(entity,false);
        var code=typeof(SourceCodeBase).GetMethod("GenerateCode",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(generator,null)!.ToString()!;
        StringAssert.Contains(code,"SELECT [Id]");
        Assert.IsFalse(code.Contains("[Snapshot]",StringComparison.Ordinal));
        Assert.IsFalse(code.Contains("FirstBySnapshot",StringComparison.Ordinal));
    }
}
