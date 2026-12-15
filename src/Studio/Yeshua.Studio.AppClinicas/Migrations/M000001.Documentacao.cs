using Dominio;

namespace AppClinicas;

// Declarações documentais constantes, avaliadas somente na exportação offline.
public partial class M000001
{
    private static void DocumentarAplicativoClinica(Documentacao d) => d
        .Descricao("Clínica: cadastro de pacientes e serviços, agenda, atendimento, prontuário, áudio, transcrição e resumo revisado.")
        .Objetivo("Conduzir o atendimento do profissional no tenant autenticado, do agendamento à revisão do registro.")
        .FuncionamentoERegras("Use o consentimento OAuth do conector para autenticar na Central; não peça senhas no chat. Explore o catálogo da Clínica e consulte os contratos antes de executar. Comece por ConsultarAtendimentos, que resolve o profissional e indica configuração pendente. Pacientes são cadastros clínicos, não contas de usuário. Consulte ConsultarServicosAgendamento para IDs, modelo e versão. Para uma consulta use AgendarAtendimento; para repetir use PreverRecorrenciaConsultas, apresente datas e conflitos e só confirme com revisão explícita. Inicie o atendimento antes de registrar, encerre-o e revise antes de FinalizarRegistro. A gravação usa sessão de upload e a saga existente para transcrição e resumo; aceite do envio não comprova conclusão. Templates são cadastros no banco, distintos dos modelos de consulta; o padrão do serviço pode ser substituído na escolha do upload. Sugestões de IA precisam ser revisadas antes de incorporar. Configuração inicial usa a saga AbrirConfiguracaoClinica. O financeiro tem seus cadastros próprios; não presumir lançamento automático pela finalização. Para abrir chamado de ajuda, descubra as operações de suporte na Central; não simule um chamado em uma tabela clínica. Cada API decide seus acessos; não precisa ser superadministrador do datacenter para usar a Clínica.")
        .TermosRelacionados("clínica", "consultório", "psicóloga", "terapeuta", "agenda", "recorrência", "prontuário", "transcrição", "template de resumo")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarServicosAgendamento")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas")
        .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarModelosResumo")
        .RelacionarOperacao("Clinica.Clinica.Configuracao.AbrirConfiguracaoClinica");
    private static void DocumentarEntidadeClinica(Documentacao d) => d.Descricao("Estabelecimento de atendimento do tenant, com nome, endereço e contato.").FuncionamentoERegras("Configuração inicial do consultório ou equipe. Abra AbrirConfiguracaoClinica e confirme as etapas devolvidas pela saga; um cadastro de clínica não concede acessos de usuário.").TermosRelacionados("consultório","estabelecimento","equipe").RelacionarOperacao("Clinica.Clinica.Configuracao.AbrirConfiguracaoClinica");
    private static void DocumentarCampoIdDaEntidadeClinica(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarCampoNomeDaEntidadeClinica(Documentacao d) => d.Descricao("Nome legível para seleção e identificação; não substitui o identificador numérico nas referências.");
    private static void DocumentarCampoEnderecoDaEntidadeClinica(Documentacao d) => d.Descricao("Endereço informado para o cadastro. Não deduza a localização por outros dados pessoais.");
    private static void DocumentarCampoTelefoneDaEntidadeClinica(Documentacao d) => d.Descricao("Telefone de contato textual. Preserve código de área e o formato informado; não invente um telefone para satisfazer o contrato.");

    private void VincularDocumentacaoDeOperacoesCompartilhadas()
    {
        this.Operacao("Clinica.Y.Contas.Login").Documentacao(DocumentarMetodoLogin);
        this.Operacao("Clinica.Y.Contas.OpenApplicationSession").Documentacao(DocumentarMetodoOpenApplicationSession);
        this.Operacao("Clinica.Y.Contas.RecoveryAccount").Documentacao(DocumentarMetodoRecoveryAccount);
        this.Operacao("Clinica.Y.Contas.CreateConta").Documentacao(DocumentarMetodoCreateConta);
        this.Operacao("Clinica.FileUpload.Infra.StarSessionUpload").Documentacao(DocumentarMetodoStarSessionUpload);
        this.Operacao("Clinica.FileUpload.Infra.SendFile").Documentacao(DocumentarMetodoSendFile);
        this.Operacao("Clinica.Saga.Operacao.RetrySagaStep").Documentacao(DocumentarMetodoRetrySagaStep);
        this.Operacao("HTTP.POST./CreateAccount").Documentacao(DocumentarMetodoCreateAccount);
        this.Operacao("HTTP.POST./ForgotPassword").Documentacao(DocumentarMetodoForgotPassword);
        this.Operacao("HTTP.POST./yapi/login").Documentacao(DocumentarMetodoLoginHttp);
        this.Operacao("HTTP.POST./upload").Documentacao(DocumentarMetodoUpload);
        this.Operacao("HTTP.POST./yapi/FileUpload/InfraSendFileUseCase2").Documentacao(DocumentarMetodoInfraSendFileUseCase2);
        this.Operacao("HTTP.GET./yapi/getMenu").Documentacao(DocumentarMetodoGetMenu);
        this.Operacao("HTTP.GET./yapi/health/live").Documentacao(DocumentarMetodoHealthLive);
        this.Operacao("HTTP.GET./yapi/health/ready").Documentacao(DocumentarMetodoHealthReady);
        this.Operacao("HTTP.GET./yapi/operational/catalog").Documentacao(DocumentarMetodoOperationalCatalog);
        this.Operacao("HTTP.POST./yapi/operational/diagnostics/ready").Documentacao(DocumentarMetodoDiagnosticsReady);
        this.Operacao("HTTP.GET./yapi/operational/identity").Documentacao(DocumentarMetodoOperationalIdentity);
        this.Operacao("HTTP.GET./yapi/operational/logging-policy").Documentacao(DocumentarMetodoReadLoggingPolicy);
        this.Operacao("HTTP.PUT./yapi/operational/logging-policy").Documentacao(DocumentarMetodoUpdateLoggingPolicy);
        this.Operacao("HTTP.GET./yapi/operational/telemetry").Documentacao(DocumentarMetodoOperationalTelemetry);
        this.Operacao("HTTP.GET./yapi/operational/users").Documentacao(DocumentarMetodoOperationalUsers);
    }
    private static void DocumentarMetodoLogin(Documentacao d) => d.Descricao("Autentica uma conta pelo contrato convencional da aplicação.").FuncionamentoERegras("No MCP use o fluxo OAuth apresentado pelo conector, preservando o login da Central e a sessão do aplicativo. Não solicite senha em conversa nem reconstrua tokens. Esta operação convencional não é uma autorização de datacenter.");
    private static void DocumentarMetodoOpenApplicationSession(Documentacao d) => d.Descricao("Abre a sessão de aplicação pelo mecanismo existente.").FuncionamentoERegras("Use somente o contexto e os dados exigidos pelo contrato de sessão; não altere o conteúdo de tokens. O acesso a módulos e operações é decidido pela API de destino.");
    private static void DocumentarMetodoRecoveryAccount(Documentacao d) => d.Descricao("Solicita recuperação da conta no fluxo convencional.").FuncionamentoERegras("Use somente os dados de recuperação previstos no contrato. Não altera permissões nem resolve erros de autorização de uma operação de negócio.");
    private static void DocumentarMetodoCreateConta(Documentacao d) => d.Descricao("Solicita criação de conta pelo fluxo convencional.").FuncionamentoERegras("Esta operação é distinta de cadastrar um paciente. Paciente pertence à clínica autenticada; uma conta de acesso pertence à identidade do usuário. Não criar uma conta de acesso para conseguir agendar um paciente.");
    private static void DocumentarMetodoStarSessionUpload(Documentacao d) => d.Descricao("Prepara sessão de upload vinculada à entidade e registro.").FuncionamentoERegras("No atendimento vincule EntityType=Sesoes e EntityId ao ID real da sessão; consulte o contrato para os nomes exatos. O token retornado é o vínculo de envio, não um token OAuth substituto. O processamento usa a saga PsychologySessionInsight existente.");
    private static void DocumentarMetodoSendFile(Documentacao d) => d.Descricao("Envia um fragmento de áudio da sessão de upload preparada.").FuncionamentoERegras("Use o token de upload retornado por StarSessionUpload, ChunkIndex e IsFinalChunk com a mesma gravação. FileStream exige arquivo, não uma string de caminho local. Ao concluir, acompanhe a saga no painel ConsultarAtendimentos; aceite do fragmento não significa transcrição ou resumo concluído. TemplateResumoId é uma escolha real do banco e suas instruções ficam congeladas no processamento.");
    private static void DocumentarMetodoRetrySagaStep(Documentacao d) => d.Descricao("Solicita nova tentativa da etapa recuperável de uma saga.").FuncionamentoERegras("Use o ID da saga e da etapa que realmente falhou, obtidos no estado do processamento. Não criar uma nova saga nem repetir toda a gravação por inferência. A API aplica seus controles de acesso e elegibilidade da tentativa.");
    private static void DocumentarMetodoCreateAccount(Documentacao d) => d.Descricao("Rota legada de formulário de criação de conta, sem criação implementada.").FuncionamentoERegras("O endpoint atual retorna 204 sem cadastrar uma conta. Não interpretar a resposta vazia como usuário criado; utilize o fluxo convencional de cadastro de conta quando necessário.");
    private static void DocumentarMetodoForgotPassword(Documentacao d) => d.Descricao("Rota legada de recuperação que atualmente retorna não autorizado.").FuncionamentoERegras("Não representa recuperação concluída. Utilize RecoveryAccount no fluxo convencional disponível e preserve a mensagem retornada pelo servidor.");
    private static void DocumentarMetodoLoginHttp(Documentacao d) => d.Descricao("Login HTTP convencional da aplicação.").FuncionamentoERegras("Recebe Login e Password e devolve token em caso de sucesso. Para agentes conectados por MCP utilize o consentimento OAuth da Central; não peça senhas pelo chat nem utilize esta rota para elevar permissões.");
    private static void DocumentarMetodoUpload(Documentacao d) => d.Descricao("Recebe um arquivo de áudio e salva no armazenamento volátil do usuário autenticado.").FuncionamentoERegras("Requer multipart/form-data com arquivo no campo audio. É somente armazenamento: não inicia transcrição ou resumo nem cria atendimento. Para processamento do atendimento utilize sessão de upload e SendFile vinculados à sessão.");
    private static void DocumentarMetodoInfraSendFileUseCase2(Documentacao d) => d.Descricao("Recebe multipart de um fragmento de áudio e encaminha ao SendFile existente.").FuncionamentoERegras("Campos: token, chunkIndex inteiro, isFinalChunk booleano, fileName, contentType, arquivo fileStream e templateResumoId opcional inteiro positivo. Usa o mesmo token e contexto de upload. O último fragmento conclui envio; acompanhe o processamento em ConsultarAtendimentos. Não enviar caminhos de arquivos como se fossem bytes.");
    private static void DocumentarMetodoGetMenu(Documentacao d) => d.Descricao("Consulta navegação e sessão do aplicativo pelo contexto autenticado.").FuncionamentoERegras("O mecanismo existente pode emitir o token próprio do aplicativo. A ponte MCP usa literalmente esse token para chamar a API, sem recriá-lo. Menu não substitui a autorização na API e não exige privilégio de datacenter para operações clínicas.");
    private static void DocumentarMetodoHealthLive(Documentacao d) => d.Descricao("Consulta se o processo HTTP está vivo.").FuncionamentoERegras("Liveness não comprova que banco, worker, transcrição e resumo estão funcionando. Não interpretar HTTP 200 como homologação integral.");
    private static void DocumentarMetodoHealthReady(Documentacao d) => d.Descricao("Consulta a prontidão declarada pelo serviço.").FuncionamentoERegras("Prontidão é diagnóstico do serviço e depende das verificações implementadas; não substitui executar um fluxo real ou acompanhar o estado de uma saga.");
    private static void DocumentarMetodoOperationalCatalog(Documentacao d) => d.Descricao("Consulta o catálogo operacional publicado pela aplicação.").FuncionamentoERegras("Descreve a instrumentação e os recursos operacionais disponíveis. Não é uma consulta a pacientes nem a lista de operações de negócio do MCP.");
    private static void DocumentarMetodoDiagnosticsReady(Documentacao d) => d.Descricao("Verifica prontidão de uma sessão de coleta diagnóstica.").FuncionamentoERegras("Use o vínculo de sessão e revisão emitido pelo fluxo de Ajuda. Prontidão exige as confirmações do pipeline; cabeçalhos de contexto não concedem autorização. Não manter coleta sem sessão válida.");
    private static void DocumentarMetodoOperationalIdentity(Documentacao d) => d.Descricao("Consulta a identidade operacional do serviço.").FuncionamentoERegras("Retorna identidade e versão da aplicação para diagnóstico. Não é login, token do paciente nem lista de usuários.");
    private static void DocumentarMetodoReadLoggingPolicy(Documentacao d) => d.Descricao("Consulta a política operacional de captura vigente.").FuncionamentoERegras("Consulta de diagnóstico. As restrições NeverCapture e a ausência de dados sensíveis devem ser preservadas; não copiar conteúdo clínico para logs.");
    private static void DocumentarMetodoUpdateLoggingPolicy(Documentacao d) => d.Descricao("Atualiza a política operacional pelo contrato existente.").FuncionamentoERegras("Operação de controle, sujeita à autorização da API. Não habilitar captura de dados clínicos ou sensíveis para tentar resolver falhas de preenchimento de parâmetros.");
    private static void DocumentarMetodoOperationalTelemetry(Documentacao d) => d.Descricao("Consulta configuração ou estado da telemetria operacional.").FuncionamentoERegras("Diagnóstico de instrumentação, não uma leitura do prontuário nem prova de que uma gravação terminou.");
    private static void DocumentarMetodoOperationalUsers(Documentacao d) => d.Descricao("Consulta usuários pelo contexto operacional definido no contrato.").FuncionamentoERegras("Utilize somente para a finalidade e escopo permitidos pela API. Não confundir usuários de acesso com pacientes ou profissionais.");
}
