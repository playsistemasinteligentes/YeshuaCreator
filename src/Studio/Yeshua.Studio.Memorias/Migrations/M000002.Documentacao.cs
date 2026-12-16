using Dominio;

namespace Yeshua.Studio.Memorias.Migrations;

public partial class M000002
{
    private static void DocumentarMetodoIniciarConexaoYouTube(Documentacao d) => d
        .Descricao("Inicia a autorização Google para conectar um canal YouTube do tenant.")
        .Objetivo("Obter o consentimento humano para um canal próprio ou reconectar o mesmo canal de pedidos existentes.")
        .MotivacaoEContexto("Use quando o destino desejado não está autorizado. Não é recuperação de senha ou login da Central.")
        .FuncionamentoERegras("Use ConexaoId vazio para uma nova conexão ou um ID existente para reconectar o mesmo canal. Entregue AuthorizationUrl pela interface oficial, para o usuário escolher a conta e consentir no Google. O retorno inicial ainda não significa Conectado=true. O callback deve ocorrer em até dez minutos, no mesmo usuário iniciador, e será consumido uma única vez. Não peça senha, código Google, verifier ou tokens no chat. Depois consulte a conexão para continuar a tarefa.")
        .TermosRelacionados("conectar YouTube", "autorizar canal", "reconectar canal", "vincular conta Google")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ListarConexoesYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ConcluirConexaoYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ConsultarConexaoYouTube");
    private static void VincularParametrosDeIniciarConexaoYouTube(UseCaseGroup commands)
    {
        commands.ParametroEntrada("ConexaoId").Documentacao(DocumentarParametroConexaoIdDoMetodoIniciarConexaoYouTube);
        commands.ParametroSaida("Configurado").Documentacao(DocumentarParametroConfiguradoDeYouTubeConnectionOutput);
        commands.ParametroSaida("Conectado").Documentacao(DocumentarParametroConectadoDeYouTubeConnectionOutput);
        commands.ParametroSaida("CanalId").Documentacao(DocumentarParametroCanalIdDeYouTubeConnectionOutput);
        commands.ParametroSaida("CanalTitulo").Documentacao(DocumentarParametroCanalTituloDeYouTubeConnectionOutput);
        commands.ParametroSaida("AuthorizationUrl").Documentacao(DocumentarParametroAuthorizationUrlDeYouTubeConnectionOutput);
        commands.ParametroSaida("Mensagem").Documentacao(DocumentarParametroMensagemDeYouTubeConnectionOutput);
        commands.ParametroSaida("ConexaoId").Documentacao(DocumentarParametroConexaoIdDeYouTubeConnectionOutput);
    }
    private static void DocumentarMetodoConcluirConexaoYouTube(Documentacao d) => d
        .Descricao("Conclui o callback oficial da autorização de canal YouTube.")
        .Objetivo("Vincular o canal autorizado à solicitação de consentimento conferida pelo servidor.")
        .MotivacaoEContexto("É acionada pelo retorno oficial Google depois do consentimento; não é uma etapa que exija colar códigos na conversa.")
        .FuncionamentoERegras("Uso do fluxo de retorno oficial com AuthorizationCode e TokenState recebidos do Google. O serviço verifica usuário iniciador, expiração de dez minutos, state, cliente e endereço de retorno, consome o state e valida os escopos e o canal. O mesmo canal conserva seu identificador de conexão. Não reutilize um callback nem peça esses dados na conversa; em expiração inicie uma nova autorização. Esta conexão não substitui o login da Central.")
        .TermosRelacionados("callback YouTube", "retorno Google", "concluir autorização")
        .RelacionarOperacao("Memorias.Memorias.YouTube.IniciarConexaoYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ConsultarConexaoYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.RetomarPublicacaoYouTube");
    private static void VincularParametrosDeConcluirConexaoYouTube(UseCaseGroup commands)
    {
        commands.ParametroEntrada("AuthorizationCode").Documentacao(DocumentarParametroAuthorizationCodeDeYouTubeCallbackInput);
        commands.ParametroEntrada("TokenState").Documentacao(DocumentarParametroTokenStateDeYouTubeCallbackInput);
        commands.ParametroSaida("Configurado").Documentacao(DocumentarParametroConfiguradoDeYouTubeConnectionOutput);
        commands.ParametroSaida("Conectado").Documentacao(DocumentarParametroConectadoDeYouTubeConnectionOutput);
        commands.ParametroSaida("CanalId").Documentacao(DocumentarParametroCanalIdDeYouTubeConnectionOutput);
        commands.ParametroSaida("CanalTitulo").Documentacao(DocumentarParametroCanalTituloDeYouTubeConnectionOutput);
        commands.ParametroSaida("AuthorizationUrl").Documentacao(DocumentarParametroAuthorizationUrlDeYouTubeConnectionOutput);
        commands.ParametroSaida("Mensagem").Documentacao(DocumentarParametroMensagemDeYouTubeConnectionOutput);
        commands.ParametroSaida("ConexaoId").Documentacao(DocumentarParametroConexaoIdDeYouTubeConnectionOutput);
    }
    private static void DocumentarMetodoConsultarConexaoYouTube(Documentacao d) => d
        .Descricao("Consulta a situação de uma conexão YouTube identificada.")
        .Objetivo("Confirmar a situação de autorização de um canal identificado.")
        .MotivacaoEContexto("Use depois do callback, antes de retomar um pedido ou para distinguir falta de conexão de falta de configuração global.")
        .FuncionamentoERegras("Obtenha ConexaoId em ListarConexoesYouTube ou no início de conexão. Diferencie Configurado (integração disponível) de Conectado (canal autorizado). Não confunda essa consulta com o login da Central ou com o andamento de PublicacaoAlbum. Para um canal desconectado, reconecte o mesmo identificador antes de retomar pedidos vinculados a ele.")
        .TermosRelacionados("status do canal", "ver conexão", "canal desconectado")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ListarConexoesYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.IniciarConexaoYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.RetomarPublicacaoYouTube");
    private static void VincularParametrosDeConsultarConexaoYouTube(UseCaseGroup commands)
    {
        commands.ParametroEntrada("ConexaoId").Documentacao(DocumentarParametroConexaoIdDoMetodoConsultarConexaoYouTube);
        commands.ParametroSaida("Configurado").Documentacao(DocumentarParametroConfiguradoDeYouTubeConnectionOutput);
        commands.ParametroSaida("Conectado").Documentacao(DocumentarParametroConectadoDeYouTubeConnectionOutput);
        commands.ParametroSaida("CanalId").Documentacao(DocumentarParametroCanalIdDeYouTubeConnectionOutput);
        commands.ParametroSaida("CanalTitulo").Documentacao(DocumentarParametroCanalTituloDeYouTubeConnectionOutput);
        commands.ParametroSaida("AuthorizationUrl").Documentacao(DocumentarParametroAuthorizationUrlDeYouTubeConnectionOutput);
        commands.ParametroSaida("Mensagem").Documentacao(DocumentarParametroMensagemDeYouTubeConnectionOutput);
        commands.ParametroSaida("ConexaoId").Documentacao(DocumentarParametroConexaoIdDeYouTubeConnectionOutput);
    }
    private static void DocumentarMetodoListarConexoesYouTube(Documentacao d) => d
        .Descricao("Lista os canais próprios do tenant e informa a disponibilidade de publicação automática.")
        .Objetivo("Permitir a escolha do destino associando nome do canal e identificador real da conexão.")
        .MotivacaoEContexto("Comece aqui para publicar em canal próprio, escolher entre vários canais ou conferir a alternativa automática anunciada.")
        .FuncionamentoERegras("Primeira consulta para escolher o destino de um vídeo. As conexões pertencem ao tenant, e a conclusão de uma autorização exige o usuário que a iniciou. Com várias conexões, peça a escolha pelo título e preserve o ConexaoId; não use o CanalId como se fosse ConexaoId. O campo de entrada ConexaoId é herdado e não filtra esta listagem. PublicacaoAutomaticaDisponivel só é anunciado quando a integração está configurada e não há conexões próprias. Disponibilidade não é uma reserva nem promessa de envio.")
        .TermosRelacionados("meus canais", "listar canais", "destino automático", "canal da plataforma", "escolher YouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.IniciarConexaoYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ConsultarConexaoYouTube")
        .RelacionarOperacao("Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum");
    private static void VincularParametrosDeListarConexoesYouTube(UseCaseGroup commands)
    {
        commands.ParametroEntrada("ConexaoId").Documentacao(DocumentarParametroConexaoIdDoMetodoListarConexoesYouTube);
        commands.ParametroSaida("Configurado").Documentacao(DocumentarParametroConfiguradoDeYouTubeConnectionsOutput);
        commands.ParametroSaida("PublicacaoAutomaticaDisponivel").Documentacao(DocumentarParametroPublicacaoAutomaticaDisponivelDeYouTubeConnectionsOutput);
        commands.ParametroSaida("Conexoes").Documentacao(DocumentarParametroConexoesDeYouTubeConnectionsOutput);
        commands.ParametroSaida("Conexoes.ConexaoId").Documentacao(DocumentarParametroConexoesConexaoIdDeYouTubeConnectionsOutput);
        commands.ParametroSaida("Conexoes.CanalId").Documentacao(DocumentarParametroConexoesCanalIdDeYouTubeConnectionsOutput);
        commands.ParametroSaida("Conexoes.CanalTitulo").Documentacao(DocumentarParametroConexoesCanalTituloDeYouTubeConnectionsOutput);
        commands.ParametroSaida("Conexoes.Conectado").Documentacao(DocumentarParametroConexoesConectadoDeYouTubeConnectionsOutput);
    }
    private static void DocumentarMetodoDesconectarYouTube(Documentacao d) => d
        .Descricao("Revoga a conexão YouTube selecionada no tenant.")
        .Objetivo("Encerrar o uso futuro da autorização selecionada revogando sua renovação.")
        .MotivacaoEContexto("Use quando o usuário solicitar desvincular o canal; não é um tratamento automático para qualquer erro de publicação.")
        .FuncionamentoERegras("Informe o ConexaoId existente e use somente quando o usuário pedir a desconexão. O serviço revoga a renovação no Google, apaga os tokens locais da conexão e cancela autorizações pendentes. Não exclui vídeos que já estejam no YouTube. Publicações vinculadas podem exigir reconectar o mesmo canal; desconectar não transfere pedidos para outro canal.")
        .TermosRelacionados("desvincular canal", "sair do YouTube", "revogar conexão")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ListarConexoesYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.IniciarConexaoYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.RetomarPublicacaoYouTube");
    private static void VincularParametrosDeDesconectarYouTube(UseCaseGroup commands)
    {
        commands.ParametroEntrada("ConexaoId").Documentacao(DocumentarParametroConexaoIdDoMetodoDesconectarYouTube);
        commands.ParametroSaida("Configurado").Documentacao(DocumentarParametroConfiguradoDeYouTubeConnectionOutput);
        commands.ParametroSaida("Conectado").Documentacao(DocumentarParametroConectadoDeYouTubeConnectionOutput);
        commands.ParametroSaida("CanalId").Documentacao(DocumentarParametroCanalIdDeYouTubeConnectionOutput);
        commands.ParametroSaida("CanalTitulo").Documentacao(DocumentarParametroCanalTituloDeYouTubeConnectionOutput);
        commands.ParametroSaida("AuthorizationUrl").Documentacao(DocumentarParametroAuthorizationUrlDeYouTubeConnectionOutput);
        commands.ParametroSaida("Mensagem").Documentacao(DocumentarParametroMensagemDeYouTubeConnectionOutput);
        commands.ParametroSaida("ConexaoId").Documentacao(DocumentarParametroConexaoIdDeYouTubeConnectionOutput);
    }
    private static void DocumentarMetodoRetomarPublicacaoYouTube(Documentacao d) => d
        .Descricao("Agenda no Worker a retomada de um pedido que aguarda conexão YouTube.")
        .Objetivo("Recuperar o envio de um pedido já criado, preservando o destino e a identidade da publicação.")
        .MotivacaoEContexto("Use após resolver a configuração ou reconectar o mesmo canal de um pedido que aguarda essa condição.")
        .FuncionamentoERegras("Use o PublicacaoAlbumId já existente. O pedido deve pertencer ao tenant e usuário atuais e estar aguardando conexão; a API confere o estado. Reconecte o mesmo canal fixado no pedido. ConexaoYouTubeId é opcional, mas, quando informado, deve ser exatamente o já registrado. Não troca canal, não cria outro pedido e não repete automaticamente a renderização. Agendada=true é aceite para o Worker; acompanhe PublicacaoAlbum até a conclusão.")
        .TermosRelacionados("retomar vídeo", "continuar publicação", "reenviar ao YouTube", "aguardando conexão")
        .RelacionarEntidade("PublicacaoAlbum")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ListarConexoesYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.IniciarConexaoYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ConsultarConexaoYouTube")
        .RelacionarOperacao("Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum");
    private static void VincularParametrosDeRetomarPublicacaoYouTube(UseCaseGroup commands)
    {
        commands.ParametroEntrada("PublicacaoAlbumId").Documentacao(DocumentarParametroPublicacaoAlbumIdDeRetomarPublicacaoYouTube);
        commands.ParametroEntrada("ConexaoYouTubeId").Documentacao(DocumentarParametroConexaoYouTubeIdDeRetomarPublicacaoYouTube);
        commands.ParametroSaida("Agendada").Documentacao(DocumentarParametroAgendadaDeRetomarPublicacaoYouTube);
    }
    private static void DocumentarParametroAgendadaDeRetomarPublicacaoYouTube(Documentacao d) => d
        .Descricao("Indica aceite da retomada para o Worker.")
        .FuncionamentoERegras("true significa agendamento, não conclusão do upload. Acompanhe o mesmo PublicacaoAlbum.")
        .Opcao(true, "Retomada agendada")
        .RelacionarEntidade("PublicacaoAlbum");
    private static void DocumentarParametroAuthorizationCodeDeYouTubeCallbackInput(Documentacao d) => d
        .Descricao("Código recebido no callback oficial Google.")
        .FuncionamentoERegras("É consumido na troca de autorização, não é senha ou token de API. Deve vir do retorno oficial; não solicite nem exponha na conversa.");
    private static void DocumentarParametroAuthorizationUrlDeYouTubeConnectionOutput(Documentacao d) => d
        .Descricao("Endereço de autorização Google devolvido pelo servidor.")
        .FuncionamentoERegras("Apresente pela interface oficial para consentimento humano. É transitório; não construa outra URL nem extraia credenciais da conversa.");
    private static void DocumentarParametroCanalIdDeYouTubeConnectionOutput(Documentacao d) => d
        .Descricao("Identificador do canal no YouTube.")
        .FuncionamentoERegras("Não substitui ConexaoId em comandos que pedem a conexão do aplicativo.");
    private static void DocumentarParametroCanalTituloDeYouTubeConnectionOutput(Documentacao d) => d
        .Descricao("Nome do canal para apresentar na escolha do usuário.")
        .FuncionamentoERegras("O título ajuda a escolher, mas a execução deve usar o ConexaoId correspondente, não o texto do nome.");
    private static void DocumentarParametroConectadoDeYouTubeConnectionOutput(Documentacao d) => d
        .Descricao("Indica que a conexão possui autorização de canal válida no cadastro.")
        .FuncionamentoERegras("Não significa que um vídeo foi enviado. Se falso, siga o fluxo oficial de reconexão do mesmo canal.");
    private static void DocumentarParametroConexaoIdDeYouTubeConnectionOutput(Documentacao d) => d
        .Descricao("Identificador estável da conexão no aplicativo.")
        .FuncionamentoERegras("Copie literalmente nos próximos comandos. Reconectar o mesmo canal preserva sua referência nos pedidos.");
    private static void DocumentarParametroConexaoIdDoMetodoConsultarConexaoYouTube(Documentacao d) => d
        .Descricao("Identificador da conexão YouTube no aplicativo.")
        .FuncionamentoERegras("Informe o ID retornado pela listagem ou autorização. Não confunda com o ID do canal Google.")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ListarConexoesYouTube");
    private static void DocumentarParametroConexaoIdDoMetodoDesconectarYouTube(Documentacao d) => d
        .Descricao("Identificador da conexão YouTube no aplicativo.")
        .FuncionamentoERegras("Informe o ID exato da conexão cuja revogação foi solicitada; descubra-o antes na listagem.")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ListarConexoesYouTube");
    private static void DocumentarParametroConexaoIdDoMetodoIniciarConexaoYouTube(Documentacao d) => d
        .Descricao("Identificador da conexão YouTube no aplicativo.")
        .FuncionamentoERegras("Vazio cria uma nova conexão; para reconectar preserve o ID existente retornado pela listagem. Não use CanalId nem um ID de outro tenant.")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ListarConexoesYouTube");
    private static void DocumentarParametroConexaoIdDoMetodoListarConexoesYouTube(Documentacao d) => d
        .Descricao("Identificador da conexão YouTube no aplicativo.")
        .FuncionamentoERegras("Campo herdado do contrato, ignorado na listagem. Pode ser deixado vazio; a resposta lista as conexões do tenant.")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ListarConexoesYouTube");
    private static void DocumentarParametroConexaoYouTubeIdDeRetomarPublicacaoYouTube(Documentacao d) => d
        .Descricao("Conexão opcional para confirmar o destino registrado.")
        .FuncionamentoERegras("Se informar, deve ser exatamente a conexão já fixada no pedido; não troca o canal nem o tenant de credencial.")
        .RelacionarCampo("PublicacaoAlbum", "ConexaoYouTubeId");
    private static void DocumentarParametroConexoesCanalIdDeYouTubeConnectionsOutput(Documentacao d) => d
        .Descricao("ID do canal YouTube desta conexão.")
        .FuncionamentoERegras("Serve para identificar o canal externo; não envie no lugar do ConexaoId.");
    private static void DocumentarParametroConexoesCanalTituloDeYouTubeConnectionsOutput(Documentacao d) => d
        .Descricao("Título do canal para escolha do usuário.")
        .FuncionamentoERegras("Em nomes parecidos, confira o ID e escolha a conexão correspondente.");
    private static void DocumentarParametroConexoesConectadoDeYouTubeConnectionsOutput(Documentacao d) => d
        .Descricao("Situação da autorização desta conexão.")
        .FuncionamentoERegras("Um item desconectado exige reconectar esse canal para publicar ou retomar pedidos vinculados a ele.");
    private static void DocumentarParametroConexoesConexaoIdDeYouTubeConnectionsOutput(Documentacao d) => d
        .Descricao("Identificador da conexão deste item.")
        .FuncionamentoERegras("Envie este valor ao selecionar o canal, preservando sua associação com CanalId e CanalTitulo.");
    private static void DocumentarParametroConexoesDeYouTubeConnectionsOutput(Documentacao d) => d
        .Descricao("Conexões próprias do tenant disponíveis para escolha.")
        .FuncionamentoERegras("Lista vazia não autoriza inventar conexão; confira PublicacaoAutomaticaDisponivel ou inicie uma autorização.")
        .RelacionarOperacao("Memorias.Memorias.YouTube.IniciarConexaoYouTube");
    private static void DocumentarParametroConfiguradoDeYouTubeConnectionOutput(Documentacao d) => d
        .Descricao("Indica que a integração Google está configurada.")
        .FuncionamentoERegras("Não significa que um canal esteja autorizado; confira Conectado ou Conexoes.");
    private static void DocumentarParametroConfiguradoDeYouTubeConnectionsOutput(Documentacao d) => d
        .Descricao("Indica configuração global disponível para listar e autorizar canais.")
        .FuncionamentoERegras("Não é a autenticação da Central nem a conexão de um canal específico.");
    private static void DocumentarParametroMensagemDeYouTubeConnectionOutput(Documentacao d) => d
        .Descricao("Orientação da operação de conexão.")
        .FuncionamentoERegras("Leia junto dos indicadores, distinguindo integração não configurada, autorização iniciada e canal conectado.");
    private static void DocumentarParametroPublicacaoAlbumIdDeRetomarPublicacaoYouTube(Documentacao d) => d
        .Descricao("Pedido existente que aguarda conexão YouTube.")
        .FuncionamentoERegras("Use o ID do pedido já salvo; a API verifica o proprietário e o estado que admite retomada.")
        .RelacionarCampo("PublicacaoAlbum", "Id")
        .RelacionarCampo("PublicacaoAlbum", "Status");
    private static void DocumentarParametroPublicacaoAutomaticaDisponivelDeYouTubeConnectionsOutput(Documentacao d) => d
        .Descricao("Indica alternativa automática da plataforma no fluxo atual.")
        .FuncionamentoERegras("Não é reserva. É anunciado somente quando não há conexões próprias e há disponibilidade na consulta interna. Para usá-lo, o álbum deve escolher Não listado ou Público.")
        .RelacionarOperacao("Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum");
    private static void DocumentarParametroTokenStateDeYouTubeCallbackInput(Documentacao d) => d
        .Descricao("State que vincula o callback à autorização iniciada.")
        .FuncionamentoERegras("Valor opaco de 64 caracteres, válido por até dez minutos e consumido uma vez. Use somente o retorno oficial, no mesmo usuário iniciador; não fabrique nem reutilize o state.");
}
