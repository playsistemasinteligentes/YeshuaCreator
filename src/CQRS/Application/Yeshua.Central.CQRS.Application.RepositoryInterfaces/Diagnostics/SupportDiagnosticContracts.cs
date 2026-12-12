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

using Dominio.Operational;
using System.Text.Json.Serialization;

namespace RepositoryInterfaces.Diagnostics;

internal static class SupportDiagnosticSpecification
{
    public static IReadOnlyDictionary<string, string> Values { get; } =
        new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(new Dictionary<string, string>
        {
            ["standard"] = "OPERATIONAL_SUPPORT_ADOPTION_STANDARD",
            ["gates"] = "G3,G4,G5,G6,G7", ["depths"] = "D2",
            ["severities"] = "Information,Warning,Error", ["modes"] = "notApplicable",
            ["dataClassification"] = "SafeMetadata,IdentifierOnly; NeverCapture excluded",
            ["identities"] = "Application,TenantId,UserId,DiagnosticSessionId,PolicyRevision,TraceId,RootOperationId,OperationId,ExecutionId",
            ["technicalOutcomes"] = "Success,Failure", ["businessOutcomes"] = "notApplicable",
            ["evidence"] = "DiagnosticEvidenceBundle"
        });
}


public sealed class SupportDiagnosticSession
{
    [JsonPropertyName("_operationalSpecification")]
    public IReadOnlyDictionary<string, string> Specification => SupportDiagnosticSpecification.Values;
    public string Id { get; set; } = "";
    public string ChamadoId { get; set; } = "";
    public int TenantId { get; set; }
    public int UserId { get; set; }
    public string Application { get; set; } = "";
    public string PolicyRevision { get; set; } = "";
    public string Status { get; set; } = "Preparing";
    public DateTimeOffset StartedAtUtc { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? ReadyAtUtc { get; set; }
    public DateTimeOffset? RecordingAtUtc { get; set; }
    public DateTimeOffset? StoppedAtUtc { get; set; }
    public DateTimeOffset? DrainUntilUtc { get; set; }
    public int MaximumCaptures { get; set; } = 500;
    public bool CaptureLimitReached { get; set; }
    public int FrontCapturedCount => Timeline.Count;
    public int BackendCaptureBudgetAllocated => Participants.Count * 50;
    public List<DiagnosticTimelineEvent> Timeline { get; set; } = [];
    public List<DiagnosticParticipant> Participants { get; set; } = [];
    public List<DiagnosticLayer> Readiness { get; set; } = [];
    public List<DiagnosticAudit> Audit { get; set; } = [];
    public List<DiagnosticScreenSnapshot> Snapshots { get; set; } = [];
    public List<DiagnosticArtifact> Artifacts { get; set; } = [];
    public DiagnosticStopReceipt? StopReceipt { get; set; }
    public string[] AuthorizedFields { get; set; } = ["Status", "Phase", "Type", "Size", "Presence", "Validation"];
}

public sealed record DiagnosticLayer(string Layer, bool Ready, string Evidence);
public sealed record DiagnosticParticipant(string InstanceId, string Application, string Environment, string Version, string CommitSha);
public sealed record DiagnosticAudit(string Action, DateTimeOffset AtUtc, int UserId);
public sealed record DiagnosticFieldMetadata(string Name, string Classification);
public sealed record DiagnosticTimelineEvent(
    string Id, DateTimeOffset Timestamp, string Kind, string Application, string Screen, string Action,
    string? Entity = null, string? RecordId = null, string? Endpoint = null, string? Method = null,
    int? Status = null, int? DurationMs = null, string? TraceId = null, string? RootOperationId = null,
    string? OperationId = null, string? ExecutionId = null, bool? Visible = null, string? ErrorCode = null,
    string? Version = null, bool? PolicyApplied = null, string? Module = null, string? ScreenTitle = null,
    string? RouteTemplate = null, string? CausationEventId = null, IReadOnlyList<DiagnosticFieldMetadata>? Fields = null, string? Tab = null, string? ActionName = null,
    string? RequestEventId = null);

public sealed record DiagnosticCorrelation(string TraceId, string RootOperationId, string OperationId, string ExecutionId);
public sealed record DiagnosticEvidenceSummary(int? LogCount, string[] TraceIds, string[] Gaps)
{
    public DiagnosticCorrelation[] LogCorrelations { get; init; } = [];
    public DiagnosticCorrelation[] TraceCorrelations { get; init; } = [];
}
public sealed record DiagnosticCoverage(string EventId, DiagnosticCorrelation? Expected, bool LogConfirmed, bool TraceConfirmed);
// Only scoped identities/window cross the delivery boundary; no narration or raw logs.
public sealed record DiagnosticCollectionRequest(string SessionId, string ChamadoId, string PolicyRevision,
    int TenantId, int UserId, DateTimeOffset FromUtc, DateTimeOffset ToUtc);
public sealed record DiagnosticCollectionResult(DiagnosticCollectionRequest Request, DiagnosticEvidenceSummary Summary);
public sealed record DiagnosticStopReceipt(IReadOnlyList<string> PendingEventIds, bool CaptureGap);
// Explicit structural metadata only: never DOM, field values, text or source pixels.
public sealed record DiagnosticSnapshotField(string Name, string Classification, bool Visible, bool Enabled);
public sealed record DiagnosticScreenSnapshot(string Id, DateTimeOffset Timestamp, string Application, string Screen,
    string View, bool Visible, IReadOnlyList<DiagnosticSnapshotField> Fields, string? CausationEventId = null);
public sealed record DiagnosticArtifact(string Id, string Kind, string Classification, string ContentType,
    DateTimeOffset CreatedAtUtc, DateTimeOffset ExpiresAtUtc, long SizeBytes, string Sha256, int ApprovedBy,
    string SnapshotId);
public sealed record DiagnosticArtifactContent(DiagnosticArtifact Metadata, string Content);
public sealed record DiagnosticClassification(string Code, string Confidence, string[] EventIds, string Explanation);
public sealed record DiagnosticSessionReference(string Id, string ChamadoId, string Application, string Status,
    DateTimeOffset StartedAtUtc, string? Completeness);
public sealed record DiagnosticNarrationReference(string ChamadoId, int UploadId, string Classification,
    string Access, DateTimeOffset? AudioExpiresAtUtc, long? SizeBytes, string Integrity);
public sealed record DiagnosticEvidenceBundle(int ContractVersion, string SessionId, string ChamadoId,
    DateTimeOffset FromUtc, DateTimeOffset ToUtc, string Completeness, string Conclusion,
    IReadOnlyList<DiagnosticTimelineEvent> Timeline, IReadOnlyList<DiagnosticParticipant> Builds,
    string LokiQuery, string TempoQuery, DiagnosticEvidenceSummary Summary, string[] Gaps)
{
    [JsonPropertyName("_operationalSpecification")]
    public IReadOnlyDictionary<string, string> Specification => SupportDiagnosticSpecification.Values;
    public string PolicyRevision { get; init; } = "";
    public DiagnosticNarrationReference? Narration { get; init; }
    public DateTimeOffset? UpdatedAtUtc { get; init; }
    public DiagnosticCoverage[] Coverage { get; init; } = [];
    public IReadOnlyList<DiagnosticScreenSnapshot> Snapshots { get; init; } = [];
    public IReadOnlyList<DiagnosticArtifact> Artifacts { get; init; } = [];
    public DiagnosticClassification[] Classifications { get; init; } = [];
}

public interface ISupportDiagnosticStore
{
    void Lock(string sessionId, int tenantId, int userId);
    SupportDiagnosticSession? Load(string sessionId, int tenantId, int userId);
    void Save(SupportDiagnosticSession session);
    void SaveBundle(SupportDiagnosticSession session, DiagnosticEvidenceBundle bundle);
    DiagnosticEvidenceBundle? LoadBundle(string sessionId, int tenantId, int userId);
    IReadOnlyList<DiagnosticSessionReference> ListByTicket(string chamadoId, int tenantId, int userId);
}

public interface ISupportDiagnosticProbe
{
    Task<IReadOnlyList<DiagnosticLayer>> CheckAsync(SupportDiagnosticSession session, CancellationToken token);
    Task<DiagnosticEvidenceSummary> SummarizeAsync(SupportDiagnosticSession session, string lokiQuery,
        string tempoQuery, CancellationToken token);
}

public interface ISupportDiagnosticCollector
{
    Task<DiagnosticCollectionResult> CollectAsync(DiagnosticCollectionRequest request, CancellationToken token);
}

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(SupportDiagnosticSession))]
[JsonSerializable(typeof(List<DiagnosticTimelineEvent>))]
[JsonSerializable(typeof(DiagnosticEvidenceBundle))]
[JsonSerializable(typeof(DiagnosticScreenSnapshot))]
[JsonSerializable(typeof(DiagnosticStopReceipt))]
[JsonSerializable(typeof(DiagnosticCollectionRequest))]
[JsonSerializable(typeof(DiagnosticCollectionResult))]
[JsonSerializable(typeof(DiagnosticArtifactContent))]
[JsonSerializable(typeof(IReadOnlyList<DiagnosticSessionReference>))]
public partial class SupportDiagnosticJson : JsonSerializerContext { }
