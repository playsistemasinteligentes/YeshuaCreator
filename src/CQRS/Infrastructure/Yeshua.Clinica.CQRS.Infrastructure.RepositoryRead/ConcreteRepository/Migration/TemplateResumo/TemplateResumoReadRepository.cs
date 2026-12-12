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
    public partial class TemplateResumoReadRepository : ITemplateResumoReadRepository
    {
        protected readonly IUnitOfWork _unitOfWork;
        protected readonly IExecutionContext _executionContext;
       protected readonly ITemplateResumoQueryRead _query;

        public TemplateResumoReadRepository(IUnitOfWork unitOfWork, IExecutionContext executionContext,ITemplateResumoQueryRead query)
        {
            _unitOfWork = unitOfWork;
            _executionContext = executionContext;
            _query = query;
        }

        partial void TryGetTemplateResumoCustom(Command.Read.TemplateResumoReadCommand command, ref DataPagination<TemplateResumoDTO> result, ref bool handled);

        public DataPagination<TemplateResumoDTO> getTemplateResumo(ICommandRead command )
         {
            if (command is Command.Read.TemplateResumoReadCommand c)
                return getTemplateResumo(c );
            throw new NotImplementedException();
        }
        private DataPagination<TemplateResumoDTO> getTemplateResumo(Command.Read.TemplateResumoReadCommand command )
        {
            var customResult = new DataPagination<TemplateResumoDTO>();
            var customHandled = false;
            TryGetTemplateResumoCustom(command, ref customResult, ref customHandled);
            if (customHandled)
                return customResult;

            var query = _query.TemplateResumoQuery(command );

                var itens = _unitOfWork.Query<TemplateResumoDTO>(query.Query,query.Parameters);
                return new DataPagination<TemplateResumoDTO>(
                                itens,
                command.Paginacao?.Page ?? 0,
                command.Paginacao?.PageSize ?? 0,
                command.Paginacao?.PageWhithCount ?? false ? itens.Count() : 0);
        }

        private IEnumerable<TemplateResumoTenantIDDTO> getTemplateResumoReadFKTenantID(Command.Patterns.Command.SearchFKCommand command )
        {
            var query = _query.TemplateResumoTenantIDQuery(command );

                var lista = _unitOfWork.Query<TemplateResumoTenantIDDTO>(query.Query,query.Parameters).ToList();
            return lista;
        }

        public IEnumerable<TemplateResumoTenantIDDTO> getTemplateResumoReadFKTenantID(object command )
        {
            if (command is Command.Patterns.Command.SearchFKCommand c)
            {
                return getTemplateResumoReadFKTenantID(c );
            }
            throw new NotImplementedException();
        }

        private IEnumerable<TemplateResumoUserIdDTO> getTemplateResumoReadFKUserId(Command.Patterns.Command.SearchFKCommand command )
        {
            var query = _query.TemplateResumoUserIdQuery(command );

                var lista = _unitOfWork.Query<TemplateResumoUserIdDTO>(query.Query,query.Parameters).ToList();
            return lista;
        }

        public IEnumerable<TemplateResumoUserIdDTO> getTemplateResumoReadFKUserId(object command )
        {
            if (command is Command.Patterns.Command.SearchFKCommand c)
            {
                return getTemplateResumoReadFKUserId(c );
            }
            throw new NotImplementedException();
        }

        public bool ExistsById(int value )
        {
            var query = _query.ExistsByIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByNome(string value )
        {
            var query = _query.ExistsByNomeQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByConfiguracaoJson(string value )
        {
            var query = _query.ExistsByConfiguracaoJsonQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<int>(query.Query, query.Parameters);
                return result == 1;
        }

        public bool ExistsByAtivo(bool value )
        {
            var query = _query.ExistsByAtivoQuery(value );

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

        public TemplateResumoDTO FirstById(int value )
        {
            var query = _query.FirstByIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<TemplateResumoDTO>(query.Query, query.Parameters);
                return result;
        }

        public TemplateResumoDTO FirstByNome(string value )
        {
            var query = _query.FirstByNomeQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<TemplateResumoDTO>(query.Query, query.Parameters);
                return result;
        }

        public TemplateResumoDTO FirstByConfiguracaoJson(string value )
        {
            var query = _query.FirstByConfiguracaoJsonQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<TemplateResumoDTO>(query.Query, query.Parameters);
                return result;
        }

        public TemplateResumoDTO FirstByAtivo(bool value )
        {
            var query = _query.FirstByAtivoQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<TemplateResumoDTO>(query.Query, query.Parameters);
                return result;
        }

        public TemplateResumoDTO FirstByTenantID(int value )
        {
            var query = _query.FirstByTenantIDQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<TemplateResumoDTO>(query.Query, query.Parameters);
                return result;
        }

        public TemplateResumoDTO FirstByDeleted(bool value )
        {
            var query = _query.FirstByDeletedQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<TemplateResumoDTO>(query.Query, query.Parameters);
                return result;
        }

        public TemplateResumoDTO FirstByChanged(DateTime value )
        {
            var query = _query.FirstByChangedQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<TemplateResumoDTO>(query.Query, query.Parameters);
                return result;
        }

        public TemplateResumoDTO FirstByUserId(int value )
        {
            var query = _query.FirstByUserIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<TemplateResumoDTO>(query.Query, query.Parameters);
                return result;
        }

        public TemplateResumoDTO FirstByOperationalEntityId(string value )
        {
            var query = _query.FirstByOperationalEntityIdQuery(value );

                var result = _unitOfWork.QueryFirstOrDefault<TemplateResumoDTO>(query.Query, query.Parameters);
                return result;
        }

        public IEnumerable<TemplateResumoDTO> GetAllById(int value )
        {
            var query = _query.FirstByIdQuery(value );

                var result = _unitOfWork.Query<TemplateResumoDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<TemplateResumoDTO> GetAllByNome(string value )
        {
            var query = _query.FirstByNomeQuery(value );

                var result = _unitOfWork.Query<TemplateResumoDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<TemplateResumoDTO> GetAllByConfiguracaoJson(string value )
        {
            var query = _query.FirstByConfiguracaoJsonQuery(value );

                var result = _unitOfWork.Query<TemplateResumoDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<TemplateResumoDTO> GetAllByAtivo(bool value )
        {
            var query = _query.FirstByAtivoQuery(value );

                var result = _unitOfWork.Query<TemplateResumoDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<TemplateResumoDTO> GetAllByTenantID(int value )
        {
            var query = _query.FirstByTenantIDQuery(value );

                var result = _unitOfWork.Query<TemplateResumoDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<TemplateResumoDTO> GetAllByDeleted(bool value )
        {
            var query = _query.FirstByDeletedQuery(value );

                var result = _unitOfWork.Query<TemplateResumoDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<TemplateResumoDTO> GetAllByChanged(DateTime value )
        {
            var query = _query.FirstByChangedQuery(value );

                var result = _unitOfWork.Query<TemplateResumoDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<TemplateResumoDTO> GetAllByUserId(int value )
        {
            var query = _query.FirstByUserIdQuery(value );

                var result = _unitOfWork.Query<TemplateResumoDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

        public IEnumerable<TemplateResumoDTO> GetAllByOperationalEntityId(string value )
        {
            var query = _query.FirstByOperationalEntityIdQuery(value );

                var result = _unitOfWork.Query<TemplateResumoDTO>(query.Query,query.Parameters).ToList();
                return result;
        }

    }
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureReadConcreteRepositoryMigration