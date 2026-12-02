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
                                public class yDatacenterAccessFactory
                                {
                                    private readonly Dominio.Interfaces.ILogger _logger;
                                    private readonly Dominio.Interfaces.IDomainTrackingPolicy? _trackingPolicy;

                                    public yDatacenterAccessFactory(Dominio.Interfaces.ILogger logger)
                                        : this(logger, null)
                                    {
                                    }

                                    public yDatacenterAccessFactory(
                                        Dominio.Interfaces.ILogger logger,
                                        Dominio.Interfaces.IDomainTrackingPolicy? trackingPolicy)
                                    {
                                        _logger = logger;
                                        _trackingPolicy = trackingPolicy;
                                    } public IyDatacenterAccessEntity Create(string? id, int centraluserid, string permission, string subjectemail, bool enabled, DateTime grantedatutc, DateTime? revokedatutc, string changedby )
                            {
                                return Create(null, id, centraluserid, permission, subjectemail, enabled, grantedatutc, revokedatutc, changedby);
                            }

                            public IyDatacenterAccessEntity Create(
                                Dominio.Patterns.Domain.DomainOperationContext? context, string? id, int centraluserid, string permission, string subjectemail, bool enabled, DateTime grantedatutc, DateTime? revokedatutc, string changedby, ulong? trackingMask = null )
                            {
                            var entity = new yDatacenterAccessEntity(id, centraluserid, permission, subjectemail, enabled, grantedatutc, revokedatutc, changedby );


                            var effectiveTrackingMask = trackingMask ??
                                _trackingPolicy?.GetMask("yDatacenterAccess", context?.Intent, context?.RecordId) ?? 0UL;
                            var decoratedEntity = new yDatacenterAccessDecorator(entity, _logger, context, effectiveTrackingMask);
                            return decoratedEntity;
                                    }
                                }
                            }
//Dominio.Schemas.CQRS.SourceCodeEntityMigration