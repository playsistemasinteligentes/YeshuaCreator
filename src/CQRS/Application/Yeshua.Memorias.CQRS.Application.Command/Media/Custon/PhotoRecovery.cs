using System.Text.Json;
using System.Security.Cryptography;
using Aplication.Interfaces.Services;
using Command.Interfaces.Patterns.FileStore;
using Dominio.Media;
using Dominio.Patterns.Saga;
using Dominio.Saga;
using IRepository.Read;
using IRepository.Write;
using RepositoryInterfaces.Patterns.UnitOfWork;

namespace Command.Media;

// Coordenacao especifica do Memorias; as bordas de execucao continuam Commands e steps de saga.
public sealed class PhotoRecovery(IAlbumReadRepository albums, IPublicacaoAlbumReadRepository publications,
    IPublicacaoAlbumWriteRepository write, IyFileUploadReadRepository uploads, IySagaWriteRepository sagas,
    IFileStorage storage, IUnitOfWork unitOfWork, IExecutionContext context)
{
    public async Task<RecoveryAvailability> Inspect(int albumId, int publicationId, CancellationToken ct)
    {
        if (albumId <= 0 || publicationId < 0 || context.TenantID <= 0 || context.UserId <= 0)
            throw new PhotoRecoveryException("Informe um album e uma publicacao validos.");
        var album = albums.FirstById(albumId);
        if (context.TenantID <= 0 || context.UserId <= 0 || album is null || album.deleted
            || album.tenantid != context.TenantID || album.userid != context.UserId)
            throw new PhotoRecoveryException("Album nao encontrado.");
        var photos = publications.GetRecoveryPhotos(albumId, context.TenantID, context.UserId);
        var missing = new List<RecoveryPhoto>();
        foreach (var photo in photos)
        {
            ct.ThrowIfCancellationRequested();
            if (!await Exists(photo.StorageKey, ct)) missing.Add(photo);
        }
        var publication = publications.GetRecoveryPublication(albumId, publicationId, context.TenantID, context.UserId);
        PhotoRecoveryMap? map = null;
        if (publication is not null) PhotoRecoveryMap.TryDecode(publication.Map, out map);
        var covered = map is null ? new HashSet<int>() : Enumerable.Range(0, map.PhotoCount).Select(map.PhotoId).ToHashSet();
        var job = publications.GetRecoveryJob(albumId, context.TenantID, context.UserId, context.ProcessingScope);
        var active = job?.Status is 0 or 1;
        write.SavePhotoAvailability(albumId, context.TenantID, context.UserId, missing.Count, DateTime.UtcNow);
        return new(photos, missing, publication, map,
            missing.Count(photo => photo.UploadId > 0 && covered.Contains(photo.Id)),
            publication is not null && await Exists(publication.VideoKey, ct), active, job?.Status == 3);
    }

    public async Task<string> Request(int albumId, int publicationId, string? videoToken, CancellationToken ct)
    {
        var availability = await Inspect(albumId, publicationId, ct);
        if (availability.Active) throw new PhotoRecoveryException("A recuperacao ja esta em andamento. Use Atualizar fotos para consultar.");
        if (availability.Missing.Count == 0) throw new PhotoRecoveryException("Todas as fotos ja estao disponiveis.");
        if (availability.Map is null || availability.Publication is null || availability.Recoverable == 0)
            throw new PhotoRecoveryException("Nenhuma foto ausente tem referencia nesta publicacao. Publique novamente enquanto as fotos estiverem disponiveis.");
        var publication = availability.Publication;
        var source = publication.VideoKey ?? "";
        if (!string.IsNullOrWhiteSpace(videoToken))
        {
            var upload = uploads.FirstByOperationalEntityId(videoToken);
            if (upload is null || upload.deleted || upload.tenantid != context.TenantID || upload.userid != context.UserId
                || upload.status != 1 || upload.type != "memorias.recovery-video" || upload.entitytype != "PublicacaoAlbum"
                || upload.entityid != publication.Id.ToString(System.Globalization.CultureInfo.InvariantCulture))
                throw new PhotoRecoveryException("Video enviado nao pertence a esta publicacao.");
            source = upload.filepath;
        }
        source = source.Replace('\\', '/');
        if (!source.StartsWith($"{MemoriasStorage.Publications.Path.Replace('\\','/')}/{publication.Id}/", StringComparison.Ordinal)
            || source.Split('/').Any(part => part is ".." or "."))
            throw new PhotoRecoveryException("Video nao pertence a esta publicacao.");
        RecoveryYouTubeSource? youtubeSource = null;
        if (!await Exists(source, ct))
        {
            if (!publication.CanDownloadDirect || !string.IsNullOrWhiteSpace(videoToken))
                throw new PhotoRecoveryException("O video local tambem expirou. Videos privados exigem exportacao autorizada pela API ou envio do MP4 desta publicacao.");
            youtubeSource = new("direct", publication.YouTubeVideoId!, publication.ChannelId!, publication.Privacy == 3 ? "public" : "unlisted");
        }

        var recoveryId = Guid.NewGuid();
        var correlation = recoveryId.ToString("D");
        var filePrefix = recoveryId.ToString("N");
        var map = availability.Map;
        var missing = availability.Missing.Where(photo => photo.UploadId > 0).ToDictionary(photo => photo.Id);
        var frames = new List<RecoveryFrame>();
        for (var i = 0; i < map.PhotoCount; i++)
        {
            if (!missing.Remove(map.PhotoId(i), out var photo)) continue;
            var key = StoragePathBuilder.Build(MemoriasStorage.Photos, $"{context.TenantID}/{photo.UploadId}/{filePrefix}-{photo.Id}.jpg").Value.Replace('\\', '/');
            frames.Add(new(photo.Id, photo.UploadId, photo.StorageKey, key, map.Frame(i), map.Rotation(i)));
        }
        var manifestKey = ManifestKey(publication.Id, correlation);
        var manifest = new RecoveryManifest(1, albumId, publication.Id, context.TenantID, context.UserId,
            source.Replace('\\', '/'), map.Fps, map.TotalFrames, frames, youtubeSource);
        var saga = new RecuperarFotosAlbumSaga { CreatedAt = DateTime.UtcNow, NextExecutionAt = DateTime.UtcNow };
        saga.SetCorrelationId(correlation);
        saga.Start(publication.Id.ToString(), "PublicacaoAlbumEntity");
        saga.GetCurrent()!.SetPayload(JsonSerializer.Serialize(new RecoveryRequest(manifestKey)));
        if (context.TryGetOperationalIdentity(out var identity))
        {
            saga.SetOperationalIdentity(identity.RootOperationId, identity.OperationId, identity.ExecutionId, identity.CausationId);
            saga.GetCurrent()!.SetOperationalIdentity(identity.RootOperationId, identity.OperationId, identity.ExecutionId, identity.CausationId);
        }
        unitOfWork.BeginTran();
        try
        {
            if (!write.LockPhotoRecovery(albumId, context.TenantID, context.UserId, context.ProcessingScope, DateTime.UtcNow))
                throw new PhotoRecoveryException("Album em processamento. Aguarde a operacao atual terminar.");
            using (var stream = storage.OpenWrite(new StoragePath(manifestKey))) JsonSerializer.Serialize(stream, manifest, JsonOptions);
            sagas.Save(saga);
            unitOfWork.Commit();
        }
        catch { unitOfWork.Rollback(); throw; }
        return correlation;
    }

    public async Task Apply(RecoveryManifest manifest, CancellationToken ct)
    {
        if (manifest.TenantId != context.TenantID || manifest.UserId != context.UserId)
            throw new PhotoRecoveryException("Recuperacao fora do contexto atual.");
        foreach (var frame in manifest.Photos)
        {
            ct.ThrowIfCancellationRequested();
            if (await Exists(frame.PreviousKey, ct)) continue;
            var expected = $"{MemoriasStorage.Photos.Path.Replace('\\','/')}/{context.TenantID}/{frame.UploadId}/";
            if (!frame.OutputStorageKey.StartsWith(expected, StringComparison.Ordinal) || frame.OutputStorageKey.Contains("..", StringComparison.Ordinal))
                throw new PhotoRecoveryException("Arquivo recuperado fora do album.");
            using var image = storage.OpenRead(new StoragePath(frame.OutputStorageKey));
            if (!image.CanSeek || image.Length is <= 0 or > 25 * 1024 * 1024)
                throw new PhotoRecoveryException("Imagem recuperada invalida.");
            var header = new byte[3];
            await image.ReadExactlyAsync(header, ct);
            if (header[0] != 255 || header[1] != 216 || header[2] != 255)
                throw new PhotoRecoveryException("Imagem recuperada nao e JPEG.");
            image.Position = 0;
            var hash = Convert.ToHexString(await SHA256.HashDataAsync(image, ct));
            // A verificacao imediatamente antes do UPDATE preserva qualquer original que reapareca.
            if (!await Exists(frame.PreviousKey, ct))
                write.ApplyRecoveredPhoto(manifest.AlbumId, manifest.PublicationId, frame.PhotoId, frame.UploadId,
                    context.TenantID, context.UserId, frame.PreviousKey, frame.OutputStorageKey, image.Length, hash);
        }
        await Inspect(manifest.AlbumId, manifest.PublicationId, ct);
    }

    public ValueTask<bool> Exists(string? key, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(key)) return new(false);
        ct.ThrowIfCancellationRequested();
        try
        {
            // OpenRead distingue arquivo ausente de falha de permissao/I/O (File.Exists nao distingue).
            using var stream = storage.OpenRead(new StoragePath(key));
            return new(true);
        }
        catch (FileNotFoundException) { return new(false); }
        catch (DirectoryNotFoundException) { return new(false); }
    }

    public static string ManifestKey(int publicationId, string correlation) =>
        MemoriasStorage.PublicationPath(publicationId, $"recovery/{Guid.Parse(correlation):N}/manifest.json").Value.Replace('\\', '/');
    public static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true };
}

public sealed record RecoveryAvailability(IReadOnlyList<RecoveryPhoto> Photos, IReadOnlyList<RecoveryPhoto> Missing,
    RecoveryPublication? Publication, PhotoRecoveryMap? Map, int Recoverable, bool VideoAvailable, bool Active, bool Failed);
public sealed record RecoveryRequest(string ManifestPath);
public sealed record RecoveryManifest(int Version, int AlbumId, int PublicationId, int TenantId, int UserId,
    string SourceVideoStorageKey, int Fps, long TotalFrames, IReadOnlyList<RecoveryFrame> Photos, RecoveryYouTubeSource? YouTubeSource = null);
public sealed record RecoveryYouTubeSource(string Provider, string VideoId, string ChannelId, string Privacy);
public sealed record RecoveryFrame(int PhotoId, int UploadId, string PreviousKey, string OutputStorageKey, long Frame, int Rotation);
public sealed class PhotoRecoveryException(string message) : Exception(message);
