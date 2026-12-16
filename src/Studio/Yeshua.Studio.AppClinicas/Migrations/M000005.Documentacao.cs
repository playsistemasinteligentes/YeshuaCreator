using Dominio;

namespace AppClinicas;

// Declarações documentais constantes, avaliadas somente na exportação offline.
public sealed partial class M000005
{
    private static void DocumentarCampoUsuarioAcessoIdDaEntidadeProfissional(Documentacao d) => d.Descricao("Usuário de acesso vinculado ao profissional; é configurado pelo fluxo VincularProfissional, não por edição livre do cadastro.");
    private static void DocumentarCampoStatusAgendamentoDaEntidadeSesoes(Documentacao d) => d.Descricao("Situação da agenda: 0 conciliação, 1 confirmada, 2 realizada, 3 cancelada, 4 não compareceu. Use os comandos de atendimento para transições, com a versão atual.");
    private static void DocumentarCampoAtendimentoIniciadoEmDaEntidadeSesoes(Documentacao d) => d.Descricao("Horário real registrado pelo comando IniciarAtendimento; não é o horário planejado da agenda.");
    private static void DocumentarCampoAtendimentoEncerradoEmDaEntidadeSesoes(Documentacao d) => d.Descricao("Horário real registrado por EncerrarAtendimento. O registro clínico pode continuar pendente após o encerramento.");
    private static void DocumentarCampoVersaoAtendimentoDaEntidadeSesoes(Documentacao d) => d.Descricao("Controle de concorrência. Cada alteração incrementa a versão; em conflito consulte novamente e reconcilie o texto antes de tentar outra gravação.");
    private static void DocumentarCampoRegistroFinalizadoEmDaEntidadeSesoes(Documentacao d) => d.Descricao("Momento da conclusão revisada do registro. Para modificar um registro concluído use CorrigirRegistro com motivo.");
    private static void DocumentarCampoRegistroFinalizadoPorUserIdDaEntidadeSesoes(Documentacao d) => d.Descricao("Usuário que confirmou a revisão do registro; preenchido pelo contexto autenticado.");
    private static void DocumentarCampoSugestoesIncorporadasDaEntidadeSesoes(Documentacao d) => d.Descricao("Referências das sugestões de IA incorporadas após revisão. Não significa que todo texto da transcrição já foi aceito pelo profissional.");
    private static void DocumentarEntidadeRevisaoRegistroSessao(Documentacao d) => d.Descricao("Revisão histórica do registro de uma sessão, com versão, autor, data e motivo.").FuncionamentoERegras("O fluxo FinalizarRegistro ou CorrigirRegistro grava uma revisão. Consulte por SessaoId para rastrear o histórico; para corrigir o conteúdo clínico use CorrigirRegistro, preservando a revisão anterior.").TermosRelacionados("histórico","revisão","correção","prontuário").RelacionarOperacao("Clinica.Clinica.Atendimentos.CorrigirRegistro");
    private static void DocumentarCampoIdDaEntidadeRevisaoRegistroSessao(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarCampoSessaoIdDaEntidadeRevisaoRegistroSessao(Documentacao d) => d.Descricao("Identificador de Sesoes associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("Sesoes","Id");
    private static void DocumentarCampoVersaoDaEntidadeRevisaoRegistroSessao(Documentacao d) => d.Descricao("Versão da revisão clínica, preservada no histórico de finalização ou correção.");
    private static void DocumentarCampoAutorUserIdDaEntidadeRevisaoRegistroSessao(Documentacao d) => d.Descricao("Identificador de yUser associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("yUser","Id");
    private static void DocumentarCampoRevisadoEmDaEntidadeRevisaoRegistroSessao(Documentacao d) => d.Descricao("Momento em que a revisão do registro foi gravada.");
    private static void DocumentarCampoMotivoDaEntidadeRevisaoRegistroSessao(Documentacao d) => d.Descricao("Justificativa da correção; obrigatória ao corrigir um registro já concluído, até 1000 caracteres.");
    private static void DocumentarCampoRegistroDaEntidadeRevisaoRegistroSessao(Documentacao d) => d.Descricao("Cópia do conteúdo revisado gravada no histórico; consulte a sessão atual para a versão corrente.");

    private static void DocumentarMetodoIniciarAtendimento(Documentacao d) => d
        .Descricao("Inicia o atendimento de uma consulta agendada.")
        .FuncionamentoERegras("Consulte ConsultarAtendimentos para obter SessaoId e Versao. Só pode iniciar um agendamento ainda não iniciado com status 0 ou 1 e registro não concluído. Após sucesso use a nova versão retornada para salvar ou encerrar.")
        .DerivacaoDeTermos("iniciar atendimento", "começar consulta", "iniciar consulta", "iniciar sessão", "começar sessão", "começar atendimento")
        .RelacionarEntidade("Sesoes")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.SalvarRegistro")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.EncerrarAtendimento");
    private static void DocumentarMetodoEncerrarAtendimento(Documentacao d) => d.Descricao("Registra o encerramento real de um atendimento em andamento.").FuncionamentoERegras("Exige atendimento iniciado e ainda não encerrado, com versão atual. Encerra o atendimento, mas mantém o registro pendente; revise e use FinalizarRegistro para concluir o prontuário. Processamento de áudio não equivale a finalização revisada.").TermosRelacionados("encerrar consulta","terminar atendimento").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos").RelacionarOperacao("Clinica.Clinica.Atendimentos.FinalizarRegistro");
    private static void DocumentarMetodoCancelarAtendimento(Documentacao d) => d.Descricao("Cancela um agendamento ainda não iniciado.").FuncionamentoERegras("Informe SessaoId e Versao atuais. A consulta deve estar em conciliação ou confirmada e não ter iniciado. Não apaga o cadastro do paciente nem representa estorno financeiro. Para modificar ocorrências futuras de uma série, use a previsão de recorrência e revise as escolhas.").TermosRelacionados("desmarcar","cancelar consulta").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos").RelacionarOperacao("Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas");
    private static void DocumentarMetodoRegistrarFalta(Documentacao d) => d.Descricao("Registra que o paciente não compareceu a uma consulta ainda não iniciada.").FuncionamentoERegras("Informe SessaoId e Versao da agenda. Aplica status de não comparecimento ao agendamento e ao prontuário; não é cancelamento nem finalização de um atendimento realizado.").TermosRelacionados("falta","não compareceu","ausência").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos");
    private static void DocumentarMetodoSalvarRegistro(Documentacao d) => d.Descricao("Salva o conteúdo clínico como rascunho revisável.").FuncionamentoERegras("Inicie o atendimento antes de registrar. Envie SessaoId, Versao e os textos que devem compor o registro; não trate esta entrada como alteração parcial, pois os campos omitidos assumem os valores do contrato. No modelo simplificado use apenas Prontuario e InformacoesRelevantesFuturasConsultas. Em conflito de versão preserve o texto e consulte novamente. Um registro concluído exige CorrigirRegistro.").TermosRelacionados("rascunho","salvar prontuário","evolução").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos").RelacionarOperacao("Clinica.Clinica.Atendimentos.FinalizarRegistro").RelacionarOperacao("Clinica.Clinica.Atendimentos.CorrigirRegistro");
    private static void DocumentarMetodoFinalizarRegistro(Documentacao d) => d.Descricao("Conclui o registro clínico após revisão explícita do profissional.").FuncionamentoERegras("Encerre o atendimento, preencha Prontuario e confirme Revisado=true. Psicologia completa exige também RegistroDocumental; o modelo simplificado utiliza somente Prontuario e InformacoesRelevantesFuturasConsultas. Envie a versão atual e todos os textos pretendidos. A operação registra revisão histórica; para alteração posterior use CorrigirRegistro.").TermosRelacionados("concluir prontuário","finalizar registro","revisar resumo").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos").RelacionarOperacao("Clinica.Clinica.Atendimentos.EncerrarAtendimento").RelacionarOperacao("Clinica.Clinica.Atendimentos.CorrigirRegistro");
    private static void DocumentarMetodoCorrigirRegistro(Documentacao d) => d.Descricao("Corrige um registro já concluído mantendo uma nova revisão histórica.").FuncionamentoERegras("Exige registro finalizado, versão atual, Revisado=true e Motivo preenchido. Envie o conteúdo revisado completo, respeitando o modelo e os limites dos campos; a correção não apaga o histórico anterior. Em conflito consulte novamente antes de reconciliar.").TermosRelacionados("retificar prontuário","corrigir evolução","revisão").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos").RelacionarOperacao("Clinica.Clinica.Atendimentos.FinalizarRegistro");
    private static void DocumentarMetodoVincularProfissional(Documentacao d) => d.Descricao("Vincula um profissional da clínica a um usuário de acesso.").FuncionamentoERegras("Exige acesso clinica.atendimentos.configurar. Consulte os cadastros de profissional e usuário e informe os IDs existentes. A API verifica tenant e vínculos existentes; não concede privilégios de datacenter nem substitui as permissões do aplicativo.").TermosRelacionados("vincular psicóloga","configurar agenda","usuário profissional").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos");

    private static void DocumentarParametroDataDeConsultaPainelInput(Documentacao d) => d.Descricao("Dia da agenda no fuso America/Sao_Paulo. Use yyyy-MM-dd.");
    private static void DocumentarParametroSessaoIdDeConsultaPainelInput(Documentacao d) => d.Descricao("ID da sessão devolvido pela agenda; não é o ID do paciente ou da saga.").RelacionarCampo("Sesoes","Id");
    private static void DocumentarParametroConfiguracaoNecessariaDePainelOutput(Documentacao d) => d.Descricao("Indica configuração ou vínculo pendente; leia ConfiguracaoMotivo antes de prosseguir.");
    private static void DocumentarParametroConfiguracaoMotivoDePainelOutput(Documentacao d) => d.Descricao("Orientação sobre a configuração pendente no aplicativo; não presumir falta de privilégio de datacenter.");
    private static void DocumentarParametroProfissionalIdDePainelOutput(Documentacao d) => d.Descricao("Identificador de Profissional associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("Profissional","Id");
    private static void DocumentarParametroProfissionalNomeDePainelOutput(Documentacao d) => d.Descricao("Nome do profissional resolvido para o usuário autenticado.");
    private static void DocumentarParametroServicoHabitualIdDePainelOutput(Documentacao d) => d.Descricao("Serviço preferido para novos agendamentos deste profissional. DefinirServicoHabitual altera a preferência sem reescrever consultas existentes.");
    private static void DocumentarParametroServicoHabitualNomeDePainelOutput(Documentacao d) => d.Descricao("Nome do serviço preferido do profissional, quando configurado.");
    private static void DocumentarParametroModeloConsultaHabitualDePainelOutput(Documentacao d) => d.Descricao("Modelo do serviço habitual; obtenha modelo e versão atuais em ConsultarServicosAgendamento.");
    private static void DocumentarParametroVersaoModeloConsultaHabitualDePainelOutput(Documentacao d) => d.Descricao("Versão do modelo do serviço habitual, separada do código do modelo.");
    private static void DocumentarParametroAgendaDePainelOutput(Documentacao d) => d.Descricao("Consultas do dia, com identidade, horários, situação e pendências de registro.");
    private static void DocumentarParametroAgendaIdDePainelOutput(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarParametroAgendaPacienteDePainelOutput(Documentacao d) => d.Descricao("Nome de exibição do paciente; utilize PacienteId para referências.");
    private static void DocumentarParametroAgendaDataInicioDePainelOutput(Documentacao d) => d.Descricao("Início agendado da sessão. Os comandos simples usam data/hora com fuso; a recorrência recebe horário local no formato documentado no respectivo parâmetro.");
    private static void DocumentarParametroAgendaDataFimDePainelOutput(Documentacao d) => d.Descricao("Término agendado da sessão, posterior ao início. Não representa o último dia de uma série recorrente.");
    private static void DocumentarParametroAgendaStatusAgendamentoDePainelOutput(Documentacao d) => d.Descricao("Situação da agenda: 0 conciliação, 1 confirmada, 2 realizada, 3 cancelada, 4 não compareceu. Use os comandos de atendimento para transições, com a versão atual.").Opcao(0,"Em conciliação").Opcao(1,"Confirmada").Opcao(2,"Realizada").Opcao(3,"Cancelada").Opcao(4,"Não compareceu");
    private static void DocumentarParametroAgendaStatusProntuarioDePainelOutput(Documentacao d) => d.Descricao("Situação do registro: 0 cancelou, 1 não compareceu, 2 pendente, 3 concluído. Encerrar atendimento não significa finalizar o registro.").Opcao(0,"Cancelou").Opcao(1,"Não compareceu").Opcao(2,"Pendente").Opcao(3,"Concluído");
    private static void DocumentarParametroAgendaPendenteDePainelOutput(Documentacao d) => d.Descricao("Registro clínico pendente. Atendimento encerrado pode continuar com prontuário pendente.");
    private static void DocumentarParametroPacientesDePainelOutput(Documentacao d) => d.Descricao("Pacientes disponíveis para seleção no contexto da clínica, com IDs reais.");
    private static void DocumentarParametroPacientesIdDePainelOutput(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarParametroPacientesNomeDePainelOutput(Documentacao d) => d.Descricao("Nome legível para seleção e identificação; não substitui o identificador numérico nas referências.");
    private static void DocumentarParametroAtualDePainelOutput(Documentacao d) => d.Descricao("Atendimento selecionado com versão e conteúdo clínico atual.");
    private static void DocumentarParametroAtualIdDePainelOutput(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarParametroAtualPacienteIdDePainelOutput(Documentacao d) => d.Descricao("Identificador de Paciente associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("Paciente","Id");
    private static void DocumentarParametroAtualPacienteDePainelOutput(Documentacao d) => d.Descricao("Nome de exibição do paciente; utilize PacienteId para referências.");
    private static void DocumentarParametroAtualDataNascimentoDePainelOutput(Documentacao d) => d.Descricao("Data de nascimento informada pelo paciente ou responsável; não é a data do atendimento.");
    private static void DocumentarParametroAtualDataInicioDePainelOutput(Documentacao d) => d.Descricao("Início agendado da sessão. Os comandos simples usam data/hora com fuso; a recorrência recebe horário local no formato documentado no respectivo parâmetro.");
    private static void DocumentarParametroAtualDataFimDePainelOutput(Documentacao d) => d.Descricao("Término agendado da sessão, posterior ao início. Não representa o último dia de uma série recorrente.");
    private static void DocumentarParametroAtualStatusAgendamentoDePainelOutput(Documentacao d) => d.Descricao("Situação da agenda: 0 conciliação, 1 confirmada, 2 realizada, 3 cancelada, 4 não compareceu. Use os comandos de atendimento para transições, com a versão atual.").Opcao(0,"Em conciliação").Opcao(1,"Confirmada").Opcao(2,"Realizada").Opcao(3,"Cancelada").Opcao(4,"Não compareceu");
    private static void DocumentarParametroAtualStatusProntuarioDePainelOutput(Documentacao d) => d.Descricao("Situação do registro: 0 cancelou, 1 não compareceu, 2 pendente, 3 concluído. Encerrar atendimento não significa finalizar o registro.").Opcao(0,"Cancelou").Opcao(1,"Não compareceu").Opcao(2,"Pendente").Opcao(3,"Concluído");
    private static void DocumentarParametroAtualVersaoDePainelOutput(Documentacao d) => d.Descricao("Versão atual da sessão para controle de concorrência. Reconsulte em conflito; use a nova versão retornada após alterar.");
    private static void DocumentarParametroAtualAtendimentoIniciadoEmDePainelOutput(Documentacao d) => d.Descricao("Horário real registrado pelo comando IniciarAtendimento; não é o horário planejado da agenda.");
    private static void DocumentarParametroAtualAtendimentoEncerradoEmDePainelOutput(Documentacao d) => d.Descricao("Horário real registrado por EncerrarAtendimento. O registro clínico pode continuar pendente após o encerramento.");
    private static void DocumentarParametroAtualRegistroFinalizadoEmDePainelOutput(Documentacao d) => d.Descricao("Momento da conclusão revisada do registro. Para modificar um registro concluído use CorrigirRegistro com motivo.");
    private static void DocumentarParametroAtualProntuarioDePainelOutput(Documentacao d) => d.Descricao("Registro descritivo da sessão, até 8000 caracteres. É revisado pelo profissional; no modelo simplificado é o registro principal.");
    private static void DocumentarParametroAtualQueixaPrincipalDePainelOutput(Documentacao d) => d.Descricao("Queixa explicitamente relatada, até 1000 caracteres; não inferir diagnóstico nem inventar queixas ausentes.");
    private static void DocumentarParametroAtualRegistroDocumentalDePainelOutput(Documentacao d) => d.Descricao("Registro documental revisado, até 8000 caracteres; necessário para finalizar o modelo de psicologia completa.");
    private static void DocumentarParametroAtualObjetivosCurtoPrazoDePainelOutput(Documentacao d) => d.Descricao("Objetivos de curto prazo explicitamente combinados, até 1000 caracteres.");
    private static void DocumentarParametroAtualObjetivosLongoPrazoDePainelOutput(Documentacao d) => d.Descricao("Objetivos de longo prazo explicitamente combinados, até 1000 caracteres.");
    private static void DocumentarParametroAtualExerciciosTarefasSugeridasDePainelOutput(Documentacao d) => d.Descricao("Exercícios ou tarefas explicitamente combinados, até 1000 caracteres. Não criar novas tarefas ao resumir.");
    private static void DocumentarParametroAtualEncaminhamentoOutrosProfissionaisDePainelOutput(Documentacao d) => d.Descricao("Encaminhamentos expressamente registrados pelo profissional, até 1000 caracteres.");
    private static void DocumentarParametroAtualFrequenciaSugeridaSessooesDePainelOutput(Documentacao d) => d.Descricao("Frequência de sessões explicitamente indicada, até 1000 caracteres. Não cria agendamentos ou recorrência automaticamente.");
    private static void DocumentarParametroAtualInformacoesRelevantesFuturasConsultasDePainelOutput(Documentacao d) => d.Descricao("Assuntos e combinações a retomar em consultas futuras, até 1000 caracteres; corresponde aos próximos passos no modelo simplificado.");
    private static void DocumentarParametroAtualSugestoesIncorporadasDePainelOutput(Documentacao d) => d.Descricao("Referências das sugestões de IA incorporadas após revisão. Não significa que todo texto da transcrição já foi aceito pelo profissional.");
    private static void DocumentarParametroAtualServicoIdDePainelOutput(Documentacao d) => d.Descricao("Identificador de Servico associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("Servico","Id");
    private static void DocumentarParametroAtualServicoNomeDePainelOutput(Documentacao d) => d.Descricao("Nome do serviço preservado no agendamento; não é uma pesquisa por nome nem substitui ServicoId.");
    private static void DocumentarParametroAtualModeloConsultaDePainelOutput(Documentacao d) => d.Descricao("Modelo de atendimento: 1 psicologia completa, 2 registro simplificado. É diferente do template de resumo; para agendar copie modelo e versão do mesmo serviço retornado por ConsultarServicosAgendamento.").Opcao(1,"Psicologia completa").Opcao(2,"Registro simplificado");
    private static void DocumentarParametroAtualVersaoModeloConsultaDePainelOutput(Documentacao d) => d.Descricao("Versão do modelo de consulta suportada para o serviço. Copie o valor devolvido junto ao modelo, sem presumir versões futuras.");
    private static void DocumentarParametroAtualTemplateResumoPadraoIdDePainelOutput(Documentacao d) => d.Descricao("ID do template padrão do serviço; a escolha do upload pode confirmar outro compatível.").RelacionarCampo("TemplateResumo","Id");
    private static void DocumentarParametroHistoricoDePainelOutput(Documentacao d) => d.Descricao("Registros anteriores para continuidade do atendimento do paciente.");
    private static void DocumentarParametroHistoricoIdDePainelOutput(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarParametroHistoricoPacienteIdDePainelOutput(Documentacao d) => d.Descricao("Identificador de Paciente associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("Paciente","Id");
    private static void DocumentarParametroHistoricoPacienteDePainelOutput(Documentacao d) => d.Descricao("Nome de exibição do paciente; utilize PacienteId para referências.");
    private static void DocumentarParametroHistoricoDataNascimentoDePainelOutput(Documentacao d) => d.Descricao("Data de nascimento informada pelo paciente ou responsável; não é a data do atendimento.");
    private static void DocumentarParametroHistoricoDataInicioDePainelOutput(Documentacao d) => d.Descricao("Início agendado da sessão. Os comandos simples usam data/hora com fuso; a recorrência recebe horário local no formato documentado no respectivo parâmetro.");
    private static void DocumentarParametroHistoricoDataFimDePainelOutput(Documentacao d) => d.Descricao("Término agendado da sessão, posterior ao início. Não representa o último dia de uma série recorrente.");
    private static void DocumentarParametroHistoricoStatusAgendamentoDePainelOutput(Documentacao d) => d.Descricao("Situação da agenda: 0 conciliação, 1 confirmada, 2 realizada, 3 cancelada, 4 não compareceu. Use os comandos de atendimento para transições, com a versão atual.").Opcao(0,"Em conciliação").Opcao(1,"Confirmada").Opcao(2,"Realizada").Opcao(3,"Cancelada").Opcao(4,"Não compareceu");
    private static void DocumentarParametroHistoricoStatusProntuarioDePainelOutput(Documentacao d) => d.Descricao("Situação do registro: 0 cancelou, 1 não compareceu, 2 pendente, 3 concluído. Encerrar atendimento não significa finalizar o registro.").Opcao(0,"Cancelou").Opcao(1,"Não compareceu").Opcao(2,"Pendente").Opcao(3,"Concluído");
    private static void DocumentarParametroHistoricoVersaoDePainelOutput(Documentacao d) => d.Descricao("Versão atual da sessão para controle de concorrência. Reconsulte em conflito; use a nova versão retornada após alterar.");
    private static void DocumentarParametroHistoricoAtendimentoIniciadoEmDePainelOutput(Documentacao d) => d.Descricao("Horário real registrado pelo comando IniciarAtendimento; não é o horário planejado da agenda.");
    private static void DocumentarParametroHistoricoAtendimentoEncerradoEmDePainelOutput(Documentacao d) => d.Descricao("Horário real registrado por EncerrarAtendimento. O registro clínico pode continuar pendente após o encerramento.");
    private static void DocumentarParametroHistoricoRegistroFinalizadoEmDePainelOutput(Documentacao d) => d.Descricao("Momento da conclusão revisada do registro. Para modificar um registro concluído use CorrigirRegistro com motivo.");
    private static void DocumentarParametroHistoricoProntuarioDePainelOutput(Documentacao d) => d.Descricao("Registro descritivo da sessão, até 8000 caracteres. É revisado pelo profissional; no modelo simplificado é o registro principal.");
    private static void DocumentarParametroHistoricoQueixaPrincipalDePainelOutput(Documentacao d) => d.Descricao("Queixa explicitamente relatada, até 1000 caracteres; não inferir diagnóstico nem inventar queixas ausentes.");
    private static void DocumentarParametroHistoricoRegistroDocumentalDePainelOutput(Documentacao d) => d.Descricao("Registro documental revisado, até 8000 caracteres; necessário para finalizar o modelo de psicologia completa.");
    private static void DocumentarParametroHistoricoObjetivosCurtoPrazoDePainelOutput(Documentacao d) => d.Descricao("Objetivos de curto prazo explicitamente combinados, até 1000 caracteres.");
    private static void DocumentarParametroHistoricoObjetivosLongoPrazoDePainelOutput(Documentacao d) => d.Descricao("Objetivos de longo prazo explicitamente combinados, até 1000 caracteres.");
    private static void DocumentarParametroHistoricoExerciciosTarefasSugeridasDePainelOutput(Documentacao d) => d.Descricao("Exercícios ou tarefas explicitamente combinados, até 1000 caracteres. Não criar novas tarefas ao resumir.");
    private static void DocumentarParametroHistoricoEncaminhamentoOutrosProfissionaisDePainelOutput(Documentacao d) => d.Descricao("Encaminhamentos expressamente registrados pelo profissional, até 1000 caracteres.");
    private static void DocumentarParametroHistoricoFrequenciaSugeridaSessooesDePainelOutput(Documentacao d) => d.Descricao("Frequência de sessões explicitamente indicada, até 1000 caracteres. Não cria agendamentos ou recorrência automaticamente.");
    private static void DocumentarParametroHistoricoInformacoesRelevantesFuturasConsultasDePainelOutput(Documentacao d) => d.Descricao("Assuntos e combinações a retomar em consultas futuras, até 1000 caracteres; corresponde aos próximos passos no modelo simplificado.");
    private static void DocumentarParametroHistoricoSugestoesIncorporadasDePainelOutput(Documentacao d) => d.Descricao("Referências das sugestões de IA incorporadas após revisão. Não significa que todo texto da transcrição já foi aceito pelo profissional.");
    private static void DocumentarParametroHistoricoServicoIdDePainelOutput(Documentacao d) => d.Descricao("Identificador de Servico associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("Servico","Id");
    private static void DocumentarParametroHistoricoServicoNomeDePainelOutput(Documentacao d) => d.Descricao("Nome do serviço preservado no agendamento; não é uma pesquisa por nome nem substitui ServicoId.");
    private static void DocumentarParametroHistoricoModeloConsultaDePainelOutput(Documentacao d) => d.Descricao("Modelo de atendimento: 1 psicologia completa, 2 registro simplificado. É diferente do template de resumo; para agendar copie modelo e versão do mesmo serviço retornado por ConsultarServicosAgendamento.").Opcao(1,"Psicologia completa").Opcao(2,"Registro simplificado");
    private static void DocumentarParametroHistoricoVersaoModeloConsultaDePainelOutput(Documentacao d) => d.Descricao("Versão do modelo de consulta suportada para o serviço. Copie o valor devolvido junto ao modelo, sem presumir versões futuras.");
    private static void DocumentarParametroHistoricoTemplateResumoPadraoIdDePainelOutput(Documentacao d) => d.Descricao("ID do template padrão do serviço; a escolha do upload pode confirmar outro compatível.").RelacionarCampo("TemplateResumo","Id");
    private static void DocumentarParametroAudiosDePainelOutput(Documentacao d) => d.Descricao("Processamentos de áudio vinculados à sessão, com estado, transcrição e sugestões. A existência de SagaId não prova conclusão.");
    private static void DocumentarParametroAudiosSagaIdDePainelOutput(Documentacao d) => d.Descricao("Identificador da saga retornado pelo servidor. Reutilize o ID da execução correspondente.");
    private static void DocumentarParametroAudiosDataDePainelOutput(Documentacao d) => d.Descricao("Dia da agenda no fuso America/Sao_Paulo. Use yyyy-MM-dd.");
    private static void DocumentarParametroAudiosStatusDePainelOutput(Documentacao d) => d.Descricao("Situação do processamento de áudio apresentada no painel; não é o status do agendamento.");
    private static void DocumentarParametroAudiosTranscricaoDePainelOutput(Documentacao d) => d.Descricao("Transcrição do áudio, separada das sugestões por campo e sujeita à revisão.");
    private static void DocumentarParametroAudiosProntuarioDePainelOutput(Documentacao d) => d.Descricao("Registro descritivo da sessão, até 8000 caracteres. É revisado pelo profissional; no modelo simplificado é o registro principal.");
    private static void DocumentarParametroAudiosQueixaPrincipalDePainelOutput(Documentacao d) => d.Descricao("Queixa explicitamente relatada, até 1000 caracteres; não inferir diagnóstico nem inventar queixas ausentes.");
    private static void DocumentarParametroAudiosRegistroDocumentalDePainelOutput(Documentacao d) => d.Descricao("Registro documental revisado, até 8000 caracteres; necessário para finalizar o modelo de psicologia completa.");
    private static void DocumentarParametroAudiosStepFalhouIdDePainelOutput(Documentacao d) => d.Descricao("Etapa que falhou, quando disponível; não repetir toda a saga por inferência.");
    private static void DocumentarParametroAudiosModeloResumoIdDePainelOutput(Documentacao d) => d.Descricao("Referência histórica preservada; não é a escolha de template de uma nova consulta.");
    private static void DocumentarParametroAudiosModeloResumoNomeDePainelOutput(Documentacao d) => d.Descricao("Nome do template utilizado no processamento histórico.");
    private static void DocumentarParametroAudiosCamposResumoDePainelOutput(Documentacao d) => d.Descricao("Sugestões para os destinos do template congelado, ainda sujeitas à revisão antes de incorporar.");
    private static void DocumentarParametroAudiosCamposResumoChaveDePainelOutput(Documentacao d) => d.Descricao("Chave técnica exata de CamposDisponiveis, respeitando maiúsculas e minúsculas; não substitua pelo título.");
    private static void DocumentarParametroAudiosCamposResumoTituloDePainelOutput(Documentacao d) => d.Descricao("Título legível do campo, distinto da chave técnica.");
    private static void DocumentarParametroAudiosCamposResumoTextoDePainelOutput(Documentacao d) => d.Descricao("Conteúdo sugerido para o destino; não significa que foi incorporado ao prontuário.");
    private static void DocumentarParametroPacienteIdDeAgendaInput(Documentacao d) => d.Descricao("Identificador de Paciente associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("Paciente","Id");
    private static void DocumentarParametroDataInicioDeAgendaInput(Documentacao d) => d.Descricao("Data e hora com fuso explícito. Fim posterior ao início; duração de até oito horas.").Formato("date-time").Exemplo("\"2027-01-05T09:00:00-03:00\"");
    private static void DocumentarParametroDataFimDeAgendaInput(Documentacao d) => d.Descricao("Data e hora com fuso explícito. Fim posterior ao início; duração de até oito horas.").Formato("date-time").Exemplo("\"2027-01-05T09:50:00-03:00\"");
    private static void DocumentarParametroServicoIdDeAgendaInput(Documentacao d) => d.Descricao("Identificador de Servico associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("Servico","Id");
    private static void DocumentarParametroModeloConsultaDeAgendaInput(Documentacao d) => d.Descricao("Modelo de atendimento: 1 psicologia completa, 2 registro simplificado. É diferente do template de resumo; para agendar copie modelo e versão do mesmo serviço retornado por ConsultarServicosAgendamento.").Opcao(1,"Psicologia completa").Opcao(2,"Registro simplificado");
    private static void DocumentarParametroVersaoModeloConsultaDeAgendaInput(Documentacao d) => d.Descricao("Versão do modelo de consulta suportada para o serviço. Copie o valor devolvido junto ao modelo, sem presumir versões futuras.");
    private static void DocumentarParametroSessaoIdDeAlteracaoOutput(Documentacao d) => d.Descricao("ID da sessão devolvido pela agenda; não é o ID do paciente ou da saga.").RelacionarCampo("Sesoes","Id");
    private static void DocumentarParametroVersaoDeAlteracaoOutput(Documentacao d) => d.Descricao("Versão atual da sessão para controle de concorrência. Reconsulte em conflito; use a nova versão retornada após alterar.");
    private static void DocumentarParametroSessaoIdDeVersaoInput(Documentacao d) => d.Descricao("ID da sessão devolvido pela agenda; não é o ID do paciente ou da saga.").RelacionarCampo("Sesoes","Id");
    private static void DocumentarParametroVersaoDeVersaoInput(Documentacao d) => d.Descricao("Versão atual da sessão para controle de concorrência. Reconsulte em conflito; use a nova versão retornada após alterar.");
    private static void DocumentarParametroSessaoIdDeRegistroInput(Documentacao d) => d.Descricao("ID da sessão devolvido pela agenda; não é o ID do paciente ou da saga.").RelacionarCampo("Sesoes","Id");
    private static void DocumentarParametroVersaoDeRegistroInput(Documentacao d) => d.Descricao("Versão atual da sessão para controle de concorrência. Reconsulte em conflito; use a nova versão retornada após alterar.");
    private static void DocumentarParametroProntuarioDeRegistroInput(Documentacao d) => d.Descricao("Registro descritivo da sessão, até 8000 caracteres. É revisado pelo profissional; no modelo simplificado é o registro principal.");
    private static void DocumentarParametroQueixaPrincipalDeRegistroInput(Documentacao d) => d.Descricao("Queixa explicitamente relatada, até 1000 caracteres; não inferir diagnóstico nem inventar queixas ausentes.");
    private static void DocumentarParametroRegistroDocumentalDeRegistroInput(Documentacao d) => d.Descricao("Registro documental revisado, até 8000 caracteres; necessário para finalizar o modelo de psicologia completa.");
    private static void DocumentarParametroObjetivosCurtoPrazoDeRegistroInput(Documentacao d) => d.Descricao("Objetivos de curto prazo explicitamente combinados, até 1000 caracteres.");
    private static void DocumentarParametroObjetivosLongoPrazoDeRegistroInput(Documentacao d) => d.Descricao("Objetivos de longo prazo explicitamente combinados, até 1000 caracteres.");
    private static void DocumentarParametroExerciciosTarefasSugeridasDeRegistroInput(Documentacao d) => d.Descricao("Exercícios ou tarefas explicitamente combinados, até 1000 caracteres. Não criar novas tarefas ao resumir.");
    private static void DocumentarParametroEncaminhamentoOutrosProfissionaisDeRegistroInput(Documentacao d) => d.Descricao("Encaminhamentos expressamente registrados pelo profissional, até 1000 caracteres.");
    private static void DocumentarParametroFrequenciaSugeridaSessooesDeRegistroInput(Documentacao d) => d.Descricao("Frequência de sessões explicitamente indicada, até 1000 caracteres. Não cria agendamentos ou recorrência automaticamente.");
    private static void DocumentarParametroInformacoesRelevantesFuturasConsultasDeRegistroInput(Documentacao d) => d.Descricao("Assuntos e combinações a retomar em consultas futuras, até 1000 caracteres; corresponde aos próximos passos no modelo simplificado.");
    private static void DocumentarParametroRevisadoDeRegistroInput(Documentacao d) => d.Descricao("Confirmação explícita de revisão pelo profissional. Obrigatória para finalizar ou corrigir o registro.");
    private static void DocumentarParametroMotivoDeRegistroInput(Documentacao d) => d.Descricao("Justificativa da correção; obrigatória ao corrigir um registro já concluído, até 1000 caracteres.");
    private static void DocumentarParametroIncorporarSagaIdDeRegistroInput(Documentacao d) => d.Descricao("ID da saga de áudio concluída cuja sugestão foi revisada para incorporação. Zero não incorpora. A API verifica o vínculo com sessão, ator e tenant.");
    private static void DocumentarParametroProfissionalIdDeVinculoInput(Documentacao d) => d.Descricao("Identificador de Profissional associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("Profissional","Id");
    private static void DocumentarParametroUsuarioIdDeVinculoInput(Documentacao d) => d.Descricao("ID do usuário existente a vincular ao profissional da clínica.").RelacionarCampo("yUser","Id");

    private static void VincularParametrosDeConsultarAtendimentos(Dominio.UseCaseGroup commands)
    {
        commands.ParametroSaida("Audios.StepAguardandoCreditoId").Documentacao(DocumentarParametroAudiosStepAguardandoCreditoIdDeConsultarAtendimentos);
        commands.ParametroEntrada("Data").Documentacao(DocumentarParametroDataDeConsultaPainelInput);
        commands.ParametroEntrada("SessaoId").Documentacao(DocumentarParametroSessaoIdDeConsultaPainelInput);
        commands.ParametroSaida("ConfiguracaoNecessaria").Documentacao(DocumentarParametroConfiguracaoNecessariaDePainelOutput);
        commands.ParametroSaida("ConfiguracaoMotivo").Documentacao(DocumentarParametroConfiguracaoMotivoDePainelOutput);
        commands.ParametroSaida("ProfissionalId").Documentacao(DocumentarParametroProfissionalIdDePainelOutput);
        commands.ParametroSaida("ProfissionalNome").Documentacao(DocumentarParametroProfissionalNomeDePainelOutput);
        commands.ParametroSaida("ServicoHabitualId").Documentacao(DocumentarParametroServicoHabitualIdDePainelOutput);
        commands.ParametroSaida("ServicoHabitualNome").Documentacao(DocumentarParametroServicoHabitualNomeDePainelOutput);
        commands.ParametroSaida("ModeloConsultaHabitual").Documentacao(DocumentarParametroModeloConsultaHabitualDePainelOutput);
        commands.ParametroSaida("VersaoModeloConsultaHabitual").Documentacao(DocumentarParametroVersaoModeloConsultaHabitualDePainelOutput);
        commands.ParametroSaida("Agenda").Documentacao(DocumentarParametroAgendaDePainelOutput);
        commands.ParametroSaida("Agenda.Id").Documentacao(DocumentarParametroAgendaIdDePainelOutput);
        commands.ParametroSaida("Agenda.Paciente").Documentacao(DocumentarParametroAgendaPacienteDePainelOutput);
        commands.ParametroSaida("Agenda.DataInicio").Documentacao(DocumentarParametroAgendaDataInicioDePainelOutput);
        commands.ParametroSaida("Agenda.DataFim").Documentacao(DocumentarParametroAgendaDataFimDePainelOutput);
        commands.ParametroSaida("Agenda.StatusAgendamento").Documentacao(DocumentarParametroAgendaStatusAgendamentoDePainelOutput);
        commands.ParametroSaida("Agenda.StatusProntuario").Documentacao(DocumentarParametroAgendaStatusProntuarioDePainelOutput);
        commands.ParametroSaida("Agenda.Pendente").Documentacao(DocumentarParametroAgendaPendenteDePainelOutput);
        commands.ParametroSaida("Pacientes").Documentacao(DocumentarParametroPacientesDePainelOutput);
        commands.ParametroSaida("Pacientes.Id").Documentacao(DocumentarParametroPacientesIdDePainelOutput);
        commands.ParametroSaida("Pacientes.Nome").Documentacao(DocumentarParametroPacientesNomeDePainelOutput);
        commands.ParametroSaida("Atual").Documentacao(DocumentarParametroAtualDePainelOutput);
        commands.ParametroSaida("Atual.Id").Documentacao(DocumentarParametroAtualIdDePainelOutput);
        commands.ParametroSaida("Atual.PacienteId").Documentacao(DocumentarParametroAtualPacienteIdDePainelOutput);
        commands.ParametroSaida("Atual.Paciente").Documentacao(DocumentarParametroAtualPacienteDePainelOutput);
        commands.ParametroSaida("Atual.DataNascimento").Documentacao(DocumentarParametroAtualDataNascimentoDePainelOutput);
        commands.ParametroSaida("Atual.DataInicio").Documentacao(DocumentarParametroAtualDataInicioDePainelOutput);
        commands.ParametroSaida("Atual.DataFim").Documentacao(DocumentarParametroAtualDataFimDePainelOutput);
        commands.ParametroSaida("Atual.StatusAgendamento").Documentacao(DocumentarParametroAtualStatusAgendamentoDePainelOutput);
        commands.ParametroSaida("Atual.StatusProntuario").Documentacao(DocumentarParametroAtualStatusProntuarioDePainelOutput);
        commands.ParametroSaida("Atual.Versao").Documentacao(DocumentarParametroAtualVersaoDePainelOutput);
        commands.ParametroSaida("Atual.AtendimentoIniciadoEm").Documentacao(DocumentarParametroAtualAtendimentoIniciadoEmDePainelOutput);
        commands.ParametroSaida("Atual.AtendimentoEncerradoEm").Documentacao(DocumentarParametroAtualAtendimentoEncerradoEmDePainelOutput);
        commands.ParametroSaida("Atual.RegistroFinalizadoEm").Documentacao(DocumentarParametroAtualRegistroFinalizadoEmDePainelOutput);
        commands.ParametroSaida("Atual.Prontuario").Documentacao(DocumentarParametroAtualProntuarioDePainelOutput);
        commands.ParametroSaida("Atual.QueixaPrincipal").Documentacao(DocumentarParametroAtualQueixaPrincipalDePainelOutput);
        commands.ParametroSaida("Atual.RegistroDocumental").Documentacao(DocumentarParametroAtualRegistroDocumentalDePainelOutput);
        commands.ParametroSaida("Atual.ObjetivosCurtoPrazo").Documentacao(DocumentarParametroAtualObjetivosCurtoPrazoDePainelOutput);
        commands.ParametroSaida("Atual.ObjetivosLongoPrazo").Documentacao(DocumentarParametroAtualObjetivosLongoPrazoDePainelOutput);
        commands.ParametroSaida("Atual.ExerciciosTarefasSugeridas").Documentacao(DocumentarParametroAtualExerciciosTarefasSugeridasDePainelOutput);
        commands.ParametroSaida("Atual.EncaminhamentoOutrosProfissionais").Documentacao(DocumentarParametroAtualEncaminhamentoOutrosProfissionaisDePainelOutput);
        commands.ParametroSaida("Atual.FrequenciaSugeridaSessooes").Documentacao(DocumentarParametroAtualFrequenciaSugeridaSessooesDePainelOutput);
        commands.ParametroSaida("Atual.InformacoesRelevantesFuturasConsultas").Documentacao(DocumentarParametroAtualInformacoesRelevantesFuturasConsultasDePainelOutput);
        commands.ParametroSaida("Atual.SugestoesIncorporadas").Documentacao(DocumentarParametroAtualSugestoesIncorporadasDePainelOutput);
        commands.ParametroSaida("Atual.ServicoId").Documentacao(DocumentarParametroAtualServicoIdDePainelOutput);
        commands.ParametroSaida("Atual.ServicoNome").Documentacao(DocumentarParametroAtualServicoNomeDePainelOutput);
        commands.ParametroSaida("Atual.ModeloConsulta").Documentacao(DocumentarParametroAtualModeloConsultaDePainelOutput);
        commands.ParametroSaida("Atual.VersaoModeloConsulta").Documentacao(DocumentarParametroAtualVersaoModeloConsultaDePainelOutput);
        commands.ParametroSaida("Atual.TemplateResumoPadraoId").Documentacao(DocumentarParametroAtualTemplateResumoPadraoIdDePainelOutput);
        commands.ParametroSaida("Historico").Documentacao(DocumentarParametroHistoricoDePainelOutput);
        commands.ParametroSaida("Historico.Id").Documentacao(DocumentarParametroHistoricoIdDePainelOutput);
        commands.ParametroSaida("Historico.PacienteId").Documentacao(DocumentarParametroHistoricoPacienteIdDePainelOutput);
        commands.ParametroSaida("Historico.Paciente").Documentacao(DocumentarParametroHistoricoPacienteDePainelOutput);
        commands.ParametroSaida("Historico.DataNascimento").Documentacao(DocumentarParametroHistoricoDataNascimentoDePainelOutput);
        commands.ParametroSaida("Historico.DataInicio").Documentacao(DocumentarParametroHistoricoDataInicioDePainelOutput);
        commands.ParametroSaida("Historico.DataFim").Documentacao(DocumentarParametroHistoricoDataFimDePainelOutput);
        commands.ParametroSaida("Historico.StatusAgendamento").Documentacao(DocumentarParametroHistoricoStatusAgendamentoDePainelOutput);
        commands.ParametroSaida("Historico.StatusProntuario").Documentacao(DocumentarParametroHistoricoStatusProntuarioDePainelOutput);
        commands.ParametroSaida("Historico.Versao").Documentacao(DocumentarParametroHistoricoVersaoDePainelOutput);
        commands.ParametroSaida("Historico.AtendimentoIniciadoEm").Documentacao(DocumentarParametroHistoricoAtendimentoIniciadoEmDePainelOutput);
        commands.ParametroSaida("Historico.AtendimentoEncerradoEm").Documentacao(DocumentarParametroHistoricoAtendimentoEncerradoEmDePainelOutput);
        commands.ParametroSaida("Historico.RegistroFinalizadoEm").Documentacao(DocumentarParametroHistoricoRegistroFinalizadoEmDePainelOutput);
        commands.ParametroSaida("Historico.Prontuario").Documentacao(DocumentarParametroHistoricoProntuarioDePainelOutput);
        commands.ParametroSaida("Historico.QueixaPrincipal").Documentacao(DocumentarParametroHistoricoQueixaPrincipalDePainelOutput);
        commands.ParametroSaida("Historico.RegistroDocumental").Documentacao(DocumentarParametroHistoricoRegistroDocumentalDePainelOutput);
        commands.ParametroSaida("Historico.ObjetivosCurtoPrazo").Documentacao(DocumentarParametroHistoricoObjetivosCurtoPrazoDePainelOutput);
        commands.ParametroSaida("Historico.ObjetivosLongoPrazo").Documentacao(DocumentarParametroHistoricoObjetivosLongoPrazoDePainelOutput);
        commands.ParametroSaida("Historico.ExerciciosTarefasSugeridas").Documentacao(DocumentarParametroHistoricoExerciciosTarefasSugeridasDePainelOutput);
        commands.ParametroSaida("Historico.EncaminhamentoOutrosProfissionais").Documentacao(DocumentarParametroHistoricoEncaminhamentoOutrosProfissionaisDePainelOutput);
        commands.ParametroSaida("Historico.FrequenciaSugeridaSessooes").Documentacao(DocumentarParametroHistoricoFrequenciaSugeridaSessooesDePainelOutput);
        commands.ParametroSaida("Historico.InformacoesRelevantesFuturasConsultas").Documentacao(DocumentarParametroHistoricoInformacoesRelevantesFuturasConsultasDePainelOutput);
        commands.ParametroSaida("Historico.SugestoesIncorporadas").Documentacao(DocumentarParametroHistoricoSugestoesIncorporadasDePainelOutput);
        commands.ParametroSaida("Historico.ServicoId").Documentacao(DocumentarParametroHistoricoServicoIdDePainelOutput);
        commands.ParametroSaida("Historico.ServicoNome").Documentacao(DocumentarParametroHistoricoServicoNomeDePainelOutput);
        commands.ParametroSaida("Historico.ModeloConsulta").Documentacao(DocumentarParametroHistoricoModeloConsultaDePainelOutput);
        commands.ParametroSaida("Historico.VersaoModeloConsulta").Documentacao(DocumentarParametroHistoricoVersaoModeloConsultaDePainelOutput);
        commands.ParametroSaida("Historico.TemplateResumoPadraoId").Documentacao(DocumentarParametroHistoricoTemplateResumoPadraoIdDePainelOutput);
        commands.ParametroSaida("Audios").Documentacao(DocumentarParametroAudiosDePainelOutput);
        commands.ParametroSaida("Audios.SagaId").Documentacao(DocumentarParametroAudiosSagaIdDePainelOutput);
        commands.ParametroSaida("Audios.Data").Documentacao(DocumentarParametroAudiosDataDePainelOutput);
        commands.ParametroSaida("Audios.Status").Documentacao(DocumentarParametroAudiosStatusDePainelOutput);
        commands.ParametroSaida("Audios.Transcricao").Documentacao(DocumentarParametroAudiosTranscricaoDePainelOutput);
        commands.ParametroSaida("Audios.Prontuario").Documentacao(DocumentarParametroAudiosProntuarioDePainelOutput);
        commands.ParametroSaida("Audios.QueixaPrincipal").Documentacao(DocumentarParametroAudiosQueixaPrincipalDePainelOutput);
        commands.ParametroSaida("Audios.RegistroDocumental").Documentacao(DocumentarParametroAudiosRegistroDocumentalDePainelOutput);
        commands.ParametroSaida("Audios.StepFalhouId").Documentacao(DocumentarParametroAudiosStepFalhouIdDePainelOutput);
        commands.ParametroSaida("Audios.ModeloResumoId").Documentacao(DocumentarParametroAudiosModeloResumoIdDePainelOutput);
        commands.ParametroSaida("Audios.ModeloResumoNome").Documentacao(DocumentarParametroAudiosModeloResumoNomeDePainelOutput);
        commands.ParametroSaida("Audios.CamposResumo").Documentacao(DocumentarParametroAudiosCamposResumoDePainelOutput);
        commands.ParametroSaida("Audios.CamposResumo.Chave").Documentacao(DocumentarParametroAudiosCamposResumoChaveDePainelOutput);
        commands.ParametroSaida("Audios.CamposResumo.Titulo").Documentacao(DocumentarParametroAudiosCamposResumoTituloDePainelOutput);
        commands.ParametroSaida("Audios.CamposResumo.Texto").Documentacao(DocumentarParametroAudiosCamposResumoTextoDePainelOutput);
    }
    private static void VincularParametrosDeAgendarAtendimento(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("PacienteId").Documentacao(DocumentarParametroPacienteIdDeAgendaInput);
        commands.ParametroEntrada("DataInicio").Documentacao(DocumentarParametroDataInicioDeAgendaInput);
        commands.ParametroEntrada("DataFim").Documentacao(DocumentarParametroDataFimDeAgendaInput);
        commands.ParametroEntrada("ServicoId").Documentacao(DocumentarParametroServicoIdDeAgendaInput);
        commands.ParametroEntrada("ModeloConsulta").Documentacao(DocumentarParametroModeloConsultaDeAgendaInput);
        commands.ParametroEntrada("VersaoModeloConsulta").Documentacao(DocumentarParametroVersaoModeloConsultaDeAgendaInput);
        commands.ParametroSaida("SessaoId").Documentacao(DocumentarParametroSessaoIdDeAlteracaoOutput);
        commands.ParametroSaida("Versao").Documentacao(DocumentarParametroVersaoDeAlteracaoOutput);
    }
    private static void VincularParametrosDeIniciarAtendimento(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("SessaoId").Documentacao(DocumentarParametroSessaoIdDeVersaoInput);
        commands.ParametroEntrada("Versao").Documentacao(DocumentarParametroVersaoDeVersaoInput);
        commands.ParametroSaida("SessaoId").Documentacao(DocumentarParametroSessaoIdDeAlteracaoOutput);
        commands.ParametroSaida("Versao").Documentacao(DocumentarParametroVersaoDeAlteracaoOutput);
    }
    private static void VincularParametrosDeEncerrarAtendimento(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("SessaoId").Documentacao(DocumentarParametroSessaoIdDeVersaoInput);
        commands.ParametroEntrada("Versao").Documentacao(DocumentarParametroVersaoDeVersaoInput);
        commands.ParametroSaida("SessaoId").Documentacao(DocumentarParametroSessaoIdDeAlteracaoOutput);
        commands.ParametroSaida("Versao").Documentacao(DocumentarParametroVersaoDeAlteracaoOutput);
    }
    private static void VincularParametrosDeCancelarAtendimento(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("SessaoId").Documentacao(DocumentarParametroSessaoIdDeVersaoInput);
        commands.ParametroEntrada("Versao").Documentacao(DocumentarParametroVersaoDeVersaoInput);
        commands.ParametroSaida("SessaoId").Documentacao(DocumentarParametroSessaoIdDeAlteracaoOutput);
        commands.ParametroSaida("Versao").Documentacao(DocumentarParametroVersaoDeAlteracaoOutput);
    }
    private static void VincularParametrosDeRegistrarFalta(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("SessaoId").Documentacao(DocumentarParametroSessaoIdDeVersaoInput);
        commands.ParametroEntrada("Versao").Documentacao(DocumentarParametroVersaoDeVersaoInput);
        commands.ParametroSaida("SessaoId").Documentacao(DocumentarParametroSessaoIdDeAlteracaoOutput);
        commands.ParametroSaida("Versao").Documentacao(DocumentarParametroVersaoDeAlteracaoOutput);
    }
    private static void VincularParametrosDeSalvarRegistro(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("SessaoId").Documentacao(DocumentarParametroSessaoIdDeRegistroInput);
        commands.ParametroEntrada("Versao").Documentacao(DocumentarParametroVersaoDeRegistroInput);
        commands.ParametroEntrada("Prontuario").Documentacao(DocumentarParametroProntuarioDeRegistroInput);
        commands.ParametroEntrada("QueixaPrincipal").Documentacao(DocumentarParametroQueixaPrincipalDeRegistroInput);
        commands.ParametroEntrada("RegistroDocumental").Documentacao(DocumentarParametroRegistroDocumentalDeRegistroInput);
        commands.ParametroEntrada("ObjetivosCurtoPrazo").Documentacao(DocumentarParametroObjetivosCurtoPrazoDeRegistroInput);
        commands.ParametroEntrada("ObjetivosLongoPrazo").Documentacao(DocumentarParametroObjetivosLongoPrazoDeRegistroInput);
        commands.ParametroEntrada("ExerciciosTarefasSugeridas").Documentacao(DocumentarParametroExerciciosTarefasSugeridasDeRegistroInput);
        commands.ParametroEntrada("EncaminhamentoOutrosProfissionais").Documentacao(DocumentarParametroEncaminhamentoOutrosProfissionaisDeRegistroInput);
        commands.ParametroEntrada("FrequenciaSugeridaSessooes").Documentacao(DocumentarParametroFrequenciaSugeridaSessooesDeRegistroInput);
        commands.ParametroEntrada("InformacoesRelevantesFuturasConsultas").Documentacao(DocumentarParametroInformacoesRelevantesFuturasConsultasDeRegistroInput);
        commands.ParametroEntrada("Revisado").Documentacao(DocumentarParametroRevisadoDeRegistroInput);
        commands.ParametroEntrada("Motivo").Documentacao(DocumentarParametroMotivoDeRegistroInput);
        commands.ParametroEntrada("IncorporarSagaId").Documentacao(DocumentarParametroIncorporarSagaIdDeRegistroInput);
        commands.ParametroSaida("SessaoId").Documentacao(DocumentarParametroSessaoIdDeAlteracaoOutput);
        commands.ParametroSaida("Versao").Documentacao(DocumentarParametroVersaoDeAlteracaoOutput);
    }
    private static void VincularParametrosDeFinalizarRegistro(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("SessaoId").Documentacao(DocumentarParametroSessaoIdDeRegistroInput);
        commands.ParametroEntrada("Versao").Documentacao(DocumentarParametroVersaoDeRegistroInput);
        commands.ParametroEntrada("Prontuario").Documentacao(DocumentarParametroProntuarioDeRegistroInput);
        commands.ParametroEntrada("QueixaPrincipal").Documentacao(DocumentarParametroQueixaPrincipalDeRegistroInput);
        commands.ParametroEntrada("RegistroDocumental").Documentacao(DocumentarParametroRegistroDocumentalDeRegistroInput);
        commands.ParametroEntrada("ObjetivosCurtoPrazo").Documentacao(DocumentarParametroObjetivosCurtoPrazoDeRegistroInput);
        commands.ParametroEntrada("ObjetivosLongoPrazo").Documentacao(DocumentarParametroObjetivosLongoPrazoDeRegistroInput);
        commands.ParametroEntrada("ExerciciosTarefasSugeridas").Documentacao(DocumentarParametroExerciciosTarefasSugeridasDeRegistroInput);
        commands.ParametroEntrada("EncaminhamentoOutrosProfissionais").Documentacao(DocumentarParametroEncaminhamentoOutrosProfissionaisDeRegistroInput);
        commands.ParametroEntrada("FrequenciaSugeridaSessooes").Documentacao(DocumentarParametroFrequenciaSugeridaSessooesDeRegistroInput);
        commands.ParametroEntrada("InformacoesRelevantesFuturasConsultas").Documentacao(DocumentarParametroInformacoesRelevantesFuturasConsultasDeRegistroInput);
        commands.ParametroEntrada("Revisado").Documentacao(DocumentarParametroRevisadoDeRegistroInput);
        commands.ParametroEntrada("Motivo").Documentacao(DocumentarParametroMotivoDeRegistroInput);
        commands.ParametroEntrada("IncorporarSagaId").Documentacao(DocumentarParametroIncorporarSagaIdDeRegistroInput);
        commands.ParametroSaida("SessaoId").Documentacao(DocumentarParametroSessaoIdDeAlteracaoOutput);
        commands.ParametroSaida("Versao").Documentacao(DocumentarParametroVersaoDeAlteracaoOutput);
    }
    private static void VincularParametrosDeCorrigirRegistro(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("SessaoId").Documentacao(DocumentarParametroSessaoIdDeRegistroInput);
        commands.ParametroEntrada("Versao").Documentacao(DocumentarParametroVersaoDeRegistroInput);
        commands.ParametroEntrada("Prontuario").Documentacao(DocumentarParametroProntuarioDeRegistroInput);
        commands.ParametroEntrada("QueixaPrincipal").Documentacao(DocumentarParametroQueixaPrincipalDeRegistroInput);
        commands.ParametroEntrada("RegistroDocumental").Documentacao(DocumentarParametroRegistroDocumentalDeRegistroInput);
        commands.ParametroEntrada("ObjetivosCurtoPrazo").Documentacao(DocumentarParametroObjetivosCurtoPrazoDeRegistroInput);
        commands.ParametroEntrada("ObjetivosLongoPrazo").Documentacao(DocumentarParametroObjetivosLongoPrazoDeRegistroInput);
        commands.ParametroEntrada("ExerciciosTarefasSugeridas").Documentacao(DocumentarParametroExerciciosTarefasSugeridasDeRegistroInput);
        commands.ParametroEntrada("EncaminhamentoOutrosProfissionais").Documentacao(DocumentarParametroEncaminhamentoOutrosProfissionaisDeRegistroInput);
        commands.ParametroEntrada("FrequenciaSugeridaSessooes").Documentacao(DocumentarParametroFrequenciaSugeridaSessooesDeRegistroInput);
        commands.ParametroEntrada("InformacoesRelevantesFuturasConsultas").Documentacao(DocumentarParametroInformacoesRelevantesFuturasConsultasDeRegistroInput);
        commands.ParametroEntrada("Revisado").Documentacao(DocumentarParametroRevisadoDeRegistroInput);
        commands.ParametroEntrada("Motivo").Documentacao(DocumentarParametroMotivoDeRegistroInput);
        commands.ParametroEntrada("IncorporarSagaId").Documentacao(DocumentarParametroIncorporarSagaIdDeRegistroInput);
        commands.ParametroSaida("SessaoId").Documentacao(DocumentarParametroSessaoIdDeAlteracaoOutput);
        commands.ParametroSaida("Versao").Documentacao(DocumentarParametroVersaoDeAlteracaoOutput);
    }
    private static void VincularParametrosDeVincularProfissional(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("ProfissionalId").Documentacao(DocumentarParametroProfissionalIdDeVinculoInput);
        commands.ParametroEntrada("UsuarioId").Documentacao(DocumentarParametroUsuarioIdDeVinculoInput);
        commands.ParametroSaida("SessaoId").Documentacao(DocumentarParametroSessaoIdDeAlteracaoOutput);
        commands.ParametroSaida("Versao").Documentacao(DocumentarParametroVersaoDeAlteracaoOutput);
    }

    private static void DocumentarParametroAudiosStepAguardandoCreditoIdDeConsultarAtendimentos(Documentacao d) => d.Descricao("Identifica a etapa de áudio aguardando créditos (status 7); zero quando não há essa espera. O painel apresenta Aguardando créditos, distinto de Processando e Falha. Verifique a disponibilidade de créditos e o estado da etapa pelo fluxo existente, sem reenviar o áudio por inferência.");
}
