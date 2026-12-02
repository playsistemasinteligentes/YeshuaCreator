using System.Text.Json;
using Dominio.Migration;
using Dominio.Schemas.CQRS;
using Migration.Dominio.Schemas.CQRS;

namespace TestMigration;

[TestClass]
public class BusinessCatalogGenerationTests
{
    [TestMethod]
    public void InvalidExportArgumentsCannotFallThroughToTheNormalStudioDatabasePath()
    {
        Assert.ThrowsException<ArgumentException>(() => BusinessCatalogManifest.TryExport(["--export-business-catalog"], "Sample"));
        Assert.IsFalse(BusinessCatalogManifest.TryExport(["--codegen-only"], "Sample"));
    }

    [TestMethod]
    public void RepeatedProjectionDoesNotInvalidateUnchangedBuildInputs()
    {
        var directory = Path.Combine(Path.GetTempPath(), "yeshua-catalog-" + Guid.NewGuid().ToString("N"));
        try
        {
            var fixture = new Fixture(); fixture.Up();
            var manifest = Path.Combine(directory, "BusinessCatalog.json");
            BusinessCatalogManifest.Write(fixture, "Sample", manifest);
            var filter = Path.Combine(directory, "BusinessCatalogSwaggerFilter.cs");
            var stamp = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            File.SetLastWriteTimeUtc(manifest, stamp);
            File.SetLastWriteTimeUtc(filter, stamp);
            BusinessCatalogManifest.Write(fixture, "Sample", manifest);
            Assert.AreEqual(stamp, File.GetLastWriteTimeUtc(manifest));
            Assert.AreEqual(stamp, File.GetLastWriteTimeUtc(filter));
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }

    [TestMethod]
    public void ProjectionUsesOnlyExplicitDslExposureAndContainsNoDuplicateSchemas()
    {
        var fixture = new Fixture(); fixture.Up();
        var text = BusinessCatalogManifest.Create(fixture, "Sample", "/yapi");
        using var document = JsonDocument.Parse(text);
        var operations = document.RootElement.GetProperty("operations");
        Assert.AreEqual(1, operations.GetArrayLength());
        var operation = operations[0];
        Assert.AreEqual("Sample.Commands.Actions.Read", operation.GetProperty("operationId").GetString());
        Assert.AreEqual("/yapi/Commands/ActionsReadUseCase", operation.GetProperty("path").GetString());
        Assert.AreEqual("sample.read", operation.GetProperty("grant").GetString());
        Assert.AreEqual("application:Sample", operation.GetProperty("scope").GetString());
        Assert.IsFalse(text.Contains("inputSchema"));
        Assert.IsFalse(text.Contains("Hidden"));
        Assert.AreEqual(text, BusinessCatalogManifest.Create(fixture, "Sample", "/yapi"));
    }

    [TestMethod]
    public void ExposureDoesNotTurnInternalOrAnonymousCommandsIntoPublicBusinessOperations()
    {
        foreach (var mode in new[] { "internal", "anonymous", "description" })
        {
            var fixture = new Fixture(mode); fixture.Up();
            var command = fixture.UseCaseGroup[0].UseCaseSubGroup[0].UseCaseCommand[0];
            if (mode == "anonymous") command.Authorization = Authorization.Free;
            if (mode == "description") command.Description = "";
            Assert.ThrowsException<InvalidOperationException>(() => BusinessCatalogManifest.Create(fixture, "Sample", "/yapi"));
        }
    }

    private sealed class Fixture(string mode = "") : MigrationBase
    {
        public override void Up()
        {
            var group = AddUsecaseGroup("Commands").AddUseCaseSubGrup("Actions");
            group.AddCommand("Read", new { }, new { })
                .Description("Reads the current user's records.").AddScope("sample.read").ExposeToAgents();
            if (mode == "internal") group.Internal();
            group.AddCommand("Hidden", new { }, new { });
        }
    }
}
