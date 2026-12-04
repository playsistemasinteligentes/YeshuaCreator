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

using System.Threading;
using System.Diagnostics;

namespace Dominio.Operational;

public sealed record DiagnosticRequest(string SessionId, string PolicyRevision, DateTimeOffset StartedAtUtc)
{
    public static DiagnosticRequest? FromFields(string? session, string? revision, DateTime? started) =>
        session is { Length: 32 } && revision is { Length: 32 } && started.HasValue &&
        Guid.TryParseExact(session, "N", out _) && Guid.TryParseExact(revision, "N", out _)
            ? new(session, revision, new DateTimeOffset(DateTime.SpecifyKind(started.Value, DateTimeKind.Utc))) : null;
}

public sealed record DiagnosticLease(
    DiagnosticRequest Request, int TenantId, int UserId, string Application,
    DateTimeOffset ExpiresAtUtc, DateTimeOffset LeaseUntilUtc, int MaximumCaptures,
    string Status, DateTimeOffset? StoppedAtUtc, DateTimeOffset? DrainUntilUtc)
{
    public bool Allows(DiagnosticRequest request, int tenantId, int userId, string application,
        DateTimeOffset now, bool continuation) =>
        Request.SessionId == request.SessionId && Request.PolicyRevision == request.PolicyRevision &&
        TenantId == tenantId && UserId == userId && Application == application &&
        now < ExpiresAtUtc && now < LeaseUntilUtc && request.StartedAtUtc <= now &&
        request.StartedAtUtc >= Request.StartedAtUtc && MaximumCaptures > 0 &&
        (Status is "Preparing" or "Ready" or "Recording" ||
         continuation && Status == "Draining" && StoppedAtUtc.HasValue && DrainUntilUtc > now &&
         request.StartedAtUtc <= StoppedAtUtc);
}

// Created only after the authority validates the session and authenticated actor.
// The absent path reads an AsyncLocal; it does not allocate a scope or an identity.
public static class DiagnosticExecution
{
    private sealed class Frame(DiagnosticLease? lease, DiagnosticRequest? admittedRequest)
    {
        public DiagnosticLease? Lease { get; } = lease;
        public DiagnosticRequest? Request { get; } = lease?.Request ?? admittedRequest;
        public string? TraceId;
        public OperationalExecutionIdentity Identity;
        public bool Applied;
    }
    private static readonly AsyncLocal<Frame?> Active = new();
    public static DiagnosticLease? Current => Active.Value?.Lease;
    public static DiagnosticRequest? Propagate(DiagnosticRequest? inherited) =>
        Active.Value is { } frame ? frame.Request : inherited;
    public static bool Applied => Active.Value?.Applied == true;
    public static void MarkApplied(string sessionId)
    {
        if (Active.Value is { Lease: not null } frame && frame.Lease.Request.SessionId == sessionId)
            frame.Applied = true;
    }
    public static (string? TraceId, OperationalExecutionIdentity Identity) Correlations =>
        (Active.Value?.TraceId, Active.Value?.Identity ?? default);
    public static void Record(Activity activity)
    {
        if (Active.Value is not { Lease: not null } frame) return;
        frame.TraceId ??= activity.TraceId.ToString();
        if (frame.Identity.ExecutionId is null)
            frame.Identity = new(activity.GetTagItem("yeshua.root_operation_id") as string,
                activity.GetTagItem("yeshua.operation_id") as string, activity.GetTagItem("yeshua.execution_id") as string,
                activity.GetTagItem("yeshua.causation_id") as string, frame.Lease.Request);
    }
    public static IDisposable Begin(DiagnosticLease? lease, DiagnosticRequest? admittedRequest = null)
    {
        var previous = Active.Value;
        Active.Value = new Frame(lease, admittedRequest);
        return new Scope(previous);
    }
    private sealed class Scope(Frame? previous) : IDisposable
    {
        public void Dispose() => Active.Value = previous;
    }
}
