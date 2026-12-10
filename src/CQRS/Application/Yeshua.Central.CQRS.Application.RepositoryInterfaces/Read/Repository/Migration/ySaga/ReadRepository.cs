// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationRepositoryInterfacesReadMigration
// </yeshua>

using Repositorio.Outputs;
using RepositoryInterfaces.Patterns.Command;
using RepositoryInterfaces.Patterns.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IRepository.Read
{
    public partial interface IySagaReadRepository
    {
        public DataPagination<ySagaDTO> getySaga(ICommandRead command , bool TakeOffTenantID = false);
        public IEnumerable<ySagaTenantIDDTO> getySagaReadFKTenantID(object command , bool TakeOffTenantID = false);
        public IEnumerable<ySagaUserIdDTO> getySagaReadFKUserId(object command , bool TakeOffTenantID = false);
        public bool ExistsById(int value , bool TakeOffTenantID = false);
        public bool ExistsByCorrelationId(string value , bool TakeOffTenantID = false);
        public bool ExistsByType(string value , bool TakeOffTenantID = false);
        public bool ExistsByStatus(int value , bool TakeOffTenantID = false);
        public bool ExistsByKeyCurrentStep(string value , bool TakeOffTenantID = false);
        public bool ExistsByCreatedAt(DateTime value , bool TakeOffTenantID = false);
        public bool ExistsByCompletedAt(DateTime value , bool TakeOffTenantID = false);
        public bool ExistsByEntityType(string value , bool TakeOffTenantID = false);
        public bool ExistsByEntityId(string value , bool TakeOffTenantID = false);
        public bool ExistsByNextExecutionAt(DateTime value , bool TakeOffTenantID = false);
        public bool ExistsByLockedAt(DateTime value , bool TakeOffTenantID = false);
        public bool ExistsByLockedBy(string value , bool TakeOffTenantID = false);
        public bool ExistsByRootOperationId(string value , bool TakeOffTenantID = false);
        public bool ExistsByOperationId(string value , bool TakeOffTenantID = false);
        public bool ExistsByExecutionId(string value , bool TakeOffTenantID = false);
        public bool ExistsByCausationId(string value , bool TakeOffTenantID = false);
        public bool ExistsByTenantID(int value , bool TakeOffTenantID = false);
        public bool ExistsByDeleted(bool value , bool TakeOffTenantID = false);
        public bool ExistsByChanged(DateTime value , bool TakeOffTenantID = false);
        public bool ExistsByUserId(int value , bool TakeOffTenantID = false);
        public bool ExistsByOperationalEntityId(string value , bool TakeOffTenantID = false);
        public bool ExistsByDiagnosticSessionId(string value , bool TakeOffTenantID = false);
        public bool ExistsByDiagnosticPolicyRevision(string value , bool TakeOffTenantID = false);
        public bool ExistsByDiagnosticStartedAtUtc(DateTime value , bool TakeOffTenantID = false);
        public ySagaDTO FirstById(int value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByCorrelationId(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByType(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByStatus(int value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByKeyCurrentStep(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByCreatedAt(DateTime value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByCompletedAt(DateTime value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByEntityType(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByEntityId(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByNextExecutionAt(DateTime value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByLockedAt(DateTime value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByLockedBy(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByRootOperationId(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByOperationId(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByExecutionId(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByCausationId(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByTenantID(int value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByDeleted(bool value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByChanged(DateTime value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByUserId(int value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByOperationalEntityId(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByDiagnosticSessionId(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByDiagnosticPolicyRevision(string value , bool TakeOffTenantID = false);
        public ySagaDTO FirstByDiagnosticStartedAtUtc(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllById(int value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByCorrelationId(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByType(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByStatus(int value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByKeyCurrentStep(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByCreatedAt(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByCompletedAt(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByEntityType(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByEntityId(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByNextExecutionAt(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByLockedAt(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByLockedBy(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByRootOperationId(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByOperationId(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByExecutionId(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByCausationId(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByTenantID(int value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByDeleted(bool value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByChanged(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByUserId(int value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByOperationalEntityId(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByDiagnosticSessionId(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByDiagnosticPolicyRevision(string value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> GetAllByDiagnosticStartedAtUtc(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<ySagaDTO> ClaimRunnableSagas(int limit, string lockedBy, DateTime lockedAt, DateTime nextExecutionAt);
        public RepositoryInterfaces.Patterns.Worker.WorkerQueueHealthSnapshot GetRunnableSagaHealth(RepositoryInterfaces.Patterns.Worker.WorkerQueueItemHealthThresholds thresholds);
        public IReadOnlyList<RepositoryInterfaces.Patterns.Worker.WorkerQueueSickItem> GetSickSagaItems(RepositoryInterfaces.Patterns.Worker.WorkerQueueItemHealthThresholds thresholds, int limit);
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationRepositoryInterfacesReadMigration
