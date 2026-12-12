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
public partial record PersistirModeloResumoInputCommand : ICommand, IOperationalTelemetryCommand
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string OrientacaoGeral { get; set; } = string.Empty;
    public List<CampoResumoModeloInfo> Campos { get; set; } = default!;
    public bool Ativo { get; set; }

    public string OperationalEntity => "ModeloResumo";
    public string? OperationalRecordId => null;
}

public partial record PersistirModeloResumoOutputCommand : ICommand
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string OrientacaoGeral { get; set; } = string.Empty;
    public List<CampoResumoModeloInfo> Campos { get; set; } = default!;
    public bool Sistema { get; set; }
    public bool Ativo { get; set; }
}

}
//Dominio.Schemas.CQRS.SourceCodeAplicationCommandCommandsUseCaseGroup