using Migration.Dominio;
using System.Linq;
using System.Text;

namespace Dominio.Schemas.CQRS;

public sealed class SourceCodeInfrastructureOperationalControlStateMigration : SourceCodeBase
{
    private readonly Migration.MigrationBase? _migration;

    public SourceCodeInfrastructureOperationalControlStateMigration(
        Migration.MigrationBase? migration = null)
    {
        _migration = migration;
    }

    protected override StringBuilder GenerateCode()
    {
        var domainTrackingMaskMethods = GenerateDomainTrackingMaskMethods();

        return new StringBuilder(
            $$"""
            // <operational-spec>
            // standard: OPERATIONAL_SUPPORT_ADOPTION_STANDARD
            // gates: G7
            // depths: D2
            // severities: Information,Warning,Error
            // modes: notApplicable
            // dataClassification: SafeMetadata,IdentifierOnly,NeverCapture
            // identities: Application,TenantId,UserId,DiagnosticSessionId,PolicyRevision,TraceId,RootOperationId,OperationId,ExecutionId
            // technicalOutcomes: Success,Failure
            // businessOutcomes: notApplicable
            // evidence: docs/operational/evidencias/issue-89/VALIDATION.md
            // </operational-spec>

            using Aplication.Interfaces.Services;
            using Dominio.Operational;
            using Dominio.Interfaces;
            using Dominio.Entitys;
            using System.Collections.Concurrent;

            namespace Yeshua.Generated.OperationalControl;

            public sealed record OperationalLoggingPolicy(
                string Application,
                string Environment,
                string Revision,
                string DefaultLevel,
                string DefaultDepth,
                IReadOnlyList<DiagnosticTarget> Targets,
                DateTimeOffset UpdatedAtUtc,
                string Source)
            {
                public IReadOnlyList<DiagnosticPolicyAuditEntry> DiagnosticAudit { get; init; } = [];
                internal IReadOnlyList<DiagnosticTarget> BaselineTargets { get; init; } = [];
                internal IReadOnlyDictionary<string, DiagnosticTarget[]> SessionTargets { get; init; } =
                    new Dictionary<string, DiagnosticTarget[]>(StringComparer.OrdinalIgnoreCase);
                internal DateTimeOffset? NextExpirationUtc { get; init; }

            }

            public sealed record DiagnosticPolicyAuditEntry(
                string DiagnosticSessionId,
                string Action,
                DateTimeOffset OccurredAtUtc,
                string RequestedBy,
                string ApprovedBy,
                string Justification)
            {
                public bool ScopedToSession { get; init; }
            }

            public sealed record OperationalLoggingPolicyUpdate(
                string DefaultLevel,
                string DefaultDepth,
                IReadOnlyList<DiagnosticTarget>? Targets);

            public sealed record DiagnosticTarget(
                string? Component,
                string? Operation,
                string? Entity,
                string? RecordId,
                string Level,
                string Depth,
                DateTimeOffset? ExpiresAtUtc)
            {
                public string? Field { get; init; }
                public string? OperationId { get; init; }
                public string? DiagnosticSessionId { get; init; }
                public string? PolicyRevision { get; init; }
                public bool RequireExplicitSession { get; init; }
                public string? RequestedBy { get; init; }
                public string? ApprovedBy { get; init; }
                public string? Justification { get; init; }
                public DateTimeOffset? StartsAtUtc { get; init; }
                public int? MaximumCaptures { get; init; }
                public IReadOnlyList<string>? AuthorizedFields { get; init; }
                public int? TenantId { get; init; }
                public int? UserId { get; init; }
            }

            public readonly record struct OperationalLoggingContext(
                string? Component,
                string? Operation,
                string? Entity,
                string? RecordId)
            {
                public string? Field { get; init; }
                public string? OperationId { get; init; }
                public int? TenantId { get; init; }
                public int? UserId { get; init; }
            }

            public readonly record struct OperationalLoggingDecision(
                bool Enabled,
                string Level,
                string Depth,
                DiagnosticTarget? MatchedTarget);

            public interface IOperationalLoggingPolicyAccessor
            {
                OperationalLoggingPolicy Current { get; }
                OperationalLoggingDecision Evaluate(OperationalLoggingContext context);
                OperationalLoggingPolicy ForSynchronization(bool verifiedWorker)
                {
                    var policy = Current;
                    return verifiedWorker ? policy : policy with
                    {
                        Targets = policy.Targets.Where(target => !target.RequireExplicitSession).ToArray(),
                        DiagnosticAudit = policy.DiagnosticAudit.Where(entry => !entry.ScopedToSession).ToArray()
                    };
                }
            }

            public sealed class OperationalLoggingPolicyState :
                IOperationalLoggingPolicyAccessor,
                IOperationalTelemetryPolicy,
                IDomainTrackingPolicy,
                IDiagnosticPolicyInstaller
            {
                private OperationalLoggingPolicy _current;
                private readonly ConcurrentDictionary<string, int> _diagnosticCaptureCounts =
                    new(StringComparer.OrdinalIgnoreCase);

                public OperationalLoggingPolicyState(string application, string environment)
                {
                    _current = new OperationalLoggingPolicy(
                        application,
                        environment,
                        "LOCAL-BASELINE",
                        "Information",
                        "D0",
                        [],
                        DateTimeOffset.UtcNow,
                        "LocalBaseline");
                }

                public OperationalLoggingPolicy Current => RefreshExpiredTargets();

                private readonly ConcurrentDictionary<string, DateTimeOffset> _diagnosticCaptureExpirations = new();
                private readonly object _diagnosticUpdateLock = new();
                public bool IsReady(DiagnosticLease lease)
                {
                    if (_diagnosticCaptureCounts.TryGetValue(lease.Request.SessionId, out var used) && used >= lease.MaximumCaptures)
                        return false;
                    return Current.Targets.Any(target => target.RequireExplicitSession &&
                        target.DiagnosticSessionId == lease.Request.SessionId && target.PolicyRevision == lease.Request.PolicyRevision &&
                        target.ExpiresAtUtc > DateTimeOffset.UtcNow);
                }
                public void Install(DiagnosticLease lease)
                {
                    lock (_diagnosticUpdateLock)
                    {
                        var current = Current;
                        if (current.Targets.Any(target => target.RequireExplicitSession &&
                            target.DiagnosticSessionId == lease.Request.SessionId && target.PolicyRevision == lease.Request.PolicyRevision &&
                            target.TenantId == lease.TenantId && target.UserId == lease.UserId &&
                            target.MaximumCaptures == lease.MaximumCaptures && target.ExpiresAtUtc == lease.ExpiresAtUtc)) return;
                        _diagnosticCaptureExpirations[lease.Request.SessionId] = lease.ExpiresAtUtc;
                        var targets = current.Targets.Where(target => target.DiagnosticSessionId != lease.Request.SessionId).ToList();
                        targets.Add(new DiagnosticTarget(null, null, null, null, "Information", "D2", lease.ExpiresAtUtc)
                        {
                            DiagnosticSessionId = lease.Request.SessionId, PolicyRevision = lease.Request.PolicyRevision,
                            RequireExplicitSession = true, TenantId = lease.TenantId, UserId = lease.UserId,
                            StartsAtUtc = lease.Request.StartedAtUtc, MaximumCaptures = lease.MaximumCaptures,
                            AuthorizedFields = ["Status", "Phase", "Type", "Size", "Presence", "Validation"],
                            RequestedBy = $"Central:{lease.UserId}", ApprovedBy = "Central.SafeMetadataPolicy",
                            Justification = "Coleta voluntaria de metadados seguros vinculada a chamado."
                        });
                        ApplyLocal(new OperationalLoggingPolicyUpdate(current.DefaultLevel, current.DefaultDepth, targets));
                    }
                }


                public void Replace(OperationalLoggingPolicy policy)
                {
                    if (!string.Equals(
                            policy.Application,
                            Current.Application,
                            StringComparison.OrdinalIgnoreCase) ||
                        !string.Equals(
                            policy.Environment,
                            Current.Environment,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            $"Policy for '{policy.Application}/{policy.Environment}' cannot replace policy for '{Current.Application}/{Current.Environment}'.");
                    }

                    var compiled = Compile(policy);
                    Interlocked.Exchange(ref _current, compiled);
                    RemoveInactiveCaptureCounters(compiled);
                }

                private static OperationalLoggingPolicy Compile(OperationalLoggingPolicy policy)
                {
                    return policy with
                    {
                        BaselineTargets = policy.Targets.Where(target => !target.RequireExplicitSession).ToArray(),
                        SessionTargets = policy.Targets.Where(target => target.RequireExplicitSession && target.DiagnosticSessionId is not null)
                            .GroupBy(target => target.DiagnosticSessionId!, StringComparer.OrdinalIgnoreCase)
                            .ToDictionary(group => group.Key, group => group.ToArray(), StringComparer.OrdinalIgnoreCase),
                        NextExpirationUtc = policy.Targets.Select(target => target.ExpiresAtUtc).Where(expiry => expiry.HasValue)
                            .DefaultIfEmpty(null).Min()
                    };
                }

                public OperationalLoggingPolicy ApplyLocal(OperationalLoggingPolicyUpdate update)
                {
                    var current = Current;
                    var now = DateTimeOffset.UtcNow;
                    var defaultLevel = string.IsNullOrWhiteSpace(update.DefaultLevel)
                        ? current.DefaultLevel
                        : update.DefaultLevel.Trim();
                    var defaultDepth = string.IsNullOrWhiteSpace(update.DefaultDepth)
                        ? current.DefaultDepth
                        : update.DefaultDepth.Trim();
                    var targets = NormalizeAndValidateTargets(
                        defaultLevel,
                        defaultDepth,
                        update.Targets ?? [],
                        now);
                    var policy = current with
                    {
                        Revision = Guid.NewGuid().ToString("N"),
                        DefaultLevel = defaultLevel,
                        DefaultDepth = defaultDepth,
                        Targets = targets,
                        UpdatedAtUtc = now,
                        Source = "LocalRuntime",
                        DiagnosticAudit = BuildDiagnosticAudit(current, targets, now)
                    };

                    Replace(policy);
                    return policy;
                }

            public OperationalLoggingDecision Evaluate(OperationalLoggingContext context)
            {
                return Evaluate(
                    context.Component,
                    context.Operation,
                    context.Entity,
                    context.RecordId,
                    context.Field,
                    context.OperationId,
                    context.TenantId,
                    context.UserId);
            }

            private OperationalLoggingDecision Evaluate(
                string? component,
                string? operation,
                string? entity,
                string? recordId,
                string? field = null,
                string? operationId = null,
                int? tenantId = null,
                int? userId = null)
            {
                return Evaluate(
                    Current,
                    component,
                    operation,
                    entity,
                    recordId,
                    field,
                    operationId,
                    tenantId,
                    userId,
                    true,
                    true);
            }

            private OperationalLoggingDecision Evaluate(
                OperationalLoggingPolicy policy,
                string? component,
                string? operation,
                string? entity,
                string? recordId,
                string? field,
                string? operationId,
                int? tenantId,
                int? userId,
                bool useDefault,
                bool consumeDiagnosticCapture)
            {
                var activeDiagnostic = DiagnosticExecution.Current;
                tenantId ??= activeDiagnostic?.TenantId;
                userId ??= activeDiagnostic?.UserId;
                DiagnosticTarget? target = null;
                DiagnosticTarget[]? scopedTargets = null;
                if (activeDiagnostic is not null)
                    policy.SessionTargets.TryGetValue(activeDiagnostic.Request.SessionId, out scopedTargets);
                if (policy.BaselineTargets.Count > 0 || scopedTargets is not null)
                {
                    var now = DateTimeOffset.UtcNow;
                    var highestSpecificity = -1;
                    for (var group = 0; group < (scopedTargets is null ? 1 : 2); group++)
                    {
                      IReadOnlyList<DiagnosticTarget> candidates = group == 0 ? policy.BaselineTargets : scopedTargets!;
                      foreach (var candidate in candidates)
                      {
                        if (candidate.RequireExplicitSession &&
                            (activeDiagnostic is not { } diagnostic ||
                             diagnostic.Request.SessionId != candidate.DiagnosticSessionId ||
                             diagnostic.Request.PolicyRevision != candidate.PolicyRevision ||
                             diagnostic.LeaseUntilUtc <= now || diagnostic.ExpiresAtUtc <= now))
                            continue;
                        if ((candidate.ExpiresAtUtc is not null && candidate.ExpiresAtUtc <= now) ||
                            (candidate.StartsAtUtc is not null && candidate.StartsAtUtc > now) ||
                            !Matches(candidate.Component, component) ||
                            !Matches(candidate.Operation, operation) ||
                            !Matches(candidate.OperationId, operationId) ||
                            !Matches(candidate.Entity, entity) ||
                            !Matches(candidate.RecordId, recordId) ||
                            !Matches(candidate.Field, field) ||
                            !Matches(candidate.TenantId, tenantId) ||
                            !Matches(candidate.UserId, userId))
                        {
                            continue;
                        }

                        var specificity = Specificity(candidate);
                        if (specificity <= highestSpecificity)
                            continue;

                        highestSpecificity = specificity;
                        target = candidate;
                    }
                    }
                }

                    if (target is not null &&
                        consumeDiagnosticCapture &&
                        !TryConsumeDiagnosticCapture(target))
                    {
                        target = null;
                    }

                    if (!useDefault && target is null)
                    {
                        return new OperationalLoggingDecision(
                            false,
                            "None",
                            "D0",
                            null);
                    }

                    var level = target?.Level ?? policy.DefaultLevel;
                    var depth = target?.Depth ?? policy.DefaultDepth;
                    return new OperationalLoggingDecision(
                        !level.Equals("None", StringComparison.OrdinalIgnoreCase),
                        level,
                        depth,
                        target);
                }

                OperationalTelemetryDecision IOperationalTelemetryPolicy.Evaluate(
                    string component,
                    string? operation,
                    string? entity,
                    string? recordId)
                {
                var decision = Evaluate(
                    component,
                    operation,
                    entity,
                    recordId);
                    return new OperationalTelemetryDecision(
                        decision.Enabled,
                        decision.Level,
                        decision.Depth,
                        decision.MatchedTarget?.DiagnosticSessionId,
                        decision.MatchedTarget?.AuthorizedFields,
                        DiagnosticExecution.Current?.TenantId,
                        DiagnosticExecution.Current?.UserId);
                }

                OperationalTelemetryDecision IOperationalTelemetryPolicy.Evaluate(
                    string component,
                    string? operation,
                    string? entity,
                    string? recordId,
                    string? field)
                {
                var decision = Evaluate(
                    component,
                    operation,
                    entity,
                    recordId,
                    field);
                    return new OperationalTelemetryDecision(
                        decision.Enabled,
                        decision.Level,
                        decision.Depth,
                        decision.MatchedTarget?.DiagnosticSessionId,
                        decision.MatchedTarget?.AuthorizedFields,
                        DiagnosticExecution.Current?.TenantId,
                        DiagnosticExecution.Current?.UserId);
                }

                OperationalTelemetryDecision IOperationalTelemetryPolicy.Evaluate(
                    string component,
                    string? operation,
                    string? entity,
                    string? recordId,
                    string? field,
                    string? operationId)
                {
                    var decision = Evaluate(
                        component,
                        operation,
                        entity,
                        recordId,
                        field,
                        operationId);
                    return new OperationalTelemetryDecision(
                        decision.Enabled,
                        decision.Level,
                        decision.Depth,
                        decision.MatchedTarget?.DiagnosticSessionId,
                        decision.MatchedTarget?.AuthorizedFields,
                        DiagnosticExecution.Current?.TenantId,
                        DiagnosticExecution.Current?.UserId);
                }

                OperationalTelemetryDecision IOperationalTelemetryPolicy.Evaluate(
                    string component,
                    string? operation,
                    string? entity,
                    string? recordId,
                    string? field,
                    string? operationId,
                    int? tenantId,
                    int? userId)
                {
                    var decision = Evaluate(
                        component,
                        operation,
                        entity,
                        recordId,
                        field,
                        operationId,
                        tenantId,
                        userId);
                    return new OperationalTelemetryDecision(
                        decision.Enabled,
                        decision.Level,
                        decision.Depth,
                        decision.MatchedTarget?.DiagnosticSessionId,
                        decision.MatchedTarget?.AuthorizedFields,
                        tenantId,
                        userId);
                }

            {{domainTrackingMaskMethods}}

                private static bool Matches(string? expected, string? actual)
                {
                    return string.IsNullOrWhiteSpace(expected) ||
                           string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase);
                }

                private static bool Matches(int? expected, int? actual)
                {
                    return !expected.HasValue || expected == actual;
                }

                private static int Specificity(DiagnosticTarget target)
                {
                    var score = 0;
                    if (!string.IsNullOrWhiteSpace(target.Component)) score++;
                    if (!string.IsNullOrWhiteSpace(target.Operation)) score += 2;
                    if (!string.IsNullOrWhiteSpace(target.OperationId)) score += 4;
                    if (!string.IsNullOrWhiteSpace(target.Entity)) score += 8;
                    if (!string.IsNullOrWhiteSpace(target.RecordId)) score += 16;
                    if (!string.IsNullOrWhiteSpace(target.Field)) score += 32;
                    if (target.TenantId.HasValue) score += 64;
                    if (target.UserId.HasValue) score += 128;
                    return score;
                }

                private bool TryConsumeDiagnosticCapture(DiagnosticTarget target)
                {
                    if (!target.Depth.Equals("D2", StringComparison.OrdinalIgnoreCase))
                        return true;
                    if (string.IsNullOrWhiteSpace(target.DiagnosticSessionId) ||
                        target.MaximumCaptures is not > 0)
                    {
                        return false;
                    }

                    var sessionId = target.DiagnosticSessionId;
                    var maximum = target.MaximumCaptures.Value;
                    while (true)
                    {
                        var current = _diagnosticCaptureCounts.GetOrAdd(sessionId, 0);
                        if (current >= maximum)
                            return false;
                        if (_diagnosticCaptureCounts.TryUpdate(sessionId, current + 1, current))
                            return true;
                    }
                }

                private void RemoveInactiveCaptureCounters(OperationalLoggingPolicy policy)
                {
                    foreach (var sessionId in _diagnosticCaptureCounts.Keys)
                    {
                        var active = false;
                        foreach (var target in policy.Targets)
                        {
                            if (string.Equals(
                                    target.DiagnosticSessionId,
                                    sessionId,
                                    StringComparison.OrdinalIgnoreCase))
                            {
                                active = true;
                                break;
                            }
                        }

                        if (!active && (!_diagnosticCaptureExpirations.TryGetValue(sessionId, out var retainedUntil) ||
                            retainedUntil <= DateTimeOffset.UtcNow))
                        {
                            _diagnosticCaptureCounts.TryRemove(sessionId, out _);
                            _diagnosticCaptureExpirations.TryRemove(sessionId, out _);
                        }
                    }
                }

                private static IReadOnlyList<DiagnosticTarget> NormalizeAndValidateTargets(
                    string defaultLevel,
                    string defaultDepth,
                    IReadOnlyList<DiagnosticTarget> targets,
                    DateTimeOffset now)
                {
                    if (!IsLevel(defaultLevel))
                        throw new ArgumentException($"Invalid log level '{defaultLevel}'.");
                    if (!IsBaselineDepth(defaultDepth))
                        throw new ArgumentException("Default depth must be D0 or D1. D2 requires a directed diagnostic session.");

                    var normalized = new DiagnosticTarget[targets.Count];
                    for (var index = 0; index < targets.Count; index++)
                    {
                        var target = targets[index];
                        if (!IsLevel(target.Level))
                            throw new ArgumentException($"Invalid log level '{target.Level}'.");
                        if (!IsTargetDepth(target.Depth))
                            throw new ArgumentException("Target depth must be D0, D1 or D2.");
                        if (target.Level.Equals("Debug", StringComparison.OrdinalIgnoreCase) &&
                            target.ExpiresAtUtc is null)
                        {
                            throw new ArgumentException("Debug targets require expiration.");
                        }

                        if (!target.Depth.Equals("D2", StringComparison.OrdinalIgnoreCase))
                        {
                            normalized[index] = target;
                            continue;
                        }

                        var authorizedFields = (target.AuthorizedFields ?? [])
                            .Where(field => !string.IsNullOrWhiteSpace(field))
                            .Select(field => field.Trim())
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .ToArray();
                        if (!string.IsNullOrWhiteSpace(target.Field) &&
                            !authorizedFields.Contains(target.Field, StringComparer.OrdinalIgnoreCase))
                        {
                            authorizedFields = [.. authorizedFields, target.Field.Trim()];
                        }

                        var normalizedTarget = target with
                        {
                            DiagnosticSessionId = string.IsNullOrWhiteSpace(target.DiagnosticSessionId)
                                ? Guid.NewGuid().ToString("N")
                                : target.DiagnosticSessionId.Trim(),
                            StartsAtUtc = target.StartsAtUtc ?? now,
                            RequestedBy = target.RequestedBy?.Trim(),
                            ApprovedBy = target.ApprovedBy?.Trim(),
                            Justification = target.Justification?.Trim(),
                            AuthorizedFields = authorizedFields
                        };
                        ValidateDiagnosticTarget(normalizedTarget, now);
                        normalized[index] = normalizedTarget;
                    }

                    return normalized;
                }

                private static void ValidateDiagnosticTarget(
                    DiagnosticTarget target,
                    DateTimeOffset now)
                {
                    if (string.IsNullOrWhiteSpace(target.Component) &&
                        string.IsNullOrWhiteSpace(target.Operation) &&
                        string.IsNullOrWhiteSpace(target.OperationId) &&
                        string.IsNullOrWhiteSpace(target.Entity) &&
                        string.IsNullOrWhiteSpace(target.RecordId) &&
                        string.IsNullOrWhiteSpace(target.Field) &&
                        !target.TenantId.HasValue &&
                        !target.UserId.HasValue)
                    {
                        throw new ArgumentException("D2 requires at least one explicit target selector.");
                    }
                    if (string.IsNullOrWhiteSpace(target.RequestedBy) ||
                        string.IsNullOrWhiteSpace(target.ApprovedBy) ||
                        string.IsNullOrWhiteSpace(target.Justification))
                    {
                        throw new ArgumentException("D2 requires requester, approver and justification.");
                    }
                    if (target.StartsAtUtc is null ||
                        target.ExpiresAtUtc is null ||
                        target.ExpiresAtUtc <= target.StartsAtUtc ||
                        target.ExpiresAtUtc <= now)
                    {
                        throw new ArgumentException("D2 requires a valid start and future expiration.");
                    }
                    if (target.MaximumCaptures is not > 0)
                        throw new ArgumentException("D2 requires a positive capture limit.");
                    if (target.AuthorizedFields is not { Count: > 0 })
                        throw new ArgumentException("D2 requires at least one explicitly authorized field.");
                }

                private static IReadOnlyList<DiagnosticPolicyAuditEntry> BuildDiagnosticAudit(
                    OperationalLoggingPolicy current,
                    IReadOnlyList<DiagnosticTarget> targets,
                    DateTimeOffset now)
                {
                    var audit = current.DiagnosticAudit.ToList();
                    foreach (var target in targets)
                    {
                        if (!target.Depth.Equals("D2", StringComparison.OrdinalIgnoreCase) ||
                            current.Targets.Any(candidate => string.Equals(
                                candidate.DiagnosticSessionId,
                                target.DiagnosticSessionId,
                                StringComparison.OrdinalIgnoreCase)))
                        {
                            continue;
                        }

                        audit.Add(new DiagnosticPolicyAuditEntry(
                            target.DiagnosticSessionId!,
                            "Activated",
                            now,
                            target.RequestedBy!,
                            target.ApprovedBy!,
                            target.Justification!) { ScopedToSession = target.RequireExplicitSession });
                    }

                    foreach (var target in current.Targets)
                    {
                        if (!target.Depth.Equals("D2", StringComparison.OrdinalIgnoreCase) ||
                            targets.Any(candidate => string.Equals(
                                candidate.DiagnosticSessionId,
                                target.DiagnosticSessionId,
                                StringComparison.OrdinalIgnoreCase)))
                        {
                            continue;
                        }

                        audit.Add(new DiagnosticPolicyAuditEntry(
                            target.DiagnosticSessionId!,
                            "Ended",
                            now,
                            target.RequestedBy ?? "unknown",
                            target.ApprovedBy ?? "unknown",
                            target.Justification ?? "not informed") { ScopedToSession = target.RequireExplicitSession });
                    }

                    if (audit.Count > 200)
                        audit.RemoveRange(0, audit.Count - 200);
                    return audit.ToArray();
                }

                private OperationalLoggingPolicy RefreshExpiredTargets()
                {
                    var current = Volatile.Read(ref _current);
                    if (current.NextExpirationUtc is null || current.NextExpirationUtc > DateTimeOffset.UtcNow) return current;
                    return RemoveExpiredTargets();
                }

                private OperationalLoggingPolicy RemoveExpiredTargets()
                {
                    while (true)
                    {
                        var current = Volatile.Read(ref _current);
                        var now = DateTimeOffset.UtcNow;
                        if (current.NextExpirationUtc is null || current.NextExpirationUtc > now) return current;
                        var expired = current.Targets
                            .Where(target => target.ExpiresAtUtc is not null && target.ExpiresAtUtc <= now)
                            .ToArray();
                        if (expired.Length == 0)
                            return current;

                        var active = current.Targets
                            .Where(target => target.ExpiresAtUtc is null || target.ExpiresAtUtc > now)
                            .ToArray();
                        var audit = current.DiagnosticAudit.ToList();
                        foreach (var target in expired)
                        {
                            if (!target.Depth.Equals("D2", StringComparison.OrdinalIgnoreCase) ||
                                audit.Any(entry =>
                                    entry.DiagnosticSessionId.Equals(
                                        target.DiagnosticSessionId,
                                        StringComparison.OrdinalIgnoreCase) &&
                                    entry.Action.Equals("Expired", StringComparison.OrdinalIgnoreCase)))
                            {
                                continue;
                            }

                            audit.Add(new DiagnosticPolicyAuditEntry(
                                target.DiagnosticSessionId!,
                                "Expired",
                                now,
                                target.RequestedBy ?? "unknown",
                                target.ApprovedBy ?? "unknown",
                                target.Justification ?? "not informed") { ScopedToSession = target.RequireExplicitSession });
                        }

                        if (audit.Count > 200)
                            audit.RemoveRange(0, audit.Count - 200);
                        var updated = Compile(current with
                        {
                            Targets = active,
                            DiagnosticAudit = audit.ToArray()
                        });
                        if (ReferenceEquals(
                                Interlocked.CompareExchange(ref _current, updated, current),
                                current))
                        {
                            RemoveInactiveCaptureCounters(updated);
                            return updated;
                        }
                    }
                }

                private static bool IsLevel(string value) =>
                    value.Equals("Trace", StringComparison.OrdinalIgnoreCase) ||
                    value.Equals("Debug", StringComparison.OrdinalIgnoreCase) ||
                    value.Equals("Information", StringComparison.OrdinalIgnoreCase) ||
                    value.Equals("Warning", StringComparison.OrdinalIgnoreCase) ||
                    value.Equals("Error", StringComparison.OrdinalIgnoreCase) ||
                    value.Equals("Critical", StringComparison.OrdinalIgnoreCase) ||
                    value.Equals("None", StringComparison.OrdinalIgnoreCase);

                private static bool IsBaselineDepth(string value) =>
                    value.Equals("D0", StringComparison.OrdinalIgnoreCase) ||
                    value.Equals("D1", StringComparison.OrdinalIgnoreCase);

                private static bool IsTargetDepth(string value) =>
                    IsBaselineDepth(value) || value.Equals("D2", StringComparison.OrdinalIgnoreCase);

            }
            """);
    }

