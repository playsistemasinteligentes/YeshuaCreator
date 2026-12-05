// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeEntityInternalMigration
// </yeshua>

using System;

namespace Yeshua.Studio.Presenca.Domain.Entities
{
    public class IdentidadePublicadora
    {
        public string? Id { get; set; }
        public string? Nome { get; set; }
        public int? Ativa { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<IdentidadePublicadora> Query() => new MyApp.QueryBuilder.Query<IdentidadePublicadora>();
    }

    public class VinculoIdentidadePublicadora
    {
        public string? Id { get; set; }
        public string? IdentidadeId { get; set; }
        public int? UsuarioId { get; set; }
        public int? Permissoes { get; set; }
        public int? Versao { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<VinculoIdentidadePublicadora> Query() => new MyApp.QueryBuilder.Query<VinculoIdentidadePublicadora>();
    }

    public class Plataforma
    {
        public string? Id { get; set; }
        public string? Codigo { get; set; }
        public string? Capacidades { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<Plataforma> Query() => new MyApp.QueryBuilder.Query<Plataforma>();
    }

    public class Canal
    {
        public string? Id { get; set; }
        public string? IdentidadeId { get; set; }
        public string? Plataforma { get; set; }
        public string? Destino { get; set; }
        public string? Conexao { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<Canal> Query() => new MyApp.QueryBuilder.Query<Canal>();
    }

    public class Pauta
    {
        public string? Id { get; set; }
        public string? IdentidadeId { get; set; }
        public int? VersaoAtual { get; set; }
        public string? Origem { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<Pauta> Query() => new MyApp.QueryBuilder.Query<Pauta>();
    }

    public class OrigemPauta
    {
        public string? Id { get; set; }
        public string? IdentidadeId { get; set; }
        public string? PautaId { get; set; }
        public string? Produtor { get; set; }
        public string? MovimentoId { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }
        public string? Referencia { get; set; }
        public int? Revisao { get; set; }
        public string? Hash { get; set; }
        public string? Contrato { get; set; }

        public static MyApp.QueryBuilder.Query<OrigemPauta> Query() => new MyApp.QueryBuilder.Query<OrigemPauta>();
    }

    public class Conteudo
    {
        public string? Id { get; set; }
        public string? IdentidadeId { get; set; }
        public string? PautaId { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<Conteudo> Query() => new MyApp.QueryBuilder.Query<Conteudo>();
    }

    public class ConteudoVersao
    {
        public string? Id { get; set; }
        public string? IdentidadeId { get; set; }
        public string? PautaId { get; set; }
        public int? Numero { get; set; }
        public string? Hash { get; set; }
        public string? Estado { get; set; }
        public string? Snapshot { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }
        public int? OrigemRevisao { get; set; }

        public static MyApp.QueryBuilder.Query<ConteudoVersao> Query() => new MyApp.QueryBuilder.Query<ConteudoVersao>();
    }

    public class Material
    {
        public string? Id { get; set; }
        public string? IdentidadeId { get; set; }
        public string? VersaoId { get; set; }
        public string? StorageKey { get; set; }
        public string? Hash { get; set; }
        public string? Licenca { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<Material> Query() => new MyApp.QueryBuilder.Query<Material>();
    }

    public class Aprovacao
    {
        public string? Id { get; set; }
        public string? IdentidadeId { get; set; }
        public string? VersaoId { get; set; }
        public string? Hash { get; set; }
        public string? Destinos { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<Aprovacao> Query() => new MyApp.QueryBuilder.Query<Aprovacao>();
    }

    public class Publicacao
    {
        public string? Id { get; set; }
        public string? IdentidadeId { get; set; }
        public string? VersaoId { get; set; }
        public string? Hash { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<Publicacao> Query() => new MyApp.QueryBuilder.Query<Publicacao>();
    }

    public class PublicacaoDestino
    {
        public string? Id { get; set; }
        public string? IdentidadeId { get; set; }
        public string? VersaoId { get; set; }
        public string? CanalId { get; set; }
        public string? Estado { get; set; }
        public int? Tentativas { get; set; }
        public DateTime? ProximaTentativaUtc { get; set; }
        public string? ReciboExterno { get; set; }
        public string? UrlPublica { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }
        public string? CodigoErro { get; set; }
        public string? NaturezaFalha { get; set; }
        public bool? RetryPossivel { get; set; }

        public static MyApp.QueryBuilder.Query<PublicacaoDestino> Query() => new MyApp.QueryBuilder.Query<PublicacaoDestino>();
    }

    public class AuditoriaEditorial
    {
        public string? Id { get; set; }
        public string? IdentidadeId { get; set; }
        public string? Operacao { get; set; }
        public string? RegistroId { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }
        public string? Motivo { get; set; }

        public static MyApp.QueryBuilder.Query<AuditoriaEditorial> Query() => new MyApp.QueryBuilder.Query<AuditoriaEditorial>();
    }

