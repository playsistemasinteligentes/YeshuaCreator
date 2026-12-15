global using Microsoft.AspNetCore.Builder;
global using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Dominio;
using Dominio.Migration;
using Dominio.Schemas.CQRS;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TestMigration
{
    [TestClass]
    public class DocumentacaoTests
    {
        [TestMethod]
        public void InheritedAndManualOperationsUseTheSameNamedDocumentaryModelOnlyDuringExport()
        {
            var normal = new Fixture(); normal.Up();
            normal.Operacao("HTTP.POST./manual").Documentacao(Unsafe);
            Assert.AreEqual(0, unsafeExecutions);
            using var scope = DocumentacaoExportacao.Iniciar();
            var fixture = new Fixture(); fixture.Up();
            fixture.Operacao("Sample.Commands.Actions.Preview").Documentacao(DescribeManual);
            fixture.Operacao("HTTP.POST./manual").Documentacao(DescribeManual);
            var metadata = Metadata(fixture);
            Assert.AreEqual("Manual and inherited flow", metadata["operations"]!["Sample.Commands.Actions.Preview"]!["documentation"]!["description"]!.GetValue<string>());
            Assert.AreEqual("Manual and inherited flow", metadata["operations"]!["Sample.HTTP.POST./manual"]!["documentation"]!["description"]!.GetValue<string>());
            StringAssert.Contains(BusinessCatalogManifest.Create(fixture, "Sample", "/yapi"), "Manual and inherited flow");
        }

        [TestMethod]
        public void AlteredColumnDocumentationTargetsTheColumnWithoutChangingItsStorageDeclaration()
        {
            using var scope = DocumentacaoExportacao.Iniciar();
            var fixture = new Fixture(); fixture.Up();
            var alter = fixture.AlterEntity("SampleRecord").AlterColumn("Note", "Note").Varchar(150);
            alter.Campo("Note").Documentacao(DescribeManual);
            Assert.AreEqual(150f, alter.AlterColumns.Single().Length);
            Assert.AreEqual(1, alter.AddColumns.Count(c => c.Name == "State"));
        }

        [TestMethod]
        public void NormalStudioPathDoesNotEvaluateOrValidateDocumentaryMethods()
        {
            var fixture = new UnsafeFixture(); fixture.Up();
            _ = BusinessCatalogManifest.CreateApiMetadata(fixture, "Sample", "/yapi");
            Assert.AreEqual(0, unsafeExecutions);
        }

        [TestMethod]
        public void InactiveParameterDocumentationDoesNotAllocateAWrapperForEachField()
        {
            var group = new Fixture(); group.Up(); var commands = group.UseCaseGroup[0];
            commands.ParametroEntrada("DataInicio").Documentacao(Date);
            var callback = (Action<Documentacao>)Date;
            for (var i = 0; i < 100; i++) commands.ParametroEntrada("DataInicio").Documentacao(callback);
            var before = GC.GetAllocatedBytesForCurrentThread();
            for (var i = 0; i < 10000; i++) commands.ParametroEntrada("DataInicio").Documentacao(callback);
            Assert.IsTrue(GC.GetAllocatedBytesForCurrentThread() - before < 1024, "The normal Studio path must not allocate one documentary wrapper per declaration.");
        }

        [TestMethod]
        public void ExportRejectsNondeterministicMethodBeforeItCanRun()
        {
            using var scope = DocumentacaoExportacao.Iniciar();
            var fixture = new UnsafeFixture(); fixture.Up();
            Assert.ThrowsException<InvalidOperationException>(() => BusinessCatalogManifest.CreateApiMetadata(fixture, "Sample", "/yapi"));
            Assert.AreEqual(0, unsafeExecutions);
        }

        [TestMethod]
        public void MulticastCannotHideANondeterministicMethodBehindAValidLastMethod()
        {
            using var scope = DocumentacaoExportacao.Iniciar();
            var fixture = new Fixture(); fixture.Up();
            Action<Documentacao> combined = Unsafe; combined += Describe;
            fixture.UseCaseGroup[0].AddCommand("Multicast", new { }, new { }).Documentacao(combined);
            Assert.ThrowsException<InvalidOperationException>(() => Metadata(fixture));
            Assert.AreEqual(0, unsafeExecutions);
        }

        [TestMethod]
        public void OnlyNamedStaticMethodsAreAcceptedAndTheScopeCannotLeakIntoTheNormalPath()
        {
            using (DocumentacaoExportacao.Iniciar())
            {
                var fixture = new Fixture(); fixture.Up();
                var group = fixture.UseCaseGroup[0];
                group.AddCommand("Lambda", new { }, new { }).Documentacao(static d => d.Descricao("not allowed"));
                Assert.ThrowsException<InvalidOperationException>(() => BusinessCatalogManifest.CreateApiMetadata(fixture, "Sample", "/yapi"));
            }
            var normal = new UnsafeFixture(); normal.Up();
            _ = BusinessCatalogManifest.CreateApiMetadata(normal, "Sample", "/yapi");
            Assert.AreEqual(0, unsafeExecutions);
        }

        [TestMethod]
        public void ProjectionIsRepeatableAndKeepsFieldAndEntityDocumentationSeparate()
        {
            using var scope = DocumentacaoExportacao.Iniciar();
            var fixture = new Fixture(); fixture.Up();
            var first = Metadata(fixture);
            Assert.AreEqual(first.ToJsonString(), Metadata(fixture).ToJsonString());
            Assert.AreEqual("A record", first["entities"]!["SampleRecord"]!["documentation"]!["description"]!.GetValue<string>());
            Assert.AreEqual("Choice on record", first["entities"]!["SampleRecord"]!["fields"]!["State"]!["description"]!.GetValue<string>());
            Assert.AreEqual("One", first["entities"]!["SampleRecord"]!["fields"]!["State"]!["options"]![0]!["description"]!.GetValue<string>());
        }

        [TestMethod]
        public void BrokenReferencesFailAtExportInsteadOfPublishingAnInventedNextStep()
        {
            using var scope = DocumentacaoExportacao.Iniciar();
            var fixture = new Fixture(); fixture.Up();
            fixture.UseCaseGroup[0].AddCommand("Broken", new { }, new { }).Documentacao(BrokenReference);
            Assert.ThrowsException<InvalidOperationException>(() => Metadata(fixture));
        }

        [TestMethod]
        public void ReferencesCanPointToExistingFieldsWithoutRequiringDuplicateDocumentation()
        {
            using var scope = DocumentacaoExportacao.Iniciar();
            var fixture = new Fixture(); fixture.Up();
            fixture.Entitys[0].AddColumn("WithoutText", "").Int();
            fixture.UseCaseGroup[0].AddCommand("Links", new { }, new { }).Documentacao(FieldReference);
            Assert.IsNotNull(Metadata(fixture)["operations"]!["Sample.Commands.Actions.Links"]!["documentation"]);
        }

        [TestMethod]
        public void ElementIdentityAndForeignKeysComeFromTheDslAndNotFromHelperNames()
        {
            using var scope = DocumentacaoExportacao.Iniciar(Path.GetDirectoryName(ThisFile()));
            var fixture = new Fixture(); fixture.Up();
            var metadata = Metadata(fixture);
            var field = metadata["elements"]!["Sample/entity/SampleRecord/field/State"]!;
            Assert.AreEqual("field", field["element"]!["kind"]!.GetValue<string>());
            Assert.AreEqual("State", field["element"]!["name"]!.GetValue<string>());
            Assert.AreEqual("Sample/entity/SampleRecord", field["element"]!["parent"]!.GetValue<string>());
            Assert.IsTrue(field["relations"]!.AsArray().Any(r => r!["kind"]!.GetValue<string>() == "foreignKey" && r["target"]!.GetValue<string>() == "Sample/entity/Choice/field/Id"));
            Assert.AreEqual("DocumentacaoTests.cs", field["declaration"]!["file"]!.GetValue<string>());
            Assert.IsTrue(field["declaration"]!["line"]!.GetValue<int>() > 0);
            StringAssert.EndsWith(field["documentationSource"]!["symbolKey"]!.GetValue<string>(), ".DescribeChoice(Dominio.Documentacao)");
            var operation = metadata["elements"]!["Sample/operation/Sample.Commands.Actions.Preview"]!;
            Assert.AreEqual("operation", operation["element"]!["kind"]!.GetValue<string>());
            Assert.AreEqual("parameter", metadata["elements"]!["Sample/operation/Sample.Commands.Actions.Preview/input/IntervaloDias"]!["element"]!["kind"]!.GetValue<string>());
        }

        [TestMethod]
        public async Task ActualNativeExporterPreservesWireNamesNestedParametersOptionIdsAndDescriptions()
        {
            using var scope = DocumentacaoExportacao.Iniciar();
            var fixture = new Fixture(); fixture.Up();
            API.Migrations.BusinessApiContract.DocumentationManifest = Metadata(fixture).ToJsonString();
            var builder = WebApplication.CreateBuilder(); builder.Services.AddEndpointsApiExplorer();
            builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));
            await using var app = builder.Build();
            app.MapPost("/preview", ([FromBody] Preview input) => new PreviewResult()).Produces<PreviewResult>();
            app.MapGet("/record", () => new SampleRecordDTO()).Produces<SampleRecordDTO>();
            app.UseRouting(); app.UseEndpoints(_ => { });
            var path = Path.Combine(Path.GetTempPath(), "documentation-" + Guid.NewGuid().ToString("N") + ".json");
            try
            {
                API.Migrations.BusinessApiContract.Export(app, path);
                var text = await File.ReadAllTextAsync(path);
                API.Migrations.BusinessApiContract.Export(app, path);
                Assert.AreEqual(text, await File.ReadAllTextAsync(path));
                var root = JsonNode.Parse(text)!;
                var operation = root["paths"]!["/preview"]!["post"]!;
                Assert.AreEqual("Preview recurring visits", operation["description"]!.GetValue<string>());
                var input = operation["requestBody"]!["content"]!["application/json"]!["schema"]!;
                var interval = input["properties"]!["intervaloDias"]!;
                Assert.AreEqual(7, interval["enum"]![0]!.GetValue<int>());
                Assert.AreEqual("Weekly", interval["x-yeshua-options"]![0]!["description"]!.GetValue<string>());
                Assert.AreEqual("local-date-time", input["properties"]!["inicio_local"]!["format"]!.GetValue<string>());
                Assert.AreEqual("An occurrence", input["properties"]!["ocorrencias"]!["items"]!["properties"]!["ordem"]!["description"]!.GetValue<string>());
                Assert.IsTrue(root["components"]!["schemas"]!.AsObject().Any(p => p.Value?["properties"]?["state"]?["x-yeshua-options"]?[0]?["id"]?.GetValue<int>() == 1));
                Assert.IsTrue(root["components"]!["schemas"]!.AsObject().Any(p => p.Value?["properties"]?["choice"]?["enum"]?[0]?.GetValue<string>() == "First"));
                Assert.IsTrue(root["components"]!["schemas"]!.AsObject().Any(p => p.Value?["properties"]?["choice"]?["x-yeshua-options"]?[0]?["description"]?.GetValue<string>() == "First label"));
                var elements = root["x-yeshua-elements"]!.AsObject();
                var entity = elements["Sample/entity/SampleRecord"]!;
                Assert.IsTrue(entity["sourceSymbols"]!.AsArray().Any(s => s!["symbolKey"]!.GetValue<string>().EndsWith("|T:TestMigration.DocumentacaoTests.SampleRecordDTO", StringComparison.Ordinal)));
                var field = elements["Sample/entity/SampleRecord/field/State"]!;
                Assert.IsTrue(field["sourceSymbols"]!.AsArray().Any(s => s!["symbolKey"]!.GetValue<string>().EndsWith("|P:TestMigration.DocumentacaoTests.SampleRecordDTO.State", StringComparison.Ordinal)));
                Assert.IsTrue(elements["Sample/entity/Choice/field/Id"]!["relations"]!.AsArray().Any(r => r!["kind"]!.GetValue<string>() == "inverse:foreignKey" && r["target"]!.GetValue<string>() == "Sample/entity/SampleRecord/field/State"));
                Assert.IsFalse(elements.Any(e => e.Key.Contains("HiddenRecord", StringComparison.Ordinal)));
                var implementation = elements["Sample/operation/Sample.Commands.Actions.Preview"]!["sourceSymbols"]!.AsArray();
                Assert.IsTrue(implementation.Any(s => s!["symbolKey"]!.GetValue<string>().EndsWith(".Save(System.Int32)", StringComparison.Ordinal)));
                Assert.IsTrue(implementation.Any(s => s!["symbolKey"]!.GetValue<string>().EndsWith(".Save(System.String)", StringComparison.Ordinal)));
                Assert.IsFalse(elements.Any(e => e.Value?["relations"]?.AsArray().Any(r => r!["kind"]!.GetValue<string>().StartsWith("inverse:inverse:", StringComparison.Ordinal)) == true));
                var invalid = Metadata(fixture);
                invalid["operations"]!["Sample.Commands.Actions.Preview"]!["input"]!["DoesNotExist"] = new JsonObject { ["description"] = "Invalid field" };
                API.Migrations.BusinessApiContract.DocumentationManifest = invalid.ToJsonString();
                Assert.ThrowsException<InvalidOperationException>(() => API.Migrations.BusinessApiContract.Export(app, path));
            }
            finally { File.Delete(path); }
        }

        private static JsonObject Metadata(MigrationBase fixture)
        {
            var code = BusinessCatalogManifest.CreateApiMetadata(fixture, "Sample", "/yapi");
            var line = code.Split('\n').Single(l => l.Contains("const string DocumentationManifest = "));
            var json = JsonSerializer.Deserialize<string>(line[(line.IndexOf(" = ", StringComparison.Ordinal) + 3)..].Trim().TrimEnd(';'))!;
            return JsonNode.Parse(json)!.AsObject();
        }
        private static int unsafeExecutions;
        private static void DescribeManual(Documentacao d) => d.Descricao("Manual and inherited flow").FuncionamentoERegras("Use the existing API contract.");
        private static string ThisFile([System.Runtime.CompilerServices.CallerFilePath] string file = "") => file;
        private static void Unsafe(Documentacao d) { unsafeExecutions++; d.Descricao(DateTime.UtcNow.ToString()); }
        private static void BrokenReference(Documentacao d) => d.RelacionarOperacao("Sample.Does.Not.Exist");
        private static void FieldReference(Documentacao d) => d.RelacionarCampo("SampleRecord", "WithoutText");
        private static void Describe(Documentacao d) => d.Descricao("Preview recurring visits").Objetivo("Review before confirming").TermosRelacionados("repetir consultas", "toda semana");
        private static void DescribeRecord(Documentacao d) => d.Descricao("A record");
        private static void DescribeChoice(Documentacao d) => d.Descricao("Choice on record");
        private static void Interval(Documentacao d) => d.Descricao("Days between visits").Opcao(7, "Weekly").Opcao(14, "Fortnightly").Exemplo("7");
        private static void Date(Documentacao d) => d.Descricao("Local start").Formato("local-date-time").Exemplo("\"2027-01-05T14:00\"");
        private static void Occurrence(Documentacao d) => d.Descricao("An occurrence");
        private sealed class UnsafeFixture : MigrationBase
        {
            public override void Up() => AddUsecaseGroup("Commands").AddUseCaseSubGrup("Actions").AddCommand("Unsafe", new { }, new { }).Documentacao(Unsafe);
        }
        private sealed class Fixture : MigrationBase
        {
            public override void Up()
            {
                var entity = AddEntity("SampleRecord").Documentacao(DescribeRecord).AddColumn("State", "State").Int().Enumerable(1, "One").Enumerable(2, "Two");
                entity.Campo("State").FK("Choice", "Id");
                entity.Campo("State").Documentacao(DescribeChoice);
                AddEntity("Choice").AddColumn("Id", "Identifier").Int().Key();
                AddEntity("HiddenRecord").InternalToUseCase("Commands", "Actions", "Preview").AddColumn("Id", "Identifier").Int().Key();
                var group = AddUsecaseGroup("Commands").AddUseCaseSubGrup("Actions");
                group.AddCommand("Preview", new Preview(), new PreviewResult()).Documentacao(Describe);
                group.ParametroEntrada(nameof(Preview.IntervaloDias)).Documentacao(Interval);
                group.ParametroEntrada(nameof(Preview.DataInicio)).Documentacao(Date);
                group.ParametroEntrada("Ocorrencias.Ordem").Documentacao(Occurrence);
            }
        }
        public sealed class Preview
        {
            public int IntervaloDias { get; set; }
            [System.Text.Json.Serialization.JsonPropertyName("inicio_local")] public string DataInicio { get; set; } = "";
            public List<OccurrenceInput> Ocorrencias { get; set; } = [];
        }
        public sealed class OccurrenceInput { public int Ordem { get; set; } }
        public sealed class PreviewResult { public bool Confirmado { get; set; } }
        public sealed class SampleRecordDTO { public int State { get; set; } public Choices Choice { get; set; } }
        public enum Choices { [System.ComponentModel.Description("First label")] First = 1, Second = 2 }
        public sealed class PreviewReceiver { public void Save(int value) { } public void Save(string value) { } }
    }
}

namespace API.Migrations
{
    public static partial class BusinessApiContract
    {
        public const string Application = "Sample";
        public static string DocumentationManifest { get; set; } = "{\"operations\":{},\"entities\":{}}";
        public sealed record Operation(string Id, string Description, Type? OutputType, Type? ReceiverType = null);
        public static readonly Dictionary<(string Path, string Method), Operation> Operations = new()
        {
            [("/preview", "POST")] = new("Sample.Commands.Actions.Preview", "Preview", typeof(TestMigration.DocumentacaoTests.PreviewResult), typeof(TestMigration.DocumentacaoTests.PreviewReceiver))
        };
        public static bool IsExcluded(string path, Operation? operation) => false;
    }
}
