// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationCommandReceiversMigration
// </yeshua>

using Command.Patterns.Command;
using RepositoryInterfaces.Patterns.Command;
using Dominio.Behaviors;
using Dominio.Entitys;
using Dominio.Interfaces;
using Dominio.Patterns.Domain;
using IRepository.Write;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Command.Receivers.Write
{
    public class UpdateySagaReceiver : ReciverBase<ICommand, IySagaEntity>
    {
        private readonly IySagaWriteRepository _repository;
        private readonly ILogger _logger;
        private readonly IDomainTrackingPolicy _domainTrackingPolicy;
        private readonly Aplication.Interfaces.Services.IExecutionContext _executionContext;

        public UpdateySagaReceiver(
            IySagaWriteRepository repository,
            Dominio.Interfaces.ILogger logger,
            Dominio.Interfaces.IDomainTrackingPolicy domainTrackingPolicy,
            Aplication.Interfaces.Services.IExecutionContext context)
            : base(logger, context)
        {
            _repository = repository;
            _logger = logger;
            _domainTrackingPolicy = domainTrackingPolicy;
            _executionContext = context;
        }

        protected override Task<State<IySagaEntity>> ActionAsync(ICommand comand, CancellationToken cancellationToken = default)
        {
             if(comand is Command.Write.ySagaCrudCommand c) 
             {    
                 var trackingMask = _domainTrackingPolicy.GetMask("ySaga", "UpdateySaga", null);
                 var hasExecutionIdentity = _executionContext.TryGetOperationalIdentity(out var executionIdentity);
                 using var domainTrackingExecutionScope = !hasExecutionIdentity && trackingMask != 0UL ? _executionContext.BeginOperationalExecution("Command.Write.ySagaCrudCommand") : null;
                 if (!hasExecutionIdentity && trackingMask != 0UL)
                     executionIdentity = _executionContext.OperationalIdentity;
                 var context = DomainOperationContext.Create(DomainOperation.Alteracao, DomainEntryPoint.Crud, "UpdateySaga", _executionContext.TenantID, _executionContext.UserId, traceId: _executionContext.TraceId, receiverName: nameof(UpdateySagaReceiver), commandName: "Command.Write.ySagaCrudCommand", rootOperationId: executionIdentity.RootOperationId, operationId: executionIdentity.OperationId, executionId: executionIdentity.ExecutionId, causationId: executionIdentity.CausationId);
                 var ysaga = new ySagaFactory(_logger, _domainTrackingPolicy).Create(context, c.Id, c.CorrelationId, c.Type, c.Status, c.KeyCurrentStep, c.CreatedAt, c.CompletedAt, c.EntityType, c.EntityId, c.NextExecutionAt, c.LockedAt, c.LockedBy, trackingMask: trackingMask);
                 ysaga.RootOperationId = hasExecutionIdentity ? executionIdentity.RootOperationId : c.RootOperationId;
                 ysaga.OperationId = hasExecutionIdentity ? executionIdentity.OperationId : c.OperationId;
                 ysaga.ExecutionId = hasExecutionIdentity ? executionIdentity.ExecutionId : c.ExecutionId;
                 ysaga.CausationId = hasExecutionIdentity ? executionIdentity.CausationId : c.CausationId;
                 ysaga.DiagnosticSessionId = c.DiagnosticSessionId;
                 ysaga.DiagnosticPolicyRevision = c.DiagnosticPolicyRevision;
                 ysaga.DiagnosticStartedAtUtc = c.DiagnosticStartedAtUtc;
                 System.Diagnostics.Activity.Current?.SetTag("yeshua.operational_entity_id", ysaga.OperationalEntityId);
                 var domainResult = ySagaDomainBehavior.Apply(ysaga, context);
                 if (!domainResult.IsValid)
                     return Task.FromResult(ValidationError(domainResult.Errors));

                 try
                 {
                     _repository.Update(ysaga);
                     return Task.FromResult(Success("OK", ysaga));
                 }
                 catch (Exception e)
                 {
                    return Task.FromResult(Error(e, ysaga));
                 }
            }
            else 
            {
                 return Task.FromResult(Error("ErroConversao"));
            }
        }
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationCommandReceiversMigration