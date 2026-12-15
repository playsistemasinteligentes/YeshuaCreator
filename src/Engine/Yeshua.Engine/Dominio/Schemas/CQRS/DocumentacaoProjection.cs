using System.Text.Json.Nodes;
using Migration.Dominio.Schemas.CQRS;

namespace Dominio.Schemas.CQRS;

internal static class DocumentacaoProjection
{
    internal static string Create(Dominio.Migration.MigrationBase migration, string application)
    {
        var scope = DocumentacaoExportacao.Current;
        if (scope is null) return "{\"operations\":{},\"entities\":{}}";
        var operations = new JsonObject(); var entities = new JsonObject();
        foreach (var entity in migration.Entitys.OrderBy(e => e.EntityName, StringComparer.Ordinal))
        {
            var fields = new JsonObject();
            foreach (var field in entity.AddColumns.OrderBy(f => f.Name, StringComparer.Ordinal))
            {
                var document = scope?.Read(field)[""]?.DeepClone() as JsonObject ?? new JsonObject();
                if (!document.ContainsKey("description") && !string.IsNullOrWhiteSpace(field.Description)) document["description"] = field.Description;
                if (field.Enum?.Count > 0)
                    document["options"] = new JsonArray(field.Enum.OrderBy(p => p.Key).Select(p => (JsonNode)new JsonObject { ["id"] = p.Key, ["description"] = p.Value }).ToArray());
                if (document.Count > 0) fields[field.Name] = document;
            }
            var own = scope?.Read(entity)[""]?.DeepClone() as JsonObject ?? new JsonObject();
            if (!own.ContainsKey("description") && !string.IsNullOrWhiteSpace(entity.EntityDescription)) own["description"] = entity.EntityDescription;
            entities[entity.EntityName] = new JsonObject { ["documentation"] = own, ["fields"] = fields };
        }
        foreach (var group in migration.UseCaseGroup.OrderBy(g => g.Name._value, StringComparer.Ordinal))
        foreach (var subgroup in group.UseCaseSubGroup.OrderBy(g => g.Name._value, StringComparer.Ordinal))
        foreach (var command in subgroup.UseCaseCommand.Where(c => !c.IsInternal).OrderBy(c => c.Name._value, StringComparer.Ordinal))
        {
            var id = $"{application}.{group.Name.SourceType()}.{subgroup.Name.SourceType()}.{command.Name.SourceType()}";
            var source = scope?.Read(command) ?? new JsonObject();
            var fields = new JsonObject(); var outputs = new JsonObject();
            foreach (var item in source)
            {
                if (item.Key.StartsWith("input.", StringComparison.Ordinal)) fields[item.Key[6..]] = item.Value?.DeepClone();
                if (item.Key.StartsWith("output.", StringComparison.Ordinal)) outputs[item.Key[7..]] = item.Value?.DeepClone();
            }
            operations[id] = new JsonObject { ["documentation"] = source[""]?.DeepClone(), ["input"] = fields, ["output"] = outputs };
        }
        foreach (var entry in entities)
        {
            Validate(entry.Value!["documentation"] as JsonObject);
            foreach (var field in entry.Value!["fields"]!.AsObject()) Validate(field.Value as JsonObject);
        }
        foreach (var entry in operations)
        {
            Validate(entry.Value!["documentation"] as JsonObject);
            foreach (var field in entry.Value!["input"]!.AsObject()) Validate(field.Value as JsonObject);
            foreach (var field in entry.Value!["output"]!.AsObject()) Validate(field.Value as JsonObject);
        }
        return new JsonObject { ["operations"] = operations, ["entities"] = entities }.ToJsonString();

        void Validate(JsonObject? document)
        {
            if (document?["references"] is not JsonArray references) return;
            foreach (var reference in references)
            {
                var kind = reference!["kind"]!.GetValue<string>(); var target = reference["target"]!.GetValue<string>();
                var valid = kind switch
                {
                    "operation" => operations.ContainsKey(target) || KnownCrud(target),
                    "entity" => entities.ContainsKey(target),
                    "field" => target.Contains('.') && migration.Entitys.Any(entity =>
                        entity.EntityName == target[..target.LastIndexOf('.')]
                        && entity.AddColumns.Any(field => field.Name == target[(target.LastIndexOf('.') + 1)..])),
                    _ => false
                };
                if (!valid) throw new InvalidOperationException("Referencia documental desconhecida: " + target);
            }
        }
        bool KnownCrud(string id) => migration.Entitys.Where(e => !e.IsInternal).Any(e =>
            id == $"{application}.HTTP.POST./yapi/{e.EntityName}/Read{e.EntityName}"
            || id == $"{application}.HTTP.POST./yapi/{e.EntityName}/Post{e.EntityName}"
            || id == $"{application}.HTTP.PUT./yapi/{e.EntityName}/Put{e.EntityName}"
            || id == $"{application}.HTTP.DELETE./yapi/{e.EntityName}/Delete{e.EntityName}");
    }
}
