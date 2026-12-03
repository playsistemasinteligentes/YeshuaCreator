
using Dominio.TiposPrimitivos;
using Migration.Dominio;
using Migration.Dominio.Schemas;
using Migration.Dominio.Schemas.CQRS;
using System.Collections;
using System.Reflection;
using System.Text;
using static Dapper.SqlMapper;
using static Migration.Dominio.Migration.S000002;
using static System.Formats.Asn1.AsnWriter;

namespace Dominio
{
    public class UseCaseGroup
    {


        /*
         O que é um EVENTO (de verdade)

Um Evento é:

“Algo relevante já aconteceu no domínio”

Características:

Passado, imutável

Sem intenção

Não pode falhar

Não pede permissão

Exemplos:

SessaoEncerrada

TranscricaoConcluida

PagamentoConfirmado

📌 Evento não é pedido
📌 Evento não decide fluxo
📌 Evento não garante entrega

Ele só declara um fato.
        
         Então o que é o INBOX?

Inbox não é evento.

Inbox é:

“Registro confiável de que uma mensagem externa foi recebida”

Ele representa entrada, não acontecimento de domínio.

6️⃣ Inbox × Evento — comparação direta
Aspecto	Inbox	Evento
Origem	Externa	Interna
Significado	“Recebi algo”	“Algo aconteceu”
Papel	Proteção / controle	Comunicação semântica
Pode falhar?	Sim (processamento)	Não (fato)
Reprocessável	Sim	Não (evento é imutável)
Decide fluxo?	Não	Não
Garante entrega?	Sim	Não

📌 Inbox é infra
📌 Evento é domínio

7️⃣ “Eu não poderia chamar isso de evento?”

Tecnicamente? Poder, pode.
Arquiteturalmente? Não deveria.

Porque você mistura dois mundos:

Evento fala o que aconteceu

Inbox fala o que chegou

E isso vira caos conceitual depois.*/

        /*
                Os 3 únicos conceitos que você precisa cravar no DSL
Command => intenção
Handler receiver => execução
Execution Policy => como isso acontece no tempo e na infraestrutura
Tudo o resto:
Outbox
Saga
Retry
Worker
Queue
Polling
👉 fica fora do DSL de domínio
👉 ou entra só como policy declarativa*/

        /*
         
         🔹 Existem dois tipos de declaração na DSL

Declaração estrutural (estado)

Entity

Column

Enum

FK

Constraints

Declaração comportamental (intenção)

Command

📌 Infra só enxerga comandos
📌 Entidade nunca “executa” nada*/

        public record Lista(List<int> lst);

        public UseCaseGroup(string name)
        {
            Name = name;
        }
        public List<Agent> Agents = new List<Agent>();

        public List<UseCaseSubGroup> UseCaseSubGroup = new List<UseCaseSubGroup>();
        public List<Dominio.Saga.Migration.Saga> Saga = new List<Dominio.Saga.Migration.Saga>();

        public Descricao Name { get; set; }

        public UseCaseGroup AddAgents(string agente)
        {
            return AddAgent(agente);
        }
        public UseCaseGroup AddUseCaseSubGrup(string name)
        {
            this.UseCaseSubGroup.Add(new UseCaseSubGroup(name));
            return this;
        }
        public UseCaseGroup AddCommand(string method, params object[] input)
        {
            UseCaseCommand _Method = new UseCaseCommand(method);
            _Method.UseCaseGroup = this;
            _Method.UseCaseSubGroup = this.UseCaseSubGroup.Last();

            if (input != null)
            {
                _Method.Inputs = new object[] { input.First() };
                _Method.Outputs = new object[] { input.Last() };
            }
            this.UseCaseSubGroup.Last().UseCaseCommand.Add(_Method);
            return this;
        }


        public UseCaseGroup AddSaga(string sagaName)
        {
            Dominio.Saga.Migration.Saga _Saga = new Dominio.Saga.Migration.Saga(sagaName);
            _Saga.UseCaseGroup = this;
            _Saga.UseCaseSubGroup = this.UseCaseSubGroup.Last();

            this.UseCaseSubGroup.Last().Saga.Add(_Saga);
            return this;
        }

