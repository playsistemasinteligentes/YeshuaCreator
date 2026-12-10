// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeEntityMigration
// </yeshua>


                using System;
                using Dominio.TiposPrimitivos;
                using System.Collections.Generic;
                using System.Linq;
                using System.Text;
                using System.Threading.Tasks;

                namespace Dominio.Entitys
                {
                    public static class PacoteEvidenciaDiagnosticaTrackingFields
        {
            public const ulong Id = 1UL << 0;
            public const ulong ManifestoJson = 1UL << 1;
            public const ulong TenantID = 1UL << 2;
            public const ulong Deleted = 1UL << 3;
            public const ulong Changed = 1UL << 4;
            public const ulong UserId = 1UL << 5;
            public const ulong OperationalEntityId = 1UL << 6;
        }

        public static class PacoteEvidenciaDiagnosticaOperationalFields
        {
            public const Dominio.Operational.OperationalDataClassification Id = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification ManifestoJson = Dominio.Operational.OperationalDataClassification.NeverCapture;
            public const Dominio.Operational.OperationalDataClassification TenantID = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification Deleted = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification Changed = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification UserId = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification OperationalEntityId = Dominio.Operational.OperationalDataClassification.Internal;
        }

        public partial class PacoteEvidenciaDiagnosticaDecorator : IPacoteEvidenciaDiagnosticaEntity
{

                        private readonly IPacoteEvidenciaDiagnosticaEntity _inner;
                        private readonly Dominio.Interfaces.ILogger _logger;
                        private readonly ulong _trackingMask;
                        private readonly string _trackingTraceId;
                        private readonly Dominio.Operational.OperationalExecutionIdentity _trackingExecutionIdentity;
                        private readonly string? _trackingOperation;
                        private readonly string? _trackingRecordId;
                        public PacoteEvidenciaDiagnosticaDecorator(IPacoteEvidenciaDiagnosticaEntity inner, Dominio.Interfaces.ILogger logger)
                            : this(inner, logger, null, 0UL)
                        {
                        }

                        public PacoteEvidenciaDiagnosticaDecorator(
                            IPacoteEvidenciaDiagnosticaEntity inner,
                            Dominio.Interfaces.ILogger logger,
                            Dominio.Patterns.Domain.DomainOperationContext? context,
                            ulong trackingMask)
                        {
                            _inner = inner;
                            _logger = logger;
                            _trackingMask = trackingMask;
                            _trackingTraceId = context?.TraceId ?? string.Empty;
                            _trackingExecutionIdentity = context is null
                                ? default
                                : new Dominio.Operational.OperationalExecutionIdentity(
                                    context.RootOperationId,
                                    context.OperationId,
                                    context.ExecutionId,
                                    context.CausationId);
                            _trackingOperation = context?.Intent;
                            _trackingRecordId = context?.RecordId;
                        }
                                    public string? Id
                                    {
                                        get => _inner.Id;
                                        set
                                        {
                                            if (_inner.Id != value)
                                            {
                                                _inner.Id = value;
                                                if ((_trackingMask & PacoteEvidenciaDiagnosticaTrackingFields.Id) != 0UL)
                                                    _logger.DomainValueChanged("PacoteEvidenciaDiagnostica", "Id", _trackingTraceId, _trackingOperation, _trackingRecordId, value, PacoteEvidenciaDiagnosticaOperationalFields.Id, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public string? ManifestoJson
                                    {
                                        get => _inner.ManifestoJson;
                                        set
                                        {
                                            if (_inner.ManifestoJson != value)
                                            {
                                                _inner.ManifestoJson = value;
                                                if ((_trackingMask & PacoteEvidenciaDiagnosticaTrackingFields.ManifestoJson) != 0UL)
                                                    _logger.DomainValueChanged("PacoteEvidenciaDiagnostica", "ManifestoJson", _trackingTraceId, _trackingOperation, _trackingRecordId, value, PacoteEvidenciaDiagnosticaOperationalFields.ManifestoJson, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public int? TenantID
                                    {
                                        get => _inner.TenantID;
                                        set
                                        {
                                            if (_inner.TenantID != value)
                                            {
                                                _inner.TenantID = value;
                                                if ((_trackingMask & PacoteEvidenciaDiagnosticaTrackingFields.TenantID) != 0UL)
                                                    _logger.DomainValueChanged("PacoteEvidenciaDiagnostica", "TenantID", _trackingTraceId, _trackingOperation, _trackingRecordId, value, PacoteEvidenciaDiagnosticaOperationalFields.TenantID, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public bool? Deleted
                                    {
                                        get => _inner.Deleted;
                                        set
                                        {
                                            if (_inner.Deleted != value)
                                            {
                                                _inner.Deleted = value;
                                                if ((_trackingMask & PacoteEvidenciaDiagnosticaTrackingFields.Deleted) != 0UL)
                                                    _logger.DomainValueChanged("PacoteEvidenciaDiagnostica", "Deleted", _trackingTraceId, _trackingOperation, _trackingRecordId, value, PacoteEvidenciaDiagnosticaOperationalFields.Deleted, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public DateTime? Changed
                                    {
                                        get => _inner.Changed;
                                        set
                                        {
                                            if (_inner.Changed != value)
                                            {
                                                _inner.Changed = value;
                                                if ((_trackingMask & PacoteEvidenciaDiagnosticaTrackingFields.Changed) != 0UL)
                                                    _logger.DomainValueChanged("PacoteEvidenciaDiagnostica", "Changed", _trackingTraceId, _trackingOperation, _trackingRecordId, value, PacoteEvidenciaDiagnosticaOperationalFields.Changed, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public int? UserId
                                    {
                                        get => _inner.UserId;
                                        set
                                        {
                                            if (_inner.UserId != value)
                                            {
                                                _inner.UserId = value;
                                                if ((_trackingMask & PacoteEvidenciaDiagnosticaTrackingFields.UserId) != 0UL)
                                                    _logger.DomainValueChanged("PacoteEvidenciaDiagnostica", "UserId", _trackingTraceId, _trackingOperation, _trackingRecordId, value, PacoteEvidenciaDiagnosticaOperationalFields.UserId, _trackingExecutionIdentity);
                                            }
                                        }
                                    }
    public string OperationalEntityId => _inner.OperationalEntityId;

                        public bool isValidInsert() => _inner.isValidInsert();
                        public bool isValidUpdate() => _inner.isValidUpdate();
                        public bool isValidDelete() => _inner.isValidDelete();
                        public List<string> getErroMensagens() => _inner.getErroMensagens();
                
                }
            }//Dominio.Schemas.CQRS.SourceCodeEntityMigration