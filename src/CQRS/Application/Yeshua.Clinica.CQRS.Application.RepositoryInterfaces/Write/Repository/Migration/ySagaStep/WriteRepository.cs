// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationRepositoryInterfacesWriteMigration
// </yeshua>

using Dominio.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IRepository.Write
{
    public partial interface IySagaStepWriteRepository
    {
        void Insert(IySagaStepEntity ysagastep);
        void Update(IySagaStepEntity ysagastep);
        void Delete(IySagaStepEntity ysagastep);
        void UpdateSagaId(int id, int value);
        void UpdateStepKey(int id, string value);
        void UpdateIndexOrder(int id, int value);
        void UpdateCorrelationId(int id, string value);
        void UpdateStatus(int id, int value);
        void UpdateExecutionCount(int id, int value);
        void UpdateLastExecutionAt(int id, DateTime value);
        void UpdateCompletedAt(int id, DateTime value);
        void UpdateErrorMessage(int id, string value);
        void UpdatePayload(int id, string value);
        void UpdateRetryCount(int id, int value);
        void UpdateRootOperationId(int id, string value);
        void UpdateOperationId(int id, string value);
        void UpdateExecutionId(int id, string value);
        void UpdateCausationId(int id, string value);
        void UpdateTenantID(int id, int value);
        void UpdateDeleted(int id, bool value);
        void UpdateChanged(int id, DateTime value);
        void UpdateUserId(int id, int value);
        void UpdateOperationalEntityId(int id, string value);
        void UpdateFailureNature(int id, string value);
        void UpdateFailureTransience(int id, string value);
        void UpdateFailureOrigin(int id, string value);
        void UpdateFailureRetryable(int id, bool value);
        void UpdateFailureCode(int id, string value);
        void UpdateDiagnosticSessionId(int id, string value);
        void UpdateDiagnosticPolicyRevision(int id, string value);
        void UpdateDiagnosticStartedAtUtc(int id, DateTime value);
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationRepositoryInterfacesWriteMigration