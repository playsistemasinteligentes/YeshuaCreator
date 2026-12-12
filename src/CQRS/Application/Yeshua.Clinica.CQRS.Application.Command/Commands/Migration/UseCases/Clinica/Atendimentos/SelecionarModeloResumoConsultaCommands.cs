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
public partial record SelecionarModeloResumoConsultaInputCommand : ICommand
{
    public int SessaoId { get; set; }
    public int Versao { get; set; }
    public string ModeloResumoId { get; set; } = string.Empty;
}

public partial record SelecionarModeloResumoConsultaOutputCommand : ICommand
{
    public int Versao { get; set; }
    public string ModeloResumoId { get; set; } = string.Empty;
    public string ModeloResumoEfetivoId { get; set; } = string.Empty;
}

}
//Dominio.Schemas.CQRS.SourceCodeAplicationCommandCommandsUseCaseGroup