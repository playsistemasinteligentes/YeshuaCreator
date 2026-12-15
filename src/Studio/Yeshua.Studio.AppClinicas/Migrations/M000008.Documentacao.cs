using Dominio;

namespace AppClinicas;

// Declarações documentais constantes, avaliadas somente na exportação offline.
public sealed partial class M000008
{
    private static void DocumentarCampoGeneroDaEntidadePaciente(Documentacao d) => d.Descricao("Código de gênero dentre as opções declaradas. Preserve os códigos e descrições reais do contrato.");
    private static void DocumentarCampoDataNascimentoDaEntidadePaciente(Documentacao d) => d.Descricao("Data de nascimento informada pelo paciente ou responsável; não é a data do atendimento.");
    private static void DocumentarCampoNomeResponsavelDaEntidadePaciente(Documentacao d) => d.Descricao("Nome do responsável pelo paciente quando aplicável; não substitui o nome do próprio paciente.");
    private static void DocumentarCampoTelefoneResponsavelDaEntidadePaciente(Documentacao d) => d.Descricao("Telefone de contato do responsável indicado no cadastro.");
    private static void DocumentarCampoObservacaoDaEntidadePaciente(Documentacao d) => d.Descricao("Observações cadastrais do paciente. O registro clínico do atendimento pertence aos campos da sessão, não a este campo.");
}
