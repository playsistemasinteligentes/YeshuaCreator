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

using RepositoryInterfaces.Diagnostics;
using RepositoryInterfaces.Patterns.UnitOfWork;
using System.Text.Json;

namespace Central.Repository.Diagnostics;

public sealed class SupportDiagnosticStore(IUnitOfWork work) : ISupportDiagnosticStore
{
    public void Lock(string sessionId, int tenantId, int userId) => work.Query<string>(
        "SELECT Id FROM SessaoDiagnosticaChamado WITH(UPDLOCK,HOLDLOCK) WHERE Id=@sessionId AND TenantID=@tenantId AND UserId=@userId AND Deleted=0",
        new { sessionId, tenantId, userId }).ToList();

    public SupportDiagnosticSession? Load(string sessionId, int tenantId, int userId)
    {
        var json = work.Query<string>("SELECT EstadoJson FROM SessaoDiagnosticaChamado WHERE Id=@sessionId AND TenantID=@tenantId AND UserId=@userId AND Deleted=0",
            new { sessionId, tenantId, userId }).FirstOrDefault();
        return json is null ? null : JsonSerializer.Deserialize(json, SupportDiagnosticJson.Default.SupportDiagnosticSession);
    }

    public void Save(SupportDiagnosticSession session)
    {
        var json = JsonSerializer.Serialize(session, SupportDiagnosticJson.Default.SupportDiagnosticSession);
        // The transaction and range lock serialize creation, budgets, transitions and event deduplication.
        work.Execute(@"UPDATE SessaoDiagnosticaChamado SET EstadoJson=@json,Changed=SYSUTCDATETIME()
            WHERE Id=@Id AND TenantID=@TenantId AND UserId=@UserId AND Deleted=0;
            IF @@ROWCOUNT=0 INSERT INTO SessaoDiagnosticaChamado
                (Id,ChamadoId,EstadoJson,TenantID,UserId,Deleted,Changed,OperationalEntityId)
                VALUES(@Id,@ChamadoId,@json,@TenantId,@UserId,0,SYSUTCDATETIME(),@Id);",
            new { session.Id, session.ChamadoId, session.TenantId, session.UserId, json });
    }

    public void SaveBundle(SupportDiagnosticSession session, DiagnosticEvidenceBundle bundle)
    {
        var json = JsonSerializer.Serialize(bundle, SupportDiagnosticJson.Default.DiagnosticEvidenceBundle);
        work.Execute(@"UPDATE PacoteEvidenciaDiagnostica WITH(UPDLOCK,HOLDLOCK) SET ManifestoJson=@json,Changed=SYSUTCDATETIME()
                WHERE Id=@Id AND TenantID=@TenantId AND UserId=@UserId AND Deleted=0;
            IF @@ROWCOUNT=0 INSERT INTO PacoteEvidenciaDiagnostica(Id,ManifestoJson,TenantID,UserId,Deleted,Changed,OperationalEntityId)
                VALUES(@Id,@json,@TenantId,@UserId,0,SYSUTCDATETIME(),@Id);",
            new { session.Id, session.TenantId, session.UserId, json });
    }

    public DiagnosticEvidenceBundle? LoadBundle(string sessionId, int tenantId, int userId)
    {
        var json = work.Query<string>("SELECT ManifestoJson FROM PacoteEvidenciaDiagnostica WHERE Id=@sessionId AND TenantID=@tenantId AND UserId=@userId AND Deleted=0",
            new { sessionId, tenantId, userId }).FirstOrDefault();
        return json is null ? null : JsonSerializer.Deserialize(json, SupportDiagnosticJson.Default.DiagnosticEvidenceBundle);
    }
    public IReadOnlyList<DiagnosticSessionReference> ListByTicket(string chamadoId, int tenantId, int userId)
    {
        // Bounded, actor-scoped metadata. Never return another caller's session body or attachment.
        return work.Query<DiagnosticSessionReference>(@"SELECT TOP(20) s.Id,s.ChamadoId,
            JSON_VALUE(s.EstadoJson,'$.application') Application,JSON_VALUE(s.EstadoJson,'$.status') Status,
            TRY_CONVERT(datetimeoffset,JSON_VALUE(s.EstadoJson,'$.startedAtUtc')) StartedAtUtc,
            JSON_VALUE(b.ManifestoJson,'$.completeness') Completeness
            FROM SessaoDiagnosticaChamado s LEFT JOIN PacoteEvidenciaDiagnostica b
                ON b.Id=s.Id AND b.TenantID=@tenantId AND b.UserId=@userId AND b.Deleted=0
            WHERE s.ChamadoId=@chamadoId AND s.TenantID=@tenantId AND s.UserId=@userId AND s.Deleted=0
            ORDER BY s.Changed DESC", new { chamadoId, tenantId, userId }).ToArray();
    }

}
