// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryWriteMigration
// </yeshua>

using Shered.DB;
using Dominio.Entitys;
namespace IQuery.Write
{

    public interface ITemplateResumoQueryWrite 
     {
        public QueryModel InserirTemplateResumoQuery(ITemplateResumoEntity TemplateResumo);
        public QueryModel UpdateTemplateResumoQuery(ITemplateResumoEntity TemplateResumo);
        QueryModel UpdateNome(int id, string value);
        QueryModel UpdateConfiguracaoJson(int id, string value);
        QueryModel UpdateAtivo(int id, bool value);
        QueryModel UpdateTenantID(int id, int value);
        QueryModel UpdateDeleted(int id, bool value);
        QueryModel UpdateChanged(int id, DateTime value);
        QueryModel UpdateUserId(int id, int value);
        QueryModel UpdateOperationalEntityId(int id, string value);
        public QueryModel DeleteTemplateResumoQuery(ITemplateResumoEntity TemplateResumo);
    }
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryWriteMigration