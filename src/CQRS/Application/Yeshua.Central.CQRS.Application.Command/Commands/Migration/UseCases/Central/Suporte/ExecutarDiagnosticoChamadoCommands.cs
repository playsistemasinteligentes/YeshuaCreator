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
public partial record ExecutarDiagnosticoChamadoInputCommand : ICommand, IOperationalTelemetryCommand
{
    public string Operacao { get; set; } = string.Empty;
    public string ChamadoId { get; set; } = string.Empty;
    public string DiagnosticSessionId { get; set; } = string.Empty;
    public string EventosJson { get; set; } = string.Empty;

    public string OperationalEntity => "SessaoDiagnosticaChamado";
    public string? OperationalRecordId => null;
}

public partial record ExecutarDiagnosticoChamadoOutputCommand : ICommand
{
    public string SessaoJson { get; set; } = string.Empty;
    public string ManifestoJson { get; set; } = string.Empty;
}

}
//Dominio.Schemas.CQRS.SourceCodeAplicationCommandCommandsUseCaseGroup