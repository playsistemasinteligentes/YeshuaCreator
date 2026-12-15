using Dominio;
namespace AppClinicas;
public sealed partial class M000012
{
    private static void DocumentarEntidadeTemplateResumo(Documentacao d) => d.Descricao("Template de resumo do banco com orientações e campos de destino.").FuncionamentoERegras("Consulte ConsultarModelosResumo. Padrões pertencem ao tenant standard e só mudam por migration. Para personalizar salve uma cópia com Id=0; para novo template use SalvarModeloResumo. O serviço guarda TemplateResumoId por chave estrangeira, e a escolha no upload é congelada na saga; a consulta não mantém vínculo de template.").TermosRelacionados("template", "resumo", "personalizar", "copiar padrão").RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarModelosResumo");
    private static void DocumentarCampoIdDaEntidadeTemplateResumo(Documentacao d) => d.Descricao("Identificador do registro. TemplateResumo usa identidade inteira positiva; ModeloResumo é o identificador histórico textual anterior à conversão.");
    private static void DocumentarCampoNomeDaEntidadeTemplateResumo(Documentacao d) => d.Descricao("Nome do template para seleção; obrigatório, até 150 caracteres.");
    private static void DocumentarCampoConfiguracaoJsonDaEntidadeTemplateResumo(Documentacao d) => d.Descricao("JSON com orientacaoGeral e campos com chave e instrucao; dados sensíveis não são instruções. Use SalvarModeloResumo para validar a configuração.");
    private static void DocumentarCampoAtivoDaEntidadeTemplateResumo(Documentacao d) => d.Descricao("Permite ou impede novos pedidos de resumo com o template, sem alterar pedidos já congelados.");
    private static void DocumentarCampoLegacyIdDaEntidadeTemplateResumo(Documentacao d) => d.Descricao("Identificador histórico utilizado pela conversão; infraestrutura sem edição pelo usuário.");
    private static void DocumentarCampoTemplateResumoIdDaEntidadeServico(Documentacao d) => d.Descricao("Identificador de TemplateResumo usado como padrão do serviço. Escolha um template visível da clínica ou do tenant standard; não altera pedidos de resumo já preparados.");
    private static void DocumentarCampoModeloResumoIdDaEntidadeServico(Documentacao d) => d.Descricao("Referência histórica preservada; não é a escolha de template de uma nova consulta.");

    private static void DocumentarCampoModeloResumoIdDaEntidadeSesoes(Documentacao d) => d.Descricao("Referência histórica preservada na sessão, sem edição ou escolha para novas gerações de resumo.");
}
