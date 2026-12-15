using Dominio.Migration;
using Dominio;
using Migration.Dominio.Schemas.CQRS;

namespace AppClinicas;

[Migration(000006)]
public sealed partial class M000006 : MigrationBase
{
    public override void Up()
    {
        // Nullable for legacy rows; the domain defaults new services to 1.
        // DSL DefaultValue is constructor-owned and would override a selected model.
        AlterEntity("Servico")
            .AddColumn("ModeloConsulta", "Modelo da consulta").Campo("ModeloConsulta").Documentacao(DocumentarCampoModeloConsultaDaEntidadeServico).Int()
            .Enumerable(1, "Psicologia completa").Enumerable(2, "Registro simplificado");
        AlterEntity("Profissional")
            .AddColumn("ServicoHabitualId", "Serviço habitual").Campo("ServicoHabitualId").Documentacao(DocumentarCampoServicoHabitualIdDaEntidadeProfissional).Int().FK("Servico", "Id").Immutable().EditFront(false);
        AlterEntity("Sesoes")
            .AddColumn("ServicoNome", "Serviço no agendamento").Campo("ServicoNome").Documentacao(DocumentarCampoServicoNomeDaEntidadeSesoes).Varchar(150, false).Immutable().EditFront(false)
            .AddColumn("ModeloConsulta", "Modelo da consulta").Campo("ModeloConsulta").Documentacao(DocumentarCampoModeloConsultaDaEntidadeSesoes).Int().Immutable().EditFront(false)
            .AddColumn("VersaoModeloConsulta", "Versão do modelo").Campo("VersaoModeloConsulta").Documentacao(DocumentarCampoVersaoModeloConsultaDaEntidadeSesoes).Int().Immutable().EditFront(false);

        var commands = AddUsecaseGroup("Clinica").AddUseCaseSubGrup("Atendimentos");
        commands.AddCommand("ConsultarServicosAgendamento", new ServicosAgendamentoInput(), new ServicosAgendamentoOutput())
            .Authorization(Authorization.User).AddScope("clinica.atendimentos").Documentacao(DocumentarMetodoConsultarServicosAgendamento);
        VincularParametrosDeConsultarServicosAgendamento(commands);
        commands.AddCommand("DefinirServicoHabitual", new ServicoHabitualInput(), new ServicoAgendamentoInfo())
            .Authorization(Authorization.User).AddScope("clinica.atendimentos").Documentacao(DocumentarMetodoDefinirServicoHabitual);
        VincularParametrosDeDefinirServicoHabitual(commands);
    }
    private static void DocumentarMetodoConsultarServicosAgendamento(Documentacao d) => d.Descricao("Lista os serviços disponíveis para agendar consultas, com seus modelos e versões.")
        .FuncionamentoERegras("Entrada vazia: envie {}. Escolha um item de servicos e use seu id, modeloConsulta e versaoModeloConsulta juntos no agendamento ou na previsão de recorrência. Não invente a versão nem confunda o modelo da consulta com um template de resumo.")
        .TermosRelacionados("serviço para consulta", "modelo de atendimento", "preparar agendamento", "recorrência")
        .RelacionarEntidade("Servico").RelacionarOperacao("Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas");
}

public sealed record ServicosAgendamentoInput();
public sealed record ServicoHabitualInput(int ServicoId = 0);
public sealed record ServicoAgendamentoInfo(int Id = 0, string Nome = "", int ModeloConsulta = 1, int VersaoModeloConsulta = 1);
public sealed class ServicosAgendamentoOutput
{
    public List<ServicoAgendamentoInfo> Servicos { get; set; } = [];
}
