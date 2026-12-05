// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeEntityMigration
// </yeshua>


                using System;
                using Dominio.TiposPrimitivos;
                using System.Collections.Generic;
                using System.Linq;
                using System.Text;
                using System.Threading.Tasks;

                namespace Dominio.Entitys
                {
                    public partial class ySagaStepEntity : IySagaStepEntity
{
    public int? Id { get; set; }
    public int SagaId { get; set; }
    public string StepKey { get; set; }
    public int IndexOrder { get; set; }
    public string CorrelationId { get; set; }
    public int Status { get; set; }
    public int ExecutionCount { get; set; }
    public DateTime? LastExecutionAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? ErrorMessage { get; set; }
    public string? Payload { get; set; }
    public int RetryCount { get; set; }
    public string? RootOperationId { get; set; }
    public string? OperationId { get; set; }
    public string? ExecutionId { get; set; }
    public string? CausationId { get; set; }
    public int? TenantID { get; set; }
    public bool? Deleted { get; set; }
    public DateTime? Changed { get; set; }
    public int? UserId { get; set; }
    public string OperationalEntityId { get; set; }
    public string? FailureNature { get; set; }
    public string? FailureTransience { get; set; }
    public string? FailureOrigin { get; set; }
    public bool? FailureRetryable { get; set; }
    public string? FailureCode { get; set; }
    public string? DiagnosticSessionId { get; set; }
    public string? DiagnosticPolicyRevision { get; set; }
    public DateTime? DiagnosticStartedAtUtc { get; set; }
    private List<string> _erroMensagem = new List<string>();
 internal ySagaStepEntity(int? id, int sagaid, string stepkey, int indexorder, string correlationid, int status, int executioncount, DateTime? lastexecutionat, DateTime? completedat, string? errormessage, string? payload, int retrycount ){
 Id = id; 
 SagaId = sagaid; 
 StepKey = stepkey; 
 IndexOrder = indexorder; 
 CorrelationId = correlationid; 
 Status = status; 
 ExecutionCount = executioncount; 
 LastExecutionAt = lastexecutionat.HasValue && lastexecutionat.Value < (new DateTime(1800, 1, 1)) ? DateTime.Now : lastexecutionat; 
 CompletedAt = completedat.HasValue && completedat.Value < (new DateTime(1800, 1, 1)) ? DateTime.Now : completedat; 
 ErrorMessage = errormessage; 
 Payload = payload; 
 RetryCount = retrycount; 
 RootOperationId = null; 
 OperationId = null; 
 ExecutionId = null; 
 CausationId = null; 
 Deleted = false; 
 Changed = DateTime.Now; 
 OperationalEntityId = Guid.NewGuid().ToString("N"); 
 FailureNature = null; 
 FailureTransience = null; 
 FailureOrigin = null; 
 FailureRetryable = null; 
 FailureCode = null; 
 DiagnosticSessionId = null;
 DiagnosticPolicyRevision = null;
 DiagnosticStartedAtUtc = null;
}
public bool isValidData()
{
_erroMensagem = new List<string>();
   if(string.IsNullOrEmpty(StepKey))
   this._erroMensagem.Add("Step Key deve ser informado.");
   if(string.IsNullOrEmpty(CorrelationId))
   this._erroMensagem.Add("CorrelationId deve ser informado.");
return _erroMensagem.Count() <= 0;
}

                        public bool isValidInsert() => isValidData();
                        public bool isValidUpdate() => isValidData();
                        public bool isValidDelete() => true;
                        public List<string> getErroMensagens() => _erroMensagem;
                
                }
            }//Dominio.Schemas.CQRS.SourceCodeEntityMigration