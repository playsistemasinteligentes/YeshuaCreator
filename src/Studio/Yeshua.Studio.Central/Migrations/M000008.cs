using Dominio;
using Dominio.Migration;
using Migration.Dominio.Schemas.CQRS;

namespace Yeshua.Studio.Central.Migrations;

[Migration(000008)]
public sealed class M000008 : MigrationBase
{
    public override void Up()
    {
        AddUsecaseGroup("Central").AddUseCaseSubGrup("Suporte")
            .AddCommand("ListarMeusChamadosSuporte", new MeusChamadosSuporteInput(), new MeusChamadosSuporteOutput())
            .Description("Lista os chamados abertos pelo usuario autenticado no seu tenant, com paginacao e situacao da ultima coleta de evidencias. Nao recebe identidade do cliente nem devolve audio ou conteudo dos diagnosticos.")
            .Authorization(Authorization.User);
    }
}

public sealed class MeusChamadosSuporteInput
{
    public int Pagina { get; set; } = 1;
    public int TamanhoPagina { get; set; } = 10;
}

public sealed class MeusChamadosSuporteOutput
{
    public string ChamadosJson { get; set; } = "[]";
    public int Pagina { get; set; }
    public int TamanhoPagina { get; set; }
    public int Total { get; set; }
}
