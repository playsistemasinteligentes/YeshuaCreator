using Dominio;
using Dominio.Migration;
using Migration.Dominio.Schemas.CQRS;

namespace Yeshua.Studio.Memorias.Migrations;

[Migration(000001)]
public partial class M000001 : MigrationBase
{
    public override void Up()
    {
        this.Aplicativo().Documentacao(DocumentarAplicativoMemorias);
        VincularDocumentacaoDeOperacoesCompartilhadas();
        ConfigureSagaWorkers(loopMilliseconds: 500);

        AddModule("MEM", "Memorias");

        AddEntity("Foto", "Foto").Documentacao(DocumentarEntidadeFoto).AddModule("MEM")
            .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeFoto).Int().Incremento().Key().Group("Identificacao")
            .AddColumn("StorageKey", "Arquivo").Campo("StorageKey").Documentacao(DocumentarCampoStorageKeyDaEntidadeFoto).Varchar(500, false).NotNull().Group("Arquivo")
            .AddColumn("NomeOriginal", "Nome Original").Campo("NomeOriginal").Documentacao(DocumentarCampoNomeOriginalDaEntidadeFoto).Varchar(300, false).NotNull().Group("Arquivo")
            .AddColumn("ContentType", "Tipo do Arquivo").Campo("ContentType").Documentacao(DocumentarCampoContentTypeDaEntidadeFoto).Varchar(100, false).NotNull().Group("Arquivo")
            .AddColumn("HashArquivo", "Hash").Campo("HashArquivo").Documentacao(DocumentarCampoHashArquivoDaEntidadeFoto).Varchar(100, false).Group("Arquivo")
            .AddColumn("CapturadaEmUtc", "Capturada em UTC").Campo("CapturadaEmUtc").Documentacao(DocumentarCampoCapturadaEmUtcDaEntidadeFoto).DateTime().Group("Imagem")
            .AddColumn("Largura", "Largura").Campo("Largura").Documentacao(DocumentarCampoLarguraDaEntidadeFoto).Int().Group("Imagem")
            .AddColumn("Altura", "Altura").Campo("Altura").Documentacao(DocumentarCampoAlturaDaEntidadeFoto).Int().Group("Imagem")
            .AddColumn("Status", "Status").Campo("Status").Documentacao(DocumentarCampoStatusDaEntidadeFoto).Int().NotNull().Group("Status")
                .Enumerable(1, "Recebida")
                .Enumerable(2, "Disponivel")
                .Enumerable(3, "Invalida");

