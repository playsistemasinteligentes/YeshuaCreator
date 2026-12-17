using Dominio;
using Dominio.Migration;
using Migration.Dominio.Schemas.CQRS;

namespace Yeshua.Studio.Memorias.Migrations;

[Migration(000009)]
public sealed partial class M000009 : MigrationBase
{
    public override void Up()
    {
        var publication = AlterEntity("PublicacaoAlbum")
            .AddColumn("MapaRecuperacao", "Referencia compacta das fotos no video")
            .VarcharMax(false).DefaultValue("#null").Immutable().EditFront(false).VisivelFront(false);
        publication.AddColumns.Last().IsBackEndField = true;
        publication.AddColumns.Last().ReadOnDemand = true;

        var album = AlterEntity("Album")
            .AddColumn("FotosAusentes", "Fotos indisponiveis").Int().DefaultValue("#null").Immutable().EditFront(false).VisivelFront(false);
        album.AddColumns.Last().IsBackEndField = true;
        album.AddColumn("FotosVerificadasEmUtc", "Verificacao dos arquivos").DateTime().DefaultValue("#null").Immutable().EditFront(false).VisivelFront(false);
        album.AddColumns.Last().IsBackEndField = true;

        var photo = AlterEntity("Foto")
            .AddColumn("PublicacaoRecuperacaoId", "Publicacao de origem da recuperacao")
            .Int().DefaultValue("#null").Immutable().EditFront(false).VisivelFront(false);
        photo.AddColumns.Last().IsBackEndField = true;

        var commands = AddUsecaseGroup("Memorias").AddUseCaseSubGrup("Fotos");
        commands.AddCommand("ConsultarDisponibilidadeFotos", new ConsultarDisponibilidadeFotosInput(), new DisponibilidadeFotosOutput())
            .Authorization(Authorization.User).AddScope("memorias.foto.consultar").Documentacao(DocumentarMetodoConsultarDisponibilidadeFotos)
            .AddEntity("Album").AddEntity("PublicacaoAlbum").AddEntity("Foto").AddEntity("AlbumFoto");
        commands.AddCommand("RecuperarFotosAlbum", new RecuperarFotosAlbumInput(), new RecuperarFotosAlbumOutput())
            .Authorization(Authorization.User).AddScope("memorias.foto.recuperar").Documentacao(DocumentarMetodoRecuperarFotosAlbum)
            .AddEntity("Album").AddEntity("PublicacaoAlbum").AddEntity("Foto").AddEntity("AlbumFoto");

        AddUsecaseGroup("Memorias").AddUseCaseSubGrup("Recuperacao")
            .AddSaga("RecuperarFotosAlbum")
            .AddStepGroup("extracao")
                .AddStepWait("extrairFotosVideo")
                    .AddOutBoxPollingWorker("media.tasks", ExchangeType.topic,
                        "media.album.photos.recover.outbox", "media.album.photos.recover")
                    .AddInboxListenerWorker("media.results", ExchangeType.topic,
                        "media.album.photos.recovered.inbox", "media.album.photos.recovered")
            .AddStepGroup("aplicacao")
                .AddStep("aplicarFotosRecuperadas");
    }
}

public sealed record ConsultarDisponibilidadeFotosInput(int AlbumId = 0, int PublicacaoAlbumId = 0);
public sealed record RecuperarFotosAlbumInput(int AlbumId = 0, int PublicacaoAlbumId = 0, string VideoUploadToken = "");
public sealed record RecuperarFotosAlbumOutput(bool Aceito = false, string CorrelationId = "", string Mensagem = "");

public sealed class DisponibilidadeFotosOutput
{
    public int AlbumId { get; set; }
    public int TotalFotos { get; set; }
    public int FotosAusentes { get; set; }
    public int FotosRecuperaveis { get; set; }
    public int PublicacaoAlbumId { get; set; }
    public bool VideoDisponivel { get; set; }
    public bool PossuiMapa { get; set; }
    public bool EmRecuperacao { get; set; }
    public bool RecuperacaoFalhou { get; set; }
    public string Mensagem { get; set; } = "";
    public List<int> FotosRecuperadas { get; set; } = [];
}
