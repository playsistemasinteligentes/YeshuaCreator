namespace Dominio.Entitys;

// Preserve source compatibility for existing domain callers; old API requests also omit the optional template.
public static class ServicoFactoryCompatibility
{
    public static IServicoEntity Create(this ServicoFactory factory, int? id, int? grupoServicoId, string nome, decimal valor, int? modeloConsulta)
        => factory.Create(id, grupoServicoId, nome, valor, modeloConsulta, null);
    public static IServicoEntity Create(this ServicoFactory factory, Dominio.Patterns.Domain.DomainOperationContext? context,
        int? id, int? grupoServicoId, string nome, decimal valor, int? modeloConsulta)
        => factory.Create(context, id, grupoServicoId, nome, valor, modeloConsulta, null);
}
