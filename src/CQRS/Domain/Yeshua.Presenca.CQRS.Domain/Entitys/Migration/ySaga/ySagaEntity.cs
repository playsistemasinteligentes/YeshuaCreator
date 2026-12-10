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
                    public partial class ySagaEntity : IySagaEntity
{
    public int? Id { get; set; }
    public string CorrelationId { get; set; }
    public string Type { get; set; }
    public int Status { get; set; }
    public string? KeyCurrentStep { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? EntityType { get; set; }
    public string? EntityId { get; set; }
    public DateTime? NextExecutionAt { get; set; }
    public DateTime? LockedAt { get; set; }
    public string? LockedBy { get; set; }
    public string? RootOperationId { get; set; }
    public string? OperationId { get; set; }
    public string? ExecutionId { get; set; }
    public string? CausationId { get; set; }
    public string ProcessingScope { get; set; }
    public int? TenantID { get; set; }
    public bool? Deleted { get; set; }
    public DateTime? Changed { get; set; }
    public int? UserId { get; set; }
    public string OperationalEntityId { get; set; }
    public string? DiagnosticSessionId { get; set; }
    public string? DiagnosticPolicyRevision { get; set; }
    public DateTime? DiagnosticStartedAtUtc { get; set; }
    private List<string> _erroMensagem = new List<string>();
 internal ySagaEntity(int? id, string correlationid, string type, int status, string? keycurrentstep, DateTime createdat, DateTime? completedat, string? entitytype, string? entityid, DateTime? nextexecutionat, DateTime? lockedat, string? lockedby ){
 Id = id; 
 CorrelationId = correlationid; 
 Type = type; 
 Status = status; 
 KeyCurrentStep = keycurrentstep; 
 CreatedAt = (createdat < (new DateTime(1800, 1, 1))) ? DateTime.Now : createdat; 
 CompletedAt = completedat.HasValue && completedat.Value < (new DateTime(1800, 1, 1)) ? DateTime.Now : completedat; 
 EntityType = entitytype; 
 EntityId = entityid; 
 NextExecutionAt = nextexecutionat.HasValue && nextexecutionat.Value < (new DateTime(1800, 1, 1)) ? DateTime.Now : nextexecutionat; 
 LockedAt = lockedat.HasValue && lockedat.Value < (new DateTime(1800, 1, 1)) ? DateTime.Now : lockedat; 
 LockedBy = lockedby; 
 RootOperationId = null; 
 OperationId = null; 
 ExecutionId = null; 
 CausationId = null; 
 Deleted = false; 
 Changed = DateTime.Now; 
 OperationalEntityId = Guid.NewGuid().ToString("N"); 
 DiagnosticSessionId = null;
 DiagnosticPolicyRevision = null;
 DiagnosticStartedAtUtc = null;
}
public bool isValidData()
{
_erroMensagem = new List<string>();
   if(string.IsNullOrEmpty(CorrelationId))
   this._erroMensagem.Add("CorrelationId deve ser informado.");
   if(string.IsNullOrEmpty(Type))
   this._erroMensagem.Add("Type deve ser informado.");
   if(CreatedAt < (new DateTime(1800, 1, 1)))
   this._erroMensagem.Add("Criado em deve ser informado.");
return _erroMensagem.Count() <= 0;
}

                        public bool isValidInsert() => isValidData();
                        public bool isValidUpdate() => isValidData();
                        public bool isValidDelete() => true;
                        public List<string> getErroMensagens() => _erroMensagem;
                
                }
            }//Dominio.Schemas.CQRS.SourceCodeEntityMigration