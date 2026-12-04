// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeInfrastructureOperationalControlStateMigration
// </yeshua>

// <operational-spec>
// standard: OPERATIONAL_SUPPORT_ADOPTION_STANDARD
// gates: G7
// depths: D2
// severities: Information,Warning,Error
// modes: notApplicable
// dataClassification: SafeMetadata,IdentifierOnly,NeverCapture
// identities: Application,TenantId,UserId,DiagnosticSessionId,PolicyRevision,TraceId,RootOperationId,OperationId,ExecutionId
// technicalOutcomes: Success,Failure
// businessOutcomes: notApplicable
// evidence: docs/operational/evidencias/issue-89/VALIDATION.md
// </operational-spec>

using Aplication.Interfaces.Services;
using Dominio.Operational;
using Dominio.Interfaces;
using Dominio.Entitys;
using System.Collections.Concurrent;

namespace Yeshua.Generated.OperationalControl;

public sealed record OperationalLoggingPolicy(
    string Application,
    string Environment,
    string Revision,
    string DefaultLevel,
    string DefaultDepth,
    IReadOnlyList<DiagnosticTarget> Targets,
    DateTimeOffset UpdatedAtUtc,
    string Source)
{
    public IReadOnlyList<DiagnosticPolicyAuditEntry> DiagnosticAudit { get; init; } = [];
    internal IReadOnlyList<DiagnosticTarget> BaselineTargets { get; init; } = [];
    internal IReadOnlyDictionary<string, DiagnosticTarget[]> SessionTargets { get; init; } =
        new Dictionary<string, DiagnosticTarget[]>(StringComparer.OrdinalIgnoreCase);
    internal DateTimeOffset? NextExpirationUtc { get; init; }

}

public sealed record DiagnosticPolicyAuditEntry(
    string DiagnosticSessionId,
    string Action,
    DateTimeOffset OccurredAtUtc,
    string RequestedBy,
    string ApprovedBy,
    string Justification)
{
    public bool ScopedToSession { get; init; }
}

public sealed record OperationalLoggingPolicyUpdate(
    string DefaultLevel,
    string DefaultDepth,
    IReadOnlyList<DiagnosticTarget>? Targets);

public sealed record DiagnosticTarget(
    string? Component,
    string? Operation,
    string? Entity,
    string? RecordId,
    string Level,
    string Depth,
    DateTimeOffset? ExpiresAtUtc)
{
    public string? Field { get; init; }
    public string? OperationId { get; init; }
    public string? DiagnosticSessionId { get; init; }
    public string? PolicyRevision { get; init; }
    public bool RequireExplicitSession { get; init; }
    public string? RequestedBy { get; init; }
    public string? ApprovedBy { get; init; }
    public string? Justification { get; init; }
    public DateTimeOffset? StartsAtUtc { get; init; }
    public int? MaximumCaptures { get; init; }
    public IReadOnlyList<string>? AuthorizedFields { get; init; }
    public int? TenantId { get; init; }
    public int? UserId { get; init; }
}

public readonly record struct OperationalLoggingContext(
    string? Component,
    string? Operation,
    string? Entity,
    string? RecordId)
{
    public string? Field { get; init; }
    public string? OperationId { get; init; }
    public int? TenantId { get; init; }
    public int? UserId { get; init; }
}

public readonly record struct OperationalLoggingDecision(
    bool Enabled,
    string Level,
    string Depth,
    DiagnosticTarget? MatchedTarget);

public interface IOperationalLoggingPolicyAccessor
{
    OperationalLoggingPolicy Current { get; }
    OperationalLoggingDecision Evaluate(OperationalLoggingContext context);
    OperationalLoggingPolicy ForSynchronization(bool verifiedWorker)
    {
        var policy = Current;
        return verifiedWorker ? policy : policy with
        {
            Targets = policy.Targets.Where(target => !target.RequireExplicitSession).ToArray(),
            DiagnosticAudit = policy.DiagnosticAudit.Where(entry => !entry.ScopedToSession).ToArray()
        };
    }
}

