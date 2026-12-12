using Dominio;
using System.Reflection;

namespace Dominio.Migration;

public abstract partial class MigrationBase
{
    public List<StandardRecord> StandardRecords { get; } = new();
    public List<MigrationQuery> DataMigrations { get; } = new();

    public MigrationBase SharedConfiguration()
    {
        _entity.SharedConfiguration();
        return this;
    }

    /// <summary>Values are build-time migration data, not a runtime fallback catalog.</summary>
    public MigrationBase StandardRecord(string entity, string key, object values)
    {
        StandardConfiguration.Identifier(entity);
        if (string.IsNullOrWhiteSpace(key) || key.Length > 100) throw new ArgumentException("Chave de padrão inválida.");
        var data = values.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .ToDictionary(p => p.Name, p => p.GetValue(values), StringComparer.Ordinal);
        foreach (var name in data.Keys)
        {
            StandardConfiguration.Identifier(name);
            if (new[] { "Id", "TenantID", "UserId", "StandardKey", "Deleted", "Changed", "OperationalEntityId" }
                .Contains(name, StringComparer.OrdinalIgnoreCase)) throw new ArgumentException("Campo reservado no registro padrão.");
        }
        StandardRecords.Add(new(entity, key, data));
        return this;
    }

    /// <summary>Explicit data conversion, executed by the existing migration transaction/ledger.</summary>
    public MigrationBase DataMigration(string sql, object? parameters = null)
    {
        DataMigrations.Add(new(sql, parameters));
        return this;
    }
}