    public class ReciboEntrada
    {
        public string? Id { get; set; }
        public string? IdentidadeId { get; set; }
        public string? Operacao { get; set; }
        public string? Hash { get; set; }
        public string? Resultado { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<ReciboEntrada> Query() => new MyApp.QueryBuilder.Query<ReciboEntrada>();
    }

    public class yFileUpload
    {
        public int? Id { get; set; }
        public string Type { get; set; }
        public int Status { get; set; }
        public string? FilePath { get; set; }
        public long? FileSize { get; set; }
        public string? EntityType { get; set; }
        public string? EntityId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<yFileUpload> Query() => new MyApp.QueryBuilder.Query<yFileUpload>();
    }

    public class ySaga
    {
        public int? Id { get; set; }
        public string CorrelationId { get; set; }
        public string Type { get; set; }
        public int Status { get; set; }
        public string? KeyCurrentStep { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? EntityType { get; set; }
        public string? EntityId { get; set; }
        public DateTime? NextExecutionAt { get; set; }
        public DateTime? LockedAt { get; set; }
        public string? LockedBy { get; set; }
        public string? RootOperationId { get; set; }
        public string? OperationId { get; set; }
        public string? ExecutionId { get; set; }
        public string? CausationId { get; set; }
        public string ProcessingScope { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }
        public string? DiagnosticSessionId { get; set; }
        public string? DiagnosticPolicyRevision { get; set; }
        public DateTime? DiagnosticStartedAtUtc { get; set; }

        public static MyApp.QueryBuilder.Query<ySaga> Query() => new MyApp.QueryBuilder.Query<ySaga>();
    }

    public class ySagaStep
    {
        public int? Id { get; set; }
        public int SagaId { get; set; }
        public ySaga ySaga { get; set; }
        public string StepKey { get; set; }
        public int IndexOrder { get; set; }
        public string CorrelationId { get; set; }
        public int Status { get; set; }
        public int ExecutionCount { get; set; }
        public DateTime? LastExecutionAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? ErrorMessage { get; set; }
        public string? Payload { get; set; }
        public int RetryCount { get; set; }
        public string? RootOperationId { get; set; }
        public string? OperationId { get; set; }
        public string? ExecutionId { get; set; }
        public string? CausationId { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }
        public string? FailureNature { get; set; }
        public string? FailureTransience { get; set; }
        public string? FailureOrigin { get; set; }
        public bool? FailureRetryable { get; set; }
        public string? FailureCode { get; set; }
        public string? DiagnosticSessionId { get; set; }
        public string? DiagnosticPolicyRevision { get; set; }
        public DateTime? DiagnosticStartedAtUtc { get; set; }

        public static MyApp.QueryBuilder.Query<ySagaStep> Query() => new MyApp.QueryBuilder.Query<ySagaStep>();
    }

    public class yOutbox
    {
        public int? Id { get; set; }
        public string? MessageId { get; set; }
        public string Type { get; set; }
        public string? EntityType { get; set; }
        public string? EntityId { get; set; }
        public string? CorrelationId { get; set; }
        public string Payload { get; set; }
        public int Status { get; set; }
        public int TransportType { get; set; }
        public string? TransportData { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public int RetryCount { get; set; }
        public string? LastError { get; set; }
        public DateTime? ProcessingAt { get; set; }
        public DateTime? NextAttemptAt { get; set; }
        public string? RootOperationId { get; set; }
        public string? OperationId { get; set; }
        public string? ExecutionId { get; set; }
        public string? CausationId { get; set; }
        public int? SagaId { get; set; }
        public ySaga ySaga { get; set; }
        public int? SagaStepId { get; set; }
        public ySagaStep ySagaStep { get; set; }
        public string ProcessingScope { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }
        public string? DiagnosticSessionId { get; set; }
        public string? DiagnosticPolicyRevision { get; set; }
        public DateTime? DiagnosticStartedAtUtc { get; set; }

        public static MyApp.QueryBuilder.Query<yOutbox> Query() => new MyApp.QueryBuilder.Query<yOutbox>();
    }

    public class yInbox
    {
        public int? Id { get; set; }
        public string? MessageId { get; set; }
        public string Type { get; set; }
        public string? EntityType { get; set; }
        public string? EntityId { get; set; }
        public string? CorrelationId { get; set; }
        public string Payload { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int RetryCount { get; set; }
        public string? LastError { get; set; }
        public DateTime? ProcessingAt { get; set; }
        public DateTime? NextAttemptAt { get; set; }
        public string? RootOperationId { get; set; }
        public string? OperationId { get; set; }
        public string? ExecutionId { get; set; }
        public string? CausationId { get; set; }
        public int? SagaId { get; set; }
        public ySaga ySaga { get; set; }
        public int? SagaStepId { get; set; }
        public ySagaStep ySagaStep { get; set; }
        public string ProcessingScope { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }
        public string? DiagnosticSessionId { get; set; }
        public string? DiagnosticPolicyRevision { get; set; }
        public DateTime? DiagnosticStartedAtUtc { get; set; }

        public static MyApp.QueryBuilder.Query<yInbox> Query() => new MyApp.QueryBuilder.Query<yInbox>();
    }

