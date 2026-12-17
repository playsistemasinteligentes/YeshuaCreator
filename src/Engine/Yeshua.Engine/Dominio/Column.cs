using Migration.Dominio.Schemas.CQRS;
using System.Collections.Generic;
using System.Data.Common;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Dominio
{
    public class Column
    {
        public Column(string columnName, string description, Entity entity, string helper = "")
        {
            this.Name = columnName;
            this.Description = description;
            this.Entity = entity;
            this.IsNotNull = false;
            this.Helper = helper;
            if (CQRSParam.I.ColumnsDescriptions.Contains(columnName.ToLower()))
                this.DisplayFK = true;
        }
        public Column(string columnName)
        {
            this.Name = columnName;
        }

        public Entity Entity { get; set; }
        public bool AutoIncremento { get; set; }
        public Dictionary<int, string> Enum { get; set; }
        public string Name { get; private set; }
        public string Description { get; set; }
        private string Type { get; set; }

        public float Length { get; set; }
        public float Precision { get; set; }
        public bool IsKey { get; set; }
        public bool IsFK { get; private set; }
        public bool DisplayFK { get; set; }
        public string FkEntityName;
        private bool IsMemo { get; set; } = false;

        public Entity EntityFK { get; set; }
        public bool IsNotNull { get; private set; }
        public string Helper { get; }


        public string ColumnReference { get; private set; }
        public bool required { get; internal set; }
        public bool IsUserEncryptedField { get; private set; }
        public bool IsPassword { get; private set; }
        public OperationalDataClassification? OperationalClassification { get; private set; }
        public bool IsValueDefault { get; set; } = false;
        public string ValueDefault { get; internal set; }
        public bool IsImmutable { get; private set; }
        public string GlobalIdentityAuthority { get; private set; } = string.Empty;
        public bool IsGlobalIdentity => !string.IsNullOrWhiteSpace(GlobalIdentityAuthority);
        public bool IsGlobalIdentityAuthority(string applicationName) =>
            IsGlobalIdentity &&
            string.Equals(
                GlobalIdentityAuthority,
                applicationName,
                StringComparison.OrdinalIgnoreCase);
        public bool IsExecutionContextBound =>
            IsValueDefault &&
            ValueDefault?.StartsWith("#_executionContext.", StringComparison.Ordinal) == true;

        public bool IsProcessingScope =>
            Name.Equals("ProcessingScope", StringComparison.OrdinalIgnoreCase);
        public bool FrontEdit { get; set; } = true;
        public bool FrontVisibol { get; set; } = true;
        public bool WhereCanTakeOff { get; set; } = false;
        public bool IsBackEndField { get; set; } = false;
        // Dados internos volumosos sao consultados explicitamente pelo repository do caso de uso.
        public bool ReadOnDemand { get; set; }
        public bool WhereNeedBe { get; set; } = false;
        public string WhereValueDefault { get; private set; } = string.Empty;
        public string DisplayGroup { get; set; } = "Geral";
        public string LegacyColumnName { get; private set; } = string.Empty;
        public string LegacyColumnType { get; private set; } = string.Empty;
        public string LegacyConversion { get; private set; } = string.Empty;
        public bool HasLegacyColumn => !string.IsNullOrWhiteSpace(LegacyColumnName);
        public bool IsRelationTab { get; private set; }
        public string RelationTabName { get; private set; } = string.Empty;
        public string RelationTabTitle { get; private set; } = string.Empty;

        public List<string> NotAplicableStandardFieldToEntity { get; private set; } = new List<string>();
        public string ClausesWhere { get; private set; } = "";

        public Entity Int()
        {
            Type = "int";
            return this.Entity;
        }
        public Entity Long()
        {
            Type = "long";
            return this.Entity;
        }
        public Entity SetGroup(string value)
        {
            DisplayGroup = value;
            return this.Entity;
        }
        public Entity Varchar(int length, bool isMemo)
        {
            this.IsMemo = isMemo;
            this.Type = "varchar";
            this.Length = length;
            return this.Entity;
        }
        public Entity VarcharMax(bool isMemo = true)
        {
            this.IsMemo = isMemo;
            this.Type = "varchar";
            this.Length = -1;
            return this.Entity;
        }
        public Entity Float()
        {
            Type = "float";
            return this.Entity;
        }

        public Entity DateTime()
        {
            Type = "datetime";
            return this.Entity;
        }

        public Entity Incremento()
        {
            this.Type ??= "int";
            AutoIncremento = true;
            return this.Entity;
        }
        public Entity Enumerable(int codigo, string descricao)
        {
            this.Type = "int";
            this.Enum ??= new Dictionary<int, string>();
            this.Enum.Add(codigo, descricao);
            return this.Entity;
        }
        public Entity Key()
        {
            this.IsKey = true;
            this.DisplayFK = true;
            return this.Entity;
        }


        public Entity Decimal(int length, int precision)
        {
            Type = "decimal";
            this.Length = length;
            this.Precision = precision;
            return this.Entity;
        }

        internal string getCsharpType(bool nulableTag = false, bool search = false)
        {
            string nulable = ((nulableTag && !this.IsNotNull) || search) ? "?" : "";
            switch (this.Type)
            {
                case "int":
                    return "int" + nulable;
                case "varchar":
                    return "string" + nulable;
                case "datetime":
                    return "DateTime" + nulable;
                case "float":
                    return "Float" + nulable;
                case "decimal":
                    return "Decimal" + nulable;
                case "bool":
                    return "bool" + nulable;
                case "long":
                    return "long" + nulable;

                default:
                    throw new ArgumentException("Tipo SQL desconhecido: " + this.Type);
            }
        }

        internal string getFrontType(bool nulableTag = false)
        {
            if (this.Enum != null && this.Enum.Count > 0)
                return "enum";

            switch (this.Type)
            {
                case "int":
                    return "int" + (nulableTag && !this.IsNotNull ? "?" : "");
                case "bool":
                    return "bool" + (nulableTag && !this.IsNotNull ? "?" : "");
                case "varchar":
                    {
                        if (this.Length > 2000)
                            return "memo";

                        if (this.IsMemo)
                            return "memo";

                        return "string";
                    }
                case "datetime":
                    return "DateTime";
                case "float":
                    return "Float" + (nulableTag && this.IsNotNull ? "?" : "");
                case "decimal":
                    return "Decimal" + (nulableTag && this.IsNotNull ? "?" : "");
                case "long":
                    return "long" + (nulableTag && !this.IsNotNull ? "?" : "");

                default:
                    throw new ArgumentException("Tipo SQL desconhecido: " + this.Type);
            }
        }


        internal string getParameterConstructor()
        {
            return this.Name.ToLower();
        }

        internal string GetSqlType()
        {
            return this.Type;
        }

        public Entity FK(string entityName, string columnReference)
        {
            this.IsFK = true;
            this.FkEntityName = entityName;
            this.ColumnReference = columnReference;
            return this.Entity;
        }

        public Entity RelationTab(string title)
        {
            return RelationTab(title, title);
        }

        public Entity RelationTab(string name, string title)
        {
            this.IsRelationTab = true;
            this.RelationTabName = name;
            this.RelationTabTitle = string.IsNullOrWhiteSpace(title) ? name : title;
            return this.Entity;
        }


        internal Entity NotNull()
        {
            this.IsNotNull = true;
            return this.Entity;
        }

        internal Entity Password()
        {
            this.IsPassword = true;
            return this.Entity;
        }
        internal Entity UserEncryptedField()
        {
            this.IsUserEncryptedField = true;
            return this.Entity;
        }

        internal Entity ClassifyOperationalData(OperationalDataClassification classification)
        {
            OperationalClassification = classification;
            return Entity;
        }

        public Entity Boolean()
        {
            Type = "bool";
            return this.Entity;
        }

        public Entity DefaultValue(string value)
        {
            this.ValueDefault = value;
            this.IsValueDefault = true;
            return this.Entity;
        }
        public Entity Immutable()
        {
            IsImmutable = true;
            return Entity;
        }
        public Entity GlobalIdentity(string authority)
        {
            if (string.IsNullOrWhiteSpace(authority))
                throw new ArgumentException("A autoridade da identidade global deve ser informada.", nameof(authority));

            GlobalIdentityAuthority = authority.Trim();
            IsImmutable = true;
            IsNotNull = true;
            AutoIncremento = false;
            FrontEdit = false;
            FrontVisibol = false;
            return Entity;
        }
        public Entity EditFront(bool value)
        {
            this.FrontEdit = value;
            return this.Entity;
        }



        public Column DeepCopy(Entity entity)
        {
            var copy = new Column(this.Name, this.Description, entity, this.Helper)
            {
                AutoIncremento = this.AutoIncremento,
                DisplayFK = this.DisplayFK,
                FkEntityName = this.FkEntityName,
                EntityFK = this.EntityFK, // Se precisar de DeepCopy de Entity também, clone aqui
                IsNotNull = this.IsNotNull,
                required = this.required,
                IsBackEndField = this.IsBackEndField,
                WhereNeedBe = this.WhereNeedBe,
                WhereValueDefault = this.WhereValueDefault,
                IsUserEncryptedField = this.IsUserEncryptedField,
                IsPassword = this.IsPassword,
                OperationalClassification = this.OperationalClassification,
                IsValueDefault = this.IsValueDefault,
                ValueDefault = this.ValueDefault,
                IsImmutable = this.IsImmutable,
                GlobalIdentityAuthority = this.GlobalIdentityAuthority,
                IsFK = this.IsFK,
                IsKey = this.IsKey,
                ColumnReference = this.ColumnReference,
                Length = this.Length,
                Precision = this.Precision,
                FrontVisibol = this.FrontVisibol,
                LegacyColumnName = this.LegacyColumnName,
                LegacyColumnType = this.LegacyColumnType,
                LegacyConversion = this.LegacyConversion,
                IsRelationTab = this.IsRelationTab,
                RelationTabName = this.RelationTabName,
                RelationTabTitle = this.RelationTabTitle,
                DisplayGroup = this.DisplayGroup
            };

            if (this.Enum != null)
            {
                copy.Enum = new Dictionary<int, string>(this.Enum);
            }

            // Copia manual do tipo SQL (propriedade privada)
            typeof(Column)
                .GetProperty("Type", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(copy, this.GetSqlType());

            DocumentacaoExportacao.Copy(this, copy);
            return copy;
        }

        internal Entity VisivelFront(bool value)
        {
            this.FrontVisibol = value;
            return this.Entity;
        }

        internal Entity CanTakeOffWhere()
        {
            this.WhereCanTakeOff = true;
            return this.Entity;
        }

        internal Entity NeedBeWhere()
        {
            this.WhereNeedBe = true;
            return this.Entity;
        }

        internal Entity NeedBeWhere(string defaultValue)
        {
            if (string.IsNullOrWhiteSpace(defaultValue))
                throw new ArgumentException("O valor padrao do filtro obrigatorio deve ser informado.", nameof(defaultValue));

            this.WhereNeedBe = true;
            this.WhereValueDefault = defaultValue;
            return this.Entity;
        }

        internal Entity NotAplicableEntityToStandardField(string entidade)
        {
            this.NotAplicableStandardFieldToEntity.Add(entidade);
            return this.Entity;
        }

        internal Entity WhereClauses(string whereClauses)
        {
            this.ClausesWhere = whereClauses;
            return this.Entity;
        }

        internal Entity LegacyColumn(string legacyColumnName, string legacyColumnType = "", string legacyConversion = "")
        {
            this.LegacyColumnName = legacyColumnName;
            this.LegacyColumnType = legacyColumnType;
            this.LegacyConversion = legacyConversion;
            return this.Entity;
        }

    }
}
