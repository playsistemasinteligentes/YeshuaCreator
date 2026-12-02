using Dominio.Migration;
using Dominio.Schemas;
using Dominio.Schemas.CQRS;
using Infra;
using Migration.Interfaces;
using System.Data;

if (BusinessCatalogManifest.TryExport(args, "Clinica")) return;

Console.WriteLine("Begin");

var mode = GetExecutionMode(args);
if (IsCleanupMode(mode))
{
    Console.WriteLine("Running cleanup mode.");
    var cleaner = CreateSchema();
    cleaner.CleanApplicationGeneratedMigration();
    cleaner.WriteApplicationCustonCleanupReport();
    return;
}

if (IsCustonReportMode(mode))
{
    Console.WriteLine("Running Custon report mode.");
    var reporter = CreateSchema();
    reporter.WriteApplicationCustonCleanupReport();
    return;
}

if (!IsGenerateMode(mode))
    throw new InvalidOperationException($"Modo de execucao do Studio AppClinicas desconhecido: {mode}");

bool databaseOnly = args.Contains("--database-only", StringComparer.OrdinalIgnoreCase);

if (args.Contains("--codegen-only", StringComparer.OrdinalIgnoreCase))
{
    Console.WriteLine("Running code generation only.");
    new MigrationBuilder()
        .ADDSchema(CreateSchema())
        .Build()
        .Run();
    return;
}
Console.WriteLine("Try Parameters");
string conectionString = GS.I.MYC.ReadConectionString;

using (IDbConnection connection = new SqlFactory(EnumSqlConections.SqlServer, conectionString).SqlConnection())
{
    Console.WriteLine("Try Conection");

    using (IUnitOfWork unitOfWork = new UnitOfWork(connection, true))
    {
        Console.WriteLine("Try Migrations");

        MigrationBuilder migration = new MigrationBuilder();
        if (!databaseOnly && !string.IsNullOrEmpty(GS.I.MYC.Source))
            migration.ADDSchema(CreateSchema());
        migration.ADDSchema(new SqlServerSchema(unitOfWork, GS.I.MYC.Project));

        var centralConnectionString = GS.I.MYC.CentralAuthorizationConectionString;
        if (string.IsNullOrWhiteSpace(centralConnectionString))
        {
            Console.WriteLine("Central authorization connection not configured. Skipping authorization projection.");
            migration.Build().Run();
        }
        else
        {
            using IDbConnection centralConnection = new SqlFactory(
                EnumSqlConections.SqlServer,
                centralConnectionString).SqlConnection();
            using IUnitOfWork centralUnitOfWork = new UnitOfWork(centralConnection, true);
            migration.ADDSchema(new CentralAuthorizationSchema(GS.I.MYC.Project, centralUnitOfWork));
            migration.Build().Run();
        }
    }
}

static CSharpCQRS CreateSchema()
{
    return new CSharpCQRS(
            GS.I.MYC.Project,
            GS.I.MYC.Source,
            "Yeshua.Studio.AppClinicas");
}

static string GetExecutionMode(string[] args)
{
    var mode = args.FirstOrDefault(x => x.StartsWith("--mode=", StringComparison.OrdinalIgnoreCase));
    if (!string.IsNullOrWhiteSpace(mode))
        return mode["--mode=".Length..];

    var modeIndex = Array.FindIndex(args, x => x.Equals("--mode", StringComparison.OrdinalIgnoreCase));
    if (modeIndex >= 0 && modeIndex + 1 < args.Length)
        return args[modeIndex + 1];

    if (args.Contains("--cleanup", StringComparer.OrdinalIgnoreCase))
        return "cleanup";

    if (args.Contains("--custon-report", StringComparer.OrdinalIgnoreCase))
        return "custon-report";

    return "generate";
}

static bool IsGenerateMode(string mode)
{
    return mode.Equals("generate", StringComparison.OrdinalIgnoreCase)
        || mode.Equals("gerar", StringComparison.OrdinalIgnoreCase);
}

static bool IsCleanupMode(string mode)
{
    return mode.Equals("cleanup", StringComparison.OrdinalIgnoreCase)
        || mode.Equals("clean", StringComparison.OrdinalIgnoreCase)
        || mode.Equals("limpeza", StringComparison.OrdinalIgnoreCase)
        || mode.Equals("limpar", StringComparison.OrdinalIgnoreCase);
}

static bool IsCustonReportMode(string mode)
{
    return mode.Equals("custon-report", StringComparison.OrdinalIgnoreCase)
        || mode.Equals("custom-report", StringComparison.OrdinalIgnoreCase)
        || mode.Equals("relatorio-custon", StringComparison.OrdinalIgnoreCase)
        || mode.Equals("relatorio-custom", StringComparison.OrdinalIgnoreCase);
}
