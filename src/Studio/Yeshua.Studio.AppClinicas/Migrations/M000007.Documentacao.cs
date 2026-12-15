using Dominio;

namespace AppClinicas;

// Declarações documentais constantes, avaliadas somente na exportação offline.
public sealed partial class M000007
{
    private static void DocumentarCampoTipoEstruturaDaEntidadeClinica(Documentacao d) => d.Descricao("Estrutura de atendimento do estabelecimento: 1 individual ou 2 equipe; não representa nível de permissão do usuário.");

    private static void DocumentarMetodoAbrirConfiguracaoClinica(Documentacao d) => d.Descricao("Consulta ou prepara a configuração inicial da clínica pelo fluxo existente.").FuncionamentoERegras("Entrada vazia. Leia SagaId, SagaStepId, Etapa e Concluida. Se incompleta, confirme estabelecimento, profissional e serviço em suas etapas; reutilize os IDs da saga retornados, sem inventar ou avançar etapas. Execute novamente para acompanhar o estado. Exige acesso de configuração da clínica.").TermosRelacionados("configurar consultório","primeiro acesso","instalação").RelacionarOperacao("Clinica.Clinica.Configuracao.ConfirmarEstabelecimentoClinica").RelacionarOperacao("Clinica.Clinica.Configuracao.ConfirmarProfissionalClinica").RelacionarOperacao("Clinica.Clinica.Configuracao.ConfirmarServicoClinica");
    private static void DocumentarMetodoConfirmarEstabelecimentoClinica(Documentacao d) => d.Descricao("Confirma o estabelecimento na etapa de configuração inicial.").FuncionamentoERegras("Use SagaId e SagaStepId retornados por AbrirConfiguracaoClinica. Escolha uma ClinicaId existente ou informe os dados de criação conforme o fluxo. TipoEstrutura aceita 1 individual ou 2 equipe. A resposta Accepted/InboxId confirma recebimento pela saga; consulte novamente a configuração para saber qual é a próxima etapa.").TermosRelacionados("criar clínica","estabelecimento","configuração inicial").RelacionarOperacao("Clinica.Clinica.Configuracao.AbrirConfiguracaoClinica").RelacionarOperacao("Clinica.Clinica.Configuracao.ConfirmarProfissionalClinica");
    private static void DocumentarMetodoConfirmarProfissionalClinica(Documentacao d) => d.Descricao("Confirma o profissional da etapa de configuração inicial.").FuncionamentoERegras("Use os identificadores da etapa atual da saga. Selecione o ProfissionalId existente ou os dados para o novo profissional. O fluxo faz o vínculo ao usuário atual; não atribua outro usuário por inferência. Reconsulte AbrirConfiguracaoClinica após o aceite.").TermosRelacionados("profissional inicial","configurar psicóloga").RelacionarOperacao("Clinica.Clinica.Configuracao.AbrirConfiguracaoClinica").RelacionarOperacao("Clinica.Clinica.Configuracao.ConfirmarServicoClinica");
    private static void DocumentarMetodoConfirmarServicoClinica(Documentacao d) => d.Descricao("Confirma o serviço da etapa de configuração inicial.").FuncionamentoERegras("Use os IDs da etapa atual. Selecione ServicoId existente ou informe Nome, Valor e ModeloConsulta suportado para o serviço inicial. Accepted significa aceite da etapa, não conclusão de todas as etapas; reconsulte AbrirConfiguracaoClinica.").TermosRelacionados("serviço inicial","primeira consulta","configuração").RelacionarOperacao("Clinica.Clinica.Configuracao.AbrirConfiguracaoClinica");

    private static void DocumentarParametroSagaIdDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Identificador da saga retornado pelo servidor. Reutilize o ID da execução correspondente.");
    private static void DocumentarParametroSagaStepIdDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Identificador da etapa atual retornado pelo servidor, pertencente à mesma saga.");
    private static void DocumentarParametroEtapaDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Etapa atual da configuração determinada pela saga; não incrementar manualmente.");
    private static void DocumentarParametroConcluidaDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Indica conclusão da configuração inicial, distinto de Accepted de uma etapa.");
    private static void DocumentarParametroClinicasDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Estabelecimentos retornados para seleção na configuração.");
    private static void DocumentarParametroClinicasIdDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarParametroClinicasNomeDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Nome legível para seleção e identificação; não substitui o identificador numérico nas referências.");
    private static void DocumentarParametroClinicasEnderecoDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Endereço informado para o cadastro. Não deduza a localização por outros dados pessoais.");
    private static void DocumentarParametroClinicasTelefoneDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Telefone de contato textual. Preserve código de área e o formato informado; não invente um telefone para satisfazer o contrato.");
    private static void DocumentarParametroClinicasTipoEstruturaDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Estrutura de atendimento do estabelecimento: 1 individual ou 2 equipe; não representa nível de permissão do usuário.").Opcao(1,"Individual").Opcao(2,"Equipe");
    private static void DocumentarParametroProfissionaisDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Profissionais retornados para configurar e vincular.");
    private static void DocumentarParametroProfissionaisIdDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarParametroProfissionaisNomeDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Nome legível para seleção e identificação; não substitui o identificador numérico nas referências.");
    private static void DocumentarParametroProfissionaisTelefoneDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Telefone de contato textual. Preserve código de área e o formato informado; não invente um telefone para satisfazer o contrato.");
    private static void DocumentarParametroProfissionaisVinculadoDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Indica vínculo do profissional com o contexto de usuário.");
    private static void DocumentarParametroServicosDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Serviços selecionáveis; copie ID, modelo e versão do mesmo item.");
    private static void DocumentarParametroServicosIdDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarParametroServicosNomeDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Nome legível para seleção e identificação; não substitui o identificador numérico nas referências.");
    private static void DocumentarParametroServicosValorDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Valor monetário informado para o serviço ou movimento, com duas casas decimais. Não presumir liquidação por existir valor cadastrado.");
    private static void DocumentarParametroServicosModeloConsultaDeConfiguracaoClinicaOutput(Documentacao d) => d.Descricao("Modelo de atendimento: 1 psicologia completa, 2 registro simplificado. É diferente do template de resumo; para agendar copie modelo e versão do mesmo serviço retornado por ConsultarServicosAgendamento.").Opcao(1,"Psicologia completa").Opcao(2,"Registro simplificado");
    private static void DocumentarParametroSagaIdDeEstabelecimentoInicialInput(Documentacao d) => d.Descricao("Identificador da saga retornado pelo servidor. Reutilize o ID da execução correspondente.");
    private static void DocumentarParametroSagaStepIdDeEstabelecimentoInicialInput(Documentacao d) => d.Descricao("Identificador da etapa atual retornado pelo servidor, pertencente à mesma saga.");
    private static void DocumentarParametroClinicaIdDeEstabelecimentoInicialInput(Documentacao d) => d.Descricao("Estabelecimento existente selecionado; zero representa criação com os dados exigidos pelo fluxo.");
    private static void DocumentarParametroNomeDeEstabelecimentoInicialInput(Documentacao d) => d.Descricao("Nome legível para seleção e identificação; não substitui o identificador numérico nas referências.");
    private static void DocumentarParametroEnderecoDeEstabelecimentoInicialInput(Documentacao d) => d.Descricao("Endereço informado para o cadastro. Não deduza a localização por outros dados pessoais.");
    private static void DocumentarParametroTelefoneDeEstabelecimentoInicialInput(Documentacao d) => d.Descricao("Telefone de contato textual. Preserve código de área e o formato informado; não invente um telefone para satisfazer o contrato.");
    private static void DocumentarParametroTipoEstruturaDeEstabelecimentoInicialInput(Documentacao d) => d.Descricao("Estrutura de atendimento do estabelecimento: 1 individual ou 2 equipe; não representa nível de permissão do usuário.").Opcao(1,"Individual").Opcao(2,"Equipe");
    private static void DocumentarParametroAcceptedDeConfiguracaoAceitaOutput(Documentacao d) => d.Descricao("Confirma o aceite da etapa na Inbox; não comprova conclusão de toda a saga.");
    private static void DocumentarParametroSagaIdDeConfiguracaoAceitaOutput(Documentacao d) => d.Descricao("Identificador da saga retornado pelo servidor. Reutilize o ID da execução correspondente.");
    private static void DocumentarParametroSagaStepIdDeConfiguracaoAceitaOutput(Documentacao d) => d.Descricao("Identificador da etapa atual retornado pelo servidor, pertencente à mesma saga.");
    private static void DocumentarParametroInboxIdDeConfiguracaoAceitaOutput(Documentacao d) => d.Descricao("Identificador de recebimento na Inbox.");
    private static void DocumentarParametroCorrelationIdDeConfiguracaoAceitaOutput(Documentacao d) => d.Descricao("Identificador de correlação para rastreio; não concede acesso.");
    private static void DocumentarParametroStepKeyDeConfiguracaoAceitaOutput(Documentacao d) => d.Descricao("Chave técnica da etapa devolvida pelo servidor.");
    private static void DocumentarParametroSagaIdDeProfissionalInicialInput(Documentacao d) => d.Descricao("Identificador da saga retornado pelo servidor. Reutilize o ID da execução correspondente.");
    private static void DocumentarParametroSagaStepIdDeProfissionalInicialInput(Documentacao d) => d.Descricao("Identificador da etapa atual retornado pelo servidor, pertencente à mesma saga.");
    private static void DocumentarParametroProfissionalIdDeProfissionalInicialInput(Documentacao d) => d.Descricao("Identificador de Profissional associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("Profissional","Id");
    private static void DocumentarParametroNomeDeProfissionalInicialInput(Documentacao d) => d.Descricao("Nome legível para seleção e identificação; não substitui o identificador numérico nas referências.");
    private static void DocumentarParametroTelefoneDeProfissionalInicialInput(Documentacao d) => d.Descricao("Telefone de contato textual. Preserve código de área e o formato informado; não invente um telefone para satisfazer o contrato.");
    private static void DocumentarParametroSagaIdDeServicoInicialInput(Documentacao d) => d.Descricao("Identificador da saga retornado pelo servidor. Reutilize o ID da execução correspondente.");
    private static void DocumentarParametroSagaStepIdDeServicoInicialInput(Documentacao d) => d.Descricao("Identificador da etapa atual retornado pelo servidor, pertencente à mesma saga.");
    private static void DocumentarParametroServicoIdDeServicoInicialInput(Documentacao d) => d.Descricao("Identificador de Servico associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("Servico","Id");
    private static void DocumentarParametroNomeDeServicoInicialInput(Documentacao d) => d.Descricao("Nome legível para seleção e identificação; não substitui o identificador numérico nas referências.");
    private static void DocumentarParametroValorDeServicoInicialInput(Documentacao d) => d.Descricao("Valor monetário informado para o serviço ou movimento, com duas casas decimais. Não presumir liquidação por existir valor cadastrado.");
    private static void DocumentarParametroModeloConsultaDeServicoInicialInput(Documentacao d) => d.Descricao("Modelo de atendimento: 1 psicologia completa, 2 registro simplificado. É diferente do template de resumo; para agendar copie modelo e versão do mesmo serviço retornado por ConsultarServicosAgendamento.").Opcao(1,"Psicologia completa").Opcao(2,"Registro simplificado");

    private static void VincularParametrosDeAbrirConfiguracaoClinica(Dominio.UseCaseGroup commands)
    {
        commands.ParametroSaida("SagaId").Documentacao(DocumentarParametroSagaIdDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("SagaStepId").Documentacao(DocumentarParametroSagaStepIdDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Etapa").Documentacao(DocumentarParametroEtapaDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Concluida").Documentacao(DocumentarParametroConcluidaDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Clinicas").Documentacao(DocumentarParametroClinicasDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Clinicas.Id").Documentacao(DocumentarParametroClinicasIdDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Clinicas.Nome").Documentacao(DocumentarParametroClinicasNomeDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Clinicas.Endereco").Documentacao(DocumentarParametroClinicasEnderecoDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Clinicas.Telefone").Documentacao(DocumentarParametroClinicasTelefoneDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Clinicas.TipoEstrutura").Documentacao(DocumentarParametroClinicasTipoEstruturaDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Profissionais").Documentacao(DocumentarParametroProfissionaisDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Profissionais.Id").Documentacao(DocumentarParametroProfissionaisIdDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Profissionais.Nome").Documentacao(DocumentarParametroProfissionaisNomeDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Profissionais.Telefone").Documentacao(DocumentarParametroProfissionaisTelefoneDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Profissionais.Vinculado").Documentacao(DocumentarParametroProfissionaisVinculadoDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Servicos").Documentacao(DocumentarParametroServicosDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Servicos.Id").Documentacao(DocumentarParametroServicosIdDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Servicos.Nome").Documentacao(DocumentarParametroServicosNomeDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Servicos.Valor").Documentacao(DocumentarParametroServicosValorDeConfiguracaoClinicaOutput);
        commands.ParametroSaida("Servicos.ModeloConsulta").Documentacao(DocumentarParametroServicosModeloConsultaDeConfiguracaoClinicaOutput);
    }
    private static void VincularParametrosDeConfirmarEstabelecimentoClinica(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("SagaId").Documentacao(DocumentarParametroSagaIdDeEstabelecimentoInicialInput);
        commands.ParametroEntrada("SagaStepId").Documentacao(DocumentarParametroSagaStepIdDeEstabelecimentoInicialInput);
        commands.ParametroEntrada("ClinicaId").Documentacao(DocumentarParametroClinicaIdDeEstabelecimentoInicialInput);
        commands.ParametroEntrada("Nome").Documentacao(DocumentarParametroNomeDeEstabelecimentoInicialInput);
        commands.ParametroEntrada("Endereco").Documentacao(DocumentarParametroEnderecoDeEstabelecimentoInicialInput);
        commands.ParametroEntrada("Telefone").Documentacao(DocumentarParametroTelefoneDeEstabelecimentoInicialInput);
        commands.ParametroEntrada("TipoEstrutura").Documentacao(DocumentarParametroTipoEstruturaDeEstabelecimentoInicialInput);
        commands.ParametroSaida("Accepted").Documentacao(DocumentarParametroAcceptedDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("SagaId").Documentacao(DocumentarParametroSagaIdDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("SagaStepId").Documentacao(DocumentarParametroSagaStepIdDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("InboxId").Documentacao(DocumentarParametroInboxIdDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("CorrelationId").Documentacao(DocumentarParametroCorrelationIdDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("StepKey").Documentacao(DocumentarParametroStepKeyDeConfiguracaoAceitaOutput);
    }
    private static void VincularParametrosDeConfirmarProfissionalClinica(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("SagaId").Documentacao(DocumentarParametroSagaIdDeProfissionalInicialInput);
        commands.ParametroEntrada("SagaStepId").Documentacao(DocumentarParametroSagaStepIdDeProfissionalInicialInput);
        commands.ParametroEntrada("ProfissionalId").Documentacao(DocumentarParametroProfissionalIdDeProfissionalInicialInput);
        commands.ParametroEntrada("Nome").Documentacao(DocumentarParametroNomeDeProfissionalInicialInput);
        commands.ParametroEntrada("Telefone").Documentacao(DocumentarParametroTelefoneDeProfissionalInicialInput);
        commands.ParametroSaida("Accepted").Documentacao(DocumentarParametroAcceptedDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("SagaId").Documentacao(DocumentarParametroSagaIdDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("SagaStepId").Documentacao(DocumentarParametroSagaStepIdDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("InboxId").Documentacao(DocumentarParametroInboxIdDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("CorrelationId").Documentacao(DocumentarParametroCorrelationIdDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("StepKey").Documentacao(DocumentarParametroStepKeyDeConfiguracaoAceitaOutput);
    }
    private static void VincularParametrosDeConfirmarServicoClinica(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("SagaId").Documentacao(DocumentarParametroSagaIdDeServicoInicialInput);
        commands.ParametroEntrada("SagaStepId").Documentacao(DocumentarParametroSagaStepIdDeServicoInicialInput);
        commands.ParametroEntrada("ServicoId").Documentacao(DocumentarParametroServicoIdDeServicoInicialInput);
        commands.ParametroEntrada("Nome").Documentacao(DocumentarParametroNomeDeServicoInicialInput);
        commands.ParametroEntrada("Valor").Documentacao(DocumentarParametroValorDeServicoInicialInput);
        commands.ParametroEntrada("ModeloConsulta").Documentacao(DocumentarParametroModeloConsultaDeServicoInicialInput);
        commands.ParametroSaida("Accepted").Documentacao(DocumentarParametroAcceptedDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("SagaId").Documentacao(DocumentarParametroSagaIdDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("SagaStepId").Documentacao(DocumentarParametroSagaStepIdDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("InboxId").Documentacao(DocumentarParametroInboxIdDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("CorrelationId").Documentacao(DocumentarParametroCorrelationIdDeConfiguracaoAceitaOutput);
        commands.ParametroSaida("StepKey").Documentacao(DocumentarParametroStepKeyDeConfiguracaoAceitaOutput);
    }
}
