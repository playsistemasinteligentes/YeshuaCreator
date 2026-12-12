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
    public interface ITemplateResumoQueryRead 
    {
        public QueryModel TemplateResumoQuery(Command.Read.TemplateResumoReadCommand Command );
        public QueryModel TemplateResumoTenantIDQuery(Command.Patterns.Command.SearchFKCommand Command );
        public QueryModel TemplateResumoUserIdQuery(Command.Patterns.Command.SearchFKCommand Command );
        public QueryModel ExistsByIdQuery(int value );
        public QueryModel ExistsByNomeQuery(string value );
        public QueryModel ExistsByConfiguracaoJsonQuery(string value );
        public QueryModel ExistsByAtivoQuery(bool value );
        public QueryModel ExistsByTenantIDQuery(int value );
        public QueryModel ExistsByDeletedQuery(bool value );
        public QueryModel ExistsByChangedQuery(DateTime value );
        public QueryModel ExistsByUserIdQuery(int value );
        public QueryModel ExistsByOperationalEntityIdQuery(string value );
        public QueryModel FirstByIdQuery(int value );
        public QueryModel FirstByNomeQuery(string value );
        public QueryModel FirstByConfiguracaoJsonQuery(string value );
        public QueryModel FirstByAtivoQuery(bool value );
        public QueryModel FirstByTenantIDQuery(int value );
        public QueryModel FirstByDeletedQuery(bool value );
        public QueryModel FirstByChangedQuery(DateTime value );
        public QueryModel FirstByUserIdQuery(int value );
        public QueryModel FirstByOperationalEntityIdQuery(string value );
    }
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryReadMigration