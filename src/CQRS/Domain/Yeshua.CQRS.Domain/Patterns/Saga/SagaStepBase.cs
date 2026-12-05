using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Operational;

namespace Dominio.Patterns.Saga
{
    public abstract class SagaStepBase
    {
        // 🔥 persistência
        public int Id { get; set; }
        public int SagaId { get; set; }
        public string Key { get; protected set; }
        public int Order { get; protected set; }
        public SagaStepStatus Status { get; protected set; }
        public DateTime? CompletedAt { get; protected set; }
        public string ErrorMessage { get; protected set; }
        public OperationalFailureNature? FailureNature { get; private set; }
        public OperationalFailureTransience? FailureTransience { get; private set; }
        public OperationalFailureOrigin? FailureOrigin { get; private set; }
        public bool? FailureRetryable { get; private set; }
        public string? FailureCode { get; private set; }
        public string Payload { get; protected set; }

        public int ExecutionCount { get; protected set; }
        public DateTime? LastExecutionAt { get; protected set; }
        public DateTime? NextExecutionAt { get; protected set; }
        public int RetryCount { get; protected set; } = 0;
        public int MaxRetries { get; protected set; } = 3;

        public string CorrelationId { get; protected set; } = Guid.NewGuid().ToString();
        public string? RootOperationId { get; private set; }
        public string? OperationId { get; private set; }
        public string? ExecutionId { get; private set; }
        public string? CausationId { get; private set; }
        public DiagnosticRequest? Diagnostic { get; private set; }
        public void SetDiagnosticIdentity(DiagnosticRequest diagnostic)
        {
            if (Diagnostic == diagnostic) return;
            Diagnostic = diagnostic;
            MarkDirty();
        }

        public void HydrateDiagnosticIdentity(string? session, string? revision, DateTime? started)
            => Diagnostic = DiagnosticRequest.FromFields(session, revision, started);

        public bool IsNew { get; private set; } = true;
        public bool IsDirty { get; private set; } = false;



        protected SagaStepBase(string key)
        {
            Key = key;
            Status = SagaStepStatus.Created;
            IsDirty = true; // novo já nasce dirty
        }

        public void SetOrder(int order)
        {
            Order = order;
        }
        private void MarkDirty()
        {
            IsDirty = true;
        }

        public void SetInProgress()
        {
            Status = SagaStepStatus.InProgress;
            LastExecutionAt = DateTime.UtcNow;
            ExecutionCount++;
            MarkDirty();
        }
        // 🔥 async flow
        public void SetWaiting()
        {
            Status = SagaStepStatus.WaitingResponse;
            MarkDirty();
        }
        public void SetWaitingForUsageRight()
        {
            Status = SagaStepStatus.WaitingUsageRight;
            NextExecutionAt = null;
            MarkDirty();
        }
        public void SetPayload(string payload)
        {
            Payload = payload;
            MarkDirty();
        }

        public void SetCompleted()
        {
            Status = SagaStepStatus.Completed;
            CompletedAt = DateTime.UtcNow;
            MarkDirty();
        }

        public void SetPendingApply()
        {
            Status = SagaStepStatus.PendingApply;
            MarkDirty();
        }

        public void SetFailed(
            string menssage,
            OperationalFailureClassification? classification = null)
        {
            Status = SagaStepStatus.Failed;
            ErrorMessage = menssage;
            if (classification.HasValue)
                SetFailureClassification(classification.Value);
            MarkDirty();
        }

        public void SetFailureClassification(OperationalFailureClassification classification)
        {
            FailureNature = classification.Nature;
            FailureTransience = classification.Transience;
            FailureOrigin = classification.Origin;
            FailureRetryable = classification.Retryable;
            FailureCode = classification.StableCode;
            MarkDirty();
        }

        public void ClearDirty()
        {
            IsDirty = false;
        }
        public void MarkPersisted()
        {
            IsNew = false;
            IsDirty = false;
        }
        public void SetPending(DateTime? nextExecution = null)
        {
            Status = SagaStepStatus.Pending;
            NextExecutionAt = nextExecution;
            MarkDirty();
        }
        public void IncrementRetry()
        {
            RetryCount++;
        }
        public void SetOperationalIdentity(
            string? rootOperationId,
            string? operationId,
            string? executionId,
            string? causationId)
        {
            RootOperationId = rootOperationId;
            OperationId = operationId;
            ExecutionId = executionId;
            CausationId = causationId;
            Diagnostic = DiagnosticExecution.Propagate(Diagnostic);
            MarkDirty();
        }
        public void Hydrate(
            int id,
            int status,
            string correlationId,
            DateTime? completedAt,
            int retryCount,
            string payload,
            string? rootOperationId = null,
            string? operationId = null,
            string? executionId = null,
            string? causationId = null,
            int executionCount = 0,
            DateTime? lastExecutionAt = null,
            string? errorMessage = null,
            string? failureNature = null,
            string? failureTransience = null,
            string? failureOrigin = null,
            bool? failureRetryable = null,
            string? failureCode = null)
        {
            Id = id;
            Status = (SagaStepStatus)status;
            CorrelationId = correlationId;
            CompletedAt = completedAt;
            RetryCount = retryCount;
            ExecutionCount = executionCount;
            LastExecutionAt = lastExecutionAt;
            ErrorMessage = errorMessage ?? string.Empty;
            FailureNature = ParseEnum<OperationalFailureNature>(failureNature);
            FailureTransience = ParseEnum<OperationalFailureTransience>(failureTransience);
            FailureOrigin = ParseEnum<OperationalFailureOrigin>(failureOrigin);
            FailureRetryable = failureRetryable;
            FailureCode = failureCode;
            //NextExecutionAt = nextExecutionAt;
            Payload = payload;
            RootOperationId = rootOperationId;
            OperationId = operationId;
            ExecutionId = executionId;
            CausationId = causationId;
            IsNew = false;
            IsDirty = false;
        }
        public bool CanRetry() => RetryCount < MaxRetries;

        private static TEnum? ParseEnum<TEnum>(string? value)
            where TEnum : struct, Enum =>
            Enum.TryParse<TEnum>(value, ignoreCase: true, out var parsed)
                ? parsed
                : null;
    }
}
