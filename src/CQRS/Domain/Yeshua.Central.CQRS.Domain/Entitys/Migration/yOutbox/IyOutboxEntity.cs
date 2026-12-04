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
                    public interface IyOutboxEntity
{
    int? Id { get; set; }
    string? MessageId { get; set; }
    string Type { get; set; }
    string? EntityType { get; set; }
    string? EntityId { get; set; }
    string? CorrelationId { get; set; }
    string Payload { get; set; }
    int Status { get; set; }
    int TransportType { get; set; }
    string? TransportData { get; set; }
    DateTime CreatedAt { get; set; }
    DateTime? SentAt { get; set; }
    int RetryCount { get; set; }
    string? LastError { get; set; }
    DateTime? ProcessingAt { get; set; }
    DateTime? NextAttemptAt { get; set; }
    string? RootOperationId { get; set; }
    string? OperationId { get; set; }
    string? ExecutionId { get; set; }
    string? CausationId { get; set; }
    int? SagaId { get; set; }
    int? SagaStepId { get; set; }
    string ProcessingScope { get; }
    int? TenantID { get; set; }
    bool? Deleted { get; set; }
    DateTime? Changed { get; set; }
    int? UserId { get; set; }
    string OperationalEntityId { get; }
    string? DiagnosticSessionId { get; set; }
    string? DiagnosticPolicyRevision { get; set; }
    DateTime? DiagnosticStartedAtUtc { get; set; }
    
                    bool isValidInsert();
                    bool isValidUpdate();
                    bool isValidDelete();
                    List<string> getErroMensagens();
                

                }
            }//Dominio.Schemas.CQRS.SourceCodeEntityMigration