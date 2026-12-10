using Dominio.Migration;
using Dominio.Schemas;
using Migration.Dominio.Migration;
using System.Text.RegularExpressions;
using Yeshua.Studio.Central.Migrations;

namespace TestMigration;

[TestClass]
public sealed class SupportDiagnosticMigrationTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    public void Central_support_migrations_generate_only_additive_tables_nullable_columns_and_scoped_foreign_keys()
    {
        var standard = new S000001(); var central = new M000006(); var enriched = new M000007(); var asyncIdentity = new S000010();
        standard.Up(); central.Up(); enriched.Up(); asyncIdentity.Up();
        MigrationBuilder.ApplyStandardFields([standard, central, enriched, asyncIdentity]);
        var schema = new SqlServerSchema(null!, "Central");
        var centralSql = schema.ApplyMigration(central).Select(q => q.Query).ToArray();
        var enrichedSql = schema.ApplyMigration(enriched);
        var standardSql = schema.ApplyMigration(asyncIdentity).Select(q => q.Query).ToArray();
        TestContext.WriteLine("-- M000006: tabelas diagnosticas e suas FKs standard");
        foreach (var statement in centralSql) TestContext.WriteLine(statement);
        TestContext.WriteLine("-- M000007: sem SQL de schema");
        TestContext.WriteLine("-- S000010: colunas opcionais de identidade");
        foreach (var statement in standardSql) TestContext.WriteLine(statement);
        var create = centralSql.Where(q => q.TrimStart().StartsWith("CREATE TABLE ", StringComparison.Ordinal)).ToArray();
        Assert.AreEqual(2, create.Length);
        foreach (var table in new[] { "SessaoDiagnosticaChamado", "PacoteEvidenciaDiagnostica" })
        {
            var sql = create.Single(q => q.Contains($"CREATE TABLE [{table}]", StringComparison.Ordinal));
            foreach (var field in new[] { "[Id]", "[TenantID]", "[UserId]", "[Deleted]", "[Changed]", "[OperationalEntityId]" })
                StringAssert.Contains(sql, field);
        }
        Assert.AreEqual(0, enrichedSql.Count, "The commands-only migration must not alter existing database tables.");
        Assert.AreEqual(4, standardSql.Length);
        foreach (var table in new[] { "ySaga", "ySagaStep", "yInbox", "yOutbox" })
        {
            var sql = standardSql.Single(q => q.Contains($"ALTER TABLE [{table}]", StringComparison.Ordinal));
            foreach (var field in new[] { "DiagnosticSessionId", "DiagnosticPolicyRevision", "DiagnosticStartedAtUtc" })
                Assert.IsTrue(Regex.IsMatch(sql, $@"ADD\s+\[{field}\]\s+[^;]+\s+NULL\s*;", RegexOptions.IgnoreCase), table + "." + field);
        }
        foreach (var sql in centralSql.Concat(standardSql))
            Assert.IsFalse(Regex.IsMatch(sql, @"\b(DROP|DELETE|TRUNCATE|UPDATE|MERGE|ALTER\s+COLUMN)\b", RegexOptions.IgnoreCase), sql);
    }
}
