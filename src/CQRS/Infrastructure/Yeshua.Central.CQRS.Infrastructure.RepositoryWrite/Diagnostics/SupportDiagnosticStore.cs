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
        work.Execute(@"IF NOT EXISTS(SELECT Id FROM PacoteEvidenciaDiagnostica WITH(UPDLOCK,HOLDLOCK)
                WHERE Id=@Id AND TenantID=@TenantId AND UserId=@UserId AND Deleted=0)
            INSERT INTO PacoteEvidenciaDiagnostica(Id,ManifestoJson,TenantID,UserId,Deleted,Changed,OperationalEntityId)
                VALUES(@Id,@json,@TenantId,@UserId,0,SYSUTCDATETIME(),@Id);",
            new { session.Id, session.TenantId, session.UserId, json });
    }

    public DiagnosticEvidenceBundle? LoadBundle(string sessionId, int tenantId, int userId)
    {
        var json = work.Query<string>("SELECT ManifestoJson FROM PacoteEvidenciaDiagnostica WHERE Id=@sessionId AND TenantID=@tenantId AND UserId=@userId AND Deleted=0",
            new { sessionId, tenantId, userId }).FirstOrDefault();
        return json is null ? null : JsonSerializer.Deserialize(json, SupportDiagnosticJson.Default.DiagnosticEvidenceBundle);
    }
}