public sealed class OperationalLoggingPolicyState :
    IOperationalLoggingPolicyAccessor,
    IOperationalTelemetryPolicy,
    IDomainTrackingPolicy,
    IDiagnosticPolicyInstaller
{
    private OperationalLoggingPolicy _current;
    private readonly ConcurrentDictionary<string, int> _diagnosticCaptureCounts =
        new(StringComparer.OrdinalIgnoreCase);

    public OperationalLoggingPolicyState(string application, string environment)
    {
        _current = new OperationalLoggingPolicy(
            application,
            environment,
            "LOCAL-BASELINE",
            "Information",
            "D0",
            [],
            DateTimeOffset.UtcNow,
            "LocalBaseline");
    }

    public OperationalLoggingPolicy Current => RefreshExpiredTargets();

    private readonly ConcurrentDictionary<string, DateTimeOffset> _diagnosticCaptureExpirations = new();
    private readonly object _diagnosticUpdateLock = new();
    public bool IsReady(DiagnosticLease lease)
    {
        if (_diagnosticCaptureCounts.TryGetValue(lease.Request.SessionId, out var used) && used >= lease.MaximumCaptures)
            return false;
        return Current.Targets.Any(target => target.RequireExplicitSession &&
            target.DiagnosticSessionId == lease.Request.SessionId && target.PolicyRevision == lease.Request.PolicyRevision &&
            target.ExpiresAtUtc > DateTimeOffset.UtcNow);
    }
    public void Install(DiagnosticLease lease)
    {
        lock (_diagnosticUpdateLock)
        {
            var current = Current;
            if (current.Targets.Any(target => target.RequireExplicitSession &&
                target.DiagnosticSessionId == lease.Request.SessionId && target.PolicyRevision == lease.Request.PolicyRevision &&
                target.TenantId == lease.TenantId && target.UserId == lease.UserId &&
                target.MaximumCaptures == lease.MaximumCaptures && target.ExpiresAtUtc == lease.ExpiresAtUtc)) return;
            _diagnosticCaptureExpirations[lease.Request.SessionId] = lease.ExpiresAtUtc;
            var targets = current.Targets.Where(target => target.DiagnosticSessionId != lease.Request.SessionId).ToList();
            targets.Add(new DiagnosticTarget(null, null, null, null, "Information", "D2", lease.ExpiresAtUtc)
            {
                DiagnosticSessionId = lease.Request.SessionId, PolicyRevision = lease.Request.PolicyRevision,
                RequireExplicitSession = true, TenantId = lease.TenantId, UserId = lease.UserId,
                StartsAtUtc = lease.Request.StartedAtUtc, MaximumCaptures = lease.MaximumCaptures,
                AuthorizedFields = ["Status", "Phase", "Type", "Size", "Presence", "Validation"],
                RequestedBy = $"Central:{lease.UserId}", ApprovedBy = "Central.SafeMetadataPolicy",
                Justification = "Coleta voluntaria de metadados seguros vinculada a chamado."
            });
            ApplyLocal(new OperationalLoggingPolicyUpdate(current.DefaultLevel, current.DefaultDepth, targets));
        }
    }


    public void Replace(OperationalLoggingPolicy policy)
    {
        if (!string.Equals(
                policy.Application,
                Current.Application,
                StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(
                policy.Environment,
                Current.Environment,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Policy for '{policy.Application}/{policy.Environment}' cannot replace policy for '{Current.Application}/{Current.Environment}'.");
        }

        var compiled = Compile(policy);
        Interlocked.Exchange(ref _current, compiled);
        RemoveInactiveCaptureCounters(compiled);
    }

    private static OperationalLoggingPolicy Compile(OperationalLoggingPolicy policy)
    {
        return policy with
        {
            BaselineTargets = policy.Targets.Where(target => !target.RequireExplicitSession).ToArray(),
            SessionTargets = policy.Targets.Where(target => target.RequireExplicitSession && target.DiagnosticSessionId is not null)
                .GroupBy(target => target.DiagnosticSessionId!, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.ToArray(), StringComparer.OrdinalIgnoreCase),
            NextExpirationUtc = policy.Targets.Select(target => target.ExpiresAtUtc).Where(expiry => expiry.HasValue)
                .DefaultIfEmpty(null).Min()
        };
    }

    public OperationalLoggingPolicy ApplyLocal(OperationalLoggingPolicyUpdate update)
    {
        var current = Current;
        var now = DateTimeOffset.UtcNow;
        var defaultLevel = string.IsNullOrWhiteSpace(update.DefaultLevel)
            ? current.DefaultLevel
            : update.DefaultLevel.Trim();
        var defaultDepth = string.IsNullOrWhiteSpace(update.DefaultDepth)
            ? current.DefaultDepth
            : update.DefaultDepth.Trim();
        var targets = NormalizeAndValidateTargets(
            defaultLevel,
            defaultDepth,
            update.Targets ?? [],
            now);
        var policy = current with
        {
            Revision = Guid.NewGuid().ToString("N"),
            DefaultLevel = defaultLevel,
            DefaultDepth = defaultDepth,
            Targets = targets,
            UpdatedAtUtc = now,
            Source = "LocalRuntime",
            DiagnosticAudit = BuildDiagnosticAudit(current, targets, now)
        };

        Replace(policy);
        return policy;
    }

public OperationalLoggingDecision Evaluate(OperationalLoggingContext context)
{
    return Evaluate(
        context.Component,
        context.Operation,
        context.Entity,
        context.RecordId,
        context.Field,
        context.OperationId,
        context.TenantId,
        context.UserId);
}

private OperationalLoggingDecision Evaluate(
    string? component,
    string? operation,
    string? entity,
    string? recordId,
    string? field = null,
    string? operationId = null,
    int? tenantId = null,
    int? userId = null)
{
    return Evaluate(
        Current,
        component,
        operation,
        entity,
        recordId,
        field,
        operationId,
        tenantId,
        userId,
        true,
        true);
}

private OperationalLoggingDecision Evaluate(
    OperationalLoggingPolicy policy,
    string? component,
    string? operation,
    string? entity,
    string? recordId,
    string? field,
    string? operationId,
    int? tenantId,
    int? userId,
    bool useDefault,
    bool consumeDiagnosticCapture)
{
    var activeDiagnostic = DiagnosticExecution.Current;
    tenantId ??= activeDiagnostic?.TenantId;
    userId ??= activeDiagnostic?.UserId;
    DiagnosticTarget? target = null;
    DiagnosticTarget[]? scopedTargets = null;
    if (activeDiagnostic is not null)
        policy.SessionTargets.TryGetValue(activeDiagnostic.Request.SessionId, out scopedTargets);
    if (policy.BaselineTargets.Count > 0 || scopedTargets is not null)
    {
        var now = DateTimeOffset.UtcNow;
        var highestSpecificity = -1;
        for (var group = 0; group < (scopedTargets is null ? 1 : 2); group++)
        {
          IReadOnlyList<DiagnosticTarget> candidates = group == 0 ? policy.BaselineTargets : scopedTargets!;
          foreach (var candidate in candidates)
          {
            if (candidate.RequireExplicitSession &&
                (activeDiagnostic is not { } diagnostic ||
                 diagnostic.Request.SessionId != candidate.DiagnosticSessionId ||
                 diagnostic.Request.PolicyRevision != candidate.PolicyRevision ||
                 diagnostic.LeaseUntilUtc <= now || diagnostic.ExpiresAtUtc <= now))
                continue;
            if ((candidate.ExpiresAtUtc is not null && candidate.ExpiresAtUtc <= now) ||
                (candidate.StartsAtUtc is not null && candidate.StartsAtUtc > now) ||
                !Matches(candidate.Component, component) ||
                !Matches(candidate.Operation, operation) ||
                !Matches(candidate.OperationId, operationId) ||
                !Matches(candidate.Entity, entity) ||
                !Matches(candidate.RecordId, recordId) ||
                !Matches(candidate.Field, field) ||
                !Matches(candidate.TenantId, tenantId) ||
                !Matches(candidate.UserId, userId))
            {
                continue;
            }

            var specificity = Specificity(candidate);
            if (specificity <= highestSpecificity)
                continue;

            highestSpecificity = specificity;
            target = candidate;
        }
        }
    }

        if (target is not null &&
            consumeDiagnosticCapture &&
            !TryConsumeDiagnosticCapture(target))
        {
            target = null;
        }

        if (!useDefault && target is null)
        {
            return new OperationalLoggingDecision(
                false,
                "None",
                "D0",
                null);
        }

        var level = target?.Level ?? policy.DefaultLevel;
        var depth = target?.Depth ?? policy.DefaultDepth;
        return new OperationalLoggingDecision(
            !level.Equals("None", StringComparison.OrdinalIgnoreCase),
            level,
            depth,
            target);
    }

    OperationalTelemetryDecision IOperationalTelemetryPolicy.Evaluate(
        string component,
        string? operation,
        string? entity,
        string? recordId)
    {
    var decision = Evaluate(
        component,
        operation,
        entity,
        recordId);
        return new OperationalTelemetryDecision(
            decision.Enabled,
            decision.Level,
            decision.Depth,
            decision.MatchedTarget?.DiagnosticSessionId,
            decision.MatchedTarget?.AuthorizedFields,
            DiagnosticExecution.Current?.TenantId,
            DiagnosticExecution.Current?.UserId);
    }

    OperationalTelemetryDecision IOperationalTelemetryPolicy.Evaluate(
        string component,
        string? operation,
        string? entity,
        string? recordId,
        string? field)
    {
    var decision = Evaluate(
        component,
        operation,
        entity,
        recordId,
        field);
        return new OperationalTelemetryDecision(
            decision.Enabled,
            decision.Level,
            decision.Depth,
            decision.MatchedTarget?.DiagnosticSessionId,
            decision.MatchedTarget?.AuthorizedFields,
            DiagnosticExecution.Current?.TenantId,
            DiagnosticExecution.Current?.UserId);
    }

    OperationalTelemetryDecision IOperationalTelemetryPolicy.Evaluate(
        string component,
        string? operation,
        string? entity,
        string? recordId,
        string? field,
        string? operationId)
    {
        var decision = Evaluate(
            component,
            operation,
            entity,
            recordId,
            field,
            operationId);
        return new OperationalTelemetryDecision(
            decision.Enabled,
            decision.Level,
            decision.Depth,
            decision.MatchedTarget?.DiagnosticSessionId,
            decision.MatchedTarget?.AuthorizedFields,
            DiagnosticExecution.Current?.TenantId,
            DiagnosticExecution.Current?.UserId);
    }

    OperationalTelemetryDecision IOperationalTelemetryPolicy.Evaluate(
        string component,
        string? operation,
        string? entity,
        string? recordId,
        string? field,
        string? operationId,
        int? tenantId,
        int? userId)
    {
        var decision = Evaluate(
            component,
            operation,
            entity,
            recordId,
            field,
            operationId,
            tenantId,
            userId);
        return new OperationalTelemetryDecision(
            decision.Enabled,
            decision.Level,
            decision.Depth,
            decision.MatchedTarget?.DiagnosticSessionId,
            decision.MatchedTarget?.AuthorizedFields,
            tenantId,
            userId);
    }

                public ulong GetMask(
                    string entity,
                    string? operation = null,
                    string? recordId = null)
                {
                    var policy = Current;
                    if (policy.Targets.Count == 0)
                        return 0UL;
                    if (!HasDomainTrackingTargets(policy))
                        return 0UL;

                    return entity switch
                    {
                        "DocumentoFiscal" => GetDocumentoFiscalMask(policy, operation, recordId),
                        "DocumentoFiscalOriginario" => GetDocumentoFiscalOriginarioMask(policy, operation, recordId),
                        "NFeProdutoSnapshot" => GetNFeProdutoSnapshotMask(policy, operation, recordId),
                        "CTeEntradaOficial" => GetCTeEntradaOficialMask(policy, operation, recordId),
                        "CTeRomaneioConsolidado" => GetCTeRomaneioConsolidadoMask(policy, operation, recordId),
                        "CTeSolicitacaoFiscal" => GetCTeSolicitacaoFiscalMask(policy, operation, recordId),
                        "CTeDocumentoOriginario" => GetCTeDocumentoOriginarioMask(policy, operation, recordId),
                        "CTeComplementoIcmsFiscal" => GetCTeComplementoIcmsFiscalMask(policy, operation, recordId),
                        "CTeParticipanteSnapshot" => GetCTeParticipanteSnapshotMask(policy, operation, recordId),
                        "CTeTentativaEmissao" => GetCTeTentativaEmissaoMask(policy, operation, recordId),
                        "CTeSaidaMDFe" => GetCTeSaidaMDFeMask(policy, operation, recordId),
                        "MDFe" => GetMDFeMask(policy, operation, recordId),
                        "MDFeSolicitacaoFiscal" => GetMDFeSolicitacaoFiscalMask(policy, operation, recordId),
                        "MDFeDocumentoOriginario" => GetMDFeDocumentoOriginarioMask(policy, operation, recordId),
                        "MDFePercurso" => GetMDFePercursoMask(policy, operation, recordId),
                        "MDFeVeiculo" => GetMDFeVeiculoMask(policy, operation, recordId),
                        "MDFeCondutor" => GetMDFeCondutorMask(policy, operation, recordId),
                        "MDFeTentativaEmissao" => GetMDFeTentativaEmissaoMask(policy, operation, recordId),
                        "MDFeEncerramento" => GetMDFeEncerramentoMask(policy, operation, recordId),
                        "SefazEndpoint" => GetSefazEndpointMask(policy, operation, recordId),
                        "CertificadoDigital" => GetCertificadoDigitalMask(policy, operation, recordId),
                        "EntradaFiscalContingencia" => GetEntradaFiscalContingenciaMask(policy, operation, recordId),
                        "EmissaoFiscalTransporte" => GetEmissaoFiscalTransporteMask(policy, operation, recordId),
                        "ContingenciaFiscal" => GetContingenciaFiscalMask(policy, operation, recordId),
                        "EmissaoFiscalTransporteDocumento" => GetEmissaoFiscalTransporteDocumentoMask(policy, operation, recordId),
                        "yFileUpload" => GetyFileUploadMask(policy, operation, recordId),
                        "ySaga" => GetySagaMask(policy, operation, recordId),
                        "ySagaStep" => GetySagaStepMask(policy, operation, recordId),
                        "yOutbox" => GetyOutboxMask(policy, operation, recordId),
                        "yInbox" => GetyInboxMask(policy, operation, recordId),
                        "yToken" => GetyTokenMask(policy, operation, recordId),
                        "yTenantApplication" => GetyTenantApplicationMask(policy, operation, recordId),
                        "yTenant" => GetyTenantMask(policy, operation, recordId),
                        "yUser" => GetyUserMask(policy, operation, recordId),
                        "yConfigArcteture" => GetyConfigArctetureMask(policy, operation, recordId),
                        "yConfigNotification" => GetyConfigNotificationMask(policy, operation, recordId),
                        "yPerfil" => GetyPerfilMask(policy, operation, recordId),
                        "yModule" => GetyModuleMask(policy, operation, recordId),
                        "yTenantModule" => GetyTenantModuleMask(policy, operation, recordId),
                        "yUserModule" => GetyUserModuleMask(policy, operation, recordId),
                        "yGrant" => GetyGrantMask(policy, operation, recordId),
                        "yPerfilGrant" => GetyPerfilGrantMask(policy, operation, recordId),
                        "yUserGrant" => GetyUserGrantMask(policy, operation, recordId),
                        _ => 0UL
                    };
                }

                private ulong GetDocumentoFiscalMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "Id"))
                        mask |= DocumentoFiscalTrackingFields.Id;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "CorrelationId"))
                        mask |= DocumentoFiscalTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "ProdutoFiscal"))
                        mask |= DocumentoFiscalTrackingFields.ProdutoFiscal;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "ChaveAcesso"))
                        mask |= DocumentoFiscalTrackingFields.ChaveAcesso;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "Serie"))
                        mask |= DocumentoFiscalTrackingFields.Serie;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "Numero"))
                        mask |= DocumentoFiscalTrackingFields.Numero;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "Ambiente"))
                        mask |= DocumentoFiscalTrackingFields.Ambiente;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "UFEmitente"))
                        mask |= DocumentoFiscalTrackingFields.UFEmitente;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "EmitenteDocumento"))
                        mask |= DocumentoFiscalTrackingFields.EmitenteDocumento;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "DestinatarioDocumento"))
                        mask |= DocumentoFiscalTrackingFields.DestinatarioDocumento;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "XmlStorageKey"))
                        mask |= DocumentoFiscalTrackingFields.XmlStorageKey;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "XmlHash"))
                        mask |= DocumentoFiscalTrackingFields.XmlHash;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "ProtocoloAutorizacao"))
                        mask |= DocumentoFiscalTrackingFields.ProtocoloAutorizacao;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "CodigoRetorno"))
                        mask |= DocumentoFiscalTrackingFields.CodigoRetorno;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "MensagemRetorno"))
                        mask |= DocumentoFiscalTrackingFields.MensagemRetorno;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "Status"))
                        mask |= DocumentoFiscalTrackingFields.Status;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "TenantID"))
                        mask |= DocumentoFiscalTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "Deleted"))
                        mask |= DocumentoFiscalTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "Changed"))
                        mask |= DocumentoFiscalTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "UserId"))
                        mask |= DocumentoFiscalTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "DocumentoFiscal", operation, recordId, "OperationalEntityId"))
                        mask |= DocumentoFiscalTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetDocumentoFiscalOriginarioMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "Id"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.Id;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "DocumentoFiscalId"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.DocumentoFiscalId;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "CorrelationId"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "SourceApplication"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.SourceApplication;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "SourceModule"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.SourceModule;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "SourceMessageId"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.SourceMessageId;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "TipoDocumento"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.TipoDocumento;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "ChaveAcesso"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.ChaveAcesso;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "Numero"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.Numero;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "Serie"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.Serie;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "EmitenteDocumento"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.EmitenteDocumento;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "DestinatarioDocumento"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.DestinatarioDocumento;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "ValorDocumento"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.ValorDocumento;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "PesoBruto"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.PesoBruto;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "Volume"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.Volume;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "SnapshotJson"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.SnapshotJson;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "Status"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.Status;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "TenantID"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "Deleted"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "Changed"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "UserId"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "DocumentoFiscalOriginario", operation, recordId, "OperationalEntityId"))
                        mask |= DocumentoFiscalOriginarioTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetNFeProdutoSnapshotMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "Id"))
                        mask |= NFeProdutoSnapshotTrackingFields.Id;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "DocumentoFiscalOriginarioId"))
                        mask |= NFeProdutoSnapshotTrackingFields.DocumentoFiscalOriginarioId;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "CorrelationId"))
                        mask |= NFeProdutoSnapshotTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "CargaId"))
                        mask |= NFeProdutoSnapshotTrackingFields.CargaId;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "PedidoId"))
                        mask |= NFeProdutoSnapshotTrackingFields.PedidoId;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "ChaveAcesso"))
                        mask |= NFeProdutoSnapshotTrackingFields.ChaveAcesso;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "EmitenteDocumento"))
                        mask |= NFeProdutoSnapshotTrackingFields.EmitenteDocumento;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "DestinatarioDocumento"))
                        mask |= NFeProdutoSnapshotTrackingFields.DestinatarioDocumento;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "UFOrigem"))
                        mask |= NFeProdutoSnapshotTrackingFields.UFOrigem;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "UFDestino"))
                        mask |= NFeProdutoSnapshotTrackingFields.UFDestino;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "MunicipioOrigemCodigoIbge"))
                        mask |= NFeProdutoSnapshotTrackingFields.MunicipioOrigemCodigoIbge;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "MunicipioDestinoCodigoIbge"))
                        mask |= NFeProdutoSnapshotTrackingFields.MunicipioDestinoCodigoIbge;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "ValorDocumento"))
                        mask |= NFeProdutoSnapshotTrackingFields.ValorDocumento;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "PesoBruto"))
                        mask |= NFeProdutoSnapshotTrackingFields.PesoBruto;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "Volume"))
                        mask |= NFeProdutoSnapshotTrackingFields.Volume;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "XmlStorageKey"))
                        mask |= NFeProdutoSnapshotTrackingFields.XmlStorageKey;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "SnapshotJson"))
                        mask |= NFeProdutoSnapshotTrackingFields.SnapshotJson;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "Status"))
                        mask |= NFeProdutoSnapshotTrackingFields.Status;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "TenantID"))
                        mask |= NFeProdutoSnapshotTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "Deleted"))
                        mask |= NFeProdutoSnapshotTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "Changed"))
                        mask |= NFeProdutoSnapshotTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "UserId"))
                        mask |= NFeProdutoSnapshotTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "NFeProdutoSnapshot", operation, recordId, "OperationalEntityId"))
                        mask |= NFeProdutoSnapshotTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetCTeEntradaOficialMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "Id"))
                        mask |= CTeEntradaOficialTrackingFields.Id;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "CorrelationId"))
                        mask |= CTeEntradaOficialTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "SourceApplication"))
                        mask |= CTeEntradaOficialTrackingFields.SourceApplication;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "SourceModule"))
                        mask |= CTeEntradaOficialTrackingFields.SourceModule;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "SourceMessageId"))
                        mask |= CTeEntradaOficialTrackingFields.SourceMessageId;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "MessageType"))
                        mask |= CTeEntradaOficialTrackingFields.MessageType;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "MessageVersion"))
                        mask |= CTeEntradaOficialTrackingFields.MessageVersion;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "ReceivedAtUtc"))
                        mask |= CTeEntradaOficialTrackingFields.ReceivedAtUtc;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "PayloadHash"))
                        mask |= CTeEntradaOficialTrackingFields.PayloadHash;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "PayloadStorageKey"))
                        mask |= CTeEntradaOficialTrackingFields.PayloadStorageKey;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "Status"))
                        mask |= CTeEntradaOficialTrackingFields.Status;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "TenantID"))
                        mask |= CTeEntradaOficialTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "Deleted"))
                        mask |= CTeEntradaOficialTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "Changed"))
                        mask |= CTeEntradaOficialTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "UserId"))
                        mask |= CTeEntradaOficialTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "CTeEntradaOficial", operation, recordId, "OperationalEntityId"))
                        mask |= CTeEntradaOficialTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetCTeRomaneioConsolidadoMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "Id"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.Id;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "EntradaOficialId"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.EntradaOficialId;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "CorrelationId"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "RomaneioId"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.RomaneioId;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "CargaId"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.CargaId;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "ConsolidadoEmUtc"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.ConsolidadoEmUtc;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "UFInicio"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.UFInicio;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "UFFim"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.UFFim;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "MunicipioInicioCodigoIbge"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.MunicipioInicioCodigoIbge;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "MunicipioFimCodigoIbge"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.MunicipioFimCodigoIbge;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "EmitenteDocumento"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.EmitenteDocumento;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "TomadorDocumento"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.TomadorDocumento;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "RotaSnapshotJson"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.RotaSnapshotJson;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "CargaSnapshotJson"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.CargaSnapshotJson;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "PreferenciasFiscaisJson"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.PreferenciasFiscaisJson;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "Status"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.Status;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "TenantID"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "Deleted"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "Changed"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "UserId"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "CTeRomaneioConsolidado", operation, recordId, "OperationalEntityId"))
                        mask |= CTeRomaneioConsolidadoTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetCTeSolicitacaoFiscalMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "Id"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.Id;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "EntradaOficialId"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.EntradaOficialId;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "RomaneioConsolidadoId"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.RomaneioConsolidadoId;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "CorrelationId"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "Ambiente"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.Ambiente;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "UFEmitente"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.UFEmitente;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "EmitenteDocumento"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.EmitenteDocumento;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "ProdutoFiscal"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.ProdutoFiscal;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "TipoCTe"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.TipoCTe;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "TipoServico"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.TipoServico;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "Modal"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.Modal;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "Globalizado"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.Globalizado;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "UFInicio"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.UFInicio;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "UFFim"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.UFFim;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "MunicipioInicioCodigoIbge"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.MunicipioInicioCodigoIbge;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "MunicipioFimCodigoIbge"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.MunicipioFimCodigoIbge;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "ValorServico"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.ValorServico;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "ValorCarga"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.ValorCarga;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "PreferenciasManifestoJson"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.PreferenciasManifestoJson;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "Status"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.Status;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "TenantID"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "Deleted"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "Changed"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "UserId"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "CTeSolicitacaoFiscal", operation, recordId, "OperationalEntityId"))
                        mask |= CTeSolicitacaoFiscalTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetCTeDocumentoOriginarioMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "Id"))
                        mask |= CTeDocumentoOriginarioTrackingFields.Id;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "CTeSolicitacaoFiscalId"))
                        mask |= CTeDocumentoOriginarioTrackingFields.CTeSolicitacaoFiscalId;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "DocumentoFiscalOriginarioId"))
                        mask |= CTeDocumentoOriginarioTrackingFields.DocumentoFiscalOriginarioId;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "TipoDocumento"))
                        mask |= CTeDocumentoOriginarioTrackingFields.TipoDocumento;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "ChaveAcesso"))
                        mask |= CTeDocumentoOriginarioTrackingFields.ChaveAcesso;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "Numero"))
                        mask |= CTeDocumentoOriginarioTrackingFields.Numero;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "Serie"))
                        mask |= CTeDocumentoOriginarioTrackingFields.Serie;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "EmitenteDocumento"))
                        mask |= CTeDocumentoOriginarioTrackingFields.EmitenteDocumento;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "DestinatarioDocumento"))
                        mask |= CTeDocumentoOriginarioTrackingFields.DestinatarioDocumento;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "ValorDocumento"))
                        mask |= CTeDocumentoOriginarioTrackingFields.ValorDocumento;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "PesoBruto"))
                        mask |= CTeDocumentoOriginarioTrackingFields.PesoBruto;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "SnapshotJson"))
                        mask |= CTeDocumentoOriginarioTrackingFields.SnapshotJson;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "TenantID"))
                        mask |= CTeDocumentoOriginarioTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "Deleted"))
                        mask |= CTeDocumentoOriginarioTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "Changed"))
                        mask |= CTeDocumentoOriginarioTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "UserId"))
                        mask |= CTeDocumentoOriginarioTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "CTeDocumentoOriginario", operation, recordId, "OperationalEntityId"))
                        mask |= CTeDocumentoOriginarioTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetCTeComplementoIcmsFiscalMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "CTeComplementoIcmsFiscal", operation, recordId, "Id"))
                        mask |= CTeComplementoIcmsFiscalTrackingFields.Id;
                    if (DomainFieldTracked(policy, "CTeComplementoIcmsFiscal", operation, recordId, "CTeSolicitacaoFiscalId"))
                        mask |= CTeComplementoIcmsFiscalTrackingFields.CTeSolicitacaoFiscalId;
                    if (DomainFieldTracked(policy, "CTeComplementoIcmsFiscal", operation, recordId, "ValorPrestacaoComplementar"))
                        mask |= CTeComplementoIcmsFiscalTrackingFields.ValorPrestacaoComplementar;
                    if (DomainFieldTracked(policy, "CTeComplementoIcmsFiscal", operation, recordId, "CST"))
                        mask |= CTeComplementoIcmsFiscalTrackingFields.CST;
                    if (DomainFieldTracked(policy, "CTeComplementoIcmsFiscal", operation, recordId, "ValorBaseCalculo"))
                        mask |= CTeComplementoIcmsFiscalTrackingFields.ValorBaseCalculo;
                    if (DomainFieldTracked(policy, "CTeComplementoIcmsFiscal", operation, recordId, "AliquotaICMS"))
                        mask |= CTeComplementoIcmsFiscalTrackingFields.AliquotaICMS;
                    if (DomainFieldTracked(policy, "CTeComplementoIcmsFiscal", operation, recordId, "ValorICMS"))
                        mask |= CTeComplementoIcmsFiscalTrackingFields.ValorICMS;
                    if (DomainFieldTracked(policy, "CTeComplementoIcmsFiscal", operation, recordId, "TenantID"))
                        mask |= CTeComplementoIcmsFiscalTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "CTeComplementoIcmsFiscal", operation, recordId, "Deleted"))
                        mask |= CTeComplementoIcmsFiscalTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "CTeComplementoIcmsFiscal", operation, recordId, "Changed"))
                        mask |= CTeComplementoIcmsFiscalTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "CTeComplementoIcmsFiscal", operation, recordId, "UserId"))
                        mask |= CTeComplementoIcmsFiscalTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "CTeComplementoIcmsFiscal", operation, recordId, "OperationalEntityId"))
                        mask |= CTeComplementoIcmsFiscalTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetCTeParticipanteSnapshotMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "Id"))
                        mask |= CTeParticipanteSnapshotTrackingFields.Id;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "CTeSolicitacaoFiscalId"))
                        mask |= CTeParticipanteSnapshotTrackingFields.CTeSolicitacaoFiscalId;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "Papel"))
                        mask |= CTeParticipanteSnapshotTrackingFields.Papel;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "Documento"))
                        mask |= CTeParticipanteSnapshotTrackingFields.Documento;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "Nome"))
                        mask |= CTeParticipanteSnapshotTrackingFields.Nome;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "InscricaoEstadual"))
                        mask |= CTeParticipanteSnapshotTrackingFields.InscricaoEstadual;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "UF"))
                        mask |= CTeParticipanteSnapshotTrackingFields.UF;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "MunicipioCodigoIbge"))
                        mask |= CTeParticipanteSnapshotTrackingFields.MunicipioCodigoIbge;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "EnderecoJson"))
                        mask |= CTeParticipanteSnapshotTrackingFields.EnderecoJson;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "TenantID"))
                        mask |= CTeParticipanteSnapshotTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "Deleted"))
                        mask |= CTeParticipanteSnapshotTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "Changed"))
                        mask |= CTeParticipanteSnapshotTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "UserId"))
                        mask |= CTeParticipanteSnapshotTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "CTeParticipanteSnapshot", operation, recordId, "OperationalEntityId"))
                        mask |= CTeParticipanteSnapshotTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetCTeTentativaEmissaoMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "Id"))
                        mask |= CTeTentativaEmissaoTrackingFields.Id;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "CTeSolicitacaoFiscalId"))
                        mask |= CTeTentativaEmissaoTrackingFields.CTeSolicitacaoFiscalId;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "ChaveAcesso"))
                        mask |= CTeTentativaEmissaoTrackingFields.ChaveAcesso;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "Numero"))
                        mask |= CTeTentativaEmissaoTrackingFields.Numero;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "Serie"))
                        mask |= CTeTentativaEmissaoTrackingFields.Serie;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "Tentativa"))
                        mask |= CTeTentativaEmissaoTrackingFields.Tentativa;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "XmlAssinadoStorageKey"))
                        mask |= CTeTentativaEmissaoTrackingFields.XmlAssinadoStorageKey;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "XmlProcStorageKey"))
                        mask |= CTeTentativaEmissaoTrackingFields.XmlProcStorageKey;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "XmlHash"))
                        mask |= CTeTentativaEmissaoTrackingFields.XmlHash;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "CodigoRetorno"))
                        mask |= CTeTentativaEmissaoTrackingFields.CodigoRetorno;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "MensagemRetorno"))
                        mask |= CTeTentativaEmissaoTrackingFields.MensagemRetorno;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "ProtocoloAutorizacao"))
                        mask |= CTeTentativaEmissaoTrackingFields.ProtocoloAutorizacao;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "EnviadoEmUtc"))
                        mask |= CTeTentativaEmissaoTrackingFields.EnviadoEmUtc;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "AutorizadoEmUtc"))
                        mask |= CTeTentativaEmissaoTrackingFields.AutorizadoEmUtc;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "Status"))
                        mask |= CTeTentativaEmissaoTrackingFields.Status;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "TenantID"))
                        mask |= CTeTentativaEmissaoTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "Deleted"))
                        mask |= CTeTentativaEmissaoTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "Changed"))
                        mask |= CTeTentativaEmissaoTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "UserId"))
                        mask |= CTeTentativaEmissaoTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "CTeTentativaEmissao", operation, recordId, "OperationalEntityId"))
                        mask |= CTeTentativaEmissaoTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetCTeSaidaMDFeMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "Id"))
                        mask |= CTeSaidaMDFeTrackingFields.Id;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "CTeTentativaEmissaoId"))
                        mask |= CTeSaidaMDFeTrackingFields.CTeTentativaEmissaoId;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "CorrelationId"))
                        mask |= CTeSaidaMDFeTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "ChaveAcessoCTe"))
                        mask |= CTeSaidaMDFeTrackingFields.ChaveAcessoCTe;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "SnapshotHash"))
                        mask |= CTeSaidaMDFeTrackingFields.SnapshotHash;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "OutboxMessageId"))
                        mask |= CTeSaidaMDFeTrackingFields.OutboxMessageId;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "PublicadoEmUtc"))
                        mask |= CTeSaidaMDFeTrackingFields.PublicadoEmUtc;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "UltimoErro"))
                        mask |= CTeSaidaMDFeTrackingFields.UltimoErro;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "Status"))
                        mask |= CTeSaidaMDFeTrackingFields.Status;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "TenantID"))
                        mask |= CTeSaidaMDFeTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "Deleted"))
                        mask |= CTeSaidaMDFeTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "Changed"))
                        mask |= CTeSaidaMDFeTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "UserId"))
                        mask |= CTeSaidaMDFeTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "CTeSaidaMDFe", operation, recordId, "OperationalEntityId"))
                        mask |= CTeSaidaMDFeTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetMDFeMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "Id"))
                        mask |= MDFeTrackingFields.Id;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "ChaveAcesso"))
                        mask |= MDFeTrackingFields.ChaveAcesso;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "Serie"))
                        mask |= MDFeTrackingFields.Serie;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "Numero"))
                        mask |= MDFeTrackingFields.Numero;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "UfCarregamento"))
                        mask |= MDFeTrackingFields.UfCarregamento;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "UfDescarregamento"))
                        mask |= MDFeTrackingFields.UfDescarregamento;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "PlacaVeiculo"))
                        mask |= MDFeTrackingFields.PlacaVeiculo;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "EmitidoEm"))
                        mask |= MDFeTrackingFields.EmitidoEm;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "AutorizadoEm"))
                        mask |= MDFeTrackingFields.AutorizadoEm;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "IniciadoEm"))
                        mask |= MDFeTrackingFields.IniciadoEm;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "EncerradoEm"))
                        mask |= MDFeTrackingFields.EncerradoEm;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "CanceladoEm"))
                        mask |= MDFeTrackingFields.CanceladoEm;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "Situacao"))
                        mask |= MDFeTrackingFields.Situacao;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "TenantID"))
                        mask |= MDFeTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "Deleted"))
                        mask |= MDFeTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "Changed"))
                        mask |= MDFeTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "UserId"))
                        mask |= MDFeTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "MDFe", operation, recordId, "OperationalEntityId"))
                        mask |= MDFeTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetMDFeSolicitacaoFiscalMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "Id"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.Id;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "CorrelationId"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "CargaId"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.CargaId;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "Ambiente"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.Ambiente;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "UFCarregamento"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.UFCarregamento;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "UFDescarregamento"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.UFDescarregamento;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "PlacaVeiculo"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.PlacaVeiculo;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "CondutorDocumento"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.CondutorDocumento;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "DocumentosOriginariosJson"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.DocumentosOriginariosJson;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "TransporteSnapshotJson"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.TransporteSnapshotJson;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "Status"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.Status;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "TenantID"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "Deleted"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "Changed"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "UserId"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "MDFeSolicitacaoFiscal", operation, recordId, "OperationalEntityId"))
                        mask |= MDFeSolicitacaoFiscalTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetMDFeDocumentoOriginarioMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "MDFeDocumentoOriginario", operation, recordId, "Id"))
                        mask |= MDFeDocumentoOriginarioTrackingFields.Id;
                    if (DomainFieldTracked(policy, "MDFeDocumentoOriginario", operation, recordId, "MDFeSolicitacaoFiscalId"))
                        mask |= MDFeDocumentoOriginarioTrackingFields.MDFeSolicitacaoFiscalId;
                    if (DomainFieldTracked(policy, "MDFeDocumentoOriginario", operation, recordId, "DocumentoFiscalOriginarioId"))
                        mask |= MDFeDocumentoOriginarioTrackingFields.DocumentoFiscalOriginarioId;
                    if (DomainFieldTracked(policy, "MDFeDocumentoOriginario", operation, recordId, "TipoDocumento"))
                        mask |= MDFeDocumentoOriginarioTrackingFields.TipoDocumento;
                    if (DomainFieldTracked(policy, "MDFeDocumentoOriginario", operation, recordId, "ChaveAcesso"))
                        mask |= MDFeDocumentoOriginarioTrackingFields.ChaveAcesso;
                    if (DomainFieldTracked(policy, "MDFeDocumentoOriginario", operation, recordId, "SnapshotJson"))
                        mask |= MDFeDocumentoOriginarioTrackingFields.SnapshotJson;
                    if (DomainFieldTracked(policy, "MDFeDocumentoOriginario", operation, recordId, "TenantID"))
                        mask |= MDFeDocumentoOriginarioTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "MDFeDocumentoOriginario", operation, recordId, "Deleted"))
                        mask |= MDFeDocumentoOriginarioTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "MDFeDocumentoOriginario", operation, recordId, "Changed"))
                        mask |= MDFeDocumentoOriginarioTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "MDFeDocumentoOriginario", operation, recordId, "UserId"))
                        mask |= MDFeDocumentoOriginarioTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "MDFeDocumentoOriginario", operation, recordId, "OperationalEntityId"))
                        mask |= MDFeDocumentoOriginarioTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetMDFePercursoMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "MDFePercurso", operation, recordId, "Id"))
                        mask |= MDFePercursoTrackingFields.Id;
                    if (DomainFieldTracked(policy, "MDFePercurso", operation, recordId, "MDFeSolicitacaoFiscalId"))
                        mask |= MDFePercursoTrackingFields.MDFeSolicitacaoFiscalId;
                    if (DomainFieldTracked(policy, "MDFePercurso", operation, recordId, "UF"))
                        mask |= MDFePercursoTrackingFields.UF;
                    if (DomainFieldTracked(policy, "MDFePercurso", operation, recordId, "Ordem"))
                        mask |= MDFePercursoTrackingFields.Ordem;
                    if (DomainFieldTracked(policy, "MDFePercurso", operation, recordId, "TenantID"))
                        mask |= MDFePercursoTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "MDFePercurso", operation, recordId, "Deleted"))
                        mask |= MDFePercursoTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "MDFePercurso", operation, recordId, "Changed"))
                        mask |= MDFePercursoTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "MDFePercurso", operation, recordId, "UserId"))
                        mask |= MDFePercursoTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "MDFePercurso", operation, recordId, "OperationalEntityId"))
                        mask |= MDFePercursoTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetMDFeVeiculoMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "MDFeVeiculo", operation, recordId, "Id"))
                        mask |= MDFeVeiculoTrackingFields.Id;
                    if (DomainFieldTracked(policy, "MDFeVeiculo", operation, recordId, "MDFeSolicitacaoFiscalId"))
                        mask |= MDFeVeiculoTrackingFields.MDFeSolicitacaoFiscalId;
                    if (DomainFieldTracked(policy, "MDFeVeiculo", operation, recordId, "Placa"))
                        mask |= MDFeVeiculoTrackingFields.Placa;
                    if (DomainFieldTracked(policy, "MDFeVeiculo", operation, recordId, "Renavam"))
                        mask |= MDFeVeiculoTrackingFields.Renavam;
                    if (DomainFieldTracked(policy, "MDFeVeiculo", operation, recordId, "Tara"))
                        mask |= MDFeVeiculoTrackingFields.Tara;
                    if (DomainFieldTracked(policy, "MDFeVeiculo", operation, recordId, "CapacidadeKg"))
                        mask |= MDFeVeiculoTrackingFields.CapacidadeKg;
                    if (DomainFieldTracked(policy, "MDFeVeiculo", operation, recordId, "CapacidadeM3"))
                        mask |= MDFeVeiculoTrackingFields.CapacidadeM3;
                    if (DomainFieldTracked(policy, "MDFeVeiculo", operation, recordId, "TenantID"))
                        mask |= MDFeVeiculoTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "MDFeVeiculo", operation, recordId, "Deleted"))
                        mask |= MDFeVeiculoTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "MDFeVeiculo", operation, recordId, "Changed"))
                        mask |= MDFeVeiculoTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "MDFeVeiculo", operation, recordId, "UserId"))
                        mask |= MDFeVeiculoTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "MDFeVeiculo", operation, recordId, "OperationalEntityId"))
                        mask |= MDFeVeiculoTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetMDFeCondutorMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "MDFeCondutor", operation, recordId, "Id"))
                        mask |= MDFeCondutorTrackingFields.Id;
                    if (DomainFieldTracked(policy, "MDFeCondutor", operation, recordId, "MDFeSolicitacaoFiscalId"))
                        mask |= MDFeCondutorTrackingFields.MDFeSolicitacaoFiscalId;
                    if (DomainFieldTracked(policy, "MDFeCondutor", operation, recordId, "Nome"))
                        mask |= MDFeCondutorTrackingFields.Nome;
                    if (DomainFieldTracked(policy, "MDFeCondutor", operation, recordId, "Documento"))
                        mask |= MDFeCondutorTrackingFields.Documento;
                    if (DomainFieldTracked(policy, "MDFeCondutor", operation, recordId, "TenantID"))
                        mask |= MDFeCondutorTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "MDFeCondutor", operation, recordId, "Deleted"))
                        mask |= MDFeCondutorTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "MDFeCondutor", operation, recordId, "Changed"))
                        mask |= MDFeCondutorTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "MDFeCondutor", operation, recordId, "UserId"))
                        mask |= MDFeCondutorTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "MDFeCondutor", operation, recordId, "OperationalEntityId"))
                        mask |= MDFeCondutorTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetMDFeTentativaEmissaoMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "Id"))
                        mask |= MDFeTentativaEmissaoTrackingFields.Id;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "MDFeSolicitacaoFiscalId"))
                        mask |= MDFeTentativaEmissaoTrackingFields.MDFeSolicitacaoFiscalId;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "ChaveAcesso"))
                        mask |= MDFeTentativaEmissaoTrackingFields.ChaveAcesso;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "Numero"))
                        mask |= MDFeTentativaEmissaoTrackingFields.Numero;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "Serie"))
                        mask |= MDFeTentativaEmissaoTrackingFields.Serie;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "Tentativa"))
                        mask |= MDFeTentativaEmissaoTrackingFields.Tentativa;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "XmlAssinadoStorageKey"))
                        mask |= MDFeTentativaEmissaoTrackingFields.XmlAssinadoStorageKey;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "XmlProcStorageKey"))
                        mask |= MDFeTentativaEmissaoTrackingFields.XmlProcStorageKey;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "XmlHash"))
                        mask |= MDFeTentativaEmissaoTrackingFields.XmlHash;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "CodigoRetorno"))
                        mask |= MDFeTentativaEmissaoTrackingFields.CodigoRetorno;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "MensagemRetorno"))
                        mask |= MDFeTentativaEmissaoTrackingFields.MensagemRetorno;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "ProtocoloAutorizacao"))
                        mask |= MDFeTentativaEmissaoTrackingFields.ProtocoloAutorizacao;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "EnviadoEmUtc"))
                        mask |= MDFeTentativaEmissaoTrackingFields.EnviadoEmUtc;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "AutorizadoEmUtc"))
                        mask |= MDFeTentativaEmissaoTrackingFields.AutorizadoEmUtc;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "Status"))
                        mask |= MDFeTentativaEmissaoTrackingFields.Status;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "TenantID"))
                        mask |= MDFeTentativaEmissaoTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "Deleted"))
                        mask |= MDFeTentativaEmissaoTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "Changed"))
                        mask |= MDFeTentativaEmissaoTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "UserId"))
                        mask |= MDFeTentativaEmissaoTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "MDFeTentativaEmissao", operation, recordId, "OperationalEntityId"))
                        mask |= MDFeTentativaEmissaoTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetMDFeEncerramentoMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "Id"))
                        mask |= MDFeEncerramentoTrackingFields.Id;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "MDFeId"))
                        mask |= MDFeEncerramentoTrackingFields.MDFeId;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "ChaveAcesso"))
                        mask |= MDFeEncerramentoTrackingFields.ChaveAcesso;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "UfCarregamento"))
                        mask |= MDFeEncerramentoTrackingFields.UfCarregamento;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "UfDescarregamento"))
                        mask |= MDFeEncerramentoTrackingFields.UfDescarregamento;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "PlacaVeiculo"))
                        mask |= MDFeEncerramentoTrackingFields.PlacaVeiculo;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "SolicitadoEm"))
                        mask |= MDFeEncerramentoTrackingFields.SolicitadoEm;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "AutorizadoEm"))
                        mask |= MDFeEncerramentoTrackingFields.AutorizadoEm;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "Protocolo"))
                        mask |= MDFeEncerramentoTrackingFields.Protocolo;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "CodigoRetorno"))
                        mask |= MDFeEncerramentoTrackingFields.CodigoRetorno;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "MensagemRetorno"))
                        mask |= MDFeEncerramentoTrackingFields.MensagemRetorno;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "TenantID"))
                        mask |= MDFeEncerramentoTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "Deleted"))
                        mask |= MDFeEncerramentoTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "Changed"))
                        mask |= MDFeEncerramentoTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "UserId"))
                        mask |= MDFeEncerramentoTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "MDFeEncerramento", operation, recordId, "OperationalEntityId"))
                        mask |= MDFeEncerramentoTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetSefazEndpointMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "Id"))
                        mask |= SefazEndpointTrackingFields.Id;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "ProdutoFiscal"))
                        mask |= SefazEndpointTrackingFields.ProdutoFiscal;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "UF"))
                        mask |= SefazEndpointTrackingFields.UF;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "Ambiente"))
                        mask |= SefazEndpointTrackingFields.Ambiente;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "Servico"))
                        mask |= SefazEndpointTrackingFields.Servico;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "Versao"))
                        mask |= SefazEndpointTrackingFields.Versao;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "Url"))
                        mask |= SefazEndpointTrackingFields.Url;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "Ativo"))
                        mask |= SefazEndpointTrackingFields.Ativo;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "TenantID"))
                        mask |= SefazEndpointTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "Deleted"))
                        mask |= SefazEndpointTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "Changed"))
                        mask |= SefazEndpointTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "UserId"))
                        mask |= SefazEndpointTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "SefazEndpoint", operation, recordId, "OperationalEntityId"))
                        mask |= SefazEndpointTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetCertificadoDigitalMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "Id"))
                        mask |= CertificadoDigitalTrackingFields.Id;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "Apelido"))
                        mask |= CertificadoDigitalTrackingFields.Apelido;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "DocumentoTitular"))
                        mask |= CertificadoDigitalTrackingFields.DocumentoTitular;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "StorageKey"))
                        mask |= CertificadoDigitalTrackingFields.StorageKey;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "Thumbprint"))
                        mask |= CertificadoDigitalTrackingFields.Thumbprint;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "ValidoDe"))
                        mask |= CertificadoDigitalTrackingFields.ValidoDe;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "ValidoAte"))
                        mask |= CertificadoDigitalTrackingFields.ValidoAte;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "Ativo"))
                        mask |= CertificadoDigitalTrackingFields.Ativo;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "TenantID"))
                        mask |= CertificadoDigitalTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "Deleted"))
                        mask |= CertificadoDigitalTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "Changed"))
                        mask |= CertificadoDigitalTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "UserId"))
                        mask |= CertificadoDigitalTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "OperationalEntityId"))
                        mask |= CertificadoDigitalTrackingFields.OperationalEntityId;
                    if (DomainFieldTracked(policy, "CertificadoDigital", operation, recordId, "SenhaStorageKey"))
                        mask |= CertificadoDigitalTrackingFields.SenhaStorageKey;
                    return mask;
                }

                private ulong GetEntradaFiscalContingenciaMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "Id"))
                        mask |= EntradaFiscalContingenciaTrackingFields.Id;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "CorrelationId"))
                        mask |= EntradaFiscalContingenciaTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "CargaId"))
                        mask |= EntradaFiscalContingenciaTrackingFields.CargaId;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "TipoSolicitante"))
                        mask |= EntradaFiscalContingenciaTrackingFields.TipoSolicitante;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "Ambiente"))
                        mask |= EntradaFiscalContingenciaTrackingFields.Ambiente;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "SourceApplication"))
                        mask |= EntradaFiscalContingenciaTrackingFields.SourceApplication;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "SourceModule"))
                        mask |= EntradaFiscalContingenciaTrackingFields.SourceModule;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "SourceMessageId"))
                        mask |= EntradaFiscalContingenciaTrackingFields.SourceMessageId;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "EmitenteFiscalDocumento"))
                        mask |= EntradaFiscalContingenciaTrackingFields.EmitenteFiscalDocumento;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "TomadorDocumento"))
                        mask |= EntradaFiscalContingenciaTrackingFields.TomadorDocumento;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "TransportadorDocumento"))
                        mask |= EntradaFiscalContingenciaTrackingFields.TransportadorDocumento;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "RemetenteDocumento"))
                        mask |= EntradaFiscalContingenciaTrackingFields.RemetenteDocumento;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "DestinatarioDocumento"))
                        mask |= EntradaFiscalContingenciaTrackingFields.DestinatarioDocumento;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "UFInicio"))
                        mask |= EntradaFiscalContingenciaTrackingFields.UFInicio;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "UFFim"))
                        mask |= EntradaFiscalContingenciaTrackingFields.UFFim;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "MunicipioInicioCodigoIbge"))
                        mask |= EntradaFiscalContingenciaTrackingFields.MunicipioInicioCodigoIbge;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "MunicipioFimCodigoIbge"))
                        mask |= EntradaFiscalContingenciaTrackingFields.MunicipioFimCodigoIbge;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "RNTRC"))
                        mask |= EntradaFiscalContingenciaTrackingFields.RNTRC;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "PlacaVeiculo"))
                        mask |= EntradaFiscalContingenciaTrackingFields.PlacaVeiculo;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "UFVeiculo"))
                        mask |= EntradaFiscalContingenciaTrackingFields.UFVeiculo;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "CondutorDocumento"))
                        mask |= EntradaFiscalContingenciaTrackingFields.CondutorDocumento;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "CondutorNome"))
                        mask |= EntradaFiscalContingenciaTrackingFields.CondutorNome;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "QuantidadeDocumentos"))
                        mask |= EntradaFiscalContingenciaTrackingFields.QuantidadeDocumentos;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "ValorCarga"))
                        mask |= EntradaFiscalContingenciaTrackingFields.ValorCarga;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "PesoBruto"))
                        mask |= EntradaFiscalContingenciaTrackingFields.PesoBruto;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "Volume"))
                        mask |= EntradaFiscalContingenciaTrackingFields.Volume;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "PendenciasJson"))
                        mask |= EntradaFiscalContingenciaTrackingFields.PendenciasJson;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "SnapshotJson"))
                        mask |= EntradaFiscalContingenciaTrackingFields.SnapshotJson;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "EmissaoFiscalCorrelationId"))
                        mask |= EntradaFiscalContingenciaTrackingFields.EmissaoFiscalCorrelationId;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "EmissaoFiscalSagaId"))
                        mask |= EntradaFiscalContingenciaTrackingFields.EmissaoFiscalSagaId;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "CriadoEmUtc"))
                        mask |= EntradaFiscalContingenciaTrackingFields.CriadoEmUtc;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "AtualizadoEmUtc"))
                        mask |= EntradaFiscalContingenciaTrackingFields.AtualizadoEmUtc;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "Status"))
                        mask |= EntradaFiscalContingenciaTrackingFields.Status;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "TenantID"))
                        mask |= EntradaFiscalContingenciaTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "Deleted"))
                        mask |= EntradaFiscalContingenciaTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "Changed"))
                        mask |= EntradaFiscalContingenciaTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "UserId"))
                        mask |= EntradaFiscalContingenciaTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "OperationalEntityId"))
                        mask |= EntradaFiscalContingenciaTrackingFields.OperationalEntityId;
                    if (DomainFieldTracked(policy, "EntradaFiscalContingencia", operation, recordId, "CertificadoDigitalId"))
                        mask |= EntradaFiscalContingenciaTrackingFields.CertificadoDigitalId;
                    return mask;
                }

                private ulong GetEmissaoFiscalTransporteMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "Id"))
                        mask |= EmissaoFiscalTransporteTrackingFields.Id;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "CorrelationId"))
                        mask |= EmissaoFiscalTransporteTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "OrigemFluxo"))
                        mask |= EmissaoFiscalTransporteTrackingFields.OrigemFluxo;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "CargaId"))
                        mask |= EmissaoFiscalTransporteTrackingFields.CargaId;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "RomaneioId"))
                        mask |= EmissaoFiscalTransporteTrackingFields.RomaneioId;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "Ambiente"))
                        mask |= EmissaoFiscalTransporteTrackingFields.Ambiente;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "EmitenteDocumento"))
                        mask |= EmissaoFiscalTransporteTrackingFields.EmitenteDocumento;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "TomadorDocumento"))
                        mask |= EmissaoFiscalTransporteTrackingFields.TomadorDocumento;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "TransportadorDocumento"))
                        mask |= EmissaoFiscalTransporteTrackingFields.TransportadorDocumento;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "UFInicio"))
                        mask |= EmissaoFiscalTransporteTrackingFields.UFInicio;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "UFFim"))
                        mask |= EmissaoFiscalTransporteTrackingFields.UFFim;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "MunicipioInicioCodigoIbge"))
                        mask |= EmissaoFiscalTransporteTrackingFields.MunicipioInicioCodigoIbge;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "MunicipioFimCodigoIbge"))
                        mask |= EmissaoFiscalTransporteTrackingFields.MunicipioFimCodigoIbge;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "QuantidadeNFe"))
                        mask |= EmissaoFiscalTransporteTrackingFields.QuantidadeNFe;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "QuantidadeCTe"))
                        mask |= EmissaoFiscalTransporteTrackingFields.QuantidadeCTe;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "QuantidadeMDFe"))
                        mask |= EmissaoFiscalTransporteTrackingFields.QuantidadeMDFe;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "ValorCarga"))
                        mask |= EmissaoFiscalTransporteTrackingFields.ValorCarga;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "PesoBruto"))
                        mask |= EmissaoFiscalTransporteTrackingFields.PesoBruto;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "Volume"))
                        mask |= EmissaoFiscalTransporteTrackingFields.Volume;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "UltimaMensagem"))
                        mask |= EmissaoFiscalTransporteTrackingFields.UltimaMensagem;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "CriadoEmUtc"))
                        mask |= EmissaoFiscalTransporteTrackingFields.CriadoEmUtc;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "AtualizadoEmUtc"))
                        mask |= EmissaoFiscalTransporteTrackingFields.AtualizadoEmUtc;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "ConcluidoEmUtc"))
                        mask |= EmissaoFiscalTransporteTrackingFields.ConcluidoEmUtc;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "Status"))
                        mask |= EmissaoFiscalTransporteTrackingFields.Status;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "TenantID"))
                        mask |= EmissaoFiscalTransporteTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "Deleted"))
                        mask |= EmissaoFiscalTransporteTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "Changed"))
                        mask |= EmissaoFiscalTransporteTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "UserId"))
                        mask |= EmissaoFiscalTransporteTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporte", operation, recordId, "OperationalEntityId"))
                        mask |= EmissaoFiscalTransporteTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetContingenciaFiscalMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "Id"))
                        mask |= ContingenciaFiscalTrackingFields.Id;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "EmissaoFiscalTransporteId"))
                        mask |= ContingenciaFiscalTrackingFields.EmissaoFiscalTransporteId;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "EntradaFiscalContingenciaId"))
                        mask |= ContingenciaFiscalTrackingFields.EntradaFiscalContingenciaId;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "CorrelationId"))
                        mask |= ContingenciaFiscalTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "CargaId"))
                        mask |= ContingenciaFiscalTrackingFields.CargaId;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "TipoSolicitante"))
                        mask |= ContingenciaFiscalTrackingFields.TipoSolicitante;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "Ambiente"))
                        mask |= ContingenciaFiscalTrackingFields.Ambiente;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "EmitenteDocumento"))
                        mask |= ContingenciaFiscalTrackingFields.EmitenteDocumento;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "TomadorDocumento"))
                        mask |= ContingenciaFiscalTrackingFields.TomadorDocumento;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "TransportadorDocumento"))
                        mask |= ContingenciaFiscalTrackingFields.TransportadorDocumento;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "QuantidadeDocumentos"))
                        mask |= ContingenciaFiscalTrackingFields.QuantidadeDocumentos;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "QuantidadeCTe"))
                        mask |= ContingenciaFiscalTrackingFields.QuantidadeCTe;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "QuantidadeMDFe"))
                        mask |= ContingenciaFiscalTrackingFields.QuantidadeMDFe;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "ValorCarga"))
                        mask |= ContingenciaFiscalTrackingFields.ValorCarga;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "PesoBruto"))
                        mask |= ContingenciaFiscalTrackingFields.PesoBruto;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "UltimaMensagem"))
                        mask |= ContingenciaFiscalTrackingFields.UltimaMensagem;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "CriadoEmUtc"))
                        mask |= ContingenciaFiscalTrackingFields.CriadoEmUtc;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "AtualizadoEmUtc"))
                        mask |= ContingenciaFiscalTrackingFields.AtualizadoEmUtc;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "ConcluidoEmUtc"))
                        mask |= ContingenciaFiscalTrackingFields.ConcluidoEmUtc;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "Status"))
                        mask |= ContingenciaFiscalTrackingFields.Status;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "TenantID"))
                        mask |= ContingenciaFiscalTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "Deleted"))
                        mask |= ContingenciaFiscalTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "Changed"))
                        mask |= ContingenciaFiscalTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "UserId"))
                        mask |= ContingenciaFiscalTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "ContingenciaFiscal", operation, recordId, "OperationalEntityId"))
                        mask |= ContingenciaFiscalTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetEmissaoFiscalTransporteDocumentoMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "Id"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.Id;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "EmissaoFiscalTransporteId"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.EmissaoFiscalTransporteId;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "DocumentoFiscalId"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.DocumentoFiscalId;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "DocumentoFiscalOriginarioId"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.DocumentoFiscalOriginarioId;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "NFeProdutoSnapshotId"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.NFeProdutoSnapshotId;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "ProdutoFiscal"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.ProdutoFiscal;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "Papel"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.Papel;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "TipoEvento"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.TipoEvento;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "ChaveAcesso"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.ChaveAcesso;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "XmlStorageKey"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.XmlStorageKey;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "PdfStorageKey"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.PdfStorageKey;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "Protocolo"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.Protocolo;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "CodigoRetorno"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.CodigoRetorno;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "MensagemRetorno"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.MensagemRetorno;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "CriadoEmUtc"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.CriadoEmUtc;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "Status"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.Status;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "TenantID"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "Deleted"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "Changed"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "UserId"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "EmissaoFiscalTransporteDocumento", operation, recordId, "OperationalEntityId"))
                        mask |= EmissaoFiscalTransporteDocumentoTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetyFileUploadMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "Id"))
                        mask |= yFileUploadTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "Type"))
                        mask |= yFileUploadTrackingFields.Type;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "Status"))
                        mask |= yFileUploadTrackingFields.Status;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "FilePath"))
                        mask |= yFileUploadTrackingFields.FilePath;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "FileSize"))
                        mask |= yFileUploadTrackingFields.FileSize;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "EntityType"))
                        mask |= yFileUploadTrackingFields.EntityType;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "EntityId"))
                        mask |= yFileUploadTrackingFields.EntityId;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "CreatedAt"))
                        mask |= yFileUploadTrackingFields.CreatedAt;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "CompletedAt"))
                        mask |= yFileUploadTrackingFields.CompletedAt;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "TenantID"))
                        mask |= yFileUploadTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "Deleted"))
                        mask |= yFileUploadTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "Changed"))
                        mask |= yFileUploadTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "UserId"))
                        mask |= yFileUploadTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yFileUpload", operation, recordId, "OperationalEntityId"))
                        mask |= yFileUploadTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetySagaMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "Id"))
                        mask |= ySagaTrackingFields.Id;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "CorrelationId"))
                        mask |= ySagaTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "Type"))
                        mask |= ySagaTrackingFields.Type;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "Status"))
                        mask |= ySagaTrackingFields.Status;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "KeyCurrentStep"))
                        mask |= ySagaTrackingFields.KeyCurrentStep;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "CreatedAt"))
                        mask |= ySagaTrackingFields.CreatedAt;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "CompletedAt"))
                        mask |= ySagaTrackingFields.CompletedAt;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "EntityType"))
                        mask |= ySagaTrackingFields.EntityType;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "EntityId"))
                        mask |= ySagaTrackingFields.EntityId;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "NextExecutionAt"))
                        mask |= ySagaTrackingFields.NextExecutionAt;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "LockedAt"))
                        mask |= ySagaTrackingFields.LockedAt;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "LockedBy"))
                        mask |= ySagaTrackingFields.LockedBy;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "RootOperationId"))
                        mask |= ySagaTrackingFields.RootOperationId;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "OperationId"))
                        mask |= ySagaTrackingFields.OperationId;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "ExecutionId"))
                        mask |= ySagaTrackingFields.ExecutionId;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "CausationId"))
                        mask |= ySagaTrackingFields.CausationId;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "ProcessingScope"))
                        mask |= ySagaTrackingFields.ProcessingScope;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "TenantID"))
                        mask |= ySagaTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "Deleted"))
                        mask |= ySagaTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "Changed"))
                        mask |= ySagaTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "UserId"))
                        mask |= ySagaTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "OperationalEntityId"))
                        mask |= ySagaTrackingFields.OperationalEntityId;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "DiagnosticSessionId"))
                        mask |= ySagaTrackingFields.DiagnosticSessionId;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "DiagnosticPolicyRevision"))
                        mask |= ySagaTrackingFields.DiagnosticPolicyRevision;
                    if (DomainFieldTracked(policy, "ySaga", operation, recordId, "DiagnosticStartedAtUtc"))
                        mask |= ySagaTrackingFields.DiagnosticStartedAtUtc;
                    return mask;
                }

                private ulong GetySagaStepMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "Id"))
                        mask |= ySagaStepTrackingFields.Id;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "SagaId"))
                        mask |= ySagaStepTrackingFields.SagaId;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "StepKey"))
                        mask |= ySagaStepTrackingFields.StepKey;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "IndexOrder"))
                        mask |= ySagaStepTrackingFields.IndexOrder;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "CorrelationId"))
                        mask |= ySagaStepTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "Status"))
                        mask |= ySagaStepTrackingFields.Status;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "ExecutionCount"))
                        mask |= ySagaStepTrackingFields.ExecutionCount;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "LastExecutionAt"))
                        mask |= ySagaStepTrackingFields.LastExecutionAt;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "CompletedAt"))
                        mask |= ySagaStepTrackingFields.CompletedAt;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "ErrorMessage"))
                        mask |= ySagaStepTrackingFields.ErrorMessage;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "Payload"))
                        mask |= ySagaStepTrackingFields.Payload;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "RetryCount"))
                        mask |= ySagaStepTrackingFields.RetryCount;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "RootOperationId"))
                        mask |= ySagaStepTrackingFields.RootOperationId;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "OperationId"))
                        mask |= ySagaStepTrackingFields.OperationId;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "ExecutionId"))
                        mask |= ySagaStepTrackingFields.ExecutionId;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "CausationId"))
                        mask |= ySagaStepTrackingFields.CausationId;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "TenantID"))
                        mask |= ySagaStepTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "Deleted"))
                        mask |= ySagaStepTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "Changed"))
                        mask |= ySagaStepTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "UserId"))
                        mask |= ySagaStepTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "OperationalEntityId"))
                        mask |= ySagaStepTrackingFields.OperationalEntityId;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "FailureNature"))
                        mask |= ySagaStepTrackingFields.FailureNature;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "FailureTransience"))
                        mask |= ySagaStepTrackingFields.FailureTransience;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "FailureOrigin"))
                        mask |= ySagaStepTrackingFields.FailureOrigin;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "FailureRetryable"))
                        mask |= ySagaStepTrackingFields.FailureRetryable;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "FailureCode"))
                        mask |= ySagaStepTrackingFields.FailureCode;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "DiagnosticSessionId"))
                        mask |= ySagaStepTrackingFields.DiagnosticSessionId;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "DiagnosticPolicyRevision"))
                        mask |= ySagaStepTrackingFields.DiagnosticPolicyRevision;
                    if (DomainFieldTracked(policy, "ySagaStep", operation, recordId, "DiagnosticStartedAtUtc"))
                        mask |= ySagaStepTrackingFields.DiagnosticStartedAtUtc;
                    return mask;
                }

                private ulong GetyOutboxMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "Id"))
                        mask |= yOutboxTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "MessageId"))
                        mask |= yOutboxTrackingFields.MessageId;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "Type"))
                        mask |= yOutboxTrackingFields.Type;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "EntityType"))
                        mask |= yOutboxTrackingFields.EntityType;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "EntityId"))
                        mask |= yOutboxTrackingFields.EntityId;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "CorrelationId"))
                        mask |= yOutboxTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "Payload"))
                        mask |= yOutboxTrackingFields.Payload;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "Status"))
                        mask |= yOutboxTrackingFields.Status;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "TransportType"))
                        mask |= yOutboxTrackingFields.TransportType;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "TransportData"))
                        mask |= yOutboxTrackingFields.TransportData;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "CreatedAt"))
                        mask |= yOutboxTrackingFields.CreatedAt;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "SentAt"))
                        mask |= yOutboxTrackingFields.SentAt;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "RetryCount"))
                        mask |= yOutboxTrackingFields.RetryCount;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "LastError"))
                        mask |= yOutboxTrackingFields.LastError;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "ProcessingAt"))
                        mask |= yOutboxTrackingFields.ProcessingAt;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "NextAttemptAt"))
                        mask |= yOutboxTrackingFields.NextAttemptAt;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "RootOperationId"))
                        mask |= yOutboxTrackingFields.RootOperationId;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "OperationId"))
                        mask |= yOutboxTrackingFields.OperationId;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "ExecutionId"))
                        mask |= yOutboxTrackingFields.ExecutionId;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "CausationId"))
                        mask |= yOutboxTrackingFields.CausationId;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "SagaId"))
                        mask |= yOutboxTrackingFields.SagaId;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "SagaStepId"))
                        mask |= yOutboxTrackingFields.SagaStepId;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "ProcessingScope"))
                        mask |= yOutboxTrackingFields.ProcessingScope;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "TenantID"))
                        mask |= yOutboxTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "Deleted"))
                        mask |= yOutboxTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "Changed"))
                        mask |= yOutboxTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "UserId"))
                        mask |= yOutboxTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "OperationalEntityId"))
                        mask |= yOutboxTrackingFields.OperationalEntityId;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "DiagnosticSessionId"))
                        mask |= yOutboxTrackingFields.DiagnosticSessionId;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "DiagnosticPolicyRevision"))
                        mask |= yOutboxTrackingFields.DiagnosticPolicyRevision;
                    if (DomainFieldTracked(policy, "yOutbox", operation, recordId, "DiagnosticStartedAtUtc"))
                        mask |= yOutboxTrackingFields.DiagnosticStartedAtUtc;
                    return mask;
                }

                private ulong GetyInboxMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "Id"))
                        mask |= yInboxTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "MessageId"))
                        mask |= yInboxTrackingFields.MessageId;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "Type"))
                        mask |= yInboxTrackingFields.Type;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "EntityType"))
                        mask |= yInboxTrackingFields.EntityType;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "EntityId"))
                        mask |= yInboxTrackingFields.EntityId;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "CorrelationId"))
                        mask |= yInboxTrackingFields.CorrelationId;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "Payload"))
                        mask |= yInboxTrackingFields.Payload;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "Status"))
                        mask |= yInboxTrackingFields.Status;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "CreatedAt"))
                        mask |= yInboxTrackingFields.CreatedAt;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "RetryCount"))
                        mask |= yInboxTrackingFields.RetryCount;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "LastError"))
                        mask |= yInboxTrackingFields.LastError;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "ProcessingAt"))
                        mask |= yInboxTrackingFields.ProcessingAt;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "NextAttemptAt"))
                        mask |= yInboxTrackingFields.NextAttemptAt;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "RootOperationId"))
                        mask |= yInboxTrackingFields.RootOperationId;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "OperationId"))
                        mask |= yInboxTrackingFields.OperationId;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "ExecutionId"))
                        mask |= yInboxTrackingFields.ExecutionId;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "CausationId"))
                        mask |= yInboxTrackingFields.CausationId;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "SagaId"))
                        mask |= yInboxTrackingFields.SagaId;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "SagaStepId"))
                        mask |= yInboxTrackingFields.SagaStepId;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "ProcessingScope"))
                        mask |= yInboxTrackingFields.ProcessingScope;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "TenantID"))
                        mask |= yInboxTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "Deleted"))
                        mask |= yInboxTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "Changed"))
                        mask |= yInboxTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "UserId"))
                        mask |= yInboxTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "OperationalEntityId"))
                        mask |= yInboxTrackingFields.OperationalEntityId;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "DiagnosticSessionId"))
                        mask |= yInboxTrackingFields.DiagnosticSessionId;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "DiagnosticPolicyRevision"))
                        mask |= yInboxTrackingFields.DiagnosticPolicyRevision;
                    if (DomainFieldTracked(policy, "yInbox", operation, recordId, "DiagnosticStartedAtUtc"))
                        mask |= yInboxTrackingFields.DiagnosticStartedAtUtc;
                    return mask;
                }

                private ulong GetyTokenMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "Id"))
                        mask |= yTokenTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "TokenHash"))
                        mask |= yTokenTrackingFields.TokenHash;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "Description"))
                        mask |= yTokenTrackingFields.Description;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "ConnectorKey"))
                        mask |= yTokenTrackingFields.ConnectorKey;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "Active"))
                        mask |= yTokenTrackingFields.Active;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "ValidUntil"))
                        mask |= yTokenTrackingFields.ValidUntil;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "CreatedAt"))
                        mask |= yTokenTrackingFields.CreatedAt;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "LastUsedAt"))
                        mask |= yTokenTrackingFields.LastUsedAt;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "TenantID"))
                        mask |= yTokenTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "UserId"))
                        mask |= yTokenTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "Deleted"))
                        mask |= yTokenTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "Changed"))
                        mask |= yTokenTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yToken", operation, recordId, "OperationalEntityId"))
                        mask |= yTokenTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetyTenantApplicationMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yTenantApplication", operation, recordId, "Id"))
                        mask |= yTenantApplicationTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yTenantApplication", operation, recordId, "ApplicationKey"))
                        mask |= yTenantApplicationTrackingFields.ApplicationKey;
                    if (DomainFieldTracked(policy, "yTenantApplication", operation, recordId, "TenantID"))
                        mask |= yTenantApplicationTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yTenantApplication", operation, recordId, "ValidUntil"))
                        mask |= yTenantApplicationTrackingFields.ValidUntil;
                    if (DomainFieldTracked(policy, "yTenantApplication", operation, recordId, "Deleted"))
                        mask |= yTenantApplicationTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yTenantApplication", operation, recordId, "Changed"))
                        mask |= yTenantApplicationTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yTenantApplication", operation, recordId, "UserId"))
                        mask |= yTenantApplicationTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yTenantApplication", operation, recordId, "OperationalEntityId"))
                        mask |= yTenantApplicationTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetyTenantMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yTenant", operation, recordId, "Id"))
                        mask |= yTenantTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yTenant", operation, recordId, "OperationalEntityId"))
                        mask |= yTenantTrackingFields.OperationalEntityId;
                    if (DomainFieldTracked(policy, "yTenant", operation, recordId, "CnpjCpf"))
                        mask |= yTenantTrackingFields.CnpjCpf;
                    if (DomainFieldTracked(policy, "yTenant", operation, recordId, "Nome"))
                        mask |= yTenantTrackingFields.Nome;
                    if (DomainFieldTracked(policy, "yTenant", operation, recordId, "UserId"))
                        mask |= yTenantTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yTenant", operation, recordId, "Deleted"))
                        mask |= yTenantTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yTenant", operation, recordId, "Changed"))
                        mask |= yTenantTrackingFields.Changed;
                    return mask;
                }

                private ulong GetyUserMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yUser", operation, recordId, "Id"))
                        mask |= yUserTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yUser", operation, recordId, "OperationalEntityId"))
                        mask |= yUserTrackingFields.OperationalEntityId;
                    if (DomainFieldTracked(policy, "yUser", operation, recordId, "Nome"))
                        mask |= yUserTrackingFields.Nome;
                    if (DomainFieldTracked(policy, "yUser", operation, recordId, "Email"))
                        mask |= yUserTrackingFields.Email;
                    if (DomainFieldTracked(policy, "yUser", operation, recordId, "Senha"))
                        mask |= yUserTrackingFields.Senha;
                    if (DomainFieldTracked(policy, "yUser", operation, recordId, "TenantID"))
                        mask |= yUserTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yUser", operation, recordId, "Deleted"))
                        mask |= yUserTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yUser", operation, recordId, "Changed"))
                        mask |= yUserTrackingFields.Changed;
                    return mask;
                }

                private ulong GetyConfigArctetureMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yConfigArcteture", operation, recordId, "Id"))
                        mask |= yConfigArctetureTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yConfigArcteture", operation, recordId, "AuditTrackerActived"))
                        mask |= yConfigArctetureTrackingFields.AuditTrackerActived;
                    if (DomainFieldTracked(policy, "yConfigArcteture", operation, recordId, "AuditCRUDActived"))
                        mask |= yConfigArctetureTrackingFields.AuditCRUDActived;
                    if (DomainFieldTracked(policy, "yConfigArcteture", operation, recordId, "TenantID"))
                        mask |= yConfigArctetureTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yConfigArcteture", operation, recordId, "Deleted"))
                        mask |= yConfigArctetureTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yConfigArcteture", operation, recordId, "Changed"))
                        mask |= yConfigArctetureTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yConfigArcteture", operation, recordId, "UserId"))
                        mask |= yConfigArctetureTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yConfigArcteture", operation, recordId, "OperationalEntityId"))
                        mask |= yConfigArctetureTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetyConfigNotificationMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yConfigNotification", operation, recordId, "Id"))
                        mask |= yConfigNotificationTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yConfigNotification", operation, recordId, "TenantID"))
                        mask |= yConfigNotificationTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yConfigNotification", operation, recordId, "EmailSmtpClient"))
                        mask |= yConfigNotificationTrackingFields.EmailSmtpClient;
                    if (DomainFieldTracked(policy, "yConfigNotification", operation, recordId, "EmailPort"))
                        mask |= yConfigNotificationTrackingFields.EmailPort;
                    if (DomainFieldTracked(policy, "yConfigNotification", operation, recordId, "EmailUserName"))
                        mask |= yConfigNotificationTrackingFields.EmailUserName;
                    if (DomainFieldTracked(policy, "yConfigNotification", operation, recordId, "EmailPassword"))
                        mask |= yConfigNotificationTrackingFields.EmailPassword;
                    if (DomainFieldTracked(policy, "yConfigNotification", operation, recordId, "Deleted"))
                        mask |= yConfigNotificationTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yConfigNotification", operation, recordId, "Changed"))
                        mask |= yConfigNotificationTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yConfigNotification", operation, recordId, "UserId"))
                        mask |= yConfigNotificationTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yConfigNotification", operation, recordId, "OperationalEntityId"))
                        mask |= yConfigNotificationTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetyPerfilMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yPerfil", operation, recordId, "Id"))
                        mask |= yPerfilTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yPerfil", operation, recordId, "Description"))
                        mask |= yPerfilTrackingFields.Description;
                    if (DomainFieldTracked(policy, "yPerfil", operation, recordId, "TenantID"))
                        mask |= yPerfilTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yPerfil", operation, recordId, "Deleted"))
                        mask |= yPerfilTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yPerfil", operation, recordId, "Changed"))
                        mask |= yPerfilTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yPerfil", operation, recordId, "UserId"))
                        mask |= yPerfilTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yPerfil", operation, recordId, "OperationalEntityId"))
                        mask |= yPerfilTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetyModuleMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yModule", operation, recordId, "Id"))
                        mask |= yModuleTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yModule", operation, recordId, "Description"))
                        mask |= yModuleTrackingFields.Description;
                    return mask;
                }

                private ulong GetyTenantModuleMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yTenantModule", operation, recordId, "Id"))
                        mask |= yTenantModuleTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yTenantModule", operation, recordId, "ModuleId"))
                        mask |= yTenantModuleTrackingFields.ModuleId;
                    if (DomainFieldTracked(policy, "yTenantModule", operation, recordId, "TenantID"))
                        mask |= yTenantModuleTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yTenantModule", operation, recordId, "ValidUntil"))
                        mask |= yTenantModuleTrackingFields.ValidUntil;
                    if (DomainFieldTracked(policy, "yTenantModule", operation, recordId, "Deleted"))
                        mask |= yTenantModuleTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yTenantModule", operation, recordId, "Changed"))
                        mask |= yTenantModuleTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yTenantModule", operation, recordId, "UserId"))
                        mask |= yTenantModuleTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yTenantModule", operation, recordId, "OperationalEntityId"))
                        mask |= yTenantModuleTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetyUserModuleMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yUserModule", operation, recordId, "Id"))
                        mask |= yUserModuleTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yUserModule", operation, recordId, "ModuleId"))
                        mask |= yUserModuleTrackingFields.ModuleId;
                    if (DomainFieldTracked(policy, "yUserModule", operation, recordId, "UserId"))
                        mask |= yUserModuleTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yUserModule", operation, recordId, "ValidUntil"))
                        mask |= yUserModuleTrackingFields.ValidUntil;
                    if (DomainFieldTracked(policy, "yUserModule", operation, recordId, "TenantID"))
                        mask |= yUserModuleTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yUserModule", operation, recordId, "Deleted"))
                        mask |= yUserModuleTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yUserModule", operation, recordId, "Changed"))
                        mask |= yUserModuleTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yUserModule", operation, recordId, "OperationalEntityId"))
                        mask |= yUserModuleTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetyGrantMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yGrant", operation, recordId, "Id"))
                        mask |= yGrantTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yGrant", operation, recordId, "Description"))
                        mask |= yGrantTrackingFields.Description;
                    if (DomainFieldTracked(policy, "yGrant", operation, recordId, "TenantID"))
                        mask |= yGrantTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yGrant", operation, recordId, "Deleted"))
                        mask |= yGrantTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yGrant", operation, recordId, "Changed"))
                        mask |= yGrantTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yGrant", operation, recordId, "UserId"))
                        mask |= yGrantTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yGrant", operation, recordId, "OperationalEntityId"))
                        mask |= yGrantTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetyPerfilGrantMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "Id"))
                        mask |= yPerfilGrantTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "PerfilId"))
                        mask |= yPerfilGrantTrackingFields.PerfilId;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "GrantId"))
                        mask |= yPerfilGrantTrackingFields.GrantId;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "CanGrant"))
                        mask |= yPerfilGrantTrackingFields.CanGrant;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "CanCreate"))
                        mask |= yPerfilGrantTrackingFields.CanCreate;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "CanRead"))
                        mask |= yPerfilGrantTrackingFields.CanRead;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "CanUpdate"))
                        mask |= yPerfilGrantTrackingFields.CanUpdate;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "CanDelete"))
                        mask |= yPerfilGrantTrackingFields.CanDelete;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "ValidUntil"))
                        mask |= yPerfilGrantTrackingFields.ValidUntil;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "TenantID"))
                        mask |= yPerfilGrantTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "Deleted"))
                        mask |= yPerfilGrantTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "Changed"))
                        mask |= yPerfilGrantTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "UserId"))
                        mask |= yPerfilGrantTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yPerfilGrant", operation, recordId, "OperationalEntityId"))
                        mask |= yPerfilGrantTrackingFields.OperationalEntityId;
                    return mask;
                }

                private ulong GetyUserGrantMask(
                    OperationalLoggingPolicy policy,
                    string? operation,
                    string? recordId)
                {
                    ulong mask = 0UL;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "Id"))
                        mask |= yUserGrantTrackingFields.Id;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "PerfilId"))
                        mask |= yUserGrantTrackingFields.PerfilId;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "GrantId"))
                        mask |= yUserGrantTrackingFields.GrantId;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "CanGrant"))
                        mask |= yUserGrantTrackingFields.CanGrant;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "CanCreate"))
                        mask |= yUserGrantTrackingFields.CanCreate;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "CanRead"))
                        mask |= yUserGrantTrackingFields.CanRead;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "CanUpdate"))
                        mask |= yUserGrantTrackingFields.CanUpdate;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "CanDelete"))
                        mask |= yUserGrantTrackingFields.CanDelete;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "ValidUntil"))
                        mask |= yUserGrantTrackingFields.ValidUntil;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "TenantID"))
                        mask |= yUserGrantTrackingFields.TenantID;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "Deleted"))
                        mask |= yUserGrantTrackingFields.Deleted;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "Changed"))
                        mask |= yUserGrantTrackingFields.Changed;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "UserId"))
                        mask |= yUserGrantTrackingFields.UserId;
                    if (DomainFieldTracked(policy, "yUserGrant", operation, recordId, "OperationalEntityId"))
                        mask |= yUserGrantTrackingFields.OperationalEntityId;
                    return mask;
                }

                private bool DomainFieldTracked(
                    OperationalLoggingPolicy policy,
                    string entity,
                    string? operation,
                    string? recordId,
                    string field)
                {
                    var decision = Evaluate(
                        policy,
                        "DomainTracker",
                        operation,
                        entity,
                        recordId,
                        field,
                        null,
                        null,
                        null,
                        false,
                        false);

                    return decision.MatchedTarget is { } target &&
                           string.Equals(target.Component, "DomainTracker", StringComparison.OrdinalIgnoreCase) &&
                           decision.Enabled &&
                           !decision.Depth.Equals("D0", StringComparison.OrdinalIgnoreCase);
                }

                private static bool HasDomainTrackingTargets(OperationalLoggingPolicy policy)
                {
                    var now = DateTimeOffset.UtcNow;
                    foreach (var target in policy.Targets)
                    {
                        if (target.ExpiresAtUtc is not null && target.ExpiresAtUtc <= now)
                            continue;
                        if (target.StartsAtUtc is not null && target.StartsAtUtc > now)
                            continue;
                        if (!string.Equals(target.Component, "DomainTracker", StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (string.Equals(target.Level, "None", StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (string.Equals(target.Depth, "D0", StringComparison.OrdinalIgnoreCase))
                            continue;

                        return true;
                    }

                    return false;
                }


    private static bool Matches(string? expected, string? actual)
    {
        return string.IsNullOrWhiteSpace(expected) ||
               string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase);
    }

    private static bool Matches(int? expected, int? actual)
    {
        return !expected.HasValue || expected == actual;
    }

    private static int Specificity(DiagnosticTarget target)
    {
        var score = 0;
        if (!string.IsNullOrWhiteSpace(target.Component)) score++;
        if (!string.IsNullOrWhiteSpace(target.Operation)) score += 2;
        if (!string.IsNullOrWhiteSpace(target.OperationId)) score += 4;
        if (!string.IsNullOrWhiteSpace(target.Entity)) score += 8;
        if (!string.IsNullOrWhiteSpace(target.RecordId)) score += 16;
        if (!string.IsNullOrWhiteSpace(target.Field)) score += 32;
        if (target.TenantId.HasValue) score += 64;
        if (target.UserId.HasValue) score += 128;
        return score;
    }

    private bool TryConsumeDiagnosticCapture(DiagnosticTarget target)
    {
        if (!target.Depth.Equals("D2", StringComparison.OrdinalIgnoreCase))
            return true;
        if (string.IsNullOrWhiteSpace(target.DiagnosticSessionId) ||
            target.MaximumCaptures is not > 0)
        {
            return false;
        }

        var sessionId = target.DiagnosticSessionId;
        var maximum = target.MaximumCaptures.Value;
        while (true)
        {
            var current = _diagnosticCaptureCounts.GetOrAdd(sessionId, 0);
            if (current >= maximum)
                return false;
            if (_diagnosticCaptureCounts.TryUpdate(sessionId, current + 1, current))
                return true;
        }
    }

    private void RemoveInactiveCaptureCounters(OperationalLoggingPolicy policy)
    {
        foreach (var sessionId in _diagnosticCaptureCounts.Keys)
        {
            var active = false;
            foreach (var target in policy.Targets)
            {
                if (string.Equals(
                        target.DiagnosticSessionId,
                        sessionId,
                        StringComparison.OrdinalIgnoreCase))
                {
                    active = true;
                    break;
                }
            }

            if (!active && (!_diagnosticCaptureExpirations.TryGetValue(sessionId, out var retainedUntil) ||
                retainedUntil <= DateTimeOffset.UtcNow))
            {
                _diagnosticCaptureCounts.TryRemove(sessionId, out _);
                _diagnosticCaptureExpirations.TryRemove(sessionId, out _);
            }
        }
    }

    private static IReadOnlyList<DiagnosticTarget> NormalizeAndValidateTargets(
        string defaultLevel,
        string defaultDepth,
        IReadOnlyList<DiagnosticTarget> targets,
        DateTimeOffset now)
    {
        if (!IsLevel(defaultLevel))
            throw new ArgumentException($"Invalid log level '{defaultLevel}'.");
        if (!IsBaselineDepth(defaultDepth))
            throw new ArgumentException("Default depth must be D0 or D1. D2 requires a directed diagnostic session.");

        var normalized = new DiagnosticTarget[targets.Count];
        for (var index = 0; index < targets.Count; index++)
        {
            var target = targets[index];
            if (!IsLevel(target.Level))
                throw new ArgumentException($"Invalid log level '{target.Level}'.");
            if (!IsTargetDepth(target.Depth))
                throw new ArgumentException("Target depth must be D0, D1 or D2.");
            if (target.Level.Equals("Debug", StringComparison.OrdinalIgnoreCase) &&
                target.ExpiresAtUtc is null)
            {
                throw new ArgumentException("Debug targets require expiration.");
            }

            if (!target.Depth.Equals("D2", StringComparison.OrdinalIgnoreCase))
            {
                normalized[index] = target;
                continue;
            }

            var authorizedFields = (target.AuthorizedFields ?? [])
                .Where(field => !string.IsNullOrWhiteSpace(field))
                .Select(field => field.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            if (!string.IsNullOrWhiteSpace(target.Field) &&
                !authorizedFields.Contains(target.Field, StringComparer.OrdinalIgnoreCase))
            {
                authorizedFields = [.. authorizedFields, target.Field.Trim()];
            }

            var normalizedTarget = target with
            {
                DiagnosticSessionId = string.IsNullOrWhiteSpace(target.DiagnosticSessionId)
                    ? Guid.NewGuid().ToString("N")
                    : target.DiagnosticSessionId.Trim(),
                StartsAtUtc = target.StartsAtUtc ?? now,
                RequestedBy = target.RequestedBy?.Trim(),
                ApprovedBy = target.ApprovedBy?.Trim(),
                Justification = target.Justification?.Trim(),
                AuthorizedFields = authorizedFields
            };
            ValidateDiagnosticTarget(normalizedTarget, now);
            normalized[index] = normalizedTarget;
        }

        return normalized;
    }

    private static void ValidateDiagnosticTarget(
        DiagnosticTarget target,
        DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(target.Component) &&
            string.IsNullOrWhiteSpace(target.Operation) &&
            string.IsNullOrWhiteSpace(target.OperationId) &&
            string.IsNullOrWhiteSpace(target.Entity) &&
            string.IsNullOrWhiteSpace(target.RecordId) &&
            string.IsNullOrWhiteSpace(target.Field) &&
            !target.TenantId.HasValue &&
            !target.UserId.HasValue)
        {
            throw new ArgumentException("D2 requires at least one explicit target selector.");
        }
        if (string.IsNullOrWhiteSpace(target.RequestedBy) ||
            string.IsNullOrWhiteSpace(target.ApprovedBy) ||
            string.IsNullOrWhiteSpace(target.Justification))
        {
            throw new ArgumentException("D2 requires requester, approver and justification.");
        }
        if (target.StartsAtUtc is null ||
            target.ExpiresAtUtc is null ||
            target.ExpiresAtUtc <= target.StartsAtUtc ||
            target.ExpiresAtUtc <= now)
        {
            throw new ArgumentException("D2 requires a valid start and future expiration.");
        }
        if (target.MaximumCaptures is not > 0)
            throw new ArgumentException("D2 requires a positive capture limit.");
        if (target.AuthorizedFields is not { Count: > 0 })
            throw new ArgumentException("D2 requires at least one explicitly authorized field.");
    }

    private static IReadOnlyList<DiagnosticPolicyAuditEntry> BuildDiagnosticAudit(
        OperationalLoggingPolicy current,
        IReadOnlyList<DiagnosticTarget> targets,
        DateTimeOffset now)
    {
        var audit = current.DiagnosticAudit.ToList();
        foreach (var target in targets)
        {
            if (!target.Depth.Equals("D2", StringComparison.OrdinalIgnoreCase) ||
                current.Targets.Any(candidate => string.Equals(
                    candidate.DiagnosticSessionId,
                    target.DiagnosticSessionId,
                    StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            audit.Add(new DiagnosticPolicyAuditEntry(
                target.DiagnosticSessionId!,
                "Activated",
                now,
                target.RequestedBy!,
                target.ApprovedBy!,
                target.Justification!) { ScopedToSession = target.RequireExplicitSession });
        }

        foreach (var target in current.Targets)
        {
            if (!target.Depth.Equals("D2", StringComparison.OrdinalIgnoreCase) ||
                targets.Any(candidate => string.Equals(
                    candidate.DiagnosticSessionId,
                    target.DiagnosticSessionId,
                    StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            audit.Add(new DiagnosticPolicyAuditEntry(
                target.DiagnosticSessionId!,
                "Ended",
                now,
                target.RequestedBy ?? "unknown",
                target.ApprovedBy ?? "unknown",
                target.Justification ?? "not informed") { ScopedToSession = target.RequireExplicitSession });
        }

        if (audit.Count > 200)
            audit.RemoveRange(0, audit.Count - 200);
        return audit.ToArray();
    }

    private OperationalLoggingPolicy RefreshExpiredTargets()
    {
        var current = Volatile.Read(ref _current);
        if (current.NextExpirationUtc is null || current.NextExpirationUtc > DateTimeOffset.UtcNow) return current;
        return RemoveExpiredTargets();
    }

    private OperationalLoggingPolicy RemoveExpiredTargets()
    {
        while (true)
        {
            var current = Volatile.Read(ref _current);
            var now = DateTimeOffset.UtcNow;
            if (current.NextExpirationUtc is null || current.NextExpirationUtc > now) return current;
            var expired = current.Targets
                .Where(target => target.ExpiresAtUtc is not null && target.ExpiresAtUtc <= now)
                .ToArray();
            if (expired.Length == 0)
                return current;

            var active = current.Targets
                .Where(target => target.ExpiresAtUtc is null || target.ExpiresAtUtc > now)
                .ToArray();
            var audit = current.DiagnosticAudit.ToList();
            foreach (var target in expired)
            {
                if (!target.Depth.Equals("D2", StringComparison.OrdinalIgnoreCase) ||
                    audit.Any(entry =>
                        entry.DiagnosticSessionId.Equals(
                            target.DiagnosticSessionId,
                            StringComparison.OrdinalIgnoreCase) &&
                        entry.Action.Equals("Expired", StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                audit.Add(new DiagnosticPolicyAuditEntry(
                    target.DiagnosticSessionId!,
                    "Expired",
                    now,
                    target.RequestedBy ?? "unknown",
                    target.ApprovedBy ?? "unknown",
                    target.Justification ?? "not informed") { ScopedToSession = target.RequireExplicitSession });
            }

            if (audit.Count > 200)
                audit.RemoveRange(0, audit.Count - 200);
            var updated = Compile(current with
            {
                Targets = active,
                DiagnosticAudit = audit.ToArray()
            });
            if (ReferenceEquals(
                    Interlocked.CompareExchange(ref _current, updated, current),
                    current))
            {
                RemoveInactiveCaptureCounters(updated);
                return updated;
            }
        }
    }

    private static bool IsLevel(string value) =>
        value.Equals("Trace", StringComparison.OrdinalIgnoreCase) ||
        value.Equals("Debug", StringComparison.OrdinalIgnoreCase) ||
        value.Equals("Information", StringComparison.OrdinalIgnoreCase) ||
        value.Equals("Warning", StringComparison.OrdinalIgnoreCase) ||
        value.Equals("Error", StringComparison.OrdinalIgnoreCase) ||
        value.Equals("Critical", StringComparison.OrdinalIgnoreCase) ||
        value.Equals("None", StringComparison.OrdinalIgnoreCase);

    private static bool IsBaselineDepth(string value) =>
        value.Equals("D0", StringComparison.OrdinalIgnoreCase) ||
        value.Equals("D1", StringComparison.OrdinalIgnoreCase);

    private static bool IsTargetDepth(string value) =>
        IsBaselineDepth(value) || value.Equals("D2", StringComparison.OrdinalIgnoreCase);

}//Dominio.Schemas.CQRS.SourceCodeInfrastructureOperationalControlStateMigration