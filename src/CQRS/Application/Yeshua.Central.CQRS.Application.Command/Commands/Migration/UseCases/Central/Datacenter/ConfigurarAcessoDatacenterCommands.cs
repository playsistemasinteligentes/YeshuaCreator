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
public partial record ConfigurarAcessoDatacenterInputCommand : ICommand, IOperationalTelemetryCommand
{
    public string Email { get; set; } = string.Empty;
    public string Operacao { get; set; } = string.Empty;

    public string OperationalEntity => "yDatacenterAccess";
    public string? OperationalRecordId => null;
}

public partial record ConfigurarAcessoDatacenterOutputCommand : ICommand
{
    public int CentralUserId { get; set; }
    public bool Enabled { get; set; }
    public bool Changed { get; set; }
}

}
//Dominio.Schemas.CQRS.SourceCodeAplicationCommandCommandsUseCaseGroup