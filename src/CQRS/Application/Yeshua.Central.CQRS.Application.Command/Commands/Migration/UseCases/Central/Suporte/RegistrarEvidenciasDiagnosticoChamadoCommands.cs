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
public partial record RegistrarEvidenciasDiagnosticoChamadoInputCommand : ICommand
{
    public string DiagnosticSessionId { get; set; } = string.Empty;
    public string SnapshotJson { get; set; } = string.Empty;
    public bool ImagemRevisada { get; set; }
}

public partial record RegistrarEvidenciasDiagnosticoChamadoOutputCommand : ICommand
{
    public string SessaoJson { get; set; } = string.Empty;
    public string ManifestoJson { get; set; } = string.Empty;
}

}
//Dominio.Schemas.CQRS.SourceCodeAplicationCommandCommandsUseCaseGroup