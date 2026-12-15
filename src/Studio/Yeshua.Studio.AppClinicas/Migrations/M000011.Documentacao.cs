using Dominio;
namespace AppClinicas;
public sealed partial class M000011
{
    private static void DocumentarEntidadeModeloResumo(Documentacao d) => d.Descricao("Cadastro histórico anterior a TemplateResumo.").FuncionamentoERegras("Estrutura interna de compatibilidade; M000012 converte os dados anteriores para TemplateResumo sem apagar o histórico. Não utilizar como uma segunda fonte de templates.").TermosRelacionados("template", "resumo", "personalizar", "copiar padrão").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarModelosResumo");
    private static void DocumentarCampoIdDaEntidadeModeloResumo(Documentacao d) => d.Descricao("Identificador do registro. TemplateResumo usa identidade inteira positiva; ModeloResumo é o identificador histórico textual anterior à conversão.");
    private static void DocumentarCampoNomeDaEntidadeModeloResumo(Documentacao d) => d.Descricao("Nome do template para seleção; obrigatório, até 150 caracteres.");
    private static void DocumentarCampoConfiguracaoJsonDaEntidadeModeloResumo(Documentacao d) => d.Descricao("JSON com orientacaoGeral e campos com chave e instrucao; dados sensíveis não são instruções. Use SalvarModeloResumo para validar a configuração.");
    private static void DocumentarCampoAtivoDaEntidadeModeloResumo(Documentacao d) => d.Descricao("Permite ou impede novos pedidos de resumo com o template, sem alterar pedidos já congelados.");
    private static void DocumentarCampoModeloResumoIdDaEntidadeServico(Documentacao d) => d.Descricao("Referência histórica preservada; não é a escolha de template de uma nova consulta.");
    private static void DocumentarCampoModeloResumoIdDaEntidadeSesoes(Documentacao d) => d.Descricao("Referência histórica preservada; não é a escolha de template de uma nova consulta.");

    private static void DocumentarMetodoConsultarModelosResumo(Documentacao d) => d.Descricao("Lista templates de resumo do sistema e da própria clínica, com campos e instruções.").FuncionamentoERegras("Entrada vazia. Modelos inclui padrões instalados no banco e templates do tenant. CamposDisponiveis informa as chaves exatas e os limites de destino. Sistema=true é protegido por migration: personalize enviando cópia a SalvarModeloResumo com Id=0. Para uma nova gravação escolha um template ativo compatível; a seleção não altera um resumo já solicitado.").TermosRelacionados("template","resumo","modelo","copiar padrão","instruções").RelacionarOperacao("Clinica.Clinica.Atendimentos.SalvarModeloResumo").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarServicosAgendamento");
    private static void DocumentarMetodoSalvarModeloResumo(Documentacao d) => d.Descricao("Cria ou edita um template de resumo da clínica.").FuncionamentoERegras("Id=0 cria uma cópia independente ou um template novo; Id positivo edita somente um template do próprio tenant. Padrões do sistema não são editáveis. Nome é obrigatório até 150 caracteres, OrientacaoGeral até 4000, Campos tem de 1 a 9 chaves distintas disponíveis e cada Instrucao não vazia tem até 2000 caracteres. Consulte ConsultarModelosResumo para as chaves e limites; não acrescente campos arbitrários. A mudança não modifica configurações já congeladas em sagas.").TermosRelacionados("cadastrar template","personalizar resumo","copiar modelo").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarModelosResumo");

    private static void DocumentarParametroModelosDeConsultaModelosResumoOutput(Documentacao d) => d.Descricao("Templates visíveis da clínica e padrões do sistema; escolha um ativo ou copie para personalizar.");
    private static void DocumentarParametroCamposDisponiveisDeConsultaModelosResumoOutput(Documentacao d) => d.Descricao("Chaves exatas e limites dos campos de destino. Não invente chaves a partir dos títulos.");
    private static void DocumentarParametroCamposDisponiveisChaveDeConsultaModelosResumoOutput(Documentacao d) => d.Descricao("Chave técnica exata de CamposDisponiveis, respeitando maiúsculas e minúsculas; não substitua pelo título.");
    private static void DocumentarParametroCamposDisponiveisTituloDeConsultaModelosResumoOutput(Documentacao d) => d.Descricao("Título legível do campo, distinto da chave técnica.");
    private static void DocumentarParametroCamposDisponiveisMaximoCaracteresDeConsultaModelosResumoOutput(Documentacao d) => d.Descricao("Limite de caracteres admitido no campo de destino do resumo.");
    private static void DocumentarParametroIdDeSalvarModeloResumoInput(Documentacao d) => d.Descricao("Zero cria um template ou cópia; positivo edita somente o template da própria clínica, preservando os padrões.");
    private static void DocumentarParametroNomeDeSalvarModeloResumoInput(Documentacao d) => d.Descricao("Nome legível para seleção e identificação; não substitui o identificador numérico nas referências.");
    private static void DocumentarParametroOrientacaoGeralDeSalvarModeloResumoInput(Documentacao d) => d.Descricao("Orientação comum aos campos do resumo, até 4000 caracteres. Não incluir dados do paciente na configuração reutilizável.");
    private static void DocumentarParametroCamposDeSalvarModeloResumoInput(Documentacao d) => d.Descricao("De um a nove campos distintos, com Chave e Instrucao. Use as chaves de CamposDisponiveis.");
    private static void DocumentarParametroCamposChaveDeSalvarModeloResumoInput(Documentacao d) => d.Descricao("Chave técnica exata de CamposDisponiveis, respeitando maiúsculas e minúsculas; não substitua pelo título.");
    private static void DocumentarParametroCamposInstrucaoDeSalvarModeloResumoInput(Documentacao d) => d.Descricao("Instrução não vazia de até 2000 caracteres para o campo, aplicada à transcrição.");
    private static void DocumentarParametroAtivoDeSalvarModeloResumoInput(Documentacao d) => d.Descricao("Permite ou impede novos pedidos de resumo com o template, sem alterar pedidos já congelados.");

    private static void VincularParametrosDeConsultarModelosResumo(Dominio.UseCaseGroup commands)
    {
        commands.ParametroSaida("Modelos").Documentacao(DocumentarParametroModelosDeConsultaModelosResumoOutput);
        commands.ParametroSaida("CamposDisponiveis").Documentacao(DocumentarParametroCamposDisponiveisDeConsultaModelosResumoOutput);
        commands.ParametroSaida("CamposDisponiveis.Chave").Documentacao(DocumentarParametroCamposDisponiveisChaveDeConsultaModelosResumoOutput);
        commands.ParametroSaida("CamposDisponiveis.Titulo").Documentacao(DocumentarParametroCamposDisponiveisTituloDeConsultaModelosResumoOutput);
        commands.ParametroSaida("CamposDisponiveis.MaximoCaracteres").Documentacao(DocumentarParametroCamposDisponiveisMaximoCaracteresDeConsultaModelosResumoOutput);

        commands.ParametroSaida("Modelos.Id").Documentacao(DocumentarParametroModelosIdDeConsultarModelosResumo);
        commands.ParametroSaida("Modelos.Nome").Documentacao(DocumentarParametroModelosNomeDeConsultarModelosResumo);
        commands.ParametroSaida("Modelos.OrientacaoGeral").Documentacao(DocumentarParametroModelosOrientacaoGeralDeConsultarModelosResumo);
        commands.ParametroSaida("Modelos.Campos").Documentacao(DocumentarParametroModelosCamposDeConsultarModelosResumo);
        commands.ParametroSaida("Modelos.Campos.Chave").Documentacao(DocumentarParametroModelosCamposChaveDeConsultarModelosResumo);
        commands.ParametroSaida("Modelos.Campos.Instrucao").Documentacao(DocumentarParametroModelosCamposInstrucaoDeConsultarModelosResumo);
        commands.ParametroSaida("Modelos.Sistema").Documentacao(DocumentarParametroModelosSistemaDeConsultarModelosResumo);
        commands.ParametroSaida("Modelos.Padrao").Documentacao(DocumentarParametroModelosPadraoDeConsultarModelosResumo);
        commands.ParametroSaida("Modelos.Ativo").Documentacao(DocumentarParametroModelosAtivoDeConsultarModelosResumo);
    }
    private static void VincularParametrosDeSalvarModeloResumo(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("Id").Documentacao(DocumentarParametroIdDeSalvarModeloResumoInput);
        commands.ParametroEntrada("Nome").Documentacao(DocumentarParametroNomeDeSalvarModeloResumoInput);
        commands.ParametroEntrada("OrientacaoGeral").Documentacao(DocumentarParametroOrientacaoGeralDeSalvarModeloResumoInput);
        commands.ParametroEntrada("Campos").Documentacao(DocumentarParametroCamposDeSalvarModeloResumoInput);
        commands.ParametroEntrada("Campos.Chave").Documentacao(DocumentarParametroCamposChaveDeSalvarModeloResumoInput);
        commands.ParametroEntrada("Campos.Instrucao").Documentacao(DocumentarParametroCamposInstrucaoDeSalvarModeloResumoInput);
        commands.ParametroEntrada("Ativo").Documentacao(DocumentarParametroAtivoDeSalvarModeloResumoInput);

        commands.ParametroSaida("Id").Documentacao(DocumentarParametroIdDeSalvarModeloResumo);
        commands.ParametroSaida("Nome").Documentacao(DocumentarParametroNomeDeSalvarModeloResumo);
        commands.ParametroSaida("OrientacaoGeral").Documentacao(DocumentarParametroOrientacaoGeralDeSalvarModeloResumo);
        commands.ParametroSaida("Campos").Documentacao(DocumentarParametroCamposDeSalvarModeloResumo);
        commands.ParametroSaida("Campos.Chave").Documentacao(DocumentarParametroCamposChaveDeSalvarModeloResumo);
        commands.ParametroSaida("Campos.Instrucao").Documentacao(DocumentarParametroCamposInstrucaoDeSalvarModeloResumo);
        commands.ParametroSaida("Sistema").Documentacao(DocumentarParametroSistemaDeSalvarModeloResumo);
        commands.ParametroSaida("Padrao").Documentacao(DocumentarParametroPadraoDeSalvarModeloResumo);
        commands.ParametroSaida("Ativo").Documentacao(DocumentarParametroAtivoDeSalvarModeloResumo);
    }

    private static void DocumentarParametroModelosIdDeConsultarModelosResumo(Documentacao d) => d.Descricao("Identidade inteira positiva do template cadastrado no banco.");
    private static void DocumentarParametroModelosNomeDeConsultarModelosResumo(Documentacao d) => d.Descricao("Nome do template devolvido para seleção; não substitui seu ID.");
    private static void DocumentarParametroModelosOrientacaoGeralDeConsultarModelosResumo(Documentacao d) => d.Descricao("Orientações comuns aos campos do resumo, preservadas no pedido quando o usuário confirma a escolha.");
    private static void DocumentarParametroModelosCamposDeConsultarModelosResumo(Documentacao d) => d.Descricao("Destinos e instruções do template. Campos incompatíveis com o modelo da consulta são filtrados na preparação.");
    private static void DocumentarParametroModelosCamposChaveDeConsultarModelosResumo(Documentacao d) => d.Descricao("Chave técnica exata do campo de destino, distinta do título legível.");
    private static void DocumentarParametroModelosCamposInstrucaoDeConsultarModelosResumo(Documentacao d) => d.Descricao("Instrução do campo aplicada à transcrição; a sugestão exige revisão profissional.");
    private static void DocumentarParametroModelosSistemaDeConsultarModelosResumo(Documentacao d) => d.Descricao("Identifica padrão do tenant standard, protegido de edição comum; copie com Id=0 para personalizar.");
    private static void DocumentarParametroModelosPadraoDeConsultarModelosResumo(Documentacao d) => d.Descricao("Indica o template padrão resolvido no catálogo.");
    private static void DocumentarParametroModelosAtivoDeConsultarModelosResumo(Documentacao d) => d.Descricao("Indica disponibilidade para um novo pedido de resumo. Não altera pedidos já congelados.");
    private static void DocumentarParametroIdDeSalvarModeloResumo(Documentacao d) => d.Descricao("Identidade inteira positiva do template cadastrado no banco.");
    private static void DocumentarParametroNomeDeSalvarModeloResumo(Documentacao d) => d.Descricao("Nome do template devolvido para seleção; não substitui seu ID.");
    private static void DocumentarParametroOrientacaoGeralDeSalvarModeloResumo(Documentacao d) => d.Descricao("Orientações comuns aos campos do resumo, preservadas no pedido quando o usuário confirma a escolha.");
    private static void DocumentarParametroCamposDeSalvarModeloResumo(Documentacao d) => d.Descricao("Destinos e instruções do template. Campos incompatíveis com o modelo da consulta são filtrados na preparação.");
    private static void DocumentarParametroCamposChaveDeSalvarModeloResumo(Documentacao d) => d.Descricao("Chave técnica exata do campo de destino, distinta do título legível.");
    private static void DocumentarParametroCamposInstrucaoDeSalvarModeloResumo(Documentacao d) => d.Descricao("Instrução do campo aplicada à transcrição; a sugestão exige revisão profissional.");
    private static void DocumentarParametroSistemaDeSalvarModeloResumo(Documentacao d) => d.Descricao("Identifica padrão do tenant standard, protegido de edição comum; copie com Id=0 para personalizar.");
    private static void DocumentarParametroPadraoDeSalvarModeloResumo(Documentacao d) => d.Descricao("Indica o template padrão resolvido no catálogo.");
    private static void DocumentarParametroAtivoDeSalvarModeloResumo(Documentacao d) => d.Descricao("Indica disponibilidade para um novo pedido de resumo. Não altera pedidos já congelados.");
}
