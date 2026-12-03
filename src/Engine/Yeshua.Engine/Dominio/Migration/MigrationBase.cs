using Dominio.TiposPrimitivos;
using Migration.Dominio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;


namespace Dominio.Migration
{
    public abstract partial class MigrationBase
    {
        public List<Entity> Entitys = new List<Entity>();
        public List<Module> Modules = new List<Module>();
        public List<UseCaseGroup> UseCaseGroup = new List<UseCaseGroup>();
        public List<UsageRightDefinition> UsageRights { get; } = new();

        public MigrationBase RequirePeriodAccess(string module, string resource, string title)
        {
            var definition = new UsageRightDefinition(resource, title, UsagePurchaseModel.Period, Module: module);
            definition.Validate();
            UsageRights.Add(definition);
            EnsureUsageRightsPersistence();
            return this;
        }

        private void EnsureUsageRightsPersistence()
        {
            if (Entitys.Any(entity => entity.EntityName == "yUsageRight")) return;
            AddEntity("yUsageRight").InternalToUseCase("Y", "Commercial", "ProcessUsageRights")
                .AddColumn("Id", "ID").Varchar(64).Key()
                .AddColumn("ResourceKey", "Recurso").Varchar(100).NotNull()
                .AddColumn("PeriodUntilUtc", "Validade").DateTime()
                .AddColumn("GrantedUnits", "Quantidade contratada").Decimal(18, 4).NotNull()
                .AddColumn("ReservedUnits", "Quantidade reservada").Decimal(18, 4).NotNull()
                .AddColumn("ConsumedUnits", "Quantidade consumida").Decimal(18, 4).NotNull();
            AddEntity("yUsageConsumption").InternalToUseCase("Y", "Commercial", "ProcessUsageRights")
                .AddColumn("Id", "ID").Varchar(64).Key()
                .AddColumn("ResourceKey", "Recurso").Varchar(100).NotNull()
                .AddColumn("OperationId", "Operacao").Varchar(100).NotNull()
                .AddColumn("Units", "Quantidade").Decimal(18, 4).NotNull()
                .AddColumn("UsesPeriod", "Coberto por periodo").Boolean().NotNull()
                .AddColumn("Status", "Estado").Int().NotNull();
            AddUsecaseGroup("Y").AddUseCaseSubGrup("Commercial")
                .AddCommand("ProcessUsageRights", new { }, new { }).Internal();
        }

        public MigrationBase ChargeSagaStep(string saga, string step, string resource, string title,
            UsagePurchaseModel models, decimal units = 1)
        {
            var definition = new UsageRightDefinition(resource, title, models, Saga: saga, Step: step, Units: units);
            definition.Validate();
            UsageRights.Add(definition);
            EnsureUsageRightsPersistence();
            return this;
        }
        public int? SagaWorkerLoopMilliseconds { get; private set; }
        public bool GenerateSagaQueueWorkers { get; private set; }
        private Entity _entity;
        private Module _module;
        private UseCaseGroup _hub;
        public int ID { get; set; }
        public string MigrationName { get; set; }

        public MigrationBase ConfigureSagaWorkers(int loopMilliseconds, bool generateQueueWorkers = false)
        {
            if (loopMilliseconds <= 0)
                throw new ArgumentOutOfRangeException(nameof(loopMilliseconds), "O tempo de looping dos workers de saga deve ser maior que zero.");

            SagaWorkerLoopMilliseconds = loopMilliseconds;
            GenerateSagaQueueWorkers = generateQueueWorkers;
            return this;
        }

        public Column GetColumn(string entityName, string columnName)
        {
            var column = Entitys
                   .FirstOrDefault(e => e.EntityName.Equals(entityName, StringComparison.OrdinalIgnoreCase))?
                   .AddColumns
                   .FirstOrDefault(c => c.Name.Equals(columnName, StringComparison.OrdinalIgnoreCase));

            return column;
        }


        public MigrationBase AlterEntity(string entityName)
        {
            AddToListEntity(entityName, false);
            return this;
        }
        public MigrationBase AddEntity(Entity entity)
        {
            Entitys.Add(entity);
            return this;
        }
        public MigrationBase AddModule(Module module)
        {
            Modules.Add(module);
            return this;
        }

        public Entity AddToListEntity(string EntityName, bool create, string entityDescription = "")
        {
            _entity = Entitys.Where(x => x.EntityName == EntityName).FirstOrDefault();
            if (_entity == null)
            {
                _entity = string.IsNullOrWhiteSpace(entityDescription)
                    ? new Entity(EntityName)
                    : new Entity(EntityName, entityDescription);
                Entitys.Add(_entity);
                _entity.create = create;
            }
            else if (!string.IsNullOrWhiteSpace(entityDescription))
            {
                _entity.SetDescription(entityDescription);
            }
            return _entity;
        }
        public UseCaseGroup AddToListHub(string hubName)
        {
            _hub = UseCaseGroup.Where(x => x.Name._value == hubName).FirstOrDefault();
            if (_hub == null)
            {
                _hub = new UseCaseGroup(hubName);
                UseCaseGroup.Add(_hub);
            }
            return _hub;
        }
        public MigrationBase AddEntity(string EntityName, string EntityDescription)
        {
            AddToListEntity(EntityName, true, EntityDescription);
            return this;
        }
        public MigrationBase AddEntity(string EntityName)
        {
            Descricao descricao = new Descricao().Normalize(EntityName);
            AddToListEntity(EntityName, true);
            return this;
        }

        public MigrationBase LegacySource(string sourceName)
        {
            _entity.LegacySource(sourceName);
            return this;
        }

        public MigrationBase FromView(string viewName)
        {
            _entity.FromView(viewName);
            return this;
        }

        public MigrationBase ExcludeFromAgents()
        {
            _entity.ExcludeFromAgents();
            return this;
        }

        public MigrationBase Global()
        {
            _entity.Global();
            return this;
        }

        public MigrationBase InternalToUseCase(string group, string subGroup, string command)
        {
            _entity.InternalToUseCase(group, subGroup, command);
            return this;
        }

        public EntityCustomTab CustomTab(string name, string title = "")
        {
            return _entity.CustomTab(name, title);
        }


        public MigrationBase AddModule(string key, string moduleDescription)
        {
            _module = Modules.Where(x => x.Key == key).FirstOrDefault();
            if (_module == null)
            {
                _module = new Module(key, Descricao.normalise(moduleDescription));
                _module.Inserir = true;
                Modules.Add(_module);
            }
            return this;
        }
        public UseCaseGroup AddUsecaseGroup(string hubName)
        {
            Descricao descricao = new Descricao().Normalize(hubName);
            AddToListHub(hubName);
            return this.UseCaseGroup.Last();
        }
        public Entity AddColumn(string columnName, string descrition)
        {
            _entity.StatusColuns = 1;
            return _entity.AddColumn(columnName, descrition);
        }
        public Entity AddModule(string key)
        {
            Module modulo = Modules.Where(x => x.Key == key).FirstOrDefault();
            if (modulo == null)
            {
                modulo = new Module(key);
                Modules.Add(modulo);
            }
            modulo.Entities.Add(_entity);
            return _entity.AddModule(modulo);
        }
        public MigrationBase AddCustomPage(string moduleKey, string title, string page, string scope = "", string menuGroup = "")
        {
            Module modulo = GetOrCreateModule(moduleKey);

            var customPage = modulo.CustomPages.FirstOrDefault(x => x.Page.Equals(page, StringComparison.OrdinalIgnoreCase));
            if (customPage == null)
            {
                modulo.CustomPages.Add(new ModuleCustomPage(title, page, scope, menuGroup));
            }
            else
            {
                customPage.Title = title;
                customPage.Scope = scope;
                customPage.MenuGroup = menuGroup;
            }

            if (!string.IsNullOrWhiteSpace(menuGroup))
                AddMenuGroup(moduleKey, menuGroup, title);

            return this;
        }

        public MigrationBase AddMenuGroup(string moduleKey, string title, params string[] items)
        {
            var group = GetOrCreateMenuGroup(moduleKey, title);

            foreach (var item in items)
                group.AddItem(item);

            return this;
        }

        public MigrationBase AddMenuItemToGroup(string moduleKey, string groupTitle, string item)
        {
            return AddMenuGroup(moduleKey, groupTitle, item);
        }

        public MigrationBase AddMenuGroupByPrefix(string moduleKey, string title, params string[] prefixes)
        {
            var group = GetOrCreateMenuGroup(moduleKey, title);

            foreach (var prefix in prefixes)
                group.AddPrefix(prefix);

            return this;
        }

        public MigrationBase AddRemainingMenuGroup(string moduleKey, string title)
        {
            var group = GetOrCreateMenuGroup(moduleKey, title);
            group.IncludeRemaining = true;

            return this;
        }

        private Module GetOrCreateModule(string moduleKey)
        {
            Module modulo = Modules.Where(x => x.Key == moduleKey).FirstOrDefault();
            if (modulo == null)
            {
                modulo = new Module(moduleKey);
                Modules.Add(modulo);
            }

            return modulo;
        }

        private ModuleMenuGroup GetOrCreateMenuGroup(string moduleKey, string title)
        {
            Module modulo = GetOrCreateModule(moduleKey);
            var group = modulo.MenuGroups.FirstOrDefault(x => x.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
            if (group == null)
            {
                group = new ModuleMenuGroup(title);
                modulo.MenuGroups.Add(group);
            }

            return group;
        }
        public Entity AddIndex()
        {
            return _entity.AddIndex();
        }

        public Entity AddColumn(string columnName)
        {
            _entity.StatusColuns = 1;
            Descricao descricao = columnName;
            return _entity.AddColumn(columnName, descricao.Normalize(columnName));
        }
        public Entity AlterColumn(string columnName, string descrition)
        {
            _entity.StatusColuns = 2;
            return _entity.AlterColumn(columnName, descrition);
        }
        public Entity DropColumn(string columnName)
        {
            _entity.StatusColuns = 3;
            return _entity.DropColumn(columnName);
        }
        public abstract void Up();

        public void SetID(string name)
        {
            ID = int.Parse(name.Replace("M", "").Replace("S", ""));
            if (!string.IsNullOrEmpty(name) && name[0] == 'S')
                ID = ID * -1;
            MigrationName = name;
        }

        public Entity Cached()
        {
            _entity.CachedTable = true;
            return _entity;
        }
    }
}
