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
                                public class PacoteEvidenciaDiagnosticaFactory
                                {
                                    private readonly Dominio.Interfaces.ILogger _logger;
                                    private readonly Dominio.Interfaces.IDomainTrackingPolicy? _trackingPolicy;

                                    public PacoteEvidenciaDiagnosticaFactory(Dominio.Interfaces.ILogger logger)
                                        : this(logger, null)
                                    {
                                    }

                                    public PacoteEvidenciaDiagnosticaFactory(
                                        Dominio.Interfaces.ILogger logger,
                                        Dominio.Interfaces.IDomainTrackingPolicy? trackingPolicy)
                                    {
                                        _logger = logger;
                                        _trackingPolicy = trackingPolicy;
                                    } public IPacoteEvidenciaDiagnosticaEntity Create(string? id, string? manifestojson )
                            {
                                return Create(null, id, manifestojson);
                            }

                            public IPacoteEvidenciaDiagnosticaEntity Create(
                                Dominio.Patterns.Domain.DomainOperationContext? context, string? id, string? manifestojson, ulong? trackingMask = null )
                            {
                            var entity = new PacoteEvidenciaDiagnosticaEntity(id, manifestojson );


                            var effectiveTrackingMask = trackingMask ??
                                _trackingPolicy?.GetMask("PacoteEvidenciaDiagnostica", context?.Intent, context?.RecordId) ?? 0UL;
                            var decoratedEntity = new PacoteEvidenciaDiagnosticaDecorator(entity, _logger, context, effectiveTrackingMask);
                            return decoratedEntity;
                                    }
                                }
                            }
//Dominio.Schemas.CQRS.SourceCodeEntityMigration