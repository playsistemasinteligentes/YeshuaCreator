using Migration.Dominio;
using Migration.Dominio.Schemas.CQRS;
using System.Data.Common;
using System.Text;
using System.Threading.Channels;

namespace Dominio.Schemas.CQRS
{
    public class SourceCodeInfraestructureQueryWriteMigration : SourceCodeBase
    {
        private readonly Entity _entity;
        private readonly bool _isInterface;
        private bool RequiresTenantScope => _entity.IsSharedConfiguration || _entity.AddColumns.Any(c => c.EntityFK?.IsSharedConfiguration == true);
        private readonly string _applicationName;
        public SourceCodeInfraestructureQueryWriteMigration(
            Entity entity,
            bool isInterface,
            string applicationName)
            : base()
        {
            _entity = entity;
            _isInterface = isInterface;
            _applicationName = applicationName;
        }

        protected override StringBuilder GenerateCode()
        {
            var sb = new StringBuilder();
            if (_isInterface)
            {
                sb.AppendLine($"using Shered.DB;");
                sb.AppendLine($"using {CQRSParam.I.NameSpaceiEntitys};");

                sb.AppendLine($"namespace {CQRSParam.I.NameSpaceIQueryWrite}");
                sb.AppendLine("{");
                sb.AppendLine();
                sb.AppendLine($"    public interface I{_entity.EntityName}QueryWrite ");
                sb.AppendLine("     {");
                sb.AppendLine($"        public QueryModel Inserir{_entity.EntityName}Query(I{_entity.EntityName}Entity {_entity.EntityName});");

                // update 
                sb.AppendLine($"        public QueryModel Update{_entity.EntityName}Query(I{_entity.EntityName}Entity {_entity.EntityName});");

                var keys = _entity.AddColumns.Where(x => x.IsKey && !x.IsBackEndField).ToList();
                var methodParamsKeys = string.Join(", ", keys.Select(k => $"{k.getCsharpType()} {k.Name.ToLower()}"));

                // UPDATE por coluna (leve + unificado)
                foreach (var column in _entity.AddColumns.Where(x => !x.IsKey && !x.IsBackEndField && !x.IsProcessingScope))
                {
                    var type = column.getCsharpType();

                    sb.AppendLine($"        QueryModel Update{column.Name}({methodParamsKeys}, {type} value);");
                }


                //delete 
                sb.AppendLine($"        public QueryModel Delete{_entity.EntityName}Query(I{_entity.EntityName}Entity {_entity.EntityName});");

                var globalIdentity = _entity.AddColumns.FirstOrDefault(
                    x => x.IsGlobalIdentityAuthority(_applicationName));
                if (globalIdentity != null)
                    sb.AppendLine("        public QueryModel NextGlobalIdQuery();");

                sb.AppendLine("    }");
                sb.AppendLine("}");
            }
            else
            {
                sb.AppendLine($"using {CQRSParam.I.NameSpaceEntitys};");
                sb.AppendLine("using Shered.DB;");
                sb.AppendLine($"using {CQRSParam.I.NameSpaceCommandWrite};");
                sb.AppendLine($"using {CQRSParam.I.NameSpaceIQueryWrite};");
                sb.AppendLine($"using {CQRSParam.I.NameSpaceIterfaceAplicationServices};");

                sb.AppendLine("using System;");
                sb.AppendLine("using System.Collections.Generic;");
                sb.AppendLine("using System.Linq;");
                sb.AppendLine("using System.Text;");
                sb.AppendLine("using System.Threading.Tasks;");
                sb.AppendLine();
                sb.AppendLine($"namespace {CQRSParam.I.NameSpaceQueryWrite}");
                sb.AppendLine("{");
                sb.AppendLine($"    public class {_entity.EntityName}QueryWrite : QueryBase, I{_entity.EntityName}QueryWrite");
                sb.AppendLine("    {");

                sb.AppendLine($"        protected readonly IExecutionContext _executionContext;");

                sb.AppendLine($"        public {_entity.EntityName}QueryWrite(IExecutionContext executionContext)");
                sb.AppendLine("        {");
                sb.AppendLine($"            _executionContext = executionContext;");
                sb.AppendLine("        }");

                sb.AppendLine($"        public QueryModel Inserir{_entity.EntityName}Query(I{_entity.EntityName}Entity {_entity.EntityName})");
                sb.AppendLine("        {");

                var tableName = SqlIdentifier(_entity.EntityName);
                var ownerScope = StandardConfiguration.WriteScope("TenantID", "@__OwnerTenant");
                if (RequiresTenantScope)
                    sb.AppendLine($"            if (_executionContext.TenantID <= 0) throw new InvalidOperationException(\"Tenant inválido.\");");
                var columnsString = string.Join(", ", _entity.AddColumns.Where(x => !x.AutoIncremento).Select(x => SqlIdentifier(x.Name)));
                var parametersString = string.Join(", ", _entity.AddColumns.Where(x => !x.AutoIncremento).Select(c => $"@{c.Name}"));

                var incremento = _entity.AddColumns.Where(x => x.AutoIncremento).FirstOrDefault();
                if (incremento != null)
                    sb.AppendLine($"            this.Query = $@\" INSERT INTO {tableName} ({columnsString}) OUTPUT INSERTED.{SqlIdentifier(incremento.Name)} VALUES({parametersString}) \";");
                else
                    sb.AppendLine($"            this.Query = $@\" INSERT INTO {tableName} ({columnsString}) VALUES({parametersString}) \";");

                if (RequiresTenantScope)
                    sb.AppendLine($"            this.Query = \"IF EXISTS(SELECT 1 FROM yTenant WHERE Id=@TenantID AND SystemRole='{StandardConfiguration.TenantRole}') THROW 51000, 'Padrões só podem ser alterados por migration.', 1; \" + this.Query;");

                AppendSharedReferenceGuards(sb, _entity.AddColumns);
                // Adiciona parâmetros
                if (RequiresTenantScope)
                    sb.AppendLine("            this.Query += \"; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;\";");
                sb.AppendLine("            this.Parameters = new");
                sb.AppendLine("            {");
                if (RequiresTenantScope) sb.AppendLine("                __OwnerTenant = _executionContext.TenantID,");
                foreach (var column in _entity.AddColumns.Where(x => !x.AutoIncremento))
                    if (column.IsExecutionContextBound)
                        sb.AppendLine($"                {column.Name} = {column.ValueDefault[1..]},");
                    else if (column.IsBackEndField && column.ValueDefault == "#null")
                        sb.AppendLine($"                {column.Name} = (string)null,");
                    else if (column.IsImmutable)
                        sb.AppendLine($"                {column.Name} = {_entity.EntityName}.{column.Name},");
                    else if (column.IsValueDefault)
                    {
                        if (string.Equals(column.ValueDefault, "#null", StringComparison.Ordinal))
                            sb.AppendLine($"                {column.Name} = {_entity.EntityName}.{column.Name},");
                        else if (column.ValueDefault.StartsWith("#"))
                            sb.AppendLine($"                {column.Name} = {(column.ValueDefault.Substring(1))},");
                        else
                            sb.AppendLine($"                {column.Name} = {(column.ValueDefault == "''" ? "\"\"" : column.ValueDefault)},");
                    }
                    else
                        sb.AppendLine($"                {column.Name} = {_entity.EntityName}.{column.Name},");

                sb.AppendLine("            };");
                sb.AppendLine("            return new QueryModel(this.Query, this.Parameters);");
                sb.AppendLine("        }");

                var globalIdentity = _entity.AddColumns.FirstOrDefault(
                    x => x.IsGlobalIdentityAuthority(_applicationName));
                if (globalIdentity != null)
                {
                    var sequenceName = $"{_entity.EntityName}{globalIdentity.Name}GlobalSequence";
                    sb.AppendLine();
                    sb.AppendLine("        public QueryModel NextGlobalIdQuery()");
                    sb.AppendLine("        {");
                    sb.AppendLine($"            return new QueryModel(\"SELECT NEXT VALUE FOR {SqlIdentifier(sequenceName)};\", null);");
                    sb.AppendLine("        }");
                }

                // update 
                sb.AppendLine($"        public QueryModel Update{_entity.EntityName}Query(I{_entity.EntityName}Entity {_entity.EntityName})");
                sb.AppendLine("        {");


                parametersString = string.Join(", ", _entity.AddColumns.Where(x => !x.IsKey && !x.IsImmutable && !x.IsBackEndField && x.Name != "Deleted" && x.Name != "TenantID").Select(c => $"{SqlIdentifier(c.Name)} = @{c.Name}"));
                var parametersWhere = string.Join(" AND ", _entity.AddColumns.Where(x => x.IsKey && !x.IsBackEndField).Select(c => $"{SqlIdentifier(c.Name)} = @{c.Name}"));
                if (RequiresTenantScope) parametersWhere += " AND " + ownerScope;
                sb.AppendLine($"            this.Query = $@\" UPDATE {tableName} SET {parametersString} WHERE {parametersWhere} \";");
                AppendSharedReferenceGuards(sb, _entity.AddColumns.Where(c => !c.IsImmutable && !c.IsBackEndField));

                if (RequiresTenantScope)
                    sb.AppendLine("            this.Query += \"; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;\";");
                sb.AppendLine("            this.Parameters = new");
                sb.AppendLine("            {");
                if (RequiresTenantScope) sb.AppendLine("                __OwnerTenant = _executionContext.TenantID,");

                // debito   incluir beckend fiel
                foreach (var column in _entity.AddColumns.Where(x => !x.IsKey && !x.IsImmutable && !x.IsBackEndField && x.Name != "Deleted" && x.Name != "TenantID"))
                {
                    if (column.Name == "UserId")
                        sb.AppendLine($"                {column.Name} = _executionContext.UserId,");
                    else
                        sb.AppendLine($"                {column.Name} = {_entity.EntityName}.{column.Name},");
                }
                foreach (var column in _entity.AddColumns.Where(x => x.IsKey))
                    sb.AppendLine($"                {column.Name} = {_entity.EntityName}.{column.Name},");
                sb.AppendLine("            };");
                sb.AppendLine("            return new QueryModel(this.Query, this.Parameters);");
                sb.AppendLine("        }");


                var keys = _entity.AddColumns.Where(x => x.IsKey && !x.IsBackEndField).ToList();
                var methodParamsKeys = string.Join(", ", keys.Select(k => $"{k.getCsharpType()} {k.Name.ToLower()}"));
                var whereClause = string.Join(" AND ", keys.Select(k => $"{SqlIdentifier(k.Name)} = @{k.Name}"));

                foreach (var column in _entity.AddColumns.Where(x => !x.IsKey && !x.IsBackEndField && !x.IsProcessingScope))
                {
                    var columnType = column.getCsharpType();
                    sb.AppendLine($"        public QueryModel Update{column.Name}({methodParamsKeys}, {columnType} value)");

                    sb.AppendLine("        {");
                    //parametersWhere = string.Join(", ", _entity.AddColumns.Where(x => x.IsKey && !x.IsBackEndField).Select(c => $"{c.Name} = @{c.Name}"));
                    parametersWhere = whereClause;
                    if (RequiresTenantScope) parametersWhere += " AND " + ownerScope + (column.Name == "TenantID" ? " AND @TenantID=@__OwnerTenant" : "");
                    sb.AppendLine($"            this.Query = $@\" UPDATE {tableName} SET {SqlIdentifier(column.Name)} = @{column.Name} WHERE {parametersWhere} \";");
                    AppendSharedReferenceGuards(sb, new[] { column });

                    if (RequiresTenantScope)
                    sb.AppendLine("            this.Query += \"; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;\";");
                sb.AppendLine("            this.Parameters = new");
                    sb.AppendLine("            {");
                if (RequiresTenantScope) sb.AppendLine("                __OwnerTenant = _executionContext.TenantID,");
                    //sb.AppendLine($"                {column.Name} = entity.{column.Name},");
                    sb.AppendLine($"                {column.Name} = value,");

                    //foreach (var col in _entity.AddColumns.Where(x => x.IsKey))
                    //    sb.AppendLine($"                {col.Name} = entity.{col.Name},");

                    foreach (var key in keys)
                        sb.AppendLine($"                {key.Name} = {key.Name.ToLower()},");

                    sb.AppendLine("            };");
                    sb.AppendLine("            return new QueryModel(this.Query, this.Parameters);");
                    sb.AppendLine("        }");
                }



                //delete 
                sb.AppendLine($"        public QueryModel Delete{_entity.EntityName}Query(I{_entity.EntityName}Entity {_entity.EntityName})");
                sb.AppendLine("        {");

                parametersString = string.Join(" AND ", _entity.AddColumns.Where(x => x.IsKey && !x.IsBackEndField).Select(c => $"{SqlIdentifier(c.Name)} = @{c.Name}"));
                if (RequiresTenantScope) parametersString += " AND " + ownerScope;
                sb.AppendLine($"            this.Query = $@\" DELETE FROM {tableName} WHERE {parametersString} \";");
                // debito incluir isbackendfield where 
                if (RequiresTenantScope)
                    sb.AppendLine("            this.Query += \"; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;\";");
                sb.AppendLine("            this.Parameters = new");
                sb.AppendLine("            {");
                if (RequiresTenantScope) sb.AppendLine("                __OwnerTenant = _executionContext.TenantID,");
                foreach (var column in _entity.AddColumns.Where(x => x.IsKey))
                    sb.AppendLine($"                {column.Name} = {_entity.EntityName}.{column.Name},");
                sb.AppendLine("            };");
                sb.AppendLine("            return new QueryModel(this.Query, this.Parameters);");
                sb.AppendLine("        }");


                sb.AppendLine("    }");
                sb.AppendLine("}");
            }
            return sb;
        }
        protected override StringBuilder GenerateCustonCode()
        {
            return new StringBuilder();
        }

        private static void AppendSharedReferenceGuards(StringBuilder sb, IEnumerable<Column> columns)
        {
            foreach (var column in columns.Where(c => c.EntityFK?.IsSharedConfiguration == true))
            {
                var target = SqlIdentifier(column.FkEntityName);
                var key = SqlIdentifier(column.ColumnReference);
                var scope = StandardConfiguration.ReadScope("r.TenantID", "@__OwnerTenant");
                sb.AppendLine($"            this.Query = \"IF @{column.Name} IS NOT NULL AND NOT EXISTS(SELECT 1 FROM {target} r WHERE r.{key}=@{column.Name} AND r.Deleted=0 AND {scope}) THROW 51000, 'Referência indisponível para este tenant.', 1; \" + this.Query;");
            }
        }

        private static string SqlIdentifier(string name)
        {
            return string.Join(".", name.Split('.').Select(part => $"[{part.Replace("]", "]]")}]"));
        }
    }
}