    public class yToken
    {
        public int? Id { get; set; }
        public string TokenHash { get; set; }
        public string? Description { get; set; }
        public string ConnectorKey { get; set; }
        public bool Active { get; set; }
        public DateTime? ValidUntil { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastUsedAt { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<yToken> Query() => new MyApp.QueryBuilder.Query<yToken>();
    }

    public class yTenantApplication
    {
        public int? Id { get; set; }
        public string ApplicationKey { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public DateTime ValidUntil { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<yTenantApplication> Query() => new MyApp.QueryBuilder.Query<yTenantApplication>();
    }

    public class yTenant
    {
        public int Id { get; set; }
        public string OperationalEntityId { get; set; }
        public string CnpjCpf { get; set; }
        public string Nome { get; set; }
        public int? UserId { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }

        public static MyApp.QueryBuilder.Query<yTenant> Query() => new MyApp.QueryBuilder.Query<yTenant>();
    }

    public class yUser
    {
        public int Id { get; set; }
        public string OperationalEntityId { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string? Senha { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }

        public static MyApp.QueryBuilder.Query<yUser> Query() => new MyApp.QueryBuilder.Query<yUser>();
    }

    public class yConfigArcteture
    {
        public int? Id { get; set; }
        public int? AuditTrackerActived { get; set; }
        public int? AuditCRUDActived { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<yConfigArcteture> Query() => new MyApp.QueryBuilder.Query<yConfigArcteture>();
    }

    public class yConfigNotification
    {
        public int? Id { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public string? EmailSmtpClient { get; set; }
        public int? EmailPort { get; set; }
        public string? EmailUserName { get; set; }
        public string? EmailPassword { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<yConfigNotification> Query() => new MyApp.QueryBuilder.Query<yConfigNotification>();
    }

    public class yPerfil
    {
        public int? Id { get; set; }
        public string Description { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<yPerfil> Query() => new MyApp.QueryBuilder.Query<yPerfil>();
    }

    public class yModule
    {
        public string? Id { get; set; }
        public string? Description { get; set; }

        public static MyApp.QueryBuilder.Query<yModule> Query() => new MyApp.QueryBuilder.Query<yModule>();
    }

    public class yTenantModule
    {
        public int? Id { get; set; }
        public string? ModuleId { get; set; }
        public yModule yModule { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public DateTime? ValidUntil { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<yTenantModule> Query() => new MyApp.QueryBuilder.Query<yTenantModule>();
    }

    public class yUserModule
    {
        public int? Id { get; set; }
        public string? ModuleId { get; set; }
        public yModule yModule { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public DateTime? ValidUntil { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<yUserModule> Query() => new MyApp.QueryBuilder.Query<yUserModule>();
    }

    public class yGrant
    {
        public string? Id { get; set; }
        public string? Description { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<yGrant> Query() => new MyApp.QueryBuilder.Query<yGrant>();
    }

    public class yPerfilGrant
    {
        public int? Id { get; set; }
        public int? PerfilId { get; set; }
        public yPerfil yPerfil { get; set; }
        public string? GrantId { get; set; }
        public yGrant yGrant { get; set; }
        public bool? CanGrant { get; set; }
        public bool? CanCreate { get; set; }
        public bool? CanRead { get; set; }
        public bool? CanUpdate { get; set; }
        public bool? CanDelete { get; set; }
        public DateTime? ValidUntil { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<yPerfilGrant> Query() => new MyApp.QueryBuilder.Query<yPerfilGrant>();
    }

    public class yUserGrant
    {
        public int? Id { get; set; }
        public int? PerfilId { get; set; }
        public yPerfil yPerfil { get; set; }
        public string? GrantId { get; set; }
        public yGrant yGrant { get; set; }
        public bool? CanGrant { get; set; }
        public bool? CanCreate { get; set; }
        public bool? CanRead { get; set; }
        public bool? CanUpdate { get; set; }
        public bool? CanDelete { get; set; }
        public DateTime? ValidUntil { get; set; }
        public int? TenantID { get; set; }
        public yTenant yTenant { get; set; }
        public bool? Deleted { get; set; }
        public DateTime? Changed { get; set; }
        public int? UserId { get; set; }
        public yUser yUser { get; set; }
        public string OperationalEntityId { get; set; }

        public static MyApp.QueryBuilder.Query<yUserGrant> Query() => new MyApp.QueryBuilder.Query<yUserGrant>();
    }

}
//Dominio.Schemas.CQRS.SourceCodeEntityInternalMigration