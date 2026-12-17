using System.Text.Json;
using Command.Interfaces.Patterns.FileStore;
using Command.Media;
using Dominio.Patterns.Saga;

namespace Command.Receivers;

public partial class AplicarFotosRecuperadasHandler(PhotoRecovery recovery, IFileStorage storage)
{
    partial void CustomExecute(SagaBase saga, SagaStepBase step)
    {
        using var stream = storage.OpenRead(new StoragePath(PhotoRecovery.ManifestKey(int.Parse(saga.EntityId), saga.CorrelationId.ToString("D"))));
        var manifest = JsonSerializer.Deserialize<RecoveryManifest>(stream, PhotoRecovery.JsonOptions)
            ?? throw new SagaStepExecutionException("Manifesto de recuperacao indisponivel.", retryable: false);
        recovery.Apply(manifest, CancellationToken.None).GetAwaiter().GetResult();
    }
    partial void CustomApplyResponse(SagaBase saga, SagaStepBase step, string payload) { }
}
