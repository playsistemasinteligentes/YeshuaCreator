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

using Dominio.Migration;

namespace Migration.Dominio.Migration;

[Migration(000010)]
public sealed class S000010 : MigrationBase
{
    public override void Up()
    {
        foreach (var entity in new[] { "ySaga", "ySagaStep", "yInbox", "yOutbox" })
            AlterEntity(entity)
                .AddColumn("DiagnosticSessionId", "Sessao diagnostica").Varchar(32).DefaultValue("#null").EditFront(false).VisivelFront(false)
                .AddColumn("DiagnosticPolicyRevision", "Revisao diagnostica").Varchar(32).DefaultValue("#null").EditFront(false).VisivelFront(false)
                .AddColumn("DiagnosticStartedAtUtc", "Inicio da cadeia diagnostica").DateTime().DefaultValue("#null").EditFront(false).VisivelFront(false);
    }
}
