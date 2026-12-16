using Dominio;

namespace Yeshua.Studio.Memorias.Migrations;

public partial class M000001
{
    private static void DocumentarMetodoSolicitarPublicacaoAlbum(Documentacao d) => d
        .Descricao("Solicita a criação e publicação no YouTube de um vídeo do álbum.")
        .Objetivo("Iniciar um pedido rastreável com o destino e as escolhas de apresentação registrados.")
        .MotivacaoEContexto("Use depois de revisar as fotos, a apresentação e a visibilidade. A função inicia o processamento; acompanhar o pedido é uma etapa posterior.")
        .FuncionamentoERegras("Consulte o álbum, as fotos e o catálogo de apresentação; use as escolhas de visibilidade e canal confirmadas pelo usuário. O álbum deve existir e pertencer ao tenant e usuário atuais. Com uma conexão própria ela pode ser escolhida automaticamente; com várias informe ConexaoYouTubeId. Se houver conexões próprias, uma conexão desconectada não autoriza usar o destino automático. Sem conexões próprias, o destino automático exige disponibilidade e privacidade 2 ou 3. O pedido guarda o destino e as escolhas de apresentação, inicia a saga e retorna PublicacaoAlbumId, CorrelationId e Status=Solicitada; não é conclusão do envio. Aguarde ao menos cinco minutos entre pedidos do mesmo álbum. O manifesto ainda verifica fotos e arquivos disponíveis. Após timeout consulte PublicacaoAlbum antes de solicitar novamente.")
        .TermosRelacionados("publicar fotos", "gerar vídeo", "criar apresentação", "montar slideshow", "enviar álbum ao YouTube")
        .RelacionarEntidade("Album")
        .RelacionarEntidade("AlbumFoto")
        .RelacionarEntidade("PublicacaoAlbum")
        .RelacionarOperacao("Memorias.Memorias.Apresentacao.ConsultarModelosVideo")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ListarConexoesYouTube")
        .RelacionarOperacao("Memorias.FileUpload.Infra.StarSessionUpload")
        .RelacionarOperacao("Memorias.Memorias.YouTube.RetomarPublicacaoYouTube");
    private static void VincularParametrosDeSolicitarPublicacaoAlbum(UseCaseGroup commands)
    {
        commands.ParametroEntrada("AlbumId").Documentacao(DocumentarParametroAlbumIdDeSolicitarPublicacaoAlbum);
        commands.ParametroEntrada("ConexaoYouTubeId").Documentacao(DocumentarParametroConexaoYouTubeIdDeSolicitarPublicacaoAlbum);
        commands.ParametroSaida("PublicacaoAlbumId").Documentacao(DocumentarParametroPublicacaoAlbumIdDeSolicitarPublicacaoAlbum);
        commands.ParametroSaida("CorrelationId").Documentacao(DocumentarParametroCorrelationIdDeSolicitarPublicacaoAlbum);
        commands.ParametroSaida("Status").Documentacao(DocumentarParametroStatusDeSolicitarPublicacaoAlbum);
    }
    private static void DocumentarParametroAlbumIdDeSolicitarPublicacaoAlbum(Documentacao d) => d
        .Descricao("Álbum que será transformado em vídeo.")
        .FuncionamentoERegras("Use Album.Id real, do usuário e tenant da sessão; o álbum precisa conter fotos com arquivos disponíveis.")
        .RelacionarCampo("Album", "Id");
    private static void DocumentarParametroConexaoYouTubeIdDeSolicitarPublicacaoAlbum(Documentacao d) => d
        .Descricao("Conexão do canal escolhido para este pedido.")
        .FuncionamentoERegras("Copie ConexaoId de ListarConexoesYouTube. Vazio pode escolher a única conexão própria; com várias, informe a escolhida. Sem conexões próprias, vazio solicita o destino automático anunciado, permitido somente para privacidade 2 ou 3. Não envie CanalId aqui.")
        .RelacionarParametroSaida("Memorias.Memorias.YouTube.ListarConexoesYouTube", "Conexoes.ConexaoId");
    private static void DocumentarParametroCorrelationIdDeSolicitarPublicacaoAlbum(Documentacao d) => d
        .Descricao("Correlação gerada para acompanhar a saga.")
        .FuncionamentoERegras("É evidência de correlação, não autenticação, URL ou confirmação de envio ao YouTube.")
        .RelacionarCampo("PublicacaoAlbum", "CorrelationId");
    private static void DocumentarParametroPublicacaoAlbumIdDeSolicitarPublicacaoAlbum(Documentacao d) => d
        .Descricao("Identificador do pedido registrado.")
        .FuncionamentoERegras("Guarde para consultar PublicacaoAlbum e retomar o mesmo pedido, em vez de criar duplicações.")
        .RelacionarCampo("PublicacaoAlbum", "Id")
        .RelacionarOperacao("Memorias.Memorias.YouTube.RetomarPublicacaoYouTube");
    private static void DocumentarParametroStatusDeSolicitarPublicacaoAlbum(Documentacao d) => d
        .Descricao("Estado textual inicial devolvido no aceite.")
        .FuncionamentoERegras("O valor Solicitada não significa vídeo renderizado ou publicado; acompanhe o Status numérico e a Mensagem do cadastro PublicacaoAlbum.")
        .RelacionarCampo("PublicacaoAlbum", "Status");
}
