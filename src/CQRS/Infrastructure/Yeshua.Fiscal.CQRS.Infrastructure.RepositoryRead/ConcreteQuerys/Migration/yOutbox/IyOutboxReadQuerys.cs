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
namespace IQuery.Read
{
    public interface IyOutboxQueryRead 
    {
        public QueryModel yOutboxQuery(Command.Read.yOutboxReadCommand Command , bool TakeOffTenantID = false);
        public QueryModel yOutboxSagaIdQuery(Command.Patterns.Command.SearchFKCommand Command , bool TakeOffTenantID = false);
        public QueryModel yOutboxSagaStepIdQuery(Command.Patterns.Command.SearchFKCommand Command , bool TakeOffTenantID = false);
        public QueryModel yOutboxTenantIDQuery(Command.Patterns.Command.SearchFKCommand Command , bool TakeOffTenantID = false);
        public QueryModel yOutboxUserIdQuery(Command.Patterns.Command.SearchFKCommand Command , bool TakeOffTenantID = false);
        public QueryModel ExistsByIdQuery(int value , bool TakeOffTenantID = false);
        public QueryModel ExistsByMessageIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByTypeQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByEntityTypeQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByEntityIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByCorrelationIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByPayloadQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByStatusQuery(int value , bool TakeOffTenantID = false);
        public QueryModel ExistsByTransportTypeQuery(int value , bool TakeOffTenantID = false);
        public QueryModel ExistsByTransportDataQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByCreatedAtQuery(DateTime value , bool TakeOffTenantID = false);
        public QueryModel ExistsBySentAtQuery(DateTime value , bool TakeOffTenantID = false);
        public QueryModel ExistsByRetryCountQuery(int value , bool TakeOffTenantID = false);
        public QueryModel ExistsByLastErrorQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByProcessingAtQuery(DateTime value , bool TakeOffTenantID = false);
        public QueryModel ExistsByNextAttemptAtQuery(DateTime value , bool TakeOffTenantID = false);
        public QueryModel ExistsByRootOperationIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByOperationIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByExecutionIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByCausationIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsBySagaIdQuery(int value , bool TakeOffTenantID = false);
        public QueryModel ExistsBySagaStepIdQuery(int value , bool TakeOffTenantID = false);
        public QueryModel ExistsByTenantIDQuery(int value , bool TakeOffTenantID = false);
        public QueryModel ExistsByDeletedQuery(bool value , bool TakeOffTenantID = false);
        public QueryModel ExistsByChangedQuery(DateTime value , bool TakeOffTenantID = false);
        public QueryModel ExistsByUserIdQuery(int value , bool TakeOffTenantID = false);
        public QueryModel ExistsByOperationalEntityIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByDiagnosticSessionIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByDiagnosticPolicyRevisionQuery(string value , bool TakeOffTenantID = false);
        public QueryModel ExistsByDiagnosticStartedAtUtcQuery(DateTime value , bool TakeOffTenantID = false);
        public QueryModel FirstByIdQuery(int value , bool TakeOffTenantID = false);
        public QueryModel FirstByMessageIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByTypeQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByEntityTypeQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByEntityIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByCorrelationIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByPayloadQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByStatusQuery(int value , bool TakeOffTenantID = false);
        public QueryModel FirstByTransportTypeQuery(int value , bool TakeOffTenantID = false);
        public QueryModel FirstByTransportDataQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByCreatedAtQuery(DateTime value , bool TakeOffTenantID = false);
        public QueryModel FirstBySentAtQuery(DateTime value , bool TakeOffTenantID = false);
        public QueryModel FirstByRetryCountQuery(int value , bool TakeOffTenantID = false);
        public QueryModel FirstByLastErrorQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByProcessingAtQuery(DateTime value , bool TakeOffTenantID = false);
        public QueryModel FirstByNextAttemptAtQuery(DateTime value , bool TakeOffTenantID = false);
        public QueryModel FirstByRootOperationIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByOperationIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByExecutionIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByCausationIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstBySagaIdQuery(int value , bool TakeOffTenantID = false);
        public QueryModel FirstBySagaStepIdQuery(int value , bool TakeOffTenantID = false);
        public QueryModel FirstByTenantIDQuery(int value , bool TakeOffTenantID = false);
        public QueryModel FirstByDeletedQuery(bool value , bool TakeOffTenantID = false);
        public QueryModel FirstByChangedQuery(DateTime value , bool TakeOffTenantID = false);
        public QueryModel FirstByUserIdQuery(int value , bool TakeOffTenantID = false);
        public QueryModel FirstByOperationalEntityIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByDiagnosticSessionIdQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByDiagnosticPolicyRevisionQuery(string value , bool TakeOffTenantID = false);
        public QueryModel FirstByDiagnosticStartedAtUtcQuery(DateTime value , bool TakeOffTenantID = false);
    public QueryModel yOutboxProximaPendenteQuery(Command.Read.yOutboxProximaPendenteCommand Command , bool TakeOffTenantID = false);
    }
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryReadMigration