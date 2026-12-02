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
                    public static class yDatacenterAccessTrackingFields
        {
            public const ulong Id = 1UL << 0;
            public const ulong CentralUserId = 1UL << 1;
            public const ulong Permission = 1UL << 2;
            public const ulong SubjectEmail = 1UL << 3;
            public const ulong Enabled = 1UL << 4;
            public const ulong GrantedAtUtc = 1UL << 5;
            public const ulong RevokedAtUtc = 1UL << 6;
            public const ulong ChangedBy = 1UL << 7;
            public const ulong Deleted = 1UL << 8;
            public const ulong Changed = 1UL << 9;
            public const ulong UserId = 1UL << 10;
            public const ulong OperationalEntityId = 1UL << 11;
        }

        public static class yDatacenterAccessOperationalFields
        {
            public const Dominio.Operational.OperationalDataClassification Id = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification CentralUserId = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification Permission = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification SubjectEmail = Dominio.Operational.OperationalDataClassification.Confidential;
            public const Dominio.Operational.OperationalDataClassification Enabled = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification GrantedAtUtc = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification RevokedAtUtc = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification ChangedBy = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification Deleted = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification Changed = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification UserId = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification OperationalEntityId = Dominio.Operational.OperationalDataClassification.Internal;
        }

        public partial class yDatacenterAccessDecorator : IyDatacenterAccessEntity
{

                        private readonly IyDatacenterAccessEntity _inner;
                        private readonly Dominio.Interfaces.ILogger _logger;
                        private readonly ulong _trackingMask;
                        private readonly string _trackingTraceId;
                        private readonly Dominio.Operational.OperationalExecutionIdentity _trackingExecutionIdentity;
                        private readonly string? _trackingOperation;
                        private readonly string? _trackingRecordId;
                        public yDatacenterAccessDecorator(IyDatacenterAccessEntity inner, Dominio.Interfaces.ILogger logger)
                            : this(inner, logger, null, 0UL)
                        {
                        }

                        public yDatacenterAccessDecorator(
                            IyDatacenterAccessEntity inner,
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
                                                if ((_trackingMask & yDatacenterAccessTrackingFields.Id) != 0UL)
                                                    _logger.DomainValueChanged("yDatacenterAccess", "Id", _trackingTraceId, _trackingOperation, _trackingRecordId, value, yDatacenterAccessOperationalFields.Id, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public int CentralUserId
                                    {
                                        get => _inner.CentralUserId;
                                        set
                                        {
                                            if (_inner.CentralUserId != value)
                                            {
                                                _inner.CentralUserId = value;
                                                if ((_trackingMask & yDatacenterAccessTrackingFields.CentralUserId) != 0UL)
                                                    _logger.DomainValueChanged("yDatacenterAccess", "CentralUserId", _trackingTraceId, _trackingOperation, _trackingRecordId, value, yDatacenterAccessOperationalFields.CentralUserId, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public string Permission
                                    {
                                        get => _inner.Permission;
                                        set
                                        {
                                            if (_inner.Permission != value)
                                            {
                                                _inner.Permission = value;
                                                if ((_trackingMask & yDatacenterAccessTrackingFields.Permission) != 0UL)
                                                    _logger.DomainValueChanged("yDatacenterAccess", "Permission", _trackingTraceId, _trackingOperation, _trackingRecordId, value, yDatacenterAccessOperationalFields.Permission, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public string SubjectEmail
                                    {
                                        get => _inner.SubjectEmail;
                                        set
                                        {
                                            if (_inner.SubjectEmail != value)
                                            {
                                                _inner.SubjectEmail = value;
                                                if ((_trackingMask & yDatacenterAccessTrackingFields.SubjectEmail) != 0UL)
                                                    _logger.DomainValueChanged("yDatacenterAccess", "SubjectEmail", _trackingTraceId, _trackingOperation, _trackingRecordId, value, yDatacenterAccessOperationalFields.SubjectEmail, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public bool Enabled
                                    {
                                        get => _inner.Enabled;
                                        set
                                        {
                                            if (_inner.Enabled != value)
                                            {
                                                _inner.Enabled = value;
                                                if ((_trackingMask & yDatacenterAccessTrackingFields.Enabled) != 0UL)
                                                    _logger.DomainValueChanged("yDatacenterAccess", "Enabled", _trackingTraceId, _trackingOperation, _trackingRecordId, value, yDatacenterAccessOperationalFields.Enabled, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public DateTime GrantedAtUtc
                                    {
                                        get => _inner.GrantedAtUtc;
                                        set
                                        {
                                            if (_inner.GrantedAtUtc != value)
                                            {
                                                _inner.GrantedAtUtc = value;
                                                if ((_trackingMask & yDatacenterAccessTrackingFields.GrantedAtUtc) != 0UL)
                                                    _logger.DomainValueChanged("yDatacenterAccess", "GrantedAtUtc", _trackingTraceId, _trackingOperation, _trackingRecordId, value, yDatacenterAccessOperationalFields.GrantedAtUtc, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public DateTime? RevokedAtUtc
                                    {
                                        get => _inner.RevokedAtUtc;
                                        set
                                        {
                                            if (_inner.RevokedAtUtc != value)
                                            {
                                                _inner.RevokedAtUtc = value;
                                                if ((_trackingMask & yDatacenterAccessTrackingFields.RevokedAtUtc) != 0UL)
                                                    _logger.DomainValueChanged("yDatacenterAccess", "RevokedAtUtc", _trackingTraceId, _trackingOperation, _trackingRecordId, value, yDatacenterAccessOperationalFields.RevokedAtUtc, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public string ChangedBy
                                    {
                                        get => _inner.ChangedBy;
                                        set
                                        {
                                            if (_inner.ChangedBy != value)
                                            {
                                                _inner.ChangedBy = value;
                                                if ((_trackingMask & yDatacenterAccessTrackingFields.ChangedBy) != 0UL)
                                                    _logger.DomainValueChanged("yDatacenterAccess", "ChangedBy", _trackingTraceId, _trackingOperation, _trackingRecordId, value, yDatacenterAccessOperationalFields.ChangedBy, _trackingExecutionIdentity);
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
                                                if ((_trackingMask & yDatacenterAccessTrackingFields.Deleted) != 0UL)
                                                    _logger.DomainValueChanged("yDatacenterAccess", "Deleted", _trackingTraceId, _trackingOperation, _trackingRecordId, value, yDatacenterAccessOperationalFields.Deleted, _trackingExecutionIdentity);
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
                                                if ((_trackingMask & yDatacenterAccessTrackingFields.Changed) != 0UL)
                                                    _logger.DomainValueChanged("yDatacenterAccess", "Changed", _trackingTraceId, _trackingOperation, _trackingRecordId, value, yDatacenterAccessOperationalFields.Changed, _trackingExecutionIdentity);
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
                                                if ((_trackingMask & yDatacenterAccessTrackingFields.UserId) != 0UL)
                                                    _logger.DomainValueChanged("yDatacenterAccess", "UserId", _trackingTraceId, _trackingOperation, _trackingRecordId, value, yDatacenterAccessOperationalFields.UserId, _trackingExecutionIdentity);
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