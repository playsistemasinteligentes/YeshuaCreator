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
    public class UpdateyOutboxReceiver : ReciverBase<ICommand, IyOutboxEntity>
    {
        private readonly IyOutboxWriteRepository _repository;
        private readonly ILogger _logger;
        private readonly IDomainTrackingPolicy _domainTrackingPolicy;
        private readonly Aplication.Interfaces.Services.IExecutionContext _executionContext;

        public UpdateyOutboxReceiver(
            IyOutboxWriteRepository repository,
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

        protected override Task<State<IyOutboxEntity>> ActionAsync(ICommand comand, CancellationToken cancellationToken = default)
        {
             if(comand is Command.Write.yOutboxCrudCommand c) 
             {    
                 var trackingMask = _domainTrackingPolicy.GetMask("yOutbox", "UpdateyOutbox", null);
                 var hasExecutionIdentity = _executionContext.TryGetOperationalIdentity(out var executionIdentity);
                 using var domainTrackingExecutionScope = !hasExecutionIdentity && trackingMask != 0UL ? _executionContext.BeginOperationalExecution("Command.Write.yOutboxCrudCommand") : null;
                 if (!hasExecutionIdentity && trackingMask != 0UL)
                     executionIdentity = _executionContext.OperationalIdentity;
                 var context = DomainOperationContext.Create(DomainOperation.Alteracao, DomainEntryPoint.Crud, "UpdateyOutbox", _executionContext.TenantID, _executionContext.UserId, traceId: _executionContext.TraceId, receiverName: nameof(UpdateyOutboxReceiver), commandName: "Command.Write.yOutboxCrudCommand", rootOperationId: executionIdentity.RootOperationId, operationId: executionIdentity.OperationId, executionId: executionIdentity.ExecutionId, causationId: executionIdentity.CausationId);
                 var youtbox = new yOutboxFactory(_logger, _domainTrackingPolicy).Create(context, c.Id, c.MessageId, c.Type, c.EntityType, c.EntityId, c.CorrelationId, c.Payload, c.Status, c.TransportType, c.TransportData, c.CreatedAt, c.SentAt, c.RetryCount, c.LastError, c.ProcessingAt, c.NextAttemptAt, c.SagaId, c.SagaStepId, trackingMask: trackingMask);
                 youtbox.RootOperationId = hasExecutionIdentity ? executionIdentity.RootOperationId : c.RootOperationId;
                 youtbox.OperationId = hasExecutionIdentity ? executionIdentity.OperationId : c.OperationId;
                 youtbox.ExecutionId = hasExecutionIdentity ? executionIdentity.ExecutionId : c.ExecutionId;
                 youtbox.CausationId = hasExecutionIdentity ? executionIdentity.CausationId : c.CausationId;
                 youtbox.DiagnosticSessionId = c.DiagnosticSessionId;
                 youtbox.DiagnosticPolicyRevision = c.DiagnosticPolicyRevision;
                 youtbox.DiagnosticStartedAtUtc = c.DiagnosticStartedAtUtc;
                 System.Diagnostics.Activity.Current?.SetTag("yeshua.operational_entity_id", youtbox.OperationalEntityId);
                 var domainResult = yOutboxDomainBehavior.Apply(youtbox, context);
                 if (!domainResult.IsValid)
                     return Task.FromResult(ValidationError(domainResult.Errors));

                 try
                 {
                     _repository.Update(youtbox);
                     return Task.FromResult(Success("OK", youtbox));
                 }
                 catch (Exception e)
                 {
                    return Task.FromResult(Error(e, youtbox));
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