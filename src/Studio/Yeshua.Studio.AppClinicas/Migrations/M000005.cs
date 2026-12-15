using Dominio.Migration;
using Migration.Dominio.Schemas.CQRS;
using Dominio;

namespace AppClinicas;

[Migration(000005)]
public sealed class M000005 : MigrationBase
{
    public override void Up()
    {
        AlterEntity("Profissional")
            .AddColumn("UsuarioAcessoId", "Usuário de acesso").Int().FK("yUser", "Id").Immutable().EditFront(false).VisivelFront(false);
        AlterEntity("Sesoes").AlterColumn("StatusAgendamento", "Status do Agendamento").Int().Group("Agenda")
            .Enumerable(0, "EmConciliacaoDeHorarios").Enumerable(1, "Confirmada")
            .Enumerable(2, "Realizada").Enumerable(3, "Cancelada").Enumerable(4, "NaoCompareceu");
        AlterEntity("Sesoes")
            .AddColumn("AtendimentoIniciadoEm", "Início real").DateTime().EditFront(false)
            .AddColumn("AtendimentoEncerradoEm", "Fim real").DateTime().EditFront(false)
            .AddColumn("VersaoAtendimento", "Versão").Int().NotNull().DefaultValue("0").EditFront(false)
            .AddColumn("RegistroFinalizadoEm", "Registro finalizado em").DateTime().EditFront(false)
            .AddColumn("RegistroFinalizadoPorUserId", "Revisado por").Int().FK("yUser", "Id").EditFront(false)
            .AddColumn("SugestoesIncorporadas", "Origem das sugestões").VarcharMax().EditFront(false);
        AddEntity("RevisaoRegistroSessao").AddModule("PSI")
            .AddColumn("Id", "ID").Int().Incremento().Key()
            .AddColumn("SessaoId", "Sessão").Int().FK("Sesoes", "Id").NotNull()
            .AddColumn("Versao", "Versão").Int().NotNull()
            .AddColumn("AutorUserId", "Autor").Int().FK("yUser", "Id").NotNull()
            .AddColumn("RevisadoEm", "Revisado em").DateTime().NotNull()
            .AddColumn("Motivo", "Motivo da correção").Varchar(1000)
            .AddColumn("Registro", "Registro revisado").VarcharMax().NotNull();

        AddCustomPage("PSI", "Atendimentos", "clinica-atendimentos", "clinica.atendimentos", "Atendimento");
        var commands = AddUsecaseGroup("Clinica").AddUseCaseSubGrup("Atendimentos");
        commands.AddCommand("ConsultarAtendimentos", new ConsultaPainelInput(), new PainelOutput())
            .Description("Consulta a agenda e os atendimentos do profissional vinculado ao usuário e tenant autenticados. Informe Data e, opcionalmente, SessaoId. Não altera registros clínicos.")
            .Authorization(Authorization.User).AddScope("clinica.atendimentos").ExposeToAgents().Documentacao(DocumentarMetodoConsultarAtendimentos);
        commands.ParametroEntrada(nameof(ConsultaPainelInput.Data)).Documentacao(DocumentarParametroDataDeConsultarAtendimentos);
        commands.AddCommand("AgendarAtendimento", new AgendaInput(), new AlteracaoOutput()).Authorization(Authorization.User).AddScope("clinica.atendimentos")
            .Documentacao(DocumentarMetodoAgendarAtendimento);
        foreach (var name in new[] { "IniciarAtendimento", "EncerrarAtendimento", "CancelarAtendimento", "RegistrarFalta" })
            commands.AddCommand(name, new VersaoInput(), new AlteracaoOutput()).Authorization(Authorization.User).AddScope("clinica.atendimentos");
        foreach (var name in new[] { "SalvarRegistro", "FinalizarRegistro", "CorrigirRegistro" })
            commands.AddCommand(name, new RegistroInput(), new AlteracaoOutput()).Authorization(Authorization.User).AddScope("clinica.atendimentos");
        commands.AddCommand("VincularProfissional", new VinculoInput(), new AlteracaoOutput()).Authorization(Authorization.User).AddScope("clinica.atendimentos.configurar");
    }
    private static void DocumentarMetodoConsultarAtendimentos(Dominio.Documentacao d) => d
        .Descricao("Consulta a agenda, os pacientes e a configuração do profissional da clínica autenticada.")
        .Objetivo("Ponto de partida para escolher um paciente, verificar a agenda e iniciar um agendamento simples ou recorrente.")
        .FuncionamentoERegras("Informe o dia em Data e, opcionalmente, uma SessaoId para detalhar a consulta. Use os IDs dos pacientes devolvidos; obtenha o serviço e modelo em ConsultarServicosAgendamento. Para repetir consultas, use PreverRecorrenciaConsultas e depois ConfirmarRecorrenciaConsultas após revisão. Se configuracaoNecessaria=true, leia configuracaoMotivo e resolva o vínculo do profissional antes de agendar. Não pressupõe privilégio de datacenter.")
        .TermosRelacionados("agenda", "consultório", "agendar consulta", "agendamento recorrente", "repetir consultas")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarServicosAgendamento");
    private static void DocumentarParametroDataDeConsultarAtendimentos(Dominio.Documentacao d) => d.Descricao("Dia da agenda no fuso America/Sao_Paulo.")
        .Formato("date").Exemplo("\"2027-01-05\"").FuncionamentoERegras("Use yyyy-MM-dd; escolha o dia conforme o pedido do usuário.");
    private static void DocumentarMetodoAgendarAtendimento(Dominio.Documentacao d) => d
        .Descricao("Agenda uma única consulta com o paciente e serviço escolhidos.")
        .FuncionamentoERegras("Consulte a agenda e os serviços disponíveis antes de preencher o pedido. Para uma sequência semanal ou quinzenal, NÃO repita esta operação em um loop: use PreverRecorrenciaConsultas, revise as ocorrências e confirme com ConfirmarRecorrenciaConsultas. Os formatos de horários desta operação simples não devem ser presumidos como iguais aos da recorrência; consulte os contratos e a documentação da operação escolhida.")
        .TermosRelacionados("agendar consulta", "marcar atendimento", "consulta individual", "repetir consultas")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarServicosAgendamento")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas");
}

public sealed record ConsultaPainelInput(string Data = "", int SessaoId = 0);
public sealed record AgendaInput(int PacienteId = 0, string DataInicio = "", string DataFim = "", int ServicoId = 0, int ModeloConsulta = 0, int VersaoModeloConsulta = 0);
public sealed record VersaoInput(int SessaoId = 0, int Versao = 0);
public sealed record VinculoInput(int ProfissionalId = 0, int UsuarioId = 0);
public sealed record AlteracaoOutput(int SessaoId = 0, int Versao = 0);
public sealed record RegistroInput(int SessaoId = 0, int Versao = 0, string Prontuario = "", string QueixaPrincipal = "",
    string RegistroDocumental = "", string ObjetivosCurtoPrazo = "", string ObjetivosLongoPrazo = "",
    string ExerciciosTarefasSugeridas = "", string EncaminhamentoOutrosProfissionais = "",
    string FrequenciaSugeridaSessooes = "", string InformacoesRelevantesFuturasConsultas = "",
    bool Revisado = false, string Motivo = "", int IncorporarSagaId = 0);
public sealed class PainelOutput
{
    public bool ConfiguracaoNecessaria { get; set; }
    public string ConfiguracaoMotivo { get; set; } = "";
    public int ProfissionalId { get; set; }
    public string ProfissionalNome { get; set; } = "";
    public int ServicoHabitualId { get; set; }
    public string ServicoHabitualNome { get; set; } = "";
    public int ModeloConsultaHabitual { get; set; }
    public int VersaoModeloConsultaHabitual { get; set; }
    public List<AgendaAtendimentoInfo> Agenda { get; set; } = [];
    public List<PacienteAtendimentoInfo> Pacientes { get; set; } = [];
    public List<RegistroAtendimentoInfo> Atual { get; set; } = [];
    public List<RegistroAtendimentoInfo> Historico { get; set; } = [];
    public List<AudioAtendimentoInfo> Audios { get; set; } = [];
}
public sealed record PacienteAtendimentoInfo(int Id = 0, string Nome = "");
public sealed record AgendaAtendimentoInfo(int Id = 0, string Paciente = "", string DataInicio = "", string DataFim = "",
    int StatusAgendamento = 0, int StatusProntuario = 0, bool Pendente = false);
public sealed record RegistroAtendimentoInfo(int Id = 0, int PacienteId = 0, string Paciente = "", string DataNascimento = "",
    string DataInicio = "", string DataFim = "", int StatusAgendamento = 0, int StatusProntuario = 0, int Versao = 0,
    string AtendimentoIniciadoEm = "", string AtendimentoEncerradoEm = "", string RegistroFinalizadoEm = "",
    string Prontuario = "", string QueixaPrincipal = "", string RegistroDocumental = "", string ObjetivosCurtoPrazo = "",
    string ObjetivosLongoPrazo = "", string ExerciciosTarefasSugeridas = "", string EncaminhamentoOutrosProfissionais = "",
    string FrequenciaSugeridaSessooes = "", string InformacoesRelevantesFuturasConsultas = "", string SugestoesIncorporadas = "",
    int ServicoId = 0, string ServicoNome = "", int ModeloConsulta = 1, int VersaoModeloConsulta = 1,
    int TemplateResumoPadraoId = 0);
public sealed record AudioAtendimentoInfo(int SagaId = 0, string Data = "", string Status = "", string Transcricao = "",
    string Prontuario = "", string QueixaPrincipal = "", string RegistroDocumental = "", int StepFalhouId = 0,
    string ModeloResumoId = "", string ModeloResumoNome = "", List<SugestaoCampoResumoInfo>? CamposResumo = null);
public sealed record SugestaoCampoResumoInfo(string Chave = "", string Titulo = "", string Texto = "");
