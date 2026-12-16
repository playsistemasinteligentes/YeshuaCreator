using Dominio;

namespace Yeshua.Studio.Memorias.Migrations;

public sealed partial class M000004
{
    private static void DocumentarMetodoConsultarConfiguracaoYouTube(Documentacao d) => d
        .Descricao("Consulta a configuração global da integração YouTube para seu responsável autorizado.")
        .Objetivo("Permitir ao responsável conferir a configuração global sem revelar o segredo.")
        .MotivacaoEContexto("É diagnóstico administrativo da integração; usuários comuns devem começar pela listagem de conexões.")
        .FuncionamentoERegras("A configuração é restrita ao par tenant/usuário responsável definido na infraestrutura, além dos acessos da API. Não basta ser administrador do tenant. PodeConfigurar=false não prova que o usuário comum esteja deslogado nem que a integração esteja indisponível; use ListarConexoesYouTube no fluxo normal. A resposta mostra ClientId, RedirectUri e se há segredo salvo, sem devolver ClientSecret.")
        .TermosRelacionados("configurar integração", "OAuth Google", "responsável YouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.SalvarConfiguracaoYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ListarConexoesYouTube");
    private static void VincularParametrosDeConsultarConfiguracaoYouTube(UseCaseGroup commands)
    {
        commands.ParametroSaida("PodeConfigurar").Documentacao(DocumentarParametroPodeConfigurarDeYouTubeConfigurationOutput);
        commands.ParametroSaida("Configurado").Documentacao(DocumentarParametroConfiguradoDeYouTubeConfigurationOutput);
        commands.ParametroSaida("ClientId").Documentacao(DocumentarParametroClientIdDeYouTubeConfigurationOutput);
        commands.ParametroSaida("RedirectUri").Documentacao(DocumentarParametroRedirectUriDeYouTubeConfigurationOutput);
        commands.ParametroSaida("SegredoSalvo").Documentacao(DocumentarParametroSegredoSalvoDeYouTubeConfigurationOutput);
        commands.ParametroSaida("AtualizadoEmUtc").Documentacao(DocumentarParametroAtualizadoEmUtcDeYouTubeConfigurationOutput);
    }
    private static void DocumentarMetodoSalvarConfiguracaoYouTube(Documentacao d) => d
        .Descricao("Salva as credenciais públicas de cliente e o segredo da integração global YouTube pelo responsável.")
        .Objetivo("Registrar a configuração da aplicação Google preservando as conexões já vinculadas ao cliente OAuth.")
        .MotivacaoEContexto("Use no provisionamento ou manutenção pelo responsável definido, não para autorizar o canal de cada cliente.")
        .FuncionamentoERegras("É configuração administrativa da integração, não login de um cliente. O responsável autorizado informa o ClientId OAuth Web e configura o segredo pela interface apropriada; não peça nem reproduza ClientSecret no chat. O ClientId deve ter 25 a 256 caracteres, terminar em .apps.googleusercontent.com e usar letras ASCII, números, hífen ou ponto. Um ClientId já vinculado não pode ser trocado por esta operação. Segredo vazio conserva o existente; o segredo efetivo exige 8 a 512 caracteres ASCII visíveis. A infraestrutura e RedirectUri devem estar preparados. Depois cada tenant ainda autoriza seu próprio canal pelo fluxo Google.")
        .TermosRelacionados("configuração Google", "Client ID YouTube", "Client Secret YouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ConsultarConfiguracaoYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.IniciarConexaoYouTube");
    private static void VincularParametrosDeSalvarConfiguracaoYouTube(UseCaseGroup commands)
    {
        commands.ParametroEntrada("ClientId").Documentacao(DocumentarParametroClientIdDeYouTubeConfigurationSaveInput);
        commands.ParametroEntrada("ClientSecret").Documentacao(DocumentarParametroClientSecretDeYouTubeConfigurationSaveInput);
        commands.ParametroSaida("PodeConfigurar").Documentacao(DocumentarParametroPodeConfigurarDeYouTubeConfigurationOutput);
        commands.ParametroSaida("Configurado").Documentacao(DocumentarParametroConfiguradoDeYouTubeConfigurationOutput);
        commands.ParametroSaida("ClientId").Documentacao(DocumentarParametroClientIdDeYouTubeConfigurationOutput);
        commands.ParametroSaida("RedirectUri").Documentacao(DocumentarParametroRedirectUriDeYouTubeConfigurationOutput);
        commands.ParametroSaida("SegredoSalvo").Documentacao(DocumentarParametroSegredoSalvoDeYouTubeConfigurationOutput);
        commands.ParametroSaida("AtualizadoEmUtc").Documentacao(DocumentarParametroAtualizadoEmUtcDeYouTubeConfigurationOutput);
    }
    private static void DocumentarParametroAtualizadoEmUtcDeYouTubeConfigurationOutput(Documentacao d) => d
        .Descricao("Instante da última configuração salva, quando existente.")
        .FuncionamentoERegras("Texto UTC no formato ISO 8601 retornado pelo servidor, ou vazio quando não há gravação correspondente.");
    private static void DocumentarParametroClientIdDeYouTubeConfigurationOutput(Documentacao d) => d
        .Descricao("Client ID da integração em uso.")
        .FuncionamentoERegras("Identificador público da aplicação OAuth, não ConexaoId, canal ou token do usuário.");
    private static void DocumentarParametroClientIdDeYouTubeConfigurationSaveInput(Documentacao d) => d
        .Descricao("Client ID OAuth Web da integração Google.")
        .FuncionamentoERegras("Exige 25 a 256 caracteres, sufixo .apps.googleusercontent.com e letras ASCII, números, hífen ou ponto. Um ID já vinculado não é trocado por este comando. Apenas o responsável definido pela infraestrutura configura a integração.");
    private static void DocumentarParametroClientSecretDeYouTubeConfigurationSaveInput(Documentacao d) => d
        .Descricao("Segredo do cliente OAuth Web da integração.")
        .FuncionamentoERegras("Configuração pela interface do responsável; não peça nem imprima no chat. Vazio conserva o segredo existente. O segredo efetivo deve ter de 8 a 512 caracteres ASCII visíveis; a resposta nunca o devolve.")
        .Formato("password");
    private static void DocumentarParametroConfiguradoDeYouTubeConfigurationOutput(Documentacao d) => d
        .Descricao("Indica configuração reconhecida pela consulta administrativa.")
        .FuncionamentoERegras("A resposta de um ator sem direito é deliberadamente restrita; use a listagem de conexões no fluxo comum de publicação.");
    private static void DocumentarParametroPodeConfigurarDeYouTubeConfigurationOutput(Documentacao d) => d
        .Descricao("Indica se este ator é o responsável autorizado pela configuração global.")
        .FuncionamentoERegras("É verificado pelo par tenant/usuário definido na infraestrutura. false não indica falha do login da Central.");
    private static void DocumentarParametroRedirectUriDeYouTubeConfigurationOutput(Documentacao d) => d
        .Descricao("Endereço de callback configurado no servidor.")
        .FuncionamentoERegras("O responsável usa exatamente esse endereço no cliente Google. Não o invente a partir do domínio nem do issuer da Central.");
    private static void DocumentarParametroSegredoSalvoDeYouTubeConfigurationOutput(Documentacao d) => d
        .Descricao("Indica se existe segredo configurado.")
        .FuncionamentoERegras("Não contém o segredo e não autoriza tentar recuperá-lo pela API.");
}
