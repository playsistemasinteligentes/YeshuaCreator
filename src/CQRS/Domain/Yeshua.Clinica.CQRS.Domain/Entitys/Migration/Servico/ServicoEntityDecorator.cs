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
                    public static class ServicoTrackingFields
        {
            public const ulong Id = 1UL << 0;
            public const ulong GrupoServicoId = 1UL << 1;
            public const ulong Nome = 1UL << 2;
            public const ulong Valor = 1UL << 3;
            public const ulong TenantID = 1UL << 4;
            public const ulong Deleted = 1UL << 5;
            public const ulong Changed = 1UL << 6;
            public const ulong UserId = 1UL << 7;
            public const ulong OperationalEntityId = 1UL << 8;
            public const ulong ModeloConsulta = 1UL << 9;
            public const ulong TemplateResumoId = 1UL << 10;
        }

        public static class ServicoOperationalFields
        {
            public const Dominio.Operational.OperationalDataClassification Id = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification GrupoServicoId = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification Nome = Dominio.Operational.OperationalDataClassification.Confidential;
            public const Dominio.Operational.OperationalDataClassification Valor = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification TenantID = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification Deleted = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification Changed = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification UserId = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification OperationalEntityId = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification ModeloConsulta = Dominio.Operational.OperationalDataClassification.Internal;
            public const Dominio.Operational.OperationalDataClassification TemplateResumoId = Dominio.Operational.OperationalDataClassification.Internal;
        }

        public partial class ServicoDecorator : IServicoEntity
{

                        private readonly IServicoEntity _inner;
                        private readonly Dominio.Interfaces.ILogger _logger;
                        private readonly ulong _trackingMask;
                        private readonly string _trackingTraceId;
                        private readonly Dominio.Operational.OperationalExecutionIdentity _trackingExecutionIdentity;
                        private readonly string? _trackingOperation;
                        private readonly string? _trackingRecordId;
                        public ServicoDecorator(IServicoEntity inner, Dominio.Interfaces.ILogger logger)
                            : this(inner, logger, null, 0UL)
                        {
                        }

                        public ServicoDecorator(
                            IServicoEntity inner,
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
                                    public int? Id
                                    {
                                        get => _inner.Id;
                                        set
                                        {
                                            if (_inner.Id != value)
                                            {
                                                _inner.Id = value;
                                                if ((_trackingMask & ServicoTrackingFields.Id) != 0UL)
                                                    _logger.DomainValueChanged("Servico", "Id", _trackingTraceId, _trackingOperation, _trackingRecordId, value, ServicoOperationalFields.Id, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public int? GrupoServicoId
                                    {
                                        get => _inner.GrupoServicoId;
                                        set
                                        {
                                            if (_inner.GrupoServicoId != value)
                                            {
                                                _inner.GrupoServicoId = value;
                                                if ((_trackingMask & ServicoTrackingFields.GrupoServicoId) != 0UL)
                                                    _logger.DomainValueChanged("Servico", "GrupoServicoId", _trackingTraceId, _trackingOperation, _trackingRecordId, value, ServicoOperationalFields.GrupoServicoId, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public string Nome
                                    {
                                        get => _inner.Nome;
                                        set
                                        {
                                            if (_inner.Nome != value)
                                            {
                                                _inner.Nome = value;
                                                if ((_trackingMask & ServicoTrackingFields.Nome) != 0UL)
                                                    _logger.DomainValueChanged("Servico", "Nome", _trackingTraceId, _trackingOperation, _trackingRecordId, value, ServicoOperationalFields.Nome, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public Decimal Valor
                                    {
                                        get => _inner.Valor;
                                        set
                                        {
                                            if (_inner.Valor != value)
                                            {
                                                _inner.Valor = value;
                                                if ((_trackingMask & ServicoTrackingFields.Valor) != 0UL)
                                                    _logger.DomainValueChanged("Servico", "Valor", _trackingTraceId, _trackingOperation, _trackingRecordId, value, ServicoOperationalFields.Valor, _trackingExecutionIdentity);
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
                                                if ((_trackingMask & ServicoTrackingFields.TenantID) != 0UL)
                                                    _logger.DomainValueChanged("Servico", "TenantID", _trackingTraceId, _trackingOperation, _trackingRecordId, value, ServicoOperationalFields.TenantID, _trackingExecutionIdentity);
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
                                                if ((_trackingMask & ServicoTrackingFields.Deleted) != 0UL)
                                                    _logger.DomainValueChanged("Servico", "Deleted", _trackingTraceId, _trackingOperation, _trackingRecordId, value, ServicoOperationalFields.Deleted, _trackingExecutionIdentity);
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
                                                if ((_trackingMask & ServicoTrackingFields.Changed) != 0UL)
                                                    _logger.DomainValueChanged("Servico", "Changed", _trackingTraceId, _trackingOperation, _trackingRecordId, value, ServicoOperationalFields.Changed, _trackingExecutionIdentity);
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
                                                if ((_trackingMask & ServicoTrackingFields.UserId) != 0UL)
                                                    _logger.DomainValueChanged("Servico", "UserId", _trackingTraceId, _trackingOperation, _trackingRecordId, value, ServicoOperationalFields.UserId, _trackingExecutionIdentity);
                                            }
                                        }
                                    }
    public string OperationalEntityId => _inner.OperationalEntityId;

                                    public int? ModeloConsulta
                                    {
                                        get => _inner.ModeloConsulta;
                                        set
                                        {
                                            if (_inner.ModeloConsulta != value)
                                            {
                                                _inner.ModeloConsulta = value;
                                                if ((_trackingMask & ServicoTrackingFields.ModeloConsulta) != 0UL)
                                                    _logger.DomainValueChanged("Servico", "ModeloConsulta", _trackingTraceId, _trackingOperation, _trackingRecordId, value, ServicoOperationalFields.ModeloConsulta, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                                    public int? TemplateResumoId
                                    {
                                        get => _inner.TemplateResumoId;
                                        set
                                        {
                                            if (_inner.TemplateResumoId != value)
                                            {
                                                _inner.TemplateResumoId = value;
                                                if ((_trackingMask & ServicoTrackingFields.TemplateResumoId) != 0UL)
                                                    _logger.DomainValueChanged("Servico", "TemplateResumoId", _trackingTraceId, _trackingOperation, _trackingRecordId, value, ServicoOperationalFields.TemplateResumoId, _trackingExecutionIdentity);
                                            }
                                        }
                                    }

                        public bool isValidInsert() => _inner.isValidInsert();
                        public bool isValidUpdate() => _inner.isValidUpdate();
                        public bool isValidDelete() => _inner.isValidDelete();
                        public List<string> getErroMensagens() => _inner.getErroMensagens();
                
                }
            }//Dominio.Schemas.CQRS.SourceCodeEntityMigration