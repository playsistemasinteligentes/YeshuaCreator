// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeEntityMigration
// </yeshua>



                            namespace Dominio.Entitys
                            {
                                public class TemplateResumoFactory
                                {
                                    private readonly Dominio.Interfaces.ILogger _logger;
                                    private readonly Dominio.Interfaces.IDomainTrackingPolicy? _trackingPolicy;

                                    public TemplateResumoFactory(Dominio.Interfaces.ILogger logger)
                                        : this(logger, null)
                                    {
                                    }

                                    public TemplateResumoFactory(
                                        Dominio.Interfaces.ILogger logger,
                                        Dominio.Interfaces.IDomainTrackingPolicy? trackingPolicy)
                                    {
                                        _logger = logger;
                                        _trackingPolicy = trackingPolicy;
                                    } public ITemplateResumoEntity Create(int? id, string nome, string configuracaojson, bool ativo )
                            {
                                return Create(null, id, nome, configuracaojson, ativo);
                            }

                            public ITemplateResumoEntity Create(
                                Dominio.Patterns.Domain.DomainOperationContext? context, int? id, string nome, string configuracaojson, bool ativo, ulong? trackingMask = null )
                            {
                            var entity = new TemplateResumoEntity(id, nome, configuracaojson, ativo );


                            var effectiveTrackingMask = trackingMask ??
                                _trackingPolicy?.GetMask("TemplateResumo", context?.Intent, context?.RecordId) ?? 0UL;
                            var decoratedEntity = new TemplateResumoDecorator(entity, _logger, context, effectiveTrackingMask);
                            return decoratedEntity;
                                    }
                                }
                            }
//Dominio.Schemas.CQRS.SourceCodeEntityMigration