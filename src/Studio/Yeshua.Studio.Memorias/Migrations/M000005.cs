using Dominio;
using Dominio.Migration;
using Migration.Dominio.Schemas.CQRS;

namespace Yeshua.Studio.Memorias.Migrations;

[Migration(000005)]
public sealed partial class M000005 : MigrationBase
{
    public override void Up()
    {
        var commands = AddUsecaseGroup("Memorias").AddUseCaseSubGrup("Fotos");
        commands.AddCommand("GirarFoto", new GirarFotoInput(), new GirarFotoOutput())
            .Authorization(Authorization.User).AddScope("memorias.foto.editar").Documentacao(DocumentarMetodoGirarFoto);
        VincularParametrosDeGirarFoto(commands);
    }
}

public sealed record GirarFotoInput(int AlbumFotoId = 0, int Rotacao = 0);
public sealed record GirarFotoOutput(int AlbumFotoId = 0, int Rotacao = 0);
