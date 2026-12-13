using System.Reflection;
using AppClinicas;
using Dapper;
using Dominio.Migration;
using Dominio.Schemas;
using Microsoft.Data.SqlClient;
using Migration.Dominio.Migration;
using Shered.DB;
using Context = Aplication.Interfaces.Services.IExecutionContext;
using Entity = Dominio.Entitys.ITemplateResumoEntity;

namespace Yeshua.Clinica.CQRS.Tests.Integration.Api.Smoke.Custon.Atendimentos;

public sealed class LocalStandardTemplatesFactAttribute : FactAttribute
{
    public LocalStandardTemplatesFactAttribute()
    {
        if(Environment.GetEnvironmentVariable("YESHUA_TEST_LOCALDB_STANDARD_TEMPLATES")!="1")
            Skip="Opt-in: SQL Server LocalDB com bases temporárias próprias; nunca usa credenciais de produção.";
    }
}

public sealed class StandardTemplatesSqlTests
{
    [LocalStandardTemplatesFact]
    public void Migrations_and_generated_queries_preserve_defaults_copies_fk_and_tenant_isolation()
    {
        // Only this local instance is allowed. No configurable server or credential file is read.
        using var master=new SqlConnection("Server=(localdb)\\MSSQLLocalDB;Database=master;Integrated Security=true;Encrypt=false;Pooling=false;Connect Timeout=10");
        master.Open();
        var suffix=Guid.NewGuid().ToString("N");
        var authority="YeshuaStandardTest_Central_"+suffix;
        var application="YeshuaStandardTest_Clinic_"+suffix;
        try {
            master.Execute($"CREATE DATABASE [{authority}]; CREATE DATABASE [{application}];");
            using var central=new Infra.UnitOfWork(Connection(master,authority),false);
            using var clinic=new Infra.UnitOfWork(Connection(master,application),false);
            Prepare(central);Prepare(clinic);
            var marker=new S000011();marker.SetID(nameof(S000011));marker.Up();
            Apply(central,new SqlServerSchema(central,"Central").ApplyMigration(marker),marker);
            Apply(clinic,new SqlServerSchema(clinic,"Clinica").ApplyMigration(marker),marker);
            Assert.Equal(1,central.QuerySingle<int>("SELECT COUNT(*) FROM MigrationVersion WHERE ID=@Id",new{Id=marker.ID}));
            var standard=central.QuerySingle<int>("SELECT Id FROM yTenant WHERE SystemRole='configuration.standard'");
            Assert.True(standard>0);Assert.NotEqual(7,standard);Assert.NotEqual(8,standard);
            var defaults=new S000001();defaults.Up();
            var migration=new M000012();migration.SetID(nameof(M000012));migration.Up();
            MigrationBuilder.ApplyStandardFields([defaults,migration]);
            MigrationBuilder.ValidateStandardConfiguration([migration]);
            Apply(clinic,new SqlServerSchema(clinic,"Clinica",central).ApplyMigration(migration),migration);
            Assert.Equal(1,clinic.QuerySingle<int>("SELECT COUNT(*) FROM MigrationVersion WHERE ID=@Id",new{Id=migration.ID}));
            Assert.Equal(standard,clinic.QuerySingle<int>("SELECT Id FROM yTenant WHERE SystemRole='configuration.standard'"));
            Assert.Equal(3,clinic.QuerySingle<int>("SELECT COUNT(*) FROM TemplateResumo WHERE TenantID=@standard",new{standard}));
            Assert.Equal(new[]{9,3,6},clinic.Connection.Query<int>("SELECT (SELECT COUNT(*) FROM OPENJSON(t.ConfiguracaoJson,'$.campos')) FROM TemplateResumo t WHERE TenantID=@standard ORDER BY StandardKey",new{standard}));
            Assert.Equal(1,clinic.QuerySingle<int>("SELECT COUNT(*) FROM Servico s JOIN TemplateResumo t ON t.Id=s.TemplateResumoId WHERE t.LegacyId=@legacy AND t.TenantID=7",new{legacy=new string('a',32)}));

            var actor=Fake<Context>(new(){["TenantID"]=7,["UserId"]=13});
            var other=Fake<Context>(new(){["TenantID"]=8,["UserId"]=14});
            var read=new Query.Read.TemplateResumoQueryRead(actor);
            var write=new Query.Write.TemplateResumoQueryWrite(actor);
            var otherWrite=new Query.Write.TemplateResumoQueryWrite(other);
            var entity=Fake<Entity>(new(){["Id"]=0,["Nome"]="Cópia independente",["ConfiguracaoJson"]="{}",["Ativo"]=true,["OperationalEntityId"]=Guid.NewGuid().ToString("N"),["TenantID"]=standard});
            var copied=Scalar(clinic,write.InserirTemplateResumoQuery(entity));
            var third=Scalar(clinic,otherWrite.InserirTemplateResumoQuery(entity));
            Assert.True(copied>0);Assert.NotEqual(copied,third);
            Assert.Equal(7,clinic.QuerySingle<int>("SELECT TenantID FROM TemplateResumo WHERE Id=@copied",new{copied}));
            Assert.Equal(0,clinic.QuerySingle<int>("SELECT COUNT(*) FROM TemplateResumo WHERE Id=@copied AND StandardKey IS NOT NULL",new{copied}));
            var list=read.TemplateResumoQuery(new Command.Read.TemplateResumoReadCommand());
            var ids=clinic.Connection.Query<int>("SELECT Id FROM ("+list.Query.Replace(" ORDER BY [Id] OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY","")+") q",list.Parameters).ToArray();
            Assert.Equal(5,ids.Length);Assert.Contains(copied,ids);Assert.DoesNotContain(third,ids);
            Assert.Equal(0,clinic.Connection.Query<int>(read.FirstByIdQuery(third).Query,read.FirstByIdQuery(third).Parameters).Count());
            var seed=clinic.QuerySingle<int>("SELECT Id FROM TemplateResumo WHERE StandardKey='essencial' AND TenantID=@standard",new{standard});
            Assert.Equal(1,Scalar(clinic,read.ExistsByIdQuery(seed)));
            var serviceRead=new Query.Read.ServicoQueryRead(actor);
            var lookup=serviceRead.ServicoTemplateResumoIdQuery(new Command.Patterns.Command.SearchFKCommand());
            Assert.Contains(seed,clinic.Connection.Query(lookup.Query,lookup.Parameters).Select(r=>(int)r.Id));

            var systemEntity=Fake<Entity>(new(){["Id"]=seed,["Nome"]="Proibido",["ConfiguracaoJson"]="{}",["Ativo"]=true});
            Assert.Throws<SqlException>(()=>Execute(clinic,write.UpdateTemplateResumoQuery(systemEntity)));
            Assert.Throws<SqlException>(()=>Execute(clinic,write.DeleteTemplateResumoQuery(systemEntity)));
            Assert.Throws<SqlException>(()=>Execute(clinic,write.UpdateTenantID(copied,8)));
            var serviceWrite=new Query.Write.ServicoQueryWrite(actor);
            Execute(clinic,serviceWrite.UpdateTemplateResumoId(1,seed));
            Assert.Throws<SqlException>(()=>Execute(clinic,serviceWrite.UpdateTemplateResumoId(1,third)));
            Assert.Throws<SqlException>(()=>Execute(clinic,serviceWrite.UpdateTemplateResumoId(2,seed)));
            Assert.Equal(seed,clinic.QuerySingle<int>("SELECT TemplateResumoId FROM Servico WHERE Id=1"));
            var standardActor=Fake<Context>(new(){["TenantID"]=standard,["UserId"]=13});
            Assert.Throws<SqlException>(()=>Scalar(clinic,new Query.Write.TemplateResumoQueryWrite(standardActor).InserirTemplateResumoQuery(entity)));

            // A later data migration changes only the original and preserves identities and customer copies.
            var update=new global::Dominio.StandardRecord("TemplateResumo","essencial",new Dictionary<string,object?>{
                ["Nome"]="Padrão revisado",["ConfiguracaoJson"]="{}",["Ativo"]=true});
            var seedQuery=SqlServerSchema.BuildStandardRecord(update,standard);
            var previousName=clinic.QuerySingle<string>("SELECT Nome FROM TemplateResumo WHERE Id=@seed",new{seed});
            var versions=clinic.QuerySingle<int>("SELECT COUNT(*) FROM MigrationVersion");
            Assert.Throws<SqlException>(()=>Apply(clinic,[seedQuery,new MigrationQuery("THROW 51000, 'Teste de rollback da migration.', 1;",null!)]));
            Assert.Equal(versions,clinic.QuerySingle<int>("SELECT COUNT(*) FROM MigrationVersion"));
            Assert.Equal(previousName,clinic.QuerySingle<string>("SELECT Nome FROM TemplateResumo WHERE Id=@seed",new{seed}));
            Apply(clinic,[seedQuery]);Apply(clinic,[seedQuery]);
            Assert.Equal(seed,clinic.QuerySingle<int>("SELECT Id FROM TemplateResumo WHERE StandardKey='essencial' AND TenantID=@standard",new{standard}));
            Assert.Equal("Cópia independente",clinic.QuerySingle<string>("SELECT Nome FROM TemplateResumo WHERE Id=@copied",new{copied}));
            Assert.Equal(3,clinic.QuerySingle<int>("SELECT COUNT(*) FROM TemplateResumo WHERE TenantID=@standard",new{standard}));
        } finally {
            SqlConnection.ClearAllPools();
            foreach(var database in new[]{application,authority})
                master.Execute($"IF DB_ID(@database) IS NOT NULL BEGIN ALTER DATABASE [{database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{database}]; END",new{database});
        }
    }
    private static SqlConnection Connection(SqlConnection master,string database)
        => new(new SqlConnectionStringBuilder(master.ConnectionString){InitialCatalog=database}.ConnectionString);
    private static void Apply(Infra.UnitOfWork work,IEnumerable<MigrationQuery> queries,MigrationBase? migration=null)
    {
        migration??=new TestDataMigration {
            ID=work.QuerySingle<int>("SELECT ISNULL(MAX(ID),0)+1 FROM MigrationVersion"),MigrationName="TestData"};
        var apply=typeof(MigrationBuilder).GetMethod("AplyQuerys",BindingFlags.Instance|BindingFlags.NonPublic)!;
        try { apply.Invoke(new MigrationBuilder(),[queries.ToList(),work,migration]); }
        catch(TargetInvocationException exception) when(exception.InnerException is not null) {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }
    private sealed class TestDataMigration:MigrationBase { public override void Up() { } }
    private static int Scalar(Infra.UnitOfWork work,QueryModel query)=>work.QuerySingle<int>(query.Query,query.Parameters);
    private static void Execute(Infra.UnitOfWork work,QueryModel query)=>work.ExecuteCommand(query.Query,query.Parameters);
    private static void Prepare(Infra.UnitOfWork work)=>work.ExecuteCommand("""
        CREATE TABLE MigrationVersion(ID int PRIMARY KEY,Migration varchar(20),IssueDate datetime);
        CREATE TABLE yTenant(Id int PRIMARY KEY,OperationalEntityId varchar(32),CnpjCpf varchar(14),Nome varchar(150),UserId int,Deleted bit,Changed datetime);
        CREATE SEQUENCE yTenantIdGlobalSequence AS int START WITH 7 INCREMENT BY 1;
        INSERT yTenant VALUES(7,'tenant-seven','','Seven',13,0,GETDATE()),(8,'tenant-eight','','Eight',14,0,GETDATE());
        CREATE TABLE yUser(Id int PRIMARY KEY);
        INSERT yUser VALUES(13),(14);
        CREATE TABLE Servico(Id int PRIMARY KEY,TenantID int,ModeloResumoId varchar(32));
        INSERT Servico VALUES(1,7,REPLICATE('a',32)),(2,8,NULL);
        CREATE TABLE Sesoes(Id int PRIMARY KEY,ModeloResumoId varchar(32));
        CREATE TABLE ModeloResumo(Id varchar(32),Nome varchar(150),ConfiguracaoJson varchar(max),Ativo bit,TenantID int,UserId int,Deleted bit,Changed datetime,OperationalEntityId varchar(32));
        INSERT ModeloResumo VALUES(REPLICATE('a',32),'Template anterior','{}',1,7,13,0,GETDATE(),REPLICATE('b',32));
        """);
    private static T Fake<T>(Dictionary<string,object?> values) where T:class
    {var proxy=DispatchProxy.Create<T,ValuesProxy>();((ValuesProxy)(object)proxy).Values=values;return proxy;}
    public class ValuesProxy:DispatchProxy
    {
        public Dictionary<string,object?> Values=new();
        protected override object? Invoke(MethodInfo? method,object?[]? args)
        {
            if(method!.Name.StartsWith("get_")&&Values.TryGetValue(method.Name[4..],out var value))return value;
            return method.ReturnType.IsValueType?Activator.CreateInstance(method.ReturnType):null;
        }
    }
}
