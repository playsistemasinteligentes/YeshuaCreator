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

[Migration(000007)]
public sealed class M000007 : MigrationBase
{
    public override void Up()
    {
        var support = AddUsecaseGroup("Central").AddUseCaseSubGrup("Suporte");
        support.AddCommand("RegistrarEvidenciasDiagnosticoChamado", new EvidenciaDiagnosticaInput(), new DiagnosticoChamadoOutput())
            .Description("Registra snapshot estrutural sanitizado na coleta do proprio usuario e tenant. Imagem derivada exige revisao explicita; nao recebe valores de formulario, DOM ou pixels originais.")
            .Authorization(Authorization.User);
        support.AddCommand("ConsultarColetasDiagnosticasChamado", new ColetasDiagnosticasInput(), new ColetasDiagnosticasOutput())
            .Description("Lista ate vinte coletas vinculadas a um chamado do proprio usuario e tenant, sem conteudo de anexos.").Authorization(Authorization.User);
        support.AddCommand("ConsultarArtefatoDiagnosticoChamado", new ArtefatoDiagnosticoInput(), new ArtefatoDiagnosticoOutput())
            .Description("Consulta uma imagem sanitizada previamente revisada na propria coleta, verificando identidade, prazo de sete dias e hash. Nao concede acesso a Loki ou Tempo.").Authorization(Authorization.User);
    }
}
public sealed class EvidenciaDiagnosticaInput
{
    public string DiagnosticSessionId { get; set; } = "";
    public string SnapshotJson { get; set; } = "";
    public bool ImagemRevisada { get; set; }
}
public sealed class ColetasDiagnosticasInput { public string ChamadoId { get; set; } = ""; }
public sealed class ColetasDiagnosticasOutput { public string ColetasJson { get; set; } = ""; }
public sealed class ArtefatoDiagnosticoInput
{
    public string DiagnosticSessionId { get; set; } = "";
    public string ArtifactId { get; set; } = "";
}
public sealed class ArtefatoDiagnosticoOutput { public string ArtefatoJson { get; set; } = ""; }
