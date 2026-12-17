// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationCommandCommandsUseCaseGroup
// </yeshua>

using RepositoryInterfaces.Patterns.Command;
using Command.Patterns.Command;
using Dominio.Enum.Strategy;
using Command.Interfaces;
using Microsoft.AspNetCore.Http;
namespace Command.UseCase
{
public partial record ConsultarDisponibilidadeFotosInputCommand : ICommand, IOperationalTelemetryCommand
{
    public int AlbumId { get; set; }
    public int PublicacaoAlbumId { get; set; }

    public string OperationalEntity => "Album";
    public string? OperationalRecordId => null;
}

public partial record ConsultarDisponibilidadeFotosOutputCommand : ICommand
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
    public string Mensagem { get; set; } = string.Empty;
    public List<int> FotosRecuperadas { get; set; } = default!;
}

}
//Dominio.Schemas.CQRS.SourceCodeAplicationCommandCommandsUseCaseGroup