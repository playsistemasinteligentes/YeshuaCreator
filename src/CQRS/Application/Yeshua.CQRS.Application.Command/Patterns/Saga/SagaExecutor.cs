using Command.Interfaces;
using Dominio.Interfaces;
using Dominio.Operational;
using Dominio.Patterns.Saga;
using RepositoryInterfaces.Patterns.Saga;
using System;
using System.Diagnostics;
using System.Linq;

namespace Command.Patterns
{
    public class SagaExecutor : ISagaExecutor
    {
        private readonly ILogger _logger;
        private readonly RepositoryInterfaces.Commercial.IUsageRightsRepository? _usageRights;

        public SagaExecutor(ILogger logger, RepositoryInterfaces.Commercial.IUsageRightsRepository? usageRights = null)
        {
            _logger = logger;
            _usageRights = usageRights;
        }

        public void Execute(SagaBase saga, ISagaHandlerResolver resolver)
        {
            saga.BeginExecutionAttempt();
            var step = saga.GetCurrent();

            if (step == null)
                return;

            if (step.Status == SagaStepStatus.Pending && step.NextExecutionAt > DateTime.UtcNow)
                return;

            var handlers = resolver.GetHandlers();

            if (!handlers.TryGetValue(step.Key, out var handler))
                throw new Exception($"Handler não encontrado: {step.Key}");

            if (step.Status is SagaStepStatus.Pending or SagaStepStatus.PendingApply &&
                DiagnosticExecution.Current is { } diagnostic)
            {
                saga.SetDiagnosticIdentity(diagnostic.Request);
                step.SetDiagnosticIdentity(diagnostic.Request);
            }

            var telemetry = _logger.Evaluate(
                "Saga",
                saga.Type,
                step.Key,
                saga.CorrelationId.ToString("D"),
                step.OperationId ?? saga.OperationId ?? step.Key);
            var startedTimestamp = telemetry.Enabled ? Stopwatch.GetTimestamp() : 0;
            var attempt = step.Status == SagaStepStatus.Pending
                ? step.ExecutionCount + 1
                : Math.Max(1, step.ExecutionCount);
            var executionIdentity = telemetry.Enabled
                ? CreateExecutionIdentity(saga, step, attempt)
                : default;
            using var activity = telemetry.Enabled
                ? OperationalActivity.Source.StartActivity(
                    $"{saga.Type}.{step.Key}",
                    ActivityKind.Internal)
                : null;
            activity?.SetTag("yeshua.component", "Saga");
            activity?.SetTag("yeshua.saga", saga.Type);
            activity?.SetTag("yeshua.saga.step", step.Key);
            activity?.SetTag("yeshua.item.type", "saga");
            activity?.SetTag("yeshua.item.reference", saga.CorrelationId.ToString("D"));
            OperationalActivity.SetIdentity(activity, executionIdentity);
            OperationalActivity.SetDiagnosticSession(activity, telemetry.DiagnosticSessionId);

            try
            {
                // 🔒 não faz nada
                if (step.Status is SagaStepStatus.WaitingResponse or SagaStepStatus.WaitingUsageRight)
                    return;

                // ▶ EXECUTA
                if (step.Status == SagaStepStatus.Pending)
                {
                    var sagaStarting = step.Order == 1 && step.ExecutionCount == 0;

                    if (!string.IsNullOrEmpty(handler.UsageResourceKey))
                    {
                        if (_usageRights is null)
                            throw new SagaStepExecutionException("Controle de direito de uso indisponivel.", retryable: false,
                                nature: OperationalFailureNature.Technical, stableCode: "USAGE_CONTROL_UNAVAILABLE");
                        if (!_usageRights.Reserve(handler.UsageResourceKey, step.CorrelationId, handler.UsageUnits))
                        {
                            step.SetWaitingForUsageRight();
                            if (telemetry.Enabled)
                                Record(saga, step, "WaitingUsageRight", telemetry, executionIdentity,
                                    ElapsedMilliseconds(startedTimestamp));
                            return;
                        }
                    }
                    step.SetInProgress();
                    if (telemetry.Enabled && sagaStarting)
                        Record(saga, step, "SagaStarted", telemetry, executionIdentity, 0);
                    if (telemetry.Enabled)
                        Record(saga, step, "StepStarted", telemetry, executionIdentity, 0);
                    handler.Execute(saga, step);

                    if (telemetry.Enabled && step.Status == SagaStepStatus.WaitingResponse)
                        Record(
                            saga,
                            step,
                            "Waiting",
                            telemetry,
                            executionIdentity,
                            ElapsedMilliseconds(startedTimestamp));
                }

                // 📥 APLICA
                if (step.Status == SagaStepStatus.PendingApply)
                {
                    if (telemetry.Enabled)
                        Record(saga, step, "Resumed", telemetry, executionIdentity, 0);

                    handler.ApplyResponse(saga, step, step.Payload);

                    if (!string.IsNullOrEmpty(handler.UsageResourceKey) && step.Status is SagaStepStatus.PendingApply or SagaStepStatus.Completed)
                        (_usageRights ?? throw new InvalidOperationException("Controle de direito de uso indisponivel."))
                            .Confirm(handler.UsageResourceKey, step.CorrelationId);

                    if (step.Status == SagaStepStatus.PendingApply)
                        saga.CompleteCurrentStep(step.Payload);

                    if (telemetry.Enabled && step.Status == SagaStepStatus.Completed)
                        Record(
                            saga,
                            step,
                            "StepCompleted",
                            telemetry,
                            executionIdentity,
                            ElapsedMilliseconds(startedTimestamp),
                            businessOutcome: OperationalBusinessOutcome.Accepted);
                }

                if (telemetry.Enabled && saga.Status == SagaStatus.Completed)
                    Record(
                        saga,
                        step,
                        "SagaCompleted",
                        telemetry,
                        executionIdentity,
                        ElapsedMilliseconds(startedTimestamp),
                        businessOutcome: OperationalBusinessOutcome.Accepted);

                activity?.SetTag("yeshua.saga.status", saga.Status.ToString());
                activity?.SetTag("yeshua.saga.step.status", step.Status.ToString());
                if (step.Status is SagaStepStatus.WaitingResponse or SagaStepStatus.Completed)
                    OperationalActivity.RecordRecovery(activity, step.RetryCount);
                activity?.SetStatus(ActivityStatusCode.Ok);
            }
            catch (SagaStepExecutionException e)
            {
                activity?.SetStatus(ActivityStatusCode.Error, e.GetType().Name);
                HandleFailure(saga, step, e, e.Classification);
                if (saga.Status == SagaStatus.Failed && !string.IsNullOrEmpty(handler.UsageResourceKey))
                    _usageRights?.Release(handler.UsageResourceKey, step.CorrelationId);
                OperationalActivity.RecordFailure(
                    activity,
                    e,
                    e.Classification,
                    "Saga",
                    $"{saga.Type}.{step.Key}",
                    saga.Status == SagaStatus.Failed,
                    telemetry.DiagnosticDepth);
                if (telemetry.Enabled)
                    RecordFailure(
                        saga,
                        step,
                        saga.Status == SagaStatus.Failed ? "Failed" : "RetryScheduled",
                        telemetry,
                        executionIdentity,
                        startedTimestamp,
                        e,
                        e.Classification);
            }
            catch (Exception e)
            {
                activity?.SetStatus(ActivityStatusCode.Error, e.GetType().Name);
                var classification = OperationalFailureClassification.Technical(
                    e,
                    retryable: true,
                    OperationalFailureOrigin.Application);
                HandleFailure(saga, step, e, classification);
                if (saga.Status == SagaStatus.Failed && !string.IsNullOrEmpty(handler.UsageResourceKey))
                    _usageRights?.Release(handler.UsageResourceKey, step.CorrelationId);
                OperationalActivity.RecordFailure(
                    activity,
                    e,
                    classification,
                    "Saga",
                    $"{saga.Type}.{step.Key}",
                    saga.Status == SagaStatus.Failed,
                    telemetry.DiagnosticDepth);
                if (telemetry.Enabled)
                {
                    RecordFailure(
                        saga,
                        step,
                        saga.Status == SagaStatus.Failed
                            ? "Failed"
                            : "RetryScheduled",
                        telemetry,
                        executionIdentity,
                        startedTimestamp,
                        e,
                        classification);
                }
            }
        }

        public void ExecuteUntilWait(SagaBase saga, ISagaHandlerResolver resolver, int maxSteps = 25)
        {
            if (saga == null)
                throw new ArgumentNullException(nameof(saga));

            if (resolver == null)
                throw new ArgumentNullException(nameof(resolver));

            if (maxSteps <= 0)
                maxSteps = 25;

            for (var i = 0; i < maxSteps; i++)
            {
                var step = saga.GetCurrent();

                if (step == null || step.Status is SagaStepStatus.WaitingResponse or SagaStepStatus.WaitingUsageRight)
                    return;

                var previousStep = step;
                var previousStatus = step.Status;

                Execute(saga, resolver);

                if (saga.Status != SagaStatus.InProgress)
                    return;

                var current = saga.GetCurrent();

                if (current == null || current.Status is SagaStepStatus.WaitingResponse or SagaStepStatus.WaitingUsageRight)
                    return;

                if (ReferenceEquals(previousStep, current) && previousStatus == current.Status)
                    return;
            }
        }

        private void HandleFailure(
            SagaBase saga,
            SagaStepBase step,
            Exception e,
            OperationalFailureClassification classification)
        {
            saga.MarkExecutionAttemptFailed();
            step.SetFailureClassification(classification);
            if (classification.Retryable)
            {
                step.IncrementRetry();
                if (step.CanRetry())
                {
                    var delay = TimeSpan.FromSeconds(5 * step.RetryCount);
                    var nextExecutionAt = DateTime.UtcNow.Add(delay);
                    step.SetPending(nextExecutionAt);
                    saga.NextExecutionAt = nextExecutionAt;
                    return;
                }
            }

            step.SetFailed(e.Message, classification);
            saga.MarkFailed(e.Message);
        }

