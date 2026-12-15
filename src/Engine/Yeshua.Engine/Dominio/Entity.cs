using Dominio.Migration;
using Dominio.TiposPrimitivos;
using Migration.Dominio;
using static Dapper.SqlMapper;

namespace Dominio
{
    public class Entity
    {
        public string EntityName { get; private set; }
        public string EntityDescription { get; private set; }
        public List<Column> AddColumns = new List<Column>();
        public List<Index> AddIndexs = new List<Index>();
        public List<Column> DropColumns = new List<Column>();
        public List<Column> AlterColumns = new List<Column>();
        public List<string> GPTFunction = new List<string>();
        public List<string> IndexDB = new List<string>();
        public List<Module> AddModules = new List<Module>();
        public List<IMigrationQueryDefinition> Queries { get; } = new List<IMigrationQueryDefinition>();
        public List<EntityCustomTab> CustomTabs { get; } = new List<EntityCustomTab>();
        public string LegacySourceName { get; private set; } = string.Empty;
        public bool HasLegacySource => !string.IsNullOrWhiteSpace(LegacySourceName);
        public string ViewSourceName { get; private set; } = string.Empty;
        public bool IsFromView => !string.IsNullOrWhiteSpace(ViewSourceName);
        public bool IsGlobal { get; private set; }
        public bool IsSharedConfiguration { get; private set; }
        public Entity SharedConfiguration()
        {
            if (IsGlobal) throw new InvalidOperationException("Configuração compartilhada deve pertencer a um tenant.");
            IsSharedConfiguration = true;
            if (create && !AddColumns.Any(c => c.Name == "StandardKey"))
            {
                AddColumn("StandardKey", "Chave do padrão").Varchar(100).DefaultValue("#null")
                    .Immutable().EditFront(false).VisivelFront(false);
                AddColumns.Last().IsBackEndField = true;
            }
            return this;
        }
        public EntityUseCaseOwner? InternalOwner { get; private set; }
        public bool IsInternal => InternalOwner is not null;
        public bool IsExcludedFromAgents { get; private set; }
        public Entity ExcludeFromAgents() { IsExcludedFromAgents = true; return this; }
        public bool CanCreate => true;
        public bool CanUpdate => true;
        public bool CanDelete => true;

        public bool create { get; set; }
        public int StatusColuns { get; set; }

        public Entity(string entityName)
        {
            this.EntityName = entityName;
        }

        public Entity(string entityName, string entityDescription) : this(entityName)
        {
            this.EntityDescription = entityDescription;
        }

        public Entity SetDescription(string entityDescription)
        {
            EntityDescription = entityDescription;
            return this;
        }

        private string Name { get; set; }
        private string Description { get; set; }
        public bool CachedTable { get; set; } = false;

        public Entity AddColumn(string columnName)
        {
            var col = new Column(columnName, Descricao.normalise(columnName), this);
            AddColumns.Add(col);
            return this;
        }
        public Entity AddModule(Module module)
        {
            AddModules.Add(module);
            return this;
        }

        public Entity Cached()
        {
            this.CachedTable = true;
            return this;
        }

        public Entity LegacySource(string sourceName)
        {
            this.LegacySourceName = sourceName;
            return this;
        }

        public Entity FromView(string viewName)
        {
            this.ViewSourceName = viewName;
            return this;
        }

        internal void CopyMetadataFrom(Entity entity)
        {
            DocumentacaoExportacao.Copy(entity, this);
            if (!ReferenceEquals(this, entity))
            {
                foreach (var query in entity.Queries)
                {
                    Queries.RemoveAll(existing => existing.Name == query.Name);
                    Queries.Add(query);
                }
            }
            if (entity.IsExcludedFromAgents)
                ExcludeFromAgents();
            if (entity.IsGlobal)
                Global();
            if (entity.IsSharedConfiguration)
                SharedConfiguration();
            if (entity.InternalOwner is { } owner)
                InternalToUseCase(owner.Group, owner.SubGroup, owner.Command);

            if (entity.HasLegacySource)
                LegacySource(entity.LegacySourceName);

            if (entity.IsFromView)
                FromView(entity.ViewSourceName);

            foreach (var customTab in entity.CustomTabs)
            {
                CustomTab(customTab.Name, customTab.Title)
                    .UseCase(customTab.UseCaseName)
                    .FrontComponent(customTab.FrontComponentName);
            }
        }

        public EntityCustomTab CustomTab(string name, string title = "")
        {
            var tab = new EntityCustomTab(this, name, title);
            CustomTabs.Add(tab);
            return tab;
        }

        public Entity Global()
        {
            IsGlobal = true;
            return this;
        }

        public Entity InternalToUseCase(string group, string subGroup, string command)
        {
            if (string.IsNullOrWhiteSpace(group) || string.IsNullOrWhiteSpace(subGroup) || string.IsNullOrWhiteSpace(command))
                throw new ArgumentException("InternalToUseCase exige grupo, subgrupo e Command.");

            var owner = new EntityUseCaseOwner(group, subGroup, command);
            if (InternalOwner is not null && InternalOwner != owner)
                throw new InvalidOperationException($"Entidade '{EntityName}' ja possui proprietario interno.");
            InternalOwner = owner;
            return this;
        }

        public Entity AddColumn(string columnName, string description)
        {
            this.StatusColuns = 1;
            var col = new Column(columnName, description, this);
            AddColumns.Add(col);
            return this;
        }
        public Entity AddIndex()
        {
            var index = new Index(this);
            AddIndexs.Add(index);
            return this;
        }
        public void AddIndexColumn(string Name)
        {
            var column = new Column(Name);
            this.AddIndexs.Last().IndexColumns.Add(column);
        }

        public Entity AddColumn(string columnName, string description, string helper)
        {
            var col = new Column(columnName, description, this, helper);
            AddColumns.Add(col);
            return this;
        }
        public Entity AlterColumn(string columnName, string description)
        {
            var col = new Column(columnName, description, this);
            AlterColumns.Add(col);
            return this;
        }
        public Entity DropColumn(string columnName)
        {
            var col = new Column(columnName, "", this);
            DropColumns.Add(col);
            return this;
        }

        public Entity Varchar(int length, bool isMemo = false)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().Varchar(length, isMemo);
            else
                return this.AlterColumns.Last().Varchar(length, isMemo);
        }
        public Entity VarcharMax(bool isMemo = true)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().VarcharMax(isMemo);
            else
                return this.AlterColumns.Last().VarcharMax(isMemo);
        }
        public Entity WhereClauses(string WhereClauses)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().WhereClauses(WhereClauses);
            else
                return this.AlterColumns.Last().WhereClauses(WhereClauses);
        }

        public Entity LegacyColumn(string columnName, string columnType = "", string conversion = "")
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().LegacyColumn(columnName, columnType, conversion);
            else
                return this.AlterColumns.Last().LegacyColumn(columnName, columnType, conversion);
        }


        public Entity DateTime()
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().DateTime();
            else
                return this.AlterColumns.Last().DateTime();
        }

        public Entity Int()
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().Int();
            else
                return this.AlterColumns.Last().Int();
        }

        public Entity Long()
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().Long();
            else
                return this.AlterColumns.Last().Long();
        }
        public Entity Group(string value)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().SetGroup(value);
            else
                return this.AlterColumns.Last().SetGroup(value);
        }
        public Entity Boolean()
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().Boolean();
            else
                return this.AlterColumns.Last().Boolean();
        }
        public Entity Decimal(int length, int precision)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().Decimal(length, precision);
            else
                return this.AlterColumns.Last().Decimal(length, precision);
        }
        public Entity Key()
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().Key();
            else
                return this.AlterColumns.Last().Key();
        }
        public Entity DefaultValue(string value)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().DefaultValue(value);
            else
                return this.AlterColumns.Last().DefaultValue(value);
        }

        public Entity Immutable()
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().Immutable();
            else
                return this.AlterColumns.Last().Immutable();
        }

        public Entity EditFront(bool value)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().EditFront(value);
            else
                return this.AlterColumns.Last().EditFront(value);
        }

        public Entity VisivelFront(bool value)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().VisivelFront(value);
            else
                return this.AlterColumns.Last().VisivelFront(value);
        }

        public Entity CanTakeOffWhere()
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().CanTakeOffWhere();
            else
                return this.AlterColumns.Last().CanTakeOffWhere();
        }

        public Entity NeedBeWhere()
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().NeedBeWhere();
            else
                return this.AlterColumns.Last().NeedBeWhere();
        }

        public Entity NeedBeWhere(string defaultValue)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().NeedBeWhere(defaultValue);
            else
                return this.AlterColumns.Last().NeedBeWhere(defaultValue);
        }



        public Entity Incremento()
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().Incremento();
            else
                return this.AlterColumns.Last().Incremento();
        }
        public Entity Enumerable(int id, string description)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().Enumerable(id, description);
            else
                return this.AlterColumns.Last().Enumerable(id, description);
        }

        public Entity FK(string EntityName, string columnReference)
        {
            Entity entity = null;
            if (this.StatusColuns == 1)
                entity = this.AddColumns.Last().FK(EntityName, columnReference);
            else
                entity = this.AlterColumns.Last().FK(EntityName, columnReference);

            return entity;
        }
        public Entity RelationTab(string title)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().RelationTab(title);
            else
                return this.AlterColumns.Last().RelationTab(title);
        }

        public Entity RelationTab(string name, string title)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().RelationTab(name, title);
            else
                return this.AlterColumns.Last().RelationTab(name, title);
        }
        public Entity NotNull()
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().NotNull();
            else
                return this.AlterColumns.Last().NotNull();
        }

        public string getDescription()
        {
            if (string.IsNullOrEmpty(this.EntityDescription))
                return this.EntityName;
            else
                return this.EntityDescription;
        }


        public Entity Password()
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().Password();
            else
                return this.AlterColumns.Last().Password();
        }
        public Entity UserEncryptedField()
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().UserEncryptedField();
            else
                return this.AlterColumns.Last().UserEncryptedField();
        }
        public Entity GlobalIdentity(string authority)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().GlobalIdentity(authority);
            else
                return this.AlterColumns.Last().GlobalIdentity(authority);
        }

        public Entity ClassifyOperationalData(OperationalDataClassification classification)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().ClassifyOperationalData(classification);
            else
                return this.AlterColumns.Last().ClassifyOperationalData(classification);
        }

        internal Entity NotEntity(string entidade)
        {
            if (this.StatusColuns == 1)
                return this.AddColumns.Last().NotAplicableEntityToStandardField(entidade);
            else
                return this.AlterColumns.Last().NotAplicableEntityToStandardField(entidade);
        }


    }

    public class EntityCustomTab
    {
        public EntityCustomTab(Entity entity, string name, string title = "")
        {
            Entity = entity;
            Name = name;
            Title = string.IsNullOrWhiteSpace(title) ? name : title;
        }

        public Entity Entity { get; }
        public string Name { get; }
        public string Title { get; private set; }
        public string UseCaseName { get; private set; } = string.Empty;
        public string FrontComponentName { get; private set; } = string.Empty;

        public EntityCustomTab UseCase(string useCaseName)
        {
            UseCaseName = useCaseName;
            return this;
        }

        public EntityCustomTab FrontComponent(string frontComponentName)
        {
            FrontComponentName = frontComponentName;
            return this;
        }

        public EntityCustomTab Label(string title)
        {
            Title = title;
            return this;
        }

        public Entity Done()
        {
            return Entity;
        }
    }
}
