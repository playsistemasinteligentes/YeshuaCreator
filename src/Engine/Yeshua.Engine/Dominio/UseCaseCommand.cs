
using Dominio.TiposPrimitivos;
using Migration.Dominio.Schemas;
using Migration.Dominio.Schemas.CQRS;
using System.Reflection;
using System.Text;

namespace Dominio
{
    public class UseCaseCommand
    {
        public UseCaseCommand(string name)
        {
            Name = name;
            HandlerName = $"{Name.SourceType()}Handler";
            InputCommandName = $"{Name.SourceType()}InputCommand";
            OutputCommandName = $"{Name.SourceType()}OutputCommand";
        }

        public UseCaseCommand(UseCaseGroup group, string name, string description)
        {
            UseCaseGroup = group;
            Name = name;
            Description = description;
            HandlerName = $"{Name.SourceType()}Handler";
            InputCommandName = $"{Name.SourceType()}InputCommand";
            OutputCommandName = $"{Name.SourceType()}OutputCommand";
        }

        public UseCaseGroup UseCaseGroup { get; set; }
        public string Description { get; set; }
        public Descricao Name { get; set; }
        public string HandlerName { get; set; }
        public string InputCommandName { get; set; }
        public string OutputCommandName { get; set; }

        
        public object[] Inputs { get; set; }
        public object[] Outputs { get; set; }
        public StringBuilder VersaoAtualCodigo { get; set; }
        public StringBuilder VersaoAlterada { get; set; }
        public UseCaseSubGroup UseCaseSubGroup { get; set; }
        public Authorization Authorization { get; set; } = Authorization.User;
        public bool IsWorker { get; internal set; } = false;
        public bool IsListener { get; internal set; } = false;
        public bool IsInternal { get; internal set; }
        public bool IsExcludedFromAgents { get; internal set; }
        public bool IsExposedToAgents { get => !IsExcludedFromAgents; internal set => IsExcludedFromAgents = !value; }
        public bool IsSagaStepStimulus { get; set; } = false;
        public string SagaName { get; set; }
        public string SagaStepName { get; set; }
        public string SagaStimulusTransport { get; set; }
        public string SagaStimulusExecutionMode { get; set; } = "Deferred";

        public List<string> Scopes = new List<string>();
        public List<Entity> Entitys = new List<Entity>();
        public List<Strategy> Estrategys = new List<Strategy>();
        public List<EntityActionExposure> EntityActions = new List<EntityActionExposure>();

        public void AddScope(string scope)
        {
            Scopes.Add(scope);
        }
    }

    public class EntityActionExposure
    {
        public EntityActionExposure(string entityName, string title, bool forRecord)
        {
            EntityName = entityName;
            Title = title;
            ForRecord = forRecord;
        }

        public string EntityName { get; }
        public string Title { get; }
        public bool ForRecord { get; }
    }
}
