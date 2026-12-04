using Dominio;
using Dominio.Schemas.CQRS;
using Migration.Dominio.Schemas.CQRS;

namespace TestMigration;

[TestClass]
public sealed class CrudDeleteConfirmationGenerationTests
{
    [TestMethod]
    public void DeleteGeneratesAConfirmationAndPreservesCustomCodeAndOtherCrudResponses()
    {
        var directory = Path.Combine(Path.GetTempPath(), "Yeshua.Engine.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var entity = new Entity("Sample");
            entity.AddColumn("Id", "ID").Int().Key().AddColumn("Nome", "Nome").Varchar(100);
            foreach (var action in new[] { CommandType.Delete, CommandType.Insert, CommandType.Update })
            {
                var path = Path.Combine(directory, action + ".cs");
                var custom = path + ".custom";
                File.WriteAllText(custom, "custom-owned");
                new SourceCodeAplicationCommandReceiversMigration(entity, action, "Command.Receivers.Write", "")
                    .WriteCode(entity, path, custom);
                var code = File.ReadAllText(path);
                StringAssert.Contains(code, $"_repository.{action}(sample);");
                StringAssert.Contains(code, action == CommandType.Delete
                    ? "return Task.FromResult(Success(\"OK\"));"
                    : "return Task.FromResult(Success(\"OK\", sample));");
                Assert.IsFalse(code.Contains("ReadRepository", StringComparison.Ordinal));
                Assert.AreEqual("custom-owned", File.ReadAllText(custom));
            }
        }
        finally { Directory.Delete(directory, true); }
    }
}
