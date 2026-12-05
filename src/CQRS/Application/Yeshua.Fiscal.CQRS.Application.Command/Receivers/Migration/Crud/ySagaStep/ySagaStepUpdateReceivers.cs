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
    public class UpdateySagaStepReceiver : ReciverBase<ICommand, IySagaStepEntity>
    {
        private readonly IySagaStepWriteRepository _repository;
        private readonly ILogger _logger;
        private readonly IDomainTrackingPolicy _domainTrackingPolicy;
        private readonly Aplication.Interfaces.Services.IExecutionContext _executionContext;

        public UpdateySagaStepReceiver(
            IySagaStepWriteRepository repository,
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

        protected override Task<State<IySagaStepEntity>> ActionAsync(ICommand comand, CancellationToken cancellationToken = default)
        {
             if(comand is Command.Write.ySagaStepCrudCommand c) 
             {    
                 var trackingMask = _domainTrackingPolicy.GetMask("ySagaStep", "UpdateySagaStep", null);
                 var hasExecutionIdentity = _executionContext.TryGetOperationalIdentity(out var executionIdentity);
                 using var domainTrackingExecutionScope = !hasExecutionIdentity && trackingMask != 0UL ? _executionContext.BeginOperationalExecution("Command.Write.ySagaStepCrudCommand") : null;
                 if (!hasExecutionIdentity && trackingMask != 0UL)
                     executionIdentity = _executionContext.OperationalIdentity;
                 var context = DomainOperationContext.Create(DomainOperation.Alteracao, DomainEntryPoint.Crud, "UpdateySagaStep", _executionContext.TenantID, _executionContext.UserId, traceId: _executionContext.TraceId, receiverName: nameof(UpdateySagaStepReceiver), commandName: "Command.Write.ySagaStepCrudCommand", rootOperationId: executionIdentity.RootOperationId, operationId: executionIdentity.OperationId, executionId: executionIdentity.ExecutionId, causationId: executionIdentity.CausationId);
                 var ysagastep = new ySagaStepFactory(_logger, _domainTrackingPolicy).Create(context, c.Id, c.SagaId, c.StepKey, c.IndexOrder, c.CorrelationId, c.Status, c.ExecutionCount, c.LastExecutionAt, c.CompletedAt, c.ErrorMessage, c.Payload, c.RetryCount, trackingMask: trackingMask);
                 ysagastep.RootOperationId = hasExecutionIdentity ? executionIdentity.RootOperationId : c.RootOperationId;
                 ysagastep.OperationId = hasExecutionIdentity ? executionIdentity.OperationId : c.OperationId;
                 ysagastep.ExecutionId = hasExecutionIdentity ? executionIdentity.ExecutionId : c.ExecutionId;
                 ysagastep.CausationId = hasExecutionIdentity ? executionIdentity.CausationId : c.CausationId;
                 ysagastep.FailureNature = c.FailureNature;
                 ysagastep.FailureTransience = c.FailureTransience;
                 ysagastep.FailureOrigin = c.FailureOrigin;
                 ysagastep.FailureRetryable = c.FailureRetryable;
                 ysagastep.FailureCode = c.FailureCode;
                 ysagastep.DiagnosticSessionId = c.DiagnosticSessionId;
                 ysagastep.DiagnosticPolicyRevision = c.DiagnosticPolicyRevision;
                 ysagastep.DiagnosticStartedAtUtc = c.DiagnosticStartedAtUtc;
                 System.Diagnostics.Activity.Current?.SetTag("yeshua.operational_entity_id", ysagastep.OperationalEntityId);
                 var domainResult = ySagaStepDomainBehavior.Apply(ysagastep, context);
                 if (!domainResult.IsValid)
                     return Task.FromResult(ValidationError(domainResult.Errors));

                 try
                 {
                     _repository.Update(ysagastep);
                     return Task.FromResult(Success("OK", ysagastep));
                 }
                 catch (Exception e)
                 {
                    return Task.FromResult(Error(e, ysagastep));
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