        public UseCaseGroup AddStepGroup(string step)
        {
            SagaStepGroup _SagaStep = new SagaStepGroup(step);
            this.UseCaseSubGroup.Last().Saga.Last().SagaStepGroup.Add(_SagaStep);
            return this;
        }
        public UseCaseGroup AddStep(string EventName)
        {
            int ordem = this.UseCaseSubGroup.Last().Saga.Last().SagaStepGroup.SelectMany(g => g.Steps).Count() + 1; 
            SagaStep _Event = new SagaStep(EventName, ordem);
            _Event.SagaStepUseCaseCommand = new UseCaseCommand(EventName);
            this.UseCaseSubGroup.Last().Saga.Last().SagaStepGroup.Last().Steps.Add(_Event);
            this.UseCaseSubGroup.Last().Saga.Last().SagaStepGroup.Last().LastStep = _Event;
            return this;
        }

        public UseCaseGroup AddStepWait(string EventName)
        {
            AddStep(EventName);
            this.UseCaseSubGroup.Last().Saga.Last().SagaStepGroup.Last().LastStep.IsWait = true;
            return this;
        }

        public UseCaseGroup StepWait(string EventName)
        {
            return AddStepWait(EventName);
        }

        public UseCaseGroup HttpApi(string commandName, params object[] input)
        {
            return AddStepCommandTransport("HttpApi", commandName, input);
        }

        public UseCaseGroup HttpAPI(string commandName, params object[] input)
        {
            return HttpApi(commandName, input);
        }

        public UseCaseGroup Immediate()
        {
            return SetLastSagaStimulusExecutionMode("Immediate");
        }

        public UseCaseGroup Deferred()
        {
            return SetLastSagaStimulusExecutionMode("Deferred");
        }

        private UseCaseGroup AddStepCommandTransport(string transportKind, string commandName, params object[] input)
        {
            var useCaseSubGroup = this.UseCaseSubGroup.Last();
            var saga = useCaseSubGroup.Saga.Last();
            var step = saga.SagaStepGroup.Last().LastStep;
            var name = string.IsNullOrWhiteSpace(commandName) ? step.Name._value : commandName;

            UseCaseCommand command = new UseCaseCommand(name);
            command.UseCaseGroup = this;
            command.UseCaseSubGroup = useCaseSubGroup;
            command.IsSagaStepStimulus = true;
            command.SagaName = saga.Name._value;
            command.SagaStepName = step.Name._value;
            command.SagaStimulusTransport = transportKind;

            if (input != null && input.Length > 0)
            {
                command.Inputs = new object[] { input.First() };
                command.Outputs = new object[] { input.Last() };
            }

            useCaseSubGroup.UseCaseCommand.Add(command);
            step.CommandTransports.Add(new SagaStepCommandTransport(transportKind, command));
            return this;
        }

        private UseCaseGroup SetLastSagaStimulusExecutionMode(string executionMode)
        {
            var useCaseSubGroup = this.UseCaseSubGroup.Last();
            var command = useCaseSubGroup.UseCaseCommand.Last();
            if (!command.IsSagaStepStimulus)
                throw new InvalidOperationException("Immediate/Deferred deve ser chamado apos HttpApi de StepWait.");

            command.SagaStimulusExecutionMode = executionMode;

            var saga = useCaseSubGroup.Saga.Last();
            var step = saga.SagaStepGroup.Last().LastStep;
            var transport = step.CommandTransports.LastOrDefault(x => ReferenceEquals(x.Command, command))
                ?? step.CommandTransports.LastOrDefault();
            if (transport != null)
                transport.ExecutionMode = executionMode;

            return this;
        }


        public UseCaseGroup AddInBoxPollingWorker()
        {
            //UseCaseCommand _Method = new UseCaseCommand($"{this.UseCaseSubGroup.Last().Saga.Last().SagaStepGroup.Last().LastStep.Name._value}{"InBoxPollingWorker"}");
            //_Method.UseCaseGroup = this;
            //_Method.UseCaseSubGroup = this.UseCaseSubGroup.Last();
            
            //object[] input = new object[2];
            //input[0] = new Lista(new List<int>());
            //input[1] = new Lista(new List<int>());
            //_Method.Inputs = new object[] { input.First() };
            //_Method.Outputs = new object[] { input.Last() };

            //this.UseCaseSubGroup.Last().Saga.Last().SagaStepGroup.Last().LastStep.InBoxPollingWorker = _Method;
            return this;
        }