    protected override StringBuilder GenerateCustonCode() => new();

    public void WriteGeneratedCode(string filePath)
    {
        WriteCode(GenerateCode(), filePath, false, false);
    }

    private string GenerateDomainTrackingMaskMethods()
    {
        var sb = new StringBuilder();

        sb.AppendLine("                public ulong GetMask(");
        sb.AppendLine("                    string entity,");
        sb.AppendLine("                    string? operation = null,");
        sb.AppendLine("                    string? recordId = null)");
        sb.AppendLine("                {");
        sb.AppendLine("                    var policy = Current;");
        sb.AppendLine("                    if (policy.Targets.Count == 0)");
        sb.AppendLine("                        return 0UL;");
        sb.AppendLine("                    if (!HasDomainTrackingTargets(policy))");
        sb.AppendLine("                        return 0UL;");
        sb.AppendLine();

        if (_migration is null || !_migration.Entitys.Any())
        {
            sb.AppendLine("                    return 0UL;");
            sb.AppendLine("                }");
            return sb.ToString();
        }

        sb.AppendLine("                    return entity switch");
        sb.AppendLine("                    {");
        foreach (var entity in _migration.Entitys)
        {
            sb.AppendLine($"                        \"{entity.EntityName}\" => Get{entity.EntityName}Mask(policy, operation, recordId),");
        }
        sb.AppendLine("                        _ => 0UL");
        sb.AppendLine("                    };");
        sb.AppendLine("                }");
        sb.AppendLine();

        foreach (var entity in _migration.Entitys)
        {
            var fields = entity.AddColumns
                .Where(column => !column.IsBackEndField)
                .Take(64)
                .ToList();

            sb.AppendLine($"                private ulong Get{entity.EntityName}Mask(");
            sb.AppendLine("                    OperationalLoggingPolicy policy,");
            sb.AppendLine("                    string? operation,");
            sb.AppendLine("                    string? recordId)");
            sb.AppendLine("                {");
            sb.AppendLine("                    ulong mask = 0UL;");
            foreach (var field in fields)
            {
                sb.AppendLine($"                    if (DomainFieldTracked(policy, \"{entity.EntityName}\", operation, recordId, \"{field.Name}\"))");
                sb.AppendLine($"                        mask |= {entity.EntityName}TrackingFields.{field.Name};");
            }
            sb.AppendLine("                    return mask;");
            sb.AppendLine("                }");
            sb.AppendLine();
        }

        sb.AppendLine("                private bool DomainFieldTracked(");
        sb.AppendLine("                    OperationalLoggingPolicy policy,");
        sb.AppendLine("                    string entity,");
        sb.AppendLine("                    string? operation,");
        sb.AppendLine("                    string? recordId,");
        sb.AppendLine("                    string field)");
        sb.AppendLine("                {");
        sb.AppendLine("                    var decision = Evaluate(");
        sb.AppendLine("                        policy,");
        sb.AppendLine("                        \"DomainTracker\",");
        sb.AppendLine("                        operation,");
        sb.AppendLine("                        entity,");
        sb.AppendLine("                        recordId,");
        sb.AppendLine("                        field,");
        sb.AppendLine("                        null,");
        sb.AppendLine("                        null,");
        sb.AppendLine("                        null,");
        sb.AppendLine("                        false,");
        sb.AppendLine("                        false);");
        sb.AppendLine();
        sb.AppendLine("                    return decision.MatchedTarget is { } target &&");
        sb.AppendLine("                           string.Equals(target.Component, \"DomainTracker\", StringComparison.OrdinalIgnoreCase) &&");
        sb.AppendLine("                           decision.Enabled &&");
        sb.AppendLine("                           !decision.Depth.Equals(\"D0\", StringComparison.OrdinalIgnoreCase);");
        sb.AppendLine("                }");
        sb.AppendLine();
        sb.AppendLine("                private static bool HasDomainTrackingTargets(OperationalLoggingPolicy policy)");
        sb.AppendLine("                {");
        sb.AppendLine("                    var now = DateTimeOffset.UtcNow;");
        sb.AppendLine("                    foreach (var target in policy.Targets)");
        sb.AppendLine("                    {");
        sb.AppendLine("                        if (target.ExpiresAtUtc is not null && target.ExpiresAtUtc <= now)");
        sb.AppendLine("                            continue;");
        sb.AppendLine("                        if (target.StartsAtUtc is not null && target.StartsAtUtc > now)");
        sb.AppendLine("                            continue;");
        sb.AppendLine("                        if (!string.Equals(target.Component, \"DomainTracker\", StringComparison.OrdinalIgnoreCase))");
        sb.AppendLine("                            continue;");
        sb.AppendLine("                        if (string.Equals(target.Level, \"None\", StringComparison.OrdinalIgnoreCase))");
        sb.AppendLine("                            continue;");
        sb.AppendLine("                        if (string.Equals(target.Depth, \"D0\", StringComparison.OrdinalIgnoreCase))");
        sb.AppendLine("                            continue;");
        sb.AppendLine();
        sb.AppendLine("                        return true;");
        sb.AppendLine("                    }");
        sb.AppendLine();
        sb.AppendLine("                    return false;");
        sb.AppendLine("                }");

        return sb.ToString();
    }
}

public sealed class SourceCodeInfrastructureOperationalControlSynchronizerMigration : SourceCodeBase
{
    protected override StringBuilder GenerateCode()
    {
        return new StringBuilder(
            """
            // <operational-spec>
            // standard: OPERATIONAL_SUPPORT_ADOPTION_STANDARD
            // gates: G7
            // depths: D2
            // severities: Information,Warning,Error
            // modes: notApplicable
            // dataClassification: SafeMetadata,IdentifierOnly,NeverCapture
            // identities: Application,TenantId,UserId,DiagnosticSessionId,PolicyRevision,TraceId,RootOperationId,OperationId,ExecutionId
            // technicalOutcomes: Success,Failure
            // businessOutcomes: notApplicable
            // evidence: docs/operational/evidencias/issue-89/VALIDATION.md
            // </operational-spec>

            using Shared.Operational;
            using Aplication.Interfaces.Services;
            using Dominio.Operational;
            using Shared.ModuleTransport;
            using System.Net;
            using System.Net.Http.Json;
            using System.Text.Json.Serialization;

            namespace Yeshua.Generated.OperationalControl;

            public sealed class OperationalPolicySynchronizer : BackgroundService
            {
                private readonly OperationalLoggingPolicyState _state;
                private readonly HttpClient _httpClient;
                private readonly string _endpoint;
                private readonly TimeSpan _refreshInterval;
                private readonly bool _enabled;
                private bool _applicationApiAvailable = true;
                private readonly bool _diagnosticCapable;
                private readonly bool _diagnosticExportReady;
                private readonly IDiagnosticPolicyUpdater _diagnosticUpdater;
                private readonly TimeProvider _clock;
                private string _diagnosticAcknowledgements = "";

                public OperationalPolicySynchronizer(
                    OperationalLoggingPolicyState state,
                    IConfiguration configuration,
                    YeshuaModuleAuthenticationSettings authentication, TimeProvider clock, IDiagnosticPolicyUpdater diagnosticUpdater,
                    OperationalTelemetryExportSettings exportSettings)
                {
                    _state = state;
                    _diagnosticUpdater = diagnosticUpdater;
                    _diagnosticExportReady = exportSettings.Mode == OperationalTelemetryExportMode.Otlp && exportSettings.OtlpEndpoint is not null;
                    _clock = clock;
                    _endpoint = configuration["OperationalControl:ApplicationApiBaseUrl"] is { Length: > 0 } baseUrl
                        ? $"{baseUrl.TrimEnd('/')}/yapi/operational/logging-policy"
                        : "http://localhost:7214/yapi/operational/logging-policy";
                    _enabled = !bool.TryParse(
                            configuration["OperationalControl:Enabled"],
                            out var enabled) || enabled;
                    _refreshInterval = TimeSpan.FromSeconds(
                        int.TryParse(configuration["OperationalControl:RefreshSeconds"], out var seconds)
                            ? Math.Max(5, seconds)
                            : 30);
                    _diagnosticCapable = authentication.CanSign &&
                        !string.IsNullOrWhiteSpace(configuration["OperationalControl:DiagnosticAuthorityBaseUrl"]);
                    _httpClient = _diagnosticCapable
                        ? new HttpClient(new YeshuaModuleAuthenticationHandler(authentication, clock)
                            { InnerHandler = new HttpClientHandler { AllowAutoRedirect = false } })
                            { Timeout = TimeSpan.FromSeconds(5) }
                        : new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
                }

                protected override async Task ExecuteAsync(CancellationToken stoppingToken)
                {
                    if (!_enabled)
                        return;

                    while (!stoppingToken.IsCancellationRequested)
                    {
                        await RefreshAsync(stoppingToken);
                        await Task.Delay(_refreshInterval, stoppingToken);
                    }
                }

                private async Task RefreshAsync(CancellationToken cancellationToken)
                {
                    try
                    {
                        using var request = new HttpRequestMessage(HttpMethod.Get, _endpoint);
                        if (_diagnosticCapable && _diagnosticAcknowledgements.Length > 0)
                            request.Content = new StringContent(_diagnosticAcknowledgements);
                        if (_diagnosticCapable)
                        {
                            request.Headers.Add(YeshuaModuleAuthenticationHeaders.MessageId, Guid.NewGuid().ToString("N"));
                            request.Headers.Add(DiagnosticHeaders.Worker, "v1");
                            request.Options.Set(YeshuaModuleAuthenticationHeaders.SignaturePath,
                                "/yapi/operational/logging-policy");
                        }
                        using var response = await _httpClient.SendAsync(request, cancellationToken);

                        if (!response.IsSuccessStatusCode)
                        {
                            MarkApplicationApiUnavailable(
                                $"Application API returned HTTP {(int)response.StatusCode}.");
                            return;
                        }

                        var policy = await response.Content.ReadFromJsonAsync(
                            OperationalLoggingJsonContext.Default.OperationalLoggingPolicy,
                            cancellationToken);
                        if (policy is null)
                        {
                            MarkApplicationApiUnavailable("Application API returned an empty policy.");
                            return;
                        }

                        _state.Replace(policy);
                        if (_diagnosticCapable && _diagnosticExportReady)
                        {
                            var acknowledgements = new List<string>();
                            foreach (var target in policy.Targets.Where(target => target.RequireExplicitSession).Take(8))
                            {
                                if (target.DiagnosticSessionId is null || target.PolicyRevision is null ||
                                    target.TenantId is null || target.UserId is null || target.StartsAtUtc is null) continue;
                                var lease = await _diagnosticUpdater.EnsureAsync(
                                    new DiagnosticRequest(target.DiagnosticSessionId, target.PolicyRevision, target.StartsAtUtc.Value),
                                    target.TenantId.Value, target.UserId.Value, true, cancellationToken);
                                if (lease is not null)
                                    acknowledgements.Add($"{target.DiagnosticSessionId}.{target.PolicyRevision}.{_clock.GetUtcNow().ToUnixTimeSeconds()}");
                            }
                            _diagnosticAcknowledgements = string.Join(",", acknowledgements);
                        }
                        MarkApplicationApiAvailable();
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                    }
                    catch (Exception exception)
                    {
                        MarkApplicationApiUnavailable(exception.Message);
                    }
                }

                private void MarkApplicationApiUnavailable(string reason)
                {
                    if (!_applicationApiAvailable)
                        return;

                    _applicationApiAvailable = false;
                    Console.WriteLine(
                        $"[OperationalControl] application API unavailable. Worker local policy remains active. Reason={reason}");
                }

                private void MarkApplicationApiAvailable()
                {
                    if (_applicationApiAvailable)
                        return;

                    _applicationApiAvailable = true;
                    Console.WriteLine("[OperationalControl] application API connection restored.");
                }

            }

            [JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
            [JsonSerializable(typeof(OperationalLoggingPolicy))]
            internal partial class OperationalLoggingJsonContext : JsonSerializerContext
            {
            }
            """);
    }

    protected override StringBuilder GenerateCustonCode() => new();

    public void WriteGeneratedCode(string filePath)
    {
        WriteCode(GenerateCode(), filePath, false, false);
    }
}
