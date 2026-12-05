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
    public class UpdateyInboxReceiver : ReciverBase<ICommand, IyInboxEntity>
    {
        private readonly IyInboxWriteRepository _repository;
        private readonly ILogger _logger;
        private readonly IDomainTrackingPolicy _domainTrackingPolicy;
        private readonly Aplication.Interfaces.Services.IExecutionContext _executionContext;

        public UpdateyInboxReceiver(
            IyInboxWriteRepository repository,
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

        protected override Task<State<IyInboxEntity>> ActionAsync(ICommand comand, CancellationToken cancellationToken = default)
        {
             if(comand is Command.Write.yInboxCrudCommand c) 
             {    
                 var trackingMask = _domainTrackingPolicy.GetMask("yInbox", "UpdateyInbox", null);
                 var hasExecutionIdentity = _executionContext.TryGetOperationalIdentity(out var executionIdentity);
                 using var domainTrackingExecutionScope = !hasExecutionIdentity && trackingMask != 0UL ? _executionContext.BeginOperationalExecution("Command.Write.yInboxCrudCommand") : null;
                 if (!hasExecutionIdentity && trackingMask != 0UL)
                     executionIdentity = _executionContext.OperationalIdentity;
                 var context = DomainOperationContext.Create(DomainOperation.Alteracao, DomainEntryPoint.Crud, "UpdateyInbox", _executionContext.TenantID, _executionContext.UserId, traceId: _executionContext.TraceId, receiverName: nameof(UpdateyInboxReceiver), commandName: "Command.Write.yInboxCrudCommand", rootOperationId: executionIdentity.RootOperationId, operationId: executionIdentity.OperationId, executionId: executionIdentity.ExecutionId, causationId: executionIdentity.CausationId);
                 var yinbox = new yInboxFactory(_logger, _domainTrackingPolicy).Create(context, c.Id, c.MessageId, c.Type, c.EntityType, c.EntityId, c.CorrelationId, c.Payload, c.Status, c.CreatedAt, c.RetryCount, c.LastError, c.ProcessingAt, c.NextAttemptAt, c.SagaId, c.SagaStepId, trackingMask: trackingMask);
                 yinbox.RootOperationId = hasExecutionIdentity ? executionIdentity.RootOperationId : c.RootOperationId;
                 yinbox.OperationId = hasExecutionIdentity ? executionIdentity.OperationId : c.OperationId;
                 yinbox.ExecutionId = hasExecutionIdentity ? executionIdentity.ExecutionId : c.ExecutionId;
                 yinbox.CausationId = hasExecutionIdentity ? executionIdentity.CausationId : c.CausationId;
                 yinbox.DiagnosticSessionId = c.DiagnosticSessionId;
                 yinbox.DiagnosticPolicyRevision = c.DiagnosticPolicyRevision;
                 yinbox.DiagnosticStartedAtUtc = c.DiagnosticStartedAtUtc;
                 System.Diagnostics.Activity.Current?.SetTag("yeshua.operational_entity_id", yinbox.OperationalEntityId);
                 var domainResult = yInboxDomainBehavior.Apply(yinbox, context);
                 if (!domainResult.IsValid)
                     return Task.FromResult(ValidationError(domainResult.Errors));

                 try
                 {
                     _repository.Update(yinbox);
                     return Task.FromResult(Success("OK", yinbox));
                 }
                 catch (Exception e)
                 {
                    return Task.FromResult(Error(e, yinbox));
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