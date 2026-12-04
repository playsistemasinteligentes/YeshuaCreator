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
                                public class SessaoDiagnosticaChamadoFactory
                                {
                                    private readonly Dominio.Interfaces.ILogger _logger;
                                    private readonly Dominio.Interfaces.IDomainTrackingPolicy? _trackingPolicy;

                                    public SessaoDiagnosticaChamadoFactory(Dominio.Interfaces.ILogger logger)
                                        : this(logger, null)
                                    {
                                    }

                                    public SessaoDiagnosticaChamadoFactory(
                                        Dominio.Interfaces.ILogger logger,
                                        Dominio.Interfaces.IDomainTrackingPolicy? trackingPolicy)
                                    {
                                        _logger = logger;
                                        _trackingPolicy = trackingPolicy;
                                    } public ISessaoDiagnosticaChamadoEntity Create(string? id, string chamadoid, string? estadojson )
                            {
                                return Create(null, id, chamadoid, estadojson);
                            }

                            public ISessaoDiagnosticaChamadoEntity Create(
                                Dominio.Patterns.Domain.DomainOperationContext? context, string? id, string chamadoid, string? estadojson, ulong? trackingMask = null )
                            {
                            var entity = new SessaoDiagnosticaChamadoEntity(id, chamadoid, estadojson );


                            var effectiveTrackingMask = trackingMask ??
                                _trackingPolicy?.GetMask("SessaoDiagnosticaChamado", context?.Intent, context?.RecordId) ?? 0UL;
                            var decoratedEntity = new SessaoDiagnosticaChamadoDecorator(entity, _logger, context, effectiveTrackingMask);
                            return decoratedEntity;
                                    }
                                }
                            }
//Dominio.Schemas.CQRS.SourceCodeEntityMigration