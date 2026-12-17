// <yeshua>
// artifact: DSL_SEEDED_CUSTOM_OWNED_BY_DEV
// createdBy: DSL
// ownership: IA_DEV
// editable: true
// regeneration: NEVER_OVERWRITE
// sourceOfTruth: THIS_FILE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationHandlesAndResolvers
// </yeshua>

using System.Text.Json;
using Command.Interfaces.Patterns.FileStore;
using Dominio.Patterns.Saga;
using Dominio.Media;
using IRepository.Read;
using IRepository.Write;

namespace Command.Receivers
{
    public partial class PrepararManifestoAlbumHandler
    {
        private readonly IPublicacaoAlbumReadRepository _publicacaoReadRepository;
        private readonly IPublicacaoAlbumWriteRepository _publicacaoWriteRepository;
        private readonly IAlbumReadRepository _albumReadRepository;
        private readonly IAlbumFotoReadRepository _albumFotoReadRepository;
        private readonly IFotoReadRepository _fotoReadRepository;
        private readonly IFileStorage _fileStorage;

        public PrepararManifestoAlbumHandler(
            IPublicacaoAlbumReadRepository publicacaoReadRepository,
            IPublicacaoAlbumWriteRepository publicacaoWriteRepository,
            IAlbumReadRepository albumReadRepository,
            IAlbumFotoReadRepository albumFotoReadRepository,
            IFotoReadRepository fotoReadRepository,
            IFileStorage fileStorage)
        {
            _publicacaoReadRepository = publicacaoReadRepository;
            _publicacaoWriteRepository = publicacaoWriteRepository;
            _albumReadRepository = albumReadRepository;
            _albumFotoReadRepository = albumFotoReadRepository;
            _fotoReadRepository = fotoReadRepository;
            _fileStorage = fileStorage;
        }

