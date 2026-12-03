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
    public void ApiCommandsAreIncludedByDefaultAndOnlyExplicitExclusionsAreHidden()
    {
        var fixture = new Fixture(); fixture.Up();
        var text = BusinessCatalogManifest.Create(fixture, "Sample", "/yapi");
        using var document = JsonDocument.Parse(text);
        Assert.IsTrue(document.RootElement.GetProperty("includeApiOperationsByDefault").GetBoolean());
        var operations = document.RootElement.GetProperty("operations").EnumerateArray().ToArray();
        Assert.AreEqual(3, operations.Length);
        Assert.IsFalse(operations.Single(o => o.GetProperty("operationId").GetString()!.EndsWith(".Unmarked")).GetProperty("excludedFromAgents").GetBoolean());
        Assert.IsTrue(operations.Single(o => o.GetProperty("operationId").GetString()!.EndsWith(".Hidden")).GetProperty("excludedFromAgents").GetBoolean());
        var filter = BusinessCatalogManifest.CreateSwaggerFilter(fixture, "Sample", "/yapi");
        StringAssert.Contains(filter, "x-yeshua-agent-excluded");
        StringAssert.Contains(filter, "Sample.Commands.Actions.Read");
        Assert.IsFalse(filter.Contains("lost its endpoint authorization"));
        Assert.IsFalse(text.Contains("inputSchema"));
        Assert.AreEqual(text, BusinessCatalogManifest.Create(fixture, "Sample", "/yapi"));
    }

    [TestMethod]
    public void InternalCommandsNeverBecomeEndpointsButAnonymousAndUndescribedApisRemainDiscoverable()
    {
        var fixture = new Fixture(); fixture.Up();
        var first = fixture.UseCaseGroup[0].UseCaseSubGroup[0].UseCaseCommand[0];
        first.Authorization = Authorization.Free; first.Description = "";
        using var publicApi = JsonDocument.Parse(BusinessCatalogManifest.Create(fixture, "Sample", "/yapi"));
        Assert.AreEqual(3, publicApi.RootElement.GetProperty("operations").GetArrayLength());
        fixture.UseCaseGroup[0].AddCommand("InternalOnly", new { }, new { }).Internal();
        var text = BusinessCatalogManifest.Create(fixture, "Sample", "/yapi");
        Assert.IsFalse(text.Contains("InternalOnly"));
    }

    [TestMethod]
    public void EntityExclusionMarksCrudAndMetadataWithoutRemovingTheirHttpEndpoints()
    {
        var fixture = new Fixture(); fixture.Up();
        fixture.AddEntity("PrivateSample").ExcludeFromAgents();
        var filter = BusinessCatalogManifest.CreateSwaggerFilter(fixture, "Sample", "/yapi");
        StringAssert.Contains(filter, "/yapi/PrivateSample/");
        StringAssert.Contains(filter, "/yapi/getMetaDataPrivateSample");
    }

    private sealed class Fixture : MigrationBase
    {
        public override void Up()
        {
            var group = AddUsecaseGroup("Commands").AddUseCaseSubGrup("Actions");
            group.AddCommand("Read", new { }, new { })
                .Description("Reads the current user's records.").AddScope("sample.read").ExposeToAgents();
            group.AddCommand("Unmarked", new { }, new { });
            group.AddCommand("Hidden", new { }, new { }).ExcludeFromAgents();
        }
    }
}
