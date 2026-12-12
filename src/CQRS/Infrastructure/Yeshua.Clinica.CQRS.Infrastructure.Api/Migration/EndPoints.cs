// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeInfraestructureAPIEndpointsMigration
// </yeshua>

using Command.Patterns.Command;
using RepositoryInterfaces.Patterns.Command;
using Modules;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using System.Security.Claims;
using System.IO;
using System.Xml.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Text;
using Shared.Operational;
using Shared.ModuleTransport;
namespace API.Migrations
{
public static class Endpoints
{
public static void MapEndpoints(this WebApplication app)
{
app.MapYeshuaDiagnosticReadiness(requiresWorker: true);
app.MapGet("/yapi/operational/identity", ([FromServices] IRuntimeIdentityProvider identityProvider) =>
    Results.Ok(identityProvider.Current))
    .AllowAnonymous();

app.MapPut("/yapi/operational/logging-policy", ([FromServices] Yeshua.Generated.OperationalControl.OperationalLoggingPolicyState policyState, [FromBody] Yeshua.Generated.OperationalControl.OperationalLoggingPolicyUpdate update) =>
{
    try
    {
        return Results.Ok(policyState.ApplyLocal(update));
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
})
    .RequireAuthorization("OperationalAccess");

app.MapGet("/yapi/operational/catalog", ([FromServices] IRuntimeIdentityProvider identityProvider) =>
    Results.Ok(new
    {
        application = identityProvider.Current.Application,
        components = new[]
        {
            new { id = "Command", title = "Commands", description = "Execucao, falha e duracao dos commands." },
            new { id = "Saga", title = "Sagas", description = "Execucao e transicao dos steps de saga." },
            new { id = "RepositoryCounters", title = "Repositorios - contadores", description = "Contadores e tempos agregados de acesso a dados." },
            new { id = "RepositoryEvents", title = "Repositorios - eventos", description = "Eventos detalhados das operacoes de repositorio." },
            new { id = "ExternalCallEvents", title = "Chamadas externas", description = "Duracao e resultado de integracoes externas, sem conteudo sensivel." },
            new { id = "DomainTracker", title = "Rastreamento de dominio", description = "Alteracoes das entidades e campos selecionados." }
        },
        entities = new object[]
        {
            new
            {
                name = "Clinica",
                title = "Clinica",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Nome", title = "Nome da Clínica", classification = "Confidential" },
                    new { name = "Endereco", title = "Endereço da Clínica", classification = "Confidential" },
                    new { name = "Telefone", title = "Telefone de Contato", classification = "Confidential" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "TipoEstrutura", title = "Estrutura da clínica", classification = "Internal" },
                }
            },
            new
            {
                name = "DisponibilidadeAgenda",
                title = "DisponibilidadeAgenda",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "ProfissionalId", title = "Profissional", classification = "Internal" },
                    new { name = "DataHora", title = "Horário Disponível", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "Especialidade",
                title = "Especialidade",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Descricao", title = "Descrição da Especialidade", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "GrupoServico",
                title = "GrupoServico",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Descricao", title = "Descrição do Grupo de Serviços", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "MovimentacaoFinanceira",
                title = "MovimentacaoFinanceira",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "PacienteId", title = "Paciente", classification = "Internal" },
                    new { name = "ServicoId", title = "Serviço", classification = "Internal" },
                    new { name = "Valor", title = "Valor da Transação", classification = "Internal" },
                    new { name = "TipoMovimentacao", title = "Tipo de Movimentação", classification = "Internal" },
                    new { name = "DataMovimentacao", title = "Data da Movimentação", classification = "Internal" },
                    new { name = "SaldoAtual", title = "Saldo Atual", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "MovimentoFinanceiro",
                title = "MovimentoFinanceiro",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "IdOrigem", title = "Identificador de Origem", classification = "Internal" },
                    new { name = "ContaDebitoId", title = "Conta Débito", classification = "Internal" },
                    new { name = "Valor", title = "Valor do Movimento", classification = "Internal" },
                    new { name = "DataMovimento", title = "Data do Movimento", classification = "Internal" },
                    new { name = "DataVencimento", title = "Data de Vencimento", classification = "Internal" },
                    new { name = "Status", title = "Status do Movimento", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "Paciente",
                title = "Paciente",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Nome", title = "Nome do Paciente", classification = "Confidential" },
                    new { name = "Telefone", title = "Telefone de Contato", classification = "Confidential" },
                    new { name = "DataNascimento", title = "Data de nascimento", classification = "Internal" },
                    new { name = "Genero", title = "Gênero", classification = "Internal" },
                    new { name = "Escolaridade", title = "Escolaridade", classification = "Internal" },
                    new { name = "Profissao", title = "Profissão", classification = "Internal" },
                    new { name = "Endereco", title = "Endereço", classification = "Confidential" },
                    new { name = "NomeResponsavel", title = "Nome do responsável", classification = "Confidential" },
                    new { name = "TelefoneResponsavel", title = "Telefone do responsável", classification = "Confidential" },
                    new { name = "Observacao", title = "Observações", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "PlanoConta",
                title = "PlanoConta",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Codigo", title = "Código da Conta", classification = "Internal" },
                    new { name = "Nome", title = "Nome da Conta", classification = "Confidential" },
                    new { name = "Tipo", title = "Tipo da Conta", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "Profissional",
                title = "Profissional",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Nome", title = "Nome do Profissional", classification = "Confidential" },
                    new { name = "EspecialidadeId", title = "Especialidade do Profissional", classification = "Internal" },
                    new { name = "Telefone", title = "Telefone do Profissional", classification = "Confidential" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "UsuarioAcessoId", title = "Usuário de acesso", classification = "Internal" },
                    new { name = "ServicoHabitualId", title = "Serviço habitual", classification = "Internal" },
                }
            },
            new
            {
                name = "RevisaoRegistroSessao",
                title = "RevisaoRegistroSessao",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "SessaoId", title = "Sessão", classification = "Internal" },
                    new { name = "Versao", title = "Versão", classification = "Internal" },
                    new { name = "AutorUserId", title = "Autor", classification = "Internal" },
                    new { name = "RevisadoEm", title = "Revisado em", classification = "Internal" },
                    new { name = "Motivo", title = "Motivo da correção", classification = "Internal" },
                    new { name = "Registro", title = "Registro revisado", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "Servico",
                title = "Servico",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "GrupoServicoId", title = "Grupo de Serviço", classification = "Internal" },
                    new { name = "Nome", title = "Nome do Serviço", classification = "Confidential" },
                    new { name = "Valor", title = "Valor do Serviço", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "ModeloConsulta", title = "Modelo da consulta", classification = "Internal" },
                    new { name = "TemplateResumoId", title = "Template padrão do resumo", classification = "Internal" },
                }
            },
            new
            {
                name = "Sesoes",
                title = "Sesoes",
                fields = new[]
                {
                    new { name = "PacienteId", title = "Paciente", classification = "Internal" },
                    new { name = "DataInicio", title = "Data Inicio", classification = "Internal" },
                    new { name = "DataFim", title = "Data Fim", classification = "Internal" },
                    new { name = "StatusAgendamento", title = "Status do Agendamento", classification = "Internal" },
                    new { name = "StatusProntuario", title = "Status Prontuario", classification = "Internal" },
                    new { name = "Prontuario", title = "Prontuario", classification = "Internal" },
                    new { name = "QueixaPrincipal", title = "Queixa Principal", classification = "Internal" },
                    new { name = "RegistroDocumental", title = "Registro Documental", classification = "Internal" },
                    new { name = "SintomasRelatados", title = "Sintomas relatados", classification = "Internal" },
                    new { name = "MudancasDesdeUltimaSessaao", title = "Mudanças desde a última sessão", classification = "Internal" },
                    new { name = "ComportamentoObservado", title = "Comportamento observado durante a sessão", classification = "Internal" },
                    new { name = "EstadoEmocionalGeral", title = "Estado emocional geral", classification = "Internal" },
                    new { name = "DiscursoPensamentos", title = "Discurso e pensamentos", classification = "Internal" },
                    new { name = "UsoMedicacao", title = "Uso de Medicação", classification = "Internal" },
                    new { name = "TecnicasUtilizadas", title = "Técnicas utilizadas", classification = "Internal" },
                    new { name = "QuestionamentosReflexoesAbordadas", title = "Questionamentos e reflexões abordadas", classification = "Internal" },
                    new { name = "ExerciciosTarefasSugeridas", title = "Exercícios ou tarefas de casa sugeridas", classification = "Internal" },
                    new { name = "DiagnoosticoHipoteseDiagnoostica", title = "Diagnóstico ou Hipótese Diagnóstica", classification = "NeverCapture" },
                    new { name = "ObjetivosCurtoPrazo", title = "Objetivos a curto prazo", classification = "Internal" },
                    new { name = "ObjetivosLongoPrazo", title = "Objetivos a longo prazo", classification = "Internal" },
                    new { name = "FrequenciaSugeridaSessooes", title = "Frequência sugerida das sessões", classification = "Internal" },
                    new { name = "EncaminhamentoOutrosProfissionais", title = "Encaminhamento para outros profissionais", classification = "Internal" },
                    new { name = "InformacoesRelevantesFuturasConsultas", title = "Informações relevantes que podem ser úteis em futuras consultas", classification = "Internal" },
                    new { name = "FeedbackPacienteSobreProcessoTerapeeutico", title = "Feedback do paciente sobre o processo terapêutico", classification = "Internal" },
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "ServicoId", title = "Serviço", classification = "Internal" },
                    new { name = "MovimentacaoFinanceiraId", title = "Financeiro", classification = "Internal" },
                    new { name = "ProfissionalId", title = "Profissional", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "AtendimentoIniciadoEm", title = "Início real", classification = "Internal" },
                    new { name = "AtendimentoEncerradoEm", title = "Fim real", classification = "Internal" },
                    new { name = "VersaoAtendimento", title = "Versão", classification = "Internal" },
                    new { name = "RegistroFinalizadoEm", title = "Registro finalizado em", classification = "Internal" },
                    new { name = "RegistroFinalizadoPorUserId", title = "Revisado por", classification = "Internal" },
                    new { name = "SugestoesIncorporadas", title = "Origem das sugestões", classification = "Internal" },
                    new { name = "ServicoNome", title = "Serviço no agendamento", classification = "Confidential" },
                    new { name = "ModeloConsulta", title = "Modelo da consulta", classification = "Internal" },
                    new { name = "VersaoModeloConsulta", title = "Versão do modelo", classification = "Internal" },
                    new { name = "RecorrenciaId", title = "Série de consultas", classification = "Internal" },
                }
            },
            new
            {
                name = "TemplateResumo",
                title = "Template de resumo",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Nome", title = "Nome", classification = "Confidential" },
                    new { name = "ConfiguracaoJson", title = "Instruções por campo", classification = "NeverCapture" },
                    new { name = "Ativo", title = "Ativo", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yConfigArcteture",
                title = "yConfigArcteture",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "AuditTrackerActived", title = "AuditTrackerActived", classification = "Internal" },
                    new { name = "AuditCRUDActived", title = "AuditCRUDActived", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yConfigNotification",
                title = "yConfigNotification",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "EmailSmtpClient", title = "EmailSmtpClient", classification = "Confidential" },
                    new { name = "EmailPort", title = "EmailPort", classification = "Confidential" },
                    new { name = "EmailUserName", title = "EmailUserName", classification = "Confidential" },
                    new { name = "EmailPassword", title = "EmailPassword", classification = "NeverCapture" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yFileUpload",
                title = "yFileUpload",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Type", title = "Tipo do Arquivo", classification = "Internal" },
                    new { name = "Status", title = "Status do Upload", classification = "Internal" },
                    new { name = "FilePath", title = "Caminho do Arquivo", classification = "Internal" },
                    new { name = "FileSize", title = "Tamanho do Arquivo", classification = "Internal" },
                    new { name = "EntityType", title = "Entity Type", classification = "Internal" },
                    new { name = "EntityId", title = "Entity Id", classification = "Internal" },
                    new { name = "CreatedAt", title = "Criado em", classification = "Internal" },
                    new { name = "CompletedAt", title = "Finalizado em", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yGrant",
                title = "yGrant",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Description", title = "Descrição", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yInbox",
                title = "yInbox",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "MessageId", title = "Message Id", classification = "Internal" },
                    new { name = "Type", title = "Tipo da Mensagem", classification = "Internal" },
                    new { name = "EntityType", title = "Entity Type", classification = "Internal" },
                    new { name = "EntityId", title = "Entity Id", classification = "Internal" },
                    new { name = "CorrelationId", title = "Correlation Id", classification = "Internal" },
                    new { name = "Payload", title = "Payload", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "CreatedAt", title = "Criado em", classification = "Internal" },
                    new { name = "RetryCount", title = "Tentativas", classification = "Internal" },
                    new { name = "LastError", title = "Último Erro", classification = "Internal" },
                    new { name = "ProcessingAt", title = "Processando em", classification = "Internal" },
                    new { name = "NextAttemptAt", title = "Próxima tentativa", classification = "Internal" },
                    new { name = "RootOperationId", title = "Operacao raiz", classification = "Internal" },
                    new { name = "OperationId", title = "Operacao logica", classification = "Internal" },
                    new { name = "ExecutionId", title = "Tentativa de execucao", classification = "Internal" },
                    new { name = "CausationId", title = "Execucao causadora", classification = "Internal" },
                    new { name = "SagaId", title = "SagaId", classification = "Internal" },
                    new { name = "SagaStepId", title = "SagaStepId", classification = "Internal" },
                    new { name = "ProcessingScope", title = "Escopo de processamento", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "DiagnosticSessionId", title = "Sessao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticPolicyRevision", title = "Revisao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticStartedAtUtc", title = "Inicio da cadeia diagnostica", classification = "Internal" },
                }
            },
            new
            {
                name = "yModule",
                title = "yModule",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Description", title = "Descrição", classification = "Internal" },
                }
            },
            new
            {
                name = "yOutbox",
                title = "yOutbox",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "MessageId", title = "Message Id", classification = "Internal" },
                    new { name = "Type", title = "Tipo da Mensagem", classification = "Internal" },
                    new { name = "EntityType", title = "Entity Type", classification = "Internal" },
                    new { name = "EntityId", title = "Entity Id", classification = "Internal" },
                    new { name = "CorrelationId", title = "Correlation Id", classification = "Internal" },
                    new { name = "Payload", title = "Payload", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "TransportType", title = "Tipo de Transporte", classification = "Internal" },
                    new { name = "TransportData", title = "Dados do transporte", classification = "Internal" },
                    new { name = "CreatedAt", title = "Criado em", classification = "Internal" },
                    new { name = "SentAt", title = "Enviado em", classification = "Internal" },
                    new { name = "RetryCount", title = "Tentativas", classification = "Internal" },
                    new { name = "LastError", title = "Último Erro", classification = "Internal" },
                    new { name = "ProcessingAt", title = "Processando em", classification = "Internal" },
                    new { name = "NextAttemptAt", title = "Próxima tentativa", classification = "Internal" },
                    new { name = "RootOperationId", title = "Operacao raiz", classification = "Internal" },
                    new { name = "OperationId", title = "Operacao logica", classification = "Internal" },
                    new { name = "ExecutionId", title = "Tentativa de execucao", classification = "Internal" },
                    new { name = "CausationId", title = "Execucao causadora", classification = "Internal" },
                    new { name = "SagaId", title = "SagaId", classification = "Internal" },
                    new { name = "SagaStepId", title = "SagaStepId", classification = "Internal" },
                    new { name = "ProcessingScope", title = "Escopo de processamento", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "DiagnosticSessionId", title = "Sessao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticPolicyRevision", title = "Revisao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticStartedAtUtc", title = "Inicio da cadeia diagnostica", classification = "Internal" },
                }
            },
            new
            {
                name = "yPerfil",
                title = "yPerfil",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Description", title = "Descrição", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yPerfilGrant",
                title = "yPerfilGrant",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "PerfilId", title = "ID Perfil", classification = "Internal" },
                    new { name = "GrantId", title = "ID Permição", classification = "Internal" },
                    new { name = "CanGrant", title = "Permite acessar", classification = "Internal" },
                    new { name = "CanCreate", title = "Permite Criar", classification = "Internal" },
                    new { name = "CanRead", title = "Permite Ler", classification = "Internal" },
                    new { name = "CanUpdate", title = "Permite Atualizar", classification = "Internal" },
                    new { name = "CanDelete", title = "Permite Deletar", classification = "Internal" },
                    new { name = "ValidUntil", title = "Valido ate", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "ySaga",
                title = "ySaga",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "Type", title = "Type", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "KeyCurrentStep", title = "Key Step Atual", classification = "Internal" },
                    new { name = "CreatedAt", title = "Criado em", classification = "Internal" },
                    new { name = "CompletedAt", title = "Finalizado em", classification = "Internal" },
                    new { name = "EntityType", title = "Entity Type", classification = "Internal" },
                    new { name = "EntityId", title = "Entity Id", classification = "Internal" },
                    new { name = "NextExecutionAt", title = "Proxima execucao", classification = "Internal" },
                    new { name = "LockedAt", title = "LockedAt", classification = "Internal" },
                    new { name = "LockedBy", title = "LockedBy", classification = "Internal" },
                    new { name = "RootOperationId", title = "Operacao raiz", classification = "Internal" },
                    new { name = "OperationId", title = "Operacao logica", classification = "Internal" },
                    new { name = "ExecutionId", title = "Tentativa de execucao", classification = "Internal" },
                    new { name = "CausationId", title = "Execucao causadora", classification = "Internal" },
                    new { name = "ProcessingScope", title = "Escopo de processamento", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "DiagnosticSessionId", title = "Sessao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticPolicyRevision", title = "Revisao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticStartedAtUtc", title = "Inicio da cadeia diagnostica", classification = "Internal" },
                }
            },
            new
            {
                name = "ySagaStep",
                title = "ySagaStep",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "SagaId", title = "Saga", classification = "Internal" },
                    new { name = "StepKey", title = "Step Key", classification = "Internal" },
                    new { name = "IndexOrder", title = "Index Order", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "ExecutionCount", title = "Execuções", classification = "Internal" },
                    new { name = "LastExecutionAt", title = "Última Execução", classification = "Internal" },
                    new { name = "CompletedAt", title = "Finalizado em", classification = "Internal" },
                    new { name = "ErrorMessage", title = "Erro", classification = "Internal" },
                    new { name = "Payload", title = "Payload", classification = "Internal" },
                    new { name = "RetryCount", title = "Tentativas", classification = "Internal" },
                    new { name = "RootOperationId", title = "Operacao raiz", classification = "Internal" },
                    new { name = "OperationId", title = "Operacao logica", classification = "Internal" },
                    new { name = "ExecutionId", title = "Tentativa de execucao", classification = "Internal" },
                    new { name = "CausationId", title = "Execucao causadora", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "FailureNature", title = "Natureza da falha", classification = "Internal" },
                    new { name = "FailureTransience", title = "Transitoriedade da falha", classification = "Internal" },
                    new { name = "FailureOrigin", title = "Origem da falha", classification = "Internal" },
                    new { name = "FailureRetryable", title = "Falha permite retry", classification = "Internal" },
                    new { name = "FailureCode", title = "Codigo estavel da falha", classification = "Internal" },
                    new { name = "DiagnosticSessionId", title = "Sessao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticPolicyRevision", title = "Revisao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticStartedAtUtc", title = "Inicio da cadeia diagnostica", classification = "Internal" },
                }
            },
            new
            {
                name = "yTenant",
                title = "yTenant",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "CnpjCpf", title = "Cnpj/Cpf", classification = "Confidential" },
                    new { name = "Nome", title = "Nome", classification = "Confidential" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                }
            },
            new
            {
                name = "yTenantApplication",
                title = "Aplicativos autorizados do tenant",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "ApplicationKey", title = "Aplicativo", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "ValidUntil", title = "Valido ate", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yTenantModule",
                title = "yTenantModule",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "ModuleId", title = "ID Modulo", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "ValidUntil", title = "Valido ate", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yToken",
                title = "yToken",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "TokenHash", title = "Hash do Token", classification = "NeverCapture" },
                    new { name = "Description", title = "Descricao", classification = "Internal" },
                    new { name = "ConnectorKey", title = "Conector", classification = "Internal" },
                    new { name = "Active", title = "Ativo", classification = "Internal" },
                    new { name = "ValidUntil", title = "Valido ate", classification = "Internal" },
                    new { name = "CreatedAt", title = "Criado em", classification = "Internal" },
                    new { name = "LastUsedAt", title = "Ultimo uso", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yUser",
                title = "yUser",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "Nome", title = "Nome Usuario", classification = "Confidential" },
                    new { name = "Email", title = "Email", classification = "Confidential" },
                    new { name = "Senha", title = "Senha", classification = "NeverCapture" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                }
            },
            new
            {
                name = "yUserGrant",
                title = "yUserGrant",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "PerfilId", title = "ID Perfil", classification = "Internal" },
                    new { name = "GrantId", title = "ID Permição", classification = "Internal" },
                    new { name = "CanGrant", title = "Permite acessar", classification = "Internal" },
                    new { name = "CanCreate", title = "Permite Criar", classification = "Internal" },
                    new { name = "CanRead", title = "Permite Ler", classification = "Internal" },
                    new { name = "CanUpdate", title = "Permite Atualizar", classification = "Internal" },
                    new { name = "CanDelete", title = "Permite Deletar", classification = "Internal" },
                    new { name = "ValidUntil", title = "Valido ate", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yUserModule",
                title = "yUserModule",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "ModuleId", title = "ID Modulo", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "ValidUntil", title = "Valido ate", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
        }
    }))
    .RequireAuthorization();

