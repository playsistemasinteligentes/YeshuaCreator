using Dominio;

namespace AppClinicas;

// Declarações documentais constantes, avaliadas somente na exportação offline.
public sealed partial class M000006
{
    private static void DocumentarCampoModeloConsultaDaEntidadeServico(Documentacao d) => d.Descricao("Modelo de atendimento: 1 psicologia completa, 2 registro simplificado. É diferente do template de resumo; para agendar copie modelo e versão do mesmo serviço retornado por ConsultarServicosAgendamento.");
    private static void DocumentarCampoServicoHabitualIdDaEntidadeProfissional(Documentacao d) => d.Descricao("Serviço preferido para novos agendamentos deste profissional. DefinirServicoHabitual altera a preferência sem reescrever consultas existentes.");
    private static void DocumentarCampoServicoNomeDaEntidadeSesoes(Documentacao d) => d.Descricao("Nome do serviço preservado no agendamento; não é uma pesquisa por nome nem substitui ServicoId.");
    private static void DocumentarCampoModeloConsultaDaEntidadeSesoes(Documentacao d) => d.Descricao("Modelo de atendimento: 1 psicologia completa, 2 registro simplificado. É diferente do template de resumo; para agendar copie modelo e versão do mesmo serviço retornado por ConsultarServicosAgendamento.");
    private static void DocumentarCampoVersaoModeloConsultaDaEntidadeSesoes(Documentacao d) => d.Descricao("Versão do modelo de consulta suportada para o serviço. Copie o valor devolvido junto ao modelo, sem presumir versões futuras.");

    private static void DocumentarMetodoDefinirServicoHabitual(Documentacao d) => d.Descricao("Define a preferência de serviço da agenda do profissional autenticado.").FuncionamentoERegras("Use o ID de ConsultarServicosAgendamento; ServicoId=0 limpa a preferência. O serviço precisa pertencer à clínica e ser compatível. Não altera consultas já agendadas e não escolhe o template de resumo de uma gravação.").TermosRelacionados("serviço padrão","serviço habitual","preferência").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarServicosAgendamento").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos");

    private static void DocumentarParametroServicosDeServicosAgendamentoOutput(Documentacao d) => d.Descricao("Serviços selecionáveis; copie ID, modelo e versão do mesmo item.");
    private static void DocumentarParametroServicosIdDeServicosAgendamentoOutput(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarParametroServicosNomeDeServicosAgendamentoOutput(Documentacao d) => d.Descricao("Nome legível para seleção e identificação; não substitui o identificador numérico nas referências.");
    private static void DocumentarParametroServicosModeloConsultaDeServicosAgendamentoOutput(Documentacao d) => d.Descricao("Modelo de atendimento: 1 psicologia completa, 2 registro simplificado. É diferente do template de resumo; para agendar copie modelo e versão do mesmo serviço retornado por ConsultarServicosAgendamento.").Opcao(1,"Psicologia completa").Opcao(2,"Registro simplificado");
    private static void DocumentarParametroServicosVersaoModeloConsultaDeServicosAgendamentoOutput(Documentacao d) => d.Descricao("Versão do modelo de consulta suportada para o serviço. Copie o valor devolvido junto ao modelo, sem presumir versões futuras.");
    private static void DocumentarParametroServicoIdDeServicoHabitualInput(Documentacao d) => d.Descricao("Identificador de Servico associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("Servico","Id");
    private static void DocumentarParametroIdDeServicoAgendamentoInfo(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarParametroNomeDeServicoAgendamentoInfo(Documentacao d) => d.Descricao("Nome legível para seleção e identificação; não substitui o identificador numérico nas referências.");
    private static void DocumentarParametroModeloConsultaDeServicoAgendamentoInfo(Documentacao d) => d.Descricao("Modelo de atendimento: 1 psicologia completa, 2 registro simplificado. É diferente do template de resumo; para agendar copie modelo e versão do mesmo serviço retornado por ConsultarServicosAgendamento.").Opcao(1,"Psicologia completa").Opcao(2,"Registro simplificado");
    private static void DocumentarParametroVersaoModeloConsultaDeServicoAgendamentoInfo(Documentacao d) => d.Descricao("Versão do modelo de consulta suportada para o serviço. Copie o valor devolvido junto ao modelo, sem presumir versões futuras.");

    private static void VincularParametrosDeConsultarServicosAgendamento(Dominio.UseCaseGroup commands)
    {
        commands.ParametroSaida("Servicos").Documentacao(DocumentarParametroServicosDeServicosAgendamentoOutput);
        commands.ParametroSaida("Servicos.Id").Documentacao(DocumentarParametroServicosIdDeServicosAgendamentoOutput);
        commands.ParametroSaida("Servicos.Nome").Documentacao(DocumentarParametroServicosNomeDeServicosAgendamentoOutput);
        commands.ParametroSaida("Servicos.ModeloConsulta").Documentacao(DocumentarParametroServicosModeloConsultaDeServicosAgendamentoOutput);
        commands.ParametroSaida("Servicos.VersaoModeloConsulta").Documentacao(DocumentarParametroServicosVersaoModeloConsultaDeServicosAgendamentoOutput);
    }
    private static void VincularParametrosDeDefinirServicoHabitual(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("ServicoId").Documentacao(DocumentarParametroServicoIdDeServicoHabitualInput);
        commands.ParametroSaida("Id").Documentacao(DocumentarParametroIdDeServicoAgendamentoInfo);
        commands.ParametroSaida("Nome").Documentacao(DocumentarParametroNomeDeServicoAgendamentoInfo);
        commands.ParametroSaida("ModeloConsulta").Documentacao(DocumentarParametroModeloConsultaDeServicoAgendamentoInfo);
        commands.ParametroSaida("VersaoModeloConsulta").Documentacao(DocumentarParametroVersaoModeloConsultaDeServicoAgendamentoInfo);
    }
}