        AddEntity("Album", "Album").Documentacao(DocumentarEntidadeAlbum).AddModule("MEM")
            .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeAlbum).Int().Incremento().Key().Group("Identificacao")
            .AddColumn("Titulo", "Titulo").Campo("Titulo").Documentacao(DocumentarCampoTituloDaEntidadeAlbum).Varchar(200, false).NotNull().Group("Identificacao")
            .AddColumn("Descricao", "Descricao").Campo("Descricao").Documentacao(DocumentarCampoDescricaoDaEntidadeAlbum).Varchar(2000, false).Group("Identificacao")
            .AddColumn("Privacidade", "Privacidade no YouTube").Campo("Privacidade").Documentacao(DocumentarCampoPrivacidadeDaEntidadeAlbum).Int().NotNull().Group("Publicacao")
                .Enumerable(1, "Privado")
                .Enumerable(2, "Nao Listado")
                .Enumerable(3, "Publico")
            .AddColumn("SegundosPorFoto", "Segundos por Foto").Campo("SegundosPorFoto").Documentacao(DocumentarCampoSegundosPorFotoDaEntidadeAlbum).Int().NotNull().Group("Renderizacao")
            .AddColumn("QualidadeVideo", "Qualidade do Video").Campo("QualidadeVideo").Documentacao(DocumentarCampoQualidadeVideoDaEntidadeAlbum).Int().Group("Renderizacao")
                .Enumerable(1, "Economica (HD 720p)").Enumerable(2, "Padrao (Full HD 1080p)").Enumerable(3, "Alta (4K 2160p)")
            .AddColumn("ModeloVideo", "Modelo do Video").Campo("ModeloVideo").Documentacao(DocumentarCampoModeloVideoDaEntidadeAlbum).Int().Group("Apresentacao")
                .Enumerable(1, "Classico").Enumerable(2, "Romantico").Enumerable(3, "Aventura").Enumerable(4, "Celebracao")
            .AddColumn("MusicaId", "Musica").Campo("MusicaId").Documentacao(DocumentarCampoMusicaIdDaEntidadeAlbum).Int().Group("Apresentacao")
                .Enumerable(0, "Sem musica").Enumerable(1, "Air Prelude").Enumerable(2, "Adventure Meme").Enumerable(3, "Carefree")
            .AddColumn("VolumeMusica", "Volume da Musica (%)").Campo("VolumeMusica").Documentacao(DocumentarCampoVolumeMusicaDaEntidadeAlbum).Int().Group("Apresentacao")
            .AddColumn("Status", "Status").Campo("Status").Documentacao(DocumentarCampoStatusDaEntidadeAlbum).Int().NotNull().Group("Status")
                .Enumerable(1, "Em Edicao")
                .Enumerable(2, "Pronto Para Publicar")
                .Enumerable(3, "Publicando")
                .Enumerable(4, "Publicado")
                .Enumerable(5, "Falha");

        AddEntity("AlbumFoto", "Foto do Album").Documentacao(DocumentarEntidadeAlbumFoto).AddModule("MEM")
            .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeAlbumFoto).Int().Incremento().Key().Group("Identificacao")
            .AddColumn("AlbumId", "Album").Campo("AlbumId").Documentacao(DocumentarCampoAlbumIdDaEntidadeAlbumFoto).FK("Album", "Id").Int().NotNull().Group("Vinculo")
            .AddColumn("FotoId", "Foto").Campo("FotoId").Documentacao(DocumentarCampoFotoIdDaEntidadeAlbumFoto).FK("Foto", "Id").Int().NotNull().Group("Vinculo")
            .AddColumn("Ordem", "Ordem").Campo("Ordem").Documentacao(DocumentarCampoOrdemDaEntidadeAlbumFoto).Int().NotNull().Group("Apresentacao")
            .AddColumn("Legenda", "Legenda").Campo("Legenda").Documentacao(DocumentarCampoLegendaDaEntidadeAlbumFoto).Varchar(500, false).Group("Apresentacao")
            .AddColumn("Rotacao", "Rotacao da Foto").Campo("Rotacao").Documentacao(DocumentarCampoRotacaoDaEntidadeAlbumFoto).Int().Immutable().EditFront(false).Group("Apresentacao");

        AddEntity("PublicacaoAlbum", "Publicacao do Album").Documentacao(DocumentarEntidadePublicacaoAlbum).AddModule("MEM")
            .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadePublicacaoAlbum).Int().Incremento().Key().Group("Identificacao")
            .AddColumn("AlbumId", "Album").Campo("AlbumId").Documentacao(DocumentarCampoAlbumIdDaEntidadePublicacaoAlbum).FK("Album", "Id").Int().NotNull().Group("Vinculo")
            .AddColumn("CorrelationId", "CorrelationId").Campo("CorrelationId").Documentacao(DocumentarCampoCorrelationIdDaEntidadePublicacaoAlbum).Varchar(100, false).NotNull().Group("Processamento")
            .AddColumn("ManifestStorageKey", "Manifesto de Renderizacao").Campo("ManifestStorageKey").Documentacao(DocumentarCampoManifestStorageKeyDaEntidadePublicacaoAlbum).Varchar(500, false).Group("Renderizacao")
            .AddColumn("VideoStorageKey", "Video Renderizado").Campo("VideoStorageKey").Documentacao(DocumentarCampoVideoStorageKeyDaEntidadePublicacaoAlbum).Varchar(500, false).Group("Renderizacao")
            .AddColumn("YouTubeVideoId", "Video no YouTube").Campo("YouTubeVideoId").Documentacao(DocumentarCampoYouTubeVideoIdDaEntidadePublicacaoAlbum).Varchar(100, false).Group("YouTube")
            .AddColumn("YouTubeUrl", "URL no YouTube").Campo("YouTubeUrl").Documentacao(DocumentarCampoYouTubeUrlDaEntidadePublicacaoAlbum).Varchar(500, false).Group("YouTube")
            .AddColumn("ConexaoYouTubeId", "Conexao YouTube").Campo("ConexaoYouTubeId").Documentacao(DocumentarCampoConexaoYouTubeIdDaEntidadePublicacaoAlbum).Varchar(32, false).Immutable().EditFront(false).VisivelFront(false).Group("YouTube")
            .AddColumn("CanalYouTubeId", "Canal de Destino").Campo("CanalYouTubeId").Documentacao(DocumentarCampoCanalYouTubeIdDaEntidadePublicacaoAlbum).Varchar(100, false).Immutable().EditFront(false).Group("YouTube")
            .AddColumn("YouTubeCredentialTenantId", "Tenant da Conexao").Campo("YouTubeCredentialTenantId").Documentacao(DocumentarCampoYouTubeCredentialTenantIdDaEntidadePublicacaoAlbum).Int().Immutable().EditFront(false).VisivelFront(false).Group("YouTube")
            .AddColumn("CanalStandardId", "Destino automatico").Campo("CanalStandardId").Documentacao(DocumentarCampoCanalStandardIdDaEntidadePublicacaoAlbum).Int().Immutable().EditFront(false).VisivelFront(false).Group("YouTube")
            .AddColumn("PrivacidadeYouTube", "Visibilidade solicitada").Campo("PrivacidadeYouTube").Documentacao(DocumentarCampoPrivacidadeYouTubeDaEntidadePublicacaoAlbum).Int().Immutable().EditFront(false).Group("YouTube")
            .AddColumn("QualidadeVideo", "Qualidade do Video").Campo("QualidadeVideo").Documentacao(DocumentarCampoQualidadeVideoDaEntidadePublicacaoAlbum).Int().Immutable().Group("Renderizacao")
                .Enumerable(1, "Economica (HD 720p)").Enumerable(2, "Padrao (Full HD 1080p)").Enumerable(3, "Alta (4K 2160p)")
            .AddColumn("ModeloVideo", "Modelo do Video").Campo("ModeloVideo").Documentacao(DocumentarCampoModeloVideoDaEntidadePublicacaoAlbum).Int().Immutable().EditFront(false).Group("Apresentacao")
                .Enumerable(1, "Classico").Enumerable(2, "Romantico").Enumerable(3, "Aventura").Enumerable(4, "Celebracao")
            .AddColumn("MusicaId", "Musica").Campo("MusicaId").Documentacao(DocumentarCampoMusicaIdDaEntidadePublicacaoAlbum).Int().Immutable().EditFront(false).Group("Apresentacao")
                .Enumerable(0, "Sem musica").Enumerable(1, "Air Prelude").Enumerable(2, "Adventure Meme").Enumerable(3, "Carefree")
            .AddColumn("VolumeMusica", "Volume da Musica (%)").Campo("VolumeMusica").Documentacao(DocumentarCampoVolumeMusicaDaEntidadePublicacaoAlbum).Int().Immutable().EditFront(false).Group("Apresentacao")
            .AddColumn("Mensagem", "Mensagem").Campo("Mensagem").Documentacao(DocumentarCampoMensagemDaEntidadePublicacaoAlbum).Varchar(2000, false).Group("Status")
            .AddColumn("SolicitadaEmUtc", "Solicitada em UTC").Campo("SolicitadaEmUtc").Documentacao(DocumentarCampoSolicitadaEmUtcDaEntidadePublicacaoAlbum).DateTime().NotNull().Group("Datas")
            .AddColumn("PublicadaEmUtc", "Publicada em UTC").Campo("PublicadaEmUtc").Documentacao(DocumentarCampoPublicadaEmUtcDaEntidadePublicacaoAlbum).DateTime().Group("Datas")
            .AddColumn("Status", "Status").Campo("Status").Documentacao(DocumentarCampoStatusDaEntidadePublicacaoAlbum).Int().NotNull().Group("Status")
                .Enumerable(10, "Solicitada")
                .Enumerable(20, "Manifesto preparado")
                .Enumerable(30, "Renderizacao solicitada")
                .Enumerable(40, "Video renderizado")
                .Enumerable(45, "Aguardando configuracao ou conexao YouTube")
                .Enumerable(50, "Publicada no YouTube")
                .Enumerable(60, "Finalizada")
                .Enumerable(90, "Falha");

        AddEntity("CanalStandard", "Canal da plataforma").Documentacao(DocumentarEntidadeCanalStandard).AddModule("MEM")
            .Global().InternalToUseCase("Memorias", "Canais", "ReservarCanalStandard")
            .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeCanalStandard).Int().Incremento().Key()
            .AddColumn("CanalId", "Canal YouTube").Campo("CanalId").Documentacao(DocumentarCampoCanalIdDaEntidadeCanalStandard).Varchar(100, false).NotNull()
            .AddColumn("ConexaoYouTubeId", "Conexao autorizada").Campo("ConexaoYouTubeId").Documentacao(DocumentarCampoConexaoYouTubeIdDaEntidadeCanalStandard).Varchar(32, false).NotNull()
            .AddColumn("CredencialTenantId", "Tenant da credencial").Campo("CredencialTenantId").Documentacao(DocumentarCampoCredencialTenantIdDaEntidadeCanalStandard).Int().NotNull()
            .AddColumn("Ativo", "Ativo").Campo("Ativo").Documentacao(DocumentarCampoAtivoDaEntidadeCanalStandard).Boolean().NotNull()
            .AddColumn("TotalReservas", "Reservas").Campo("TotalReservas").Documentacao(DocumentarCampoTotalReservasDaEntidadeCanalStandard).Long().NotNull()
            .AddColumn("UltimaReservaEmUtc", "Ultima reserva UTC").Campo("UltimaReservaEmUtc").Documentacao(DocumentarCampoUltimaReservaEmUtcDaEntidadeCanalStandard).DateTime();

        var commands = AddUsecaseGroup("Memorias").AddUseCaseSubGrup("Albuns");
        commands.AddCommand(
                "SolicitarPublicacaoAlbum",
                new SolicitarPublicacaoAlbumInput(0),
                new SolicitarPublicacaoAlbumOutput(0, string.Empty, string.Empty))
            .Documentacao(DocumentarMetodoSolicitarPublicacaoAlbum)
            .Authorization(Authorization.User)
            .AddScope("memorias.album.publicar")
            .AddEntity("Album");
        VincularParametrosDeSolicitarPublicacaoAlbum(commands);

        AddUsecaseGroup("Memorias")
            .AddUseCaseSubGrup("Publicacao")
            .AddSaga("PublicarAlbumYouTube")
            .AddStepGroup("preparacao")
                .AddStep("prepararManifestoAlbum")
            .AddStepGroup("renderizacao")
                .AddStepWait("renderizarVideoAlbum")
                    .AddOutBoxPollingWorker(
                        "media.tasks",
                        ExchangeType.topic,
                        "media.album.render.outbox",
                        "media.album.render")
                    .AddInboxListenerWorker(
                        "media.results",
                        ExchangeType.topic,
                        "media.album.rendered.inbox",
                        "media.album.rendered")
            .AddStepGroup("youtube")
                .AddStep("enviarVideoParaYouTube")
            .AddStepGroup("finalizacao")
                .AddStep("finalizarPublicacaoAlbum");

        AddMenuGroup("MEM", "Albuns", "Album", "AlbumFoto");
        AddMenuGroup("MEM", "Fotos", "Foto");
        AddMenuGroup("MEM", "Publicacoes", "PublicacaoAlbum");
    }
}

public sealed record SolicitarPublicacaoAlbumInput(int AlbumId, string ConexaoYouTubeId = "");

public sealed record SolicitarPublicacaoAlbumOutput(
    int PublicacaoAlbumId,
    string CorrelationId,
    string Status);