app.MapGet("/yapi/operational/users", async ([FromServices] Command.Receivers.Read.yUserReadReceiver receiver, [FromQuery] string? search) =>
{
    var value = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
    var command = new Command.Read.yUserReadCommand
    {
        Nome = value is not null && !value.Contains('@') ? value : null,
        Email = value is not null && value.Contains('@') ? value : null,
        Paginacao = new Pagination(1, 25)
    };
    var result = await receiver.ExecuteAsync(command);
    if (result.StatusCode is < 200 or >= 300)
        return Results.BadRequest(new { error = result.Message });
    return Results.Ok(result.Data.Items.Select(user => new
    {
        id = user.id,
        name = user.nome,
        email = user.email,
        tenantId = user.tenantid
    }));
})
    .RequireAuthorization();

app.MapGet("/yapi/operational/telemetry", ([FromServices] Dominio.Interfaces.ILogger logger) =>
    Results.Ok(logger.Snapshot()))
    .AllowAnonymous();

app.MapGet("/yapi/operational/logging-policy", ([FromServices] Yeshua.Generated.OperationalControl.IOperationalLoggingPolicyAccessor policyAccessor, HttpContext http) =>
    Results.Ok(policyAccessor.ForSynchronization(DiagnosticWorkerReadiness.IsVerifiedWorkerRequest(http))))
    .AllowAnonymous();

app.MapGet("/yapi/health/live", ([FromServices] IRuntimeIdentityProvider identityProvider) =>
    Results.Ok(new
    {
        Status = "Healthy",
        Check = "Liveness",
        Identity = identityProvider.Current,
        ObservedAtUtc = DateTimeOffset.UtcNow
    }))
    .AllowAnonymous();

app.MapGet("/yapi/health/ready", ([FromServices] IRuntimeIdentityProvider identityProvider) =>
    Results.Ok(new
    {
        Status = "Ready",
        Check = "Readiness",
        Dependencies = "NotEvaluated",
        Identity = identityProvider.Current,
        ObservedAtUtc = DateTimeOffset.UtcNow
    }))
    .AllowAnonymous();

app.MapPost("/yapi/Clinica/PostClinica", async ([FromServices] Command.Receivers.Write.InsertClinicaReceiver receiver, [FromBody] Command.Write.ClinicaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ClinicaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ClinicaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Especialidade/PostEspecialidade", async ([FromServices] Command.Receivers.Write.InsertEspecialidadeReceiver receiver, [FromBody] Command.Write.EspecialidadeCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.EspecialidadeEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.EspecialidadeEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Profissional/PostProfissional", async ([FromServices] Command.Receivers.Write.InsertProfissionalReceiver receiver, [FromBody] Command.Write.ProfissionalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ProfissionalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ProfissionalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/DisponibilidadeAgenda/PostDisponibilidadeAgenda", async ([FromServices] Command.Receivers.Write.InsertDisponibilidadeAgendaReceiver receiver, [FromBody] Command.Write.DisponibilidadeAgendaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.DisponibilidadeAgendaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.DisponibilidadeAgendaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/GrupoServico/PostGrupoServico", async ([FromServices] Command.Receivers.Write.InsertGrupoServicoReceiver receiver, [FromBody] Command.Write.GrupoServicoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.GrupoServicoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.GrupoServicoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Servico/PostServico", async ([FromServices] Command.Receivers.Write.InsertServicoReceiver receiver, [FromBody] Command.Write.ServicoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ServicoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ServicoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Paciente/PostPaciente", async ([FromServices] Command.Receivers.Write.InsertPacienteReceiver receiver, [FromBody] Command.Write.PacienteCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.PacienteEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.PacienteEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MovimentacaoFinanceira/PostMovimentacaoFinanceira", async ([FromServices] Command.Receivers.Write.InsertMovimentacaoFinanceiraReceiver receiver, [FromBody] Command.Write.MovimentacaoFinanceiraCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MovimentacaoFinanceiraEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MovimentacaoFinanceiraEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Sesoes/PostSesoes", async ([FromServices] Command.Receivers.Write.InsertSesoesReceiver receiver, [FromBody] Command.Write.SesoesCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.SesoesEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.SesoesEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/PlanoConta/PostPlanoConta", async ([FromServices] Command.Receivers.Write.InsertPlanoContaReceiver receiver, [FromBody] Command.Write.PlanoContaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.PlanoContaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.PlanoContaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MovimentoFinanceiro/PostMovimentoFinanceiro", async ([FromServices] Command.Receivers.Write.InsertMovimentoFinanceiroReceiver receiver, [FromBody] Command.Write.MovimentoFinanceiroCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MovimentoFinanceiroEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MovimentoFinanceiroEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/RevisaoRegistroSessao/PostRevisaoRegistroSessao", async ([FromServices] Command.Receivers.Write.InsertRevisaoRegistroSessaoReceiver receiver, [FromBody] Command.Write.RevisaoRegistroSessaoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.RevisaoRegistroSessaoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.RevisaoRegistroSessaoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/TemplateResumo/PostTemplateResumo", async ([FromServices] Command.Receivers.Write.InsertTemplateResumoReceiver receiver, [FromBody] Command.Write.TemplateResumoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.TemplateResumoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.TemplateResumoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yFileUpload/PostyFileUpload", async ([FromServices] Command.Receivers.Write.InsertyFileUploadReceiver receiver, [FromBody] Command.Write.yFileUploadCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yFileUploadEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yFileUploadEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/ySaga/PostySaga", async ([FromServices] Command.Receivers.Write.InsertySagaReceiver receiver, [FromBody] Command.Write.ySagaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ySagaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ySagaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/ySagaStep/PostySagaStep", async ([FromServices] Command.Receivers.Write.InsertySagaStepReceiver receiver, [FromBody] Command.Write.ySagaStepCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ySagaStepEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ySagaStepEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yOutbox/PostyOutbox", async ([FromServices] Command.Receivers.Write.InsertyOutboxReceiver receiver, [FromBody] Command.Write.yOutboxCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yOutboxEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yOutboxEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yInbox/PostyInbox", async ([FromServices] Command.Receivers.Write.InsertyInboxReceiver receiver, [FromBody] Command.Write.yInboxCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yInboxEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yInboxEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yToken/PostyToken", async ([FromServices] Command.Receivers.Write.InsertyTokenReceiver receiver, [FromBody] Command.Write.yTokenCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTokenEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTokenEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yTenantApplication/PostyTenantApplication", async ([FromServices] Command.Receivers.Write.InsertyTenantApplicationReceiver receiver, [FromBody] Command.Write.yTenantApplicationCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantApplicationEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantApplicationEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yTenant/PostyTenant", async ([FromServices] Command.Receivers.Write.InsertyTenantReceiver receiver, [FromBody] Command.Write.yTenantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yUser/PostyUser", async ([FromServices] Command.Receivers.Write.InsertyUserReceiver receiver, [FromBody] Command.Write.yUserCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yConfigArcteture/PostyConfigArcteture", async ([FromServices] Command.Receivers.Write.InsertyConfigArctetureReceiver receiver, [FromBody] Command.Write.yConfigArctetureCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yConfigArctetureEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yConfigArctetureEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yConfigNotification/PostyConfigNotification", async ([FromServices] Command.Receivers.Write.InsertyConfigNotificationReceiver receiver, [FromBody] Command.Write.yConfigNotificationCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yConfigNotificationEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yConfigNotificationEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yPerfil/PostyPerfil", async ([FromServices] Command.Receivers.Write.InsertyPerfilReceiver receiver, [FromBody] Command.Write.yPerfilCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yPerfilEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yPerfilEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yModule/PostyModule", async ([FromServices] Command.Receivers.Write.InsertyModuleReceiver receiver, [FromBody] Command.Write.yModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yTenantModule/PostyTenantModule", async ([FromServices] Command.Receivers.Write.InsertyTenantModuleReceiver receiver, [FromBody] Command.Write.yTenantModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yUserModule/PostyUserModule", async ([FromServices] Command.Receivers.Write.InsertyUserModuleReceiver receiver, [FromBody] Command.Write.yUserModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yGrant/PostyGrant", async ([FromServices] Command.Receivers.Write.InsertyGrantReceiver receiver, [FromBody] Command.Write.yGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yPerfilGrant/PostyPerfilGrant", async ([FromServices] Command.Receivers.Write.InsertyPerfilGrantReceiver receiver, [FromBody] Command.Write.yPerfilGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yPerfilGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yPerfilGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yUserGrant/PostyUserGrant", async ([FromServices] Command.Receivers.Write.InsertyUserGrantReceiver receiver, [FromBody] Command.Write.yUserGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/Clinica/PutClinica", async ([FromServices] Command.Receivers.Write.UpdateClinicaReceiver receiver, [FromBody] Command.Write.ClinicaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ClinicaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ClinicaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/Especialidade/PutEspecialidade", async ([FromServices] Command.Receivers.Write.UpdateEspecialidadeReceiver receiver, [FromBody] Command.Write.EspecialidadeCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.EspecialidadeEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.EspecialidadeEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/Profissional/PutProfissional", async ([FromServices] Command.Receivers.Write.UpdateProfissionalReceiver receiver, [FromBody] Command.Write.ProfissionalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ProfissionalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ProfissionalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/DisponibilidadeAgenda/PutDisponibilidadeAgenda", async ([FromServices] Command.Receivers.Write.UpdateDisponibilidadeAgendaReceiver receiver, [FromBody] Command.Write.DisponibilidadeAgendaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.DisponibilidadeAgendaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.DisponibilidadeAgendaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/GrupoServico/PutGrupoServico", async ([FromServices] Command.Receivers.Write.UpdateGrupoServicoReceiver receiver, [FromBody] Command.Write.GrupoServicoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.GrupoServicoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.GrupoServicoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/Servico/PutServico", async ([FromServices] Command.Receivers.Write.UpdateServicoReceiver receiver, [FromBody] Command.Write.ServicoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ServicoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ServicoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/Paciente/PutPaciente", async ([FromServices] Command.Receivers.Write.UpdatePacienteReceiver receiver, [FromBody] Command.Write.PacienteCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.PacienteEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.PacienteEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/MovimentacaoFinanceira/PutMovimentacaoFinanceira", async ([FromServices] Command.Receivers.Write.UpdateMovimentacaoFinanceiraReceiver receiver, [FromBody] Command.Write.MovimentacaoFinanceiraCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MovimentacaoFinanceiraEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MovimentacaoFinanceiraEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/Sesoes/PutSesoes", async ([FromServices] Command.Receivers.Write.UpdateSesoesReceiver receiver, [FromBody] Command.Write.SesoesCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.SesoesEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.SesoesEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/PlanoConta/PutPlanoConta", async ([FromServices] Command.Receivers.Write.UpdatePlanoContaReceiver receiver, [FromBody] Command.Write.PlanoContaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.PlanoContaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.PlanoContaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/MovimentoFinanceiro/PutMovimentoFinanceiro", async ([FromServices] Command.Receivers.Write.UpdateMovimentoFinanceiroReceiver receiver, [FromBody] Command.Write.MovimentoFinanceiroCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MovimentoFinanceiroEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MovimentoFinanceiroEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/RevisaoRegistroSessao/PutRevisaoRegistroSessao", async ([FromServices] Command.Receivers.Write.UpdateRevisaoRegistroSessaoReceiver receiver, [FromBody] Command.Write.RevisaoRegistroSessaoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.RevisaoRegistroSessaoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.RevisaoRegistroSessaoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/TemplateResumo/PutTemplateResumo", async ([FromServices] Command.Receivers.Write.UpdateTemplateResumoReceiver receiver, [FromBody] Command.Write.TemplateResumoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.TemplateResumoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.TemplateResumoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yFileUpload/PutyFileUpload", async ([FromServices] Command.Receivers.Write.UpdateyFileUploadReceiver receiver, [FromBody] Command.Write.yFileUploadCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yFileUploadEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yFileUploadEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/ySaga/PutySaga", async ([FromServices] Command.Receivers.Write.UpdateySagaReceiver receiver, [FromBody] Command.Write.ySagaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ySagaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ySagaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/ySagaStep/PutySagaStep", async ([FromServices] Command.Receivers.Write.UpdateySagaStepReceiver receiver, [FromBody] Command.Write.ySagaStepCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ySagaStepEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ySagaStepEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yOutbox/PutyOutbox", async ([FromServices] Command.Receivers.Write.UpdateyOutboxReceiver receiver, [FromBody] Command.Write.yOutboxCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yOutboxEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yOutboxEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yInbox/PutyInbox", async ([FromServices] Command.Receivers.Write.UpdateyInboxReceiver receiver, [FromBody] Command.Write.yInboxCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yInboxEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yInboxEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yToken/PutyToken", async ([FromServices] Command.Receivers.Write.UpdateyTokenReceiver receiver, [FromBody] Command.Write.yTokenCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTokenEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTokenEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yTenantApplication/PutyTenantApplication", async ([FromServices] Command.Receivers.Write.UpdateyTenantApplicationReceiver receiver, [FromBody] Command.Write.yTenantApplicationCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantApplicationEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantApplicationEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yTenant/PutyTenant", async ([FromServices] Command.Receivers.Write.UpdateyTenantReceiver receiver, [FromBody] Command.Write.yTenantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yUser/PutyUser", async ([FromServices] Command.Receivers.Write.UpdateyUserReceiver receiver, [FromBody] Command.Write.yUserCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yConfigArcteture/PutyConfigArcteture", async ([FromServices] Command.Receivers.Write.UpdateyConfigArctetureReceiver receiver, [FromBody] Command.Write.yConfigArctetureCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yConfigArctetureEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yConfigArctetureEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yConfigNotification/PutyConfigNotification", async ([FromServices] Command.Receivers.Write.UpdateyConfigNotificationReceiver receiver, [FromBody] Command.Write.yConfigNotificationCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yConfigNotificationEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yConfigNotificationEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yPerfil/PutyPerfil", async ([FromServices] Command.Receivers.Write.UpdateyPerfilReceiver receiver, [FromBody] Command.Write.yPerfilCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yPerfilEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yPerfilEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yModule/PutyModule", async ([FromServices] Command.Receivers.Write.UpdateyModuleReceiver receiver, [FromBody] Command.Write.yModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yTenantModule/PutyTenantModule", async ([FromServices] Command.Receivers.Write.UpdateyTenantModuleReceiver receiver, [FromBody] Command.Write.yTenantModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yUserModule/PutyUserModule", async ([FromServices] Command.Receivers.Write.UpdateyUserModuleReceiver receiver, [FromBody] Command.Write.yUserModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yGrant/PutyGrant", async ([FromServices] Command.Receivers.Write.UpdateyGrantReceiver receiver, [FromBody] Command.Write.yGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yPerfilGrant/PutyPerfilGrant", async ([FromServices] Command.Receivers.Write.UpdateyPerfilGrantReceiver receiver, [FromBody] Command.Write.yPerfilGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yPerfilGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yPerfilGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yUserGrant/PutyUserGrant", async ([FromServices] Command.Receivers.Write.UpdateyUserGrantReceiver receiver, [FromBody] Command.Write.yUserGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/Clinica/DeleteClinica", async ([FromServices] Command.Receivers.Write.DeleteClinicaReceiver receiver, [FromBody] Command.Write.ClinicaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ClinicaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ClinicaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/Especialidade/DeleteEspecialidade", async ([FromServices] Command.Receivers.Write.DeleteEspecialidadeReceiver receiver, [FromBody] Command.Write.EspecialidadeCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.EspecialidadeEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.EspecialidadeEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/Profissional/DeleteProfissional", async ([FromServices] Command.Receivers.Write.DeleteProfissionalReceiver receiver, [FromBody] Command.Write.ProfissionalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ProfissionalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ProfissionalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/DisponibilidadeAgenda/DeleteDisponibilidadeAgenda", async ([FromServices] Command.Receivers.Write.DeleteDisponibilidadeAgendaReceiver receiver, [FromBody] Command.Write.DisponibilidadeAgendaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.DisponibilidadeAgendaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.DisponibilidadeAgendaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/GrupoServico/DeleteGrupoServico", async ([FromServices] Command.Receivers.Write.DeleteGrupoServicoReceiver receiver, [FromBody] Command.Write.GrupoServicoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.GrupoServicoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.GrupoServicoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/Servico/DeleteServico", async ([FromServices] Command.Receivers.Write.DeleteServicoReceiver receiver, [FromBody] Command.Write.ServicoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ServicoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ServicoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/Paciente/DeletePaciente", async ([FromServices] Command.Receivers.Write.DeletePacienteReceiver receiver, [FromBody] Command.Write.PacienteCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.PacienteEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.PacienteEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/MovimentacaoFinanceira/DeleteMovimentacaoFinanceira", async ([FromServices] Command.Receivers.Write.DeleteMovimentacaoFinanceiraReceiver receiver, [FromBody] Command.Write.MovimentacaoFinanceiraCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MovimentacaoFinanceiraEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MovimentacaoFinanceiraEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/Sesoes/DeleteSesoes", async ([FromServices] Command.Receivers.Write.DeleteSesoesReceiver receiver, [FromBody] Command.Write.SesoesCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.SesoesEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.SesoesEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/PlanoConta/DeletePlanoConta", async ([FromServices] Command.Receivers.Write.DeletePlanoContaReceiver receiver, [FromBody] Command.Write.PlanoContaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.PlanoContaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.PlanoContaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/MovimentoFinanceiro/DeleteMovimentoFinanceiro", async ([FromServices] Command.Receivers.Write.DeleteMovimentoFinanceiroReceiver receiver, [FromBody] Command.Write.MovimentoFinanceiroCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MovimentoFinanceiroEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MovimentoFinanceiroEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/RevisaoRegistroSessao/DeleteRevisaoRegistroSessao", async ([FromServices] Command.Receivers.Write.DeleteRevisaoRegistroSessaoReceiver receiver, [FromBody] Command.Write.RevisaoRegistroSessaoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.RevisaoRegistroSessaoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.RevisaoRegistroSessaoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/TemplateResumo/DeleteTemplateResumo", async ([FromServices] Command.Receivers.Write.DeleteTemplateResumoReceiver receiver, [FromBody] Command.Write.TemplateResumoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.TemplateResumoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.TemplateResumoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yFileUpload/DeleteyFileUpload", async ([FromServices] Command.Receivers.Write.DeleteyFileUploadReceiver receiver, [FromBody] Command.Write.yFileUploadCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yFileUploadEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yFileUploadEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/ySaga/DeleteySaga", async ([FromServices] Command.Receivers.Write.DeleteySagaReceiver receiver, [FromBody] Command.Write.ySagaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ySagaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ySagaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/ySagaStep/DeleteySagaStep", async ([FromServices] Command.Receivers.Write.DeleteySagaStepReceiver receiver, [FromBody] Command.Write.ySagaStepCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ySagaStepEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ySagaStepEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yOutbox/DeleteyOutbox", async ([FromServices] Command.Receivers.Write.DeleteyOutboxReceiver receiver, [FromBody] Command.Write.yOutboxCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yOutboxEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yOutboxEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yInbox/DeleteyInbox", async ([FromServices] Command.Receivers.Write.DeleteyInboxReceiver receiver, [FromBody] Command.Write.yInboxCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yInboxEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yInboxEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yToken/DeleteyToken", async ([FromServices] Command.Receivers.Write.DeleteyTokenReceiver receiver, [FromBody] Command.Write.yTokenCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTokenEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTokenEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yTenantApplication/DeleteyTenantApplication", async ([FromServices] Command.Receivers.Write.DeleteyTenantApplicationReceiver receiver, [FromBody] Command.Write.yTenantApplicationCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantApplicationEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantApplicationEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yTenant/DeleteyTenant", async ([FromServices] Command.Receivers.Write.DeleteyTenantReceiver receiver, [FromBody] Command.Write.yTenantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yUser/DeleteyUser", async ([FromServices] Command.Receivers.Write.DeleteyUserReceiver receiver, [FromBody] Command.Write.yUserCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yConfigArcteture/DeleteyConfigArcteture", async ([FromServices] Command.Receivers.Write.DeleteyConfigArctetureReceiver receiver, [FromBody] Command.Write.yConfigArctetureCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yConfigArctetureEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yConfigArctetureEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yConfigNotification/DeleteyConfigNotification", async ([FromServices] Command.Receivers.Write.DeleteyConfigNotificationReceiver receiver, [FromBody] Command.Write.yConfigNotificationCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yConfigNotificationEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yConfigNotificationEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yPerfil/DeleteyPerfil", async ([FromServices] Command.Receivers.Write.DeleteyPerfilReceiver receiver, [FromBody] Command.Write.yPerfilCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yPerfilEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yPerfilEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yModule/DeleteyModule", async ([FromServices] Command.Receivers.Write.DeleteyModuleReceiver receiver, [FromBody] Command.Write.yModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yTenantModule/DeleteyTenantModule", async ([FromServices] Command.Receivers.Write.DeleteyTenantModuleReceiver receiver, [FromBody] Command.Write.yTenantModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yUserModule/DeleteyUserModule", async ([FromServices] Command.Receivers.Write.DeleteyUserModuleReceiver receiver, [FromBody] Command.Write.yUserModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yGrant/DeleteyGrant", async ([FromServices] Command.Receivers.Write.DeleteyGrantReceiver receiver, [FromBody] Command.Write.yGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yPerfilGrant/DeleteyPerfilGrant", async ([FromServices] Command.Receivers.Write.DeleteyPerfilGrantReceiver receiver, [FromBody] Command.Write.yPerfilGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yPerfilGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yPerfilGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yUserGrant/DeleteyUserGrant", async ([FromServices] Command.Receivers.Write.DeleteyUserGrantReceiver receiver, [FromBody] Command.Write.yUserGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();



                    app.MapGet("/yapi/getMenu", async (
                        HttpContext context,
                        [FromServices] JwtSettings jwtSettings,
                        [FromServices] Command.Receivers.UseCase.OpenApplicationSessionHandler sessionHandler) =>
                    {
                        const string applicationName = "Clinica";
                        if (!StaticUsageRights.AllowsApplication(context.User))
                        {
                            context.Response.Headers.CacheControl = "no-store";
                            return Results.Json(new
                            {
                                code = "USAGE_PERIOD_REQUIRED",
                                message = "Você não possui um período de uso ativo para este aplicativo. Acesse a Central para contratar ou renovar o acesso.",
                                application = applicationName,
                                financeUrl = "/spa/?app=Central#central-financeiro"
                            }, statusCode: StatusCodes.Status403Forbidden);
                        }
                        var tokenOrigin = context.User.FindFirst("tokenOrigin")?.Value;
                        var tokenApplication = context.User.FindFirst("application")?.Value;
                        var modulesClaim = context.User.Claims.FirstOrDefault(c => c.Type == "userModules")?.Value;
                        var catalogsClaim = context.User.Claims.FirstOrDefault(c => c.Type == "userCatalogs")?.Value;
                        var hasCatalogAccess = (catalogsClaim ?? string.Empty)
                            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .Contains(applicationName, StringComparer.OrdinalIgnoreCase);

                        var isCentralApplication = string.Equals(
                            applicationName,
                            "Central",
                            StringComparison.OrdinalIgnoreCase);
                        var isCurrentApplicationToken = string.Equals(
                                tokenApplication,
                                applicationName,
                                StringComparison.OrdinalIgnoreCase)
                            && (string.Equals(tokenOrigin, "Application", StringComparison.OrdinalIgnoreCase)
                                || (isCentralApplication
                                    && string.Equals(tokenOrigin, "Central", StringComparison.OrdinalIgnoreCase)));

                        if (!isCurrentApplicationToken
                            && !string.IsNullOrWhiteSpace(tokenOrigin))
                        {
                            if (!hasCatalogAccess)
                                return Results.Unauthorized();

                            var tenantIdClaim = context.User.FindFirst("tenantId")?.Value;
                            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                            var email = context.User.FindFirst(ClaimTypes.Email)?.Value;
                            if (!int.TryParse(tenantIdClaim, out var tenantId)
                                || tenantId <= 0
                                || !int.TryParse(userIdClaim, out var userId)
                                || userId <= 0
                                || string.IsNullOrWhiteSpace(email))
                                return Results.Unauthorized();

                            var localUserId = userId;

                            if (!isCentralApplication)
                            {
                                var session = await sessionHandler.ExecuteAsync(
                                    new Command.UseCase.OpenApplicationSessionInputCommand
                                    {
                                        TenantId = tenantId,
                                        TenantDocument = context.User.FindFirst("tenantDocument")?.Value ?? string.Empty,
                                        TenantName = context.User.FindFirst("tenantName")?.Value ?? string.Empty,
                                        UserId = userId,
                                        UserName = context.User.FindFirst("userName")?.Value ?? email,
                                        Email = email
                                    },
                                    context.RequestAborted);

                                if (session.StatusCode is < 200 or >= 300 || session.Data is null)
                                    return Results.BadRequest(session);

                                localUserId = session.Data.UserId;
                            }

                            var claims = new List<Claim>
                            {
                                new(ClaimTypes.NameIdentifier, localUserId.ToString()),
                                new(ClaimTypes.Email, email),
                                new(ClaimTypes.Role, context.User.FindFirst(ClaimTypes.Role)?.Value ?? "Admin"),
                                new("tenantId", tenantId.ToString()),
                                new("userModules", string.Empty),
                                new("userCatalogs", catalogsClaim ?? string.Empty),
                                new("tokenOrigin", isCentralApplication ? "Central" : "Application"),
                                new("application", applicationName),
                                new("tenantDocument", context.User.FindFirst("tenantDocument")?.Value ?? string.Empty),
                                new("tenantName", context.User.FindFirst("tenantName")?.Value ?? string.Empty),
                                new("userName", context.User.FindFirst("userName")?.Value ?? email)
                            };
                            claims.AddRange(context.User.Claims.Where(claim =>
                                claim.Type == Dominio.Commercial.UsageRightClaims.Type
                                || claim.Type.StartsWith("usageUntil.", StringComparison.Ordinal)));
                            context.RequestServices.GetRequiredService<RepositoryInterfaces.Commercial.IUsageRightsRepository>().Synchronize(Dominio.Commercial.UsageRightClaims.Read(context.User).Where(right => StaticUsageRights.Resources.Contains(right.Resource)).ToArray());
                            var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
                            {
                                Subject = new ClaimsIdentity(claims),
                                Expires = StaticUsageRights.TokenExpiry(context.User,
                                    DateTime.UtcNow.AddMinutes(jwtSettings.ExpirationMinutes)),
                                SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                                    new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                                        System.Text.Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                                    Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
                            };
                            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                            context.Response.Headers["X-Yeshua-Application-Token"] =
                                tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
                            context.Response.Headers.CacheControl = "no-store";
                        }

                        if (modulesClaim == null && !hasCatalogAccess)
                            return Results.Unauthorized();

                        var moduleKeys = (modulesClaim ?? string.Empty)
                            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                        var userModules = hasCatalogAccess
                            ? StaticModules.Modules
                                .Where(m => !m.Key.Equals("ADM", StringComparison.OrdinalIgnoreCase))
                                .ToList()
                            : StaticModules.Modules
                                .Where(m => moduleKeys.Contains(m.Key, StringComparer.OrdinalIgnoreCase))
                                .ToList();

                        var result = userModules.Select(m => new
                        {
                            id = m.Key,
                            description = m.Title,
                            children = m.Menus.Select(menu => new
                            {
                                description = menu.Title,
                                endpoint = string.IsNullOrWhiteSpace(menu.Endpoint) ? $"/getMetaData{menu.Title}" : menu.Endpoint,
                                type = string.IsNullOrWhiteSpace(menu.Type) ? "crud" : menu.Type,
                                page = menu.Page,
                                scope = menu.Scope,
                                children = menu.SubMenus.Select(subMenu => new
                                {
                                    description = subMenu.Title,
                                    endpoint = string.IsNullOrWhiteSpace(subMenu.Endpoint) ? $"/getMetaData{subMenu.Title}" : subMenu.Endpoint,
                                    type = string.IsNullOrWhiteSpace(subMenu.Type) ? "crud" : subMenu.Type,
                                    page = subMenu.Page,
                                    scope = subMenu.Scope
                                }).ToList()
                            }).ToList()
                        }).ToList();

                        return Results.Ok(result);
                    }).RequireAuthorization("ApplicationEntry");
            
app.MapPost("/yapi/Clinica/ReadClinica", async ([FromServices] Command.Receivers.Read.ClinicaReadReceiver receiver, [FromBody] Command.Read.ClinicaReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ClinicaDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ClinicaDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Especialidade/ReadEspecialidade", async ([FromServices] Command.Receivers.Read.EspecialidadeReadReceiver receiver, [FromBody] Command.Read.EspecialidadeReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.EspecialidadeDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.EspecialidadeDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Profissional/ReadProfissional", async ([FromServices] Command.Receivers.Read.ProfissionalReadReceiver receiver, [FromBody] Command.Read.ProfissionalReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ProfissionalDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ProfissionalDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/DisponibilidadeAgenda/ReadDisponibilidadeAgenda", async ([FromServices] Command.Receivers.Read.DisponibilidadeAgendaReadReceiver receiver, [FromBody] Command.Read.DisponibilidadeAgendaReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.DisponibilidadeAgendaDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.DisponibilidadeAgendaDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/GrupoServico/ReadGrupoServico", async ([FromServices] Command.Receivers.Read.GrupoServicoReadReceiver receiver, [FromBody] Command.Read.GrupoServicoReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.GrupoServicoDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.GrupoServicoDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Servico/ReadServico", async ([FromServices] Command.Receivers.Read.ServicoReadReceiver receiver, [FromBody] Command.Read.ServicoReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ServicoDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ServicoDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Paciente/ReadPaciente", async ([FromServices] Command.Receivers.Read.PacienteReadReceiver receiver, [FromBody] Command.Read.PacienteReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.PacienteDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.PacienteDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MovimentacaoFinanceira/ReadMovimentacaoFinanceira", async ([FromServices] Command.Receivers.Read.MovimentacaoFinanceiraReadReceiver receiver, [FromBody] Command.Read.MovimentacaoFinanceiraReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MovimentacaoFinanceiraDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MovimentacaoFinanceiraDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Sesoes/ReadSesoes", async ([FromServices] Command.Receivers.Read.SesoesReadReceiver receiver, [FromBody] Command.Read.SesoesReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.SesoesDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.SesoesDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/PlanoConta/ReadPlanoConta", async ([FromServices] Command.Receivers.Read.PlanoContaReadReceiver receiver, [FromBody] Command.Read.PlanoContaReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.PlanoContaDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.PlanoContaDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MovimentoFinanceiro/ReadMovimentoFinanceiro", async ([FromServices] Command.Receivers.Read.MovimentoFinanceiroReadReceiver receiver, [FromBody] Command.Read.MovimentoFinanceiroReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MovimentoFinanceiroDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MovimentoFinanceiroDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/RevisaoRegistroSessao/ReadRevisaoRegistroSessao", async ([FromServices] Command.Receivers.Read.RevisaoRegistroSessaoReadReceiver receiver, [FromBody] Command.Read.RevisaoRegistroSessaoReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.RevisaoRegistroSessaoDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.RevisaoRegistroSessaoDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/TemplateResumo/ReadTemplateResumo", async ([FromServices] Command.Receivers.Read.TemplateResumoReadReceiver receiver, [FromBody] Command.Read.TemplateResumoReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.TemplateResumoDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.TemplateResumoDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yFileUpload/ReadyFileUpload", async ([FromServices] Command.Receivers.Read.yFileUploadReadReceiver receiver, [FromBody] Command.Read.yFileUploadReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yFileUploadDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yFileUploadDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/ySaga/ReadySaga", async ([FromServices] Command.Receivers.Read.ySagaReadReceiver receiver, [FromBody] Command.Read.ySagaReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ySagaDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ySagaDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/ySagaStep/ReadySagaStep", async ([FromServices] Command.Receivers.Read.ySagaStepReadReceiver receiver, [FromBody] Command.Read.ySagaStepReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ySagaStepDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ySagaStepDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yOutbox/ReadyOutbox", async ([FromServices] Command.Receivers.Read.yOutboxReadReceiver receiver, [FromBody] Command.Read.yOutboxReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yOutboxDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yOutboxDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yInbox/ReadyInbox", async ([FromServices] Command.Receivers.Read.yInboxReadReceiver receiver, [FromBody] Command.Read.yInboxReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yInboxDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yInboxDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yToken/ReadyToken", async ([FromServices] Command.Receivers.Read.yTokenReadReceiver receiver, [FromBody] Command.Read.yTokenReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTokenDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTokenDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yTenantApplication/ReadyTenantApplication", async ([FromServices] Command.Receivers.Read.yTenantApplicationReadReceiver receiver, [FromBody] Command.Read.yTenantApplicationReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTenantApplicationDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTenantApplicationDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yTenant/ReadyTenant", async ([FromServices] Command.Receivers.Read.yTenantReadReceiver receiver, [FromBody] Command.Read.yTenantReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTenantDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTenantDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yUser/ReadyUser", async ([FromServices] Command.Receivers.Read.yUserReadReceiver receiver, [FromBody] Command.Read.yUserReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yUserDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yUserDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yConfigArcteture/ReadyConfigArcteture", async ([FromServices] Command.Receivers.Read.yConfigArctetureReadReceiver receiver, [FromBody] Command.Read.yConfigArctetureReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yConfigArctetureDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yConfigArctetureDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yConfigNotification/ReadyConfigNotification", async ([FromServices] Command.Receivers.Read.yConfigNotificationReadReceiver receiver, [FromBody] Command.Read.yConfigNotificationReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yConfigNotificationDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yConfigNotificationDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yPerfil/ReadyPerfil", async ([FromServices] Command.Receivers.Read.yPerfilReadReceiver receiver, [FromBody] Command.Read.yPerfilReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yPerfilDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yPerfilDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yModule/ReadyModule", async ([FromServices] Command.Receivers.Read.yModuleReadReceiver receiver, [FromBody] Command.Read.yModuleReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yModuleDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yModuleDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yTenantModule/ReadyTenantModule", async ([FromServices] Command.Receivers.Read.yTenantModuleReadReceiver receiver, [FromBody] Command.Read.yTenantModuleReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTenantModuleDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTenantModuleDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yUserModule/ReadyUserModule", async ([FromServices] Command.Receivers.Read.yUserModuleReadReceiver receiver, [FromBody] Command.Read.yUserModuleReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yUserModuleDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yUserModuleDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yGrant/ReadyGrant", async ([FromServices] Command.Receivers.Read.yGrantReadReceiver receiver, [FromBody] Command.Read.yGrantReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yGrantDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yGrantDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yPerfilGrant/ReadyPerfilGrant", async ([FromServices] Command.Receivers.Read.yPerfilGrantReadReceiver receiver, [FromBody] Command.Read.yPerfilGrantReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yPerfilGrantDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yPerfilGrantDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yUserGrant/ReadyUserGrant", async ([FromServices] Command.Receivers.Read.yUserGrantReadReceiver receiver, [FromBody] Command.Read.yUserGrantReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yUserGrantDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yUserGrantDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/ReadClinicaGeral", async ([FromServices] Command.Receivers.Read.ClinicaReadQueryGeralReceiver receiver, [FromBody] Command.Read.ClinicaGeralCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ClinicaStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ClinicaStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Especialidade/ReadEspecialidadeGeral", async ([FromServices] Command.Receivers.Read.EspecialidadeReadQueryGeralReceiver receiver, [FromBody] Command.Read.EspecialidadeGeralCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.EspecialidadeStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.EspecialidadeStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Profissional/ReadProfissionalGeral", async ([FromServices] Command.Receivers.Read.ProfissionalReadQueryGeralReceiver receiver, [FromBody] Command.Read.ProfissionalGeralCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ProfissionalStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ProfissionalStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/DisponibilidadeAgenda/ReadDisponibilidadeAgendaGeral", async ([FromServices] Command.Receivers.Read.DisponibilidadeAgendaReadQueryGeralReceiver receiver, [FromBody] Command.Read.DisponibilidadeAgendaGeralCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.DisponibilidadeAgendaStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.DisponibilidadeAgendaStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/GrupoServico/ReadGrupoServicoGeral", async ([FromServices] Command.Receivers.Read.GrupoServicoReadQueryGeralReceiver receiver, [FromBody] Command.Read.GrupoServicoGeralCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.GrupoServicoStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.GrupoServicoStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Servico/ReadServicoGeral", async ([FromServices] Command.Receivers.Read.ServicoReadQueryGeralReceiver receiver, [FromBody] Command.Read.ServicoGeralCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ServicoStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ServicoStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Paciente/ReadPacienteGeral", async ([FromServices] Command.Receivers.Read.PacienteReadQueryGeralReceiver receiver, [FromBody] Command.Read.PacienteGeralCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.PacienteStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.PacienteStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MovimentacaoFinanceira/ReadMovimentacaoFinanceiraGeral", async ([FromServices] Command.Receivers.Read.MovimentacaoFinanceiraReadQueryGeralReceiver receiver, [FromBody] Command.Read.MovimentacaoFinanceiraGeralCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MovimentacaoFinanceiraStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MovimentacaoFinanceiraStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Sesoes/ReadSesoesGeral", async ([FromServices] Command.Receivers.Read.SesoesReadQueryGeralReceiver receiver, [FromBody] Command.Read.SesoesGeralCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.SesoesStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.SesoesStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/PlanoConta/ReadPlanoContaGeral", async ([FromServices] Command.Receivers.Read.PlanoContaReadQueryGeralReceiver receiver, [FromBody] Command.Read.PlanoContaGeralCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.PlanoContaStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.PlanoContaStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MovimentoFinanceiro/ReadMovimentoFinanceiroGeral", async ([FromServices] Command.Receivers.Read.MovimentoFinanceiroReadQueryGeralReceiver receiver, [FromBody] Command.Read.MovimentoFinanceiroGeralCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MovimentoFinanceiroStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MovimentoFinanceiroStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/RevisaoRegistroSessao/ReadRevisaoRegistroSessaoGeral", async ([FromServices] Command.Receivers.Read.RevisaoRegistroSessaoReadQueryGeralReceiver receiver, [FromBody] Command.Read.RevisaoRegistroSessaoGeralCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.RevisaoRegistroSessaoStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.RevisaoRegistroSessaoStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yOutbox/ReadyOutboxProximaPendente", async ([FromServices] Command.Receivers.Read.yOutboxReadQueryProximaPendenteReceiver receiver, [FromBody] Command.Read.yOutboxProximaPendenteCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yOutboxStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yOutboxStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/ClinicaReadFKTenantID", async ([FromServices] Command.Receivers.Read.ClinicaReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Clinica/ClinicaReadFKUserId", async ([FromServices] Command.Receivers.Read.ClinicaReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Especialidade/EspecialidadeReadFKTenantID", async ([FromServices] Command.Receivers.Read.EspecialidadeReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Especialidade/EspecialidadeReadFKUserId", async ([FromServices] Command.Receivers.Read.EspecialidadeReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Profissional/ProfissionalReadFKEspecialidadeId", async ([FromServices] Command.Receivers.Read.ProfissionalReadFKEspecialidadeIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Profissional/ProfissionalReadFKTenantID", async ([FromServices] Command.Receivers.Read.ProfissionalReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Profissional/ProfissionalReadFKUserId", async ([FromServices] Command.Receivers.Read.ProfissionalReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Profissional/ProfissionalReadFKUsuarioAcessoId", async ([FromServices] Command.Receivers.Read.ProfissionalReadFKUsuarioAcessoIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Profissional/ProfissionalReadFKServicoHabitualId", async ([FromServices] Command.Receivers.Read.ProfissionalReadFKServicoHabitualIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/DisponibilidadeAgenda/DisponibilidadeAgendaReadFKProfissionalId", async ([FromServices] Command.Receivers.Read.DisponibilidadeAgendaReadFKProfissionalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/DisponibilidadeAgenda/DisponibilidadeAgendaReadFKTenantID", async ([FromServices] Command.Receivers.Read.DisponibilidadeAgendaReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/DisponibilidadeAgenda/DisponibilidadeAgendaReadFKUserId", async ([FromServices] Command.Receivers.Read.DisponibilidadeAgendaReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/GrupoServico/GrupoServicoReadFKTenantID", async ([FromServices] Command.Receivers.Read.GrupoServicoReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/GrupoServico/GrupoServicoReadFKUserId", async ([FromServices] Command.Receivers.Read.GrupoServicoReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Servico/ServicoReadFKGrupoServicoId", async ([FromServices] Command.Receivers.Read.ServicoReadFKGrupoServicoIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Servico/ServicoReadFKTenantID", async ([FromServices] Command.Receivers.Read.ServicoReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Servico/ServicoReadFKUserId", async ([FromServices] Command.Receivers.Read.ServicoReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Servico/ServicoReadFKTemplateResumoId", async ([FromServices] Command.Receivers.Read.ServicoReadFKTemplateResumoIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Paciente/PacienteReadFKTenantID", async ([FromServices] Command.Receivers.Read.PacienteReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Paciente/PacienteReadFKUserId", async ([FromServices] Command.Receivers.Read.PacienteReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MovimentacaoFinanceira/MovimentacaoFinanceiraReadFKPacienteId", async ([FromServices] Command.Receivers.Read.MovimentacaoFinanceiraReadFKPacienteIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MovimentacaoFinanceira/MovimentacaoFinanceiraReadFKServicoId", async ([FromServices] Command.Receivers.Read.MovimentacaoFinanceiraReadFKServicoIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MovimentacaoFinanceira/MovimentacaoFinanceiraReadFKTenantID", async ([FromServices] Command.Receivers.Read.MovimentacaoFinanceiraReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MovimentacaoFinanceira/MovimentacaoFinanceiraReadFKUserId", async ([FromServices] Command.Receivers.Read.MovimentacaoFinanceiraReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Sesoes/SesoesReadFKPacienteId", async ([FromServices] Command.Receivers.Read.SesoesReadFKPacienteIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Sesoes/SesoesReadFKServicoId", async ([FromServices] Command.Receivers.Read.SesoesReadFKServicoIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Sesoes/SesoesReadFKMovimentacaoFinanceiraId", async ([FromServices] Command.Receivers.Read.SesoesReadFKMovimentacaoFinanceiraIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Sesoes/SesoesReadFKProfissionalId", async ([FromServices] Command.Receivers.Read.SesoesReadFKProfissionalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Sesoes/SesoesReadFKTenantID", async ([FromServices] Command.Receivers.Read.SesoesReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Sesoes/SesoesReadFKUserId", async ([FromServices] Command.Receivers.Read.SesoesReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Sesoes/SesoesReadFKRegistroFinalizadoPorUserId", async ([FromServices] Command.Receivers.Read.SesoesReadFKRegistroFinalizadoPorUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/PlanoConta/PlanoContaReadFKTenantID", async ([FromServices] Command.Receivers.Read.PlanoContaReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/PlanoConta/PlanoContaReadFKUserId", async ([FromServices] Command.Receivers.Read.PlanoContaReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MovimentoFinanceiro/MovimentoFinanceiroReadFKContaDebitoId", async ([FromServices] Command.Receivers.Read.MovimentoFinanceiroReadFKContaDebitoIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MovimentoFinanceiro/MovimentoFinanceiroReadFKTenantID", async ([FromServices] Command.Receivers.Read.MovimentoFinanceiroReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MovimentoFinanceiro/MovimentoFinanceiroReadFKUserId", async ([FromServices] Command.Receivers.Read.MovimentoFinanceiroReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/RevisaoRegistroSessao/RevisaoRegistroSessaoReadFKSessaoId", async ([FromServices] Command.Receivers.Read.RevisaoRegistroSessaoReadFKSessaoIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/RevisaoRegistroSessao/RevisaoRegistroSessaoReadFKAutorUserId", async ([FromServices] Command.Receivers.Read.RevisaoRegistroSessaoReadFKAutorUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/RevisaoRegistroSessao/RevisaoRegistroSessaoReadFKTenantID", async ([FromServices] Command.Receivers.Read.RevisaoRegistroSessaoReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/RevisaoRegistroSessao/RevisaoRegistroSessaoReadFKUserId", async ([FromServices] Command.Receivers.Read.RevisaoRegistroSessaoReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/TemplateResumo/TemplateResumoReadFKTenantID", async ([FromServices] Command.Receivers.Read.TemplateResumoReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/TemplateResumo/TemplateResumoReadFKUserId", async ([FromServices] Command.Receivers.Read.TemplateResumoReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yFileUpload/yFileUploadReadFKTenantID", async ([FromServices] Command.Receivers.Read.yFileUploadReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yFileUpload/yFileUploadReadFKUserId", async ([FromServices] Command.Receivers.Read.yFileUploadReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ySaga/ySagaReadFKTenantID", async ([FromServices] Command.Receivers.Read.ySagaReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ySaga/ySagaReadFKUserId", async ([FromServices] Command.Receivers.Read.ySagaReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ySagaStep/ySagaStepReadFKSagaId", async ([FromServices] Command.Receivers.Read.ySagaStepReadFKSagaIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ySagaStep/ySagaStepReadFKTenantID", async ([FromServices] Command.Receivers.Read.ySagaStepReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ySagaStep/ySagaStepReadFKUserId", async ([FromServices] Command.Receivers.Read.ySagaStepReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yOutbox/yOutboxReadFKSagaId", async ([FromServices] Command.Receivers.Read.yOutboxReadFKSagaIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yOutbox/yOutboxReadFKSagaStepId", async ([FromServices] Command.Receivers.Read.yOutboxReadFKSagaStepIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yOutbox/yOutboxReadFKTenantID", async ([FromServices] Command.Receivers.Read.yOutboxReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yOutbox/yOutboxReadFKUserId", async ([FromServices] Command.Receivers.Read.yOutboxReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yInbox/yInboxReadFKSagaId", async ([FromServices] Command.Receivers.Read.yInboxReadFKSagaIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yInbox/yInboxReadFKSagaStepId", async ([FromServices] Command.Receivers.Read.yInboxReadFKSagaStepIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yInbox/yInboxReadFKTenantID", async ([FromServices] Command.Receivers.Read.yInboxReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yInbox/yInboxReadFKUserId", async ([FromServices] Command.Receivers.Read.yInboxReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yToken/yTokenReadFKTenantID", async ([FromServices] Command.Receivers.Read.yTokenReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yToken/yTokenReadFKUserId", async ([FromServices] Command.Receivers.Read.yTokenReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yTenantApplication/yTenantApplicationReadFKTenantID", async ([FromServices] Command.Receivers.Read.yTenantApplicationReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yTenantApplication/yTenantApplicationReadFKUserId", async ([FromServices] Command.Receivers.Read.yTenantApplicationReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUser/yUserReadFKTenantID", async ([FromServices] Command.Receivers.Read.yUserReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yConfigArcteture/yConfigArctetureReadFKTenantID", async ([FromServices] Command.Receivers.Read.yConfigArctetureReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yConfigArcteture/yConfigArctetureReadFKUserId", async ([FromServices] Command.Receivers.Read.yConfigArctetureReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yConfigNotification/yConfigNotificationReadFKTenantID", async ([FromServices] Command.Receivers.Read.yConfigNotificationReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yConfigNotification/yConfigNotificationReadFKUserId", async ([FromServices] Command.Receivers.Read.yConfigNotificationReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yPerfil/yPerfilReadFKTenantID", async ([FromServices] Command.Receivers.Read.yPerfilReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yPerfil/yPerfilReadFKUserId", async ([FromServices] Command.Receivers.Read.yPerfilReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yTenantModule/yTenantModuleReadFKModuleId", async ([FromServices] Command.Receivers.Read.yTenantModuleReadFKModuleIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yTenantModule/yTenantModuleReadFKTenantID", async ([FromServices] Command.Receivers.Read.yTenantModuleReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yTenantModule/yTenantModuleReadFKUserId", async ([FromServices] Command.Receivers.Read.yTenantModuleReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserModule/yUserModuleReadFKModuleId", async ([FromServices] Command.Receivers.Read.yUserModuleReadFKModuleIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserModule/yUserModuleReadFKUserId", async ([FromServices] Command.Receivers.Read.yUserModuleReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserModule/yUserModuleReadFKTenantID", async ([FromServices] Command.Receivers.Read.yUserModuleReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yGrant/yGrantReadFKTenantID", async ([FromServices] Command.Receivers.Read.yGrantReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yGrant/yGrantReadFKUserId", async ([FromServices] Command.Receivers.Read.yGrantReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yPerfilGrant/yPerfilGrantReadFKPerfilId", async ([FromServices] Command.Receivers.Read.yPerfilGrantReadFKPerfilIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yPerfilGrant/yPerfilGrantReadFKGrantId", async ([FromServices] Command.Receivers.Read.yPerfilGrantReadFKGrantIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yPerfilGrant/yPerfilGrantReadFKTenantID", async ([FromServices] Command.Receivers.Read.yPerfilGrantReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yPerfilGrant/yPerfilGrantReadFKUserId", async ([FromServices] Command.Receivers.Read.yPerfilGrantReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserGrant/yUserGrantReadFKPerfilId", async ([FromServices] Command.Receivers.Read.yUserGrantReadFKPerfilIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserGrant/yUserGrantReadFKGrantId", async ([FromServices] Command.Receivers.Read.yUserGrantReadFKGrantIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserGrant/yUserGrantReadFKTenantID", async ([FromServices] Command.Receivers.Read.yUserGrantReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserGrant/yUserGrantReadFKUserId", async ([FromServices] Command.Receivers.Read.yUserGrantReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapGet("/yapi/getMetaDataClinica", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "Clinica",
        entityDescription = "Clinica",
        source = new
        {
            kind = "table",
            name = "Clinica"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/Clinica/ReadClinicaGeral",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome da Clínica", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "telefone", label = "Telefone de Contato", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "nome", label = "Nome da Clínica", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nome", label = "Nome da Clínica", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "endereco", label = "Endereço da Clínica", type = "string", required = true, editable = true, maxLength = 250, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "telefone", label = "Telefone de Contato", type = "string", required = true, editable = true, maxLength = 20, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tipoestrutura", label = "Estrutura da clínica", type = "enum", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Individual" }, new { value = 2, display = "Equipe" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/Clinica/PostClinica",
            read = "/Clinica/ReadClinica",
            update = "/Clinica/PutClinica",
            delete = "/Clinica/DeleteClinica"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataEspecialidade", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "Especialidade",
        entityDescription = "Especialidade",
        source = new
        {
            kind = "table",
            name = "Especialidade"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/Especialidade/ReadEspecialidadeGeral",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "descricao", label = "Descrição da Especialidade", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "descricao", label = "Descrição da Especialidade", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "descricao", label = "Descrição da Especialidade", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/Especialidade/PostEspecialidade",
            read = "/Especialidade/ReadEspecialidade",
            update = "/Especialidade/PutEspecialidade",
            delete = "/Especialidade/DeleteEspecialidade"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataProfissional", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "Profissional",
        entityDescription = "Profissional",
        source = new
        {
            kind = "table",
            name = "Profissional"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/Profissional/ReadProfissionalGeral",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome do Profissional", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "telefone", label = "Telefone do Profissional", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "nome", label = "Nome do Profissional", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                especialidadeid = "/Profissional/ProfissionalReadFKEspecialidadeId",
                servicohabitualid = "/Profissional/ProfissionalReadFKServicoHabitualId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nome", label = "Nome do Profissional", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "especialidadeid", label = "Especialidade do Profissional", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataEspecialidade", fksDisplayFields = new string[]{ "descricao" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "telefone", label = "Telefone do Profissional", type = "string", required = true, editable = true, maxLength = 20, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "servicohabitualid", label = "Serviço habitual", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataServico", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 especialidadeid = "/Profissional/ProfissionalReadFKEspecialidadeId",
                 servicohabitualid = "/Profissional/ProfissionalReadFKServicoHabitualId",
            create = "/Profissional/PostProfissional",
            read = "/Profissional/ReadProfissional",
            update = "/Profissional/PutProfissional",
            delete = "/Profissional/DeleteProfissional"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataDisponibilidadeAgenda", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "DisponibilidadeAgenda",
        entityDescription = "DisponibilidadeAgenda",
        source = new
        {
            kind = "table",
            name = "DisponibilidadeAgenda"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/DisponibilidadeAgenda/ReadDisponibilidadeAgendaGeral",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "profissionalid", label = "Profissional", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataProfissional", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "datahora", label = "Horário Disponível", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "profissionalid", label = "Profissional", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataProfissional", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "datahora", label = "Horário Disponível", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                profissionalid = "/DisponibilidadeAgenda/DisponibilidadeAgendaReadFKProfissionalId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "profissionalid", label = "Profissional", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataProfissional", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "datahora", label = "Horário Disponível", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 profissionalid = "/DisponibilidadeAgenda/DisponibilidadeAgendaReadFKProfissionalId",
            create = "/DisponibilidadeAgenda/PostDisponibilidadeAgenda",
            read = "/DisponibilidadeAgenda/ReadDisponibilidadeAgenda",
            update = "/DisponibilidadeAgenda/PutDisponibilidadeAgenda",
            delete = "/DisponibilidadeAgenda/DeleteDisponibilidadeAgenda"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataGrupoServico", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "GrupoServico",
        entityDescription = "GrupoServico",
        source = new
        {
            kind = "table",
            name = "GrupoServico"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/GrupoServico/ReadGrupoServicoGeral",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "descricao", label = "Descrição do Grupo de Serviços", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "descricao", label = "Descrição do Grupo de Serviços", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "descricao", label = "Descrição do Grupo de Serviços", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/GrupoServico/PostGrupoServico",
            read = "/GrupoServico/ReadGrupoServico",
            update = "/GrupoServico/PutGrupoServico",
            delete = "/GrupoServico/DeleteGrupoServico"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataServico", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "Servico",
        entityDescription = "Servico",
        source = new
        {
            kind = "table",
            name = "Servico"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/Servico/ReadServicoGeral",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome do Serviço", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valor", label = "Valor do Serviço", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "modeloconsulta", label = "Modelo da consulta", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Psicologia completa" }, new { value = 2, display = "Registro simplificado" },}, },
            },
            filterFields = new[]
            {
                new { id = "nome", label = "Nome do Serviço", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                gruposervicoid = "/Servico/ServicoReadFKGrupoServicoId",
                templateresumoid = "/Servico/ServicoReadFKTemplateResumoId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "gruposervicoid", label = "Grupo de Serviço", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataGrupoServico", fksDisplayFields = new string[]{ "descricao" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nome", label = "Nome do Serviço", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valor", label = "Valor do Serviço", type = "Decimal", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "modeloconsulta", label = "Modelo da consulta", type = "enum", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Psicologia completa" }, new { value = 2, display = "Registro simplificado" },}, },
            new { id = "templateresumoid", label = "Template padrão do resumo", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataTemplateResumo", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 gruposervicoid = "/Servico/ServicoReadFKGrupoServicoId",
                 templateresumoid = "/Servico/ServicoReadFKTemplateResumoId",
            create = "/Servico/PostServico",
            read = "/Servico/ReadServico",
            update = "/Servico/PutServico",
            delete = "/Servico/DeleteServico"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataPaciente", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "Paciente",
        entityDescription = "Paciente",
        source = new
        {
            kind = "table",
            name = "Paciente"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/Paciente/ReadPacienteGeral",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome do Paciente", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "telefone", label = "Telefone de Contato", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "datanascimento", label = "Data de nascimento", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "nome", label = "Nome do Paciente", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "telefone", label = "Telefone de Contato", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nome", label = "Nome do Paciente", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "telefone", label = "Telefone de Contato", type = "string", required = true, editable = true, maxLength = 20, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "datanascimento", label = "Data de nascimento", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "genero", label = "Gênero", type = "enum", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Masculino" }, new { value = 2, display = "Feminino" }, new { value = 3, display = "Outros" },}, },
            new { id = "escolaridade", label = "Escolaridade", type = "string", required = false, editable = true, maxLength = 60, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "profissao", label = "Profissão", type = "string", required = false, editable = true, maxLength = 60, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "endereco", label = "Endereço", type = "string", required = false, editable = true, maxLength = 250, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nomeresponsavel", label = "Nome do responsável", type = "string", required = false, editable = true, maxLength = 250, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "telefoneresponsavel", label = "Telefone do responsável", type = "string", required = false, editable = true, maxLength = 15, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "observacao", label = "Observações", type = "memo", required = false, editable = true, maxLength = 2000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/Paciente/PostPaciente",
            read = "/Paciente/ReadPaciente",
            update = "/Paciente/PutPaciente",
            delete = "/Paciente/DeletePaciente"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataMovimentacaoFinanceira", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "MovimentacaoFinanceira",
        entityDescription = "MovimentacaoFinanceira",
        source = new
        {
            kind = "table",
            name = "MovimentacaoFinanceira"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/MovimentacaoFinanceira/ReadMovimentacaoFinanceiraGeral",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pacienteid", label = "Paciente", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataPaciente", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valor", label = "Valor da Transação", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tipomovimentacao", label = "Tipo de Movimentação", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebimento" }, new { value = 2, display = "Pagamento" },}, },
                new { id = "datamovimentacao", label = "Data da Movimentação", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "pacienteid", label = "Paciente", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataPaciente", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "datamovimentacao", label = "Data da Movimentação", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                pacienteid = "/MovimentacaoFinanceira/MovimentacaoFinanceiraReadFKPacienteId",
                servicoid = "/MovimentacaoFinanceira/MovimentacaoFinanceiraReadFKServicoId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "pacienteid", label = "Paciente", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataPaciente", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "servicoid", label = "Serviço", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataServico", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valor", label = "Valor da Transação", type = "Decimal", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tipomovimentacao", label = "Tipo de Movimentação", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebimento" }, new { value = 2, display = "Pagamento" },}, },
            new { id = "datamovimentacao", label = "Data da Movimentação", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "saldoatual", label = "Saldo Atual", type = "Decimal", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 pacienteid = "/MovimentacaoFinanceira/MovimentacaoFinanceiraReadFKPacienteId",
                 servicoid = "/MovimentacaoFinanceira/MovimentacaoFinanceiraReadFKServicoId",
            create = "/MovimentacaoFinanceira/PostMovimentacaoFinanceira",
            read = "/MovimentacaoFinanceira/ReadMovimentacaoFinanceira",
            update = "/MovimentacaoFinanceira/PutMovimentacaoFinanceira",
            delete = "/MovimentacaoFinanceira/DeleteMovimentacaoFinanceira"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataSesoes", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "Sesoes",
        entityDescription = "Sesoes",
        source = new
        {
            kind = "table",
            name = "Sesoes"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/Sesoes/ReadSesoesGeral",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pacienteid", label = "Paciente", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataPaciente", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "datainicio", label = "Data Inicio", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "datafim", label = "Data Fim", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "statusagendamento", label = "Status do Agendamento", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "EmConciliacaoDeHorarios" }, new { value = 1, display = "Confirmada" }, new { value = 2, display = "Realizada" }, new { value = 3, display = "Cancelada" }, new { value = 4, display = "NaoCompareceu" },}, },
            },
            filterFields = new[]
            {
                new { id = "pacienteid", label = "Paciente", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataPaciente", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "datainicio", label = "Data Inicio", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                pacienteid = "/Sesoes/SesoesReadFKPacienteId",
                servicoid = "/Sesoes/SesoesReadFKServicoId",
                movimentacaofinanceiraid = "/Sesoes/SesoesReadFKMovimentacaoFinanceiraId",
                profissionalid = "/Sesoes/SesoesReadFKProfissionalId",
                registrofinalizadoporuserid = "/Sesoes/SesoesReadFKRegistroFinalizadoPorUserId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "pacienteid", label = "Paciente", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Agenda", isFk = true, endPontGetMetadata = "/getMetaDataPaciente", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "datainicio", label = "Data Inicio", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Agenda", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "datafim", label = "Data Fim", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Agenda", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "statusagendamento", label = "Status do Agendamento", type = "enum", required = false, editable = true, maxLength = 0, displaygroup = "Agenda", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "EmConciliacaoDeHorarios" }, new { value = 1, display = "Confirmada" }, new { value = 2, display = "Realizada" }, new { value = 3, display = "Cancelada" }, new { value = 4, display = "NaoCompareceu" },}, },
            new { id = "statusprontuario", label = "Status Prontuario", type = "enum", required = false, editable = true, maxLength = 0, displaygroup = "Agenda", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Cancelou" }, new { value = 1, display = "Nao Compareceu" }, new { value = 2, display = "Pendente" }, new { value = 3, display = "Concluido" },}, },
            new { id = "prontuario", label = "Prontuario", type = "memo", required = false, editable = true, maxLength = 8000, displaygroup = "Atendimento", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "queixaprincipal", label = "Queixa Principal", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Atendimento", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "registrodocumental", label = "Registro Documental", type = "memo", required = false, editable = true, maxLength = 8000, displaygroup = "Atendimento", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sintomasrelatados", label = "Sintomas relatados", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Atendimento", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "mudancasdesdeultimasessaao", label = "Mudanças desde a última sessão", type = "enum", required = false, editable = true, maxLength = 0, displaygroup = "Atendimento", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Menteve" }, new { value = 2, display = "Melhora" }, new { value = 3, display = "Piora" }, new { value = 4, display = "Eventos novos" },}, },
            new { id = "comportamentoobservado", label = "Comportamento observado durante a sessão", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Observações Clínicas", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "estadoemocionalgeral", label = "Estado emocional geral", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Observações Clínicas", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "discursopensamentos", label = "Discurso e pensamentos", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Observações Clínicas", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "usomedicacao", label = "Uso de Medicação", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Observações Clínicas", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tecnicasutilizadas", label = "Técnicas utilizadas", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Estratégias", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "questionamentosreflexoesabordadas", label = "Questionamentos e reflexões abordadas", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Estratégias", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "exerciciostarefassugeridas", label = "Exercícios ou tarefas de casa sugeridas", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Estratégias", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "diagnoosticohipotesediagnoostica", label = "Diagnóstico ou Hipótese Diagnóstica", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Diagnóstico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "objetivoscurtoprazo", label = "Objetivos a curto prazo", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Plano Terapêutico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "objetivoslongoprazo", label = "Objetivos a longo prazo", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Plano Terapêutico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "frequenciasugeridasessooes", label = "Frequência sugerida das sessões", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Plano Terapêutico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "encaminhamentooutrosprofissionais", label = "Encaminhamento para outros profissionais", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Plano Terapêutico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "informacoesrelevantesfuturasconsultas", label = "Informações relevantes que podem ser úteis em futuras consultas", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Anotações Extras", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "feedbackpacientesobreprocessoterapeeutico", label = "Feedback do paciente sobre o processo terapêutico", type = "memo", required = false, editable = true, maxLength = 1000, displaygroup = "Anotações Extras", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "IDs", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "servicoid", label = "Serviço", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "IDs", isFk = true, endPontGetMetadata = "/getMetaDataServico", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "movimentacaofinanceiraid", label = "Financeiro", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "IDs", isFk = true, endPontGetMetadata = "/getMetaDataMovimentacaoFinanceira", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "profissionalid", label = "Profissional", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "IDs", isFk = true, endPontGetMetadata = "/getMetaDataProfissional", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "atendimentoiniciadoem", label = "Início real", type = "DateTime", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "atendimentoencerradoem", label = "Fim real", type = "DateTime", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "versaoatendimento", label = "Versão", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "registrofinalizadoem", label = "Registro finalizado em", type = "DateTime", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "registrofinalizadoporuserid", label = "Revisado por", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayUser", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sugestoesincorporadas", label = "Origem das sugestões", type = "memo", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "serviconome", label = "Serviço no agendamento", type = "string", required = false, editable = false, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "modeloconsulta", label = "Modelo da consulta", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "versaomodeloconsulta", label = "Versão do modelo", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 pacienteid = "/Sesoes/SesoesReadFKPacienteId",
                 servicoid = "/Sesoes/SesoesReadFKServicoId",
                 movimentacaofinanceiraid = "/Sesoes/SesoesReadFKMovimentacaoFinanceiraId",
                 profissionalid = "/Sesoes/SesoesReadFKProfissionalId",
                 registrofinalizadoporuserid = "/Sesoes/SesoesReadFKRegistroFinalizadoPorUserId",
            create = "/Sesoes/PostSesoes",
            read = "/Sesoes/ReadSesoes",
            update = "/Sesoes/PutSesoes",
            delete = "/Sesoes/DeleteSesoes"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataPlanoConta", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "PlanoConta",
        entityDescription = "PlanoConta",
        source = new
        {
            kind = "table",
            name = "PlanoConta"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/PlanoConta/ReadPlanoContaGeral",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "codigo", label = "Código da Conta", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome da Conta", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tipo", label = "Tipo da Conta", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Ativo" }, new { value = 2, display = "Passivo" }, new { value = 3, display = "Receita" }, new { value = 4, display = "Despesa" },}, },
            },
            filterFields = new[]
            {
                new { id = "nome", label = "Nome da Conta", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "codigo", label = "Código da Conta", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "codigo", label = "Código da Conta", type = "string", required = true, editable = true, maxLength = 20, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nome", label = "Nome da Conta", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tipo", label = "Tipo da Conta", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Ativo" }, new { value = 2, display = "Passivo" }, new { value = 3, display = "Receita" }, new { value = 4, display = "Despesa" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/PlanoConta/PostPlanoConta",
            read = "/PlanoConta/ReadPlanoConta",
            update = "/PlanoConta/PutPlanoConta",
            delete = "/PlanoConta/DeletePlanoConta"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataMovimentoFinanceiro", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "MovimentoFinanceiro",
        entityDescription = "MovimentoFinanceiro",
        source = new
        {
            kind = "table",
            name = "MovimentoFinanceiro"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/MovimentoFinanceiro/ReadMovimentoFinanceiroGeral",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "idorigem", label = "Identificador de Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valor", label = "Valor do Movimento", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "datamovimento", label = "Data do Movimento", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status do Movimento", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Pendente" }, new { value = 2, display = "Liquidado" }, new { value = 3, display = "Estornado" },}, },
            },
            filterFields = new[]
            {
                new { id = "idorigem", label = "Identificador de Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "datamovimento", label = "Data do Movimento", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                contadebitoid = "/MovimentoFinanceiro/MovimentoFinanceiroReadFKContaDebitoId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "idorigem", label = "Identificador de Origem", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "contadebitoid", label = "Conta Débito", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataPlanoConta", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valor", label = "Valor do Movimento", type = "Decimal", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "datamovimento", label = "Data do Movimento", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "datavencimento", label = "Data de Vencimento", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status do Movimento", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Pendente" }, new { value = 2, display = "Liquidado" }, new { value = 3, display = "Estornado" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 contadebitoid = "/MovimentoFinanceiro/MovimentoFinanceiroReadFKContaDebitoId",
            create = "/MovimentoFinanceiro/PostMovimentoFinanceiro",
            read = "/MovimentoFinanceiro/ReadMovimentoFinanceiro",
            update = "/MovimentoFinanceiro/PutMovimentoFinanceiro",
            delete = "/MovimentoFinanceiro/DeleteMovimentoFinanceiro"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataRevisaoRegistroSessao", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "RevisaoRegistroSessao",
        entityDescription = "RevisaoRegistroSessao",
        source = new
        {
            kind = "table",
            name = "RevisaoRegistroSessao"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/RevisaoRegistroSessao/ReadRevisaoRegistroSessaoGeral",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sessaoid", label = "Sessão", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataSesoes", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "versao", label = "Versão", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "revisadoem", label = "Revisado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "sessaoid", label = "Sessão", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataSesoes", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                sessaoid = "/RevisaoRegistroSessao/RevisaoRegistroSessaoReadFKSessaoId",
                autoruserid = "/RevisaoRegistroSessao/RevisaoRegistroSessaoReadFKAutorUserId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sessaoid", label = "Sessão", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataSesoes", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "versao", label = "Versão", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "autoruserid", label = "Autor", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayUser", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "revisadoem", label = "Revisado em", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "motivo", label = "Motivo da correção", type = "string", required = false, editable = true, maxLength = 1000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "registro", label = "Registro revisado", type = "memo", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 sessaoid = "/RevisaoRegistroSessao/RevisaoRegistroSessaoReadFKSessaoId",
                 autoruserid = "/RevisaoRegistroSessao/RevisaoRegistroSessaoReadFKAutorUserId",
            create = "/RevisaoRegistroSessao/PostRevisaoRegistroSessao",
            read = "/RevisaoRegistroSessao/ReadRevisaoRegistroSessao",
            update = "/RevisaoRegistroSessao/PutRevisaoRegistroSessao",
            delete = "/RevisaoRegistroSessao/DeleteRevisaoRegistroSessao"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataTemplateResumo", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "TemplateResumo",
        entityDescription = "Template de resumo",
        source = new
        {
            kind = "table",
            name = "TemplateResumo"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/TemplateResumo/ReadTemplateResumo",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "configuracaojson", label = "Instruções por campo", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ativo", label = "Ativo", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "configuracaojson", label = "Instruções por campo", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ativo", label = "Ativo", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nome", label = "Nome", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "configuracaojson", label = "Instruções por campo", type = "memo", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ativo", label = "Ativo", type = "bool", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/TemplateResumo/PostTemplateResumo",
            read = "/TemplateResumo/ReadTemplateResumo",
            update = "/TemplateResumo/PutTemplateResumo",
            delete = "/TemplateResumo/DeleteTemplateResumo"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayFileUpload", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yFileUpload",
        entityDescription = "yFileUpload",
        source = new
        {
            kind = "table",
            name = "yFileUpload"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yFileUpload/ReadyFileUpload",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Tipo do Arquivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status do Upload", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Completed" }, new { value = 2, display = "Failed" },}, },
                new { id = "filepath", label = "Caminho do Arquivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "filesize", label = "Tamanho do Arquivo", type = "long", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entitytype", label = "Entity Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entityid", label = "Entity Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "completedat", label = "Finalizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Tipo do Arquivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status do Upload", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Completed" }, new { value = 2, display = "Failed" },}, },
                new { id = "filepath", label = "Caminho do Arquivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "filesize", label = "Tamanho do Arquivo", type = "long", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entitytype", label = "Entity Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entityid", label = "Entity Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "completedat", label = "Finalizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "type", label = "Tipo do Arquivo", type = "string", required = true, editable = true, maxLength = 50, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status do Upload", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Completed" }, new { value = 2, display = "Failed" },}, },
            new { id = "filepath", label = "Caminho do Arquivo", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "filesize", label = "Tamanho do Arquivo", type = "long", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entitytype", label = "Entity Type", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entityid", label = "Entity Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "createdat", label = "Criado em", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "completedat", label = "Finalizado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yFileUpload/PostyFileUpload",
            read = "/yFileUpload/ReadyFileUpload",
            update = "/yFileUpload/PutyFileUpload",
            delete = "/yFileUpload/DeleteyFileUpload"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataySaga", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "ySaga",
        entityDescription = "ySaga",
        source = new
        {
            kind = "table",
            name = "ySaga"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/ySaga/ReadySaga",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "NotStarted" }, new { value = 1, display = "InProgress" }, new { value = 2, display = "Completed" }, new { value = 3, display = "Failed" },}, },
                new { id = "keycurrentstep", label = "Key Step Atual", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "completedat", label = "Finalizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entitytype", label = "Entity Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entityid", label = "Entity Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nextexecutionat", label = "Proxima execucao", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lockedat", label = "LockedAt", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lockedby", label = "LockedBy", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "NotStarted" }, new { value = 1, display = "InProgress" }, new { value = 2, display = "Completed" }, new { value = 3, display = "Failed" },}, },
                new { id = "keycurrentstep", label = "Key Step Atual", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "completedat", label = "Finalizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entitytype", label = "Entity Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entityid", label = "Entity Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nextexecutionat", label = "Proxima execucao", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lockedat", label = "LockedAt", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lockedby", label = "LockedBy", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "type", label = "Type", type = "string", required = true, editable = true, maxLength = 200, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "NotStarted" }, new { value = 1, display = "InProgress" }, new { value = 2, display = "Completed" }, new { value = 3, display = "Failed" },}, },
            new { id = "keycurrentstep", label = "Key Step Atual", type = "string", required = false, editable = true, maxLength = 200, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "createdat", label = "Criado em", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "completedat", label = "Finalizado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entitytype", label = "Entity Type", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entityid", label = "Entity Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nextexecutionat", label = "Proxima execucao", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "lockedat", label = "LockedAt", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "lockedby", label = "LockedBy", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/ySaga/PostySaga",
            read = "/ySaga/ReadySaga",
            update = "/ySaga/PutySaga",
            delete = "/ySaga/DeleteySaga"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataySagaStep", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "ySagaStep",
        entityDescription = "ySagaStep",
        source = new
        {
            kind = "table",
            name = "ySagaStep"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/ySagaStep/ReadySagaStep",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sagaid", label = "Saga", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "stepkey", label = "Step Key", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "indexorder", label = "Index Order", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Created" }, new { value = 1, display = "Pending" }, new { value = 2, display = "InProgress" }, new { value = 3, display = "WaitingResponse" }, new { value = 4, display = "PendingApply" }, new { value = 5, display = "Completed" }, new { value = 6, display = "Failed" },}, },
                new { id = "executioncount", label = "Execuções", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lastexecutionat", label = "Última Execução", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "completedat", label = "Finalizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "errormessage", label = "Erro", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payload", label = "Payload", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "retrycount", label = "Tentativas", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sagaid", label = "Saga", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "stepkey", label = "Step Key", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "indexorder", label = "Index Order", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Created" }, new { value = 1, display = "Pending" }, new { value = 2, display = "InProgress" }, new { value = 3, display = "WaitingResponse" }, new { value = 4, display = "PendingApply" }, new { value = 5, display = "Completed" }, new { value = 6, display = "Failed" },}, },
                new { id = "executioncount", label = "Execuções", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lastexecutionat", label = "Última Execução", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "completedat", label = "Finalizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "errormessage", label = "Erro", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payload", label = "Payload", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "retrycount", label = "Tentativas", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                sagaid = "/ySagaStep/ySagaStepReadFKSagaId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sagaid", label = "Saga", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "stepkey", label = "Step Key", type = "string", required = true, editable = true, maxLength = 200, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "indexorder", label = "Index Order", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Created" }, new { value = 1, display = "Pending" }, new { value = 2, display = "InProgress" }, new { value = 3, display = "WaitingResponse" }, new { value = 4, display = "PendingApply" }, new { value = 5, display = "Completed" }, new { value = 6, display = "Failed" },}, },
            new { id = "executioncount", label = "Execuções", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "lastexecutionat", label = "Última Execução", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "completedat", label = "Finalizado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "errormessage", label = "Erro", type = "string", required = false, editable = true, maxLength = 2000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "payload", label = "Payload", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Saga", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "retrycount", label = "Tentativas", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 sagaid = "/ySagaStep/ySagaStepReadFKSagaId",
            create = "/ySagaStep/PostySagaStep",
            read = "/ySagaStep/ReadySagaStep",
            update = "/ySagaStep/PutySagaStep",
            delete = "/ySagaStep/DeleteySagaStep"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayOutbox", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yOutbox",
        entityDescription = "yOutbox",
        source = new
        {
            kind = "table",
            name = "yOutbox"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yOutbox/ReadyOutbox",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Tipo da Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payload", label = "Payload", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = Array.Empty<object>(),
            quickSearches = new[]
            {
                new { id = "ProximaPendente", label = "ProximaPendente", icon = "calendar-day", endpoint = "/yOutbox/ReadyOutboxProximaPendente" },
            },
            fkEndpoints = new
            {
                sagaid = "/yOutbox/yOutboxReadFKSagaId",
                sagastepid = "/yOutbox/yOutboxReadFKSagaStepId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "messageid", label = "Message Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "type", label = "Tipo da Mensagem", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entitytype", label = "Entity Type", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entityid", label = "Entity Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "Correlation Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "payload", label = "Payload", type = "memo", required = true, editable = true, maxLength = 0, displaygroup = "Mensagem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Sent" }, new { value = 2, display = "Failed" }, new { value = 9, display = "Processing" },}, },
            new { id = "transporttype", label = "Tipo de Transporte", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Queue" }, new { value = 2, display = "Http" }, new { value = 3, display = "Socket" },}, },
            new { id = "transportdata", label = "Dados do transporte", type = "memo", required = false, editable = true, maxLength = 8000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "createdat", label = "Criado em", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sentat", label = "Enviado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "retrycount", label = "Tentativas", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "lasterror", label = "Último Erro", type = "string", required = false, editable = true, maxLength = 2000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "processingat", label = "Processando em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nextattemptat", label = "Próxima tentativa", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sagaid", label = "SagaId", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sagastepid", label = "SagaStepId", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataySagaStep", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 sagaid = "/yOutbox/yOutboxReadFKSagaId",
                 sagastepid = "/yOutbox/yOutboxReadFKSagaStepId",
            create = "/yOutbox/PostyOutbox",
            read = "/yOutbox/ReadyOutbox",
            update = "/yOutbox/PutyOutbox",
            delete = "/yOutbox/DeleteyOutbox"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayInbox", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yInbox",
        entityDescription = "yInbox",
        source = new
        {
            kind = "table",
            name = "yInbox"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yInbox/ReadyInbox",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "messageid", label = "Message Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Tipo da Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entitytype", label = "Entity Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entityid", label = "Entity Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "Correlation Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payload", label = "Payload", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Sent" }, new { value = 2, display = "Failed" }, new { value = 9, display = "Processing" },}, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "retrycount", label = "Tentativas", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lasterror", label = "Último Erro", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "processingat", label = "Processando em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nextattemptat", label = "Próxima tentativa", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sagaid", label = "SagaId", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sagastepid", label = "SagaStepId", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataySagaStep", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "messageid", label = "Message Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Tipo da Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entitytype", label = "Entity Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entityid", label = "Entity Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "Correlation Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payload", label = "Payload", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Sent" }, new { value = 2, display = "Failed" }, new { value = 9, display = "Processing" },}, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "retrycount", label = "Tentativas", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lasterror", label = "Último Erro", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "processingat", label = "Processando em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nextattemptat", label = "Próxima tentativa", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sagaid", label = "SagaId", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sagastepid", label = "SagaStepId", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataySagaStep", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                sagaid = "/yInbox/yInboxReadFKSagaId",
                sagastepid = "/yInbox/yInboxReadFKSagaStepId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "messageid", label = "Message Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "type", label = "Tipo da Mensagem", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entitytype", label = "Entity Type", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entityid", label = "Entity Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "Correlation Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "payload", label = "Payload", type = "memo", required = true, editable = true, maxLength = 0, displaygroup = "Mensagem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Sent" }, new { value = 2, display = "Failed" }, new { value = 9, display = "Processing" },}, },
            new { id = "createdat", label = "Criado em", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "retrycount", label = "Tentativas", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "lasterror", label = "Último Erro", type = "string", required = false, editable = true, maxLength = 2000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "processingat", label = "Processando em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nextattemptat", label = "Próxima tentativa", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sagaid", label = "SagaId", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sagastepid", label = "SagaStepId", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataySagaStep", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 sagaid = "/yInbox/yInboxReadFKSagaId",
                 sagastepid = "/yInbox/yInboxReadFKSagaStepId",
            create = "/yInbox/PostyInbox",
            read = "/yInbox/ReadyInbox",
            update = "/yInbox/PutyInbox",
            delete = "/yInbox/DeleteyInbox"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayToken", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yToken",
        entityDescription = "yToken",
        source = new
        {
            kind = "table",
            name = "yToken"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yToken/ReadyToken",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tokenhash", label = "Hash do Token", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descricao", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "connectorkey", label = "Conector", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "active", label = "Ativo", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lastusedat", label = "Ultimo uso", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tokenhash", label = "Hash do Token", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descricao", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "connectorkey", label = "Conector", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "active", label = "Ativo", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lastusedat", label = "Ultimo uso", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tokenhash", label = "Hash do Token", type = "string", required = true, editable = true, maxLength = 200, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "description", label = "Descricao", type = "string", required = false, editable = true, maxLength = 200, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "connectorkey", label = "Conector", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "active", label = "Ativo", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validuntil", label = "Valido ate", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "createdat", label = "Criado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "lastusedat", label = "Ultimo uso", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yToken/PostyToken",
            read = "/yToken/ReadyToken",
            update = "/yToken/PutyToken",
            delete = "/yToken/DeleteyToken"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayTenantApplication", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yTenantApplication",
        entityDescription = "Aplicativos autorizados do tenant",
        source = new
        {
            kind = "table",
            name = "yTenantApplication"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yTenantApplication/ReadyTenantApplication",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "applicationkey", label = "Aplicativo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tenantid", label = "TenantID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "applicationkey", label = "Aplicativo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tenantid", label = "TenantID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                tenantid = "/yTenantApplication/yTenantApplicationReadFKTenantID",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "applicationkey", label = "Aplicativo", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tenantid", label = "TenantID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validuntil", label = "Valido ate", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 tenantid = "/yTenantApplication/yTenantApplicationReadFKTenantID",
            create = "/yTenantApplication/PostyTenantApplication",
            read = "/yTenantApplication/ReadyTenantApplication",
            update = "/yTenantApplication/PutyTenantApplication",
            delete = "/yTenantApplication/DeleteyTenantApplication"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayTenant", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yTenant",
        entityDescription = "yTenant",
        source = new
        {
            kind = "table",
            name = "yTenant"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yTenant/ReadyTenant",
            resultFields = new[]
            {
                new { id = "cnpjcpf", label = "Cnpj/Cpf", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "userid", label = "User ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "cnpjcpf", label = "Cnpj/Cpf", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "userid", label = "User ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "cnpjcpf", label = "Cnpj/Cpf", type = "string", required = true, editable = true, maxLength = 14, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nome", label = "Nome", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "userid", label = "User ID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yTenant/PostyTenant",
            read = "/yTenant/ReadyTenant",
            update = "/yTenant/PutyTenant",
            delete = "/yTenant/DeleteyTenant"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayUser", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yUser",
        entityDescription = "yUser",
        source = new
        {
            kind = "table",
            name = "yUser"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yUser/ReadyUser",
            resultFields = new[]
            {
                new { id = "nome", label = "Nome Usuario", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "email", label = "Email", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "senha", label = "Senha", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "nome", label = "Nome Usuario", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "email", label = "Email", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "senha", label = "Senha", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "nome", label = "Nome Usuario", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "email", label = "Email", type = "string", required = true, editable = true, maxLength = 60, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "senha", label = "Senha", type = "string", required = false, editable = true, maxLength = 60, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yUser/PostyUser",
            read = "/yUser/ReadyUser",
            update = "/yUser/PutyUser",
            delete = "/yUser/DeleteyUser"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayConfigArcteture", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yConfigArcteture",
        entityDescription = "yConfigArcteture",
        source = new
        {
            kind = "table",
            name = "yConfigArcteture"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yConfigArcteture/ReadyConfigArcteture",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "audittrackeractived", label = "AuditTrackerActived", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "auditcrudactived", label = "AuditCRUDActived", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "audittrackeractived", label = "AuditTrackerActived", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "auditcrudactived", label = "AuditCRUDActived", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "audittrackeractived", label = "AuditTrackerActived", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "auditcrudactived", label = "AuditCRUDActived", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yConfigArcteture/PostyConfigArcteture",
            read = "/yConfigArcteture/ReadyConfigArcteture",
            update = "/yConfigArcteture/PutyConfigArcteture",
            delete = "/yConfigArcteture/DeleteyConfigArcteture"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayConfigNotification", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yConfigNotification",
        entityDescription = "yConfigNotification",
        source = new
        {
            kind = "table",
            name = "yConfigNotification"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yConfigNotification/ReadyConfigNotification",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tenantid", label = "TenantID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailsmtpclient", label = "EmailSmtpClient", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailport", label = "EmailPort", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailusername", label = "EmailUserName", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailpassword", label = "EmailPassword", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tenantid", label = "TenantID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailsmtpclient", label = "EmailSmtpClient", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailport", label = "EmailPort", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailusername", label = "EmailUserName", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailpassword", label = "EmailPassword", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                tenantid = "/yConfigNotification/yConfigNotificationReadFKTenantID",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tenantid", label = "TenantID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emailsmtpclient", label = "EmailSmtpClient", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emailport", label = "EmailPort", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emailusername", label = "EmailUserName", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emailpassword", label = "EmailPassword", type = "string", required = false, editable = true, maxLength = 60, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 tenantid = "/yConfigNotification/yConfigNotificationReadFKTenantID",
            create = "/yConfigNotification/PostyConfigNotification",
            read = "/yConfigNotification/ReadyConfigNotification",
            update = "/yConfigNotification/PutyConfigNotification",
            delete = "/yConfigNotification/DeleteyConfigNotification"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayPerfil", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yPerfil",
        entityDescription = "yPerfil",
        source = new
        {
            kind = "table",
            name = "yPerfil"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yPerfil/ReadyPerfil",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descrição", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descrição", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "description", label = "Descrição", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yPerfil/PostyPerfil",
            read = "/yPerfil/ReadyPerfil",
            update = "/yPerfil/PutyPerfil",
            delete = "/yPerfil/DeleteyPerfil"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayModule", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yModule",
        entityDescription = "yModule",
        source = new
        {
            kind = "table",
            name = "yModule"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yModule/ReadyModule",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descrição", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descrição", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "description", label = "Descrição", type = "string", required = false, editable = true, maxLength = 1000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yModule/PostyModule",
            read = "/yModule/ReadyModule",
            update = "/yModule/PutyModule",
            delete = "/yModule/DeleteyModule"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayTenantModule", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yTenantModule",
        entityDescription = "yTenantModule",
        source = new
        {
            kind = "table",
            name = "yTenantModule"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yTenantModule/ReadyTenantModule",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "moduleid", label = "ID Modulo", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayModule", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tenantid", label = "TenantID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "moduleid", label = "ID Modulo", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayModule", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tenantid", label = "TenantID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                moduleid = "/yTenantModule/yTenantModuleReadFKModuleId",
                tenantid = "/yTenantModule/yTenantModuleReadFKTenantID",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "moduleid", label = "ID Modulo", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayModule", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tenantid", label = "TenantID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validuntil", label = "Valido ate", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 moduleid = "/yTenantModule/yTenantModuleReadFKModuleId",
                 tenantid = "/yTenantModule/yTenantModuleReadFKTenantID",
            create = "/yTenantModule/PostyTenantModule",
            read = "/yTenantModule/ReadyTenantModule",
            update = "/yTenantModule/PutyTenantModule",
            delete = "/yTenantModule/DeleteyTenantModule"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayUserModule", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yUserModule",
        entityDescription = "yUserModule",
        source = new
        {
            kind = "table",
            name = "yUserModule"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yUserModule/ReadyUserModule",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "moduleid", label = "ID Modulo", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayModule", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "userid", label = "User ID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayUser", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "moduleid", label = "ID Modulo", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayModule", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "userid", label = "User ID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayUser", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                moduleid = "/yUserModule/yUserModuleReadFKModuleId",
                userid = "/yUserModule/yUserModuleReadFKUserId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "moduleid", label = "ID Modulo", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayModule", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "userid", label = "User ID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayUser", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validuntil", label = "Valido ate", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 moduleid = "/yUserModule/yUserModuleReadFKModuleId",
                 userid = "/yUserModule/yUserModuleReadFKUserId",
            create = "/yUserModule/PostyUserModule",
            read = "/yUserModule/ReadyUserModule",
            update = "/yUserModule/PutyUserModule",
            delete = "/yUserModule/DeleteyUserModule"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayGrant", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yGrant",
        entityDescription = "yGrant",
        source = new
        {
            kind = "table",
            name = "yGrant"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yGrant/ReadyGrant",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descrição", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descrição", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "description", label = "Descrição", type = "string", required = false, editable = true, maxLength = 1000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yGrant/PostyGrant",
            read = "/yGrant/ReadyGrant",
            update = "/yGrant/PutyGrant",
            delete = "/yGrant/DeleteyGrant"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayPerfilGrant", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yPerfilGrant",
        entityDescription = "yPerfilGrant",
        source = new
        {
            kind = "table",
            name = "yPerfilGrant"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yPerfilGrant/ReadyPerfilGrant",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "perfilid", label = "ID Perfil", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayPerfil", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "grantid", label = "ID Permição", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayGrant", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cangrant", label = "Permite acessar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cancreate", label = "Permite Criar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canread", label = "Permite Ler", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canupdate", label = "Permite Atualizar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "candelete", label = "Permite Deletar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "perfilid", label = "ID Perfil", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayPerfil", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "grantid", label = "ID Permição", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayGrant", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cangrant", label = "Permite acessar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cancreate", label = "Permite Criar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canread", label = "Permite Ler", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canupdate", label = "Permite Atualizar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "candelete", label = "Permite Deletar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                perfilid = "/yPerfilGrant/yPerfilGrantReadFKPerfilId",
                grantid = "/yPerfilGrant/yPerfilGrantReadFKGrantId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "perfilid", label = "ID Perfil", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayPerfil", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "grantid", label = "ID Permição", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayGrant", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cangrant", label = "Permite acessar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cancreate", label = "Permite Criar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "canread", label = "Permite Ler", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "canupdate", label = "Permite Atualizar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "candelete", label = "Permite Deletar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validuntil", label = "Valido ate", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 perfilid = "/yPerfilGrant/yPerfilGrantReadFKPerfilId",
                 grantid = "/yPerfilGrant/yPerfilGrantReadFKGrantId",
            create = "/yPerfilGrant/PostyPerfilGrant",
            read = "/yPerfilGrant/ReadyPerfilGrant",
            update = "/yPerfilGrant/PutyPerfilGrant",
            delete = "/yPerfilGrant/DeleteyPerfilGrant"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayUserGrant", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yUserGrant",
        entityDescription = "yUserGrant",
        source = new
        {
            kind = "table",
            name = "yUserGrant"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yUserGrant/ReadyUserGrant",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "perfilid", label = "ID Perfil", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayPerfil", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "grantid", label = "ID Permição", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayGrant", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cangrant", label = "Permite acessar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cancreate", label = "Permite Criar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canread", label = "Permite Ler", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canupdate", label = "Permite Atualizar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "candelete", label = "Permite Deletar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "perfilid", label = "ID Perfil", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayPerfil", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "grantid", label = "ID Permição", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayGrant", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cangrant", label = "Permite acessar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cancreate", label = "Permite Criar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canread", label = "Permite Ler", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canupdate", label = "Permite Atualizar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "candelete", label = "Permite Deletar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                perfilid = "/yUserGrant/yUserGrantReadFKPerfilId",
                grantid = "/yUserGrant/yUserGrantReadFKGrantId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "perfilid", label = "ID Perfil", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayPerfil", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "grantid", label = "ID Permição", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayGrant", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cangrant", label = "Permite acessar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cancreate", label = "Permite Criar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "canread", label = "Permite Ler", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "canupdate", label = "Permite Atualizar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "candelete", label = "Permite Deletar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validuntil", label = "Valido ate", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 perfilid = "/yUserGrant/yUserGrantReadFKPerfilId",
                 grantid = "/yUserGrant/yUserGrantReadFKGrantId",
            create = "/yUserGrant/PostyUserGrant",
            read = "/yUserGrant/ReadyUserGrant",
            update = "/yUserGrant/PutyUserGrant",
            delete = "/yUserGrant/DeleteyUserGrant"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
#region ServicesMethod
app.MapPost("/yapi/Clinica/AtendimentosConsultarAtendimentosUseCase", async ([FromServices] Command.Receivers.UseCase.ConsultarAtendimentosHandler receiver, [FromBody] Command.UseCase.ConsultarAtendimentosInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.ConsultarAtendimentos")
.WithDescription("Consulta a agenda e os atendimentos do profissional vinculado ao usu\u00E1rio e tenant autenticados. Informe Data e, opcionalmente, SessaoId. N\u00E3o altera registros cl\u00EDnicos.")
.Produces<Command.UseCase.ConsultarAtendimentosOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosAgendarAtendimentoUseCase", async ([FromServices] Command.Receivers.UseCase.AgendarAtendimentoHandler receiver, [FromBody] Command.UseCase.AgendarAtendimentoInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.AgendarAtendimento")
.WithDescription("")
.Produces<Command.UseCase.AgendarAtendimentoOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosIniciarAtendimentoUseCase", async ([FromServices] Command.Receivers.UseCase.IniciarAtendimentoHandler receiver, [FromBody] Command.UseCase.IniciarAtendimentoInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.IniciarAtendimento")
.WithDescription("")
.Produces<Command.UseCase.IniciarAtendimentoOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosEncerrarAtendimentoUseCase", async ([FromServices] Command.Receivers.UseCase.EncerrarAtendimentoHandler receiver, [FromBody] Command.UseCase.EncerrarAtendimentoInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.EncerrarAtendimento")
.WithDescription("")
.Produces<Command.UseCase.EncerrarAtendimentoOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosCancelarAtendimentoUseCase", async ([FromServices] Command.Receivers.UseCase.CancelarAtendimentoHandler receiver, [FromBody] Command.UseCase.CancelarAtendimentoInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.CancelarAtendimento")
.WithDescription("")
.Produces<Command.UseCase.CancelarAtendimentoOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosRegistrarFaltaUseCase", async ([FromServices] Command.Receivers.UseCase.RegistrarFaltaHandler receiver, [FromBody] Command.UseCase.RegistrarFaltaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.RegistrarFalta")
.WithDescription("")
.Produces<Command.UseCase.RegistrarFaltaOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosSalvarRegistroUseCase", async ([FromServices] Command.Receivers.UseCase.SalvarRegistroHandler receiver, [FromBody] Command.UseCase.SalvarRegistroInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.SalvarRegistro")
.WithDescription("")
.Produces<Command.UseCase.SalvarRegistroOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosFinalizarRegistroUseCase", async ([FromServices] Command.Receivers.UseCase.FinalizarRegistroHandler receiver, [FromBody] Command.UseCase.FinalizarRegistroInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.FinalizarRegistro")
.WithDescription("")
.Produces<Command.UseCase.FinalizarRegistroOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosCorrigirRegistroUseCase", async ([FromServices] Command.Receivers.UseCase.CorrigirRegistroHandler receiver, [FromBody] Command.UseCase.CorrigirRegistroInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.CorrigirRegistro")
.WithDescription("")
.Produces<Command.UseCase.CorrigirRegistroOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosVincularProfissionalUseCase", async ([FromServices] Command.Receivers.UseCase.VincularProfissionalHandler receiver, [FromBody] Command.UseCase.VincularProfissionalInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.VincularProfissional")
.WithDescription("")
.Produces<Command.UseCase.VincularProfissionalOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosConsultarServicosAgendamentoUseCase", async ([FromServices] Command.Receivers.UseCase.ConsultarServicosAgendamentoHandler receiver, [FromBody] Command.UseCase.ConsultarServicosAgendamentoInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.ConsultarServicosAgendamento")
.WithDescription("")
.Produces<Command.UseCase.ConsultarServicosAgendamentoOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosDefinirServicoHabitualUseCase", async ([FromServices] Command.Receivers.UseCase.DefinirServicoHabitualHandler receiver, [FromBody] Command.UseCase.DefinirServicoHabitualInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.DefinirServicoHabitual")
.WithDescription("")
.Produces<Command.UseCase.DefinirServicoHabitualOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/ConfiguracaoAbrirConfiguracaoClinicaUseCase", async ([FromServices] Command.Receivers.UseCase.AbrirConfiguracaoClinicaHandler receiver, [FromBody] Command.UseCase.AbrirConfiguracaoClinicaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Configuracao.AbrirConfiguracaoClinica")
.WithDescription("")
.Produces<Command.UseCase.AbrirConfiguracaoClinicaOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/ConfiguracaoConfirmarEstabelecimentoClinicaUseCase", async ([FromServices] Command.Receivers.UseCase.ConfirmarEstabelecimentoClinicaHandler receiver, [FromBody] Command.UseCase.ConfirmarEstabelecimentoClinicaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Configuracao.ConfirmarEstabelecimentoClinica")
.WithDescription("")
.Produces<Command.UseCase.ConfirmarEstabelecimentoClinicaOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/ConfiguracaoConfirmarProfissionalClinicaUseCase", async ([FromServices] Command.Receivers.UseCase.ConfirmarProfissionalClinicaHandler receiver, [FromBody] Command.UseCase.ConfirmarProfissionalClinicaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Configuracao.ConfirmarProfissionalClinica")
.WithDescription("")
.Produces<Command.UseCase.ConfirmarProfissionalClinicaOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/ConfiguracaoConfirmarServicoClinicaUseCase", async ([FromServices] Command.Receivers.UseCase.ConfirmarServicoClinicaHandler receiver, [FromBody] Command.UseCase.ConfirmarServicoClinicaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Configuracao.ConfirmarServicoClinica")
.WithDescription("")
.Produces<Command.UseCase.ConfirmarServicoClinicaOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosPreverRecorrenciaConsultasUseCase", async ([FromServices] Command.Receivers.UseCase.PreverRecorrenciaConsultasHandler receiver, [FromBody] Command.UseCase.PreverRecorrenciaConsultasInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas")
.WithDescription("")
.Produces<Command.UseCase.PreverRecorrenciaConsultasOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosConfirmarRecorrenciaConsultasUseCase", async ([FromServices] Command.Receivers.UseCase.ConfirmarRecorrenciaConsultasHandler receiver, [FromBody] Command.UseCase.ConfirmarRecorrenciaConsultasInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.ConfirmarRecorrenciaConsultas")
.WithDescription("")
.Produces<Command.UseCase.ConfirmarRecorrenciaConsultasOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosConsultarModelosResumoUseCase", async ([FromServices] Command.Receivers.UseCase.ConsultarModelosResumoHandler receiver, [FromBody] Command.UseCase.ConsultarModelosResumoInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.ConsultarModelosResumo")
.WithDescription("Lista templates padr\u00E3o instalados no banco e templates da pr\u00F3pria cl\u00EDnica, com instru\u00E7\u00F5es e campos de destino.")
.Produces<Command.UseCase.ConsultarModelosResumoOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosSalvarModeloResumoUseCase", async ([FromServices] Command.Receivers.UseCase.SalvarModeloResumoHandler receiver, [FromBody] Command.UseCase.SalvarModeloResumoInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.SalvarModeloResumo")
.WithDescription("Cria ou edita um template da cl\u00EDnica. Templates do sistema podem ser usados como base para uma c\u00F3pia.")
.Produces<Command.UseCase.SalvarModeloResumoOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Clinica/AtendimentosSelecionarModeloResumoConsultaUseCase", async ([FromServices] Command.Receivers.UseCase.SelecionarModeloResumoConsultaHandler receiver, [FromBody] Command.UseCase.SelecionarModeloResumoConsultaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Clinica.Atendimentos.SelecionarModeloResumoConsulta")
.WithDescription("Troca o template da consulta antes de um novo processamento. ID vazio herda o padr\u00E3o do servi\u00E7o. N\u00E3o altera gera\u00E7\u00F5es j\u00E1 solicitadas.")
.Produces<Command.UseCase.SelecionarModeloResumoConsultaOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/FileUpload/InfraStarSessionUploadUseCase", async ([FromServices] Command.Receivers.UseCase.StarSessionUploadHandler receiver, [FromBody] Command.UseCase.StarSessionUploadInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.FileUpload.Infra.StarSessionUpload")
.WithDescription("")
.Produces<Command.UseCase.StarSessionUploadOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/FileUpload/InfraSendFileUseCase", async ([FromServices] Command.Receivers.UseCase.SendFileHandler receiver, [FromForm] Command.UseCase.SendFileInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.FileUpload.Infra.SendFile")
.WithDescription("")
.Produces<Command.UseCase.SendFileOutputCommand>(StatusCodes.Status200OK)
.DisableAntiforgery()
.Accepts<Command.UseCase.SendFileInputCommand>("multipart/form-data")
.RequireAuthorization();


app.MapPost("/yapi/Saga/OperacaoRetrySagaStepUseCase", async ([FromServices] Command.Receivers.UseCase.RetrySagaStepHandler receiver, [FromBody] Command.UseCase.RetrySagaStepInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Saga.Operacao.RetrySagaStep")
.WithDescription("")
.Produces<Command.UseCase.RetrySagaStepOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Y/ContascreateContaUseCase", async ([FromServices] Command.Receivers.UseCase.CreateContaHandler receiver, [FromBody] Command.UseCase.CreateContaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Y.Contas.CreateConta")
.WithDescription("")
.Produces<Command.UseCase.CreateContaOutputCommand>(StatusCodes.Status200OK)
;


app.MapPost("/yapi/Y/ContasLoginUseCase", async ([FromServices] Command.Receivers.UseCase.LoginHandler receiver, [FromBody] Command.UseCase.LoginInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Y.Contas.Login")
.WithDescription("")
.Produces<Command.UseCase.LoginOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Y/ContasRecoveryAccountUseCase", async ([FromServices] Command.Receivers.UseCase.RecoveryAccountHandler receiver, [FromBody] Command.UseCase.RecoveryAccountInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Y.Contas.RecoveryAccount")
.WithDescription("")
.Produces<Command.UseCase.RecoveryAccountOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


app.MapPost("/yapi/Y/ContasOpenApplicationSessionUseCase", async ([FromServices] Command.Receivers.UseCase.OpenApplicationSessionHandler receiver, [FromBody] Command.UseCase.OpenApplicationSessionInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).WithName("Clinica.Y.Contas.OpenApplicationSession")
.WithDescription("")
.Produces<Command.UseCase.OpenApplicationSessionOutputCommand>(StatusCodes.Status200OK)
.RequireAuthorization();


#endregion
}
}
public sealed class YeshuaAuthorizationOperationFilter : Swashbuckle.AspNetCore.SwaggerGen.IOperationFilter
{
public void Apply(Microsoft.OpenApi.Models.OpenApiOperation operation, Swashbuckle.AspNetCore.SwaggerGen.OperationFilterContext context)
{
var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;
var description = metadata.OfType<Microsoft.AspNetCore.Http.Metadata.IEndpointDescriptionMetadata>().LastOrDefault()?.Description;
if (!string.IsNullOrWhiteSpace(description)) operation.Description = description;
if (!metadata.OfType<Microsoft.AspNetCore.Authorization.IAuthorizeData>().Any() || metadata.OfType<Microsoft.AspNetCore.Authorization.IAllowAnonymous>().Any()) return;
operation.Security = new List<Microsoft.OpenApi.Models.OpenApiSecurityRequirement> { new() { [new() { Reference = new() { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" } }] = Array.Empty<string>() } };
}
}
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureAPIEndpointsMigration