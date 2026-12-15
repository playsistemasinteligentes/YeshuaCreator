using System.Text.Json.Nodes;
using Migration.Dominio.Schemas.CQRS;

namespace Dominio.Schemas.CQRS;

internal static class DocumentacaoProjection
{
    internal static string Create(Dominio.Migration.MigrationBase migration, string application)
    {
        var scope = DocumentacaoExportacao.Current;
        if (scope is null) return "{\"operations\":{},\"entities\":{}}";
        var operations = new JsonObject(); var entities = new JsonObject(); var elements = new JsonObject();
        foreach (var entity in migration.Entitys.OrderBy(e => e.EntityName, StringComparer.Ordinal))
        {
            var fields = new JsonObject();
            foreach (var field in entity.AddColumns.OrderBy(f => f.Name, StringComparer.Ordinal))
            {
                var document = scope?.Read(field)[""]?.DeepClone() as JsonObject ?? new JsonObject();
                if (!document.ContainsKey("description") && !string.IsNullOrWhiteSpace(field.Description)) document["description"] = field.Description;
                document["provenance"] = document.ContainsKey("documentationSource") ? "authored-dsl" : "generated-field";
                if (!document.ContainsKey("description")) document["description"] = field.Name + " de " + entity.EntityName;
                if (!document.ContainsKey("behavior") && field.IsFK) document["behavior"] = "Referência a " + field.FkEntityName + "." + field.ColumnReference + "; use o identificador retornado pelo cadastro relacionado.";
                document["storage"] = new JsonObject { ["notNull"] = field.IsNotNull, ["identity"] = field.AutoIncremento,
                    ["immutable"] = field.IsImmutable, ["backend"] = field.IsBackEndField };
                if (field.getCsharpType() == "string" && field.Length > 0)
                    document["constraints"] = new JsonObject { ["maxLength"] = (int)field.Length };
                if (field.Enum?.Count > 0)
                    document["options"] = new JsonArray(field.Enum.OrderBy(p => p.Key).Select(p => (JsonNode)new JsonObject { ["id"] = p.Key, ["description"] = p.Value }).ToArray());
                Target(document, "field", FieldId(entity.EntityName, field.Name), field.Name, EntityId(entity.EntityName), entity.IsInternal || entity.IsExcludedFromAgents);
                if (field.IsFK) Relation(document, "foreignKey", FieldId(field.FkEntityName, field.ColumnReference));
                fields[field.Name] = document;
            }
            var own = scope?.Read(entity)[""]?.DeepClone() as JsonObject ?? new JsonObject();
            if (!own.ContainsKey("description") && !string.IsNullOrWhiteSpace(entity.EntityDescription)) own["description"] = entity.EntityDescription;
            if (!own.ContainsKey("description")) own["description"] = entity.EntityName;
            own["provenance"] = own.ContainsKey("documentationSource") ? "authored-dsl" : "generated-entity";
            if (!own.ContainsKey("behavior")) own["behavior"] = "Cadastro " + entity.EntityName + ". Consulte seus campos, referências e operações. A API aplica o contexto e os acessos do usuário; a descoberta não concede execução.";
            Target(own, "entity", EntityId(entity.EntityName), entity.EntityName, null, entity.IsInternal || entity.IsExcludedFromAgents);
            foreach (var field in entity.AddColumns.OrderBy(f => f.Name, StringComparer.Ordinal)) Relation(own, "contains", FieldId(entity.EntityName, field.Name));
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
            var own = scope?.OperationDocuments()[id]?.DeepClone() as JsonObject ?? source[""]?.DeepClone() as JsonObject ?? new JsonObject();
            if (!own.ContainsKey("description") && !string.IsNullOrWhiteSpace(command.Description)) own["description"] = command.Description;
            Target(own, "operation", OperationId(id), command.Name.SourceType(), null, command.IsExcludedFromAgents);
            foreach (var (direction, parameters) in new[] { ("input", fields), ("output", outputs) })
            foreach (var parameter in parameters)
            {
                var parameterId = OperationId(id) + "/" + direction + "/" + Uri.EscapeDataString(parameter.Key);
                Target(parameter.Value!.AsObject(), "parameter", parameterId, parameter.Key, OperationId(id), command.IsExcludedFromAgents);
                parameter.Value["element"]!["direction"] = direction;
                Relation(own, "contains", parameterId);
            }
            operations[id] = new JsonObject { ["documentation"] = own, ["input"] = fields, ["output"] = outputs };
        }
        foreach (var entry in scope.OperationDocuments())
        {
            if (entry.Key == "@application") continue;
            var id = entry.Key.StartsWith("HTTP.", StringComparison.Ordinal) ? application + "." + entry.Key : entry.Key;
            if (operations.ContainsKey(id)) continue;
            var own = entry.Value!.DeepClone().AsObject();
            Target(own, "operation", OperationId(id), id, null, false);
            operations[id] = new JsonObject { ["documentation"] = own, ["input"] = new JsonObject(), ["output"] = new JsonObject() };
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
        // One registry of typed elements; links never depend on a helper's spelling or text search.
        foreach (var entity in entities)
        {
            Register(entity.Value!["documentation"]!.AsObject());
            foreach (var field in entity.Value["fields"]!.AsObject()) Register(field.Value!.AsObject());
        }
        foreach (var operation in operations)
        {
            Register(operation.Value!["documentation"]!.AsObject());
            foreach (var direction in new[] { "input", "output" })
            foreach (var field in operation.Value[direction]!.AsObject()) Register(field.Value!.AsObject());
        }
        if (scope.OperationDocuments()["@application"] is JsonObject overview)
        {
            var own = overview.DeepClone().AsObject();
            Target(own, "application", application + "/application", application, null, false);
            Validate(own); Register(own);
        }
        return new JsonObject { ["operations"] = operations, ["entities"] = entities, ["elements"] = elements }.ToJsonString();

        string EntityId(string name) => application + "/entity/" + Uri.EscapeDataString(name);
        string FieldId(string entity, string field) => EntityId(entity) + "/field/" + Uri.EscapeDataString(field);
        string OperationId(string id) => application + "/operation/" + Uri.EscapeDataString(id);
        void Target(JsonObject document, string kind, string id, string name, string? parent, bool hidden)
        {
            document["element"] = new JsonObject { ["id"] = id, ["application"] = application, ["kind"] = kind, ["name"] = name, ["parent"] = parent, ["hidden"] = hidden };
            if (parent is not null) Relation(document, "belongsTo", parent);
        }
        void Relation(JsonObject document, string kind, string target)
        {
            var relations = document["relations"] as JsonArray ?? new JsonArray();
            if (relations.Parent is null) document["relations"] = relations;
            relations.Add(new JsonObject { ["kind"] = kind, ["target"] = target });
        }
        void Register(JsonObject document)
        {
            if (document["references"] is JsonArray references)
            foreach (var reference in references)
            {
                var value = reference!["target"]!.GetValue<string>();
                var target = reference["kind"]!.GetValue<string>() switch
                {
                    "entity" => EntityId(value),
                    "field" => FieldId(value[..value.LastIndexOf('.')], value[(value.LastIndexOf('.') + 1)..]),
                    "parameter" => ParameterTarget(value),
                    _ => OperationId(value)
                };
                Relation(document, "references", target);
            }
            elements[document["element"]!["id"]!.GetValue<string>()] = document.DeepClone();
        }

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
                    "parameter" => elements.ContainsKey(ParameterTarget(target)) || KnownParameter(target),
                    _ => false
                };
                if (!valid) throw new InvalidOperationException("Referencia documental desconhecida: " + target);
            }
        }
        string ParameterTarget(string target)
        {
            var direction = target.Contains("/input/", StringComparison.Ordinal) ? "input" : "output";
            var marker = "/" + direction + "/";
            var index = target.LastIndexOf(marker, StringComparison.Ordinal);
            if (index < 1) throw new InvalidOperationException("Referencia de parametro invalida: " + target);
            return OperationId(target[..index]) + marker + Uri.EscapeDataString(target[(index + marker.Length)..]);
        }
        bool KnownParameter(string target)
        {
            var direction = target.Contains("/input/", StringComparison.Ordinal) ? "input" : "output";
            var marker = "/" + direction + "/";
            var index = target.LastIndexOf(marker, StringComparison.Ordinal);
            return index > 0 && operations[target[..index]]?[direction] is JsonObject parameters && parameters.ContainsKey(target[(index + marker.Length)..]);
        }
        bool KnownCrud(string id) => migration.Entitys.Where(e => !e.IsInternal).Any(e =>
            id == $"{application}.HTTP.POST./yapi/{e.EntityName}/Read{e.EntityName}"
            || id == $"{application}.HTTP.POST./yapi/{e.EntityName}/Post{e.EntityName}"
            || id == $"{application}.HTTP.PUT./yapi/{e.EntityName}/Put{e.EntityName}"
            || id == $"{application}.HTTP.DELETE./yapi/{e.EntityName}/Delete{e.EntityName}");
    }
}
