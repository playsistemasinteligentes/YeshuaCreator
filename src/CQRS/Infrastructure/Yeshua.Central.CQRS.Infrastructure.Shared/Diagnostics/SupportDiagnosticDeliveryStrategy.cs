using Command.Patterns.OutBox;
using Aplication.Interfaces.Services;
using RepositoryInterfaces.Diagnostics;
using System.Text.Json;

namespace Central.Diagnostics;

// Uses the existing Outbox retry/lease and Inbox receipt; no additional worker or queue.
public sealed class SupportDiagnosticDeliveryStrategy(ISupportDiagnosticCollector collector, IExecutionContext context) : IOutboxDeliveryStrategy
{
    public int TransportType => 2;

    public async Task<ExternalExecutionResult?> DeliverAsync(OutboxDeliveryRequest delivery, CancellationToken token)
    {
        if (delivery.Message.Type != "support.diagnostic.collect"
            || delivery.ResultContract != "central.diagnostic.collected" || delivery.TransportType != TransportType)
            throw new OutboxDeliveryException("diagnostic_contract_invalid", "Contrato da coleta invalido.", false);
        DiagnosticCollectionRequest request;
        try
        {
            if (delivery.Message.Payload is not string json) throw new JsonException();
            request = JsonSerializer.Deserialize(json, SupportDiagnosticJson.Default.DiagnosticCollectionRequest)
                ?? throw new JsonException();
            if (request.TenantId != delivery.TenantId || request.TenantId != context.TenantID
                || request.UserId <= 0 || request.UserId != context.UserId)
                throw new JsonException();
        }
        catch (JsonException)
        { throw new OutboxDeliveryException("diagnostic_request_invalid", "Pedido da coleta invalido.", false); }

        DiagnosticCollectionResult result;
        try { result = await collector.CollectAsync(request, token); }
        catch (ArgumentException)
        { throw new OutboxDeliveryException("diagnostic_scope_invalid", "Pedido fora do escopo da coleta.", false); }
        return ExternalExecutionResult.Create(delivery, "support.diagnostic.collected",
            JsonSerializer.SerializeToElement(result, SupportDiagnosticJson.Default.DiagnosticCollectionResult));
    }
}
