using Dominio;

namespace AppClinicas;

// Declarações documentais constantes, avaliadas somente na exportação offline.
public partial class M000003
{
    private static void DocumentarEntidadePlanoConta(Documentacao d) => d.Descricao("Conta de classificação dos movimentos financeiros.").FuncionamentoERegras("Escolha um tipo entre os valores declarados e informe código e nome. Código é textual, por exemplo 1.1.1; o modelo atual não possui ContaPaiId e não cria hierarquia automaticamente.").TermosRelacionados("plano de contas","receita","despesa","ativo","passivo");
    private static void DocumentarCampoIdDaEntidadePlanoConta(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarCampoCodigoDaEntidadePlanoConta(Documentacao d) => d.Descricao("Código textual da conta financeira, preservando pontuação e zeros. O modelo não declara hierarquia por esse código.");
    private static void DocumentarCampoNomeDaEntidadePlanoConta(Documentacao d) => d.Descricao("Nome legível para seleção e identificação; não substitui o identificador numérico nas referências.");
    private static void DocumentarCampoTipoDaEntidadePlanoConta(Documentacao d) => d.Descricao("Classificação da conta: 1 ativo, 2 passivo, 3 receita ou 4 despesa.");
    private static void DocumentarEntidadeMovimentoFinanceiro(Documentacao d) => d.Descricao("Lançamento do financeiro com conta, origem, valor, vencimento e situação.").FuncionamentoERegras("Use ContaDebitoId obtido no plano de contas. Status distingue pendente, liquidado e estornado. O contrato atual não declara conta de crédito nem hierarquia de contas; não envie esses campos nem presuma partidas dobradas automáticas.").TermosRelacionados("financeiro","lançamento","vencimento","fluxo de caixa");
    private static void DocumentarCampoIdDaEntidadeMovimentoFinanceiro(Documentacao d) => d.Descricao("Identidade do registro gerada no cadastro. Reutilize o ID retornado pela API em alterações e referências; não invente valores.");
    private static void DocumentarCampoIdOrigemDaEntidadeMovimentoFinanceiro(Documentacao d) => d.Descricao("Identificador textual da origem do movimento financeiro, para rastreamento; não é a identidade da linha.");
    private static void DocumentarCampoContaDebitoIdDaEntidadeMovimentoFinanceiro(Documentacao d) => d.Descricao("Identificador de PlanoConta associado ao cadastro. Obtenha o ID em uma consulta do cadastro relacionado; não use nomes no lugar do identificador.").RelacionarCampo("PlanoConta","Id");
    private static void DocumentarCampoValorDaEntidadeMovimentoFinanceiro(Documentacao d) => d.Descricao("Valor monetário informado para o serviço ou movimento, com duas casas decimais. Não presumir liquidação por existir valor cadastrado.");
    private static void DocumentarCampoDataMovimentoDaEntidadeMovimentoFinanceiro(Documentacao d) => d.Descricao("Data em que o movimento financeiro foi registrado.");
    private static void DocumentarCampoDataVencimentoDaEntidadeMovimentoFinanceiro(Documentacao d) => d.Descricao("Vencimento do movimento quando informado; é distinto da data do movimento.");
    private static void DocumentarCampoStatusDaEntidadeMovimentoFinanceiro(Documentacao d) => d.Descricao("Situação financeira: 1 pendente, 2 liquidado, 3 estornado. Não confundir com status do atendimento.");
}