        partial void CustomExecute(SagaBase saga, SagaStepBase step)
        {
            var publicacaoId = GetPublicacaoId(saga);
            var publicacao = _publicacaoReadRepository.FirstById(publicacaoId)
                ?? throw new SagaStepExecutionException("Publicacao do album nao encontrada.", retryable: false);

            var album = _albumReadRepository.FirstById(publicacao.albumid)
                ?? throw new SagaStepExecutionException("Album da publicacao nao encontrado.", retryable: false);

            if (!VideoQualityProfiles.TryResolve(publicacao.qualidadevideo, out var quality))
                throw new SagaStepExecutionException("Qualidade do video da publicacao invalida.", retryable: false);
            if (!VideoPresentation.TryModel(publicacao.modelovideo, out var model) || !VideoPresentation.ValidMusic(publicacao.musicaid) || !VideoPresentation.ValidVolume(publicacao.volumemusica))
                throw new SagaStepExecutionException("Apresentacao da publicacao invalida.", retryable: false);

            var links = _albumFotoReadRepository
                .GetAllByAlbumId(album.id)
                .Where(albumFoto => !albumFoto.deleted)
                .OrderBy(albumFoto => albumFoto.ordem)
                .ThenBy(albumFoto => albumFoto.id)
                .ToArray();
            var storedMap = _publicacaoReadRepository.GetRecoveryMap(publicacaoId);
            PhotoRecoveryMap map;
            if (storedMap is not null)
            {
                if (!PhotoRecoveryMap.TryDecode(storedMap, out var captured))
                    throw new SagaStepExecutionException("Mapa da publicacao invalido.", retryable: false);
                map = captured!;
            }
            else
            {
                if (links.Length == 0)
                    throw new SagaStepExecutionException("O album nao possui fotos para publicacao.", retryable: false);
                if (links.Any(link => link.rotacao is not (0 or 90 or 180 or 270)))
                    throw new SagaStepExecutionException("Rotacao da foto invalida para renderizacao.", retryable: false);
                map = PhotoRecoveryMap.Create(30, checked(Math.Max(1, album.segundosporfoto) * 30),
                    links.Select(link => new RecoveryMapPhoto(link.fotoid, link.rotacao)).ToArray());
            }
            var captions = links.GroupBy(link => link.fotoid).ToDictionary(group => group.Key, group => group.First().legenda ?? string.Empty);
            var fotos = Enumerable.Range(0, map.PhotoCount).Select(index =>
                {
                    var photoId = map.PhotoId(index);
                    var foto = _fotoReadRepository.FirstById(photoId)
                        ?? throw new SagaStepExecutionException($"Foto {photoId} nao encontrada.", retryable: false);
                    if (foto.deleted || string.IsNullOrWhiteSpace(foto.storagekey))
                        throw new SagaStepExecutionException($"Foto {photoId} invalida para renderizacao.", retryable: false);
                    var photoPath = StoragePathBuilder.BuildFromFullPath(Command.Media.MemoriasStorage.Photos, foto.storagekey);
                    if (!_fileStorage.ExistsAsync(photoPath, CancellationToken.None).GetAwaiter().GetResult())
                        throw new SagaStepExecutionException($"Foto {photoId} indisponivel no armazenamento volatil. Reenvie a foto e solicite uma nova publicacao.", retryable: false);

                    return new AlbumRenderPhoto(
                        foto.storagekey.Replace('\\', '/'),
                        map.FramesPerPhoto / map.Fps,
                        captions.GetValueOrDefault(photoId, string.Empty),
                        map.Rotation(index));
                })
                .ToArray();

            if (fotos.Length == 0)
                throw new SagaStepExecutionException("O album nao possui fotos para publicacao.", retryable: false);

            var manifestPath = Command.Media.MemoriasStorage.PublicationPath(publicacaoId, "manifest.json");
            var manifestStorageKey = manifestPath.Value.Replace('\\', '/');
            var outputStorageKey = Command.Media.MemoriasStorage.PublicationPath(publicacaoId, "video.mp4").Value.Replace('\\', '/');
            var music = VideoPresentation.FindMusic(publicacao.musicaid);
            var manifest = new AlbumRenderManifest(
                1,
                outputStorageKey,
                quality.Width,
                quality.Height,
                map.Fps,
                map.FramesPerPhoto / map.Fps,
                fotos,
                (int)quality.Quality,
                quality.Crf,
                model.Motion, model.Transition, model.TransitionSeconds, model.Zoom,
                music == null ? null : Command.Media.MemoriasStorage.MusicPath(music).Value.Replace('\\', '/'),
                publicacao.volumemusica / 100d);

            if (!_publicacaoWriteRepository.CaptureRecoveryMap(publicacaoId, map.Encode()))
                throw new SagaStepExecutionException("Outra referencia ja foi capturada para esta publicacao.", retryable: false);

            using (var stream = _fileStorage.OpenWrite(manifestPath))
            {
                JsonSerializer.Serialize(stream, manifest, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                });
            }

            _publicacaoWriteRepository.UpdateManifestStorageKey(publicacaoId, manifestStorageKey);
            _publicacaoWriteRepository.UpdateVideoStorageKey(publicacaoId, outputStorageKey);
            _publicacaoWriteRepository.UpdateStatus(publicacaoId, MemoriasPublicationStatus.ManifestoPreparado);
            _publicacaoWriteRepository.UpdateMensagem(publicacaoId, "Manifesto preparado para renderizacao.");
            step.SetPayload(JsonSerializer.Serialize(new { manifestStorageKey, outputStorageKey }));
        }

        partial void CustomApplyResponse(SagaBase saga, SagaStepBase step, string payload)
        {
        }

        private static int GetPublicacaoId(SagaBase saga)
        {
            return int.TryParse(saga.EntityId, out var id) && id > 0
                ? id
                : throw new SagaStepExecutionException("Saga sem PublicacaoAlbum associada.", retryable: false);
        }
    }
}

//Dominio.Schemas.CQRS.SourceCodeAplicationHandlesAndResolvers
