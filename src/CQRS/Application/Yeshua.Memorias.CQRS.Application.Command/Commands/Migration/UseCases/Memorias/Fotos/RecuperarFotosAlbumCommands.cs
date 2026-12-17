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
public partial record RecuperarFotosAlbumInputCommand : ICommand, IOperationalTelemetryCommand
{
    public int AlbumId { get; set; }
    public int PublicacaoAlbumId { get; set; }
    public string VideoUploadToken { get; set; } = string.Empty;

    public string OperationalEntity => "Album";
    public string? OperationalRecordId => null;
}

public partial record RecuperarFotosAlbumOutputCommand : ICommand
{
    public bool Aceito { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
}

}
//Dominio.Schemas.CQRS.SourceCodeAplicationCommandCommandsUseCaseGroup