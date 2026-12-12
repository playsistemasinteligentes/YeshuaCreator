// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationCommandCommandsMigration
// </yeshua>

using RepositoryInterfaces.Patterns.Command;
namespace Command.Read
{
    public struct SesoesReadCommand : ICommandRead, IOperationalTelemetryCommand
    {
        public int? PacienteId { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public int? StatusAgendamento { get; set; }
        public int? StatusProntuario { get; set; }
        public string? Prontuario { get; set; }
        public string? QueixaPrincipal { get; set; }
        public string? RegistroDocumental { get; set; }
        public string? SintomasRelatados { get; set; }
        public int? MudancasDesdeUltimaSessaao { get; set; }
        public string? ComportamentoObservado { get; set; }
        public string? EstadoEmocionalGeral { get; set; }
        public string? DiscursoPensamentos { get; set; }
        public string? UsoMedicacao { get; set; }
        public string? TecnicasUtilizadas { get; set; }
        public string? QuestionamentosReflexoesAbordadas { get; set; }
        public string? ExerciciosTarefasSugeridas { get; set; }
        public string? DiagnoosticoHipoteseDiagnoostica { get; set; }
        public string? ObjetivosCurtoPrazo { get; set; }
        public string? ObjetivosLongoPrazo { get; set; }
        public string? FrequenciaSugeridaSessooes { get; set; }
        public string? EncaminhamentoOutrosProfissionais { get; set; }
        public string? InformacoesRelevantesFuturasConsultas { get; set; }
        public string? FeedbackPacienteSobreProcessoTerapeeutico { get; set; }
        public int? Id { get; set; }
        public int? ServicoId { get; set; }
        public int? MovimentacaoFinanceiraId { get; set; }
        public int? ProfissionalId { get; set; }
        public int? TenantID { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public string? OperationalEntityId { get; set; }
        public DateTime? AtendimentoIniciadoEm { get; set; }
        public DateTime? AtendimentoEncerradoEm { get; set; }
        public int? VersaoAtendimento { get; set; }
        public DateTime? RegistroFinalizadoEm { get; set; }
        public int? RegistroFinalizadoPorUserId { get; set; }
        public string? SugestoesIncorporadas { get; set; }
        public string? ServicoNome { get; set; }
        public int? ModeloConsulta { get; set; }
        public int? VersaoModeloConsulta { get; set; }
        public string? RecorrenciaId { get; set; }
        public string? ModeloResumoId { get; set; }
 public Pagination Paginacao { get; set; }
 public string OperationalEntity => "Sesoes";
 public string? OperationalRecordId => OperationalEntityId;
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationCommandCommandsMigration