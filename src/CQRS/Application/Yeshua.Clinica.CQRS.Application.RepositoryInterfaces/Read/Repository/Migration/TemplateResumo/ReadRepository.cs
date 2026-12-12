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
    public partial interface ITemplateResumoReadRepository
    {
        public DataPagination<TemplateResumoDTO> getTemplateResumo(ICommandRead command );
        public IEnumerable<TemplateResumoTenantIDDTO> getTemplateResumoReadFKTenantID(object command );
        public IEnumerable<TemplateResumoUserIdDTO> getTemplateResumoReadFKUserId(object command );
        public bool ExistsById(int value );
        public bool ExistsByNome(string value );
        public bool ExistsByConfiguracaoJson(string value );
        public bool ExistsByAtivo(bool value );
        public bool ExistsByTenantID(int value );
        public bool ExistsByDeleted(bool value );
        public bool ExistsByChanged(DateTime value );
        public bool ExistsByUserId(int value );
        public bool ExistsByOperationalEntityId(string value );
        public TemplateResumoDTO FirstById(int value );
        public TemplateResumoDTO FirstByNome(string value );
        public TemplateResumoDTO FirstByConfiguracaoJson(string value );
        public TemplateResumoDTO FirstByAtivo(bool value );
        public TemplateResumoDTO FirstByTenantID(int value );
        public TemplateResumoDTO FirstByDeleted(bool value );
        public TemplateResumoDTO FirstByChanged(DateTime value );
        public TemplateResumoDTO FirstByUserId(int value );
        public TemplateResumoDTO FirstByOperationalEntityId(string value );
        public IEnumerable<TemplateResumoDTO> GetAllById(int value );
        public IEnumerable<TemplateResumoDTO> GetAllByNome(string value );
        public IEnumerable<TemplateResumoDTO> GetAllByConfiguracaoJson(string value );
        public IEnumerable<TemplateResumoDTO> GetAllByAtivo(bool value );
        public IEnumerable<TemplateResumoDTO> GetAllByTenantID(int value );
        public IEnumerable<TemplateResumoDTO> GetAllByDeleted(bool value );
        public IEnumerable<TemplateResumoDTO> GetAllByChanged(DateTime value );
        public IEnumerable<TemplateResumoDTO> GetAllByUserId(int value );
        public IEnumerable<TemplateResumoDTO> GetAllByOperationalEntityId(string value );
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationRepositoryInterfacesReadMigration