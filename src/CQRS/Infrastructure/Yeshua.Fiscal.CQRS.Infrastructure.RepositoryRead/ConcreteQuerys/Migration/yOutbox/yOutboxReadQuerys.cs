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
    public class yOutboxQueryRead : QueryBase, IyOutboxQueryRead
    {
        protected readonly IExecutionContext _executionContext;
        public yOutboxQueryRead(IExecutionContext executionContext)
        {
            _executionContext = executionContext;
        }
        public QueryModel yOutboxQuery(Command.Read.yOutboxReadCommand Command , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $@" select [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] from [yOutbox] ";
if (Command.Id.HasValue) dict["Id"] = Command.Id.Value;
if (Command.Id.HasValue) whereClauses.Add($"[Id] = @Id");
if (!string.IsNullOrEmpty(Command.MessageId)) dict["MessageId"] = $"%{Command.MessageId}%";
if (!string.IsNullOrEmpty(Command.MessageId)) whereClauses.Add($"[MessageId] like @MessageId");
if (!string.IsNullOrEmpty(Command.Type)) dict["Type"] = $"%{Command.Type}%";
if (!string.IsNullOrEmpty(Command.Type)) whereClauses.Add($"[Type] like @Type");
if (!string.IsNullOrEmpty(Command.EntityType)) dict["EntityType"] = $"%{Command.EntityType}%";
if (!string.IsNullOrEmpty(Command.EntityType)) whereClauses.Add($"[EntityType] like @EntityType");
if (!string.IsNullOrEmpty(Command.EntityId)) dict["EntityId"] = $"%{Command.EntityId}%";
if (!string.IsNullOrEmpty(Command.EntityId)) whereClauses.Add($"[EntityId] like @EntityId");
if (!string.IsNullOrEmpty(Command.CorrelationId)) dict["CorrelationId"] = $"%{Command.CorrelationId}%";
if (!string.IsNullOrEmpty(Command.CorrelationId)) whereClauses.Add($"[CorrelationId] like @CorrelationId");
if (!string.IsNullOrEmpty(Command.Payload)) dict["Payload"] = $"%{Command.Payload}%";
if (!string.IsNullOrEmpty(Command.Payload)) whereClauses.Add($"[Payload] like @Payload");
if (Command.Status.HasValue)
{
    dict["Status"] = Command.Status.Value;
    whereClauses.Add($"[Status] = @Status");
}
if (Command.TransportType.HasValue)
{
    dict["TransportType"] = Command.TransportType.Value;
    whereClauses.Add($"[TransportType] = @TransportType");
}
if (!string.IsNullOrEmpty(Command.TransportData)) dict["TransportData"] = $"%{Command.TransportData}%";
if (!string.IsNullOrEmpty(Command.TransportData)) whereClauses.Add($"[TransportData] like @TransportData");
if (Command.RetryCount.HasValue) dict["RetryCount"] = Command.RetryCount.Value;
if (Command.RetryCount.HasValue) whereClauses.Add($"[RetryCount] = @RetryCount");
if (!string.IsNullOrEmpty(Command.LastError)) dict["LastError"] = $"%{Command.LastError}%";
if (!string.IsNullOrEmpty(Command.LastError)) whereClauses.Add($"[LastError] like @LastError");
if (!string.IsNullOrEmpty(Command.RootOperationId)) dict["RootOperationId"] = $"%{Command.RootOperationId}%";
if (!string.IsNullOrEmpty(Command.RootOperationId)) whereClauses.Add($"[RootOperationId] like @RootOperationId");
if (!string.IsNullOrEmpty(Command.OperationId)) dict["OperationId"] = $"%{Command.OperationId}%";
if (!string.IsNullOrEmpty(Command.OperationId)) whereClauses.Add($"[OperationId] like @OperationId");
if (!string.IsNullOrEmpty(Command.ExecutionId)) dict["ExecutionId"] = $"%{Command.ExecutionId}%";
if (!string.IsNullOrEmpty(Command.ExecutionId)) whereClauses.Add($"[ExecutionId] like @ExecutionId");
if (!string.IsNullOrEmpty(Command.CausationId)) dict["CausationId"] = $"%{Command.CausationId}%";
if (!string.IsNullOrEmpty(Command.CausationId)) whereClauses.Add($"[CausationId] like @CausationId");
if (Command.SagaId.HasValue) dict["SagaId"] = Command.SagaId.Value;
if (Command.SagaId.HasValue) whereClauses.Add($"[SagaId] = @SagaId");
if (Command.SagaStepId.HasValue) dict["SagaStepId"] = Command.SagaStepId.Value;
if (Command.SagaStepId.HasValue) whereClauses.Add($"[SagaStepId] = @SagaStepId");
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
if (Command.UserId.HasValue) dict["UserId"] = Command.UserId.Value;
if (Command.UserId.HasValue) whereClauses.Add($"[UserId] = @UserId");
if (!string.IsNullOrEmpty(Command.OperationalEntityId)) dict["OperationalEntityId"] = $"%{Command.OperationalEntityId}%";
if (!string.IsNullOrEmpty(Command.OperationalEntityId)) whereClauses.Add($"[OperationalEntityId] like @OperationalEntityId");
if (!string.IsNullOrEmpty(Command.DiagnosticSessionId)) dict["DiagnosticSessionId"] = $"%{Command.DiagnosticSessionId}%";
if (!string.IsNullOrEmpty(Command.DiagnosticSessionId)) whereClauses.Add($"[DiagnosticSessionId] like @DiagnosticSessionId");
if (!string.IsNullOrEmpty(Command.DiagnosticPolicyRevision)) dict["DiagnosticPolicyRevision"] = $"%{Command.DiagnosticPolicyRevision}%";
if (!string.IsNullOrEmpty(Command.DiagnosticPolicyRevision)) whereClauses.Add($"[DiagnosticPolicyRevision] like @DiagnosticPolicyRevision");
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
        public QueryModel yOutboxSagaIdQuery(Command.Patterns.Command.SearchFKCommand Command , bool TakeOffTenantID = false)
        {
            this.Query = $@" select [Id] from [ySaga] ";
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
                 }
           }
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
 dict["TenantID"] = _executionContext.TenantID;
 whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, this.Parameters); 
        }
        public QueryModel yOutboxSagaStepIdQuery(Command.Patterns.Command.SearchFKCommand Command , bool TakeOffTenantID = false)
        {
            this.Query = $@" select [Id] from [ySagaStep] ";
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
        public QueryModel yOutboxTenantIDQuery(Command.Patterns.Command.SearchFKCommand Command , bool TakeOffTenantID = false)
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
        public QueryModel yOutboxUserIdQuery(Command.Patterns.Command.SearchFKCommand Command , bool TakeOffTenantID = false)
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
        public QueryModel ExistsByIdQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Id"] = value; //04
                      whereClauses.Add($" [Id] = @Id ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByMessageIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["MessageId"] = value; //04
                      whereClauses.Add($" [MessageId] = @MessageId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByTypeQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Type"] = value; //04
                      whereClauses.Add($" [Type] = @Type ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByEntityTypeQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["EntityType"] = value; //04
                      whereClauses.Add($" [EntityType] = @EntityType ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByEntityIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["EntityId"] = value; //04
                      whereClauses.Add($" [EntityId] = @EntityId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByCorrelationIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["CorrelationId"] = value; //04
                      whereClauses.Add($" [CorrelationId] = @CorrelationId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByPayloadQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Payload"] = value; //04
                      whereClauses.Add($" [Payload] = @Payload ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByStatusQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Status"] = value; //04
                      whereClauses.Add($" [Status] = @Status ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByTransportTypeQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["TransportType"] = value; //04
                      whereClauses.Add($" [TransportType] = @TransportType ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByTransportDataQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["TransportData"] = value; //04
                      whereClauses.Add($" [TransportData] = @TransportData ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByCreatedAtQuery(DateTime value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["CreatedAt"] = value; //04
                      whereClauses.Add($" [CreatedAt] = @CreatedAt ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsBySentAtQuery(DateTime value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["SentAt"] = value; //04
                      whereClauses.Add($" [SentAt] = @SentAt ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByRetryCountQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["RetryCount"] = value; //04
                      whereClauses.Add($" [RetryCount] = @RetryCount ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByLastErrorQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["LastError"] = value; //04
                      whereClauses.Add($" [LastError] = @LastError ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByProcessingAtQuery(DateTime value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["ProcessingAt"] = value; //04
                      whereClauses.Add($" [ProcessingAt] = @ProcessingAt ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByNextAttemptAtQuery(DateTime value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["NextAttemptAt"] = value; //04
                      whereClauses.Add($" [NextAttemptAt] = @NextAttemptAt ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByRootOperationIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["RootOperationId"] = value; //04
                      whereClauses.Add($" [RootOperationId] = @RootOperationId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByOperationIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["OperationId"] = value; //04
                      whereClauses.Add($" [OperationId] = @OperationId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByExecutionIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["ExecutionId"] = value; //04
                      whereClauses.Add($" [ExecutionId] = @ExecutionId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByCausationIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["CausationId"] = value; //04
                      whereClauses.Add($" [CausationId] = @CausationId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsBySagaIdQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["SagaId"] = value; //04
                      whereClauses.Add($" [SagaId] = @SagaId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsBySagaStepIdQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["SagaStepId"] = value; //04
                      whereClauses.Add($" [SagaStepId] = @SagaStepId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByTenantIDQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["TenantID"] = value; //04
                      whereClauses.Add($" [TenantID] = @TenantID ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByDeletedQuery(bool value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Deleted"] = value; //04
                      whereClauses.Add($" [Deleted] = @Deleted ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByChangedQuery(DateTime value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Changed"] = value; //04
                      whereClauses.Add($" [Changed] = @Changed ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByUserIdQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["UserId"] = value; //04
                      whereClauses.Add($" [UserId] = @UserId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByOperationalEntityIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["OperationalEntityId"] = value; //04
                      whereClauses.Add($" [OperationalEntityId] = @OperationalEntityId ");//04
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByDiagnosticSessionIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["DiagnosticSessionId"] = value; //04
                      whereClauses.Add($" [DiagnosticSessionId] = @DiagnosticSessionId ");//04
            if (whereClauses.Any())
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})";
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByDiagnosticPolicyRevisionQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["DiagnosticPolicyRevision"] = value; //04
                      whereClauses.Add($" [DiagnosticPolicyRevision] = @DiagnosticPolicyRevision ");//04
            if (whereClauses.Any())
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})";
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel ExistsByDiagnosticStartedAtUtcQuery(DateTime value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT 1 FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["DiagnosticStartedAtUtc"] = value; //04
                      whereClauses.Add($" [DiagnosticStartedAtUtc] = @DiagnosticStartedAtUtc ");//04
            if (whereClauses.Any())
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})";
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByIdQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Id"] = value; //06
                      whereClauses.Add($" [Id] = @Id ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByMessageIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["MessageId"] = value; //06
                      whereClauses.Add($" [MessageId] = @MessageId ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByTypeQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Type"] = value; //06
                      whereClauses.Add($" [Type] = @Type ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByEntityTypeQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["EntityType"] = value; //06
                      whereClauses.Add($" [EntityType] = @EntityType ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByEntityIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["EntityId"] = value; //06
                      whereClauses.Add($" [EntityId] = @EntityId ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByCorrelationIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["CorrelationId"] = value; //06
                      whereClauses.Add($" [CorrelationId] = @CorrelationId ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByPayloadQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Payload"] = value; //06
                      whereClauses.Add($" [Payload] = @Payload ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByStatusQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Status"] = value; //06
                      whereClauses.Add($" [Status] = @Status ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByTransportTypeQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["TransportType"] = value; //06
                      whereClauses.Add($" [TransportType] = @TransportType ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByTransportDataQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["TransportData"] = value; //06
                      whereClauses.Add($" [TransportData] = @TransportData ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByCreatedAtQuery(DateTime value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["CreatedAt"] = value; //06
                      whereClauses.Add($" [CreatedAt] = @CreatedAt ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstBySentAtQuery(DateTime value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["SentAt"] = value; //06
                      whereClauses.Add($" [SentAt] = @SentAt ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByRetryCountQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["RetryCount"] = value; //06
                      whereClauses.Add($" [RetryCount] = @RetryCount ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByLastErrorQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["LastError"] = value; //06
                      whereClauses.Add($" [LastError] = @LastError ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByProcessingAtQuery(DateTime value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["ProcessingAt"] = value; //06
                      whereClauses.Add($" [ProcessingAt] = @ProcessingAt ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByNextAttemptAtQuery(DateTime value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["NextAttemptAt"] = value; //06
                      whereClauses.Add($" [NextAttemptAt] = @NextAttemptAt ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByRootOperationIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["RootOperationId"] = value; //06
                      whereClauses.Add($" [RootOperationId] = @RootOperationId ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByOperationIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["OperationId"] = value; //06
                      whereClauses.Add($" [OperationId] = @OperationId ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByExecutionIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["ExecutionId"] = value; //06
                      whereClauses.Add($" [ExecutionId] = @ExecutionId ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByCausationIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["CausationId"] = value; //06
                      whereClauses.Add($" [CausationId] = @CausationId ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstBySagaIdQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["SagaId"] = value; //06
                      whereClauses.Add($" [SagaId] = @SagaId ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstBySagaStepIdQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["SagaStepId"] = value; //06
                      whereClauses.Add($" [SagaStepId] = @SagaStepId ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByTenantIDQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["TenantID"] = value; //06
                      whereClauses.Add($" [TenantID] = @TenantID ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByDeletedQuery(bool value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Deleted"] = value; //06
                      whereClauses.Add($" [Deleted] = @Deleted ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByChangedQuery(DateTime value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["Changed"] = value; //06
                      whereClauses.Add($" [Changed] = @Changed ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByUserIdQuery(int value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["UserId"] = value; //06
                      whereClauses.Add($" [UserId] = @UserId ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByOperationalEntityIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["OperationalEntityId"] = value; //06
                      whereClauses.Add($" [OperationalEntityId] = @OperationalEntityId ");//06
            if (whereClauses.Any())
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})";
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByDiagnosticSessionIdQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["DiagnosticSessionId"] = value; //06
                      whereClauses.Add($" [DiagnosticSessionId] = @DiagnosticSessionId ");//06
            if (whereClauses.Any())
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})";
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByDiagnosticPolicyRevisionQuery(string value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["DiagnosticPolicyRevision"] = value; //06
                      whereClauses.Add($" [DiagnosticPolicyRevision] = @DiagnosticPolicyRevision ");//06
            if (whereClauses.Any())
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})";
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel FirstByDiagnosticStartedAtUtcQuery(DateTime value , bool TakeOffTenantID = false)
        {
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;
            this.Query = $"SELECT [Id], [MessageId], [Type], [EntityType], [EntityId], [CorrelationId], [Payload], [Status], [TransportType], [TransportData], [CreatedAt], [SentAt], [RetryCount], [LastError], [ProcessingAt], [NextAttemptAt], [RootOperationId], [OperationId], [ExecutionId], [CausationId], [SagaId], [SagaStepId], [ProcessingScope], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [DiagnosticSessionId], [DiagnosticPolicyRevision], [DiagnosticStartedAtUtc] FROM [yOutbox] ";
 dict["ProcessingScope"] = _executionContext.ProcessingScope;
 whereClauses.Add($"[ProcessingScope] = @ProcessingScope");
if (!TakeOffTenantID)  dict["TenantID"] = _executionContext.TenantID;
if (!TakeOffTenantID)  whereClauses.Add($"[TenantID] = @TenantID");
 dict["Deleted"] = 0;
 whereClauses.Add($"[Deleted] = @Deleted");
                      dict["DiagnosticStartedAtUtc"] = value; //06
                      whereClauses.Add($" [DiagnosticStartedAtUtc] = @DiagnosticStartedAtUtc ");//06
            if (whereClauses.Any()) 
            this.Query += $" WHERE ({string.Join(" AND ", whereClauses)})"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, parameters);
        }
        public QueryModel yOutboxProximaPendenteQuery(Command.Read.yOutboxProximaPendenteCommand Command , bool TakeOffTenantID = false)
        {
            this.Query = "SELECT t0.Id, t0.Type, t0.Payload FROM yOutbox t0";
            var whereClauses = new List<string>();
            dynamic parameters = new ExpandoObject();
            var dict = (IDictionary<string, object>)parameters;

                dict["Status_1"] = 0;
                whereClauses.Add("t0.Status = @Status_1");//07

            dict["Deleted"] = 0;
            if (!TakeOffTenantID) dict["TenantID"] = _executionContext.TenantID;

            if (!TakeOffTenantID) whereClauses.Add("t0.TenantID = @TenantID");
            whereClauses.Add("t0.Deleted = @Deleted");

            if (whereClauses.Any()) this.Query += $" WHERE {string.Join(" AND ", whereClauses)}";
            int page = Command.Paginacao?.Page ?? 1;
            int pageSize = Command.Paginacao?.PageSize ?? 20;
            int offset = (page - 1) * pageSize;
            dict["Offset"] = offset;
            dict["PageSize"] = pageSize;
            Query += " ORDER BY Id OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY"; 
            this.Parameters = parameters;
            return new QueryModel(this.Query, this.Parameters);
        }
    }
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryReadMigration