using System.Text.Json;
using Command.Interfaces.Patterns.FileStore;
using Command.Media;
using Command.Patterns.OutBox;
using Dominio.Patterns.Saga;

namespace Command.Receivers;

public partial class ExtrairFotosVideoHandler(OutboxService outbox, IFileStorage storage)
{
    partial void CustomExecute(SagaBase saga, SagaStepBase step)
    {
        var manifestKey = PhotoRecovery.ManifestKey(int.Parse(saga.EntityId), saga.CorrelationId.ToString("D"));
        using var manifest = storage.OpenRead(new StoragePath(manifestKey));
        outbox.AddOutBoxEvent("media.album.photos.recover.requested", new RecoveryRequest(manifestKey),
            "PublicacaoAlbum", saga.EntityId, Guid.NewGuid().ToString("D"), step.CorrelationId, 1,
            new { exchange = "media.tasks", routingKey = "media.album.photos.recover", taskName = "app.tasks.recover_photos" }, saga.Id, step.Id);
    }

    partial void CustomApplyResponse(SagaBase saga, SagaStepBase step, string payload)
    {
        var message = JsonSerializer.Deserialize<RenderAlbumResultMessage>(payload)
            ?? throw new SagaStepExecutionException("Retorno de recuperacao invalido.", retryable: false);
        if (message.CorrelationId != step.CorrelationId || message.Status != "media.album.photos.recover.completed"
            || message.Result?.OutputStorageKey != PhotoRecovery.ManifestKey(int.Parse(saga.EntityId), saga.CorrelationId.ToString("D")))
            throw new SagaStepExecutionException("A recuperacao nao foi concluida. Verifique o MP4 e tente novamente.", retryable: false);
    }
}
