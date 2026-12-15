using Microsoft.CodeAnalysis;

// Offline only. A symbol location is normally just its identifier token;
// syntax references delimit the declaration/body and both parts of partial methods.
internal static class SymbolDeclarationLocations
{
    public static IEnumerable<Location> Get(ISymbol symbol)
    {
        var parts = new List<ISymbol> { symbol };
        if (symbol is IMethodSymbol method)
        {
            if (method.PartialDefinitionPart is { } definition) parts.Add(definition);
            if (method.PartialImplementationPart is { } implementation) parts.Add(implementation);
        }
        var locations = parts.SelectMany(part => part.DeclaringSyntaxReferences)
            .Select(reference => reference.GetSyntax().GetLocation()).ToArray();
        return (locations.Length > 0 ? locations : symbol.Locations.Where(location => location.IsInSource))
            .DistinctBy(location => (location.SourceTree?.FilePath, location.SourceSpan.Start, location.SourceSpan.Length));
    }
}
