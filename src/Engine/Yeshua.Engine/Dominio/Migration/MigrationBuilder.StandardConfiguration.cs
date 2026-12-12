using Dominio;

namespace Dominio.Migration;

public partial class MigrationBuilder
{
    public static void ValidateStandardConfiguration(IEnumerable<MigrationBase> migrations)
    {
        var versions = migrations.ToArray();
        foreach (var entity in versions.SelectMany(m => m.Entitys).Where(e => e.IsSharedConfiguration))
        {
            if (entity.IsGlobal || entity.CachedTable || entity.IsFromView)
                throw new InvalidOperationException("Configuração compartilhada exige tabela por tenant e leitura sem cache global.");
            var columns = versions.SelectMany(m => m.Entitys).Where(e => e.EntityName == entity.EntityName).SelectMany(e => e.AddColumns).ToArray();
            if (!columns.Any(c => c.Name == "TenantID" && c.WhereNeedBe) || !columns.Any(c => c.Name == "StandardKey" && c.IsBackEndField))
                throw new InvalidOperationException("Configuração compartilhada exige TenantID filtrado e StandardKey interno.");
            if (columns.Count(c => c.IsKey) != 1 || !columns.Any(c => c.Name == "Id" && c.IsKey && c.AutoIncremento && c.getCsharpType() == "int"))
                throw new InvalidOperationException("Configuração compartilhada exige Id inteiro identity positivo.");
        }
        foreach (var version in versions)
        {
            if (version.StandardRecords.GroupBy(r => (r.Entity, r.Key)).Any(g => g.Count() > 1))
                throw new InvalidOperationException("Registro padrão duplicado na migration.");
            foreach (var record in version.StandardRecords)
            {
                if (!versions.SelectMany(v => v.Entitys).Any(e => e.EntityName == record.Entity && e.IsSharedConfiguration))
                    throw new InvalidOperationException("Registro padrão exige SharedConfiguration explícito.");
                var columns = versions.SelectMany(v => v.Entitys).Where(e => e.EntityName == record.Entity).SelectMany(e => e.AddColumns);
                if (record.Values.Count == 0 || record.Values.Keys.Any(k => !columns.Any(c => c.Name == k && !c.IsKey && !c.IsBackEndField)))
                    throw new InvalidOperationException("Campo desconhecido ou protegido no registro padrão.");
            }
        }
    }
}
