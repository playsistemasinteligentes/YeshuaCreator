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

using Dominio;
using Dominio.Migration;
using Migration.Dominio.Schemas.CQRS;

namespace Yeshua.Studio.Central.Migrations;

[Migration(000006)]
public sealed class M000006 : MigrationBase
{
    public override void Up()
    {
        AddEntity("SessaoDiagnosticaChamado").InternalToUseCase("Central", "Suporte", "ExecutarDiagnosticoChamado")
            .AddColumn("Id", "Sessao").Varchar(32).Key()
            .AddColumn("ChamadoId", "Chamado").Varchar(32).NotNull()
            .AddColumn("EstadoJson", "Estado limitado").VarcharMax().ClassifyOperationalData(OperationalDataClassification.NeverCapture);
        AddEntity("PacoteEvidenciaDiagnostica").InternalToUseCase("Central", "Suporte", "ExecutarDiagnosticoChamado")
            .AddColumn("Id", "Sessao").Varchar(32).Key()
            .AddColumn("ManifestoJson", "Manifesto limitado").VarcharMax().ClassifyOperationalData(OperationalDataClassification.NeverCapture);
        var commands = AddUsecaseGroup("Central").AddUseCaseSubGrup("Suporte");
        foreach (var name in new[] { "IniciarDiagnosticoChamado", "ConsultarDiagnosticoChamado", "IniciarDemonstracaoChamado",
            "RegistrarEventosDiagnosticoChamado", "EncerrarDiagnosticoChamado" })
            commands.AddCommand(name, new DiagnosticoChamadoInput(), new DiagnosticoChamadoOutput()).Authorization(Authorization.User);
        commands.AddCommand("ExecutarDiagnosticoChamado", new ExecucaoDiagnosticoChamadoInput(), new DiagnosticoChamadoOutput()).Internal();
        // Reuse the Central's existing Outbox/Inbox queues and workers. The local
        // diagnostic delivery strategy handles this operation without broker I/O.
        commands.AddSaga("ConsolidarEvidenciaDiagnostica").AddStepGroup("evidencia")
            .AddStepWait("consolidarEvidenciaChamado")
                .AddOutBoxPollingWorker("ai.tasks", ExchangeType.topic, "audio.transcribe.outbox", "support.diagnostic.collect")
                .AddInboxListenerWorker("ai.results", ExchangeType.topic, "central.audio.transcribed.inbox", "central.diagnostic.collected");
    }
}

public class DiagnosticoChamadoInput
{
    public string ChamadoId { get; set; } = "";
    public string DiagnosticSessionId { get; set; } = "";
    public string EventosJson { get; set; } = "";
}
public sealed class ExecucaoDiagnosticoChamadoInput : DiagnosticoChamadoInput
{
    public string Operacao { get; set; } = "";
}
public sealed class DiagnosticoChamadoOutput
{
    public string SessaoJson { get; set; } = "";
    public string ManifestoJson { get; set; } = "";
}
