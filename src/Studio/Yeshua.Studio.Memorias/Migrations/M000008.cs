using Dominio;
using Dominio.Migration;

namespace Yeshua.Studio.Memorias.Migrations;

[Migration(000008)]
public sealed partial class M000008 : MigrationBase
{
    public override void Up()
    {
        var commands = AddUsecaseGroup("Memorias").AddUseCaseSubGrup("Canais");
        commands.AddCommand("ReservarCanalStandard", new ReservarCanalStandardInput(), new ReservarCanalStandardOutput())
            .Internal().Documentacao(DocumentarMetodoReservarCanalStandard);
        VincularParametrosDeReservarCanalStandard(commands);
    }
}

public sealed record ReservarCanalStandardInput(bool SomenteConsultar = false);
public sealed record ReservarCanalStandardOutput(bool Disponivel = false, int CanalStandardId = 0,
    string CanalId = "", string ConexaoYouTubeId = "", int CredencialTenantId = 0);