        public UseCaseGroup AddOutBoxPollingWorker(string exchangeName, ExchangeType exchangeType, string queueName, string routingKey)
        {

            QueueTopology queueTopology = new QueueTopology
            {
                Exchanges ={
                    new ExchangeDefinition{
                        Name = exchangeName,
                        Type = exchangeType,
                        Bindings ={
                            new QueueBindingDefinition{
                                QueueName = queueName,
                                RoutingKey = routingKey
                            }
                        }
                    }
                }
            };

            this.UseCaseSubGroup.Last().Saga.Last().SagaStepGroup.Last().LastStep.OutboxQueueTopology = queueTopology;
            return AddqueueTopology(queueTopology);
        }

        public UseCaseGroup AddInboxListenerWorker(string exchangeName, ExchangeType exchangeType, string queueName, string routingKey)
        {
            this.UseCaseSubGroup.Last().Saga.Last().SagaStepGroup.Last().LastStep.IsWait = true;

            QueueTopology queueTopology = new QueueTopology
            {
                Exchanges ={
                    new ExchangeDefinition{
                        Name = exchangeName,
                        Type = exchangeType,
                        Bindings ={
                            new QueueBindingDefinition{
                                QueueName = queueName,
                                RoutingKey = routingKey
                            }
                        }
                    }
                }
            };

            this.UseCaseSubGroup.Last().Saga.Last().SagaStepGroup.Last().LastStep.InboxQueueTopology = queueTopology;
            return AddqueueTopology(queueTopology);
        }
        public UseCaseGroup AddqueueTopology(QueueTopology queueTopology)
        {
            this.UseCaseSubGroup.Last().Saga.Last().SagaStepGroup.Last().LastStep.LstQueueTopology.Add(queueTopology);
            return this;
        }




        public UseCaseGroup AddAgent(string name)
        {
            var col = new Agent(name, "", this);
            Agents.Add(col);
            return this;
        }

        public UseCaseGroup AddAgentMetod(string name, string description)
        {
            var method = new UseCaseCommand(this, name, description);
            return this.Agents.Last().AddMethod(method);
        }
        public UseCaseGroup AddMenu(string name)
        {
            var menu = new Menu(this, name);
            return this.Agents.Last().AddMenu(menu);
        }
        public UseCaseGroup AddSubMenu(string name)
        {
            var menu = new Menu(this, name);
            return this.Agents.Last().Menus.Last().AddSubMenu(menu).Hub;
        }
        public UseCaseGroup AddMenuOption(int id, string name)
        {
            return this.Agents.Last().Menus.Last().AddOption(id, name).Hub;
        }
        public UseCaseGroup AddSubMenuOption(int id, string name)
        {
            return this.Agents.Last().Menus.Last().SubMenus.Last().AddOption(id, name).Hub;
        }

        public UseCaseGroup Authorization(Authorization autorization)
        {
            // pendencia: revisar o padrao de autorizacao da DSL. Se User for o padrao,
            // a DSL deveria exigir marcacao explicita apenas para excecoes como Free.
            this.UseCaseSubGroup.Last().UseCaseCommand.Last().Authorization = autorization;
            return this;
        }

        public UseCaseGroup Description(string description)
        {
            UseCaseSubGroup.Last().UseCaseCommand.Last().Description = description;
            return this;
        }

        public UseCaseGroup Internal()
        {
            UseCaseSubGroup.Last().UseCaseCommand.Last().IsInternal = true;
            return this;
        }
        public UseCaseGroup ExcludeFromAgents()
        {
            UseCaseSubGroup.Last().UseCaseCommand.Last().IsExcludedFromAgents = true;
            return this;
        }
        // Compatibility with existing DSL: API operations are now included by default.
        public UseCaseGroup ExposeToAgents()
        {
            UseCaseSubGroup.Last().UseCaseCommand.Last().IsExposedToAgents = true;
            return this;
        }
        public UseCaseGroup AddScope(string scope)
        {
            this.UseCaseSubGroup.Last().UseCaseCommand.Last().AddScope(scope);
            return this;
        }

        public UseCaseGroup AddEntity(string entityName)
        {
            this.UseCaseSubGroup.Last().UseCaseCommand.Last().Entitys.Add(new Entity(entityName));
            return this;
        }

        public UseCaseGroup PublishYeshuaModuleEvent(
            string targetModule,
            string contract,
            int version,
            string targetSaga,
            bool required = true)
        {
            var saga = this.UseCaseSubGroup.Last().Saga.Last();
            var step = saga.SagaStepGroup.Last().LastStep;
            var continuation = new YeshuaModuleContinuation
            {
                SourceModule = this.Name._value,
                SourceSaga = saga.Name._value,
                SourceStep = step.Name._value,
                Contract = contract,
                ContractVersion = version,
                TargetModule = targetModule,
                TargetSaga = targetSaga,
                Required = required,
                Direction = "Publishes"
            };

            step.YeshuaModuleContinuations.Add(continuation);
            saga.YeshuaModuleContinuations.Add(continuation);
            return this;
        }

        public UseCaseGroup DeliverByYeshuaApi(
            string endpoint = "",
            string targetBaseUrlConfigurationKey = "")
        {
            var saga = this.UseCaseSubGroup.Last().Saga.Last();
            var step = saga.SagaStepGroup.Last().LastStep;
            var continuation = step.YeshuaModuleContinuations
                .LastOrDefault(x => x.Direction == "Publishes");

            if (continuation is null)
                throw new InvalidOperationException("DeliverByYeshuaApi deve ser chamado apos PublishYeshuaModuleEvent no mesmo step.");

            continuation.TransportKind = "YeshuaApi";
            continuation.Endpoint = string.IsNullOrWhiteSpace(endpoint)
                ? $"/yapi/{continuation.TargetModule}/Inbox/YeshuaModuleEvent"
                : endpoint;
            continuation.TargetBaseUrlConfigurationKey = string.IsNullOrWhiteSpace(targetBaseUrlConfigurationKey)
                ? $"YeshuaModules:{continuation.TargetModule}:BaseUrl"
                : targetBaseUrlConfigurationKey;

            return this;
        }

        public UseCaseGroup StartsFromYeshuaModuleEvent(
            string sourceModule,
            string contract,
            int version,
            string sourceSaga = "",
            string sourceStep = "",
            bool required = true)
        {
            var saga = this.UseCaseSubGroup.Last().Saga.Last();
            saga.YeshuaModuleContinuations.Add(new YeshuaModuleContinuation
            {
                SourceModule = sourceModule,
                SourceSaga = sourceSaga,
                SourceStep = sourceStep,
                Contract = contract,
                ContractVersion = version,
                TargetModule = this.Name._value,
                TargetSaga = saga.Name._value,
                Required = required,
                Direction = "StartsFrom"
            });

            return this;
        }

        public UseCaseGroup ExposeAsEntityAction(string entityName, string title, bool forRecord = true)
        {
            this.UseCaseSubGroup.Last().UseCaseCommand.Last().EntityActions.Add(
                new EntityActionExposure(entityName, title, forRecord));
            return this;
        }

        public UseCaseGroup Strategy(Type type)
        {
            this.UseCaseSubGroup.Last().UseCaseCommand.Last().Estrategys.Add(new Dominio.Strategy(type));
            return this;
        }
        public UseCaseGroup AddAgregateStrategy(Type type)
        {
            this.UseCaseSubGroup.Last().UseCaseCommand.Last().Estrategys.Last().StrategyAgregate.Add(type);
            return this;
        }

        public UseCaseGroup IsWorker()
        {
            this.UseCaseSubGroup.Last().UseCaseCommand.Last().IsWorker = true;
            return this;
        }
        public UseCaseGroup IsListener()
        {
            this.UseCaseSubGroup.Last().UseCaseCommand.Last().IsListener = true;
            return this;
        }

        public UseCaseGroup AddEntity<T>()
        {
            this.UseCaseSubGroup.Last().UseCaseCommand.Last().Entitys.Add(new Entity(typeof(T).Name));
            return this;
        }
    }
}
