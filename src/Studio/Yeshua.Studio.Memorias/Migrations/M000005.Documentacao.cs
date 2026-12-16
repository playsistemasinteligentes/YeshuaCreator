using Dominio;

namespace Yeshua.Studio.Memorias.Migrations;

public sealed partial class M000005
{
    private static void DocumentarMetodoGirarFoto(Documentacao d) => d
        .Descricao("Define a orientação de uma foto dentro de um álbum.")
        .Objetivo("Corrigir a orientação exibida na apresentação sem reescrever a fotografia original.")
        .MotivacaoEContexto("Use quando a foto está deitada ou invertida no álbum; a orientação é definida para aquele vínculo específico.")
        .FuncionamentoERegras("Consulte AlbumFoto e envie seu ID, não Foto.Id. Rotacao é absoluta e aceita somente 0, 90, 180 ou 270 graus. Não é incremento: reenviar 90 mantém 90. A API valida tenant, usuário e disponibilidade do álbum e pode negar durante publicação ativa. O arquivo original não é regravado; a orientação é usada no manifesto do vídeo.")
        .TermosRelacionados("girar foto", "rotacionar imagem", "foto deitada", "orientação")
        .RelacionarEntidade("AlbumFoto")
        .RelacionarCampo("AlbumFoto", "Rotacao")
        .RelacionarOperacao("Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum");
    private static void VincularParametrosDeGirarFoto(UseCaseGroup commands)
    {
        commands.ParametroEntrada("AlbumFotoId").Documentacao(DocumentarParametroAlbumFotoIdDeGirarFoto);
        commands.ParametroEntrada("Rotacao").Documentacao(DocumentarParametroRotacaoDeGirarFoto);
        commands.ParametroSaida("AlbumFotoId").Documentacao(DocumentarParametroAlbumFotoIdDeGirarFoto);
        commands.ParametroSaida("Rotacao").Documentacao(DocumentarParametroRotacaoDeGirarFoto);
    }
    private static void DocumentarParametroAlbumFotoIdDeGirarFoto(Documentacao d) => d
        .Descricao("Identificador do vínculo da foto com o álbum.")
        .FuncionamentoERegras("Consulte AlbumFoto e use seu Id, não FotoId.")
        .RelacionarCampo("AlbumFoto", "Id");
    private static void DocumentarParametroRotacaoDeGirarFoto(Documentacao d) => d
        .Descricao("Orientação absoluta em graus.")
        .FuncionamentoERegras("Aceita apenas 0, 90, 180 ou 270; repetir um valor não acumula outra rotação.")
        .Opcao(0, "Sem rotação")
        .Opcao(90, "90 graus")
        .Opcao(180, "180 graus")
        .Opcao(270, "270 graus")
        .RelacionarCampo("AlbumFoto", "Rotacao");
}
