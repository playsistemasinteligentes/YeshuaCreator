// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeInfraestructureAPIEndpointsMigration
// </yeshua>

using Command.Patterns.Command;
using RepositoryInterfaces.Patterns.Command;
using Modules;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using System.Security.Claims;
using System.IO;
using System.Xml.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Text;
using Shared.Operational;
using Shared.ModuleTransport;
namespace API.Migrations
{
public static class Endpoints
{
private static readonly HashSet<string> YeshuaModuleIngressTypes = new(StringComparer.Ordinal)
{
    "CargaProntaParaEmissaoFiscal.v1",
};

public sealed record YeshuaModuleEventIngress(
    int TenantId,
    string MessageId,
    string Type,
    string EntityType,
    string EntityId,
    string CorrelationId,
    string Payload,
    string Source,
    string Transport,
    string? RootOperationId,
    string? OperationId,
    string? ExecutionId,
    string? CausationId, Dominio.Operational.DiagnosticRequest? Diagnostic = null);

public static void MapEndpoints(this WebApplication app)
{
app.MapYeshuaDiagnosticReadiness(requiresWorker: true);
app.MapGet("/yapi/operational/identity", ([FromServices] IRuntimeIdentityProvider identityProvider) =>
    Results.Ok(identityProvider.Current))
    .AllowAnonymous();

app.MapPut("/yapi/operational/logging-policy", ([FromServices] Yeshua.Generated.OperationalControl.OperationalLoggingPolicyState policyState, [FromBody] Yeshua.Generated.OperationalControl.OperationalLoggingPolicyUpdate update) =>
{
    try
    {
        return Results.Ok(policyState.ApplyLocal(update));
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
})
    .RequireAuthorization("OperationalAccess");

app.MapGet("/yapi/operational/catalog", ([FromServices] IRuntimeIdentityProvider identityProvider) =>
    Results.Ok(new
    {
        application = identityProvider.Current.Application,
        components = new[]
        {
            new { id = "Command", title = "Commands", description = "Execucao, falha e duracao dos commands." },
            new { id = "Saga", title = "Sagas", description = "Execucao e transicao dos steps de saga." },
            new { id = "RepositoryCounters", title = "Repositorios - contadores", description = "Contadores e tempos agregados de acesso a dados." },
            new { id = "RepositoryEvents", title = "Repositorios - eventos", description = "Eventos detalhados das operacoes de repositorio." },
            new { id = "ExternalCallEvents", title = "Chamadas externas", description = "Duracao e resultado de integracoes externas, sem conteudo sensivel." },
            new { id = "DomainTracker", title = "Rastreamento de dominio", description = "Alteracoes das entidades e campos selecionados." }
        },
        entities = new object[]
        {
            new
            {
                name = "CertificadoDigital",
                title = "Certificado Digital",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Apelido", title = "Apelido", classification = "Internal" },
                    new { name = "DocumentoTitular", title = "Documento Titular", classification = "Confidential" },
                    new { name = "StorageKey", title = "Arquivo", classification = "Internal" },
                    new { name = "Thumbprint", title = "Thumbprint", classification = "Internal" },
                    new { name = "ValidoDe", title = "Valido de", classification = "Internal" },
                    new { name = "ValidoAte", title = "Valido ate", classification = "Internal" },
                    new { name = "Ativo", title = "Ativo", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "SenhaStorageKey", title = "Senha no Storage", classification = "NeverCapture" },
                }
            },
            new
            {
                name = "ContingenciaFiscal",
                title = "Contingencia Fiscal",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "EmissaoFiscalTransporteId", title = "Emissao Fiscal", classification = "Internal" },
                    new { name = "EntradaFiscalContingenciaId", title = "Entrada Contingencia", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "CargaId", title = "Carga", classification = "Internal" },
                    new { name = "TipoSolicitante", title = "Tipo Solicitante", classification = "Internal" },
                    new { name = "Ambiente", title = "Ambiente", classification = "Internal" },
                    new { name = "EmitenteDocumento", title = "Emitente", classification = "Confidential" },
                    new { name = "TomadorDocumento", title = "Tomador", classification = "Confidential" },
                    new { name = "TransportadorDocumento", title = "Transportador", classification = "Confidential" },
                    new { name = "QuantidadeDocumentos", title = "Quantidade Documentos", classification = "Confidential" },
                    new { name = "QuantidadeCTe", title = "Quantidade CT-e", classification = "Internal" },
                    new { name = "QuantidadeMDFe", title = "Quantidade MDF-e", classification = "Internal" },
                    new { name = "ValorCarga", title = "Valor Carga", classification = "Internal" },
                    new { name = "PesoBruto", title = "Peso Bruto", classification = "Internal" },
                    new { name = "UltimaMensagem", title = "Ultima Mensagem", classification = "Internal" },
                    new { name = "CriadoEmUtc", title = "Criado em UTC", classification = "Internal" },
                    new { name = "AtualizadoEmUtc", title = "Atualizado em UTC", classification = "Internal" },
                    new { name = "ConcluidoEmUtc", title = "Concluido em UTC", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "CTeComplementoIcmsFiscal",
                title = "Complemento de ICMS CT-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "CTeSolicitacaoFiscalId", title = "Solicitacao CT-e", classification = "Internal" },
                    new { name = "ValorPrestacaoComplementar", title = "Valor Prestacao Complementar", classification = "Internal" },
                    new { name = "CST", title = "CST ICMS", classification = "Internal" },
                    new { name = "ValorBaseCalculo", title = "Base de Calculo ICMS", classification = "Internal" },
                    new { name = "AliquotaICMS", title = "Aliquota ICMS", classification = "Internal" },
                    new { name = "ValorICMS", title = "Valor ICMS", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "CTeDocumentoOriginario",
                title = "Documento Originario CT-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "CTeSolicitacaoFiscalId", title = "Solicitacao CT-e", classification = "Internal" },
                    new { name = "DocumentoFiscalOriginarioId", title = "Documento Originario", classification = "Confidential" },
                    new { name = "TipoDocumento", title = "Tipo Documento", classification = "Confidential" },
                    new { name = "ChaveAcesso", title = "Chave de Acesso", classification = "Internal" },
                    new { name = "Numero", title = "Numero", classification = "Internal" },
                    new { name = "Serie", title = "Serie", classification = "Internal" },
                    new { name = "EmitenteDocumento", title = "Emitente Documento", classification = "Confidential" },
                    new { name = "DestinatarioDocumento", title = "Destinatario Documento", classification = "Confidential" },
                    new { name = "ValorDocumento", title = "Valor Documento", classification = "Confidential" },
                    new { name = "PesoBruto", title = "Peso Bruto", classification = "Internal" },
                    new { name = "SnapshotJson", title = "Snapshot", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "CTeEntradaOficial",
                title = "Entrada Oficial CT-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "SourceApplication", title = "Aplicacao Origem", classification = "Internal" },
                    new { name = "SourceModule", title = "Modulo Origem", classification = "Internal" },
                    new { name = "SourceMessageId", title = "Mensagem Origem", classification = "Internal" },
                    new { name = "MessageType", title = "Tipo da Mensagem", classification = "Internal" },
                    new { name = "MessageVersion", title = "Versao da Mensagem", classification = "Internal" },
                    new { name = "ReceivedAtUtc", title = "Recebido em UTC", classification = "Internal" },
                    new { name = "PayloadHash", title = "Hash do Payload", classification = "Internal" },
                    new { name = "PayloadStorageKey", title = "Storage do Payload", classification = "Internal" },
                    new { name = "Status", title = "Status da Entrada", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "CTeParticipanteSnapshot",
                title = "Participante CT-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "CTeSolicitacaoFiscalId", title = "Solicitacao CT-e", classification = "Internal" },
                    new { name = "Papel", title = "Papel", classification = "Internal" },
                    new { name = "Documento", title = "Documento", classification = "Confidential" },
                    new { name = "Nome", title = "Nome", classification = "Confidential" },
                    new { name = "InscricaoEstadual", title = "Inscricao Estadual", classification = "Internal" },
                    new { name = "UF", title = "UF", classification = "Internal" },
                    new { name = "MunicipioCodigoIbge", title = "Municipio IBGE", classification = "Internal" },
                    new { name = "EnderecoJson", title = "Endereco", classification = "Confidential" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "CTeRomaneioConsolidado",
                title = "Romaneio Consolidado Para CT-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "EntradaOficialId", title = "Entrada Oficial", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "RomaneioId", title = "Romaneio", classification = "Internal" },
                    new { name = "CargaId", title = "Carga", classification = "Internal" },
                    new { name = "ConsolidadoEmUtc", title = "Consolidado em UTC", classification = "Internal" },
                    new { name = "UFInicio", title = "UF Inicio", classification = "Internal" },
                    new { name = "UFFim", title = "UF Fim", classification = "Internal" },
                    new { name = "MunicipioInicioCodigoIbge", title = "Municipio Inicio", classification = "Internal" },
                    new { name = "MunicipioFimCodigoIbge", title = "Municipio Fim", classification = "Internal" },
                    new { name = "EmitenteDocumento", title = "Emitente Documento", classification = "Confidential" },
                    new { name = "TomadorDocumento", title = "Tomador Documento", classification = "Confidential" },
                    new { name = "RotaSnapshotJson", title = "Snapshot da Rota", classification = "Internal" },
                    new { name = "CargaSnapshotJson", title = "Snapshot da Carga", classification = "Internal" },
                    new { name = "PreferenciasFiscaisJson", title = "Preferencias Fiscais", classification = "Internal" },
                    new { name = "Status", title = "Status do Romaneio", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "CTeSaidaMDFe",
                title = "Saida CT-e para MDF-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "CTeTentativaEmissaoId", title = "Tentativa CT-e", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "ChaveAcessoCTe", title = "Chave CT-e", classification = "Internal" },
                    new { name = "SnapshotHash", title = "Hash Snapshot", classification = "Internal" },
                    new { name = "OutboxMessageId", title = "Mensagem Outbox", classification = "Internal" },
                    new { name = "PublicadoEmUtc", title = "Publicado em UTC", classification = "Internal" },
                    new { name = "UltimoErro", title = "Ultimo Erro", classification = "Internal" },
                    new { name = "Status", title = "Status da Saida", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "CTeSolicitacaoFiscal",
                title = "Solicitacao Fiscal CT-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "EntradaOficialId", title = "Entrada Oficial", classification = "Internal" },
                    new { name = "RomaneioConsolidadoId", title = "Romaneio Consolidado", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "Ambiente", title = "Ambiente", classification = "Internal" },
                    new { name = "UFEmitente", title = "UF Emitente", classification = "Internal" },
                    new { name = "EmitenteDocumento", title = "Emitente Documento", classification = "Confidential" },
                    new { name = "ProdutoFiscal", title = "Produto Fiscal", classification = "Internal" },
                    new { name = "TipoCTe", title = "Tipo CT-e", classification = "Internal" },
                    new { name = "TipoServico", title = "Tipo Servico", classification = "Internal" },
                    new { name = "Modal", title = "Modal", classification = "Internal" },
                    new { name = "Globalizado", title = "Globalizado", classification = "Internal" },
                    new { name = "UFInicio", title = "UF Inicio", classification = "Internal" },
                    new { name = "UFFim", title = "UF Fim", classification = "Internal" },
                    new { name = "MunicipioInicioCodigoIbge", title = "Municipio Inicio", classification = "Internal" },
                    new { name = "MunicipioFimCodigoIbge", title = "Municipio Fim", classification = "Internal" },
                    new { name = "ValorServico", title = "Valor Servico", classification = "Internal" },
                    new { name = "ValorCarga", title = "Valor Carga", classification = "Internal" },
                    new { name = "PreferenciasManifestoJson", title = "Preferencias Manifesto", classification = "Internal" },
                    new { name = "Status", title = "Status da Solicitacao", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "CTeTentativaEmissao",
                title = "Tentativa de Emissao CT-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "CTeSolicitacaoFiscalId", title = "Solicitacao CT-e", classification = "Internal" },
                    new { name = "ChaveAcesso", title = "Chave de Acesso", classification = "Internal" },
                    new { name = "Numero", title = "Numero", classification = "Internal" },
                    new { name = "Serie", title = "Serie", classification = "Internal" },
                    new { name = "Tentativa", title = "Tentativa", classification = "Internal" },
                    new { name = "XmlAssinadoStorageKey", title = "XML Assinado", classification = "Internal" },
                    new { name = "XmlProcStorageKey", title = "procCTe", classification = "Internal" },
                    new { name = "XmlHash", title = "Hash XML", classification = "Internal" },
                    new { name = "CodigoRetorno", title = "cStat", classification = "Internal" },
                    new { name = "MensagemRetorno", title = "xMotivo", classification = "Internal" },
                    new { name = "ProtocoloAutorizacao", title = "Protocolo", classification = "Internal" },
                    new { name = "EnviadoEmUtc", title = "Enviado em UTC", classification = "Internal" },
                    new { name = "AutorizadoEmUtc", title = "Autorizado em UTC", classification = "Internal" },
                    new { name = "Status", title = "Status da Emissao", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "DocumentoFiscal",
                title = "Documento Fiscal",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "ProdutoFiscal", title = "Produto Fiscal", classification = "Internal" },
                    new { name = "ChaveAcesso", title = "Chave de Acesso", classification = "Internal" },
                    new { name = "Serie", title = "Serie", classification = "Internal" },
                    new { name = "Numero", title = "Numero", classification = "Internal" },
                    new { name = "Ambiente", title = "Ambiente", classification = "Internal" },
                    new { name = "UFEmitente", title = "UF Emitente", classification = "Internal" },
                    new { name = "EmitenteDocumento", title = "Emitente Documento", classification = "Confidential" },
                    new { name = "DestinatarioDocumento", title = "Destinatario Documento", classification = "Confidential" },
                    new { name = "XmlStorageKey", title = "XML", classification = "Internal" },
                    new { name = "XmlHash", title = "Hash XML", classification = "Internal" },
                    new { name = "ProtocoloAutorizacao", title = "Protocolo", classification = "Internal" },
                    new { name = "CodigoRetorno", title = "cStat", classification = "Internal" },
                    new { name = "MensagemRetorno", title = "xMotivo", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "DocumentoFiscalOriginario",
                title = "Documento Fiscal Originario",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "DocumentoFiscalId", title = "Documento Fiscal", classification = "Confidential" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "SourceApplication", title = "Aplicacao Origem", classification = "Internal" },
                    new { name = "SourceModule", title = "Modulo Origem", classification = "Internal" },
                    new { name = "SourceMessageId", title = "Mensagem Origem", classification = "Internal" },
                    new { name = "TipoDocumento", title = "Tipo Documento", classification = "Confidential" },
                    new { name = "ChaveAcesso", title = "Chave de Acesso", classification = "Internal" },
                    new { name = "Numero", title = "Numero", classification = "Internal" },
                    new { name = "Serie", title = "Serie", classification = "Internal" },
                    new { name = "EmitenteDocumento", title = "Emitente Documento", classification = "Confidential" },
                    new { name = "DestinatarioDocumento", title = "Destinatario Documento", classification = "Confidential" },
                    new { name = "ValorDocumento", title = "Valor Documento", classification = "Confidential" },
                    new { name = "PesoBruto", title = "Peso Bruto", classification = "Internal" },
                    new { name = "Volume", title = "Volume", classification = "Internal" },
                    new { name = "SnapshotJson", title = "Snapshot", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "EmissaoFiscalTransporte",
                title = "Emissao Fiscal Transporte",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "OrigemFluxo", title = "Origem do Fluxo", classification = "Internal" },
                    new { name = "CargaId", title = "Carga", classification = "Internal" },
                    new { name = "RomaneioId", title = "Romaneio", classification = "Internal" },
                    new { name = "Ambiente", title = "Ambiente", classification = "Internal" },
                    new { name = "EmitenteDocumento", title = "Emitente", classification = "Confidential" },
                    new { name = "TomadorDocumento", title = "Tomador", classification = "Confidential" },
                    new { name = "TransportadorDocumento", title = "Transportador", classification = "Confidential" },
                    new { name = "UFInicio", title = "UF Inicio", classification = "Internal" },
                    new { name = "UFFim", title = "UF Fim", classification = "Internal" },
                    new { name = "MunicipioInicioCodigoIbge", title = "Municipio Inicio", classification = "Internal" },
                    new { name = "MunicipioFimCodigoIbge", title = "Municipio Fim", classification = "Internal" },
                    new { name = "QuantidadeNFe", title = "Quantidade NF-e", classification = "Internal" },
                    new { name = "QuantidadeCTe", title = "Quantidade CT-e", classification = "Internal" },
                    new { name = "QuantidadeMDFe", title = "Quantidade MDF-e", classification = "Internal" },
                    new { name = "ValorCarga", title = "Valor Carga", classification = "Internal" },
                    new { name = "PesoBruto", title = "Peso Bruto", classification = "Internal" },
                    new { name = "Volume", title = "Volume", classification = "Internal" },
                    new { name = "UltimaMensagem", title = "Ultima Mensagem", classification = "Internal" },
                    new { name = "CriadoEmUtc", title = "Criado em UTC", classification = "Internal" },
                    new { name = "AtualizadoEmUtc", title = "Atualizado em UTC", classification = "Internal" },
                    new { name = "ConcluidoEmUtc", title = "Concluido em UTC", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "EmissaoFiscalTransporteDocumento",
                title = "Documento da Emissao Fiscal",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "EmissaoFiscalTransporteId", title = "Emissao Fiscal", classification = "Internal" },
                    new { name = "DocumentoFiscalId", title = "Documento Fiscal", classification = "Confidential" },
                    new { name = "DocumentoFiscalOriginarioId", title = "Documento Originario", classification = "Confidential" },
                    new { name = "NFeProdutoSnapshotId", title = "NF-e Produto", classification = "Internal" },
                    new { name = "ProdutoFiscal", title = "Produto Fiscal", classification = "Internal" },
                    new { name = "Papel", title = "Papel", classification = "Internal" },
                    new { name = "TipoEvento", title = "Tipo Evento", classification = "Internal" },
                    new { name = "ChaveAcesso", title = "Chave de Acesso", classification = "Internal" },
                    new { name = "XmlStorageKey", title = "XML", classification = "Internal" },
                    new { name = "PdfStorageKey", title = "PDF", classification = "Internal" },
                    new { name = "Protocolo", title = "Protocolo", classification = "Internal" },
                    new { name = "CodigoRetorno", title = "cStat", classification = "Internal" },
                    new { name = "MensagemRetorno", title = "xMotivo", classification = "Internal" },
                    new { name = "CriadoEmUtc", title = "Criado em UTC", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "EntradaFiscalContingencia",
                title = "Entrada Fiscal Contingencia",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "CargaId", title = "Carga", classification = "Internal" },
                    new { name = "TipoSolicitante", title = "Tipo Solicitante", classification = "Internal" },
                    new { name = "Ambiente", title = "Ambiente", classification = "Internal" },
                    new { name = "SourceApplication", title = "Aplicacao Origem", classification = "Internal" },
                    new { name = "SourceModule", title = "Modulo Origem", classification = "Internal" },
                    new { name = "SourceMessageId", title = "Mensagem Origem", classification = "Internal" },
                    new { name = "EmitenteFiscalDocumento", title = "Emitente Fiscal", classification = "Confidential" },
                    new { name = "TomadorDocumento", title = "Tomador", classification = "Confidential" },
                    new { name = "TransportadorDocumento", title = "Transportador", classification = "Confidential" },
                    new { name = "RemetenteDocumento", title = "Remetente", classification = "Confidential" },
                    new { name = "DestinatarioDocumento", title = "Destinatario", classification = "Confidential" },
                    new { name = "UFInicio", title = "UF Inicio", classification = "Internal" },
                    new { name = "UFFim", title = "UF Fim", classification = "Internal" },
                    new { name = "MunicipioInicioCodigoIbge", title = "Municipio Inicio", classification = "Internal" },
                    new { name = "MunicipioFimCodigoIbge", title = "Municipio Fim", classification = "Internal" },
                    new { name = "RNTRC", title = "RNTRC", classification = "Internal" },
                    new { name = "PlacaVeiculo", title = "Placa Veiculo", classification = "Confidential" },
                    new { name = "UFVeiculo", title = "UF Veiculo", classification = "Internal" },
                    new { name = "CondutorDocumento", title = "CPF Condutor", classification = "Confidential" },
                    new { name = "CondutorNome", title = "Nome Condutor", classification = "Confidential" },
                    new { name = "QuantidadeDocumentos", title = "Quantidade Documentos", classification = "Confidential" },
                    new { name = "ValorCarga", title = "Valor Carga", classification = "Internal" },
                    new { name = "PesoBruto", title = "Peso Bruto", classification = "Internal" },
                    new { name = "Volume", title = "Volume", classification = "Internal" },
                    new { name = "PendenciasJson", title = "Pendencias", classification = "Internal" },
                    new { name = "SnapshotJson", title = "Snapshot", classification = "Internal" },
                    new { name = "EmissaoFiscalCorrelationId", title = "CorrelationId Emissao Fiscal", classification = "Internal" },
                    new { name = "EmissaoFiscalSagaId", title = "Saga Emissao Fiscal", classification = "Internal" },
                    new { name = "CriadoEmUtc", title = "Criado em UTC", classification = "Internal" },
                    new { name = "AtualizadoEmUtc", title = "Atualizado em UTC", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "CertificadoDigitalId", title = "Certificado Digital", classification = "Internal" },
                }
            },
            new
            {
                name = "MDFe",
                title = "MDF-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "ChaveAcesso", title = "Chave de Acesso", classification = "Internal" },
                    new { name = "Serie", title = "Serie", classification = "Internal" },
                    new { name = "Numero", title = "Numero", classification = "Internal" },
                    new { name = "UfCarregamento", title = "UF de Carregamento", classification = "Internal" },
                    new { name = "UfDescarregamento", title = "UF de Descarregamento", classification = "Internal" },
                    new { name = "PlacaVeiculo", title = "Placa do Veiculo", classification = "Confidential" },
                    new { name = "EmitidoEm", title = "Emitido em", classification = "Internal" },
                    new { name = "AutorizadoEm", title = "Autorizado em", classification = "Internal" },
                    new { name = "IniciadoEm", title = "Inicio do Transporte", classification = "Internal" },
                    new { name = "EncerradoEm", title = "Encerrado em", classification = "Internal" },
                    new { name = "CanceladoEm", title = "Cancelado em", classification = "Internal" },
                    new { name = "Situacao", title = "Situacao do MDF-e", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "MDFeCondutor",
                title = "Condutor MDF-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "MDFeSolicitacaoFiscalId", title = "Solicitacao MDF-e", classification = "Internal" },
                    new { name = "Nome", title = "Nome", classification = "Confidential" },
                    new { name = "Documento", title = "Documento", classification = "Confidential" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "MDFeDocumentoOriginario",
                title = "Documento Originario MDF-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "MDFeSolicitacaoFiscalId", title = "Solicitacao MDF-e", classification = "Internal" },
                    new { name = "DocumentoFiscalOriginarioId", title = "Documento Originario", classification = "Confidential" },
                    new { name = "TipoDocumento", title = "Tipo Documento", classification = "Confidential" },
                    new { name = "ChaveAcesso", title = "Chave de Acesso", classification = "Internal" },
                    new { name = "SnapshotJson", title = "Snapshot", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "MDFeEncerramento",
                title = "Encerramento MDF-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "MDFeId", title = "MDF-e", classification = "Internal" },
                    new { name = "ChaveAcesso", title = "Chave de Acesso", classification = "Internal" },
                    new { name = "UfCarregamento", title = "UF de Carregamento", classification = "Internal" },
                    new { name = "UfDescarregamento", title = "UF de Descarregamento", classification = "Internal" },
                    new { name = "PlacaVeiculo", title = "Placa do Veiculo", classification = "Confidential" },
                    new { name = "SolicitadoEm", title = "Solicitado em", classification = "Internal" },
                    new { name = "AutorizadoEm", title = "Autorizado em", classification = "Internal" },
                    new { name = "Protocolo", title = "Protocolo SEFAZ", classification = "Internal" },
                    new { name = "CodigoRetorno", title = "Codigo de Retorno", classification = "Internal" },
                    new { name = "MensagemRetorno", title = "Mensagem de Retorno", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "MDFePercurso",
                title = "Percurso MDF-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "MDFeSolicitacaoFiscalId", title = "Solicitacao MDF-e", classification = "Internal" },
                    new { name = "UF", title = "UF", classification = "Internal" },
                    new { name = "Ordem", title = "Ordem", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "MDFeSolicitacaoFiscal",
                title = "Solicitacao Fiscal MDF-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "CargaId", title = "Carga", classification = "Internal" },
                    new { name = "Ambiente", title = "Ambiente", classification = "Internal" },
                    new { name = "UFCarregamento", title = "UF de Carregamento", classification = "Internal" },
                    new { name = "UFDescarregamento", title = "UF de Descarregamento", classification = "Internal" },
                    new { name = "PlacaVeiculo", title = "Placa do Veiculo", classification = "Confidential" },
                    new { name = "CondutorDocumento", title = "Documento do Condutor", classification = "Confidential" },
                    new { name = "DocumentosOriginariosJson", title = "Documentos Originarios", classification = "Confidential" },
                    new { name = "TransporteSnapshotJson", title = "Snapshot Transporte", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "MDFeTentativaEmissao",
                title = "Tentativa de Emissao MDF-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "MDFeSolicitacaoFiscalId", title = "Solicitacao MDF-e", classification = "Internal" },
                    new { name = "ChaveAcesso", title = "Chave de Acesso", classification = "Internal" },
                    new { name = "Numero", title = "Numero", classification = "Internal" },
                    new { name = "Serie", title = "Serie", classification = "Internal" },
                    new { name = "Tentativa", title = "Tentativa", classification = "Internal" },
                    new { name = "XmlAssinadoStorageKey", title = "XML Assinado", classification = "Internal" },
                    new { name = "XmlProcStorageKey", title = "procMDFe", classification = "Internal" },
                    new { name = "XmlHash", title = "Hash XML", classification = "Internal" },
                    new { name = "CodigoRetorno", title = "cStat", classification = "Internal" },
                    new { name = "MensagemRetorno", title = "xMotivo", classification = "Internal" },
                    new { name = "ProtocoloAutorizacao", title = "Protocolo", classification = "Internal" },
                    new { name = "EnviadoEmUtc", title = "Enviado em UTC", classification = "Internal" },
                    new { name = "AutorizadoEmUtc", title = "Autorizado em UTC", classification = "Internal" },
                    new { name = "Status", title = "Status da Emissao", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "MDFeVeiculo",
                title = "Veiculo MDF-e",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "MDFeSolicitacaoFiscalId", title = "Solicitacao MDF-e", classification = "Internal" },
                    new { name = "Placa", title = "Placa", classification = "Confidential" },
                    new { name = "Renavam", title = "Renavam", classification = "Internal" },
                    new { name = "Tara", title = "Tara", classification = "Internal" },
                    new { name = "CapacidadeKg", title = "Capacidade KG", classification = "Internal" },
                    new { name = "CapacidadeM3", title = "Capacidade M3", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "NFeProdutoSnapshot",
                title = "NF-e de Produto",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "DocumentoFiscalOriginarioId", title = "Documento Originario", classification = "Confidential" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "CargaId", title = "Carga", classification = "Internal" },
                    new { name = "PedidoId", title = "Pedido", classification = "Internal" },
                    new { name = "ChaveAcesso", title = "Chave de Acesso", classification = "Internal" },
                    new { name = "EmitenteDocumento", title = "Emitente Documento", classification = "Confidential" },
                    new { name = "DestinatarioDocumento", title = "Destinatario Documento", classification = "Confidential" },
                    new { name = "UFOrigem", title = "UF Origem", classification = "Internal" },
                    new { name = "UFDestino", title = "UF Destino", classification = "Internal" },
                    new { name = "MunicipioOrigemCodigoIbge", title = "Municipio Origem", classification = "Internal" },
                    new { name = "MunicipioDestinoCodigoIbge", title = "Municipio Destino", classification = "Internal" },
                    new { name = "ValorDocumento", title = "Valor Documento", classification = "Confidential" },
                    new { name = "PesoBruto", title = "Peso Bruto", classification = "Internal" },
                    new { name = "Volume", title = "Volume", classification = "Internal" },
                    new { name = "XmlStorageKey", title = "XML", classification = "Internal" },
                    new { name = "SnapshotJson", title = "Snapshot", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "SefazEndpoint",
                title = "Endpoint SEFAZ",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "ProdutoFiscal", title = "Produto Fiscal", classification = "Internal" },
                    new { name = "UF", title = "UF", classification = "Internal" },
                    new { name = "Ambiente", title = "Ambiente", classification = "Internal" },
                    new { name = "Servico", title = "Servico", classification = "Internal" },
                    new { name = "Versao", title = "Versao", classification = "Internal" },
                    new { name = "Url", title = "URL", classification = "Internal" },
                    new { name = "Ativo", title = "Ativo", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yConfigArcteture",
                title = "yConfigArcteture",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "AuditTrackerActived", title = "AuditTrackerActived", classification = "Internal" },
                    new { name = "AuditCRUDActived", title = "AuditCRUDActived", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yConfigNotification",
                title = "yConfigNotification",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "EmailSmtpClient", title = "EmailSmtpClient", classification = "Confidential" },
                    new { name = "EmailPort", title = "EmailPort", classification = "Confidential" },
                    new { name = "EmailUserName", title = "EmailUserName", classification = "Confidential" },
                    new { name = "EmailPassword", title = "EmailPassword", classification = "NeverCapture" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yFileUpload",
                title = "yFileUpload",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Type", title = "Tipo do Arquivo", classification = "Internal" },
                    new { name = "Status", title = "Status do Upload", classification = "Internal" },
                    new { name = "FilePath", title = "Caminho do Arquivo", classification = "Internal" },
                    new { name = "FileSize", title = "Tamanho do Arquivo", classification = "Internal" },
                    new { name = "EntityType", title = "Entity Type", classification = "Internal" },
                    new { name = "EntityId", title = "Entity Id", classification = "Internal" },
                    new { name = "CreatedAt", title = "Criado em", classification = "Internal" },
                    new { name = "CompletedAt", title = "Finalizado em", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yGrant",
                title = "yGrant",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Description", title = "Descrição", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yInbox",
                title = "yInbox",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "MessageId", title = "Message Id", classification = "Internal" },
                    new { name = "Type", title = "Tipo da Mensagem", classification = "Internal" },
                    new { name = "EntityType", title = "Entity Type", classification = "Internal" },
                    new { name = "EntityId", title = "Entity Id", classification = "Internal" },
                    new { name = "CorrelationId", title = "Correlation Id", classification = "Internal" },
                    new { name = "Payload", title = "Payload", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "CreatedAt", title = "Criado em", classification = "Internal" },
                    new { name = "RetryCount", title = "Tentativas", classification = "Internal" },
                    new { name = "LastError", title = "Último Erro", classification = "Internal" },
                    new { name = "ProcessingAt", title = "Processando em", classification = "Internal" },
                    new { name = "NextAttemptAt", title = "Próxima tentativa", classification = "Internal" },
                    new { name = "RootOperationId", title = "Operacao raiz", classification = "Internal" },
                    new { name = "OperationId", title = "Operacao logica", classification = "Internal" },
                    new { name = "ExecutionId", title = "Tentativa de execucao", classification = "Internal" },
                    new { name = "CausationId", title = "Execucao causadora", classification = "Internal" },
                    new { name = "SagaId", title = "SagaId", classification = "Internal" },
                    new { name = "SagaStepId", title = "SagaStepId", classification = "Internal" },
                    new { name = "ProcessingScope", title = "Escopo de processamento", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "DiagnosticSessionId", title = "Sessao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticPolicyRevision", title = "Revisao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticStartedAtUtc", title = "Inicio da cadeia diagnostica", classification = "Internal" },
                }
            },
            new
            {
                name = "yModule",
                title = "yModule",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Description", title = "Descrição", classification = "Internal" },
                }
            },
            new
            {
                name = "yOutbox",
                title = "yOutbox",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "MessageId", title = "Message Id", classification = "Internal" },
                    new { name = "Type", title = "Tipo da Mensagem", classification = "Internal" },
                    new { name = "EntityType", title = "Entity Type", classification = "Internal" },
                    new { name = "EntityId", title = "Entity Id", classification = "Internal" },
                    new { name = "CorrelationId", title = "Correlation Id", classification = "Internal" },
                    new { name = "Payload", title = "Payload", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "TransportType", title = "Tipo de Transporte", classification = "Internal" },
                    new { name = "TransportData", title = "Dados do transporte", classification = "Internal" },
                    new { name = "CreatedAt", title = "Criado em", classification = "Internal" },
                    new { name = "SentAt", title = "Enviado em", classification = "Internal" },
                    new { name = "RetryCount", title = "Tentativas", classification = "Internal" },
                    new { name = "LastError", title = "Último Erro", classification = "Internal" },
                    new { name = "ProcessingAt", title = "Processando em", classification = "Internal" },
                    new { name = "NextAttemptAt", title = "Próxima tentativa", classification = "Internal" },
                    new { name = "RootOperationId", title = "Operacao raiz", classification = "Internal" },
                    new { name = "OperationId", title = "Operacao logica", classification = "Internal" },
                    new { name = "ExecutionId", title = "Tentativa de execucao", classification = "Internal" },
                    new { name = "CausationId", title = "Execucao causadora", classification = "Internal" },
                    new { name = "SagaId", title = "SagaId", classification = "Internal" },
                    new { name = "SagaStepId", title = "SagaStepId", classification = "Internal" },
                    new { name = "ProcessingScope", title = "Escopo de processamento", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "DiagnosticSessionId", title = "Sessao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticPolicyRevision", title = "Revisao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticStartedAtUtc", title = "Inicio da cadeia diagnostica", classification = "Internal" },
                }
            },
            new
            {
                name = "yPerfil",
                title = "yPerfil",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "Description", title = "Descrição", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yPerfilGrant",
                title = "yPerfilGrant",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "PerfilId", title = "ID Perfil", classification = "Internal" },
                    new { name = "GrantId", title = "ID Permição", classification = "Internal" },
                    new { name = "CanGrant", title = "Permite acessar", classification = "Internal" },
                    new { name = "CanCreate", title = "Permite Criar", classification = "Internal" },
                    new { name = "CanRead", title = "Permite Ler", classification = "Internal" },
                    new { name = "CanUpdate", title = "Permite Atualizar", classification = "Internal" },
                    new { name = "CanDelete", title = "Permite Deletar", classification = "Internal" },
                    new { name = "ValidUntil", title = "Valido ate", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "ySaga",
                title = "ySaga",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "Type", title = "Type", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "KeyCurrentStep", title = "Key Step Atual", classification = "Internal" },
                    new { name = "CreatedAt", title = "Criado em", classification = "Internal" },
                    new { name = "CompletedAt", title = "Finalizado em", classification = "Internal" },
                    new { name = "EntityType", title = "Entity Type", classification = "Internal" },
                    new { name = "EntityId", title = "Entity Id", classification = "Internal" },
                    new { name = "NextExecutionAt", title = "Proxima execucao", classification = "Internal" },
                    new { name = "LockedAt", title = "LockedAt", classification = "Internal" },
                    new { name = "LockedBy", title = "LockedBy", classification = "Internal" },
                    new { name = "RootOperationId", title = "Operacao raiz", classification = "Internal" },
                    new { name = "OperationId", title = "Operacao logica", classification = "Internal" },
                    new { name = "ExecutionId", title = "Tentativa de execucao", classification = "Internal" },
                    new { name = "CausationId", title = "Execucao causadora", classification = "Internal" },
                    new { name = "ProcessingScope", title = "Escopo de processamento", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "DiagnosticSessionId", title = "Sessao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticPolicyRevision", title = "Revisao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticStartedAtUtc", title = "Inicio da cadeia diagnostica", classification = "Internal" },
                }
            },
            new
            {
                name = "ySagaStep",
                title = "ySagaStep",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "SagaId", title = "Saga", classification = "Internal" },
                    new { name = "StepKey", title = "Step Key", classification = "Internal" },
                    new { name = "IndexOrder", title = "Index Order", classification = "Internal" },
                    new { name = "CorrelationId", title = "CorrelationId", classification = "Internal" },
                    new { name = "Status", title = "Status", classification = "Internal" },
                    new { name = "ExecutionCount", title = "Execuções", classification = "Internal" },
                    new { name = "LastExecutionAt", title = "Última Execução", classification = "Internal" },
                    new { name = "CompletedAt", title = "Finalizado em", classification = "Internal" },
                    new { name = "ErrorMessage", title = "Erro", classification = "Internal" },
                    new { name = "Payload", title = "Payload", classification = "Internal" },
                    new { name = "RetryCount", title = "Tentativas", classification = "Internal" },
                    new { name = "RootOperationId", title = "Operacao raiz", classification = "Internal" },
                    new { name = "OperationId", title = "Operacao logica", classification = "Internal" },
                    new { name = "ExecutionId", title = "Tentativa de execucao", classification = "Internal" },
                    new { name = "CausationId", title = "Execucao causadora", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "FailureNature", title = "Natureza da falha", classification = "Internal" },
                    new { name = "FailureTransience", title = "Transitoriedade da falha", classification = "Internal" },
                    new { name = "FailureOrigin", title = "Origem da falha", classification = "Internal" },
                    new { name = "FailureRetryable", title = "Falha permite retry", classification = "Internal" },
                    new { name = "FailureCode", title = "Codigo estavel da falha", classification = "Internal" },
                    new { name = "DiagnosticSessionId", title = "Sessao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticPolicyRevision", title = "Revisao diagnostica", classification = "Internal" },
                    new { name = "DiagnosticStartedAtUtc", title = "Inicio da cadeia diagnostica", classification = "Internal" },
                }
            },
            new
            {
                name = "yTenant",
                title = "yTenant",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "CnpjCpf", title = "Cnpj/Cpf", classification = "Confidential" },
                    new { name = "Nome", title = "Nome", classification = "Confidential" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                }
            },
            new
            {
                name = "yTenantApplication",
                title = "Aplicativos autorizados do tenant",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "ApplicationKey", title = "Aplicativo", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "ValidUntil", title = "Valido ate", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yTenantModule",
                title = "yTenantModule",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "ModuleId", title = "ID Modulo", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "ValidUntil", title = "Valido ate", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yToken",
                title = "yToken",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "TokenHash", title = "Hash do Token", classification = "NeverCapture" },
                    new { name = "Description", title = "Descricao", classification = "Internal" },
                    new { name = "ConnectorKey", title = "Conector", classification = "Internal" },
                    new { name = "Active", title = "Ativo", classification = "Internal" },
                    new { name = "ValidUntil", title = "Valido ate", classification = "Internal" },
                    new { name = "CreatedAt", title = "Criado em", classification = "Internal" },
                    new { name = "LastUsedAt", title = "Ultimo uso", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yUser",
                title = "yUser",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                    new { name = "Nome", title = "Nome Usuario", classification = "Confidential" },
                    new { name = "Email", title = "Email", classification = "Confidential" },
                    new { name = "Senha", title = "Senha", classification = "NeverCapture" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                }
            },
            new
            {
                name = "yUserGrant",
                title = "yUserGrant",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "PerfilId", title = "ID Perfil", classification = "Internal" },
                    new { name = "GrantId", title = "ID Permição", classification = "Internal" },
                    new { name = "CanGrant", title = "Permite acessar", classification = "Internal" },
                    new { name = "CanCreate", title = "Permite Criar", classification = "Internal" },
                    new { name = "CanRead", title = "Permite Ler", classification = "Internal" },
                    new { name = "CanUpdate", title = "Permite Atualizar", classification = "Internal" },
                    new { name = "CanDelete", title = "Permite Deletar", classification = "Internal" },
                    new { name = "ValidUntil", title = "Valido ate", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
            new
            {
                name = "yUserModule",
                title = "yUserModule",
                fields = new[]
                {
                    new { name = "Id", title = "ID", classification = "Internal" },
                    new { name = "ModuleId", title = "ID Modulo", classification = "Internal" },
                    new { name = "UserId", title = "User ID", classification = "Internal" },
                    new { name = "ValidUntil", title = "Valido ate", classification = "Internal" },
                    new { name = "TenantID", title = "TenantID", classification = "Internal" },
                    new { name = "Deleted", title = "Deleted", classification = "Internal" },
                    new { name = "Changed", title = "Changed", classification = "Internal" },
                    new { name = "OperationalEntityId", title = "Identificador operacional", classification = "Internal" },
                }
            },
        }
    }))
    .RequireAuthorization();

app.MapGet("/yapi/operational/users", async ([FromServices] Command.Receivers.Read.yUserReadReceiver receiver, [FromQuery] string? search) =>
{
    var value = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
    var command = new Command.Read.yUserReadCommand
    {
        Nome = value is not null && !value.Contains('@') ? value : null,
        Email = value is not null && value.Contains('@') ? value : null,
        Paginacao = new Pagination(1, 25)
    };
    var result = await receiver.ExecuteAsync(command);
    if (result.StatusCode is < 200 or >= 300)
        return Results.BadRequest(new { error = result.Message });
    return Results.Ok(result.Data.Items.Select(user => new
    {
        id = user.id,
        name = user.nome,
        email = user.email,
        tenantId = user.tenantid
    }));
})
    .RequireAuthorization();

app.MapGet("/yapi/operational/telemetry", ([FromServices] Dominio.Interfaces.ILogger logger) =>
    Results.Ok(logger.Snapshot()))
    .AllowAnonymous();

app.MapGet("/yapi/operational/logging-policy", ([FromServices] Yeshua.Generated.OperationalControl.IOperationalLoggingPolicyAccessor policyAccessor, HttpContext http) =>
    Results.Ok(policyAccessor.ForSynchronization(DiagnosticWorkerReadiness.IsVerifiedWorkerRequest(http))))
    .AllowAnonymous();

app.MapGet("/yapi/health/live", ([FromServices] IRuntimeIdentityProvider identityProvider) =>
    Results.Ok(new
    {
        Status = "Healthy",
        Check = "Liveness",
        Identity = identityProvider.Current,
        ObservedAtUtc = DateTimeOffset.UtcNow
    }))
    .AllowAnonymous();

app.MapGet("/yapi/health/ready", ([FromServices] IRuntimeIdentityProvider identityProvider) =>
    Results.Ok(new
    {
        Status = "Ready",
        Check = "Readiness",
        Dependencies = "NotEvaluated",
        Identity = identityProvider.Current,
        ObservedAtUtc = DateTimeOffset.UtcNow
    }))
    .AllowAnonymous();

app.MapPost("/yapi/Fiscal/Inbox/YeshuaModuleEvent", async (
    HttpContext httpContext,
    [FromServices] Shared.ModuleTransport.IYeshuaModuleRequestAuthenticator authenticator,
    [FromServices] IRepository.Read.IyTenantReadRepository tenantRepository,
    [FromServices] IRepository.Read.IyUserReadRepository userRepository,
    [FromServices] Command.Patterns.OutBox.OutboxService outboxService,
    [FromServices] RepositoryInterfaces.Patterns.UnitOfWork.IUnitOfWork unitOfWork,
    [FromServices] Aplication.Interfaces.Services.IExecutionContext executionContext) =>
{
    using var reader = new StreamReader(httpContext.Request.Body, Encoding.UTF8, false, leaveOpen: true);
    var requestBody = await reader.ReadToEndAsync(httpContext.RequestAborted);
    var sourceModule = httpContext.Request.Headers[YeshuaModuleAuthenticationHeaders.SourceModule].ToString();
    var headerMessageId = httpContext.Request.Headers[YeshuaModuleAuthenticationHeaders.MessageId].ToString();
    var timestamp = httpContext.Request.Headers[YeshuaModuleAuthenticationHeaders.Timestamp].ToString();
    var signature = httpContext.Request.Headers[YeshuaModuleAuthenticationHeaders.Signature].ToString();
    var pathAndQuery = $"{httpContext.Request.PathBase}{httpContext.Request.Path}{httpContext.Request.QueryString}";
    var authentication = authenticator.Authenticate(
        httpContext.Request.Method,
        pathAndQuery,
        sourceModule,
        headerMessageId,
        timestamp,
        signature,
        requestBody);
    if (!authentication.Succeeded)
        return authentication.ErrorCode == "ModuleAuthenticationNotConfigured"
            ? Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: authentication.ErrorCode)
            : Results.Unauthorized();

    YeshuaModuleEventIngress? envelope;
    try
    {
        envelope = JsonSerializer.Deserialize<YeshuaModuleEventIngress>(
            requestBody,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
    catch (JsonException)
    {
        return Results.BadRequest(new { Error = "YeshuaModuleEvent envelope must be valid JSON." });
    }

    if (envelope is null || envelope.TenantId <= 0 || string.IsNullOrWhiteSpace(envelope.MessageId))
        return Results.BadRequest(new { Error = "TenantId and MessageId are required." });
    if (!string.Equals(headerMessageId, envelope.MessageId, StringComparison.Ordinal))
        return Results.Unauthorized();
    if (string.IsNullOrWhiteSpace(envelope.Type) || !YeshuaModuleIngressTypes.Contains(envelope.Type))
        return Results.BadRequest(new { Error = "YeshuaModuleEvent contract is not declared by the target module." });

    if (!tenantRepository.ExistsById(envelope.TenantId, true))
        return Results.Conflict(new { Error = "TenantNotProvisioned", envelope.TenantId });
    if (authenticator.TechnicalUserId <= 0)
        return Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "ModuleTechnicalUserNotConfigured");
    if (!userRepository.ExistsById(authenticator.TechnicalUserId, true))
        return Results.Conflict(new { Error = "ModuleTechnicalUserNotProvisioned", UserId = authenticator.TechnicalUserId });

    executionContext.SetTenantId(envelope.TenantId);
    executionContext.SetUserId(authenticator.TechnicalUserId);
    var parentIdentity = new Dominio.Operational.OperationalExecutionIdentity(
        envelope.RootOperationId,
        envelope.OperationId,
        envelope.ExecutionId,
        envelope.CausationId, envelope.Diagnostic);
    using var executionScope = string.IsNullOrWhiteSpace(parentIdentity.RootOperationId)
        ? executionContext.BeginOperationalExecution("Inbox.YeshuaModuleEvent")
        : executionContext.BeginOperationalExecution(parentIdentity, "Inbox.YeshuaModuleEvent");

    JsonElement payload;
    try
    {
        using var payloadDocument = JsonDocument.Parse(envelope.Payload);
        payload = payloadDocument.RootElement.Clone();
    }
    catch (JsonException)
    {
        return Results.BadRequest(new { Error = "YeshuaModuleEvent payload must be valid JSON." });
    }

    var messageId = envelope.MessageId;
    unitOfWork.BeginTran();
    try
    {
        outboxService.AddInboxEvent(
            envelope.Type,
            payload,
            envelope.EntityType,
            envelope.EntityId,
            messageId,
            envelope.CorrelationId);
        unitOfWork.Commit();
    }
    catch
    {
        unitOfWork.Rollback();
        throw;
    }

    return Results.Accepted("/yapi/Fiscal/Inbox/YeshuaModuleEvent/" + messageId, new
    {
        MessageId = messageId,
        envelope.Type,
        Accepted = true
    });
}).AllowAnonymous();

app.MapPost("/yapi/DocumentoFiscal/PostDocumentoFiscal", async ([FromServices] Command.Receivers.Write.InsertDocumentoFiscalReceiver receiver, [FromBody] Command.Write.DocumentoFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.DocumentoFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.DocumentoFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/DocumentoFiscalOriginario/PostDocumentoFiscalOriginario", async ([FromServices] Command.Receivers.Write.InsertDocumentoFiscalOriginarioReceiver receiver, [FromBody] Command.Write.DocumentoFiscalOriginarioCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.DocumentoFiscalOriginarioEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.DocumentoFiscalOriginarioEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/NFeProdutoSnapshot/PostNFeProdutoSnapshot", async ([FromServices] Command.Receivers.Write.InsertNFeProdutoSnapshotReceiver receiver, [FromBody] Command.Write.NFeProdutoSnapshotCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.NFeProdutoSnapshotEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.NFeProdutoSnapshotEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeEntradaOficial/PostCTeEntradaOficial", async ([FromServices] Command.Receivers.Write.InsertCTeEntradaOficialReceiver receiver, [FromBody] Command.Write.CTeEntradaOficialCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeEntradaOficialEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeEntradaOficialEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeRomaneioConsolidado/PostCTeRomaneioConsolidado", async ([FromServices] Command.Receivers.Write.InsertCTeRomaneioConsolidadoReceiver receiver, [FromBody] Command.Write.CTeRomaneioConsolidadoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeRomaneioConsolidadoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeRomaneioConsolidadoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeSolicitacaoFiscal/PostCTeSolicitacaoFiscal", async ([FromServices] Command.Receivers.Write.InsertCTeSolicitacaoFiscalReceiver receiver, [FromBody] Command.Write.CTeSolicitacaoFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeSolicitacaoFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeSolicitacaoFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeDocumentoOriginario/PostCTeDocumentoOriginario", async ([FromServices] Command.Receivers.Write.InsertCTeDocumentoOriginarioReceiver receiver, [FromBody] Command.Write.CTeDocumentoOriginarioCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeDocumentoOriginarioEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeDocumentoOriginarioEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeComplementoIcmsFiscal/PostCTeComplementoIcmsFiscal", async ([FromServices] Command.Receivers.Write.InsertCTeComplementoIcmsFiscalReceiver receiver, [FromBody] Command.Write.CTeComplementoIcmsFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeComplementoIcmsFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeComplementoIcmsFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeParticipanteSnapshot/PostCTeParticipanteSnapshot", async ([FromServices] Command.Receivers.Write.InsertCTeParticipanteSnapshotReceiver receiver, [FromBody] Command.Write.CTeParticipanteSnapshotCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeParticipanteSnapshotEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeParticipanteSnapshotEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeTentativaEmissao/PostCTeTentativaEmissao", async ([FromServices] Command.Receivers.Write.InsertCTeTentativaEmissaoReceiver receiver, [FromBody] Command.Write.CTeTentativaEmissaoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeTentativaEmissaoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeTentativaEmissaoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeSaidaMDFe/PostCTeSaidaMDFe", async ([FromServices] Command.Receivers.Write.InsertCTeSaidaMDFeReceiver receiver, [FromBody] Command.Write.CTeSaidaMDFeCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeSaidaMDFeEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeSaidaMDFeEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFe/PostMDFe", async ([FromServices] Command.Receivers.Write.InsertMDFeReceiver receiver, [FromBody] Command.Write.MDFeCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFeSolicitacaoFiscal/PostMDFeSolicitacaoFiscal", async ([FromServices] Command.Receivers.Write.InsertMDFeSolicitacaoFiscalReceiver receiver, [FromBody] Command.Write.MDFeSolicitacaoFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeSolicitacaoFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeSolicitacaoFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFeDocumentoOriginario/PostMDFeDocumentoOriginario", async ([FromServices] Command.Receivers.Write.InsertMDFeDocumentoOriginarioReceiver receiver, [FromBody] Command.Write.MDFeDocumentoOriginarioCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeDocumentoOriginarioEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeDocumentoOriginarioEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFePercurso/PostMDFePercurso", async ([FromServices] Command.Receivers.Write.InsertMDFePercursoReceiver receiver, [FromBody] Command.Write.MDFePercursoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFePercursoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFePercursoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFeVeiculo/PostMDFeVeiculo", async ([FromServices] Command.Receivers.Write.InsertMDFeVeiculoReceiver receiver, [FromBody] Command.Write.MDFeVeiculoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeVeiculoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeVeiculoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFeCondutor/PostMDFeCondutor", async ([FromServices] Command.Receivers.Write.InsertMDFeCondutorReceiver receiver, [FromBody] Command.Write.MDFeCondutorCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeCondutorEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeCondutorEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFeTentativaEmissao/PostMDFeTentativaEmissao", async ([FromServices] Command.Receivers.Write.InsertMDFeTentativaEmissaoReceiver receiver, [FromBody] Command.Write.MDFeTentativaEmissaoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeTentativaEmissaoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeTentativaEmissaoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFeEncerramento/PostMDFeEncerramento", async ([FromServices] Command.Receivers.Write.InsertMDFeEncerramentoReceiver receiver, [FromBody] Command.Write.MDFeEncerramentoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeEncerramentoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeEncerramentoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/SefazEndpoint/PostSefazEndpoint", async ([FromServices] Command.Receivers.Write.InsertSefazEndpointReceiver receiver, [FromBody] Command.Write.SefazEndpointCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.SefazEndpointEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.SefazEndpointEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CertificadoDigital/PostCertificadoDigital", async ([FromServices] Command.Receivers.Write.InsertCertificadoDigitalReceiver receiver, [FromBody] Command.Write.CertificadoDigitalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CertificadoDigitalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CertificadoDigitalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/EntradaFiscalContingencia/PostEntradaFiscalContingencia", async ([FromServices] Command.Receivers.Write.InsertEntradaFiscalContingenciaReceiver receiver, [FromBody] Command.Write.EntradaFiscalContingenciaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.EntradaFiscalContingenciaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.EntradaFiscalContingenciaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/EmissaoFiscalTransporte/PostEmissaoFiscalTransporte", async ([FromServices] Command.Receivers.Write.InsertEmissaoFiscalTransporteReceiver receiver, [FromBody] Command.Write.EmissaoFiscalTransporteCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.EmissaoFiscalTransporteEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.EmissaoFiscalTransporteEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/ContingenciaFiscal/PostContingenciaFiscal", async ([FromServices] Command.Receivers.Write.InsertContingenciaFiscalReceiver receiver, [FromBody] Command.Write.ContingenciaFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ContingenciaFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ContingenciaFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/EmissaoFiscalTransporteDocumento/PostEmissaoFiscalTransporteDocumento", async ([FromServices] Command.Receivers.Write.InsertEmissaoFiscalTransporteDocumentoReceiver receiver, [FromBody] Command.Write.EmissaoFiscalTransporteDocumentoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.EmissaoFiscalTransporteDocumentoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.EmissaoFiscalTransporteDocumentoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yFileUpload/PostyFileUpload", async ([FromServices] Command.Receivers.Write.InsertyFileUploadReceiver receiver, [FromBody] Command.Write.yFileUploadCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yFileUploadEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yFileUploadEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/ySaga/PostySaga", async ([FromServices] Command.Receivers.Write.InsertySagaReceiver receiver, [FromBody] Command.Write.ySagaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ySagaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ySagaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/ySagaStep/PostySagaStep", async ([FromServices] Command.Receivers.Write.InsertySagaStepReceiver receiver, [FromBody] Command.Write.ySagaStepCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ySagaStepEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ySagaStepEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yOutbox/PostyOutbox", async ([FromServices] Command.Receivers.Write.InsertyOutboxReceiver receiver, [FromBody] Command.Write.yOutboxCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yOutboxEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yOutboxEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yInbox/PostyInbox", async ([FromServices] Command.Receivers.Write.InsertyInboxReceiver receiver, [FromBody] Command.Write.yInboxCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yInboxEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yInboxEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yToken/PostyToken", async ([FromServices] Command.Receivers.Write.InsertyTokenReceiver receiver, [FromBody] Command.Write.yTokenCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTokenEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTokenEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yTenantApplication/PostyTenantApplication", async ([FromServices] Command.Receivers.Write.InsertyTenantApplicationReceiver receiver, [FromBody] Command.Write.yTenantApplicationCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantApplicationEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantApplicationEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yTenant/PostyTenant", async ([FromServices] Command.Receivers.Write.InsertyTenantReceiver receiver, [FromBody] Command.Write.yTenantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yUser/PostyUser", async ([FromServices] Command.Receivers.Write.InsertyUserReceiver receiver, [FromBody] Command.Write.yUserCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yConfigArcteture/PostyConfigArcteture", async ([FromServices] Command.Receivers.Write.InsertyConfigArctetureReceiver receiver, [FromBody] Command.Write.yConfigArctetureCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yConfigArctetureEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yConfigArctetureEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yConfigNotification/PostyConfigNotification", async ([FromServices] Command.Receivers.Write.InsertyConfigNotificationReceiver receiver, [FromBody] Command.Write.yConfigNotificationCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yConfigNotificationEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yConfigNotificationEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yPerfil/PostyPerfil", async ([FromServices] Command.Receivers.Write.InsertyPerfilReceiver receiver, [FromBody] Command.Write.yPerfilCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yPerfilEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yPerfilEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yModule/PostyModule", async ([FromServices] Command.Receivers.Write.InsertyModuleReceiver receiver, [FromBody] Command.Write.yModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yTenantModule/PostyTenantModule", async ([FromServices] Command.Receivers.Write.InsertyTenantModuleReceiver receiver, [FromBody] Command.Write.yTenantModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yUserModule/PostyUserModule", async ([FromServices] Command.Receivers.Write.InsertyUserModuleReceiver receiver, [FromBody] Command.Write.yUserModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yGrant/PostyGrant", async ([FromServices] Command.Receivers.Write.InsertyGrantReceiver receiver, [FromBody] Command.Write.yGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yPerfilGrant/PostyPerfilGrant", async ([FromServices] Command.Receivers.Write.InsertyPerfilGrantReceiver receiver, [FromBody] Command.Write.yPerfilGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yPerfilGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yPerfilGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yUserGrant/PostyUserGrant", async ([FromServices] Command.Receivers.Write.InsertyUserGrantReceiver receiver, [FromBody] Command.Write.yUserGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/DocumentoFiscal/PutDocumentoFiscal", async ([FromServices] Command.Receivers.Write.UpdateDocumentoFiscalReceiver receiver, [FromBody] Command.Write.DocumentoFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.DocumentoFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.DocumentoFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/DocumentoFiscalOriginario/PutDocumentoFiscalOriginario", async ([FromServices] Command.Receivers.Write.UpdateDocumentoFiscalOriginarioReceiver receiver, [FromBody] Command.Write.DocumentoFiscalOriginarioCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.DocumentoFiscalOriginarioEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.DocumentoFiscalOriginarioEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/NFeProdutoSnapshot/PutNFeProdutoSnapshot", async ([FromServices] Command.Receivers.Write.UpdateNFeProdutoSnapshotReceiver receiver, [FromBody] Command.Write.NFeProdutoSnapshotCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.NFeProdutoSnapshotEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.NFeProdutoSnapshotEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/CTeEntradaOficial/PutCTeEntradaOficial", async ([FromServices] Command.Receivers.Write.UpdateCTeEntradaOficialReceiver receiver, [FromBody] Command.Write.CTeEntradaOficialCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeEntradaOficialEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeEntradaOficialEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/CTeRomaneioConsolidado/PutCTeRomaneioConsolidado", async ([FromServices] Command.Receivers.Write.UpdateCTeRomaneioConsolidadoReceiver receiver, [FromBody] Command.Write.CTeRomaneioConsolidadoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeRomaneioConsolidadoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeRomaneioConsolidadoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/CTeSolicitacaoFiscal/PutCTeSolicitacaoFiscal", async ([FromServices] Command.Receivers.Write.UpdateCTeSolicitacaoFiscalReceiver receiver, [FromBody] Command.Write.CTeSolicitacaoFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeSolicitacaoFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeSolicitacaoFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/CTeDocumentoOriginario/PutCTeDocumentoOriginario", async ([FromServices] Command.Receivers.Write.UpdateCTeDocumentoOriginarioReceiver receiver, [FromBody] Command.Write.CTeDocumentoOriginarioCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeDocumentoOriginarioEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeDocumentoOriginarioEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/CTeComplementoIcmsFiscal/PutCTeComplementoIcmsFiscal", async ([FromServices] Command.Receivers.Write.UpdateCTeComplementoIcmsFiscalReceiver receiver, [FromBody] Command.Write.CTeComplementoIcmsFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeComplementoIcmsFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeComplementoIcmsFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/CTeParticipanteSnapshot/PutCTeParticipanteSnapshot", async ([FromServices] Command.Receivers.Write.UpdateCTeParticipanteSnapshotReceiver receiver, [FromBody] Command.Write.CTeParticipanteSnapshotCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeParticipanteSnapshotEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeParticipanteSnapshotEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/CTeTentativaEmissao/PutCTeTentativaEmissao", async ([FromServices] Command.Receivers.Write.UpdateCTeTentativaEmissaoReceiver receiver, [FromBody] Command.Write.CTeTentativaEmissaoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeTentativaEmissaoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeTentativaEmissaoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/CTeSaidaMDFe/PutCTeSaidaMDFe", async ([FromServices] Command.Receivers.Write.UpdateCTeSaidaMDFeReceiver receiver, [FromBody] Command.Write.CTeSaidaMDFeCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeSaidaMDFeEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeSaidaMDFeEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/MDFe/PutMDFe", async ([FromServices] Command.Receivers.Write.UpdateMDFeReceiver receiver, [FromBody] Command.Write.MDFeCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/MDFeSolicitacaoFiscal/PutMDFeSolicitacaoFiscal", async ([FromServices] Command.Receivers.Write.UpdateMDFeSolicitacaoFiscalReceiver receiver, [FromBody] Command.Write.MDFeSolicitacaoFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeSolicitacaoFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeSolicitacaoFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/MDFeDocumentoOriginario/PutMDFeDocumentoOriginario", async ([FromServices] Command.Receivers.Write.UpdateMDFeDocumentoOriginarioReceiver receiver, [FromBody] Command.Write.MDFeDocumentoOriginarioCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeDocumentoOriginarioEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeDocumentoOriginarioEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/MDFePercurso/PutMDFePercurso", async ([FromServices] Command.Receivers.Write.UpdateMDFePercursoReceiver receiver, [FromBody] Command.Write.MDFePercursoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFePercursoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFePercursoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/MDFeVeiculo/PutMDFeVeiculo", async ([FromServices] Command.Receivers.Write.UpdateMDFeVeiculoReceiver receiver, [FromBody] Command.Write.MDFeVeiculoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeVeiculoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeVeiculoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/MDFeCondutor/PutMDFeCondutor", async ([FromServices] Command.Receivers.Write.UpdateMDFeCondutorReceiver receiver, [FromBody] Command.Write.MDFeCondutorCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeCondutorEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeCondutorEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/MDFeTentativaEmissao/PutMDFeTentativaEmissao", async ([FromServices] Command.Receivers.Write.UpdateMDFeTentativaEmissaoReceiver receiver, [FromBody] Command.Write.MDFeTentativaEmissaoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeTentativaEmissaoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeTentativaEmissaoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/MDFeEncerramento/PutMDFeEncerramento", async ([FromServices] Command.Receivers.Write.UpdateMDFeEncerramentoReceiver receiver, [FromBody] Command.Write.MDFeEncerramentoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeEncerramentoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeEncerramentoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/SefazEndpoint/PutSefazEndpoint", async ([FromServices] Command.Receivers.Write.UpdateSefazEndpointReceiver receiver, [FromBody] Command.Write.SefazEndpointCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.SefazEndpointEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.SefazEndpointEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/CertificadoDigital/PutCertificadoDigital", async ([FromServices] Command.Receivers.Write.UpdateCertificadoDigitalReceiver receiver, [FromBody] Command.Write.CertificadoDigitalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CertificadoDigitalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CertificadoDigitalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/EntradaFiscalContingencia/PutEntradaFiscalContingencia", async ([FromServices] Command.Receivers.Write.UpdateEntradaFiscalContingenciaReceiver receiver, [FromBody] Command.Write.EntradaFiscalContingenciaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.EntradaFiscalContingenciaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.EntradaFiscalContingenciaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/EmissaoFiscalTransporte/PutEmissaoFiscalTransporte", async ([FromServices] Command.Receivers.Write.UpdateEmissaoFiscalTransporteReceiver receiver, [FromBody] Command.Write.EmissaoFiscalTransporteCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.EmissaoFiscalTransporteEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.EmissaoFiscalTransporteEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/ContingenciaFiscal/PutContingenciaFiscal", async ([FromServices] Command.Receivers.Write.UpdateContingenciaFiscalReceiver receiver, [FromBody] Command.Write.ContingenciaFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ContingenciaFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ContingenciaFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/EmissaoFiscalTransporteDocumento/PutEmissaoFiscalTransporteDocumento", async ([FromServices] Command.Receivers.Write.UpdateEmissaoFiscalTransporteDocumentoReceiver receiver, [FromBody] Command.Write.EmissaoFiscalTransporteDocumentoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.EmissaoFiscalTransporteDocumentoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.EmissaoFiscalTransporteDocumentoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yFileUpload/PutyFileUpload", async ([FromServices] Command.Receivers.Write.UpdateyFileUploadReceiver receiver, [FromBody] Command.Write.yFileUploadCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yFileUploadEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yFileUploadEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/ySaga/PutySaga", async ([FromServices] Command.Receivers.Write.UpdateySagaReceiver receiver, [FromBody] Command.Write.ySagaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ySagaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ySagaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/ySagaStep/PutySagaStep", async ([FromServices] Command.Receivers.Write.UpdateySagaStepReceiver receiver, [FromBody] Command.Write.ySagaStepCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ySagaStepEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ySagaStepEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yOutbox/PutyOutbox", async ([FromServices] Command.Receivers.Write.UpdateyOutboxReceiver receiver, [FromBody] Command.Write.yOutboxCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yOutboxEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yOutboxEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yInbox/PutyInbox", async ([FromServices] Command.Receivers.Write.UpdateyInboxReceiver receiver, [FromBody] Command.Write.yInboxCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yInboxEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yInboxEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yToken/PutyToken", async ([FromServices] Command.Receivers.Write.UpdateyTokenReceiver receiver, [FromBody] Command.Write.yTokenCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTokenEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTokenEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yTenantApplication/PutyTenantApplication", async ([FromServices] Command.Receivers.Write.UpdateyTenantApplicationReceiver receiver, [FromBody] Command.Write.yTenantApplicationCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantApplicationEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantApplicationEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yTenant/PutyTenant", async ([FromServices] Command.Receivers.Write.UpdateyTenantReceiver receiver, [FromBody] Command.Write.yTenantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yUser/PutyUser", async ([FromServices] Command.Receivers.Write.UpdateyUserReceiver receiver, [FromBody] Command.Write.yUserCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yConfigArcteture/PutyConfigArcteture", async ([FromServices] Command.Receivers.Write.UpdateyConfigArctetureReceiver receiver, [FromBody] Command.Write.yConfigArctetureCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yConfigArctetureEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yConfigArctetureEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yConfigNotification/PutyConfigNotification", async ([FromServices] Command.Receivers.Write.UpdateyConfigNotificationReceiver receiver, [FromBody] Command.Write.yConfigNotificationCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yConfigNotificationEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yConfigNotificationEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yPerfil/PutyPerfil", async ([FromServices] Command.Receivers.Write.UpdateyPerfilReceiver receiver, [FromBody] Command.Write.yPerfilCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yPerfilEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yPerfilEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yModule/PutyModule", async ([FromServices] Command.Receivers.Write.UpdateyModuleReceiver receiver, [FromBody] Command.Write.yModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yTenantModule/PutyTenantModule", async ([FromServices] Command.Receivers.Write.UpdateyTenantModuleReceiver receiver, [FromBody] Command.Write.yTenantModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yUserModule/PutyUserModule", async ([FromServices] Command.Receivers.Write.UpdateyUserModuleReceiver receiver, [FromBody] Command.Write.yUserModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yGrant/PutyGrant", async ([FromServices] Command.Receivers.Write.UpdateyGrantReceiver receiver, [FromBody] Command.Write.yGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yPerfilGrant/PutyPerfilGrant", async ([FromServices] Command.Receivers.Write.UpdateyPerfilGrantReceiver receiver, [FromBody] Command.Write.yPerfilGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yPerfilGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yPerfilGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPut("/yapi/yUserGrant/PutyUserGrant", async ([FromServices] Command.Receivers.Write.UpdateyUserGrantReceiver receiver, [FromBody] Command.Write.yUserGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/DocumentoFiscal/DeleteDocumentoFiscal", async ([FromServices] Command.Receivers.Write.DeleteDocumentoFiscalReceiver receiver, [FromBody] Command.Write.DocumentoFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.DocumentoFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.DocumentoFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/DocumentoFiscalOriginario/DeleteDocumentoFiscalOriginario", async ([FromServices] Command.Receivers.Write.DeleteDocumentoFiscalOriginarioReceiver receiver, [FromBody] Command.Write.DocumentoFiscalOriginarioCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.DocumentoFiscalOriginarioEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.DocumentoFiscalOriginarioEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/NFeProdutoSnapshot/DeleteNFeProdutoSnapshot", async ([FromServices] Command.Receivers.Write.DeleteNFeProdutoSnapshotReceiver receiver, [FromBody] Command.Write.NFeProdutoSnapshotCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.NFeProdutoSnapshotEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.NFeProdutoSnapshotEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/CTeEntradaOficial/DeleteCTeEntradaOficial", async ([FromServices] Command.Receivers.Write.DeleteCTeEntradaOficialReceiver receiver, [FromBody] Command.Write.CTeEntradaOficialCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeEntradaOficialEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeEntradaOficialEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/CTeRomaneioConsolidado/DeleteCTeRomaneioConsolidado", async ([FromServices] Command.Receivers.Write.DeleteCTeRomaneioConsolidadoReceiver receiver, [FromBody] Command.Write.CTeRomaneioConsolidadoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeRomaneioConsolidadoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeRomaneioConsolidadoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/CTeSolicitacaoFiscal/DeleteCTeSolicitacaoFiscal", async ([FromServices] Command.Receivers.Write.DeleteCTeSolicitacaoFiscalReceiver receiver, [FromBody] Command.Write.CTeSolicitacaoFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeSolicitacaoFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeSolicitacaoFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/CTeDocumentoOriginario/DeleteCTeDocumentoOriginario", async ([FromServices] Command.Receivers.Write.DeleteCTeDocumentoOriginarioReceiver receiver, [FromBody] Command.Write.CTeDocumentoOriginarioCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeDocumentoOriginarioEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeDocumentoOriginarioEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/CTeComplementoIcmsFiscal/DeleteCTeComplementoIcmsFiscal", async ([FromServices] Command.Receivers.Write.DeleteCTeComplementoIcmsFiscalReceiver receiver, [FromBody] Command.Write.CTeComplementoIcmsFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeComplementoIcmsFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeComplementoIcmsFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/CTeParticipanteSnapshot/DeleteCTeParticipanteSnapshot", async ([FromServices] Command.Receivers.Write.DeleteCTeParticipanteSnapshotReceiver receiver, [FromBody] Command.Write.CTeParticipanteSnapshotCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeParticipanteSnapshotEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeParticipanteSnapshotEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/CTeTentativaEmissao/DeleteCTeTentativaEmissao", async ([FromServices] Command.Receivers.Write.DeleteCTeTentativaEmissaoReceiver receiver, [FromBody] Command.Write.CTeTentativaEmissaoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeTentativaEmissaoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeTentativaEmissaoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/CTeSaidaMDFe/DeleteCTeSaidaMDFe", async ([FromServices] Command.Receivers.Write.DeleteCTeSaidaMDFeReceiver receiver, [FromBody] Command.Write.CTeSaidaMDFeCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CTeSaidaMDFeEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CTeSaidaMDFeEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/MDFe/DeleteMDFe", async ([FromServices] Command.Receivers.Write.DeleteMDFeReceiver receiver, [FromBody] Command.Write.MDFeCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/MDFeSolicitacaoFiscal/DeleteMDFeSolicitacaoFiscal", async ([FromServices] Command.Receivers.Write.DeleteMDFeSolicitacaoFiscalReceiver receiver, [FromBody] Command.Write.MDFeSolicitacaoFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeSolicitacaoFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeSolicitacaoFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/MDFeDocumentoOriginario/DeleteMDFeDocumentoOriginario", async ([FromServices] Command.Receivers.Write.DeleteMDFeDocumentoOriginarioReceiver receiver, [FromBody] Command.Write.MDFeDocumentoOriginarioCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeDocumentoOriginarioEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeDocumentoOriginarioEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/MDFePercurso/DeleteMDFePercurso", async ([FromServices] Command.Receivers.Write.DeleteMDFePercursoReceiver receiver, [FromBody] Command.Write.MDFePercursoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFePercursoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFePercursoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/MDFeVeiculo/DeleteMDFeVeiculo", async ([FromServices] Command.Receivers.Write.DeleteMDFeVeiculoReceiver receiver, [FromBody] Command.Write.MDFeVeiculoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeVeiculoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeVeiculoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/MDFeCondutor/DeleteMDFeCondutor", async ([FromServices] Command.Receivers.Write.DeleteMDFeCondutorReceiver receiver, [FromBody] Command.Write.MDFeCondutorCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeCondutorEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeCondutorEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/MDFeTentativaEmissao/DeleteMDFeTentativaEmissao", async ([FromServices] Command.Receivers.Write.DeleteMDFeTentativaEmissaoReceiver receiver, [FromBody] Command.Write.MDFeTentativaEmissaoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeTentativaEmissaoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeTentativaEmissaoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/MDFeEncerramento/DeleteMDFeEncerramento", async ([FromServices] Command.Receivers.Write.DeleteMDFeEncerramentoReceiver receiver, [FromBody] Command.Write.MDFeEncerramentoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.MDFeEncerramentoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.MDFeEncerramentoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/SefazEndpoint/DeleteSefazEndpoint", async ([FromServices] Command.Receivers.Write.DeleteSefazEndpointReceiver receiver, [FromBody] Command.Write.SefazEndpointCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.SefazEndpointEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.SefazEndpointEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/CertificadoDigital/DeleteCertificadoDigital", async ([FromServices] Command.Receivers.Write.DeleteCertificadoDigitalReceiver receiver, [FromBody] Command.Write.CertificadoDigitalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.CertificadoDigitalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.CertificadoDigitalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/EntradaFiscalContingencia/DeleteEntradaFiscalContingencia", async ([FromServices] Command.Receivers.Write.DeleteEntradaFiscalContingenciaReceiver receiver, [FromBody] Command.Write.EntradaFiscalContingenciaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.EntradaFiscalContingenciaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.EntradaFiscalContingenciaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/EmissaoFiscalTransporte/DeleteEmissaoFiscalTransporte", async ([FromServices] Command.Receivers.Write.DeleteEmissaoFiscalTransporteReceiver receiver, [FromBody] Command.Write.EmissaoFiscalTransporteCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.EmissaoFiscalTransporteEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.EmissaoFiscalTransporteEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/ContingenciaFiscal/DeleteContingenciaFiscal", async ([FromServices] Command.Receivers.Write.DeleteContingenciaFiscalReceiver receiver, [FromBody] Command.Write.ContingenciaFiscalCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ContingenciaFiscalEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ContingenciaFiscalEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/EmissaoFiscalTransporteDocumento/DeleteEmissaoFiscalTransporteDocumento", async ([FromServices] Command.Receivers.Write.DeleteEmissaoFiscalTransporteDocumentoReceiver receiver, [FromBody] Command.Write.EmissaoFiscalTransporteDocumentoCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.EmissaoFiscalTransporteDocumentoEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.EmissaoFiscalTransporteDocumentoEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yFileUpload/DeleteyFileUpload", async ([FromServices] Command.Receivers.Write.DeleteyFileUploadReceiver receiver, [FromBody] Command.Write.yFileUploadCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yFileUploadEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yFileUploadEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/ySaga/DeleteySaga", async ([FromServices] Command.Receivers.Write.DeleteySagaReceiver receiver, [FromBody] Command.Write.ySagaCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ySagaEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ySagaEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/ySagaStep/DeleteySagaStep", async ([FromServices] Command.Receivers.Write.DeleteySagaStepReceiver receiver, [FromBody] Command.Write.ySagaStepCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.ySagaStepEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.ySagaStepEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yOutbox/DeleteyOutbox", async ([FromServices] Command.Receivers.Write.DeleteyOutboxReceiver receiver, [FromBody] Command.Write.yOutboxCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yOutboxEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yOutboxEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yInbox/DeleteyInbox", async ([FromServices] Command.Receivers.Write.DeleteyInboxReceiver receiver, [FromBody] Command.Write.yInboxCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yInboxEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yInboxEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yToken/DeleteyToken", async ([FromServices] Command.Receivers.Write.DeleteyTokenReceiver receiver, [FromBody] Command.Write.yTokenCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTokenEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTokenEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yTenantApplication/DeleteyTenantApplication", async ([FromServices] Command.Receivers.Write.DeleteyTenantApplicationReceiver receiver, [FromBody] Command.Write.yTenantApplicationCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantApplicationEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantApplicationEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yTenant/DeleteyTenant", async ([FromServices] Command.Receivers.Write.DeleteyTenantReceiver receiver, [FromBody] Command.Write.yTenantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yUser/DeleteyUser", async ([FromServices] Command.Receivers.Write.DeleteyUserReceiver receiver, [FromBody] Command.Write.yUserCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yConfigArcteture/DeleteyConfigArcteture", async ([FromServices] Command.Receivers.Write.DeleteyConfigArctetureReceiver receiver, [FromBody] Command.Write.yConfigArctetureCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yConfigArctetureEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yConfigArctetureEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yConfigNotification/DeleteyConfigNotification", async ([FromServices] Command.Receivers.Write.DeleteyConfigNotificationReceiver receiver, [FromBody] Command.Write.yConfigNotificationCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yConfigNotificationEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yConfigNotificationEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yPerfil/DeleteyPerfil", async ([FromServices] Command.Receivers.Write.DeleteyPerfilReceiver receiver, [FromBody] Command.Write.yPerfilCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yPerfilEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yPerfilEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yModule/DeleteyModule", async ([FromServices] Command.Receivers.Write.DeleteyModuleReceiver receiver, [FromBody] Command.Write.yModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yTenantModule/DeleteyTenantModule", async ([FromServices] Command.Receivers.Write.DeleteyTenantModuleReceiver receiver, [FromBody] Command.Write.yTenantModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yTenantModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yTenantModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yUserModule/DeleteyUserModule", async ([FromServices] Command.Receivers.Write.DeleteyUserModuleReceiver receiver, [FromBody] Command.Write.yUserModuleCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserModuleEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserModuleEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yGrant/DeleteyGrant", async ([FromServices] Command.Receivers.Write.DeleteyGrantReceiver receiver, [FromBody] Command.Write.yGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yPerfilGrant/DeleteyPerfilGrant", async ([FromServices] Command.Receivers.Write.DeleteyPerfilGrantReceiver receiver, [FromBody] Command.Write.yPerfilGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yPerfilGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yPerfilGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapDelete("/yapi/yUserGrant/DeleteyUserGrant", async ([FromServices] Command.Receivers.Write.DeleteyUserGrantReceiver receiver, [FromBody] Command.Write.yUserGrantCrudCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<Dominio.Entitys.yUserGrantEntity>>(StatusCodes.Status200OK)
.Produces<State<Dominio.Entitys.yUserGrantEntity>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();



                    app.MapGet("/yapi/getMenu", async (
                        HttpContext context,
                        [FromServices] JwtSettings jwtSettings,
                        [FromServices] Command.Receivers.UseCase.OpenApplicationSessionHandler sessionHandler) =>
                    {
                        const string applicationName = "Fiscal";
                        var tokenOrigin = context.User.FindFirst("tokenOrigin")?.Value;
                        var tokenApplication = context.User.FindFirst("application")?.Value;
                        var modulesClaim = context.User.Claims.FirstOrDefault(c => c.Type == "userModules")?.Value;
                        var catalogsClaim = context.User.Claims.FirstOrDefault(c => c.Type == "userCatalogs")?.Value;
                        var hasCatalogAccess = (catalogsClaim ?? string.Empty)
                            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                            .Contains(applicationName, StringComparer.OrdinalIgnoreCase);

                        var isCentralApplication = string.Equals(
                            applicationName,
                            "Central",
                            StringComparison.OrdinalIgnoreCase);
                        var isCurrentApplicationToken = string.Equals(
                                tokenApplication,
                                applicationName,
                                StringComparison.OrdinalIgnoreCase)
                            && (string.Equals(tokenOrigin, "Application", StringComparison.OrdinalIgnoreCase)
                                || (isCentralApplication
                                    && string.Equals(tokenOrigin, "Central", StringComparison.OrdinalIgnoreCase)));

                        if (!isCurrentApplicationToken
                            && !string.IsNullOrWhiteSpace(tokenOrigin))
                        {
                            if (!hasCatalogAccess)
                                return Results.Unauthorized();

                            var tenantIdClaim = context.User.FindFirst("tenantId")?.Value;
                            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                            var email = context.User.FindFirst(ClaimTypes.Email)?.Value;
                            if (!int.TryParse(tenantIdClaim, out var tenantId)
                                || tenantId <= 0
                                || !int.TryParse(userIdClaim, out var userId)
                                || userId <= 0
                                || string.IsNullOrWhiteSpace(email))
                                return Results.Unauthorized();

                            var localUserId = userId;

                            if (!isCentralApplication)
                            {
                                var session = await sessionHandler.ExecuteAsync(
                                    new Command.UseCase.OpenApplicationSessionInputCommand
                                    {
                                        TenantId = tenantId,
                                        TenantDocument = context.User.FindFirst("tenantDocument")?.Value ?? string.Empty,
                                        TenantName = context.User.FindFirst("tenantName")?.Value ?? string.Empty,
                                        UserId = userId,
                                        UserName = context.User.FindFirst("userName")?.Value ?? email,
                                        Email = email
                                    },
                                    context.RequestAborted);

                                if (session.StatusCode is < 200 or >= 300 || session.Data is null)
                                    return Results.BadRequest(session);

                                localUserId = session.Data.UserId;
                            }

                            var claims = new List<Claim>
                            {
                                new(ClaimTypes.NameIdentifier, localUserId.ToString()),
                                new(ClaimTypes.Email, email),
                                new(ClaimTypes.Role, context.User.FindFirst(ClaimTypes.Role)?.Value ?? "Admin"),
                                new("tenantId", tenantId.ToString()),
                                new("userModules", string.Empty),
                                new("userCatalogs", catalogsClaim ?? string.Empty),
                                new("tokenOrigin", isCentralApplication ? "Central" : "Application"),
                                new("application", applicationName),
                                new("tenantDocument", context.User.FindFirst("tenantDocument")?.Value ?? string.Empty),
                                new("tenantName", context.User.FindFirst("tenantName")?.Value ?? string.Empty),
                                new("userName", context.User.FindFirst("userName")?.Value ?? email)
                            };
                            claims.AddRange(context.User.Claims.Where(claim =>
                                claim.Type == Dominio.Commercial.UsageRightClaims.Type
                                || claim.Type.StartsWith("usageUntil.", StringComparison.Ordinal)));

                            var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
                            {
                                Subject = new ClaimsIdentity(claims),
                                Expires = StaticUsageRights.TokenExpiry(context.User,
                                    DateTime.UtcNow.AddMinutes(jwtSettings.ExpirationMinutes)),
                                SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                                    new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                                        System.Text.Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                                    Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
                            };
                            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                            context.Response.Headers["X-Yeshua-Application-Token"] =
                                tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
                            context.Response.Headers.CacheControl = "no-store";
                        }

                        if (modulesClaim == null && !hasCatalogAccess)
                            return Results.Unauthorized();

                        var moduleKeys = (modulesClaim ?? string.Empty)
                            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                        var userModules = hasCatalogAccess
                            ? StaticModules.Modules
                                .Where(m => !m.Key.Equals("ADM", StringComparison.OrdinalIgnoreCase))
                                .ToList()
                            : StaticModules.Modules
                                .Where(m => moduleKeys.Contains(m.Key, StringComparer.OrdinalIgnoreCase))
                                .ToList();

                        var result = userModules.Select(m => new
                        {
                            id = m.Key,
                            description = m.Title,
                            children = m.Menus.Select(menu => new
                            {
                                description = menu.Title,
                                endpoint = string.IsNullOrWhiteSpace(menu.Endpoint) ? $"/getMetaData{menu.Title}" : menu.Endpoint,
                                type = string.IsNullOrWhiteSpace(menu.Type) ? "crud" : menu.Type,
                                page = menu.Page,
                                scope = menu.Scope,
                                children = menu.SubMenus.Select(subMenu => new
                                {
                                    description = subMenu.Title,
                                    endpoint = string.IsNullOrWhiteSpace(subMenu.Endpoint) ? $"/getMetaData{subMenu.Title}" : subMenu.Endpoint,
                                    type = string.IsNullOrWhiteSpace(subMenu.Type) ? "crud" : subMenu.Type,
                                    page = subMenu.Page,
                                    scope = subMenu.Scope
                                }).ToList()
                            }).ToList()
                        }).ToList();

                        return Results.Ok(result);
                    }).RequireAuthorization("ApplicationEntry");
            
app.MapPost("/yapi/DocumentoFiscal/ReadDocumentoFiscal", async ([FromServices] Command.Receivers.Read.DocumentoFiscalReadReceiver receiver, [FromBody] Command.Read.DocumentoFiscalReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.DocumentoFiscalDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.DocumentoFiscalDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/DocumentoFiscalOriginario/ReadDocumentoFiscalOriginario", async ([FromServices] Command.Receivers.Read.DocumentoFiscalOriginarioReadReceiver receiver, [FromBody] Command.Read.DocumentoFiscalOriginarioReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.DocumentoFiscalOriginarioDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.DocumentoFiscalOriginarioDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/NFeProdutoSnapshot/ReadNFeProdutoSnapshot", async ([FromServices] Command.Receivers.Read.NFeProdutoSnapshotReadReceiver receiver, [FromBody] Command.Read.NFeProdutoSnapshotReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.NFeProdutoSnapshotDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.NFeProdutoSnapshotDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeEntradaOficial/ReadCTeEntradaOficial", async ([FromServices] Command.Receivers.Read.CTeEntradaOficialReadReceiver receiver, [FromBody] Command.Read.CTeEntradaOficialReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeEntradaOficialDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeEntradaOficialDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeRomaneioConsolidado/ReadCTeRomaneioConsolidado", async ([FromServices] Command.Receivers.Read.CTeRomaneioConsolidadoReadReceiver receiver, [FromBody] Command.Read.CTeRomaneioConsolidadoReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeRomaneioConsolidadoDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeRomaneioConsolidadoDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeSolicitacaoFiscal/ReadCTeSolicitacaoFiscal", async ([FromServices] Command.Receivers.Read.CTeSolicitacaoFiscalReadReceiver receiver, [FromBody] Command.Read.CTeSolicitacaoFiscalReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeSolicitacaoFiscalDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeSolicitacaoFiscalDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeDocumentoOriginario/ReadCTeDocumentoOriginario", async ([FromServices] Command.Receivers.Read.CTeDocumentoOriginarioReadReceiver receiver, [FromBody] Command.Read.CTeDocumentoOriginarioReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeDocumentoOriginarioDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeDocumentoOriginarioDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeComplementoIcmsFiscal/ReadCTeComplementoIcmsFiscal", async ([FromServices] Command.Receivers.Read.CTeComplementoIcmsFiscalReadReceiver receiver, [FromBody] Command.Read.CTeComplementoIcmsFiscalReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeComplementoIcmsFiscalDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeComplementoIcmsFiscalDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeParticipanteSnapshot/ReadCTeParticipanteSnapshot", async ([FromServices] Command.Receivers.Read.CTeParticipanteSnapshotReadReceiver receiver, [FromBody] Command.Read.CTeParticipanteSnapshotReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeParticipanteSnapshotDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeParticipanteSnapshotDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeTentativaEmissao/ReadCTeTentativaEmissao", async ([FromServices] Command.Receivers.Read.CTeTentativaEmissaoReadReceiver receiver, [FromBody] Command.Read.CTeTentativaEmissaoReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeTentativaEmissaoDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeTentativaEmissaoDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CTeSaidaMDFe/ReadCTeSaidaMDFe", async ([FromServices] Command.Receivers.Read.CTeSaidaMDFeReadReceiver receiver, [FromBody] Command.Read.CTeSaidaMDFeReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeSaidaMDFeDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CTeSaidaMDFeDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFe/ReadMDFe", async ([FromServices] Command.Receivers.Read.MDFeReadReceiver receiver, [FromBody] Command.Read.MDFeReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFeSolicitacaoFiscal/ReadMDFeSolicitacaoFiscal", async ([FromServices] Command.Receivers.Read.MDFeSolicitacaoFiscalReadReceiver receiver, [FromBody] Command.Read.MDFeSolicitacaoFiscalReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeSolicitacaoFiscalDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeSolicitacaoFiscalDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFeDocumentoOriginario/ReadMDFeDocumentoOriginario", async ([FromServices] Command.Receivers.Read.MDFeDocumentoOriginarioReadReceiver receiver, [FromBody] Command.Read.MDFeDocumentoOriginarioReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeDocumentoOriginarioDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeDocumentoOriginarioDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFePercurso/ReadMDFePercurso", async ([FromServices] Command.Receivers.Read.MDFePercursoReadReceiver receiver, [FromBody] Command.Read.MDFePercursoReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFePercursoDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFePercursoDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFeVeiculo/ReadMDFeVeiculo", async ([FromServices] Command.Receivers.Read.MDFeVeiculoReadReceiver receiver, [FromBody] Command.Read.MDFeVeiculoReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeVeiculoDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeVeiculoDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFeCondutor/ReadMDFeCondutor", async ([FromServices] Command.Receivers.Read.MDFeCondutorReadReceiver receiver, [FromBody] Command.Read.MDFeCondutorReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeCondutorDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeCondutorDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFeTentativaEmissao/ReadMDFeTentativaEmissao", async ([FromServices] Command.Receivers.Read.MDFeTentativaEmissaoReadReceiver receiver, [FromBody] Command.Read.MDFeTentativaEmissaoReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeTentativaEmissaoDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeTentativaEmissaoDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/MDFeEncerramento/ReadMDFeEncerramento", async ([FromServices] Command.Receivers.Read.MDFeEncerramentoReadReceiver receiver, [FromBody] Command.Read.MDFeEncerramentoReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeEncerramentoDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.MDFeEncerramentoDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/SefazEndpoint/ReadSefazEndpoint", async ([FromServices] Command.Receivers.Read.SefazEndpointReadReceiver receiver, [FromBody] Command.Read.SefazEndpointReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.SefazEndpointDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.SefazEndpointDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/CertificadoDigital/ReadCertificadoDigital", async ([FromServices] Command.Receivers.Read.CertificadoDigitalReadReceiver receiver, [FromBody] Command.Read.CertificadoDigitalReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CertificadoDigitalDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.CertificadoDigitalDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/EntradaFiscalContingencia/ReadEntradaFiscalContingencia", async ([FromServices] Command.Receivers.Read.EntradaFiscalContingenciaReadReceiver receiver, [FromBody] Command.Read.EntradaFiscalContingenciaReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.EntradaFiscalContingenciaDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.EntradaFiscalContingenciaDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/EmissaoFiscalTransporte/ReadEmissaoFiscalTransporte", async ([FromServices] Command.Receivers.Read.EmissaoFiscalTransporteReadReceiver receiver, [FromBody] Command.Read.EmissaoFiscalTransporteReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.EmissaoFiscalTransporteDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.EmissaoFiscalTransporteDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/ContingenciaFiscal/ReadContingenciaFiscal", async ([FromServices] Command.Receivers.Read.ContingenciaFiscalReadReceiver receiver, [FromBody] Command.Read.ContingenciaFiscalReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ContingenciaFiscalDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ContingenciaFiscalDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/EmissaoFiscalTransporteDocumento/ReadEmissaoFiscalTransporteDocumento", async ([FromServices] Command.Receivers.Read.EmissaoFiscalTransporteDocumentoReadReceiver receiver, [FromBody] Command.Read.EmissaoFiscalTransporteDocumentoReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.EmissaoFiscalTransporteDocumentoDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.EmissaoFiscalTransporteDocumentoDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yFileUpload/ReadyFileUpload", async ([FromServices] Command.Receivers.Read.yFileUploadReadReceiver receiver, [FromBody] Command.Read.yFileUploadReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yFileUploadDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yFileUploadDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/ySaga/ReadySaga", async ([FromServices] Command.Receivers.Read.ySagaReadReceiver receiver, [FromBody] Command.Read.ySagaReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ySagaDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ySagaDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/ySagaStep/ReadySagaStep", async ([FromServices] Command.Receivers.Read.ySagaStepReadReceiver receiver, [FromBody] Command.Read.ySagaStepReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ySagaStepDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.ySagaStepDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yOutbox/ReadyOutbox", async ([FromServices] Command.Receivers.Read.yOutboxReadReceiver receiver, [FromBody] Command.Read.yOutboxReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yOutboxDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yOutboxDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yInbox/ReadyInbox", async ([FromServices] Command.Receivers.Read.yInboxReadReceiver receiver, [FromBody] Command.Read.yInboxReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yInboxDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yInboxDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yToken/ReadyToken", async ([FromServices] Command.Receivers.Read.yTokenReadReceiver receiver, [FromBody] Command.Read.yTokenReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTokenDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTokenDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yTenantApplication/ReadyTenantApplication", async ([FromServices] Command.Receivers.Read.yTenantApplicationReadReceiver receiver, [FromBody] Command.Read.yTenantApplicationReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTenantApplicationDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTenantApplicationDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yTenant/ReadyTenant", async ([FromServices] Command.Receivers.Read.yTenantReadReceiver receiver, [FromBody] Command.Read.yTenantReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTenantDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTenantDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yUser/ReadyUser", async ([FromServices] Command.Receivers.Read.yUserReadReceiver receiver, [FromBody] Command.Read.yUserReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yUserDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yUserDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yConfigArcteture/ReadyConfigArcteture", async ([FromServices] Command.Receivers.Read.yConfigArctetureReadReceiver receiver, [FromBody] Command.Read.yConfigArctetureReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yConfigArctetureDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yConfigArctetureDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yConfigNotification/ReadyConfigNotification", async ([FromServices] Command.Receivers.Read.yConfigNotificationReadReceiver receiver, [FromBody] Command.Read.yConfigNotificationReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yConfigNotificationDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yConfigNotificationDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yPerfil/ReadyPerfil", async ([FromServices] Command.Receivers.Read.yPerfilReadReceiver receiver, [FromBody] Command.Read.yPerfilReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yPerfilDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yPerfilDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yModule/ReadyModule", async ([FromServices] Command.Receivers.Read.yModuleReadReceiver receiver, [FromBody] Command.Read.yModuleReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yModuleDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yModuleDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yTenantModule/ReadyTenantModule", async ([FromServices] Command.Receivers.Read.yTenantModuleReadReceiver receiver, [FromBody] Command.Read.yTenantModuleReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTenantModuleDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yTenantModuleDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yUserModule/ReadyUserModule", async ([FromServices] Command.Receivers.Read.yUserModuleReadReceiver receiver, [FromBody] Command.Read.yUserModuleReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yUserModuleDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yUserModuleDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yGrant/ReadyGrant", async ([FromServices] Command.Receivers.Read.yGrantReadReceiver receiver, [FromBody] Command.Read.yGrantReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yGrantDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yGrantDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yPerfilGrant/ReadyPerfilGrant", async ([FromServices] Command.Receivers.Read.yPerfilGrantReadReceiver receiver, [FromBody] Command.Read.yPerfilGrantReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yPerfilGrantDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yPerfilGrantDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yUserGrant/ReadyUserGrant", async ([FromServices] Command.Receivers.Read.yUserGrantReadReceiver receiver, [FromBody] Command.Read.yUserGrantReadCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yUserGrantDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yUserGrantDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/yOutbox/ReadyOutboxProximaPendente", async ([FromServices] Command.Receivers.Read.yOutboxReadQueryProximaPendenteReceiver receiver, [FromBody] Command.Read.yOutboxProximaPendenteCommand command) =>
{
 return await StateResults.TryAsync(() => receiver.ExecuteAsync(command));
}).Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yOutboxStandardDTO>>>(StatusCodes.Status200OK)
.Produces<State<RepositoryInterfaces.Patterns.Repository.DataPagination<Repositorio.Outputs.yOutboxStandardDTO>>>(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status500InternalServerError)
.RequireAuthorization();


app.MapPost("/yapi/DocumentoFiscal/DocumentoFiscalReadFKTenantID", async ([FromServices] Command.Receivers.Read.DocumentoFiscalReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/DocumentoFiscal/DocumentoFiscalReadFKUserId", async ([FromServices] Command.Receivers.Read.DocumentoFiscalReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/DocumentoFiscalOriginario/DocumentoFiscalOriginarioReadFKDocumentoFiscalId", async ([FromServices] Command.Receivers.Read.DocumentoFiscalOriginarioReadFKDocumentoFiscalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/DocumentoFiscalOriginario/DocumentoFiscalOriginarioReadFKTenantID", async ([FromServices] Command.Receivers.Read.DocumentoFiscalOriginarioReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/DocumentoFiscalOriginario/DocumentoFiscalOriginarioReadFKUserId", async ([FromServices] Command.Receivers.Read.DocumentoFiscalOriginarioReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/NFeProdutoSnapshot/NFeProdutoSnapshotReadFKDocumentoFiscalOriginarioId", async ([FromServices] Command.Receivers.Read.NFeProdutoSnapshotReadFKDocumentoFiscalOriginarioIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/NFeProdutoSnapshot/NFeProdutoSnapshotReadFKTenantID", async ([FromServices] Command.Receivers.Read.NFeProdutoSnapshotReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/NFeProdutoSnapshot/NFeProdutoSnapshotReadFKUserId", async ([FromServices] Command.Receivers.Read.NFeProdutoSnapshotReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeEntradaOficial/CTeEntradaOficialReadFKTenantID", async ([FromServices] Command.Receivers.Read.CTeEntradaOficialReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeEntradaOficial/CTeEntradaOficialReadFKUserId", async ([FromServices] Command.Receivers.Read.CTeEntradaOficialReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeRomaneioConsolidado/CTeRomaneioConsolidadoReadFKEntradaOficialId", async ([FromServices] Command.Receivers.Read.CTeRomaneioConsolidadoReadFKEntradaOficialIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeRomaneioConsolidado/CTeRomaneioConsolidadoReadFKTenantID", async ([FromServices] Command.Receivers.Read.CTeRomaneioConsolidadoReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeRomaneioConsolidado/CTeRomaneioConsolidadoReadFKUserId", async ([FromServices] Command.Receivers.Read.CTeRomaneioConsolidadoReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeSolicitacaoFiscal/CTeSolicitacaoFiscalReadFKEntradaOficialId", async ([FromServices] Command.Receivers.Read.CTeSolicitacaoFiscalReadFKEntradaOficialIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeSolicitacaoFiscal/CTeSolicitacaoFiscalReadFKRomaneioConsolidadoId", async ([FromServices] Command.Receivers.Read.CTeSolicitacaoFiscalReadFKRomaneioConsolidadoIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeSolicitacaoFiscal/CTeSolicitacaoFiscalReadFKTenantID", async ([FromServices] Command.Receivers.Read.CTeSolicitacaoFiscalReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeSolicitacaoFiscal/CTeSolicitacaoFiscalReadFKUserId", async ([FromServices] Command.Receivers.Read.CTeSolicitacaoFiscalReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeDocumentoOriginario/CTeDocumentoOriginarioReadFKCTeSolicitacaoFiscalId", async ([FromServices] Command.Receivers.Read.CTeDocumentoOriginarioReadFKCTeSolicitacaoFiscalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeDocumentoOriginario/CTeDocumentoOriginarioReadFKDocumentoFiscalOriginarioId", async ([FromServices] Command.Receivers.Read.CTeDocumentoOriginarioReadFKDocumentoFiscalOriginarioIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeDocumentoOriginario/CTeDocumentoOriginarioReadFKTenantID", async ([FromServices] Command.Receivers.Read.CTeDocumentoOriginarioReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeDocumentoOriginario/CTeDocumentoOriginarioReadFKUserId", async ([FromServices] Command.Receivers.Read.CTeDocumentoOriginarioReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeComplementoIcmsFiscal/CTeComplementoIcmsFiscalReadFKCTeSolicitacaoFiscalId", async ([FromServices] Command.Receivers.Read.CTeComplementoIcmsFiscalReadFKCTeSolicitacaoFiscalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeComplementoIcmsFiscal/CTeComplementoIcmsFiscalReadFKTenantID", async ([FromServices] Command.Receivers.Read.CTeComplementoIcmsFiscalReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeComplementoIcmsFiscal/CTeComplementoIcmsFiscalReadFKUserId", async ([FromServices] Command.Receivers.Read.CTeComplementoIcmsFiscalReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeParticipanteSnapshot/CTeParticipanteSnapshotReadFKCTeSolicitacaoFiscalId", async ([FromServices] Command.Receivers.Read.CTeParticipanteSnapshotReadFKCTeSolicitacaoFiscalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeParticipanteSnapshot/CTeParticipanteSnapshotReadFKTenantID", async ([FromServices] Command.Receivers.Read.CTeParticipanteSnapshotReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeParticipanteSnapshot/CTeParticipanteSnapshotReadFKUserId", async ([FromServices] Command.Receivers.Read.CTeParticipanteSnapshotReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeTentativaEmissao/CTeTentativaEmissaoReadFKCTeSolicitacaoFiscalId", async ([FromServices] Command.Receivers.Read.CTeTentativaEmissaoReadFKCTeSolicitacaoFiscalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeTentativaEmissao/CTeTentativaEmissaoReadFKTenantID", async ([FromServices] Command.Receivers.Read.CTeTentativaEmissaoReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeTentativaEmissao/CTeTentativaEmissaoReadFKUserId", async ([FromServices] Command.Receivers.Read.CTeTentativaEmissaoReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeSaidaMDFe/CTeSaidaMDFeReadFKCTeTentativaEmissaoId", async ([FromServices] Command.Receivers.Read.CTeSaidaMDFeReadFKCTeTentativaEmissaoIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeSaidaMDFe/CTeSaidaMDFeReadFKTenantID", async ([FromServices] Command.Receivers.Read.CTeSaidaMDFeReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CTeSaidaMDFe/CTeSaidaMDFeReadFKUserId", async ([FromServices] Command.Receivers.Read.CTeSaidaMDFeReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFe/MDFeReadFKTenantID", async ([FromServices] Command.Receivers.Read.MDFeReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFe/MDFeReadFKUserId", async ([FromServices] Command.Receivers.Read.MDFeReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeSolicitacaoFiscal/MDFeSolicitacaoFiscalReadFKTenantID", async ([FromServices] Command.Receivers.Read.MDFeSolicitacaoFiscalReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeSolicitacaoFiscal/MDFeSolicitacaoFiscalReadFKUserId", async ([FromServices] Command.Receivers.Read.MDFeSolicitacaoFiscalReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeDocumentoOriginario/MDFeDocumentoOriginarioReadFKMDFeSolicitacaoFiscalId", async ([FromServices] Command.Receivers.Read.MDFeDocumentoOriginarioReadFKMDFeSolicitacaoFiscalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeDocumentoOriginario/MDFeDocumentoOriginarioReadFKDocumentoFiscalOriginarioId", async ([FromServices] Command.Receivers.Read.MDFeDocumentoOriginarioReadFKDocumentoFiscalOriginarioIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeDocumentoOriginario/MDFeDocumentoOriginarioReadFKTenantID", async ([FromServices] Command.Receivers.Read.MDFeDocumentoOriginarioReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeDocumentoOriginario/MDFeDocumentoOriginarioReadFKUserId", async ([FromServices] Command.Receivers.Read.MDFeDocumentoOriginarioReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFePercurso/MDFePercursoReadFKMDFeSolicitacaoFiscalId", async ([FromServices] Command.Receivers.Read.MDFePercursoReadFKMDFeSolicitacaoFiscalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFePercurso/MDFePercursoReadFKTenantID", async ([FromServices] Command.Receivers.Read.MDFePercursoReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFePercurso/MDFePercursoReadFKUserId", async ([FromServices] Command.Receivers.Read.MDFePercursoReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeVeiculo/MDFeVeiculoReadFKMDFeSolicitacaoFiscalId", async ([FromServices] Command.Receivers.Read.MDFeVeiculoReadFKMDFeSolicitacaoFiscalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeVeiculo/MDFeVeiculoReadFKTenantID", async ([FromServices] Command.Receivers.Read.MDFeVeiculoReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeVeiculo/MDFeVeiculoReadFKUserId", async ([FromServices] Command.Receivers.Read.MDFeVeiculoReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeCondutor/MDFeCondutorReadFKMDFeSolicitacaoFiscalId", async ([FromServices] Command.Receivers.Read.MDFeCondutorReadFKMDFeSolicitacaoFiscalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeCondutor/MDFeCondutorReadFKTenantID", async ([FromServices] Command.Receivers.Read.MDFeCondutorReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeCondutor/MDFeCondutorReadFKUserId", async ([FromServices] Command.Receivers.Read.MDFeCondutorReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeTentativaEmissao/MDFeTentativaEmissaoReadFKMDFeSolicitacaoFiscalId", async ([FromServices] Command.Receivers.Read.MDFeTentativaEmissaoReadFKMDFeSolicitacaoFiscalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeTentativaEmissao/MDFeTentativaEmissaoReadFKTenantID", async ([FromServices] Command.Receivers.Read.MDFeTentativaEmissaoReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeTentativaEmissao/MDFeTentativaEmissaoReadFKUserId", async ([FromServices] Command.Receivers.Read.MDFeTentativaEmissaoReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeEncerramento/MDFeEncerramentoReadFKMDFeId", async ([FromServices] Command.Receivers.Read.MDFeEncerramentoReadFKMDFeIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeEncerramento/MDFeEncerramentoReadFKTenantID", async ([FromServices] Command.Receivers.Read.MDFeEncerramentoReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/MDFeEncerramento/MDFeEncerramentoReadFKUserId", async ([FromServices] Command.Receivers.Read.MDFeEncerramentoReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/SefazEndpoint/SefazEndpointReadFKTenantID", async ([FromServices] Command.Receivers.Read.SefazEndpointReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/SefazEndpoint/SefazEndpointReadFKUserId", async ([FromServices] Command.Receivers.Read.SefazEndpointReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CertificadoDigital/CertificadoDigitalReadFKTenantID", async ([FromServices] Command.Receivers.Read.CertificadoDigitalReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/CertificadoDigital/CertificadoDigitalReadFKUserId", async ([FromServices] Command.Receivers.Read.CertificadoDigitalReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/EntradaFiscalContingencia/EntradaFiscalContingenciaReadFKTenantID", async ([FromServices] Command.Receivers.Read.EntradaFiscalContingenciaReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/EntradaFiscalContingencia/EntradaFiscalContingenciaReadFKUserId", async ([FromServices] Command.Receivers.Read.EntradaFiscalContingenciaReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/EntradaFiscalContingencia/EntradaFiscalContingenciaReadFKCertificadoDigitalId", async ([FromServices] Command.Receivers.Read.EntradaFiscalContingenciaReadFKCertificadoDigitalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/EmissaoFiscalTransporte/EmissaoFiscalTransporteReadFKTenantID", async ([FromServices] Command.Receivers.Read.EmissaoFiscalTransporteReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/EmissaoFiscalTransporte/EmissaoFiscalTransporteReadFKUserId", async ([FromServices] Command.Receivers.Read.EmissaoFiscalTransporteReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ContingenciaFiscal/ContingenciaFiscalReadFKEmissaoFiscalTransporteId", async ([FromServices] Command.Receivers.Read.ContingenciaFiscalReadFKEmissaoFiscalTransporteIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ContingenciaFiscal/ContingenciaFiscalReadFKEntradaFiscalContingenciaId", async ([FromServices] Command.Receivers.Read.ContingenciaFiscalReadFKEntradaFiscalContingenciaIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ContingenciaFiscal/ContingenciaFiscalReadFKTenantID", async ([FromServices] Command.Receivers.Read.ContingenciaFiscalReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ContingenciaFiscal/ContingenciaFiscalReadFKUserId", async ([FromServices] Command.Receivers.Read.ContingenciaFiscalReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKEmissaoFiscalTransporteId", async ([FromServices] Command.Receivers.Read.EmissaoFiscalTransporteDocumentoReadFKEmissaoFiscalTransporteIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKDocumentoFiscalId", async ([FromServices] Command.Receivers.Read.EmissaoFiscalTransporteDocumentoReadFKDocumentoFiscalIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKDocumentoFiscalOriginarioId", async ([FromServices] Command.Receivers.Read.EmissaoFiscalTransporteDocumentoReadFKDocumentoFiscalOriginarioIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKNFeProdutoSnapshotId", async ([FromServices] Command.Receivers.Read.EmissaoFiscalTransporteDocumentoReadFKNFeProdutoSnapshotIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKTenantID", async ([FromServices] Command.Receivers.Read.EmissaoFiscalTransporteDocumentoReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKUserId", async ([FromServices] Command.Receivers.Read.EmissaoFiscalTransporteDocumentoReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yFileUpload/yFileUploadReadFKTenantID", async ([FromServices] Command.Receivers.Read.yFileUploadReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yFileUpload/yFileUploadReadFKUserId", async ([FromServices] Command.Receivers.Read.yFileUploadReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ySaga/ySagaReadFKTenantID", async ([FromServices] Command.Receivers.Read.ySagaReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ySaga/ySagaReadFKUserId", async ([FromServices] Command.Receivers.Read.ySagaReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ySagaStep/ySagaStepReadFKSagaId", async ([FromServices] Command.Receivers.Read.ySagaStepReadFKSagaIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ySagaStep/ySagaStepReadFKTenantID", async ([FromServices] Command.Receivers.Read.ySagaStepReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/ySagaStep/ySagaStepReadFKUserId", async ([FromServices] Command.Receivers.Read.ySagaStepReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yOutbox/yOutboxReadFKSagaId", async ([FromServices] Command.Receivers.Read.yOutboxReadFKSagaIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yOutbox/yOutboxReadFKSagaStepId", async ([FromServices] Command.Receivers.Read.yOutboxReadFKSagaStepIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yOutbox/yOutboxReadFKTenantID", async ([FromServices] Command.Receivers.Read.yOutboxReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yOutbox/yOutboxReadFKUserId", async ([FromServices] Command.Receivers.Read.yOutboxReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yInbox/yInboxReadFKSagaId", async ([FromServices] Command.Receivers.Read.yInboxReadFKSagaIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yInbox/yInboxReadFKSagaStepId", async ([FromServices] Command.Receivers.Read.yInboxReadFKSagaStepIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yInbox/yInboxReadFKTenantID", async ([FromServices] Command.Receivers.Read.yInboxReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yInbox/yInboxReadFKUserId", async ([FromServices] Command.Receivers.Read.yInboxReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yToken/yTokenReadFKTenantID", async ([FromServices] Command.Receivers.Read.yTokenReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yToken/yTokenReadFKUserId", async ([FromServices] Command.Receivers.Read.yTokenReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yTenantApplication/yTenantApplicationReadFKTenantID", async ([FromServices] Command.Receivers.Read.yTenantApplicationReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yTenantApplication/yTenantApplicationReadFKUserId", async ([FromServices] Command.Receivers.Read.yTenantApplicationReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUser/yUserReadFKTenantID", async ([FromServices] Command.Receivers.Read.yUserReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yConfigArcteture/yConfigArctetureReadFKTenantID", async ([FromServices] Command.Receivers.Read.yConfigArctetureReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yConfigArcteture/yConfigArctetureReadFKUserId", async ([FromServices] Command.Receivers.Read.yConfigArctetureReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yConfigNotification/yConfigNotificationReadFKTenantID", async ([FromServices] Command.Receivers.Read.yConfigNotificationReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yConfigNotification/yConfigNotificationReadFKUserId", async ([FromServices] Command.Receivers.Read.yConfigNotificationReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yPerfil/yPerfilReadFKTenantID", async ([FromServices] Command.Receivers.Read.yPerfilReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yPerfil/yPerfilReadFKUserId", async ([FromServices] Command.Receivers.Read.yPerfilReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yTenantModule/yTenantModuleReadFKModuleId", async ([FromServices] Command.Receivers.Read.yTenantModuleReadFKModuleIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yTenantModule/yTenantModuleReadFKTenantID", async ([FromServices] Command.Receivers.Read.yTenantModuleReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yTenantModule/yTenantModuleReadFKUserId", async ([FromServices] Command.Receivers.Read.yTenantModuleReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserModule/yUserModuleReadFKModuleId", async ([FromServices] Command.Receivers.Read.yUserModuleReadFKModuleIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserModule/yUserModuleReadFKUserId", async ([FromServices] Command.Receivers.Read.yUserModuleReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserModule/yUserModuleReadFKTenantID", async ([FromServices] Command.Receivers.Read.yUserModuleReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yGrant/yGrantReadFKTenantID", async ([FromServices] Command.Receivers.Read.yGrantReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yGrant/yGrantReadFKUserId", async ([FromServices] Command.Receivers.Read.yGrantReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yPerfilGrant/yPerfilGrantReadFKPerfilId", async ([FromServices] Command.Receivers.Read.yPerfilGrantReadFKPerfilIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yPerfilGrant/yPerfilGrantReadFKGrantId", async ([FromServices] Command.Receivers.Read.yPerfilGrantReadFKGrantIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yPerfilGrant/yPerfilGrantReadFKTenantID", async ([FromServices] Command.Receivers.Read.yPerfilGrantReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yPerfilGrant/yPerfilGrantReadFKUserId", async ([FromServices] Command.Receivers.Read.yPerfilGrantReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserGrant/yUserGrantReadFKPerfilId", async ([FromServices] Command.Receivers.Read.yUserGrantReadFKPerfilIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserGrant/yUserGrantReadFKGrantId", async ([FromServices] Command.Receivers.Read.yUserGrantReadFKGrantIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserGrant/yUserGrantReadFKTenantID", async ([FromServices] Command.Receivers.Read.yUserGrantReadFKTenantIDReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/yUserGrant/yUserGrantReadFKUserId", async ([FromServices] Command.Receivers.Read.yUserGrantReadFKUserIdReceiver receiver, [FromBody] Command.Patterns.Command.SearchFKCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapGet("/yapi/getMetaDataDocumentoFiscal", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "DocumentoFiscal",
        entityDescription = "Documento Fiscal",
        source = new
        {
            kind = "table",
            name = "DocumentoFiscal"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/DocumentoFiscal/ReadDocumentoFiscal",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "produtofiscal", label = "Produto Fiscal", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 55, display = "NFe" }, new { value = 57, display = "CTe" }, new { value = 58, display = "MDFe" },}, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "serie", label = "Serie", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "numero", label = "Numero", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "ufemitente", label = "UF Emitente", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentedocumento", label = "Emitente Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "destinatariodocumento", label = "Destinatario Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlstoragekey", label = "XML", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlhash", label = "Hash XML", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "protocoloautorizacao", label = "Protocolo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "codigoretorno", label = "cStat", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mensagemretorno", label = "xMotivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebido" }, new { value = 2, display = "Preparado" }, new { value = 3, display = "Enviado" }, new { value = 4, display = "Autorizado" }, new { value = 5, display = "Rejeitado" }, new { value = 6, display = "Cancelado" }, new { value = 7, display = "FalhaTecnica" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "produtofiscal", label = "Produto Fiscal", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 55, display = "NFe" }, new { value = 57, display = "CTe" }, new { value = 58, display = "MDFe" },}, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "serie", label = "Serie", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "numero", label = "Numero", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "ufemitente", label = "UF Emitente", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentedocumento", label = "Emitente Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "destinatariodocumento", label = "Destinatario Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlstoragekey", label = "XML", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlhash", label = "Hash XML", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "protocoloautorizacao", label = "Protocolo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "codigoretorno", label = "cStat", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mensagemretorno", label = "xMotivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebido" }, new { value = 2, display = "Preparado" }, new { value = 3, display = "Enviado" }, new { value = 4, display = "Autorizado" }, new { value = 5, display = "Rejeitado" }, new { value = 6, display = "Cancelado" }, new { value = 7, display = "FalhaTecnica" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "produtofiscal", label = "Produto Fiscal", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 55, display = "NFe" }, new { value = 57, display = "CTe" }, new { value = 58, display = "MDFe" },}, },
            new { id = "chaveacesso", label = "Chave de Acesso", type = "string", required = false, editable = true, maxLength = 44, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "serie", label = "Serie", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "numero", label = "Numero", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ambiente", label = "Ambiente", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
            new { id = "ufemitente", label = "UF Emitente", type = "string", required = false, editable = true, maxLength = 2, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emitentedocumento", label = "Emitente Documento", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "destinatariodocumento", label = "Destinatario Documento", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "xmlstoragekey", label = "XML", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Arquivos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "xmlhash", label = "Hash XML", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Arquivos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "protocoloautorizacao", label = "Protocolo", type = "string", required = false, editable = true, maxLength = 30, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "codigoretorno", label = "cStat", type = "string", required = false, editable = true, maxLength = 10, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "mensagemretorno", label = "xMotivo", type = "string", required = false, editable = true, maxLength = 1000, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebido" }, new { value = 2, display = "Preparado" }, new { value = 3, display = "Enviado" }, new { value = 4, display = "Autorizado" }, new { value = 5, display = "Rejeitado" }, new { value = 6, display = "Cancelado" }, new { value = 7, display = "FalhaTecnica" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/DocumentoFiscal/PostDocumentoFiscal",
            read = "/DocumentoFiscal/ReadDocumentoFiscal",
            update = "/DocumentoFiscal/PutDocumentoFiscal",
            delete = "/DocumentoFiscal/DeleteDocumentoFiscal"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataDocumentoFiscalOriginario", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "DocumentoFiscalOriginario",
        entityDescription = "Documento Fiscal Originario",
        source = new
        {
            kind = "table",
            name = "DocumentoFiscalOriginario"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/DocumentoFiscalOriginario/ReadDocumentoFiscalOriginario",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentofiscalid", label = "Documento Fiscal", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourceapplication", label = "Aplicacao Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourcemodule", label = "Modulo Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourcemessageid", label = "Mensagem Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tipodocumento", label = "Tipo Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "numero", label = "Numero", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "serie", label = "Serie", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentedocumento", label = "Emitente Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "destinatariodocumento", label = "Destinatario Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valordocumento", label = "Valor Documento", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "volume", label = "Volume", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "snapshotjson", label = "Snapshot", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebido" }, new { value = 2, display = "Vinculado" }, new { value = 3, display = "Rejeitado" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentofiscalid", label = "Documento Fiscal", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourceapplication", label = "Aplicacao Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourcemodule", label = "Modulo Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourcemessageid", label = "Mensagem Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tipodocumento", label = "Tipo Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "numero", label = "Numero", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "serie", label = "Serie", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentedocumento", label = "Emitente Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "destinatariodocumento", label = "Destinatario Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valordocumento", label = "Valor Documento", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "volume", label = "Volume", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "snapshotjson", label = "Snapshot", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebido" }, new { value = 2, display = "Vinculado" }, new { value = 3, display = "Rejeitado" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                documentofiscalid = "/DocumentoFiscalOriginario/DocumentoFiscalOriginarioReadFKDocumentoFiscalId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "documentofiscalid", label = "Documento Fiscal", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sourceapplication", label = "Aplicacao Origem", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sourcemodule", label = "Modulo Origem", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sourcemessageid", label = "Mensagem Origem", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tipodocumento", label = "Tipo Documento", type = "string", required = true, editable = true, maxLength = 30, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "chaveacesso", label = "Chave de Acesso", type = "string", required = false, editable = true, maxLength = 44, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "numero", label = "Numero", type = "string", required = false, editable = true, maxLength = 30, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "serie", label = "Serie", type = "string", required = false, editable = true, maxLength = 10, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emitentedocumento", label = "Emitente Documento", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "destinatariodocumento", label = "Destinatario Documento", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valordocumento", label = "Valor Documento", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "volume", label = "Volume", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "snapshotjson", label = "Snapshot", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Snapshot", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebido" }, new { value = 2, display = "Vinculado" }, new { value = 3, display = "Rejeitado" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 documentofiscalid = "/DocumentoFiscalOriginario/DocumentoFiscalOriginarioReadFKDocumentoFiscalId",
            create = "/DocumentoFiscalOriginario/PostDocumentoFiscalOriginario",
            read = "/DocumentoFiscalOriginario/ReadDocumentoFiscalOriginario",
            update = "/DocumentoFiscalOriginario/PutDocumentoFiscalOriginario",
            delete = "/DocumentoFiscalOriginario/DeleteDocumentoFiscalOriginario"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataNFeProdutoSnapshot", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "NFeProdutoSnapshot",
        entityDescription = "NF-e de Produto",
        source = new
        {
            kind = "table",
            name = "NFeProdutoSnapshot"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/NFeProdutoSnapshot/ReadNFeProdutoSnapshot",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentofiscaloriginarioid", label = "Documento Originario", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscalOriginario", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cargaid", label = "Carga", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pedidoid", label = "Pedido", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentedocumento", label = "Emitente Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "destinatariodocumento", label = "Destinatario Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uforigem", label = "UF Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufdestino", label = "UF Destino", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipioorigemcodigoibge", label = "Municipio Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipiodestinocodigoibge", label = "Municipio Destino", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valordocumento", label = "Valor Documento", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "volume", label = "Volume", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlstoragekey", label = "XML", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "snapshotjson", label = "Snapshot", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebida" }, new { value = 2, display = "DisponivelParaCTe" }, new { value = 3, display = "VinculadaAoCTe" }, new { value = 4, display = "Rejeitada" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentofiscaloriginarioid", label = "Documento Originario", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscalOriginario", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cargaid", label = "Carga", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pedidoid", label = "Pedido", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentedocumento", label = "Emitente Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "destinatariodocumento", label = "Destinatario Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uforigem", label = "UF Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufdestino", label = "UF Destino", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipioorigemcodigoibge", label = "Municipio Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipiodestinocodigoibge", label = "Municipio Destino", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valordocumento", label = "Valor Documento", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "volume", label = "Volume", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlstoragekey", label = "XML", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "snapshotjson", label = "Snapshot", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebida" }, new { value = 2, display = "DisponivelParaCTe" }, new { value = 3, display = "VinculadaAoCTe" }, new { value = 4, display = "Rejeitada" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                documentofiscaloriginarioid = "/NFeProdutoSnapshot/NFeProdutoSnapshotReadFKDocumentoFiscalOriginarioId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "documentofiscaloriginarioid", label = "Documento Originario", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscalOriginario", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cargaid", label = "Carga", type = "string", required = false, editable = true, maxLength = 80, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "pedidoid", label = "Pedido", type = "string", required = false, editable = true, maxLength = 80, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "chaveacesso", label = "Chave de Acesso", type = "string", required = true, editable = true, maxLength = 44, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emitentedocumento", label = "Emitente Documento", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "destinatariodocumento", label = "Destinatario Documento", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "uforigem", label = "UF Origem", type = "string", required = false, editable = true, maxLength = 2, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ufdestino", label = "UF Destino", type = "string", required = false, editable = true, maxLength = 2, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "municipioorigemcodigoibge", label = "Municipio Origem", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "municipiodestinocodigoibge", label = "Municipio Destino", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valordocumento", label = "Valor Documento", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "volume", label = "Volume", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "xmlstoragekey", label = "XML", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Arquivos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "snapshotjson", label = "Snapshot", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Snapshot", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebida" }, new { value = 2, display = "DisponivelParaCTe" }, new { value = 3, display = "VinculadaAoCTe" }, new { value = 4, display = "Rejeitada" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 documentofiscaloriginarioid = "/NFeProdutoSnapshot/NFeProdutoSnapshotReadFKDocumentoFiscalOriginarioId",
            create = "/NFeProdutoSnapshot/PostNFeProdutoSnapshot",
            read = "/NFeProdutoSnapshot/ReadNFeProdutoSnapshot",
            update = "/NFeProdutoSnapshot/PutNFeProdutoSnapshot",
            delete = "/NFeProdutoSnapshot/DeleteNFeProdutoSnapshot"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataCTeEntradaOficial", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "CTeEntradaOficial",
        entityDescription = "Entrada Oficial CT-e",
        source = new
        {
            kind = "table",
            name = "CTeEntradaOficial"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/CTeEntradaOficial/ReadCTeEntradaOficial",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourceapplication", label = "Aplicacao Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourcemodule", label = "Modulo Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourcemessageid", label = "Mensagem Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "messagetype", label = "Tipo da Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "messageversion", label = "Versao da Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "receivedatutc", label = "Recebido em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payloadhash", label = "Hash do Payload", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payloadstoragekey", label = "Storage do Payload", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status da Entrada", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebida" }, new { value = 2, display = "Normalizada" }, new { value = 3, display = "Rejeitada" }, new { value = 4, display = "Processada" }, new { value = 5, display = "Falha" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourceapplication", label = "Aplicacao Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourcemodule", label = "Modulo Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourcemessageid", label = "Mensagem Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "messagetype", label = "Tipo da Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "messageversion", label = "Versao da Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "receivedatutc", label = "Recebido em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payloadhash", label = "Hash do Payload", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payloadstoragekey", label = "Storage do Payload", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status da Entrada", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebida" }, new { value = 2, display = "Normalizada" }, new { value = 3, display = "Rejeitada" }, new { value = 4, display = "Processada" }, new { value = 5, display = "Falha" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sourceapplication", label = "Aplicacao Origem", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sourcemodule", label = "Modulo Origem", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sourcemessageid", label = "Mensagem Origem", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "messagetype", label = "Tipo da Mensagem", type = "string", required = true, editable = true, maxLength = 120, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "messageversion", label = "Versao da Mensagem", type = "string", required = true, editable = true, maxLength = 20, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "receivedatutc", label = "Recebido em UTC", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "payloadhash", label = "Hash do Payload", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Payload", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "payloadstoragekey", label = "Storage do Payload", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Payload", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status da Entrada", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebida" }, new { value = 2, display = "Normalizada" }, new { value = 3, display = "Rejeitada" }, new { value = 4, display = "Processada" }, new { value = 5, display = "Falha" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/CTeEntradaOficial/PostCTeEntradaOficial",
            read = "/CTeEntradaOficial/ReadCTeEntradaOficial",
            update = "/CTeEntradaOficial/PutCTeEntradaOficial",
            delete = "/CTeEntradaOficial/DeleteCTeEntradaOficial"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataCTeRomaneioConsolidado", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "CTeRomaneioConsolidado",
        entityDescription = "Romaneio Consolidado Para CT-e",
        source = new
        {
            kind = "table",
            name = "CTeRomaneioConsolidado"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/CTeRomaneioConsolidado/ReadCTeRomaneioConsolidado",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entradaoficialid", label = "Entrada Oficial", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeEntradaOficial", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "romaneioid", label = "Romaneio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cargaid", label = "Carga", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "consolidadoemutc", label = "Consolidado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufinicio", label = "UF Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uffim", label = "UF Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipioiniciocodigoibge", label = "Municipio Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipiofimcodigoibge", label = "Municipio Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentedocumento", label = "Emitente Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tomadordocumento", label = "Tomador Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "rotasnapshotjson", label = "Snapshot da Rota", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cargasnapshotjson", label = "Snapshot da Carga", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "preferenciasfiscaisjson", label = "Preferencias Fiscais", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status do Romaneio", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebido" }, new { value = 2, display = "SolicitacaoCriada" }, new { value = 3, display = "PendenteDados" }, new { value = 4, display = "Rejeitado" }, new { value = 5, display = "Processado" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entradaoficialid", label = "Entrada Oficial", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeEntradaOficial", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "romaneioid", label = "Romaneio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cargaid", label = "Carga", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "consolidadoemutc", label = "Consolidado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufinicio", label = "UF Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uffim", label = "UF Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipioiniciocodigoibge", label = "Municipio Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipiofimcodigoibge", label = "Municipio Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentedocumento", label = "Emitente Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tomadordocumento", label = "Tomador Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "rotasnapshotjson", label = "Snapshot da Rota", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cargasnapshotjson", label = "Snapshot da Carga", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "preferenciasfiscaisjson", label = "Preferencias Fiscais", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status do Romaneio", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebido" }, new { value = 2, display = "SolicitacaoCriada" }, new { value = 3, display = "PendenteDados" }, new { value = 4, display = "Rejeitado" }, new { value = 5, display = "Processado" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                entradaoficialid = "/CTeRomaneioConsolidado/CTeRomaneioConsolidadoReadFKEntradaOficialId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entradaoficialid", label = "Entrada Oficial", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataCTeEntradaOficial", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "romaneioid", label = "Romaneio", type = "string", required = true, editable = true, maxLength = 80, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cargaid", label = "Carga", type = "string", required = false, editable = true, maxLength = 80, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "consolidadoemutc", label = "Consolidado em UTC", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ufinicio", label = "UF Inicio", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "uffim", label = "UF Fim", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "municipioiniciocodigoibge", label = "Municipio Inicio", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "municipiofimcodigoibge", label = "Municipio Fim", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emitentedocumento", label = "Emitente Documento", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tomadordocumento", label = "Tomador Documento", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "rotasnapshotjson", label = "Snapshot da Rota", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Snapshot", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cargasnapshotjson", label = "Snapshot da Carga", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Snapshot", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "preferenciasfiscaisjson", label = "Preferencias Fiscais", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Snapshot", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status do Romaneio", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebido" }, new { value = 2, display = "SolicitacaoCriada" }, new { value = 3, display = "PendenteDados" }, new { value = 4, display = "Rejeitado" }, new { value = 5, display = "Processado" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 entradaoficialid = "/CTeRomaneioConsolidado/CTeRomaneioConsolidadoReadFKEntradaOficialId",
            create = "/CTeRomaneioConsolidado/PostCTeRomaneioConsolidado",
            read = "/CTeRomaneioConsolidado/ReadCTeRomaneioConsolidado",
            update = "/CTeRomaneioConsolidado/PutCTeRomaneioConsolidado",
            delete = "/CTeRomaneioConsolidado/DeleteCTeRomaneioConsolidado"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataCTeSolicitacaoFiscal", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "CTeSolicitacaoFiscal",
        entityDescription = "Solicitacao Fiscal CT-e",
        source = new
        {
            kind = "table",
            name = "CTeSolicitacaoFiscal"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/CTeSolicitacaoFiscal/ReadCTeSolicitacaoFiscal",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entradaoficialid", label = "Entrada Oficial", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeEntradaOficial", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "romaneioconsolidadoid", label = "Romaneio Consolidado", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeRomaneioConsolidado", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "ufemitente", label = "UF Emitente", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentedocumento", label = "Emitente Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "produtofiscal", label = "Produto Fiscal", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 57, display = "CTe" },}, },
                new { id = "tipocte", label = "Tipo CT-e", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Normal" }, new { value = 1, display = "Complementar" }, new { value = 2, display = "Anulacao" }, new { value = 3, display = "Substituicao" },}, },
                new { id = "tiposervico", label = "Tipo Servico", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Normal" }, new { value = 1, display = "Subcontratacao" }, new { value = 2, display = "Redespacho" }, new { value = 3, display = "RedespachoIntermediario" }, new { value = 4, display = "Multimodal" },}, },
                new { id = "modal", label = "Modal", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Rodoviario" }, new { value = 2, display = "Aereo" }, new { value = 3, display = "Aquaviario" }, new { value = 4, display = "Ferroviario" }, new { value = 5, display = "Dutoviario" }, new { value = 6, display = "Multimodal" },}, },
                new { id = "globalizado", label = "Globalizado", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Nao" }, new { value = 1, display = "Sim" },}, },
                new { id = "ufinicio", label = "UF Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uffim", label = "UF Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipioiniciocodigoibge", label = "Municipio Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipiofimcodigoibge", label = "Municipio Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorservico", label = "Valor Servico", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorcarga", label = "Valor Carga", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "preferenciasmanifestojson", label = "Preferencias Manifesto", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status da Solicitacao", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Aberta" }, new { value = 2, display = "Classificada" }, new { value = 3, display = "ProntaParaEmissao" }, new { value = 4, display = "Autorizada" }, new { value = 5, display = "Rejeitada" }, new { value = 6, display = "FalhaTecnica" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entradaoficialid", label = "Entrada Oficial", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeEntradaOficial", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "romaneioconsolidadoid", label = "Romaneio Consolidado", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeRomaneioConsolidado", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "ufemitente", label = "UF Emitente", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentedocumento", label = "Emitente Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "produtofiscal", label = "Produto Fiscal", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 57, display = "CTe" },}, },
                new { id = "tipocte", label = "Tipo CT-e", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Normal" }, new { value = 1, display = "Complementar" }, new { value = 2, display = "Anulacao" }, new { value = 3, display = "Substituicao" },}, },
                new { id = "tiposervico", label = "Tipo Servico", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Normal" }, new { value = 1, display = "Subcontratacao" }, new { value = 2, display = "Redespacho" }, new { value = 3, display = "RedespachoIntermediario" }, new { value = 4, display = "Multimodal" },}, },
                new { id = "modal", label = "Modal", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Rodoviario" }, new { value = 2, display = "Aereo" }, new { value = 3, display = "Aquaviario" }, new { value = 4, display = "Ferroviario" }, new { value = 5, display = "Dutoviario" }, new { value = 6, display = "Multimodal" },}, },
                new { id = "globalizado", label = "Globalizado", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Nao" }, new { value = 1, display = "Sim" },}, },
                new { id = "ufinicio", label = "UF Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uffim", label = "UF Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipioiniciocodigoibge", label = "Municipio Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipiofimcodigoibge", label = "Municipio Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorservico", label = "Valor Servico", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorcarga", label = "Valor Carga", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "preferenciasmanifestojson", label = "Preferencias Manifesto", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status da Solicitacao", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Aberta" }, new { value = 2, display = "Classificada" }, new { value = 3, display = "ProntaParaEmissao" }, new { value = 4, display = "Autorizada" }, new { value = 5, display = "Rejeitada" }, new { value = 6, display = "FalhaTecnica" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                entradaoficialid = "/CTeSolicitacaoFiscal/CTeSolicitacaoFiscalReadFKEntradaOficialId",
                romaneioconsolidadoid = "/CTeSolicitacaoFiscal/CTeSolicitacaoFiscalReadFKRomaneioConsolidadoId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entradaoficialid", label = "Entrada Oficial", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataCTeEntradaOficial", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "romaneioconsolidadoid", label = "Romaneio Consolidado", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataCTeRomaneioConsolidado", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ambiente", label = "Ambiente", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
            new { id = "ufemitente", label = "UF Emitente", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emitentedocumento", label = "Emitente Documento", type = "string", required = true, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "produtofiscal", label = "Produto Fiscal", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 57, display = "CTe" },}, },
            new { id = "tipocte", label = "Tipo CT-e", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Normal" }, new { value = 1, display = "Complementar" }, new { value = 2, display = "Anulacao" }, new { value = 3, display = "Substituicao" },}, },
            new { id = "tiposervico", label = "Tipo Servico", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Servico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Normal" }, new { value = 1, display = "Subcontratacao" }, new { value = 2, display = "Redespacho" }, new { value = 3, display = "RedespachoIntermediario" }, new { value = 4, display = "Multimodal" },}, },
            new { id = "modal", label = "Modal", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Servico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Rodoviario" }, new { value = 2, display = "Aereo" }, new { value = 3, display = "Aquaviario" }, new { value = 4, display = "Ferroviario" }, new { value = 5, display = "Dutoviario" }, new { value = 6, display = "Multimodal" },}, },
            new { id = "globalizado", label = "Globalizado", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Servico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Nao" }, new { value = 1, display = "Sim" },}, },
            new { id = "ufinicio", label = "UF Inicio", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "uffim", label = "UF Fim", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "municipioiniciocodigoibge", label = "Municipio Inicio", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "municipiofimcodigoibge", label = "Municipio Fim", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valorservico", label = "Valor Servico", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valorcarga", label = "Valor Carga", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "preferenciasmanifestojson", label = "Preferencias Manifesto", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Snapshot", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status da Solicitacao", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Aberta" }, new { value = 2, display = "Classificada" }, new { value = 3, display = "ProntaParaEmissao" }, new { value = 4, display = "Autorizada" }, new { value = 5, display = "Rejeitada" }, new { value = 6, display = "FalhaTecnica" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 entradaoficialid = "/CTeSolicitacaoFiscal/CTeSolicitacaoFiscalReadFKEntradaOficialId",
                 romaneioconsolidadoid = "/CTeSolicitacaoFiscal/CTeSolicitacaoFiscalReadFKRomaneioConsolidadoId",
            create = "/CTeSolicitacaoFiscal/PostCTeSolicitacaoFiscal",
            read = "/CTeSolicitacaoFiscal/ReadCTeSolicitacaoFiscal",
            update = "/CTeSolicitacaoFiscal/PutCTeSolicitacaoFiscal",
            delete = "/CTeSolicitacaoFiscal/DeleteCTeSolicitacaoFiscal"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataCTeDocumentoOriginario", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "CTeDocumentoOriginario",
        entityDescription = "Documento Originario CT-e",
        source = new
        {
            kind = "table",
            name = "CTeDocumentoOriginario"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/CTeDocumentoOriginario/ReadCTeDocumentoOriginario",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ctesolicitacaofiscalid", label = "Solicitacao CT-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentofiscaloriginarioid", label = "Documento Originario", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscalOriginario", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tipodocumento", label = "Tipo Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "numero", label = "Numero", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "serie", label = "Serie", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentedocumento", label = "Emitente Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "destinatariodocumento", label = "Destinatario Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valordocumento", label = "Valor Documento", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "snapshotjson", label = "Snapshot", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ctesolicitacaofiscalid", label = "Solicitacao CT-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentofiscaloriginarioid", label = "Documento Originario", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscalOriginario", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tipodocumento", label = "Tipo Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "numero", label = "Numero", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "serie", label = "Serie", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentedocumento", label = "Emitente Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "destinatariodocumento", label = "Destinatario Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valordocumento", label = "Valor Documento", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "snapshotjson", label = "Snapshot", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                ctesolicitacaofiscalid = "/CTeDocumentoOriginario/CTeDocumentoOriginarioReadFKCTeSolicitacaoFiscalId",
                documentofiscaloriginarioid = "/CTeDocumentoOriginario/CTeDocumentoOriginarioReadFKDocumentoFiscalOriginarioId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ctesolicitacaofiscalid", label = "Solicitacao CT-e", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataCTeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "documentofiscaloriginarioid", label = "Documento Originario", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscalOriginario", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tipodocumento", label = "Tipo Documento", type = "string", required = true, editable = true, maxLength = 30, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "chaveacesso", label = "Chave de Acesso", type = "string", required = false, editable = true, maxLength = 44, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "numero", label = "Numero", type = "string", required = false, editable = true, maxLength = 30, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "serie", label = "Serie", type = "string", required = false, editable = true, maxLength = 10, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emitentedocumento", label = "Emitente Documento", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "destinatariodocumento", label = "Destinatario Documento", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valordocumento", label = "Valor Documento", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "snapshotjson", label = "Snapshot", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Snapshot", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 ctesolicitacaofiscalid = "/CTeDocumentoOriginario/CTeDocumentoOriginarioReadFKCTeSolicitacaoFiscalId",
                 documentofiscaloriginarioid = "/CTeDocumentoOriginario/CTeDocumentoOriginarioReadFKDocumentoFiscalOriginarioId",
            create = "/CTeDocumentoOriginario/PostCTeDocumentoOriginario",
            read = "/CTeDocumentoOriginario/ReadCTeDocumentoOriginario",
            update = "/CTeDocumentoOriginario/PutCTeDocumentoOriginario",
            delete = "/CTeDocumentoOriginario/DeleteCTeDocumentoOriginario"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataCTeComplementoIcmsFiscal", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "CTeComplementoIcmsFiscal",
        entityDescription = "Complemento de ICMS CT-e",
        source = new
        {
            kind = "table",
            name = "CTeComplementoIcmsFiscal"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/CTeComplementoIcmsFiscal/ReadCTeComplementoIcmsFiscal",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ctesolicitacaofiscalid", label = "Solicitacao CT-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorprestacaocomplementar", label = "Valor Prestacao Complementar", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cst", label = "CST ICMS", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorbasecalculo", label = "Base de Calculo ICMS", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "aliquotaicms", label = "Aliquota ICMS", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valoricms", label = "Valor ICMS", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ctesolicitacaofiscalid", label = "Solicitacao CT-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorprestacaocomplementar", label = "Valor Prestacao Complementar", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cst", label = "CST ICMS", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorbasecalculo", label = "Base de Calculo ICMS", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "aliquotaicms", label = "Aliquota ICMS", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valoricms", label = "Valor ICMS", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                ctesolicitacaofiscalid = "/CTeComplementoIcmsFiscal/CTeComplementoIcmsFiscalReadFKCTeSolicitacaoFiscalId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ctesolicitacaofiscalid", label = "Solicitacao CT-e", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataCTeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valorprestacaocomplementar", label = "Valor Prestacao Complementar", type = "Decimal", required = true, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cst", label = "CST ICMS", type = "string", required = true, editable = true, maxLength = 3, displaygroup = "ICMS", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valorbasecalculo", label = "Base de Calculo ICMS", type = "Decimal", required = true, editable = true, maxLength = 0, displaygroup = "ICMS", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "aliquotaicms", label = "Aliquota ICMS", type = "Decimal", required = true, editable = true, maxLength = 0, displaygroup = "ICMS", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valoricms", label = "Valor ICMS", type = "Decimal", required = true, editable = true, maxLength = 0, displaygroup = "ICMS", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 ctesolicitacaofiscalid = "/CTeComplementoIcmsFiscal/CTeComplementoIcmsFiscalReadFKCTeSolicitacaoFiscalId",
            create = "/CTeComplementoIcmsFiscal/PostCTeComplementoIcmsFiscal",
            read = "/CTeComplementoIcmsFiscal/ReadCTeComplementoIcmsFiscal",
            update = "/CTeComplementoIcmsFiscal/PutCTeComplementoIcmsFiscal",
            delete = "/CTeComplementoIcmsFiscal/DeleteCTeComplementoIcmsFiscal"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataCTeParticipanteSnapshot", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "CTeParticipanteSnapshot",
        entityDescription = "Participante CT-e",
        source = new
        {
            kind = "table",
            name = "CTeParticipanteSnapshot"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/CTeParticipanteSnapshot/ReadCTeParticipanteSnapshot",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ctesolicitacaofiscalid", label = "Solicitacao CT-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "papel", label = "Papel", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documento", label = "Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "inscricaoestadual", label = "Inscricao Estadual", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uf", label = "UF", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipiocodigoibge", label = "Municipio IBGE", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "enderecojson", label = "Endereco", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ctesolicitacaofiscalid", label = "Solicitacao CT-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "papel", label = "Papel", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documento", label = "Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "inscricaoestadual", label = "Inscricao Estadual", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uf", label = "UF", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipiocodigoibge", label = "Municipio IBGE", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "enderecojson", label = "Endereco", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                ctesolicitacaofiscalid = "/CTeParticipanteSnapshot/CTeParticipanteSnapshotReadFKCTeSolicitacaoFiscalId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ctesolicitacaofiscalid", label = "Solicitacao CT-e", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataCTeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "papel", label = "Papel", type = "string", required = true, editable = true, maxLength = 40, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "documento", label = "Documento", type = "string", required = true, editable = true, maxLength = 14, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nome", label = "Nome", type = "string", required = false, editable = true, maxLength = 200, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "inscricaoestadual", label = "Inscricao Estadual", type = "string", required = false, editable = true, maxLength = 30, displaygroup = "Fiscal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "uf", label = "UF", type = "string", required = false, editable = true, maxLength = 2, displaygroup = "Endereco", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "municipiocodigoibge", label = "Municipio IBGE", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Endereco", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "enderecojson", label = "Endereco", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Endereco", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 ctesolicitacaofiscalid = "/CTeParticipanteSnapshot/CTeParticipanteSnapshotReadFKCTeSolicitacaoFiscalId",
            create = "/CTeParticipanteSnapshot/PostCTeParticipanteSnapshot",
            read = "/CTeParticipanteSnapshot/ReadCTeParticipanteSnapshot",
            update = "/CTeParticipanteSnapshot/PutCTeParticipanteSnapshot",
            delete = "/CTeParticipanteSnapshot/DeleteCTeParticipanteSnapshot"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataCTeTentativaEmissao", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "CTeTentativaEmissao",
        entityDescription = "Tentativa de Emissao CT-e",
        source = new
        {
            kind = "table",
            name = "CTeTentativaEmissao"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/CTeTentativaEmissao/ReadCTeTentativaEmissao",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ctesolicitacaofiscalid", label = "Solicitacao CT-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "numero", label = "Numero", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "serie", label = "Serie", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tentativa", label = "Tentativa", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlassinadostoragekey", label = "XML Assinado", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlprocstoragekey", label = "procCTe", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlhash", label = "Hash XML", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "codigoretorno", label = "cStat", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mensagemretorno", label = "xMotivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "protocoloautorizacao", label = "Protocolo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "enviadoemutc", label = "Enviado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "autorizadoemutc", label = "Autorizado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status da Emissao", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Pendente" }, new { value = 2, display = "Enviado" }, new { value = 3, display = "Autorizado" }, new { value = 4, display = "Rejeitado" }, new { value = 5, display = "FalhaTecnica" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ctesolicitacaofiscalid", label = "Solicitacao CT-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "numero", label = "Numero", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "serie", label = "Serie", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tentativa", label = "Tentativa", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlassinadostoragekey", label = "XML Assinado", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlprocstoragekey", label = "procCTe", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlhash", label = "Hash XML", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "codigoretorno", label = "cStat", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mensagemretorno", label = "xMotivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "protocoloautorizacao", label = "Protocolo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "enviadoemutc", label = "Enviado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "autorizadoemutc", label = "Autorizado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status da Emissao", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Pendente" }, new { value = 2, display = "Enviado" }, new { value = 3, display = "Autorizado" }, new { value = 4, display = "Rejeitado" }, new { value = 5, display = "FalhaTecnica" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                ctesolicitacaofiscalid = "/CTeTentativaEmissao/CTeTentativaEmissaoReadFKCTeSolicitacaoFiscalId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ctesolicitacaofiscalid", label = "Solicitacao CT-e", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataCTeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "chaveacesso", label = "Chave de Acesso", type = "string", required = false, editable = true, maxLength = 44, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "numero", label = "Numero", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "serie", label = "Serie", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tentativa", label = "Tentativa", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "xmlassinadostoragekey", label = "XML Assinado", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Arquivos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "xmlprocstoragekey", label = "procCTe", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Arquivos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "xmlhash", label = "Hash XML", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Arquivos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "codigoretorno", label = "cStat", type = "string", required = false, editable = true, maxLength = 10, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "mensagemretorno", label = "xMotivo", type = "string", required = false, editable = true, maxLength = 1000, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "protocoloautorizacao", label = "Protocolo", type = "string", required = false, editable = true, maxLength = 30, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "enviadoemutc", label = "Enviado em UTC", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "autorizadoemutc", label = "Autorizado em UTC", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status da Emissao", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Pendente" }, new { value = 2, display = "Enviado" }, new { value = 3, display = "Autorizado" }, new { value = 4, display = "Rejeitado" }, new { value = 5, display = "FalhaTecnica" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 ctesolicitacaofiscalid = "/CTeTentativaEmissao/CTeTentativaEmissaoReadFKCTeSolicitacaoFiscalId",
            create = "/CTeTentativaEmissao/PostCTeTentativaEmissao",
            read = "/CTeTentativaEmissao/ReadCTeTentativaEmissao",
            update = "/CTeTentativaEmissao/PutCTeTentativaEmissao",
            delete = "/CTeTentativaEmissao/DeleteCTeTentativaEmissao"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataCTeSaidaMDFe", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "CTeSaidaMDFe",
        entityDescription = "Saida CT-e para MDF-e",
        source = new
        {
            kind = "table",
            name = "CTeSaidaMDFe"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/CTeSaidaMDFe/ReadCTeSaidaMDFe",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ctetentativaemissaoid", label = "Tentativa CT-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeTentativaEmissao", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacessocte", label = "Chave CT-e", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "snapshothash", label = "Hash Snapshot", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "outboxmessageid", label = "Mensagem Outbox", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "publicadoemutc", label = "Publicado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ultimoerro", label = "Ultimo Erro", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status da Saida", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "AguardandoPublicacao" }, new { value = 2, display = "PublicadoOutbox" }, new { value = 3, display = "EntregueInboxMDFe" }, new { value = 4, display = "ConsumidoPeloMDFe" }, new { value = 5, display = "FalhaNaEntrega" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ctetentativaemissaoid", label = "Tentativa CT-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCTeTentativaEmissao", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacessocte", label = "Chave CT-e", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "snapshothash", label = "Hash Snapshot", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "outboxmessageid", label = "Mensagem Outbox", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "publicadoemutc", label = "Publicado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ultimoerro", label = "Ultimo Erro", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status da Saida", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "AguardandoPublicacao" }, new { value = 2, display = "PublicadoOutbox" }, new { value = 3, display = "EntregueInboxMDFe" }, new { value = 4, display = "ConsumidoPeloMDFe" }, new { value = 5, display = "FalhaNaEntrega" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                ctetentativaemissaoid = "/CTeSaidaMDFe/CTeSaidaMDFeReadFKCTeTentativaEmissaoId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ctetentativaemissaoid", label = "Tentativa CT-e", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataCTeTentativaEmissao", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "chaveacessocte", label = "Chave CT-e", type = "string", required = true, editable = true, maxLength = 44, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "snapshothash", label = "Hash Snapshot", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Snapshot", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "outboxmessageid", label = "Mensagem Outbox", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Entrega", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "publicadoemutc", label = "Publicado em UTC", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Entrega", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ultimoerro", label = "Ultimo Erro", type = "string", required = false, editable = true, maxLength = 2000, displaygroup = "Entrega", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status da Saida", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "AguardandoPublicacao" }, new { value = 2, display = "PublicadoOutbox" }, new { value = 3, display = "EntregueInboxMDFe" }, new { value = 4, display = "ConsumidoPeloMDFe" }, new { value = 5, display = "FalhaNaEntrega" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 ctetentativaemissaoid = "/CTeSaidaMDFe/CTeSaidaMDFeReadFKCTeTentativaEmissaoId",
            create = "/CTeSaidaMDFe/PostCTeSaidaMDFe",
            read = "/CTeSaidaMDFe/ReadCTeSaidaMDFe",
            update = "/CTeSaidaMDFe/PutCTeSaidaMDFe",
            delete = "/CTeSaidaMDFe/DeleteCTeSaidaMDFe"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataMDFe", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "MDFe",
        entityDescription = "MDF-e",
        source = new
        {
            kind = "table",
            name = "MDFe"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/MDFe/ReadMDFe",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "serie", label = "Serie", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "numero", label = "Numero", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufcarregamento", label = "UF de Carregamento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufdescarregamento", label = "UF de Descarregamento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "placaveiculo", label = "Placa do Veiculo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitidoem", label = "Emitido em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "autorizadoem", label = "Autorizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "iniciadoem", label = "Inicio do Transporte", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "encerradoem", label = "Encerrado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canceladoem", label = "Cancelado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "situacao", label = "Situacao do MDF-e", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Autorizado" }, new { value = 2, display = "EmTransporte" }, new { value = 3, display = "Encerrado" }, new { value = 4, display = "Cancelado" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "serie", label = "Serie", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "numero", label = "Numero", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufcarregamento", label = "UF de Carregamento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufdescarregamento", label = "UF de Descarregamento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "placaveiculo", label = "Placa do Veiculo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitidoem", label = "Emitido em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "autorizadoem", label = "Autorizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "iniciadoem", label = "Inicio do Transporte", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "encerradoem", label = "Encerrado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canceladoem", label = "Cancelado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "situacao", label = "Situacao do MDF-e", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Autorizado" }, new { value = 2, display = "EmTransporte" }, new { value = 3, display = "Encerrado" }, new { value = 4, display = "Cancelado" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "chaveacesso", label = "Chave de Acesso", type = "string", required = true, editable = true, maxLength = 44, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "serie", label = "Serie", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "numero", label = "Numero", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ufcarregamento", label = "UF de Carregamento", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ufdescarregamento", label = "UF de Descarregamento", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "placaveiculo", label = "Placa do Veiculo", type = "string", required = true, editable = true, maxLength = 7, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emitidoem", label = "Emitido em", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "autorizadoem", label = "Autorizado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "iniciadoem", label = "Inicio do Transporte", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "encerradoem", label = "Encerrado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "canceladoem", label = "Cancelado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "situacao", label = "Situacao do MDF-e", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Autorizado" }, new { value = 2, display = "EmTransporte" }, new { value = 3, display = "Encerrado" }, new { value = 4, display = "Cancelado" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/MDFe/PostMDFe",
            read = "/MDFe/ReadMDFe",
            update = "/MDFe/PutMDFe",
            delete = "/MDFe/DeleteMDFe"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataMDFeSolicitacaoFiscal", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "MDFeSolicitacaoFiscal",
        entityDescription = "Solicitacao Fiscal MDF-e",
        source = new
        {
            kind = "table",
            name = "MDFeSolicitacaoFiscal"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/MDFeSolicitacaoFiscal/ReadMDFeSolicitacaoFiscal",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cargaid", label = "Carga", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "ufcarregamento", label = "UF de Carregamento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufdescarregamento", label = "UF de Descarregamento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "placaveiculo", label = "Placa do Veiculo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "condutordocumento", label = "Documento do Condutor", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentosoriginariosjson", label = "Documentos Originarios", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "transportesnapshotjson", label = "Snapshot Transporte", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Aberta" }, new { value = 2, display = "ProntaParaEmissao" }, new { value = 3, display = "Autorizada" }, new { value = 4, display = "Rejeitada" }, new { value = 5, display = "FalhaTecnica" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cargaid", label = "Carga", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "ufcarregamento", label = "UF de Carregamento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufdescarregamento", label = "UF de Descarregamento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "placaveiculo", label = "Placa do Veiculo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "condutordocumento", label = "Documento do Condutor", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentosoriginariosjson", label = "Documentos Originarios", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "transportesnapshotjson", label = "Snapshot Transporte", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Aberta" }, new { value = 2, display = "ProntaParaEmissao" }, new { value = 3, display = "Autorizada" }, new { value = 4, display = "Rejeitada" }, new { value = 5, display = "FalhaTecnica" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cargaid", label = "Carga", type = "string", required = false, editable = true, maxLength = 80, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ambiente", label = "Ambiente", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
            new { id = "ufcarregamento", label = "UF de Carregamento", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ufdescarregamento", label = "UF de Descarregamento", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "placaveiculo", label = "Placa do Veiculo", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Transporte", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "condutordocumento", label = "Documento do Condutor", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Transporte", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "documentosoriginariosjson", label = "Documentos Originarios", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Snapshot", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "transportesnapshotjson", label = "Snapshot Transporte", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Snapshot", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Aberta" }, new { value = 2, display = "ProntaParaEmissao" }, new { value = 3, display = "Autorizada" }, new { value = 4, display = "Rejeitada" }, new { value = 5, display = "FalhaTecnica" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/MDFeSolicitacaoFiscal/PostMDFeSolicitacaoFiscal",
            read = "/MDFeSolicitacaoFiscal/ReadMDFeSolicitacaoFiscal",
            update = "/MDFeSolicitacaoFiscal/PutMDFeSolicitacaoFiscal",
            delete = "/MDFeSolicitacaoFiscal/DeleteMDFeSolicitacaoFiscal"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataMDFeDocumentoOriginario", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "MDFeDocumentoOriginario",
        entityDescription = "Documento Originario MDF-e",
        source = new
        {
            kind = "table",
            name = "MDFeDocumentoOriginario"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/MDFeDocumentoOriginario/ReadMDFeDocumentoOriginario",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentofiscaloriginarioid", label = "Documento Originario", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscalOriginario", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tipodocumento", label = "Tipo Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "snapshotjson", label = "Snapshot", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentofiscaloriginarioid", label = "Documento Originario", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscalOriginario", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tipodocumento", label = "Tipo Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "snapshotjson", label = "Snapshot", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                mdfesolicitacaofiscalid = "/MDFeDocumentoOriginario/MDFeDocumentoOriginarioReadFKMDFeSolicitacaoFiscalId",
                documentofiscaloriginarioid = "/MDFeDocumentoOriginario/MDFeDocumentoOriginarioReadFKDocumentoFiscalOriginarioId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "documentofiscaloriginarioid", label = "Documento Originario", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscalOriginario", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tipodocumento", label = "Tipo Documento", type = "string", required = true, editable = true, maxLength = 30, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "chaveacesso", label = "Chave de Acesso", type = "string", required = false, editable = true, maxLength = 44, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "snapshotjson", label = "Snapshot", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Snapshot", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 mdfesolicitacaofiscalid = "/MDFeDocumentoOriginario/MDFeDocumentoOriginarioReadFKMDFeSolicitacaoFiscalId",
                 documentofiscaloriginarioid = "/MDFeDocumentoOriginario/MDFeDocumentoOriginarioReadFKDocumentoFiscalOriginarioId",
            create = "/MDFeDocumentoOriginario/PostMDFeDocumentoOriginario",
            read = "/MDFeDocumentoOriginario/ReadMDFeDocumentoOriginario",
            update = "/MDFeDocumentoOriginario/PutMDFeDocumentoOriginario",
            delete = "/MDFeDocumentoOriginario/DeleteMDFeDocumentoOriginario"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataMDFePercurso", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "MDFePercurso",
        entityDescription = "Percurso MDF-e",
        source = new
        {
            kind = "table",
            name = "MDFePercurso"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/MDFePercurso/ReadMDFePercurso",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uf", label = "UF", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ordem", label = "Ordem", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uf", label = "UF", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ordem", label = "Ordem", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                mdfesolicitacaofiscalid = "/MDFePercurso/MDFePercursoReadFKMDFeSolicitacaoFiscalId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "uf", label = "UF", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "Percurso", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ordem", label = "Ordem", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Percurso", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 mdfesolicitacaofiscalid = "/MDFePercurso/MDFePercursoReadFKMDFeSolicitacaoFiscalId",
            create = "/MDFePercurso/PostMDFePercurso",
            read = "/MDFePercurso/ReadMDFePercurso",
            update = "/MDFePercurso/PutMDFePercurso",
            delete = "/MDFePercurso/DeleteMDFePercurso"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataMDFeVeiculo", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "MDFeVeiculo",
        entityDescription = "Veiculo MDF-e",
        source = new
        {
            kind = "table",
            name = "MDFeVeiculo"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/MDFeVeiculo/ReadMDFeVeiculo",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "placa", label = "Placa", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "renavam", label = "Renavam", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tara", label = "Tara", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "capacidadekg", label = "Capacidade KG", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "capacidadem3", label = "Capacidade M3", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "placa", label = "Placa", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "renavam", label = "Renavam", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tara", label = "Tara", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "capacidadekg", label = "Capacidade KG", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "capacidadem3", label = "Capacidade M3", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                mdfesolicitacaofiscalid = "/MDFeVeiculo/MDFeVeiculoReadFKMDFeSolicitacaoFiscalId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "placa", label = "Placa", type = "string", required = true, editable = true, maxLength = 7, displaygroup = "Veiculo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "renavam", label = "Renavam", type = "string", required = false, editable = true, maxLength = 20, displaygroup = "Veiculo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tara", label = "Tara", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Veiculo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "capacidadekg", label = "Capacidade KG", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Veiculo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "capacidadem3", label = "Capacidade M3", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Veiculo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 mdfesolicitacaofiscalid = "/MDFeVeiculo/MDFeVeiculoReadFKMDFeSolicitacaoFiscalId",
            create = "/MDFeVeiculo/PostMDFeVeiculo",
            read = "/MDFeVeiculo/ReadMDFeVeiculo",
            update = "/MDFeVeiculo/PutMDFeVeiculo",
            delete = "/MDFeVeiculo/DeleteMDFeVeiculo"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataMDFeCondutor", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "MDFeCondutor",
        entityDescription = "Condutor MDF-e",
        source = new
        {
            kind = "table",
            name = "MDFeCondutor"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/MDFeCondutor/ReadMDFeCondutor",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documento", label = "Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documento", label = "Documento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                mdfesolicitacaofiscalid = "/MDFeCondutor/MDFeCondutorReadFKMDFeSolicitacaoFiscalId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nome", label = "Nome", type = "string", required = true, editable = true, maxLength = 200, displaygroup = "Condutor", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "documento", label = "Documento", type = "string", required = true, editable = true, maxLength = 14, displaygroup = "Condutor", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 mdfesolicitacaofiscalid = "/MDFeCondutor/MDFeCondutorReadFKMDFeSolicitacaoFiscalId",
            create = "/MDFeCondutor/PostMDFeCondutor",
            read = "/MDFeCondutor/ReadMDFeCondutor",
            update = "/MDFeCondutor/PutMDFeCondutor",
            delete = "/MDFeCondutor/DeleteMDFeCondutor"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataMDFeTentativaEmissao", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "MDFeTentativaEmissao",
        entityDescription = "Tentativa de Emissao MDF-e",
        source = new
        {
            kind = "table",
            name = "MDFeTentativaEmissao"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/MDFeTentativaEmissao/ReadMDFeTentativaEmissao",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "numero", label = "Numero", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "serie", label = "Serie", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tentativa", label = "Tentativa", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlassinadostoragekey", label = "XML Assinado", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlprocstoragekey", label = "procMDFe", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlhash", label = "Hash XML", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "codigoretorno", label = "cStat", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mensagemretorno", label = "xMotivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "protocoloautorizacao", label = "Protocolo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "enviadoemutc", label = "Enviado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "autorizadoemutc", label = "Autorizado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status da Emissao", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Pendente" }, new { value = 2, display = "Enviado" }, new { value = 3, display = "Autorizado" }, new { value = 4, display = "Rejeitado" }, new { value = 5, display = "FalhaTecnica" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "numero", label = "Numero", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "serie", label = "Serie", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tentativa", label = "Tentativa", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlassinadostoragekey", label = "XML Assinado", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlprocstoragekey", label = "procMDFe", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlhash", label = "Hash XML", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "codigoretorno", label = "cStat", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mensagemretorno", label = "xMotivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "protocoloautorizacao", label = "Protocolo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "enviadoemutc", label = "Enviado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "autorizadoemutc", label = "Autorizado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status da Emissao", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Pendente" }, new { value = 2, display = "Enviado" }, new { value = 3, display = "Autorizado" }, new { value = 4, display = "Rejeitado" }, new { value = 5, display = "FalhaTecnica" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                mdfesolicitacaofiscalid = "/MDFeTentativaEmissao/MDFeTentativaEmissaoReadFKMDFeSolicitacaoFiscalId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "mdfesolicitacaofiscalid", label = "Solicitacao MDF-e", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataMDFeSolicitacaoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "chaveacesso", label = "Chave de Acesso", type = "string", required = false, editable = true, maxLength = 44, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "numero", label = "Numero", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "serie", label = "Serie", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tentativa", label = "Tentativa", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "xmlassinadostoragekey", label = "XML Assinado", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Arquivos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "xmlprocstoragekey", label = "procMDFe", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Arquivos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "xmlhash", label = "Hash XML", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Arquivos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "codigoretorno", label = "cStat", type = "string", required = false, editable = true, maxLength = 10, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "mensagemretorno", label = "xMotivo", type = "string", required = false, editable = true, maxLength = 1000, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "protocoloautorizacao", label = "Protocolo", type = "string", required = false, editable = true, maxLength = 30, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "enviadoemutc", label = "Enviado em UTC", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "autorizadoemutc", label = "Autorizado em UTC", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status da Emissao", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Pendente" }, new { value = 2, display = "Enviado" }, new { value = 3, display = "Autorizado" }, new { value = 4, display = "Rejeitado" }, new { value = 5, display = "FalhaTecnica" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 mdfesolicitacaofiscalid = "/MDFeTentativaEmissao/MDFeTentativaEmissaoReadFKMDFeSolicitacaoFiscalId",
            create = "/MDFeTentativaEmissao/PostMDFeTentativaEmissao",
            read = "/MDFeTentativaEmissao/ReadMDFeTentativaEmissao",
            update = "/MDFeTentativaEmissao/PutMDFeTentativaEmissao",
            delete = "/MDFeTentativaEmissao/DeleteMDFeTentativaEmissao"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataMDFeEncerramento", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "MDFeEncerramento",
        entityDescription = "Encerramento MDF-e",
        source = new
        {
            kind = "table",
            name = "MDFeEncerramento"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/MDFeEncerramento/ReadMDFeEncerramento",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mdfeid", label = "MDF-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataMDFe", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufcarregamento", label = "UF de Carregamento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufdescarregamento", label = "UF de Descarregamento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "placaveiculo", label = "Placa do Veiculo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "solicitadoem", label = "Solicitado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "autorizadoem", label = "Autorizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "protocolo", label = "Protocolo SEFAZ", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "codigoretorno", label = "Codigo de Retorno", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mensagemretorno", label = "Mensagem de Retorno", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mdfeid", label = "MDF-e", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataMDFe", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufcarregamento", label = "UF de Carregamento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufdescarregamento", label = "UF de Descarregamento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "placaveiculo", label = "Placa do Veiculo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "solicitadoem", label = "Solicitado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "autorizadoem", label = "Autorizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "protocolo", label = "Protocolo SEFAZ", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "codigoretorno", label = "Codigo de Retorno", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mensagemretorno", label = "Mensagem de Retorno", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                mdfeid = "/MDFeEncerramento/MDFeEncerramentoReadFKMDFeId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "mdfeid", label = "MDF-e", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataMDFe", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "chaveacesso", label = "Chave de Acesso", type = "string", required = true, editable = true, maxLength = 44, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ufcarregamento", label = "UF de Carregamento", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ufdescarregamento", label = "UF de Descarregamento", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "placaveiculo", label = "Placa do Veiculo", type = "string", required = true, editable = true, maxLength = 7, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "solicitadoem", label = "Solicitado em", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "autorizadoem", label = "Autorizado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "protocolo", label = "Protocolo SEFAZ", type = "string", required = false, editable = true, maxLength = 20, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "codigoretorno", label = "Codigo de Retorno", type = "string", required = false, editable = true, maxLength = 10, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "mensagemretorno", label = "Mensagem de Retorno", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 mdfeid = "/MDFeEncerramento/MDFeEncerramentoReadFKMDFeId",
            create = "/MDFeEncerramento/PostMDFeEncerramento",
            read = "/MDFeEncerramento/ReadMDFeEncerramento",
            update = "/MDFeEncerramento/PutMDFeEncerramento",
            delete = "/MDFeEncerramento/DeleteMDFeEncerramento"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataSefazEndpoint", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "SefazEndpoint",
        entityDescription = "Endpoint SEFAZ",
        source = new
        {
            kind = "table",
            name = "SefazEndpoint"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/SefazEndpoint/ReadSefazEndpoint",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "produtofiscal", label = "Produto Fiscal", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 55, display = "NFe" }, new { value = 57, display = "CTe" }, new { value = 58, display = "MDFe" },}, },
                new { id = "uf", label = "UF", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "servico", label = "Servico", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "versao", label = "Versao", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "url", label = "URL", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ativo", label = "Ativo", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Nao" }, new { value = 1, display = "Sim" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "produtofiscal", label = "Produto Fiscal", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 55, display = "NFe" }, new { value = 57, display = "CTe" }, new { value = 58, display = "MDFe" },}, },
                new { id = "uf", label = "UF", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "servico", label = "Servico", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "versao", label = "Versao", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "url", label = "URL", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ativo", label = "Ativo", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Nao" }, new { value = 1, display = "Sim" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "produtofiscal", label = "Produto Fiscal", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Servico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 55, display = "NFe" }, new { value = 57, display = "CTe" }, new { value = 58, display = "MDFe" },}, },
            new { id = "uf", label = "UF", type = "string", required = true, editable = true, maxLength = 2, displaygroup = "Servico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ambiente", label = "Ambiente", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Servico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
            new { id = "servico", label = "Servico", type = "string", required = true, editable = true, maxLength = 120, displaygroup = "Servico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "versao", label = "Versao", type = "string", required = true, editable = true, maxLength = 20, displaygroup = "Servico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "url", label = "URL", type = "string", required = true, editable = true, maxLength = 1000, displaygroup = "Servico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ativo", label = "Ativo", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Nao" }, new { value = 1, display = "Sim" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/SefazEndpoint/PostSefazEndpoint",
            read = "/SefazEndpoint/ReadSefazEndpoint",
            update = "/SefazEndpoint/PutSefazEndpoint",
            delete = "/SefazEndpoint/DeleteSefazEndpoint"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataCertificadoDigital", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "CertificadoDigital",
        entityDescription = "Certificado Digital",
        source = new
        {
            kind = "table",
            name = "CertificadoDigital"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/CertificadoDigital/ReadCertificadoDigital",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "apelido", label = "Apelido", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentotitular", label = "Documento Titular", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "storagekey", label = "Arquivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "thumbprint", label = "Thumbprint", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validode", label = "Valido de", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validoate", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ativo", label = "Ativo", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Nao" }, new { value = 1, display = "Sim" },}, },
                new { id = "senhastoragekey", label = "Senha no Storage", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "apelido", label = "Apelido", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentotitular", label = "Documento Titular", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "storagekey", label = "Arquivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "thumbprint", label = "Thumbprint", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validode", label = "Valido de", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validoate", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ativo", label = "Ativo", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Nao" }, new { value = 1, display = "Sim" },}, },
                new { id = "senhastoragekey", label = "Senha no Storage", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "apelido", label = "Apelido", type = "string", required = true, editable = true, maxLength = 120, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "documentotitular", label = "Documento Titular", type = "string", required = true, editable = true, maxLength = 14, displaygroup = "Titular", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "storagekey", label = "Arquivo", type = "string", required = true, editable = true, maxLength = 500, displaygroup = "Arquivo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "thumbprint", label = "Thumbprint", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Arquivo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validode", label = "Valido de", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Validade", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validoate", label = "Valido ate", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Validade", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ativo", label = "Ativo", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Nao" }, new { value = 1, display = "Sim" },}, },
            new { id = "senhastoragekey", label = "Senha no Storage", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Arquivo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/CertificadoDigital/PostCertificadoDigital",
            read = "/CertificadoDigital/ReadCertificadoDigital",
            update = "/CertificadoDigital/PutCertificadoDigital",
            delete = "/CertificadoDigital/DeleteCertificadoDigital"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataEntradaFiscalContingencia", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "EntradaFiscalContingencia",
        entityDescription = "Entrada Fiscal Contingencia",
        source = new
        {
            kind = "table",
            name = "EntradaFiscalContingencia"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/EntradaFiscalContingencia/ReadEntradaFiscalContingencia",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cargaid", label = "Carga", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tiposolicitante", label = "Tipo Solicitante", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Transportador" }, new { value = 2, display = "Embarcador" }, new { value = 3, display = "CooperativaSubcontratante" },}, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "sourceapplication", label = "Aplicacao Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourcemodule", label = "Modulo Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourcemessageid", label = "Mensagem Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentefiscaldocumento", label = "Emitente Fiscal", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tomadordocumento", label = "Tomador", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "transportadordocumento", label = "Transportador", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "remetentedocumento", label = "Remetente", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "destinatariodocumento", label = "Destinatario", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufinicio", label = "UF Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uffim", label = "UF Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipioiniciocodigoibge", label = "Municipio Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipiofimcodigoibge", label = "Municipio Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "rntrc", label = "RNTRC", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "placaveiculo", label = "Placa Veiculo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufveiculo", label = "UF Veiculo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "condutordocumento", label = "CPF Condutor", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "condutornome", label = "Nome Condutor", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidadedocumentos", label = "Quantidade Documentos", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorcarga", label = "Valor Carga", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "volume", label = "Volume", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pendenciasjson", label = "Pendencias", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "snapshotjson", label = "Snapshot", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emissaofiscalcorrelationid", label = "CorrelationId Emissao Fiscal", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emissaofiscalsagaid", label = "Saga Emissao Fiscal", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "criadoemutc", label = "Criado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "atualizadoemutc", label = "Atualizado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebida" }, new { value = 2, display = "DadosInferidos" }, new { value = 3, display = "PendenteComplemento" }, new { value = 4, display = "ProntaParaEmissao" }, new { value = 5, display = "EmissaoFiscalSolicitada" }, new { value = 6, display = "Finalizada" }, new { value = 7, display = "Rejeitada" }, new { value = 8, display = "FalhaTecnica" },}, },
                new { id = "certificadodigitalid", label = "Certificado Digital", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCertificadoDigital", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cargaid", label = "Carga", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tiposolicitante", label = "Tipo Solicitante", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Transportador" }, new { value = 2, display = "Embarcador" }, new { value = 3, display = "CooperativaSubcontratante" },}, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "sourceapplication", label = "Aplicacao Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourcemodule", label = "Modulo Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sourcemessageid", label = "Mensagem Origem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emitentefiscaldocumento", label = "Emitente Fiscal", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tomadordocumento", label = "Tomador", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "transportadordocumento", label = "Transportador", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "remetentedocumento", label = "Remetente", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "destinatariodocumento", label = "Destinatario", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufinicio", label = "UF Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uffim", label = "UF Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipioiniciocodigoibge", label = "Municipio Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipiofimcodigoibge", label = "Municipio Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "rntrc", label = "RNTRC", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "placaveiculo", label = "Placa Veiculo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufveiculo", label = "UF Veiculo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "condutordocumento", label = "CPF Condutor", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "condutornome", label = "Nome Condutor", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidadedocumentos", label = "Quantidade Documentos", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorcarga", label = "Valor Carga", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "volume", label = "Volume", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pendenciasjson", label = "Pendencias", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "snapshotjson", label = "Snapshot", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emissaofiscalcorrelationid", label = "CorrelationId Emissao Fiscal", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emissaofiscalsagaid", label = "Saga Emissao Fiscal", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "criadoemutc", label = "Criado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "atualizadoemutc", label = "Atualizado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebida" }, new { value = 2, display = "DadosInferidos" }, new { value = 3, display = "PendenteComplemento" }, new { value = 4, display = "ProntaParaEmissao" }, new { value = 5, display = "EmissaoFiscalSolicitada" }, new { value = 6, display = "Finalizada" }, new { value = 7, display = "Rejeitada" }, new { value = 8, display = "FalhaTecnica" },}, },
                new { id = "certificadodigitalid", label = "Certificado Digital", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataCertificadoDigital", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                certificadodigitalid = "/EntradaFiscalContingencia/EntradaFiscalContingenciaReadFKCertificadoDigitalId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cargaid", label = "Carga", type = "string", required = true, editable = true, maxLength = 80, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tiposolicitante", label = "Tipo Solicitante", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Solicitante", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Transportador" }, new { value = 2, display = "Embarcador" }, new { value = 3, display = "CooperativaSubcontratante" },}, },
            new { id = "ambiente", label = "Ambiente", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
            new { id = "sourceapplication", label = "Aplicacao Origem", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sourcemodule", label = "Modulo Origem", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sourcemessageid", label = "Mensagem Origem", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emitentefiscaldocumento", label = "Emitente Fiscal", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tomadordocumento", label = "Tomador", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "transportadordocumento", label = "Transportador", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "remetentedocumento", label = "Remetente", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "destinatariodocumento", label = "Destinatario", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ufinicio", label = "UF Inicio", type = "string", required = false, editable = true, maxLength = 2, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "uffim", label = "UF Fim", type = "string", required = false, editable = true, maxLength = 2, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "municipioiniciocodigoibge", label = "Municipio Inicio", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "municipiofimcodigoibge", label = "Municipio Fim", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "rntrc", label = "RNTRC", type = "string", required = false, editable = true, maxLength = 20, displaygroup = "Transporte", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "placaveiculo", label = "Placa Veiculo", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Transporte", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ufveiculo", label = "UF Veiculo", type = "string", required = false, editable = true, maxLength = 2, displaygroup = "Transporte", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "condutordocumento", label = "CPF Condutor", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Transporte", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "condutornome", label = "Nome Condutor", type = "string", required = false, editable = true, maxLength = 120, displaygroup = "Transporte", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "quantidadedocumentos", label = "Quantidade Documentos", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Documentos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valorcarga", label = "Valor Carga", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "volume", label = "Volume", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "pendenciasjson", label = "Pendencias", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Diagnostico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "snapshotjson", label = "Snapshot", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Snapshot", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emissaofiscalcorrelationid", label = "CorrelationId Emissao Fiscal", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Emissao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emissaofiscalsagaid", label = "Saga Emissao Fiscal", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Emissao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "criadoemutc", label = "Criado em UTC", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "atualizadoemutc", label = "Atualizado em UTC", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebida" }, new { value = 2, display = "DadosInferidos" }, new { value = 3, display = "PendenteComplemento" }, new { value = 4, display = "ProntaParaEmissao" }, new { value = 5, display = "EmissaoFiscalSolicitada" }, new { value = 6, display = "Finalizada" }, new { value = 7, display = "Rejeitada" }, new { value = 8, display = "FalhaTecnica" },}, },
            new { id = "certificadodigitalid", label = "Certificado Digital", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "SEFAZ", isFk = true, endPontGetMetadata = "/getMetaDataCertificadoDigital", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 certificadodigitalid = "/EntradaFiscalContingencia/EntradaFiscalContingenciaReadFKCertificadoDigitalId",
            create = "/EntradaFiscalContingencia/PostEntradaFiscalContingencia",
            read = "/EntradaFiscalContingencia/ReadEntradaFiscalContingencia",
            update = "/EntradaFiscalContingencia/PutEntradaFiscalContingencia",
            delete = "/EntradaFiscalContingencia/DeleteEntradaFiscalContingencia"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataEmissaoFiscalTransporte", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "EmissaoFiscalTransporte",
        entityDescription = "Emissao Fiscal Transporte",
        source = new
        {
            kind = "table",
            name = "EmissaoFiscalTransporte"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/EmissaoFiscalTransporte/ReadEmissaoFiscalTransporte",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "origemfluxo", label = "Origem do Fluxo", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Contingencia" }, new { value = 2, display = "APS" }, new { value = 3, display = "IntegracaoExterna" },}, },
                new { id = "cargaid", label = "Carga", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "romaneioid", label = "Romaneio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "emitentedocumento", label = "Emitente", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tomadordocumento", label = "Tomador", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "transportadordocumento", label = "Transportador", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufinicio", label = "UF Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uffim", label = "UF Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipioiniciocodigoibge", label = "Municipio Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipiofimcodigoibge", label = "Municipio Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidadenfe", label = "Quantidade NF-e", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidadecte", label = "Quantidade CT-e", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidademdfe", label = "Quantidade MDF-e", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorcarga", label = "Valor Carga", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "volume", label = "Volume", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ultimamensagem", label = "Ultima Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "criadoemutc", label = "Criado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "atualizadoemutc", label = "Atualizado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "concluidoemutc", label = "Concluido em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Aberta" }, new { value = 2, display = "RecebendoDocumentos" }, new { value = 3, display = "PreparandoEmissao" }, new { value = 4, display = "EmitindoCTe" }, new { value = 5, display = "EmitindoMDFe" }, new { value = 6, display = "Concluida" }, new { value = 7, display = "Rejeitada" }, new { value = 8, display = "FalhaTecnica" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "origemfluxo", label = "Origem do Fluxo", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Contingencia" }, new { value = 2, display = "APS" }, new { value = 3, display = "IntegracaoExterna" },}, },
                new { id = "cargaid", label = "Carga", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "romaneioid", label = "Romaneio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "emitentedocumento", label = "Emitente", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tomadordocumento", label = "Tomador", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "transportadordocumento", label = "Transportador", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ufinicio", label = "UF Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "uffim", label = "UF Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipioiniciocodigoibge", label = "Municipio Inicio", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "municipiofimcodigoibge", label = "Municipio Fim", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidadenfe", label = "Quantidade NF-e", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidadecte", label = "Quantidade CT-e", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidademdfe", label = "Quantidade MDF-e", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorcarga", label = "Valor Carga", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "volume", label = "Volume", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ultimamensagem", label = "Ultima Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "criadoemutc", label = "Criado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "atualizadoemutc", label = "Atualizado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "concluidoemutc", label = "Concluido em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Aberta" }, new { value = 2, display = "RecebendoDocumentos" }, new { value = 3, display = "PreparandoEmissao" }, new { value = 4, display = "EmitindoCTe" }, new { value = 5, display = "EmitindoMDFe" }, new { value = 6, display = "Concluida" }, new { value = 7, display = "Rejeitada" }, new { value = 8, display = "FalhaTecnica" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "origemfluxo", label = "Origem do Fluxo", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Contingencia" }, new { value = 2, display = "APS" }, new { value = 3, display = "IntegracaoExterna" },}, },
            new { id = "cargaid", label = "Carga", type = "string", required = false, editable = true, maxLength = 80, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "romaneioid", label = "Romaneio", type = "string", required = false, editable = true, maxLength = 80, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ambiente", label = "Ambiente", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
            new { id = "emitentedocumento", label = "Emitente", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tomadordocumento", label = "Tomador", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "transportadordocumento", label = "Transportador", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ufinicio", label = "UF Inicio", type = "string", required = false, editable = true, maxLength = 2, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "uffim", label = "UF Fim", type = "string", required = false, editable = true, maxLength = 2, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "municipioiniciocodigoibge", label = "Municipio Inicio", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "municipiofimcodigoibge", label = "Municipio Fim", type = "string", required = false, editable = true, maxLength = 7, displaygroup = "Rota", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "quantidadenfe", label = "Quantidade NF-e", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Documentos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "quantidadecte", label = "Quantidade CT-e", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Documentos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "quantidademdfe", label = "Quantidade MDF-e", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Documentos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valorcarga", label = "Valor Carga", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "volume", label = "Volume", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ultimamensagem", label = "Ultima Mensagem", type = "string", required = false, editable = true, maxLength = 2000, displaygroup = "Diagnostico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "criadoemutc", label = "Criado em UTC", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "atualizadoemutc", label = "Atualizado em UTC", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "concluidoemutc", label = "Concluido em UTC", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Aberta" }, new { value = 2, display = "RecebendoDocumentos" }, new { value = 3, display = "PreparandoEmissao" }, new { value = 4, display = "EmitindoCTe" }, new { value = 5, display = "EmitindoMDFe" }, new { value = 6, display = "Concluida" }, new { value = 7, display = "Rejeitada" }, new { value = 8, display = "FalhaTecnica" },}, },
        },
        relationTabs = new[]
        {
            new
            {
                id = "Contingencias",
                title = "Contingencias",
                entity = "ContingenciaFiscal",
                parentField = "id",
                childField = "emissaofiscaltransporteid",
                endpoint = "/ContingenciaFiscal/ReadContingenciaFiscal"
            },
            new
            {
                id = "Documentos",
                title = "Documentos",
                entity = "EmissaoFiscalTransporteDocumento",
                parentField = "id",
                childField = "emissaofiscaltransporteid",
                endpoint = "/EmissaoFiscalTransporteDocumento/ReadEmissaoFiscalTransporteDocumento"
            },
        },
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/EmissaoFiscalTransporte/PostEmissaoFiscalTransporte",
            read = "/EmissaoFiscalTransporte/ReadEmissaoFiscalTransporte",
            update = "/EmissaoFiscalTransporte/PutEmissaoFiscalTransporte",
            delete = "/EmissaoFiscalTransporte/DeleteEmissaoFiscalTransporte"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataContingenciaFiscal", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "ContingenciaFiscal",
        entityDescription = "Contingencia Fiscal",
        source = new
        {
            kind = "table",
            name = "ContingenciaFiscal"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/ContingenciaFiscal/ReadContingenciaFiscal",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emissaofiscaltransporteid", label = "Emissao Fiscal", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataEmissaoFiscalTransporte", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entradafiscalcontingenciaid", label = "Entrada Contingencia", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataEntradaFiscalContingencia", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cargaid", label = "Carga", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tiposolicitante", label = "Tipo Solicitante", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Transportador" }, new { value = 2, display = "Embarcador" }, new { value = 3, display = "CooperativaSubcontratante" },}, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "emitentedocumento", label = "Emitente", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tomadordocumento", label = "Tomador", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "transportadordocumento", label = "Transportador", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidadedocumentos", label = "Quantidade Documentos", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidadecte", label = "Quantidade CT-e", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidademdfe", label = "Quantidade MDF-e", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorcarga", label = "Valor Carga", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ultimamensagem", label = "Ultima Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "criadoemutc", label = "Criado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "atualizadoemutc", label = "Atualizado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "concluidoemutc", label = "Concluido em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Iniciada" }, new { value = 2, display = "AguardandoUsuario" }, new { value = 3, display = "EmProcessamento" }, new { value = 4, display = "EmissaoFiscalSolicitada" }, new { value = 5, display = "Finalizada" }, new { value = 6, display = "Rejeitada" }, new { value = 7, display = "FalhaTecnica" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emissaofiscaltransporteid", label = "Emissao Fiscal", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataEmissaoFiscalTransporte", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entradafiscalcontingenciaid", label = "Entrada Contingencia", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataEntradaFiscalContingencia", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cargaid", label = "Carga", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tiposolicitante", label = "Tipo Solicitante", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Transportador" }, new { value = 2, display = "Embarcador" }, new { value = 3, display = "CooperativaSubcontratante" },}, },
                new { id = "ambiente", label = "Ambiente", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
                new { id = "emitentedocumento", label = "Emitente", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tomadordocumento", label = "Tomador", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "transportadordocumento", label = "Transportador", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidadedocumentos", label = "Quantidade Documentos", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidadecte", label = "Quantidade CT-e", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "quantidademdfe", label = "Quantidade MDF-e", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "valorcarga", label = "Valor Carga", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "ultimamensagem", label = "Ultima Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "criadoemutc", label = "Criado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "atualizadoemutc", label = "Atualizado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "concluidoemutc", label = "Concluido em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Iniciada" }, new { value = 2, display = "AguardandoUsuario" }, new { value = 3, display = "EmProcessamento" }, new { value = 4, display = "EmissaoFiscalSolicitada" }, new { value = 5, display = "Finalizada" }, new { value = 6, display = "Rejeitada" }, new { value = 7, display = "FalhaTecnica" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                emissaofiscaltransporteid = "/ContingenciaFiscal/ContingenciaFiscalReadFKEmissaoFiscalTransporteId",
                entradafiscalcontingenciaid = "/ContingenciaFiscal/ContingenciaFiscalReadFKEntradaFiscalContingenciaId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emissaofiscaltransporteid", label = "Emissao Fiscal", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataEmissaoFiscalTransporte", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entradafiscalcontingenciaid", label = "Entrada Contingencia", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataEntradaFiscalContingencia", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Origem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cargaid", label = "Carga", type = "string", required = true, editable = true, maxLength = 80, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tiposolicitante", label = "Tipo Solicitante", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Solicitante", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Transportador" }, new { value = 2, display = "Embarcador" }, new { value = 3, display = "CooperativaSubcontratante" },}, },
            new { id = "ambiente", label = "Ambiente", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Producao" }, new { value = 2, display = "Homologacao" },}, },
            new { id = "emitentedocumento", label = "Emitente", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tomadordocumento", label = "Tomador", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "transportadordocumento", label = "Transportador", type = "string", required = false, editable = true, maxLength = 14, displaygroup = "Participantes", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "quantidadedocumentos", label = "Quantidade Documentos", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Documentos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "quantidadecte", label = "Quantidade CT-e", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Documentos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "quantidademdfe", label = "Quantidade MDF-e", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Documentos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "valorcarga", label = "Valor Carga", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "pesobruto", label = "Peso Bruto", type = "Decimal", required = false, editable = true, maxLength = 0, displaygroup = "Valores", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "ultimamensagem", label = "Ultima Mensagem", type = "string", required = false, editable = true, maxLength = 2000, displaygroup = "Diagnostico", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "criadoemutc", label = "Criado em UTC", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "atualizadoemutc", label = "Atualizado em UTC", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "concluidoemutc", label = "Concluido em UTC", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Iniciada" }, new { value = 2, display = "AguardandoUsuario" }, new { value = 3, display = "EmProcessamento" }, new { value = 4, display = "EmissaoFiscalSolicitada" }, new { value = 5, display = "Finalizada" }, new { value = 6, display = "Rejeitada" }, new { value = 7, display = "FalhaTecnica" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 emissaofiscaltransporteid = "/ContingenciaFiscal/ContingenciaFiscalReadFKEmissaoFiscalTransporteId",
                 entradafiscalcontingenciaid = "/ContingenciaFiscal/ContingenciaFiscalReadFKEntradaFiscalContingenciaId",
            create = "/ContingenciaFiscal/PostContingenciaFiscal",
            read = "/ContingenciaFiscal/ReadContingenciaFiscal",
            update = "/ContingenciaFiscal/PutContingenciaFiscal",
            delete = "/ContingenciaFiscal/DeleteContingenciaFiscal"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataEmissaoFiscalTransporteDocumento", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "EmissaoFiscalTransporteDocumento",
        entityDescription = "Documento da Emissao Fiscal",
        source = new
        {
            kind = "table",
            name = "EmissaoFiscalTransporteDocumento"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/EmissaoFiscalTransporteDocumento/ReadEmissaoFiscalTransporteDocumento",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emissaofiscaltransporteid", label = "Emissao Fiscal", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataEmissaoFiscalTransporte", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentofiscalid", label = "Documento Fiscal", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentofiscaloriginarioid", label = "Documento Originario", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscalOriginario", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nfeprodutosnapshotid", label = "NF-e Produto", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataNFeProdutoSnapshot", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "produtofiscal", label = "Produto Fiscal", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 55, display = "NFe" }, new { value = 57, display = "CTe" }, new { value = 58, display = "MDFe" },}, },
                new { id = "papel", label = "Papel", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Originario" }, new { value = 2, display = "Gerado" }, new { value = 3, display = "Evento" },}, },
                new { id = "tipoevento", label = "Tipo Evento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlstoragekey", label = "XML", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pdfstoragekey", label = "PDF", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "protocolo", label = "Protocolo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "codigoretorno", label = "cStat", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mensagemretorno", label = "xMotivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "criadoemutc", label = "Criado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebido" }, new { value = 2, display = "Disponivel" }, new { value = 3, display = "Autorizado" }, new { value = 4, display = "Rejeitado" }, new { value = 5, display = "Cancelado" }, new { value = 6, display = "Encerrado" }, new { value = 7, display = "FalhaTecnica" },}, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emissaofiscaltransporteid", label = "Emissao Fiscal", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataEmissaoFiscalTransporte", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentofiscalid", label = "Documento Fiscal", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "documentofiscaloriginarioid", label = "Documento Originario", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscalOriginario", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nfeprodutosnapshotid", label = "NF-e Produto", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataNFeProdutoSnapshot", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "produtofiscal", label = "Produto Fiscal", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 55, display = "NFe" }, new { value = 57, display = "CTe" }, new { value = 58, display = "MDFe" },}, },
                new { id = "papel", label = "Papel", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Originario" }, new { value = 2, display = "Gerado" }, new { value = 3, display = "Evento" },}, },
                new { id = "tipoevento", label = "Tipo Evento", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "chaveacesso", label = "Chave de Acesso", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "xmlstoragekey", label = "XML", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "pdfstoragekey", label = "PDF", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "protocolo", label = "Protocolo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "codigoretorno", label = "cStat", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "mensagemretorno", label = "xMotivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "criadoemutc", label = "Criado em UTC", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebido" }, new { value = 2, display = "Disponivel" }, new { value = 3, display = "Autorizado" }, new { value = 4, display = "Rejeitado" }, new { value = 5, display = "Cancelado" }, new { value = 6, display = "Encerrado" }, new { value = 7, display = "FalhaTecnica" },}, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                emissaofiscaltransporteid = "/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKEmissaoFiscalTransporteId",
                documentofiscalid = "/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKDocumentoFiscalId",
                documentofiscaloriginarioid = "/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKDocumentoFiscalOriginarioId",
                nfeprodutosnapshotid = "/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKNFeProdutoSnapshotId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emissaofiscaltransporteid", label = "Emissao Fiscal", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataEmissaoFiscalTransporte", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "documentofiscalid", label = "Documento Fiscal", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscal", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "documentofiscaloriginarioid", label = "Documento Originario", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataDocumentoFiscalOriginario", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nfeprodutosnapshotid", label = "NF-e Produto", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Vinculo", isFk = true, endPontGetMetadata = "/getMetaDataNFeProdutoSnapshot", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "produtofiscal", label = "Produto Fiscal", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 55, display = "NFe" }, new { value = 57, display = "CTe" }, new { value = 58, display = "MDFe" },}, },
            new { id = "papel", label = "Papel", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Originario" }, new { value = 2, display = "Gerado" }, new { value = 3, display = "Evento" },}, },
            new { id = "tipoevento", label = "Tipo Evento", type = "string", required = false, editable = true, maxLength = 40, displaygroup = "Evento", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "chaveacesso", label = "Chave de Acesso", type = "string", required = false, editable = true, maxLength = 44, displaygroup = "Identificacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "xmlstoragekey", label = "XML", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Arquivos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "pdfstoragekey", label = "PDF", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Arquivos", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "protocolo", label = "Protocolo", type = "string", required = false, editable = true, maxLength = 30, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "codigoretorno", label = "cStat", type = "string", required = false, editable = true, maxLength = 10, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "mensagemretorno", label = "xMotivo", type = "string", required = false, editable = true, maxLength = 1000, displaygroup = "SEFAZ", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "criadoemutc", label = "Criado em UTC", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Operacao", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Status", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Recebido" }, new { value = 2, display = "Disponivel" }, new { value = 3, display = "Autorizado" }, new { value = 4, display = "Rejeitado" }, new { value = 5, display = "Cancelado" }, new { value = 6, display = "Encerrado" }, new { value = 7, display = "FalhaTecnica" },}, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 emissaofiscaltransporteid = "/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKEmissaoFiscalTransporteId",
                 documentofiscalid = "/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKDocumentoFiscalId",
                 documentofiscaloriginarioid = "/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKDocumentoFiscalOriginarioId",
                 nfeprodutosnapshotid = "/EmissaoFiscalTransporteDocumento/EmissaoFiscalTransporteDocumentoReadFKNFeProdutoSnapshotId",
            create = "/EmissaoFiscalTransporteDocumento/PostEmissaoFiscalTransporteDocumento",
            read = "/EmissaoFiscalTransporteDocumento/ReadEmissaoFiscalTransporteDocumento",
            update = "/EmissaoFiscalTransporteDocumento/PutEmissaoFiscalTransporteDocumento",
            delete = "/EmissaoFiscalTransporteDocumento/DeleteEmissaoFiscalTransporteDocumento"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayFileUpload", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yFileUpload",
        entityDescription = "yFileUpload",
        source = new
        {
            kind = "table",
            name = "yFileUpload"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yFileUpload/ReadyFileUpload",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Tipo do Arquivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status do Upload", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Completed" }, new { value = 2, display = "Failed" },}, },
                new { id = "filepath", label = "Caminho do Arquivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "filesize", label = "Tamanho do Arquivo", type = "long", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entitytype", label = "Entity Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entityid", label = "Entity Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "completedat", label = "Finalizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Tipo do Arquivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status do Upload", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Completed" }, new { value = 2, display = "Failed" },}, },
                new { id = "filepath", label = "Caminho do Arquivo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "filesize", label = "Tamanho do Arquivo", type = "long", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entitytype", label = "Entity Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entityid", label = "Entity Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "completedat", label = "Finalizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "type", label = "Tipo do Arquivo", type = "string", required = true, editable = true, maxLength = 50, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status do Upload", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Completed" }, new { value = 2, display = "Failed" },}, },
            new { id = "filepath", label = "Caminho do Arquivo", type = "string", required = false, editable = true, maxLength = 500, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "filesize", label = "Tamanho do Arquivo", type = "long", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entitytype", label = "Entity Type", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entityid", label = "Entity Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "createdat", label = "Criado em", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "completedat", label = "Finalizado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yFileUpload/PostyFileUpload",
            read = "/yFileUpload/ReadyFileUpload",
            update = "/yFileUpload/PutyFileUpload",
            delete = "/yFileUpload/DeleteyFileUpload"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataySaga", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "ySaga",
        entityDescription = "ySaga",
        source = new
        {
            kind = "table",
            name = "ySaga"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/ySaga/ReadySaga",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "NotStarted" }, new { value = 1, display = "InProgress" }, new { value = 2, display = "Completed" }, new { value = 3, display = "Failed" },}, },
                new { id = "keycurrentstep", label = "Key Step Atual", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "completedat", label = "Finalizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entitytype", label = "Entity Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entityid", label = "Entity Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nextexecutionat", label = "Proxima execucao", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lockedat", label = "LockedAt", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lockedby", label = "LockedBy", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "NotStarted" }, new { value = 1, display = "InProgress" }, new { value = 2, display = "Completed" }, new { value = 3, display = "Failed" },}, },
                new { id = "keycurrentstep", label = "Key Step Atual", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "completedat", label = "Finalizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entitytype", label = "Entity Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entityid", label = "Entity Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nextexecutionat", label = "Proxima execucao", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lockedat", label = "LockedAt", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lockedby", label = "LockedBy", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "type", label = "Type", type = "string", required = true, editable = true, maxLength = 200, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "NotStarted" }, new { value = 1, display = "InProgress" }, new { value = 2, display = "Completed" }, new { value = 3, display = "Failed" },}, },
            new { id = "keycurrentstep", label = "Key Step Atual", type = "string", required = false, editable = true, maxLength = 200, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "createdat", label = "Criado em", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "completedat", label = "Finalizado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entitytype", label = "Entity Type", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entityid", label = "Entity Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nextexecutionat", label = "Proxima execucao", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "lockedat", label = "LockedAt", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "lockedby", label = "LockedBy", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/ySaga/PostySaga",
            read = "/ySaga/ReadySaga",
            update = "/ySaga/PutySaga",
            delete = "/ySaga/DeleteySaga"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDataySagaStep", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "ySagaStep",
        entityDescription = "ySagaStep",
        source = new
        {
            kind = "table",
            name = "ySagaStep"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/ySagaStep/ReadySagaStep",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sagaid", label = "Saga", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "stepkey", label = "Step Key", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "indexorder", label = "Index Order", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Created" }, new { value = 1, display = "Pending" }, new { value = 2, display = "InProgress" }, new { value = 3, display = "WaitingResponse" }, new { value = 4, display = "PendingApply" }, new { value = 5, display = "Completed" }, new { value = 6, display = "Failed" },}, },
                new { id = "executioncount", label = "Execuções", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lastexecutionat", label = "Última Execução", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "completedat", label = "Finalizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "errormessage", label = "Erro", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payload", label = "Payload", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "retrycount", label = "Tentativas", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sagaid", label = "Saga", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "stepkey", label = "Step Key", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "indexorder", label = "Index Order", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "CorrelationId", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Created" }, new { value = 1, display = "Pending" }, new { value = 2, display = "InProgress" }, new { value = 3, display = "WaitingResponse" }, new { value = 4, display = "PendingApply" }, new { value = 5, display = "Completed" }, new { value = 6, display = "Failed" },}, },
                new { id = "executioncount", label = "Execuções", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lastexecutionat", label = "Última Execução", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "completedat", label = "Finalizado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "errormessage", label = "Erro", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payload", label = "Payload", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "retrycount", label = "Tentativas", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                sagaid = "/ySagaStep/ySagaStepReadFKSagaId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sagaid", label = "Saga", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "stepkey", label = "Step Key", type = "string", required = true, editable = true, maxLength = 200, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "indexorder", label = "Index Order", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "CorrelationId", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Created" }, new { value = 1, display = "Pending" }, new { value = 2, display = "InProgress" }, new { value = 3, display = "WaitingResponse" }, new { value = 4, display = "PendingApply" }, new { value = 5, display = "Completed" }, new { value = 6, display = "Failed" },}, },
            new { id = "executioncount", label = "Execuções", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "lastexecutionat", label = "Última Execução", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "completedat", label = "Finalizado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "errormessage", label = "Erro", type = "string", required = false, editable = true, maxLength = 2000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "payload", label = "Payload", type = "memo", required = false, editable = true, maxLength = 0, displaygroup = "Saga", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "retrycount", label = "Tentativas", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 sagaid = "/ySagaStep/ySagaStepReadFKSagaId",
            create = "/ySagaStep/PostySagaStep",
            read = "/ySagaStep/ReadySagaStep",
            update = "/ySagaStep/PutySagaStep",
            delete = "/ySagaStep/DeleteySagaStep"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayOutbox", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yOutbox",
        entityDescription = "yOutbox",
        source = new
        {
            kind = "table",
            name = "yOutbox"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yOutbox/ReadyOutbox",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Tipo da Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payload", label = "Payload", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = Array.Empty<object>(),
            quickSearches = new[]
            {
                new { id = "ProximaPendente", label = "ProximaPendente", icon = "calendar-day", endpoint = "/yOutbox/ReadyOutboxProximaPendente" },
            },
            fkEndpoints = new
            {
                sagaid = "/yOutbox/yOutboxReadFKSagaId",
                sagastepid = "/yOutbox/yOutboxReadFKSagaStepId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "messageid", label = "Message Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "type", label = "Tipo da Mensagem", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entitytype", label = "Entity Type", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entityid", label = "Entity Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "Correlation Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "payload", label = "Payload", type = "memo", required = true, editable = true, maxLength = 0, displaygroup = "Mensagem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Sent" }, new { value = 2, display = "Failed" }, new { value = 9, display = "Processing" },}, },
            new { id = "transporttype", label = "Tipo de Transporte", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 1, display = "Queue" }, new { value = 2, display = "Http" }, new { value = 3, display = "Socket" },}, },
            new { id = "transportdata", label = "Dados do transporte", type = "memo", required = false, editable = true, maxLength = 8000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "createdat", label = "Criado em", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sentat", label = "Enviado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "retrycount", label = "Tentativas", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "lasterror", label = "Último Erro", type = "string", required = false, editable = true, maxLength = 2000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "processingat", label = "Processando em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nextattemptat", label = "Próxima tentativa", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sagaid", label = "SagaId", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sagastepid", label = "SagaStepId", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataySagaStep", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 sagaid = "/yOutbox/yOutboxReadFKSagaId",
                 sagastepid = "/yOutbox/yOutboxReadFKSagaStepId",
            create = "/yOutbox/PostyOutbox",
            read = "/yOutbox/ReadyOutbox",
            update = "/yOutbox/PutyOutbox",
            delete = "/yOutbox/DeleteyOutbox"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayInbox", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yInbox",
        entityDescription = "yInbox",
        source = new
        {
            kind = "table",
            name = "yInbox"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yInbox/ReadyInbox",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "messageid", label = "Message Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Tipo da Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entitytype", label = "Entity Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entityid", label = "Entity Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "Correlation Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payload", label = "Payload", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Sent" }, new { value = 2, display = "Failed" }, new { value = 9, display = "Processing" },}, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "retrycount", label = "Tentativas", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lasterror", label = "Último Erro", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "processingat", label = "Processando em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nextattemptat", label = "Próxima tentativa", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sagaid", label = "SagaId", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sagastepid", label = "SagaStepId", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataySagaStep", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "messageid", label = "Message Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "type", label = "Tipo da Mensagem", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entitytype", label = "Entity Type", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "entityid", label = "Entity Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "correlationid", label = "Correlation Id", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "payload", label = "Payload", type = "memo", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "status", label = "Status", type = "enum", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Sent" }, new { value = 2, display = "Failed" }, new { value = 9, display = "Processing" },}, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "retrycount", label = "Tentativas", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lasterror", label = "Último Erro", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "processingat", label = "Processando em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nextattemptat", label = "Próxima tentativa", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sagaid", label = "SagaId", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "sagastepid", label = "SagaStepId", type = "int", isFk = true, endPontGetMetadata = "/getMetaDataySagaStep", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                sagaid = "/yInbox/yInboxReadFKSagaId",
                sagastepid = "/yInbox/yInboxReadFKSagaStepId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "messageid", label = "Message Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "type", label = "Tipo da Mensagem", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entitytype", label = "Entity Type", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "entityid", label = "Entity Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "correlationid", label = "Correlation Id", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "payload", label = "Payload", type = "memo", required = true, editable = true, maxLength = 0, displaygroup = "Mensagem", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "status", label = "Status", type = "enum", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[]{ new { value = 0, display = "Pending" }, new { value = 1, display = "Sent" }, new { value = 2, display = "Failed" }, new { value = 9, display = "Processing" },}, },
            new { id = "createdat", label = "Criado em", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "retrycount", label = "Tentativas", type = "int", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "lasterror", label = "Último Erro", type = "string", required = false, editable = true, maxLength = 2000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "processingat", label = "Processando em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nextattemptat", label = "Próxima tentativa", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sagaid", label = "SagaId", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataySaga", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "sagastepid", label = "SagaStepId", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDataySagaStep", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 sagaid = "/yInbox/yInboxReadFKSagaId",
                 sagastepid = "/yInbox/yInboxReadFKSagaStepId",
            create = "/yInbox/PostyInbox",
            read = "/yInbox/ReadyInbox",
            update = "/yInbox/PutyInbox",
            delete = "/yInbox/DeleteyInbox"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayToken", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yToken",
        entityDescription = "yToken",
        source = new
        {
            kind = "table",
            name = "yToken"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yToken/ReadyToken",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tokenhash", label = "Hash do Token", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descricao", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "connectorkey", label = "Conector", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "active", label = "Ativo", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lastusedat", label = "Ultimo uso", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tokenhash", label = "Hash do Token", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descricao", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "connectorkey", label = "Conector", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "active", label = "Ativo", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "createdat", label = "Criado em", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "lastusedat", label = "Ultimo uso", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tokenhash", label = "Hash do Token", type = "string", required = true, editable = true, maxLength = 200, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "description", label = "Descricao", type = "string", required = false, editable = true, maxLength = 200, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "connectorkey", label = "Conector", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "active", label = "Ativo", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validuntil", label = "Valido ate", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "createdat", label = "Criado em", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "lastusedat", label = "Ultimo uso", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yToken/PostyToken",
            read = "/yToken/ReadyToken",
            update = "/yToken/PutyToken",
            delete = "/yToken/DeleteyToken"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayTenantApplication", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yTenantApplication",
        entityDescription = "Aplicativos autorizados do tenant",
        source = new
        {
            kind = "table",
            name = "yTenantApplication"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yTenantApplication/ReadyTenantApplication",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "applicationkey", label = "Aplicativo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tenantid", label = "TenantID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "applicationkey", label = "Aplicativo", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tenantid", label = "TenantID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                tenantid = "/yTenantApplication/yTenantApplicationReadFKTenantID",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "applicationkey", label = "Aplicativo", type = "string", required = true, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tenantid", label = "TenantID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validuntil", label = "Valido ate", type = "DateTime", required = true, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 tenantid = "/yTenantApplication/yTenantApplicationReadFKTenantID",
            create = "/yTenantApplication/PostyTenantApplication",
            read = "/yTenantApplication/ReadyTenantApplication",
            update = "/yTenantApplication/PutyTenantApplication",
            delete = "/yTenantApplication/DeleteyTenantApplication"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayTenant", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yTenant",
        entityDescription = "yTenant",
        source = new
        {
            kind = "table",
            name = "yTenant"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yTenant/ReadyTenant",
            resultFields = new[]
            {
                new { id = "cnpjcpf", label = "Cnpj/Cpf", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "userid", label = "User ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "cnpjcpf", label = "Cnpj/Cpf", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "nome", label = "Nome", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "userid", label = "User ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "cnpjcpf", label = "Cnpj/Cpf", type = "string", required = true, editable = true, maxLength = 14, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "nome", label = "Nome", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "userid", label = "User ID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yTenant/PostyTenant",
            read = "/yTenant/ReadyTenant",
            update = "/yTenant/PutyTenant",
            delete = "/yTenant/DeleteyTenant"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayUser", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yUser",
        entityDescription = "yUser",
        source = new
        {
            kind = "table",
            name = "yUser"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yUser/ReadyUser",
            resultFields = new[]
            {
                new { id = "nome", label = "Nome Usuario", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "email", label = "Email", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "senha", label = "Senha", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "nome", label = "Nome Usuario", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "email", label = "Email", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "senha", label = "Senha", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "nome", label = "Nome Usuario", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "email", label = "Email", type = "string", required = true, editable = true, maxLength = 60, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "senha", label = "Senha", type = "string", required = false, editable = true, maxLength = 60, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yUser/PostyUser",
            read = "/yUser/ReadyUser",
            update = "/yUser/PutyUser",
            delete = "/yUser/DeleteyUser"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayConfigArcteture", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yConfigArcteture",
        entityDescription = "yConfigArcteture",
        source = new
        {
            kind = "table",
            name = "yConfigArcteture"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yConfigArcteture/ReadyConfigArcteture",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "audittrackeractived", label = "AuditTrackerActived", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "auditcrudactived", label = "AuditCRUDActived", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "audittrackeractived", label = "AuditTrackerActived", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "auditcrudactived", label = "AuditCRUDActived", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "audittrackeractived", label = "AuditTrackerActived", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "auditcrudactived", label = "AuditCRUDActived", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yConfigArcteture/PostyConfigArcteture",
            read = "/yConfigArcteture/ReadyConfigArcteture",
            update = "/yConfigArcteture/PutyConfigArcteture",
            delete = "/yConfigArcteture/DeleteyConfigArcteture"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayConfigNotification", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yConfigNotification",
        entityDescription = "yConfigNotification",
        source = new
        {
            kind = "table",
            name = "yConfigNotification"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yConfigNotification/ReadyConfigNotification",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tenantid", label = "TenantID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailsmtpclient", label = "EmailSmtpClient", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailport", label = "EmailPort", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailusername", label = "EmailUserName", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailpassword", label = "EmailPassword", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tenantid", label = "TenantID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailsmtpclient", label = "EmailSmtpClient", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailport", label = "EmailPort", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailusername", label = "EmailUserName", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "emailpassword", label = "EmailPassword", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                tenantid = "/yConfigNotification/yConfigNotificationReadFKTenantID",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tenantid", label = "TenantID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emailsmtpclient", label = "EmailSmtpClient", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emailport", label = "EmailPort", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emailusername", label = "EmailUserName", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "emailpassword", label = "EmailPassword", type = "string", required = false, editable = true, maxLength = 60, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 tenantid = "/yConfigNotification/yConfigNotificationReadFKTenantID",
            create = "/yConfigNotification/PostyConfigNotification",
            read = "/yConfigNotification/ReadyConfigNotification",
            update = "/yConfigNotification/PutyConfigNotification",
            delete = "/yConfigNotification/DeleteyConfigNotification"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayPerfil", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yPerfil",
        entityDescription = "yPerfil",
        source = new
        {
            kind = "table",
            name = "yPerfil"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yPerfil/ReadyPerfil",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descrição", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descrição", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "description", label = "Descrição", type = "string", required = true, editable = true, maxLength = 150, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yPerfil/PostyPerfil",
            read = "/yPerfil/ReadyPerfil",
            update = "/yPerfil/PutyPerfil",
            delete = "/yPerfil/DeleteyPerfil"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayModule", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yModule",
        entityDescription = "yModule",
        source = new
        {
            kind = "table",
            name = "yModule"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yModule/ReadyModule",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descrição", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descrição", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "description", label = "Descrição", type = "string", required = false, editable = true, maxLength = 1000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yModule/PostyModule",
            read = "/yModule/ReadyModule",
            update = "/yModule/PutyModule",
            delete = "/yModule/DeleteyModule"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayTenantModule", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yTenantModule",
        entityDescription = "yTenantModule",
        source = new
        {
            kind = "table",
            name = "yTenantModule"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yTenantModule/ReadyTenantModule",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "moduleid", label = "ID Modulo", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayModule", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tenantid", label = "TenantID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "moduleid", label = "ID Modulo", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayModule", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "tenantid", label = "TenantID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                moduleid = "/yTenantModule/yTenantModuleReadFKModuleId",
                tenantid = "/yTenantModule/yTenantModuleReadFKTenantID",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "moduleid", label = "ID Modulo", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayModule", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "tenantid", label = "TenantID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayTenant", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validuntil", label = "Valido ate", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 moduleid = "/yTenantModule/yTenantModuleReadFKModuleId",
                 tenantid = "/yTenantModule/yTenantModuleReadFKTenantID",
            create = "/yTenantModule/PostyTenantModule",
            read = "/yTenantModule/ReadyTenantModule",
            update = "/yTenantModule/PutyTenantModule",
            delete = "/yTenantModule/DeleteyTenantModule"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayUserModule", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yUserModule",
        entityDescription = "yUserModule",
        source = new
        {
            kind = "table",
            name = "yUserModule"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yUserModule/ReadyUserModule",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "moduleid", label = "ID Modulo", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayModule", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "userid", label = "User ID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayUser", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "moduleid", label = "ID Modulo", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayModule", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "userid", label = "User ID", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayUser", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                moduleid = "/yUserModule/yUserModuleReadFKModuleId",
                userid = "/yUserModule/yUserModuleReadFKUserId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "moduleid", label = "ID Modulo", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayModule", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "userid", label = "User ID", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayUser", fksDisplayFields = new string[]{ "nome" }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validuntil", label = "Valido ate", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 moduleid = "/yUserModule/yUserModuleReadFKModuleId",
                 userid = "/yUserModule/yUserModuleReadFKUserId",
            create = "/yUserModule/PostyUserModule",
            read = "/yUserModule/ReadyUserModule",
            update = "/yUserModule/PutyUserModule",
            delete = "/yUserModule/DeleteyUserModule"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayGrant", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yGrant",
        entityDescription = "yGrant",
        source = new
        {
            kind = "table",
            name = "yGrant"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yGrant/ReadyGrant",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descrição", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "description", label = "Descrição", type = "string", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "description", label = "Descrição", type = "string", required = false, editable = true, maxLength = 1000, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
            create = "/yGrant/PostyGrant",
            read = "/yGrant/ReadyGrant",
            update = "/yGrant/PutyGrant",
            delete = "/yGrant/DeleteyGrant"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayPerfilGrant", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yPerfilGrant",
        entityDescription = "yPerfilGrant",
        source = new
        {
            kind = "table",
            name = "yPerfilGrant"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yPerfilGrant/ReadyPerfilGrant",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "perfilid", label = "ID Perfil", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayPerfil", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "grantid", label = "ID Permição", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayGrant", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cangrant", label = "Permite acessar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cancreate", label = "Permite Criar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canread", label = "Permite Ler", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canupdate", label = "Permite Atualizar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "candelete", label = "Permite Deletar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "perfilid", label = "ID Perfil", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayPerfil", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "grantid", label = "ID Permição", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayGrant", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cangrant", label = "Permite acessar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cancreate", label = "Permite Criar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canread", label = "Permite Ler", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canupdate", label = "Permite Atualizar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "candelete", label = "Permite Deletar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                perfilid = "/yPerfilGrant/yPerfilGrantReadFKPerfilId",
                grantid = "/yPerfilGrant/yPerfilGrantReadFKGrantId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "perfilid", label = "ID Perfil", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayPerfil", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "grantid", label = "ID Permição", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayGrant", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cangrant", label = "Permite acessar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cancreate", label = "Permite Criar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "canread", label = "Permite Ler", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "canupdate", label = "Permite Atualizar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "candelete", label = "Permite Deletar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validuntil", label = "Valido ate", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 perfilid = "/yPerfilGrant/yPerfilGrantReadFKPerfilId",
                 grantid = "/yPerfilGrant/yPerfilGrantReadFKGrantId",
            create = "/yPerfilGrant/PostyPerfilGrant",
            read = "/yPerfilGrant/ReadyPerfilGrant",
            update = "/yPerfilGrant/PutyPerfilGrant",
            delete = "/yPerfilGrant/DeleteyPerfilGrant"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
app.MapGet("/yapi/getMetaDatayUserGrant", (HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    var metadatacrud = new
    {
        entityName = "yUserGrant",
        entityDescription = "yUserGrant",
        source = new
        {
            kind = "table",
            name = "yUserGrant"
        },
        capabilities = new
        {
            create = true,
            update = true,
            delete = true
        },
        search = new[]{
            new {
                id = "Standard",
                description = "Standard",
                endpoint = "/yUserGrant/ReadyUserGrant",
            resultFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "perfilid", label = "ID Perfil", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayPerfil", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "grantid", label = "ID Permição", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayGrant", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cangrant", label = "Permite acessar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cancreate", label = "Permite Criar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canread", label = "Permite Ler", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canupdate", label = "Permite Atualizar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "candelete", label = "Permite Deletar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            filterFields = new[]
            {
                new { id = "id", label = "ID", type = "int", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "perfilid", label = "ID Perfil", type = "int", isFk = true, endPontGetMetadata = "/getMetaDatayPerfil", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "grantid", label = "ID Permição", type = "string", isFk = true, endPontGetMetadata = "/getMetaDatayGrant", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cangrant", label = "Permite acessar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "cancreate", label = "Permite Criar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canread", label = "Permite Ler", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "canupdate", label = "Permite Atualizar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "candelete", label = "Permite Deletar", type = "bool", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
                new { id = "validuntil", label = "Valido ate", type = "DateTime", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            },
            quickSearches = Array.Empty<object>(),
            fkEndpoints = new
            {
                perfilid = "/yUserGrant/yUserGrantReadFKPerfilId",
                grantid = "/yUserGrant/yUserGrantReadFKGrantId",
            }
            },
        },
        formFields = new[]
        {
            new { id = "id", label = "ID", type = "int", required = false, editable = false, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "perfilid", label = "ID Perfil", type = "int", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayPerfil", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "grantid", label = "ID Permição", type = "string", required = false, editable = true, maxLength = 100, displaygroup = "Geral", isFk = true, endPontGetMetadata = "/getMetaDatayGrant", fksDisplayFields = new string[]{  }, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cangrant", label = "Permite acessar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "cancreate", label = "Permite Criar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "canread", label = "Permite Ler", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "canupdate", label = "Permite Atualizar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "candelete", label = "Permite Deletar", type = "bool", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
            new { id = "validuntil", label = "Valido ate", type = "DateTime", required = false, editable = true, maxLength = 0, displaygroup = "Geral", isFk = false, endPontGetMetadata = "", fksDisplayFields = new string[]{}, options = new[] { new { value = 0, display = "" } }, },
        },
        relationTabs = Array.Empty<object>(),
        customTabs = Array.Empty<object>(),
        actions = Array.Empty<object>(),
        endpoints = new
        {
                 perfilid = "/yUserGrant/yUserGrantReadFKPerfilId",
                 grantid = "/yUserGrant/yUserGrantReadFKGrantId",
            create = "/yUserGrant/PostyUserGrant",
            read = "/yUserGrant/ReadyUserGrant",
            update = "/yUserGrant/PutyUserGrant",
            delete = "/yUserGrant/DeleteyUserGrant"
        }
    };
    return Results.Ok(metadatacrud);
}).RequireAuthorization();
#region ServicesMethod
app.MapPost("/yapi/Fiscal/EntradaReceberNotasFiscaisProdutoUseCase", async ([FromServices] Command.Receivers.UseCase.ReceberNotasFiscaisProdutoHandler receiver, [FromBody] Command.UseCase.ReceberNotasFiscaisProdutoInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/EntradaInformarDocumentosOriginariosDaCargaUseCase", async ([FromServices] Command.Receivers.UseCase.InformarDocumentosOriginariosDaCargaHandler receiver, [FromBody] Command.UseCase.InformarDocumentosOriginariosDaCargaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/ContingenciaIniciarContingenciaFiscalUseCase", async ([FromServices] Command.Receivers.UseCase.IniciarContingenciaFiscalHandler receiver, [FromBody] Command.UseCase.IniciarContingenciaFiscalInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/ContingenciaConsultarProcessamentoContingenciaFiscalUseCase", async ([FromServices] Command.Receivers.UseCase.ConsultarProcessamentoContingenciaFiscalHandler receiver, [FromBody] Command.UseCase.ConsultarProcessamentoContingenciaFiscalInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/ContingenciaBaixarPacoteContingenciaFiscalUseCase", async ([FromServices] Command.Receivers.UseCase.BaixarPacoteContingenciaFiscalHandler receiver, [FromBody] Command.UseCase.BaixarPacoteContingenciaFiscalInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/TesteIniciarSagaTesteSyncUseCase", async ([FromServices] Command.Receivers.UseCase.IniciarSagaTesteSyncHandler receiver, [FromBody] Command.UseCase.IniciarSagaTesteSyncInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/CTeReceberRomaneioConsolidadoParaCTeUseCase", async ([FromServices] Command.Receivers.UseCase.ReceberRomaneioConsolidadoParaCTeHandler receiver, [FromBody] Command.UseCase.ReceberRomaneioConsolidadoParaCTeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/CTeSolicitarEmissaoCTeUseCase", async ([FromServices] Command.Receivers.UseCase.SolicitarEmissaoCTeHandler receiver, [FromBody] Command.UseCase.SolicitarEmissaoCTeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/CTeAutorizarCTeUseCase", async ([FromServices] Command.Receivers.UseCase.AutorizarCTeHandler receiver, [FromBody] Command.UseCase.AutorizarCTeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/CTePublicarCTeAutorizadoParaMDFeUseCase", async ([FromServices] Command.Receivers.UseCase.PublicarCTeAutorizadoParaMDFeHandler receiver, [FromBody] Command.UseCase.PublicarCTeAutorizadoParaMDFeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/CTeUtilitariosConsultarSituacaoCTeUseCase", async ([FromServices] Command.Receivers.UseCase.ConsultarSituacaoCTeHandler receiver, [FromBody] Command.UseCase.ConsultarSituacaoCTeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/CTeUtilitariosObterXmlCTeUseCase", async ([FromServices] Command.Receivers.UseCase.ObterXmlCTeHandler receiver, [FromBody] Command.UseCase.ObterXmlCTeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/CTeUtilitariosGerarDacteUseCase", async ([FromServices] Command.Receivers.UseCase.GerarDacteHandler receiver, [FromBody] Command.UseCase.GerarDacteInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/MDFeSolicitarEmissaoMDFeUseCase", async ([FromServices] Command.Receivers.UseCase.SolicitarEmissaoMDFeHandler receiver, [FromBody] Command.UseCase.SolicitarEmissaoMDFeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/MDFeAutorizarMDFeUseCase", async ([FromServices] Command.Receivers.UseCase.AutorizarMDFeHandler receiver, [FromBody] Command.UseCase.AutorizarMDFeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/MDFeEncerrarMDFeUseCase", async ([FromServices] Command.Receivers.UseCase.EncerrarMDFeHandler receiver, [FromBody] Command.UseCase.EncerrarMDFeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/MDFeUtilitariosConsultarSituacaoMDFeUseCase", async ([FromServices] Command.Receivers.UseCase.ConsultarSituacaoMDFeHandler receiver, [FromBody] Command.UseCase.ConsultarSituacaoMDFeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/MDFeUtilitariosObterXmlMDFeUseCase", async ([FromServices] Command.Receivers.UseCase.ObterXmlMDFeHandler receiver, [FromBody] Command.UseCase.ObterXmlMDFeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/MDFeUtilitariosGerarDamdfeUseCase", async ([FromServices] Command.Receivers.UseCase.GerarDamdfeHandler receiver, [FromBody] Command.UseCase.GerarDamdfeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/SEFAZValidarCertificadoDigitalUseCase", async ([FromServices] Command.Receivers.UseCase.ValidarCertificadoDigitalHandler receiver, [FromBody] Command.UseCase.ValidarCertificadoDigitalInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/ContingenciaInformarNotasFiscaisContingenciaUseCase", async ([FromServices] Command.Receivers.UseCase.InformarNotasFiscaisContingenciaHandler receiver, [FromBody] Command.UseCase.InformarNotasFiscaisContingenciaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/ContingenciaEscolherModeloAgrupamentoCTeContingenciaUseCase", async ([FromServices] Command.Receivers.UseCase.EscolherModeloAgrupamentoCTeContingenciaHandler receiver, [FromBody] Command.UseCase.EscolherModeloAgrupamentoCTeContingenciaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/ContingenciaInformarFreteERateioContingenciaUseCase", async ([FromServices] Command.Receivers.UseCase.InformarFreteERateioContingenciaHandler receiver, [FromBody] Command.UseCase.InformarFreteERateioContingenciaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/ContingenciaInformarDadosTransporteContingenciaUseCase", async ([FromServices] Command.Receivers.UseCase.InformarDadosTransporteContingenciaHandler receiver, [FromBody] Command.UseCase.InformarDadosTransporteContingenciaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/ContingenciaConfirmarPlanoEmissaoFiscalContingenciaUseCase", async ([FromServices] Command.Receivers.UseCase.ConfirmarPlanoEmissaoFiscalContingenciaHandler receiver, [FromBody] Command.UseCase.ConfirmarPlanoEmissaoFiscalContingenciaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/ContingenciaInformarResultadoEmissaoFiscalContingenciaUseCase", async ([FromServices] Command.Receivers.UseCase.InformarResultadoEmissaoFiscalContingenciaHandler receiver, [FromBody] Command.UseCase.InformarResultadoEmissaoFiscalContingenciaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/TesteAcordarSagaTesteSyncPasso3UseCase", async ([FromServices] Command.Receivers.UseCase.AcordarSagaTesteSyncPasso3Handler receiver, [FromBody] Command.UseCase.AcordarSagaTesteSyncPasso3InputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/SEFAZRegistrarCertificadoDigitalContingenciaUseCase", async ([FromServices] Command.Receivers.UseCase.RegistrarCertificadoDigitalContingenciaHandler receiver, [FromBody] Command.UseCase.RegistrarCertificadoDigitalContingenciaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/CTeUtilitariosCancelarCTeUseCase", async ([FromServices] Command.Receivers.UseCase.CancelarCTeHandler receiver, [FromBody] Command.UseCase.CancelarCTeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/CTeUtilitariosCorrigirCTeUseCase", async ([FromServices] Command.Receivers.UseCase.CorrigirCTeHandler receiver, [FromBody] Command.UseCase.CorrigirCTeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/MDFeUtilitariosCancelarMDFeUseCase", async ([FromServices] Command.Receivers.UseCase.CancelarMDFeHandler receiver, [FromBody] Command.UseCase.CancelarMDFeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/MDFeUtilitariosIncluirCondutorMDFeUseCase", async ([FromServices] Command.Receivers.UseCase.IncluirCondutorMDFeHandler receiver, [FromBody] Command.UseCase.IncluirCondutorMDFeInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/MDFeUtilitariosEncerrarMDFePorChaveUseCase", async ([FromServices] Command.Receivers.UseCase.EncerrarMDFePorChaveHandler receiver, [FromBody] Command.UseCase.EncerrarMDFePorChaveInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Fiscal/CTeUtilitariosCancelarCTeExternoUseCase", async ([FromServices] Command.Receivers.UseCase.CancelarCTeExternoHandler receiver, [FromBody] Command.UseCase.CancelarCTeExternoInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/FileUpload/InfraStarSessionUploadUseCase", async ([FromServices] Command.Receivers.UseCase.StarSessionUploadHandler receiver, [FromBody] Command.UseCase.StarSessionUploadInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/FileUpload/InfraSendFileUseCase", async ([FromServices] Command.Receivers.UseCase.SendFileHandler receiver, [FromForm] Command.UseCase.SendFileInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).DisableAntiforgery()
.Accepts<Command.UseCase.SendFileInputCommand>("multipart/form-data")
.RequireAuthorization();


app.MapPost("/yapi/Saga/OperacaoRetrySagaStepUseCase", async ([FromServices] Command.Receivers.UseCase.RetrySagaStepHandler receiver, [FromBody] Command.UseCase.RetrySagaStepInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Y/ContascreateContaUseCase", async ([FromServices] Command.Receivers.UseCase.CreateContaHandler receiver, [FromBody] Command.UseCase.CreateContaInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
});


app.MapPost("/yapi/Y/ContasLoginUseCase", async ([FromServices] Command.Receivers.UseCase.LoginHandler receiver, [FromBody] Command.UseCase.LoginInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Y/ContasRecoveryAccountUseCase", async ([FromServices] Command.Receivers.UseCase.RecoveryAccountHandler receiver, [FromBody] Command.UseCase.RecoveryAccountInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


app.MapPost("/yapi/Y/ContasOpenApplicationSessionUseCase", async ([FromServices] Command.Receivers.UseCase.OpenApplicationSessionHandler receiver, [FromBody] Command.UseCase.OpenApplicationSessionInputCommand command) =>
{
try
{
var result = await receiver.ExecuteAsync(command);
if (result.StatusCode == 200)
    return Results.Ok(result.Data);
else if (result.StatusCode == 403)
    return Results.Json(result, statusCode: 403);
else if (result.StatusCode == 409)
    return Results.Json(result, statusCode: 409);
else
    return Results.BadRequest(result);
}
catch (Exception ex)
{
return Results.Problem(ex.Message);
}
}).RequireAuthorization();


#endregion
}
}
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureAPIEndpointsMigration