using System.Text.RegularExpressions;

namespace Dominio;

/// <summary>Shared configuration is opt-in. The standard tenant is identified by role, never by an ID/name.</summary>
public static class StandardConfiguration
{
    public const string TenantRole = "configuration.standard";
    public static string ReadScope(string column, string parameter = "@TenantID") =>
        $"({column} = {parameter} OR {column} = (SELECT Id FROM yTenant WHERE SystemRole='{TenantRole}' AND Deleted=0))";
    public static string WriteScope(string column = "TenantID", string parameter = "@TenantID") =>
        $"{column} = {parameter} AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id={parameter} AND SystemRole='{TenantRole}')";
    internal static string Identifier(string value)
    {
        if (!Regex.IsMatch(value, "^[A-Za-z_][A-Za-z0-9_]*$")) throw new ArgumentException("Identificador SQL inválido.");
        return $"[{value}]";
    }
}

public sealed record StandardRecord(string Entity, string Key, IReadOnlyDictionary<string, object?> Values);
