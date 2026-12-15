using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// Semantic evidence, deliberately separate from calls and from textual candidates.
internal static class SemanticSymbolReferenceScanner
{
    internal sealed record Reference(ISymbol Symbol, SyntaxNode Evidence, string Kind);

    internal static IEnumerable<Reference> Scan(SemanticModel model, SyntaxNode root)
    {
        foreach (var name in root.DescendantNodes().OfType<SimpleNameSyntax>())
        {
            var symbol = name is IdentifierNameSyntax identifier && model.GetAliasInfo(identifier) is { } alias
                ? alias.Target : model.GetSymbolInfo(name).Symbol;
            if (symbol is null && name is IdentifierNameSyntax { IsVar: true }) symbol = model.GetTypeInfo(name).Type;
            if (symbol is INamedTypeSymbol type)
                yield return new(type.OriginalDefinition, name, "TYPE_USE");
            else if (symbol is IMethodSymbol method)
            {
                var call = name.FirstAncestorOrSelf<InvocationExpressionSyntax>();
                if (call is not null && call.Expression.Span.Contains(name.Span)) continue;
                yield return new((method.ReducedFrom ?? method).OriginalDefinition, name, "METHOD_REFERENCE");
            }
        }
    }
}
