// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationRepositoryInterfacesReadMigration
// </yeshua>

using Repositorio.Outputs;
using RepositoryInterfaces.Patterns.Command;
using RepositoryInterfaces.Patterns.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IRepository.Read
{
    public partial interface ISesoesReadRepository
    {
        public DataPagination<SesoesDTO> getSesoes(ICommandRead command );
        public IEnumerable<SesoesPacienteIdDTO> getSesoesReadFKPacienteId(object command );
        public IEnumerable<SesoesServicoIdDTO> getSesoesReadFKServicoId(object command );
        public IEnumerable<SesoesMovimentacaoFinanceiraIdDTO> getSesoesReadFKMovimentacaoFinanceiraId(object command );
        public IEnumerable<SesoesProfissionalIdDTO> getSesoesReadFKProfissionalId(object command );
        public IEnumerable<SesoesTenantIDDTO> getSesoesReadFKTenantID(object command );
        public IEnumerable<SesoesUserIdDTO> getSesoesReadFKUserId(object command );
        public IEnumerable<SesoesRegistroFinalizadoPorUserIdDTO> getSesoesReadFKRegistroFinalizadoPorUserId(object command );
        public bool ExistsByPacienteId(int value );
        public bool ExistsByDataInicio(DateTime value );
        public bool ExistsByDataFim(DateTime value );
        public bool ExistsByStatusAgendamento(int value );
        public bool ExistsByStatusProntuario(int value );
        public bool ExistsByProntuario(string value );
        public bool ExistsByQueixaPrincipal(string value );
        public bool ExistsByRegistroDocumental(string value );
        public bool ExistsBySintomasRelatados(string value );
        public bool ExistsByMudancasDesdeUltimaSessaao(int value );
        public bool ExistsByComportamentoObservado(string value );
        public bool ExistsByEstadoEmocionalGeral(string value );
        public bool ExistsByDiscursoPensamentos(string value );
        public bool ExistsByUsoMedicacao(string value );
        public bool ExistsByTecnicasUtilizadas(string value );
        public bool ExistsByQuestionamentosReflexoesAbordadas(string value );
        public bool ExistsByExerciciosTarefasSugeridas(string value );
        public bool ExistsByDiagnoosticoHipoteseDiagnoostica(string value );
        public bool ExistsByObjetivosCurtoPrazo(string value );
        public bool ExistsByObjetivosLongoPrazo(string value );
        public bool ExistsByFrequenciaSugeridaSessooes(string value );
        public bool ExistsByEncaminhamentoOutrosProfissionais(string value );
        public bool ExistsByInformacoesRelevantesFuturasConsultas(string value );
        public bool ExistsByFeedbackPacienteSobreProcessoTerapeeutico(string value );
        public bool ExistsById(int value );
        public bool ExistsByServicoId(int value );
        public bool ExistsByMovimentacaoFinanceiraId(int value );
        public bool ExistsByProfissionalId(int value );
        public bool ExistsByTenantID(int value );
        public bool ExistsByDeleted(bool value );
        public bool ExistsByChanged(DateTime value );
        public bool ExistsByUserId(int value );
        public bool ExistsByOperationalEntityId(string value );
        public bool ExistsByAtendimentoIniciadoEm(DateTime value );
        public bool ExistsByAtendimentoEncerradoEm(DateTime value );
        public bool ExistsByVersaoAtendimento(int value );
        public bool ExistsByRegistroFinalizadoEm(DateTime value );
        public bool ExistsByRegistroFinalizadoPorUserId(int value );
        public bool ExistsBySugestoesIncorporadas(string value );
        public bool ExistsByServicoNome(string value );
        public bool ExistsByModeloConsulta(int value );
        public bool ExistsByVersaoModeloConsulta(int value );
        public bool ExistsByRecorrenciaId(string value );
        public bool ExistsByModeloResumoId(string value );
        public SesoesDTO FirstByPacienteId(int value );
        public SesoesDTO FirstByDataInicio(DateTime value );
        public SesoesDTO FirstByDataFim(DateTime value );
        public SesoesDTO FirstByStatusAgendamento(int value );
        public SesoesDTO FirstByStatusProntuario(int value );
        public SesoesDTO FirstByProntuario(string value );
        public SesoesDTO FirstByQueixaPrincipal(string value );
        public SesoesDTO FirstByRegistroDocumental(string value );
        public SesoesDTO FirstBySintomasRelatados(string value );
        public SesoesDTO FirstByMudancasDesdeUltimaSessaao(int value );
        public SesoesDTO FirstByComportamentoObservado(string value );
        public SesoesDTO FirstByEstadoEmocionalGeral(string value );
        public SesoesDTO FirstByDiscursoPensamentos(string value );
        public SesoesDTO FirstByUsoMedicacao(string value );
        public SesoesDTO FirstByTecnicasUtilizadas(string value );
        public SesoesDTO FirstByQuestionamentosReflexoesAbordadas(string value );
        public SesoesDTO FirstByExerciciosTarefasSugeridas(string value );
        public SesoesDTO FirstByDiagnoosticoHipoteseDiagnoostica(string value );
        public SesoesDTO FirstByObjetivosCurtoPrazo(string value );
        public SesoesDTO FirstByObjetivosLongoPrazo(string value );
        public SesoesDTO FirstByFrequenciaSugeridaSessooes(string value );
        public SesoesDTO FirstByEncaminhamentoOutrosProfissionais(string value );
        public SesoesDTO FirstByInformacoesRelevantesFuturasConsultas(string value );
        public SesoesDTO FirstByFeedbackPacienteSobreProcessoTerapeeutico(string value );
        public SesoesDTO FirstById(int value );
        public SesoesDTO FirstByServicoId(int value );
        public SesoesDTO FirstByMovimentacaoFinanceiraId(int value );
        public SesoesDTO FirstByProfissionalId(int value );
        public SesoesDTO FirstByTenantID(int value );
        public SesoesDTO FirstByDeleted(bool value );
        public SesoesDTO FirstByChanged(DateTime value );
        public SesoesDTO FirstByUserId(int value );
        public SesoesDTO FirstByOperationalEntityId(string value );
        public SesoesDTO FirstByAtendimentoIniciadoEm(DateTime value );
        public SesoesDTO FirstByAtendimentoEncerradoEm(DateTime value );
        public SesoesDTO FirstByVersaoAtendimento(int value );
        public SesoesDTO FirstByRegistroFinalizadoEm(DateTime value );
        public SesoesDTO FirstByRegistroFinalizadoPorUserId(int value );
        public SesoesDTO FirstBySugestoesIncorporadas(string value );
        public SesoesDTO FirstByServicoNome(string value );
        public SesoesDTO FirstByModeloConsulta(int value );
        public SesoesDTO FirstByVersaoModeloConsulta(int value );
        public SesoesDTO FirstByRecorrenciaId(string value );
        public SesoesDTO FirstByModeloResumoId(string value );
        public IEnumerable<SesoesDTO> GetAllByPacienteId(int value );
        public IEnumerable<SesoesDTO> GetAllByDataInicio(DateTime value );
        public IEnumerable<SesoesDTO> GetAllByDataFim(DateTime value );
        public IEnumerable<SesoesDTO> GetAllByStatusAgendamento(int value );
        public IEnumerable<SesoesDTO> GetAllByStatusProntuario(int value );
        public IEnumerable<SesoesDTO> GetAllByProntuario(string value );
        public IEnumerable<SesoesDTO> GetAllByQueixaPrincipal(string value );
        public IEnumerable<SesoesDTO> GetAllByRegistroDocumental(string value );
        public IEnumerable<SesoesDTO> GetAllBySintomasRelatados(string value );
        public IEnumerable<SesoesDTO> GetAllByMudancasDesdeUltimaSessaao(int value );
        public IEnumerable<SesoesDTO> GetAllByComportamentoObservado(string value );
        public IEnumerable<SesoesDTO> GetAllByEstadoEmocionalGeral(string value );
        public IEnumerable<SesoesDTO> GetAllByDiscursoPensamentos(string value );
        public IEnumerable<SesoesDTO> GetAllByUsoMedicacao(string value );
        public IEnumerable<SesoesDTO> GetAllByTecnicasUtilizadas(string value );
        public IEnumerable<SesoesDTO> GetAllByQuestionamentosReflexoesAbordadas(string value );
        public IEnumerable<SesoesDTO> GetAllByExerciciosTarefasSugeridas(string value );
        public IEnumerable<SesoesDTO> GetAllByDiagnoosticoHipoteseDiagnoostica(string value );
        public IEnumerable<SesoesDTO> GetAllByObjetivosCurtoPrazo(string value );
        public IEnumerable<SesoesDTO> GetAllByObjetivosLongoPrazo(string value );
        public IEnumerable<SesoesDTO> GetAllByFrequenciaSugeridaSessooes(string value );
        public IEnumerable<SesoesDTO> GetAllByEncaminhamentoOutrosProfissionais(string value );
        public IEnumerable<SesoesDTO> GetAllByInformacoesRelevantesFuturasConsultas(string value );
        public IEnumerable<SesoesDTO> GetAllByFeedbackPacienteSobreProcessoTerapeeutico(string value );
        public IEnumerable<SesoesDTO> GetAllById(int value );
        public IEnumerable<SesoesDTO> GetAllByServicoId(int value );
        public IEnumerable<SesoesDTO> GetAllByMovimentacaoFinanceiraId(int value );
        public IEnumerable<SesoesDTO> GetAllByProfissionalId(int value );
        public IEnumerable<SesoesDTO> GetAllByTenantID(int value );
        public IEnumerable<SesoesDTO> GetAllByDeleted(bool value );
        public IEnumerable<SesoesDTO> GetAllByChanged(DateTime value );
        public IEnumerable<SesoesDTO> GetAllByUserId(int value );
        public IEnumerable<SesoesDTO> GetAllByOperationalEntityId(string value );
        public IEnumerable<SesoesDTO> GetAllByAtendimentoIniciadoEm(DateTime value );
        public IEnumerable<SesoesDTO> GetAllByAtendimentoEncerradoEm(DateTime value );
        public IEnumerable<SesoesDTO> GetAllByVersaoAtendimento(int value );
        public IEnumerable<SesoesDTO> GetAllByRegistroFinalizadoEm(DateTime value );
        public IEnumerable<SesoesDTO> GetAllByRegistroFinalizadoPorUserId(int value );
        public IEnumerable<SesoesDTO> GetAllBySugestoesIncorporadas(string value );
        public IEnumerable<SesoesDTO> GetAllByServicoNome(string value );
        public IEnumerable<SesoesDTO> GetAllByModeloConsulta(int value );
        public IEnumerable<SesoesDTO> GetAllByVersaoModeloConsulta(int value );
        public IEnumerable<SesoesDTO> GetAllByRecorrenciaId(string value );
        public IEnumerable<SesoesDTO> GetAllByModeloResumoId(string value );
        public DataPagination<SesoesStandardDTO> GetSesoesGeral(ICommandRead command );
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationRepositoryInterfacesReadMigration