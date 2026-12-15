using Dominio;
using Dominio.Migration;
using Migration.Dominio.Schemas.CQRS;

namespace AppClinicas;

[Migration(000011)]
public sealed partial class M000011 : MigrationBase
{
    public override void Up()
    {
        // Historical prototype schema. M000012 migrates its data to the shared configuration model.
        AddEntity("ModeloResumo").Documentacao(DocumentarEntidadeModeloResumo).InternalToUseCase("Clinica", "Atendimentos", "PersistirModeloResumo")
            .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeModeloResumo).Varchar(32, false).Key()
            .AddColumn("Nome", "Nome").Campo("Nome").Documentacao(DocumentarCampoNomeDaEntidadeModeloResumo).Varchar(150, false).NotNull()
            .AddColumn("ConfiguracaoJson", "Instruções por campo").Campo("ConfiguracaoJson").Documentacao(DocumentarCampoConfiguracaoJsonDaEntidadeModeloResumo).VarcharMax().NotNull()
                .ClassifyOperationalData(OperationalDataClassification.NeverCapture)
            .AddColumn("Ativo", "Ativo").Campo("Ativo").Documentacao(DocumentarCampoAtivoDaEntidadeModeloResumo).Boolean().NotNull();
        AlterEntity("Servico").AddColumn("ModeloResumoId", "Template padrão do resumo").Campo("ModeloResumoId").Documentacao(DocumentarCampoModeloResumoIdDaEntidadeServico).Varchar(32, false);
        AlterEntity("Sesoes").AddColumn("ModeloResumoId", "Template do resumo").Campo("ModeloResumoId").Documentacao(DocumentarCampoModeloResumoIdDaEntidadeSesoes).Varchar(32, false)
            .Immutable().EditFront(false).VisivelFront(false);
        var commands = AddUsecaseGroup("Clinica").AddUseCaseSubGrup("Atendimentos");
        commands.AddCommand("PersistirModeloResumo", new SalvarModeloResumoInput(), new ModeloResumoInfo()).Internal();
        commands.AddCommand("ConsultarModelosResumo", new ConsultaModelosResumoInput(), new ConsultaModelosResumoOutput())
            .Description("Lista templates padrão instalados no banco e templates da própria clínica, com instruções e campos de destino.")
            .Authorization(Authorization.User).AddScope("clinica.atendimentos").Documentacao(DocumentarMetodoConsultarModelosResumo);
        VincularParametrosDeConsultarModelosResumo(commands);
        commands.AddCommand("SalvarModeloResumo", new SalvarModeloResumoInput(), new ModeloResumoInfo())
            .Description("Cria ou edita um template da clínica. Templates do sistema podem ser usados como base para uma cópia.")
            .Authorization(Authorization.User).AddScope("clinica.atendimentos").Documentacao(DocumentarMetodoSalvarModeloResumo);
        VincularParametrosDeSalvarModeloResumo(commands);
        commands.AddCommand("SelecionarModeloResumoConsulta", new SelecaoModeloResumoInput(), new SelecaoModeloResumoOutput()).ExcludeFromAgents()
            .Description("Troca o template da consulta antes de um novo processamento. ID vazio herda o padrão do serviço. Não altera gerações já solicitadas.")
            .Authorization(Authorization.User).AddScope("clinica.atendimentos");
    }
}
public sealed record ConsultaModelosResumoInput();
public sealed class ConsultaModelosResumoOutput
{
    public List<ModeloResumoInfo> Modelos { get; set; } = [];
    public List<CampoResumoDisponivelInfo> CamposDisponiveis { get; set; } = [];
}
public sealed class ModeloResumoInfo
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string OrientacaoGeral { get; set; } = "";
    public List<CampoResumoModeloInfo> Campos { get; set; } = [];
    public bool Sistema { get; set; }
    public bool Padrao { get; set; }
    public bool Ativo { get; set; } = true;
}
public sealed class CampoResumoModeloInfo
{
    public string Chave { get; set; } = "";
    public string Instrucao { get; set; } = "";
}
public sealed record CampoResumoDisponivelInfo(string Chave = "", string Titulo = "", int MaximoCaracteres = 0);
public sealed class SalvarModeloResumoInput
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string OrientacaoGeral { get; set; } = "";
    public List<CampoResumoModeloInfo> Campos { get; set; } = [];
    public bool Ativo { get; set; } = true;
}
public sealed record SelecaoModeloResumoInput(int SessaoId = 0, int Versao = 0, string ModeloResumoId = "");
public sealed record SelecaoModeloResumoOutput(int Versao = 0, string ModeloResumoId = "", string ModeloResumoEfetivoId = "");
