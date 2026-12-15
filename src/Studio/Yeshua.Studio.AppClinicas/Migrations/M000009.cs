using Dominio;
using Dominio.Migration;
using Migration.Dominio.Schemas.CQRS;

namespace AppClinicas;

[Migration(000009)]
public sealed class M000009 : MigrationBase
{
    public override void Up()
    {
        var sessoes = AlterEntity("Sesoes")
            .AddColumn("RecorrenciaId", "Série de consultas").Varchar(32).Immutable().EditFront(false).VisivelFront(false);
        sessoes.Campo("RecorrenciaId").Documentacao(DocumentarCampoRecorrenciaIdDaEntidadeSesoes);
        // Tenant-scoped, internal persistence: no CRUD, lookup, menu or public metadata.
        AddEntity("PlanoRecorrenciaConsulta")
            .Documentacao(DocumentarEntidadePlanoRecorrenciaConsulta)
            .InternalToUseCase("Clinica", "Atendimentos", "ExecutarRecorrenciaConsultas")
            .AddColumn("Id", "ID").Varchar(32).Key()
            .AddColumn("ProfissionalId", "Profissional").Int().NotNull()
            .AddColumn("Plano", "Prévia").VarcharMax().NotNull().ClassifyOperationalData(OperationalDataClassification.NeverCapture)
            .AddColumn("ConfirmacaoHash", "Confirmação").Varchar(64)
            .AddColumn("Resultado", "Resultado").VarcharMax().ClassifyOperationalData(OperationalDataClassification.NeverCapture)
            .AddColumn("ExpiraEmUtc", "Validade da prévia").DateTime().NotNull();
        var commands = AddUsecaseGroup("Clinica").AddUseCaseSubGrup("Atendimentos");
        commands.AddCommand("PreverRecorrenciaConsultas", new RecorrenciaInput(), new RecorrenciaOutput())
            .Authorization(Authorization.User).AddScope("clinica.atendimentos").Documentacao(DocumentarMetodoPreverRecorrenciaConsultas);
        commands.ParametroEntrada(nameof(RecorrenciaInput.PacienteId)).Documentacao(DocumentarParametroPacienteId);
        commands.ParametroEntrada(nameof(RecorrenciaInput.ServicoId)).Documentacao(DocumentarParametroServicoId);
        commands.ParametroEntrada(nameof(RecorrenciaInput.ModeloConsulta)).Documentacao(DocumentarParametroModeloConsulta);
        commands.ParametroEntrada(nameof(RecorrenciaInput.VersaoModeloConsulta)).Documentacao(DocumentarParametroVersaoModeloConsulta);
        commands.ParametroEntrada(nameof(RecorrenciaInput.DataInicio)).Documentacao(DocumentarParametroDataInicio);
        commands.ParametroEntrada(nameof(RecorrenciaInput.DataFim)).Documentacao(DocumentarParametroDataFim);
        commands.ParametroEntrada(nameof(RecorrenciaInput.IntervaloDias)).Documentacao(DocumentarParametroIntervaloDias);
        commands.ParametroEntrada(nameof(RecorrenciaInput.DataFinal)).Documentacao(DocumentarParametroDataFinal);
        commands.ParametroEntrada(nameof(RecorrenciaInput.SessaoId)).Documentacao(DocumentarParametroSessaoIdDeRecorrenciaInput);
        commands.ParametroEntrada(nameof(RecorrenciaInput.SerieFutura)).Documentacao(DocumentarParametroSerieFutura);
        VincularDocumentacaoDosParametrosDeRecorrenciaOutput(commands);
        commands.AddCommand("ConfirmarRecorrenciaConsultas", new ConfirmacaoRecorrenciaInput(), new RecorrenciaOutput())
            .Authorization(Authorization.User).AddScope("clinica.atendimentos").Documentacao(DocumentarMetodoConfirmarRecorrenciaConsultas);
        commands.ParametroEntrada(nameof(ConfirmacaoRecorrenciaInput.PlanoId)).Documentacao(DocumentarParametroPlanoId);
        commands.ParametroEntrada(nameof(ConfirmacaoRecorrenciaInput.Revisado)).Documentacao(DocumentarParametroRevisado);
        commands.ParametroEntrada(nameof(ConfirmacaoRecorrenciaInput.Ocorrencias)).Documentacao(DocumentarParametroOcorrencias);
        commands.ParametroEntrada("Ocorrencias.Ordem").Documentacao(DocumentarParametroOcorrenciasOrdem);
        commands.ParametroEntrada("Ocorrencias.Agendar").Documentacao(DocumentarParametroOcorrenciasAgendar);
        commands.ParametroEntrada("Ocorrencias.DataInicio").Documentacao(DocumentarParametroDataInicio);
        commands.ParametroEntrada("Ocorrencias.DataFim").Documentacao(DocumentarParametroDataFim);
        VincularDocumentacaoDosParametrosDeRecorrenciaOutput(commands);
        commands.AddCommand("ExecutarRecorrenciaConsultas", new ExecucaoRecorrenciaInput(), new RecorrenciaOutput()).Internal();
    }

    private static void VincularDocumentacaoDosParametrosDeRecorrenciaOutput(UseCaseGroup commands)
    {
        commands.ParametroSaida(nameof(RecorrenciaOutput.PlanoId)).Documentacao(DocumentarParametroPlanoId);
        commands.ParametroSaida(nameof(RecorrenciaOutput.Confirmado)).Documentacao(DocumentarParametroConfirmado);
        commands.ParametroSaida("Ocorrencias.Ordem").Documentacao(DocumentarParametroOcorrenciasOrdem);
        commands.ParametroSaida("Ocorrencias.Conflito").Documentacao(DocumentarParametroOcorrenciasConflito);
        commands.ParametroSaida("Ocorrencias.SessaoId").Documentacao(DocumentarParametroOcorrenciasSessaoIdDeRecorrenciaOutput);
    }
    private static void DocumentarMetodoPreverRecorrenciaConsultas(Documentacao d) => d
        .Descricao("Prepara uma previsão de agendamento recorrente, sem confirmar as consultas.")
        .Objetivo("Permitir que o usuário revise todas as datas e resolva conflitos antes de confirmar uma série de consultas.")
        .MotivacaoEContexto("Use a partir da agenda para repetir consultas semanais ou quinzenais, alterar uma consulta futura ou reorganizar as próximas ocorrências de uma série.")
        .FuncionamentoERegras("Fluxo: consultar a agenda e os pacientes com ConsultarAtendimentos; escolher um serviço com ConsultarServicosAgendamento e usar seu modeloConsulta e versaoModeloConsulta; preencher paciente, serviço, horários, intervalo e data final; executar esta previsão; apresentar as ocorrências; depois chamar ConfirmarRecorrenciaConsultas com o planoId retornado e as escolhas revisadas. SessaoId=0 cria uma série; SessaoId existente com SerieFutura=false altera somente aquela consulta; SerieFutura=true altera as ocorrências futuras editáveis a partir da consulta escolhida. O usuário deve ter um único profissional vinculado na clínica. Datas e horas sem offset são locais de America/Sao_Paulo. O plano é gravado temporariamente por 30 minutos e ainda não agenda as ocorrências. Nunca invente IDs, modelo ou versão. Não exige superadministrador do datacenter; os acessos de negócio são verificados pela API.")
        .TermosRelacionados("recorrência", "repetir consultas", "agendar toda semana", "consulta semanal", "consultas quinzenais", "agendamento recorrente", "remarcar série", "próximas consultas")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarServicosAgendamento")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConfirmarRecorrenciaConsultas")
        .RelacionarEntidade("Paciente").RelacionarEntidade("Servico").RelacionarEntidade("Sesoes");
    private static void DocumentarMetodoConfirmarRecorrenciaConsultas(Documentacao d) => d
        .Descricao("Confirma as ocorrências revisadas de um plano de agendamento recorrente.")
        .Objetivo("Gravar as decisões do usuário depois da previsão, incluindo ajustes de horários e exclusão de ocorrências da seleção.")
        .FuncionamentoERegras("Execute PreverRecorrenciaConsultas primeiro. Use exatamente o planoId recebido; apresente datas, conflitos e possíveis cancelamentos ao usuário. Envie revisado=true somente após a revisão, com uma escolha para CADA ocorrência, sem omitir ou repetir ordem. Agendar=false não cria a ocorrência nova e cancela uma ocorrência existente selecionada para alteração. Horários podem ser ajustados, mas devem ser futuros, sem sobreposição e com duração de até oito horas. A API revalida a agenda: uma prévia sem conflitos não reserva horários. Plano expirado ou série modificada exige nova previsão e revisão. Repetir o MESMO plano com as MESMAS escolhas retorna o resultado já confirmado; escolhas diferentes após confirmação falham. Após timeout, o resultado pode ser desconhecido: preserve o plano e as escolhas e consulte a agenda; não crie automaticamente outra previsão. O retorno confirmado=true e os sessaoId identificam as consultas afetadas; preserva os acessos usuais da Clínica.")
        .TermosRelacionados("recorrência", "confirmar agendamento recorrente", "repetir consultas", "confirmar série", "agendar toda semana")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos");
    private static void DocumentarParametroPacienteId(Documentacao d) => d.Descricao("Identificador do paciente escolhido na clínica.")
        .FuncionamentoERegras("Obtenha o ID na lista de pacientes do painel ConsultarAtendimentos ou na consulta do cadastro Paciente. Se não existir, cadastre o paciente antes de agendar. Não substitua o ID pelo nome nem invente um número.")
        .RelacionarEntidade("Paciente").RelacionarCampo("Paciente", "Id").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos");
    private static void DocumentarParametroServicoId(Documentacao d) => d.Descricao("Identificador do serviço escolhido para as consultas.")
        .FuncionamentoERegras("Consulte ConsultarServicosAgendamento e use um serviço disponível. ModeloConsulta e VersaoModeloConsulta devem vir desse mesmo serviço.")
        .RelacionarEntidade("Servico").RelacionarCampo("Servico", "Id").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarServicosAgendamento");
    private static void DocumentarParametroModeloConsulta(Documentacao d) => d.Descricao("Código do modelo de atendimento do serviço selecionado.")
        .FuncionamentoERegras("Copie modeloConsulta do serviço retornado por ConsultarServicosAgendamento. É um ID de modelo, não o ID do template de resumo. Não use um valor arbitrário.")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarServicosAgendamento")
        .RelacionarParametroSaida("Clinica.Clinica.Atendimentos.ConsultarServicosAgendamento", "Servicos.ModeloConsulta");
    private static void DocumentarParametroVersaoModeloConsulta(Documentacao d) => d.Descricao("Versão do modelo de atendimento do serviço escolhido.")
        .FuncionamentoERegras("Copie versaoModeloConsulta do MESMO serviço e modelo retornados por ConsultarServicosAgendamento.")
        .RelacionarParametroSaida("Clinica.Clinica.Atendimentos.ConsultarServicosAgendamento", "Servicos.VersaoModeloConsulta");
    private static void DocumentarParametroDataInicio(Documentacao d) => d.Descricao("Data e hora local do início da consulta.")
        .Formato("local-date-time").Exemplo("\"2027-01-05T14:00\"")
        .FuncionamentoERegras("Use exatamente yyyy-MM-ddTHH:mm, sem segundos nem offset, no fuso America/Sao_Paulo. Não converta usando o fuso do dispositivo. O horário deve ser futuro.");
    private static void DocumentarParametroDataFim(Documentacao d) => d.Descricao("Data e hora local do término de UMA consulta; não é a data final da série.")
        .Formato("local-date-time").Exemplo("\"2027-01-05T15:00\"")
        .FuncionamentoERegras("Use exatamente yyyy-MM-ddTHH:mm, sem segundos nem offset, em America/Sao_Paulo. Deve ser posterior a DataInicio, com duração de até oito horas.");
    private static void DocumentarParametroIntervaloDias(Documentacao d) => d.Descricao("Intervalo em dias entre as consultas da série.")
        .Opcao(7, "Semanal: uma consulta a cada sete dias.")
        .Opcao(14, "Quinzenal: uma consulta a cada quatorze dias.").Exemplo("7")
        .TermosRelacionados("periodicidade", "toda semana", "quinzenal");
    private static void DocumentarParametroDataFinal(Documentacao d) => d.Descricao("Último dia permitido para inícios de consultas da série, inclusive.")
        .Formato("date").Exemplo("\"2027-02-02\"")
        .FuncionamentoERegras("Informe yyyy-MM-dd. É o limite da série, não a duração ou o horário final de cada consulta. Deve permitir ao menos a primeira ocorrência; a expansão tem limite de 260 ocorrências.");
    private static void DocumentarParametroSessaoIdDeRecorrenciaInput(Documentacao d) => d.Descricao("Consulta existente que inicia uma alteração; zero para criar uma série nova.")
        .FuncionamentoERegras("Para editar, obtenha a sessão na agenda. Deve ser futura, editável e pertencer ao profissional autenticado. A edição preserva o paciente da consulta.").RelacionarEntidade("Sesoes");
    private static void DocumentarParametroSerieFutura(Documentacao d) => d.Descricao("Alcance da alteração a partir da sessão escolhida.")
        .Opcao(false, "Somente a consulta indicada; também usado ao criar uma série com SessaoId=0.")
        .Opcao(true, "Ocorrências futuras editáveis da série a partir de SessaoId; exige sessão de uma série.");
    private static void DocumentarParametroPlanoId(Documentacao d) => d.Descricao("Identificador do plano retornado pela previsão.")
        .FuncionamentoERegras("Preserve literalmente o valor retornado. Vinculado ao usuário/profissional e à clínica; a previsão expira em 30 minutos. Não gere um identificador por conta própria.");
    private static void DocumentarParametroRevisado(Documentacao d) => d.Descricao("Confirma que o usuário revisou as ocorrências e suas decisões.")
        .FuncionamentoERegras("Envie true somente após apresentar e revisar o plano; false é rejeitado pela confirmação.");
    private static void DocumentarParametroOcorrencias(Documentacao d) => d.Descricao("Lista completa das escolhas revisadas para as ocorrências da previsão.")
        .FuncionamentoERegras("Uma escolha para cada ordem retornada, sem duplicatas ou omissões; cada item leva ordem, dataInicio, dataFim e agendar. Preserve as mesmas escolhas ao recuperar um resultado de rede desconhecido.");
    private static void DocumentarParametroOcorrenciasOrdem(Documentacao d) => d.Descricao("Posição da ocorrência dentro do plano, iniciando em zero.")
        .FuncionamentoERegras("Use a ordem retornada pela previsão; não renumere quando decidir não agendar uma ocorrência.");
    private static void DocumentarParametroOcorrenciasAgendar(Documentacao d) => d.Descricao("Decisão do usuário de manter esta ocorrência no agendamento.")
        .Opcao(true, "Agendar ou manter a ocorrência no plano confirmado.")
        .Opcao(false, "Não agendar a ocorrência nova ou cancelar a ocorrência existente abrangida pela alteração.");
    private static void DocumentarParametroConfirmado(Documentacao d) => d.Descricao("Indica se as decisões já foram efetivamente confirmadas.")
        .Opcao(false, "Apenas previsão; ainda precisa da confirmação revisada.")
        .Opcao(true, "Confirmação concluída; confira as ocorrências e IDs retornados.");
    private static void DocumentarParametroOcorrenciasConflito(Documentacao d) => d.Descricao("Indica sobreposição encontrada na previsão para esta ocorrência.")
        .FuncionamentoERegras("Revise a ocorrência, altere o horário ou escolha não agendar. A API revalida conflitos na confirmação.");
    private static void DocumentarParametroOcorrenciasSessaoIdDeRecorrenciaOutput(Documentacao d) => d.Descricao("Identificador da consulta correspondente à ocorrência.")
        .FuncionamentoERegras("Na previsão de nova consulta pode ser zero. Na confirmação, use os IDs retornados para conferir as consultas na agenda.");
    private static void DocumentarEntidadePlanoRecorrenciaConsulta(Documentacao d) => d.Descricao("Plano interno temporário de revisão de consultas recorrentes.")
        .FuncionamentoERegras("Guarda a previsão, sua validade e o recibo de confirmação para o usuário e profissional da clínica. Não é um cadastro público nem permite CRUD direto.")
        .RelacionarEntidade("Sesoes");
    private static void DocumentarCampoRecorrenciaIdDaEntidadeSesoes(Documentacao d) => d.Descricao("Identifica as consultas pertencentes à mesma série recorrente.")
        .FuncionamentoERegras("Gerado pela confirmação; não deve ser preenchido manualmente pelo agente. Para alterar a série, use SessaoId de uma ocorrência e SerieFutura=true na previsão.")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas");
}

// Dates without an offset are wall-clock values in America/Sao_Paulo, never browser-local.
public sealed record RecorrenciaInput(int PacienteId = 0, int ServicoId = 0, int ModeloConsulta = 0,
    int VersaoModeloConsulta = 0, string DataInicio = "", string DataFim = "", int IntervaloDias = 7,
    string DataFinal = "", int SessaoId = 0, bool SerieFutura = false);
public sealed class ConfirmacaoRecorrenciaInput
{
    public string PlanoId { get; set; } = "";
    public bool Revisado { get; set; }
    public List<EscolhaRecorrenciaInfo> Ocorrencias { get; set; } = [];
}
public sealed class ExecucaoRecorrenciaInput
{
    public bool Confirmar { get; set; }
    public RecorrenciaInput Pedido { get; set; } = new();
    public ConfirmacaoRecorrenciaInput Confirmacao { get; set; } = new();
}
public sealed class RecorrenciaOutput
{
    public string PlanoId { get; set; } = "";
    public bool Confirmado { get; set; }
    public List<OcorrenciaRecorrenciaInfo> Ocorrencias { get; set; } = [];
}
public sealed record EscolhaRecorrenciaInfo(int Ordem = 0, string DataInicio = "", string DataFim = "", bool Agendar = true);
public sealed record OcorrenciaRecorrenciaInfo(int Ordem = 0, int SessaoId = 0, string DataInicio = "", string DataFim = "", bool Agendar = true, bool Conflito = false);
