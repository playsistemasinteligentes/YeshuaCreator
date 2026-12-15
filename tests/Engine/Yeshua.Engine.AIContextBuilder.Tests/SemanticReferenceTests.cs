using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public sealed class SemanticReferenceTests
{
    [TestMethod]
    public void PartialMethodLocationsContainBothTheSignatureAndTheActualBody()
    {
        var generated = CSharpSyntaxTree.ParseText("partial class Worker { partial void Save(int value); }", path: "Generated.cs");
        var custom = CSharpSyntaxTree.ParseText("""
        partial class Worker {
            partial void Save(int value) {
                var saved = value + 1;
            }
        }
        """, path: "Custom.cs");
        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
        var compilation = CSharpCompilation.Create("Example", [generated, custom], references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        Assert.IsFalse(compilation.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error));
        var method = compilation.GetTypeByMetadataName("Worker")!.GetMembers("Save").OfType<IMethodSymbol>().Single();
        foreach (var part in new[] { method, method.PartialImplementationPart! })
        {
            var locations = SymbolDeclarationLocations.Get(part).ToArray();
            Assert.AreEqual(2, locations.Length);
            var body = locations.Single(location => location.SourceTree!.FilePath == "Custom.cs");
            StringAssert.Contains(body.SourceTree!.GetText().ToString(body.SourceSpan), "saved = value + 1");
            Assert.IsTrue(body.GetLineSpan().EndLinePosition.Line > body.GetLineSpan().StartLinePosition.Line);
        }
        Assert.AreEqual(2, SymbolDeclarationLocations.Get(compilation.GetTypeByMetadataName("Worker")!).Count());
    }

    [TestMethod]
    public async Task AnUnversionedSnapshotIsExplicitAndAnInvalidCommitCannotBeAdvertised()
    {
        await SourceSnapshotIdentity.VerifyAsync("not-a-repository/Example.sln", null);
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => SourceSnapshotIdentity.VerifyAsync("not-a-repository/Example.sln", "short-sha"));
    }
    [TestMethod]
    public void SignaturesAliasesAndSameNamedTypesKeepTheirSemanticIdentities()
    {
        var model = Model("""
        using Alias = A.Sesoes;
        namespace A { public class Sesoes {} }
        namespace B { public class Sesoes {} }
        class Worker {
            A.Sesoes Process(Alias value) { B.Sesoes other = new(); return value; }
        }
        """);
        var references = SemanticSymbolReferenceScanner.Scan(model, model.SyntaxTree.GetRoot()).ToArray();
        Assert.IsTrue(references.Any(r => r.Symbol.GetDocumentationCommentId() == "T:A.Sesoes" && r.Evidence.Ancestors().OfType<ParameterSyntax>().Any()));
        Assert.IsTrue(references.Any(r => r.Symbol.GetDocumentationCommentId() == "T:B.Sesoes"));
        Assert.IsTrue(references.All(r => r.Kind == "TYPE_USE"));
    }

    [TestMethod]
    public void PassingAMethodIsAReferenceAndNotAnInvocationAndOverloadsAreDistinct()
    {
        var model = Model("""
        using System;
        class Worker {
            void Save(int value) {}
            void Save(string value) {}
            Action<int> SelectInt() => Save;
            Action<string> SelectString() => Save;
            void Invoke() => Save(1);
        }
        """);
        var references = SemanticSymbolReferenceScanner.Scan(model, model.SyntaxTree.GetRoot()).Where(r => r.Kind == "METHOD_REFERENCE").ToArray();
        Assert.AreEqual(2, references.Length);
        CollectionAssert.AreEquivalent(new[] { "M:Worker.Save(System.Int32)", "M:Worker.Save(System.String)" }, references.Select(r => r.Symbol.GetDocumentationCommentId()).ToArray());
        Assert.IsFalse(references.Any(r => r.Evidence.Ancestors().OfType<MethodDeclarationSyntax>().Any(m => m.Identifier.ValueText == "Invoke")));
    }

    [TestMethod]
    public async Task OfflineIndexUsesTheSameIdempotentMigrationAndWritesTheNewEvidenceTransactionally()
    {
        var model = new ReferenceIndexModel { ApplicationId = Guid.NewGuid(), BuildId = Guid.NewGuid(), ApplicationName = "Example",
            SystemType = "APPLICATION", Version = "1", SourceSolution = "Example.sln", ManifestHashSha256 = new string('a', 64) };
        var id = Guid.NewGuid();
        model.SymbolReferences[id] = new(id, model.BuildId, Guid.NewGuid(), null, Guid.NewGuid(), "TYPE_USE", 12, 3, "ROSLYN_SYMBOL");
        const string source = "public class Example { }";
        model.SourceContents[new string('b', 64)] = new(new string('b', 64), source, System.Text.Encoding.UTF8.GetByteCount(source));
        var directory = Path.Combine(Path.GetTempPath(), "yeshua-symbol-reference-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            await ReferenceSqlWriter.WriteAsync(model, directory);
            var sql = await File.ReadAllTextAsync(Path.Combine(directory, "01-reference-index-data.sql"));
            StringAssert.Contains(ReferenceSqlWriter.Schema, "CREATE TABLE OI_SymbolReferences");
            StringAssert.Contains(ReferenceSqlWriter.Schema, "COL_LENGTH(N'OI_Builds', N'CorrelationVersion')");
            Assert.IsTrue(sql.IndexOf("DELETE FROM OI_SymbolReferences", StringComparison.Ordinal) < sql.IndexOf("DELETE FROM OI_Symbols", StringComparison.Ordinal));
            StringAssert.Contains(sql, "CorrelationVersion");
            StringAssert.Contains(sql, "INSERT INTO OI_SymbolReferences");
            StringAssert.Contains(sql, "INSERT INTO OI_SourceContents");
            StringAssert.Contains(sql, "N'GZIP',0x1F8B");
            var content = System.Text.RegularExpressions.Regex.Match(sql, "N'GZIP',0x([A-F0-9]+)").Groups[1].Value;
            using var compressed = new MemoryStream(Convert.FromHexString(content));
            using var gzip = new System.IO.Compression.GZipStream(compressed, System.IO.Compression.CompressionMode.Decompress);
            using var text = new StreamReader(gzip, System.Text.Encoding.UTF8);
            Assert.AreEqual(source, await text.ReadToEndAsync());
            Assert.IsTrue(sql.IndexOf("INSERT INTO OI_SymbolReferences", StringComparison.Ordinal) < sql.IndexOf("COMMIT TRANSACTION", StringComparison.Ordinal));
        }
        finally
        {
            var resolved = Path.GetFullPath(directory);
            var temporaryRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetTempPath())) + Path.DirectorySeparatorChar;
            if (!resolved.StartsWith(temporaryRoot, StringComparison.OrdinalIgnoreCase) || !Path.GetFileName(resolved).StartsWith("yeshua-symbol-reference-test-", StringComparison.Ordinal))
                throw new InvalidOperationException("Unexpected test cleanup target.");
            if (Directory.Exists(resolved)) Directory.Delete(resolved, recursive: true);
        }
    }

    private static SemanticModel Model(string source)
    {
        var tree = CSharpSyntaxTree.ParseText(source);
        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path));
        var compilation = CSharpCompilation.Create("Example", [tree], references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        Assert.IsFalse(compilation.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error), string.Join("\n", compilation.GetDiagnostics()));
        return compilation.GetSemanticModel(tree);
    }
}
