// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeInfraestructureReadConcreteRepositoryMigration
// </yeshua>

using Dapper;
using Repositorio.Outputs;
using RepositoryInterfaces.Patterns.Command;
using RepositoryInterfaces.Patterns.Repository;
using Read.Repository;
using IRepository.Read;
using IQuery.Read;
using Aplication.Interfaces.Services;
using RepositoryInterfaces.Patterns.UnitOfWork;
using Shered.DB.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Read.Repository
{
    public partial class SesoesReadRepository : ISesoesReadRepository
    {
        protected readonly IUnitOfWork _unitOfWork;
        protected readonly IExecutionContext _executionContext;
       protected readonly ISesoesQueryRead _query;

        public SesoesReadRepository(IUnitOfWork unitOfWork, IExecutionContext executionContext,ISesoesQueryRead query)
        {
            _unitOfWork = unitOfWork;
            _executionContext = executionContext;
            _query = query;
        }

        partial void TryGetSesoesCustom(Command.Read.SesoesReadCommand command, ref DataPagination<SesoesDTO> result, ref bool handled);

        public DataPagination<SesoesDTO> getSesoes(ICommandRead command )
         {
            if (command is Command.Read.SesoesReadCommand c)
                return getSesoes(c );
            throw new NotImplementedException();
        }
        private DataPagination<SesoesDTO> getSesoes(Command.Read.SesoesReadCommand command )
        {
            var customResult = new DataPagination<SesoesDTO>();
            var customHandled = false;
            TryGetSesoesCustom(command, ref customResult, ref customHandled);
            if (customHandled)
                return customResult;

            var query = _query.SesoesQuery(command );

                var itens = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters);
                return new DataPagination<SesoesDTO>(
                                itens,
                command.Paginacao?.Page ?? 0,
                command.Paginacao?.PageSize ?? 0,
                command.Paginacao?.PageWhithCount ?? false ? itens.Count() : 0);
        }

        private IEnumerable<SesoesPacienteIdDTO> getSesoesReadFKPacienteId(Command.Patterns.Command.SearchFKCommand command )
        {
            var query = _query.SesoesPacienteIdQuery(command );

                var lista = _unitOfWork.Query<SesoesPacienteIdDTO>(query.Query,query.Parameters).ToList();
            return lista;
        }

        public IEnumerable<SesoesPacienteIdDTO> getSesoesReadFKPacienteId(object command )
        {
            if (command is Command.Patterns.Command.SearchFKCommand c)
            {
                return getSesoesReadFKPacienteId(c );
            }
            throw new NotImplementedException();
        }

        private IEnumerable<SesoesServicoIdDTO> getSesoesReadFKServicoId(Command.Patterns.Command.SearchFKCommand command )
        {
            var query = _query.SesoesServicoIdQuery(command );

                var lista = _unitOfWork.Query<SesoesServicoIdDTO>(query.Query,query.Parameters).ToList();
            return lista;
        }

        public IEnumerable<SesoesServicoIdDTO> getSesoesReadFKServicoId(object command )
        {
            if (command is Command.Patterns.Command.SearchFKCommand c)
            {
                return getSesoesReadFKServicoId(c );
            }
            throw new NotImplementedException();
        }

        private IEnumerable<SesoesMovimentacaoFinanceiraIdDTO> getSesoesReadFKMovimentacaoFinanceiraId(Command.Patterns.Command.SearchFKCommand command )
        {
            var query = _query.SesoesMovimentacaoFinanceiraIdQuery(command );

                var lista = _unitOfWork.Query<SesoesMovimentacaoFinanceiraIdDTO>(query.Query,query.Parameters).ToList();
            return lista;
        }

        public IEnumerable<SesoesMovimentacaoFinanceiraIdDTO> getSesoesReadFKMovimentacaoFinanceiraId(object command )
        {
            if (command is Command.Patterns.Command.SearchFKCommand c)
            {
                return getSesoesReadFKMovimentacaoFinanceiraId(c );
            }
            throw new NotImplementedException();
        }

        private IEnumerable<SesoesProfissionalIdDTO> getSesoesReadFKProfissionalId(Command.Patterns.Command.SearchFKCommand command )
        {
            var query = _query.SesoesProfissionalIdQuery(command );

                var lista = _unitOfWork.Query<SesoesProfissionalIdDTO>(query.Query,query.Parameters).ToList();
            return lista;
        }

        public IEnumerable<SesoesProfissionalIdDTO> getSesoesReadFKProfissionalId(object command )
        {
            if (command is Command.Patterns.Command.SearchFKCommand c)
            {
                return getSesoesReadFKProfissionalId(c );
            }
            throw new NotImplementedException();
        }

        private IEnumerable<SesoesTenantIDDTO> getSesoesReadFKTenantID(Command.Patterns.Command.SearchFKCommand command )
        {
            var query = _query.SesoesTenantIDQuery(command );

                var lista = _unitOfWork.Query<SesoesTenantIDDTO>(query.Query,query.Parameters).ToList();
            return lista;
        }

        public IEnumerable<SesoesTenantIDDTO> getSesoesReadFKTenantID(object command )
        {
            if (command is Command.Patterns.Command.SearchFKCommand c)
            {
                return getSesoesReadFKTenantID(c );
            }
            throw new NotImplementedException();
        }

        private IEnumerable<SesoesUserIdDTO> getSesoesReadFKUserId(Command.Patterns.Command.SearchFKCommand command )
        {
            var query = _query.SesoesUserIdQuery(command );

                var lista = _unitOfWork.Query<SesoesUserIdDTO>(query.Query,query.Parameters).ToList();
            return lista;
        }

        public IEnumerable<SesoesUserIdDTO> getSesoesReadFKUserId(object command )
        {
            if (command is Command.Patterns.Command.SearchFKCommand c)
            {
                return getSesoesReadFKUserId(c );
            }
            throw new NotImplementedException();
        }

        private IEnumerable<SesoesRegistroFinalizadoPorUserIdDTO> getSesoesReadFKRegistroFinalizadoPorUserId(Command.Patterns.Command.SearchFKCommand command )
        {
            var query = _query.SesoesRegistroFinalizadoPorUserIdQuery(command );

                var lista = _unitOfWork.Query<SesoesRegistroFinalizadoPorUserIdDTO>(query.Query,query.Parameters).ToList();
            return lista;
        }

        public IEnumerable<SesoesRegistroFinalizadoPorUserIdDTO> getSesoesReadFKRegistroFinalizadoPorUserId(object command )
        {
            if (command is Command.Patterns.Command.SearchFKCommand c)
            {
                return getSesoesReadFKRegistroFinalizadoPorUserId(c );
            }
            throw new NotImplementedException();
        }

        public bool ExistsByPacienteId(int value )
        {
            var query = _query.ExistsByPacienteIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByDataInicio(DateTime value )
        {
            var query = _query.ExistsByDataInicioQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByDataFim(DateTime value )
        {
            var query = _query.ExistsByDataFimQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByStatusAgendamento(int value )
        {
            var query = _query.ExistsByStatusAgendamentoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByStatusProntuario(int value )
        {
            var query = _query.ExistsByStatusProntuarioQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByProntuario(string value )
        {
            var query = _query.ExistsByProntuarioQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByQueixaPrincipal(string value )
        {
            var query = _query.ExistsByQueixaPrincipalQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByRegistroDocumental(string value )
        {
            var query = _query.ExistsByRegistroDocumentalQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsBySintomasRelatados(string value )
        {
            var query = _query.ExistsBySintomasRelatadosQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByMudancasDesdeUltimaSessaao(int value )
        {
            var query = _query.ExistsByMudancasDesdeUltimaSessaaoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByComportamentoObservado(string value )
        {
            var query = _query.ExistsByComportamentoObservadoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByEstadoEmocionalGeral(string value )
        {
            var query = _query.ExistsByEstadoEmocionalGeralQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByDiscursoPensamentos(string value )
        {
            var query = _query.ExistsByDiscursoPensamentosQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByUsoMedicacao(string value )
        {
            var query = _query.ExistsByUsoMedicacaoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByTecnicasUtilizadas(string value )
        {
            var query = _query.ExistsByTecnicasUtilizadasQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByQuestionamentosReflexoesAbordadas(string value )
        {
            var query = _query.ExistsByQuestionamentosReflexoesAbordadasQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByExerciciosTarefasSugeridas(string value )
        {
            var query = _query.ExistsByExerciciosTarefasSugeridasQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByDiagnoosticoHipoteseDiagnoostica(string value )
        {
            var query = _query.ExistsByDiagnoosticoHipoteseDiagnoosticaQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByObjetivosCurtoPrazo(string value )
        {
            var query = _query.ExistsByObjetivosCurtoPrazoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByObjetivosLongoPrazo(string value )
        {
            var query = _query.ExistsByObjetivosLongoPrazoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByFrequenciaSugeridaSessooes(string value )
        {
            var query = _query.ExistsByFrequenciaSugeridaSessooesQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByEncaminhamentoOutrosProfissionais(string value )
        {
            var query = _query.ExistsByEncaminhamentoOutrosProfissionaisQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByInformacoesRelevantesFuturasConsultas(string value )
        {
            var query = _query.ExistsByInformacoesRelevantesFuturasConsultasQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByFeedbackPacienteSobreProcessoTerapeeutico(string value )
        {
            var query = _query.ExistsByFeedbackPacienteSobreProcessoTerapeeuticoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsById(int value )
        {
            var query = _query.ExistsByIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByServicoId(int value )
        {
            var query = _query.ExistsByServicoIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByMovimentacaoFinanceiraId(int value )
        {
            var query = _query.ExistsByMovimentacaoFinanceiraIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByProfissionalId(int value )
        {
            var query = _query.ExistsByProfissionalIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByTenantID(int value )
        {
            var query = _query.ExistsByTenantIDQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByDeleted(bool value )
        {
            var query = _query.ExistsByDeletedQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByChanged(DateTime value )
        {
            var query = _query.ExistsByChangedQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByUserId(int value )
        {
            var query = _query.ExistsByUserIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByOperationalEntityId(string value )
        {
            var query = _query.ExistsByOperationalEntityIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByAtendimentoIniciadoEm(DateTime value )
        {
            var query = _query.ExistsByAtendimentoIniciadoEmQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByAtendimentoEncerradoEm(DateTime value )
        {
            var query = _query.ExistsByAtendimentoEncerradoEmQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByVersaoAtendimento(int value )
        {
            var query = _query.ExistsByVersaoAtendimentoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByRegistroFinalizadoEm(DateTime value )
        {
            var query = _query.ExistsByRegistroFinalizadoEmQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByRegistroFinalizadoPorUserId(int value )
        {
            var query = _query.ExistsByRegistroFinalizadoPorUserIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsBySugestoesIncorporadas(string value )
        {
            var query = _query.ExistsBySugestoesIncorporadasQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByServicoNome(string value )
        {
            var query = _query.ExistsByServicoNomeQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByModeloConsulta(int value )
        {
            var query = _query.ExistsByModeloConsultaQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByVersaoModeloConsulta(int value )
        {
            var query = _query.ExistsByVersaoModeloConsultaQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByRecorrenciaId(string value )
        {
            var query = _query.ExistsByRecorrenciaIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByModeloResumoId(string value )
        {
            var query = _query.ExistsByModeloResumoIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public SesoesDTO FirstByPacienteId(int value )
        {
            var query = _query.FirstByPacienteIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByDataInicio(DateTime value )
        {
            var query = _query.FirstByDataInicioQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByDataFim(DateTime value )
        {
            var query = _query.FirstByDataFimQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByStatusAgendamento(int value )
        {
            var query = _query.FirstByStatusAgendamentoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByStatusProntuario(int value )
        {
            var query = _query.FirstByStatusProntuarioQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByProntuario(string value )
        {
            var query = _query.FirstByProntuarioQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByQueixaPrincipal(string value )
        {
            var query = _query.FirstByQueixaPrincipalQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByRegistroDocumental(string value )
        {
            var query = _query.FirstByRegistroDocumentalQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstBySintomasRelatados(string value )
        {
            var query = _query.FirstBySintomasRelatadosQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByMudancasDesdeUltimaSessaao(int value )
        {
            var query = _query.FirstByMudancasDesdeUltimaSessaaoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByComportamentoObservado(string value )
        {
            var query = _query.FirstByComportamentoObservadoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByEstadoEmocionalGeral(string value )
        {
            var query = _query.FirstByEstadoEmocionalGeralQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByDiscursoPensamentos(string value )
        {
            var query = _query.FirstByDiscursoPensamentosQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByUsoMedicacao(string value )
        {
            var query = _query.FirstByUsoMedicacaoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByTecnicasUtilizadas(string value )
        {
            var query = _query.FirstByTecnicasUtilizadasQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByQuestionamentosReflexoesAbordadas(string value )
        {
            var query = _query.FirstByQuestionamentosReflexoesAbordadasQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByExerciciosTarefasSugeridas(string value )
        {
            var query = _query.FirstByExerciciosTarefasSugeridasQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByDiagnoosticoHipoteseDiagnoostica(string value )
        {
            var query = _query.FirstByDiagnoosticoHipoteseDiagnoosticaQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByObjetivosCurtoPrazo(string value )
        {
            var query = _query.FirstByObjetivosCurtoPrazoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByObjetivosLongoPrazo(string value )
        {
            var query = _query.FirstByObjetivosLongoPrazoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByFrequenciaSugeridaSessooes(string value )
        {
            var query = _query.FirstByFrequenciaSugeridaSessooesQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByEncaminhamentoOutrosProfissionais(string value )
        {
            var query = _query.FirstByEncaminhamentoOutrosProfissionaisQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByInformacoesRelevantesFuturasConsultas(string value )
        {
            var query = _query.FirstByInformacoesRelevantesFuturasConsultasQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByFeedbackPacienteSobreProcessoTerapeeutico(string value )
        {
            var query = _query.FirstByFeedbackPacienteSobreProcessoTerapeeuticoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstById(int value )
        {
            var query = _query.FirstByIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByServicoId(int value )
        {
            var query = _query.FirstByServicoIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByMovimentacaoFinanceiraId(int value )
        {
            var query = _query.FirstByMovimentacaoFinanceiraIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByProfissionalId(int value )
        {
            var query = _query.FirstByProfissionalIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByTenantID(int value )
        {
            var query = _query.FirstByTenantIDQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByDeleted(bool value )
        {
            var query = _query.FirstByDeletedQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByChanged(DateTime value )
        {
            var query = _query.FirstByChangedQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByUserId(int value )
        {
            var query = _query.FirstByUserIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByOperationalEntityId(string value )
        {
            var query = _query.FirstByOperationalEntityIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByAtendimentoIniciadoEm(DateTime value )
        {
            var query = _query.FirstByAtendimentoIniciadoEmQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByAtendimentoEncerradoEm(DateTime value )
        {
            var query = _query.FirstByAtendimentoEncerradoEmQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByVersaoAtendimento(int value )
        {
            var query = _query.FirstByVersaoAtendimentoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByRegistroFinalizadoEm(DateTime value )
        {
            var query = _query.FirstByRegistroFinalizadoEmQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByRegistroFinalizadoPorUserId(int value )
        {
            var query = _query.FirstByRegistroFinalizadoPorUserIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstBySugestoesIncorporadas(string value )
        {
            var query = _query.FirstBySugestoesIncorporadasQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByServicoNome(string value )
        {
            var query = _query.FirstByServicoNomeQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByModeloConsulta(int value )
        {
            var query = _query.FirstByModeloConsultaQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByVersaoModeloConsulta(int value )
        {
            var query = _query.FirstByVersaoModeloConsultaQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByRecorrenciaId(string value )
        {
            var query = _query.FirstByRecorrenciaIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public SesoesDTO FirstByModeloResumoId(string value )
        {
            var query = _query.FirstByModeloResumoIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<SesoesDTO>(query.Query, query.Parameters);
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByPacienteId(int value )
        {
            var query = _query.FirstByPacienteIdQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByDataInicio(DateTime value )
        {
            var query = _query.FirstByDataInicioQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByDataFim(DateTime value )
        {
            var query = _query.FirstByDataFimQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByStatusAgendamento(int value )
        {
            var query = _query.FirstByStatusAgendamentoQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByStatusProntuario(int value )
        {
            var query = _query.FirstByStatusProntuarioQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByProntuario(string value )
        {
            var query = _query.FirstByProntuarioQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByQueixaPrincipal(string value )
        {
            var query = _query.FirstByQueixaPrincipalQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByRegistroDocumental(string value )
        {
            var query = _query.FirstByRegistroDocumentalQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllBySintomasRelatados(string value )
        {
            var query = _query.FirstBySintomasRelatadosQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByMudancasDesdeUltimaSessaao(int value )
        {
            var query = _query.FirstByMudancasDesdeUltimaSessaaoQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByComportamentoObservado(string value )
        {
            var query = _query.FirstByComportamentoObservadoQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByEstadoEmocionalGeral(string value )
        {
            var query = _query.FirstByEstadoEmocionalGeralQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByDiscursoPensamentos(string value )
        {
            var query = _query.FirstByDiscursoPensamentosQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByUsoMedicacao(string value )
        {
            var query = _query.FirstByUsoMedicacaoQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByTecnicasUtilizadas(string value )
        {
            var query = _query.FirstByTecnicasUtilizadasQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByQuestionamentosReflexoesAbordadas(string value )
        {
            var query = _query.FirstByQuestionamentosReflexoesAbordadasQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByExerciciosTarefasSugeridas(string value )
        {
            var query = _query.FirstByExerciciosTarefasSugeridasQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByDiagnoosticoHipoteseDiagnoostica(string value )
        {
            var query = _query.FirstByDiagnoosticoHipoteseDiagnoosticaQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByObjetivosCurtoPrazo(string value )
        {
            var query = _query.FirstByObjetivosCurtoPrazoQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByObjetivosLongoPrazo(string value )
        {
            var query = _query.FirstByObjetivosLongoPrazoQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByFrequenciaSugeridaSessooes(string value )
        {
            var query = _query.FirstByFrequenciaSugeridaSessooesQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByEncaminhamentoOutrosProfissionais(string value )
        {
            var query = _query.FirstByEncaminhamentoOutrosProfissionaisQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByInformacoesRelevantesFuturasConsultas(string value )
        {
            var query = _query.FirstByInformacoesRelevantesFuturasConsultasQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByFeedbackPacienteSobreProcessoTerapeeutico(string value )
        {
            var query = _query.FirstByFeedbackPacienteSobreProcessoTerapeeuticoQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllById(int value )
        {
            var query = _query.FirstByIdQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByServicoId(int value )
        {
            var query = _query.FirstByServicoIdQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByMovimentacaoFinanceiraId(int value )
        {
            var query = _query.FirstByMovimentacaoFinanceiraIdQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByProfissionalId(int value )
        {
            var query = _query.FirstByProfissionalIdQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByTenantID(int value )
        {
            var query = _query.FirstByTenantIDQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByDeleted(bool value )
        {
            var query = _query.FirstByDeletedQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByChanged(DateTime value )
        {
            var query = _query.FirstByChangedQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByUserId(int value )
        {
            var query = _query.FirstByUserIdQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByOperationalEntityId(string value )
        {
            var query = _query.FirstByOperationalEntityIdQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByAtendimentoIniciadoEm(DateTime value )
        {
            var query = _query.FirstByAtendimentoIniciadoEmQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByAtendimentoEncerradoEm(DateTime value )
        {
            var query = _query.FirstByAtendimentoEncerradoEmQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByVersaoAtendimento(int value )
        {
            var query = _query.FirstByVersaoAtendimentoQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByRegistroFinalizadoEm(DateTime value )
        {
            var query = _query.FirstByRegistroFinalizadoEmQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByRegistroFinalizadoPorUserId(int value )
        {
            var query = _query.FirstByRegistroFinalizadoPorUserIdQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllBySugestoesIncorporadas(string value )
        {
            var query = _query.FirstBySugestoesIncorporadasQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByServicoNome(string value )
        {
            var query = _query.FirstByServicoNomeQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByModeloConsulta(int value )
        {
            var query = _query.FirstByModeloConsultaQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByVersaoModeloConsulta(int value )
        {
            var query = _query.FirstByVersaoModeloConsultaQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByRecorrenciaId(string value )
        {
            var query = _query.FirstByRecorrenciaIdQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<SesoesDTO> GetAllByModeloResumoId(string value )
        {
            var query = _query.FirstByModeloResumoIdQuery(value );

                var result = _unitOfWork.Query<SesoesDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public DataPagination<SesoesStandardDTO> GetSesoesGeral(ICommandRead command )
        {
            if (command is Command.Read.SesoesGeralCommand c)
             {
                var query = _query.SesoesGeralQuery(c );

                var itens = _unitOfWork.Query<SesoesStandardDTO>(query.Query,query.Parameters);
                return new DataPagination<SesoesStandardDTO>(
                                itens,
                command.Paginacao?.Page ?? 0,
                command.Paginacao?.PageSize ?? 0,
                command.Paginacao?.PageWhithCount ?? false ? itens.Count() : 0);
             }
            throw new NotImplementedException();
        }

    }
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureReadConcreteRepositoryMigration