// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryReadMigration
// </yeshua>

using Shered.DB;
using System.Data.SqlTypes;
using Command.Read;
using IQuery.Read;
using Aplication.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Dynamic;
using System.Threading.Tasks;

namespace Query.Read 
{
    public class TemplateResumoQueryRead : QueryBase, ITemplateResumoQueryRead
    {
        protected readonly IExecutionContext _executionContext;
        public TemplateResumoQueryRead(IExecutionContext executionContext)
        {
            _executionContext = executionContext;
        }
        public QueryModel TemplateResumoQuery(Command.Read.TemplateResumoReadCommand Command )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $@" select [StandardKey], [Id], [Nome], [ConfiguracaoJson], [Ativo], [LegacyId], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId] from [TemplateResumo] ";
if (Command.Id.HasValue) dict["Id"] = Command.Id.Value;
if (Command.Id.HasValue) whereClauses.Add($"[Id] = @Id");
if (!string.IsNullOrEmpty(Command.Nome)) dict["Nome"] = $"%{Command.Nome}%";
if (!string.IsNullOrEmpty(Command.Nome)) whereClauses.Add($"[Nome] like @Nome");
if (!string.IsNullOrEmpty(Command.ConfiguracaoJson)) dict["ConfiguracaoJson"] = $"%{Command.ConfiguracaoJson}%";
if (!string.IsNullOrEmpty(Command.ConfiguracaoJson)) whereClauses.Add($"[ConfiguracaoJson] like @ConfiguracaoJson");
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
if (Command.UserId.HasValue) dict["UserId"] = Command.UserId.Value;
if (Command.UserId.HasValue) whereClauses.Add($"[UserId] = @UserId");
if (!string.IsNullOrEmpty(Command.OperationalEntityId)) dict["OperationalEntityId"] = $"%{Command.OperationalEntityId}%";
if (!string.IsNullOrEmpty(Command.OperationalEntityId)) whereClauses.Add($"[OperationalEntityId] like @OperationalEntityId");
            if (whereClauses.Any()) 
                 this.Query += $" WHERE {string.Join(" AND ", whereClauses)}"; 
            int page = Command.Paginacao?.Page ?? 1;
            int pageSize = Command.Paginacao?.PageSize ?? 20;
            int offset = (page - 1) * pageSize;
            dict["Offset"] = offset;
            dict["PageSize"] = pageSize;
            Query += " ORDER BY [Id] OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel TemplateResumoTenantIDQuery(Command.Patterns.Command.SearchFKCommand Command )
        {
            this.Query = $@" select [Id], [Nome] from [yTenant] ";
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            if (!string.IsNullOrEmpty(Command.searchFK)) 
            {
                 if (int.TryParse(Command.searchFK, out int numero)) 
                 {
                      dict["Id"] = numero; //01
                      whereClauses.Add($" [Id] = @Id");//01 
                 }
                 else 
                 {
                      dict["Id"] = $"%{Command.searchFK}%";//02 
                      whereClauses.Add($" [Id] like @Id ");//02
                      dict["Nome"] = $"%{Command.searchFK}%";//02 
                      whereClauses.Add($" [Nome] like @Nome ");//02
                 }
           }
 dict["Id"] = _executionContext.TenantID;
 whereClauses.Add($"[Id] = @Id");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, this.Parameters); 
        }
        public QueryModel TemplateResumoUserIdQuery(Command.Patterns.Command.SearchFKCommand Command )
        {
            this.Query = $@" select [Id], [Nome] from [yUser] ";
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            if (!string.IsNullOrEmpty(Command.searchFK)) 
            {
                 if (int.TryParse(Command.searchFK, out int numero)) 
                 {
                      dict["Id"] = numero; //01
                      whereClauses.Add($" [Id] = @Id");//01 
                 }
                 else 
                 {
                      dict["Id"] = $"%{Command.searchFK}%";//02 
                      whereClauses.Add($" [Id] like @Id ");//02
                      dict["Nome"] = $"%{Command.searchFK}%";//02 
                      whereClauses.Add($" [Nome] like @Nome ");//02
                 }
           }
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, this.Parameters); 
        }
        public QueryModel ExistsByIdQuery(int value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Id"] = value; //04
                      whereClauses.Add($" [Id] = @Id ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByNomeQuery(string value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Nome"] = value; //04
                      whereClauses.Add($" [Nome] = @Nome ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByConfiguracaoJsonQuery(string value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["ConfiguracaoJson"] = value; //04
                      whereClauses.Add($" [ConfiguracaoJson] = @ConfiguracaoJson ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByAtivoQuery(bool value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Ativo"] = value; //04
                      whereClauses.Add($" [Ativo] = @Ativo ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByTenantIDQuery(int value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["TenantID"] = value; //04
                      whereClauses.Add($" [TenantID] = @TenantID ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByDeletedQuery(bool value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Deleted"] = value; //04
                      whereClauses.Add($" [Deleted] = @Deleted ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByChangedQuery(DateTime value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Changed"] = value; //04
                      whereClauses.Add($" [Changed] = @Changed ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByUserIdQuery(int value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["UserId"] = value; //04
                      whereClauses.Add($" [UserId] = @UserId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByOperationalEntityIdQuery(string value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["OperationalEntityId"] = value; //04
                      whereClauses.Add($" [OperationalEntityId] = @OperationalEntityId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByIdQuery(int value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [StandardKey], [Id], [Nome], [ConfiguracaoJson], [Ativo], [LegacyId], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId] FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Id"] = value; //06
                      whereClauses.Add($" [Id] = @Id ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByNomeQuery(string value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [StandardKey], [Id], [Nome], [ConfiguracaoJson], [Ativo], [LegacyId], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId] FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Nome"] = value; //06
                      whereClauses.Add($" [Nome] = @Nome ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByConfiguracaoJsonQuery(string value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [StandardKey], [Id], [Nome], [ConfiguracaoJson], [Ativo], [LegacyId], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId] FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["ConfiguracaoJson"] = value; //06
                      whereClauses.Add($" [ConfiguracaoJson] = @ConfiguracaoJson ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByAtivoQuery(bool value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [StandardKey], [Id], [Nome], [ConfiguracaoJson], [Ativo], [LegacyId], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId] FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Ativo"] = value; //06
                      whereClauses.Add($" [Ativo] = @Ativo ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByTenantIDQuery(int value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [StandardKey], [Id], [Nome], [ConfiguracaoJson], [Ativo], [LegacyId], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId] FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["TenantID"] = value; //06
                      whereClauses.Add($" [TenantID] = @TenantID ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByDeletedQuery(bool value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [StandardKey], [Id], [Nome], [ConfiguracaoJson], [Ativo], [LegacyId], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId] FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Deleted"] = value; //06
                      whereClauses.Add($" [Deleted] = @Deleted ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByChangedQuery(DateTime value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [StandardKey], [Id], [Nome], [ConfiguracaoJson], [Ativo], [LegacyId], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId] FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Changed"] = value; //06
                      whereClauses.Add($" [Changed] = @Changed ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByUserIdQuery(int value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [StandardKey], [Id], [Nome], [ConfiguracaoJson], [Ativo], [LegacyId], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId] FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["UserId"] = value; //06
                      whereClauses.Add($" [UserId] = @UserId ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByOperationalEntityIdQuery(string value )
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [StandardKey], [Id], [Nome], [ConfiguracaoJson], [Ativo], [LegacyId], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId] FROM [TemplateResumo] ";
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"([TenantID] = @TenantID OR [TenantID] = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["OperationalEntityId"] = value; //06
                      whereClauses.Add($" [OperationalEntityId] = @OperationalEntityId ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
    }
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryReadMigration