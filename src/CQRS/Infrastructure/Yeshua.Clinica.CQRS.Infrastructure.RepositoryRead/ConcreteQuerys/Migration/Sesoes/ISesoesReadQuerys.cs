// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryReadMigration
// </yeshua>

using Shered.DB;
namespace IQuery.Read
{
    public interface ISesoesQueryRead 
    {
        public QueryModel SesoesQuery(Command.Read.SesoesReadCommand Command );
        public QueryModel SesoesPacienteIdQuery(Command.Patterns.Command.SearchFKCommand Command );
        public QueryModel SesoesServicoIdQuery(Command.Patterns.Command.SearchFKCommand Command );
        public QueryModel SesoesMovimentacaoFinanceiraIdQuery(Command.Patterns.Command.SearchFKCommand Command );
        public QueryModel SesoesProfissionalIdQuery(Command.Patterns.Command.SearchFKCommand Command );
        public QueryModel SesoesTenantIDQuery(Command.Patterns.Command.SearchFKCommand Command );
        public QueryModel SesoesUserIdQuery(Command.Patterns.Command.SearchFKCommand Command );
        public QueryModel SesoesRegistroFinalizadoPorUserIdQuery(Command.Patterns.Command.SearchFKCommand Command );
        public QueryModel ExistsByPacienteIdQuery(int value );
        public QueryModel ExistsByDataInicioQuery(DateTime value );
        public QueryModel ExistsByDataFimQuery(DateTime value );
        public QueryModel ExistsByStatusAgendamentoQuery(int value );
        public QueryModel ExistsByStatusProntuarioQuery(int value );
        public QueryModel ExistsByProntuarioQuery(string value );
        public QueryModel ExistsByQueixaPrincipalQuery(string value );
        public QueryModel ExistsByRegistroDocumentalQuery(string value );
        public QueryModel ExistsBySintomasRelatadosQuery(string value );
        public QueryModel ExistsByMudancasDesdeUltimaSessaaoQuery(int value );
        public QueryModel ExistsByComportamentoObservadoQuery(string value );
        public QueryModel ExistsByEstadoEmocionalGeralQuery(string value );
        public QueryModel ExistsByDiscursoPensamentosQuery(string value );
        public QueryModel ExistsByUsoMedicacaoQuery(string value );
        public QueryModel ExistsByTecnicasUtilizadasQuery(string value );
        public QueryModel ExistsByQuestionamentosReflexoesAbordadasQuery(string value );
        public QueryModel ExistsByExerciciosTarefasSugeridasQuery(string value );
        public QueryModel ExistsByDiagnoosticoHipoteseDiagnoosticaQuery(string value );
        public QueryModel ExistsByObjetivosCurtoPrazoQuery(string value );
        public QueryModel ExistsByObjetivosLongoPrazoQuery(string value );
        public QueryModel ExistsByFrequenciaSugeridaSessooesQuery(string value );
        public QueryModel ExistsByEncaminhamentoOutrosProfissionaisQuery(string value );
        public QueryModel ExistsByInformacoesRelevantesFuturasConsultasQuery(string value );
        public QueryModel ExistsByFeedbackPacienteSobreProcessoTerapeeuticoQuery(string value );
        public QueryModel ExistsByIdQuery(int value );
        public QueryModel ExistsByServicoIdQuery(int value );
        public QueryModel ExistsByMovimentacaoFinanceiraIdQuery(int value );
        public QueryModel ExistsByProfissionalIdQuery(int value );
        public QueryModel ExistsByTenantIDQuery(int value );
        public QueryModel ExistsByDeletedQuery(bool value );
        public QueryModel ExistsByChangedQuery(DateTime value );
        public QueryModel ExistsByUserIdQuery(int value );
        public QueryModel ExistsByOperationalEntityIdQuery(string value );
        public QueryModel ExistsByAtendimentoIniciadoEmQuery(DateTime value );
        public QueryModel ExistsByAtendimentoEncerradoEmQuery(DateTime value );
        public QueryModel ExistsByVersaoAtendimentoQuery(int value );
        public QueryModel ExistsByRegistroFinalizadoEmQuery(DateTime value );
        public QueryModel ExistsByRegistroFinalizadoPorUserIdQuery(int value );
        public QueryModel ExistsBySugestoesIncorporadasQuery(string value );
        public QueryModel ExistsByServicoNomeQuery(string value );
        public QueryModel ExistsByModeloConsultaQuery(int value );
        public QueryModel ExistsByVersaoModeloConsultaQuery(int value );
        public QueryModel ExistsByRecorrenciaIdQuery(string value );
        public QueryModel ExistsByModeloResumoIdQuery(string value );
        public QueryModel FirstByPacienteIdQuery(int value );
        public QueryModel FirstByDataInicioQuery(DateTime value );
        public QueryModel FirstByDataFimQuery(DateTime value );
        public QueryModel FirstByStatusAgendamentoQuery(int value );
        public QueryModel FirstByStatusProntuarioQuery(int value );
        public QueryModel FirstByProntuarioQuery(string value );
        public QueryModel FirstByQueixaPrincipalQuery(string value );
        public QueryModel FirstByRegistroDocumentalQuery(string value );
        public QueryModel FirstBySintomasRelatadosQuery(string value );
        public QueryModel FirstByMudancasDesdeUltimaSessaaoQuery(int value );
        public QueryModel FirstByComportamentoObservadoQuery(string value );
        public QueryModel FirstByEstadoEmocionalGeralQuery(string value );
        public QueryModel FirstByDiscursoPensamentosQuery(string value );
        public QueryModel FirstByUsoMedicacaoQuery(string value );
        public QueryModel FirstByTecnicasUtilizadasQuery(string value );
        public QueryModel FirstByQuestionamentosReflexoesAbordadasQuery(string value );
        public QueryModel FirstByExerciciosTarefasSugeridasQuery(string value );
        public QueryModel FirstByDiagnoosticoHipoteseDiagnoosticaQuery(string value );
        public QueryModel FirstByObjetivosCurtoPrazoQuery(string value );
        public QueryModel FirstByObjetivosLongoPrazoQuery(string value );
        public QueryModel FirstByFrequenciaSugeridaSessooesQuery(string value );
        public QueryModel FirstByEncaminhamentoOutrosProfissionaisQuery(string value );
        public QueryModel FirstByInformacoesRelevantesFuturasConsultasQuery(string value );
        public QueryModel FirstByFeedbackPacienteSobreProcessoTerapeeuticoQuery(string value );
        public QueryModel FirstByIdQuery(int value );
        public QueryModel FirstByServicoIdQuery(int value );
        public QueryModel FirstByMovimentacaoFinanceiraIdQuery(int value );
        public QueryModel FirstByProfissionalIdQuery(int value );
        public QueryModel FirstByTenantIDQuery(int value );
        public QueryModel FirstByDeletedQuery(bool value );
        public QueryModel FirstByChangedQuery(DateTime value );
        public QueryModel FirstByUserIdQuery(int value );
        public QueryModel FirstByOperationalEntityIdQuery(string value );
        public QueryModel FirstByAtendimentoIniciadoEmQuery(DateTime value );
        public QueryModel FirstByAtendimentoEncerradoEmQuery(DateTime value );
        public QueryModel FirstByVersaoAtendimentoQuery(int value );
        public QueryModel FirstByRegistroFinalizadoEmQuery(DateTime value );
        public QueryModel FirstByRegistroFinalizadoPorUserIdQuery(int value );
        public QueryModel FirstBySugestoesIncorporadasQuery(string value );
        public QueryModel FirstByServicoNomeQuery(string value );
        public QueryModel FirstByModeloConsultaQuery(int value );
        public QueryModel FirstByVersaoModeloConsultaQuery(int value );
        public QueryModel FirstByRecorrenciaIdQuery(string value );
        public QueryModel FirstByModeloResumoIdQuery(string value );
    public QueryModel SesoesGeralQuery(Command.Read.SesoesGeralCommand Command );
    }
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryReadMigration