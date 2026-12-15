using Dominio.Migration;
using Dominio;
using Migration.Dominio.Schemas.CQRS;

namespace AppClinicas;

[Migration(000006)]
public sealed class M000006 : MigrationBase
{
    public override void Up()
    {
        // Nullable for legacy rows; the domain defaults new services to 1.
        // DSL DefaultValue is constructor-owned and would override a selected model.
        AlterEntity("Servico")
            .AddColumn("ModeloConsulta", "Modelo da consulta").Int()
            .Enumerable(1, "Psicologia completa").Enumerable(2, "Registro simplificado");
        AlterEntity("Profissional")
            .AddColumn("ServicoHabitualId", "Serviço habitual").Int().FK("Servico", "Id").Immutable().EditFront(false);
        AlterEntity("Sesoes")
            .AddColumn("ServicoNome", "Serviço no agendamento").Varchar(150).Immutable().EditFront(false)
            .AddColumn("ModeloConsulta", "Modelo da consulta").Int().Immutable().EditFront(false)
            .AddColumn("VersaoModeloConsulta", "Versão do modelo").Int().Immutable().EditFront(false);

        var commands = AddUsecaseGroup("Clinica").AddUseCaseSubGrup("Atendimentos");
        commands.AddCommand("ConsultarServicosAgendamento", new ServicosAgendamentoInput(), new ServicosAgendamentoOutput())
            .Authorization(Authorization.User).AddScope("clinica.atendimentos").Documentacao(DocumentarMetodoConsultarServicosAgendamento);
        commands.ParametroSaida("Servicos.ModeloConsulta").Documentacao(DocumentarParametroServicosModeloConsulta);
        commands.ParametroSaida("Servicos.VersaoModeloConsulta").Documentacao(DocumentarParametroServicosVersaoModeloConsulta);
        commands.AddCommand("DefinirServicoHabitual", new ServicoHabitualInput(), new ServicoAgendamentoInfo())
            .Authorization(Authorization.User).AddScope("clinica.atendimentos");
    }
    private static void DocumentarMetodoConsultarServicosAgendamento(Documentacao d) => d.Descricao("Lista os serviços disponíveis para agendar consultas, com seus modelos e versões.")
        .FuncionamentoERegras("Entrada vazia: envie {}. Escolha um item de servicos e use seu id, modeloConsulta e versaoModeloConsulta juntos no agendamento ou na previsão de recorrência. Não invente a versão nem confunda o modelo da consulta com um template de resumo.")
        .TermosRelacionados("serviço para consulta", "modelo de atendimento", "preparar agendamento", "recorrência")
        .RelacionarEntidade("Servico").RelacionarOperacao("Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas");
    private static void DocumentarParametroServicosModeloConsulta(Documentacao d) => d.Descricao("Código do modelo de atendimento deste serviço.")
        .Opcao(1, "Psicologia completa").Opcao(2, "Registro simplificado")
        .FuncionamentoERegras("Copie este valor junto do id do serviço e da versaoModeloConsulta ao preparar o agendamento.");
    private static void DocumentarParametroServicosVersaoModeloConsulta(Documentacao d) => d.Descricao("Versão do modelo de atendimento suportada para este serviço.")
        .FuncionamentoERegras("Use o valor retornado no mesmo item; não determine a versão a partir do código do modelo.");
}

public sealed record ServicosAgendamentoInput();
public sealed record ServicoHabitualInput(int ServicoId = 0);
public sealed record ServicoAgendamentoInfo(int Id = 0, string Nome = "", int ModeloConsulta = 1, int VersaoModeloConsulta = 1);
public sealed class ServicosAgendamentoOutput
{
    public List<ServicoAgendamentoInfo> Servicos { get; set; } = [];
}