        private void RecordFailure(
            SagaBase saga,
            SagaStepBase step,
            string phase,
            OperationalTelemetryDecision telemetry,
            OperationalExecutionIdentity executionIdentity,
            long startedTimestamp,
            Exception exception,
            OperationalFailureClassification classification)
        {
            var businessFailure = classification.Nature is
                OperationalFailureNature.Business or
                OperationalFailureNature.ExternalRejection;
            Record(
                saga,
                step,
                phase,
                telemetry,
                executionIdentity,
                ElapsedMilliseconds(startedTimestamp),
                businessFailure
                    ? OperationalTechnicalOutcome.Succeeded
                    : OperationalTechnicalOutcome.Failed,
                businessFailure
                    ? OperationalBusinessOutcome.Rejected
                    : OperationalBusinessOutcome.NotEvaluated,
                errorCode: classification.StableCode,
                errorSummary: $"Saga step failed with {exception.GetType().Name}.",
                nextExecutionAtUtc: step.NextExecutionAt);
        }

        private void Record(
            SagaBase saga,
            SagaStepBase step,
            string phase,
            OperationalTelemetryDecision telemetry,
            OperationalExecutionIdentity executionIdentity,
            long durationMs,
            OperationalTechnicalOutcome technicalOutcome = OperationalTechnicalOutcome.Succeeded,
            OperationalBusinessOutcome businessOutcome = OperationalBusinessOutcome.NotEvaluated,
            string? errorCode = null,
            string? errorSummary = null,
            DateTimeOffset? nextExecutionAtUtc = null)
        {
            _logger.Saga(new SagaOperationalTransition(
                saga.Type,
                step.Key,
                saga.CorrelationId.ToString("D"),
                phase,
                step.ExecutionCount,
                durationMs,
                technicalOutcome,
                businessOutcome,
                telemetry,
                executionIdentity,
                saga.CorrelationId.ToString("D"),
                ErrorCode: errorCode,
                ErrorSummary: errorSummary,
                NextExecutionAtUtc: nextExecutionAtUtc));
        }

        private static OperationalExecutionIdentity CreateExecutionIdentity(
            SagaBase saga,
            SagaStepBase step,
            int attempt)
        {
            var rootOperationId = step.RootOperationId
                ?? saga.RootOperationId
                ?? saga.CorrelationId.ToString("D");
            var operationId = step.OperationId
                ?? saga.OperationId
                ?? $"{saga.Type}.{step.Key}";
            var executionId = $"{step.CorrelationId}:{attempt}";
            var causationId = step.ExecutionId
                ?? saga.ExecutionId
                ?? step.CausationId
                ?? saga.CausationId;

            return new OperationalExecutionIdentity(
                rootOperationId,
                operationId,
                executionId,
                causationId, DiagnosticExecution.Current?.Request ?? step.Diagnostic ?? saga.Diagnostic);
        }

        private static long ElapsedMilliseconds(long startedTimestamp) =>
            startedTimestamp == 0
                ? 0
                : (long)Stopwatch.GetElapsedTime(startedTimestamp).TotalMilliseconds;
    }
}
