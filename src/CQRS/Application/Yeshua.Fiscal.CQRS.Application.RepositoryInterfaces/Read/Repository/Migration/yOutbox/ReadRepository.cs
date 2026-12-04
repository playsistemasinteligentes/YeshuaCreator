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
    public partial interface IyOutboxReadRepository
    {
        public DataPagination<yOutboxDTO> getyOutbox(ICommandRead command , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxSagaIdDTO> getyOutboxReadFKSagaId(object command , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxSagaStepIdDTO> getyOutboxReadFKSagaStepId(object command , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxTenantIDDTO> getyOutboxReadFKTenantID(object command , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxUserIdDTO> getyOutboxReadFKUserId(object command , bool TakeOffTenantID = false);
        public bool ExistsById(int value , bool TakeOffTenantID = false);
        public bool ExistsByMessageId(string value , bool TakeOffTenantID = false);
        public bool ExistsByType(string value , bool TakeOffTenantID = false);
        public bool ExistsByEntityType(string value , bool TakeOffTenantID = false);
        public bool ExistsByEntityId(string value , bool TakeOffTenantID = false);
        public bool ExistsByCorrelationId(string value , bool TakeOffTenantID = false);
        public bool ExistsByPayload(string value , bool TakeOffTenantID = false);
        public bool ExistsByStatus(int value , bool TakeOffTenantID = false);
        public bool ExistsByTransportType(int value , bool TakeOffTenantID = false);
        public bool ExistsByTransportData(string value , bool TakeOffTenantID = false);
        public bool ExistsByCreatedAt(DateTime value , bool TakeOffTenantID = false);
        public bool ExistsBySentAt(DateTime value , bool TakeOffTenantID = false);
        public bool ExistsByRetryCount(int value , bool TakeOffTenantID = false);
        public bool ExistsByLastError(string value , bool TakeOffTenantID = false);
        public bool ExistsByProcessingAt(DateTime value , bool TakeOffTenantID = false);
        public bool ExistsByNextAttemptAt(DateTime value , bool TakeOffTenantID = false);
        public bool ExistsByRootOperationId(string value , bool TakeOffTenantID = false);
        public bool ExistsByOperationId(string value , bool TakeOffTenantID = false);
        public bool ExistsByExecutionId(string value , bool TakeOffTenantID = false);
        public bool ExistsByCausationId(string value , bool TakeOffTenantID = false);
        public bool ExistsBySagaId(int value , bool TakeOffTenantID = false);
        public bool ExistsBySagaStepId(int value , bool TakeOffTenantID = false);
        public bool ExistsByTenantID(int value , bool TakeOffTenantID = false);
        public bool ExistsByDeleted(bool value , bool TakeOffTenantID = false);
        public bool ExistsByChanged(DateTime value , bool TakeOffTenantID = false);
        public bool ExistsByUserId(int value , bool TakeOffTenantID = false);
        public bool ExistsByOperationalEntityId(string value , bool TakeOffTenantID = false);
        public bool ExistsByDiagnosticSessionId(string value , bool TakeOffTenantID = false);
        public bool ExistsByDiagnosticPolicyRevision(string value , bool TakeOffTenantID = false);
        public bool ExistsByDiagnosticStartedAtUtc(DateTime value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstById(int value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByMessageId(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByType(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByEntityType(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByEntityId(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByCorrelationId(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByPayload(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByStatus(int value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByTransportType(int value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByTransportData(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByCreatedAt(DateTime value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstBySentAt(DateTime value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByRetryCount(int value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByLastError(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByProcessingAt(DateTime value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByNextAttemptAt(DateTime value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByRootOperationId(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByOperationId(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByExecutionId(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByCausationId(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstBySagaId(int value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstBySagaStepId(int value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByTenantID(int value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByDeleted(bool value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByChanged(DateTime value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByUserId(int value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByOperationalEntityId(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByDiagnosticSessionId(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByDiagnosticPolicyRevision(string value , bool TakeOffTenantID = false);
        public yOutboxDTO FirstByDiagnosticStartedAtUtc(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllById(int value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByMessageId(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByType(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByEntityType(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByEntityId(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByCorrelationId(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByPayload(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByStatus(int value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByTransportType(int value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByTransportData(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByCreatedAt(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllBySentAt(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByRetryCount(int value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByLastError(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByProcessingAt(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByNextAttemptAt(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByRootOperationId(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByOperationId(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByExecutionId(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByCausationId(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllBySagaId(int value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllBySagaStepId(int value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByTenantID(int value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByDeleted(bool value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByChanged(DateTime value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByUserId(int value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByOperationalEntityId(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByDiagnosticSessionId(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByDiagnosticPolicyRevision(string value , bool TakeOffTenantID = false);
        public IEnumerable<yOutboxDTO> GetAllByDiagnosticStartedAtUtc(DateTime value , bool TakeOffTenantID = false);
        public DataPagination<yOutboxStandardDTO> GetyOutboxProximaPendente(ICommandRead command , bool TakeOffTenantID = false);
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationRepositoryInterfacesReadMigration