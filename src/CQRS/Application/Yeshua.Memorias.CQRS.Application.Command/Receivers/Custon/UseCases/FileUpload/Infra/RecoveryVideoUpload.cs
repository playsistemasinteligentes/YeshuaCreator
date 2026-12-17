using Command.Interfaces.Patterns.FileStore;
using Command.Media;
using Command.UseCase;
using RepositoryInterfaces.Patterns.Command;

namespace Command.Receivers.UseCase;

public partial class SendFileHandler
{
    private async Task<State<SendFileOutputCommand>> SendRecoveryVideo(SendFileInputCommand command, CancellationToken ct)
    {
        if (command.FileStream is null || command.FileStream.Length is <= 0 or > 8 * 1024 * 1024
            || command.ChunkIndex is < 0 or > 1023)
            return ValidationError("Envie o video em partes de ate 8 MB.");
        _unitOfWork.BeginTran();
        try
        {
            var upload = _repWriteyFileUpload.LockRecoveryVideoUpload(command.token, _executionContext.TenantID,
                _executionContext.UserId, DateTime.UtcNow - UploadSessionLifetime);
            if (upload is null) throw new PhotoRecoveryException("Sessao de video invalida ou expirada.");
            if (upload.status == 1)
            {
                _unitOfWork.Commit();
                return Success("Video ja recebido.", new SendFileOutputCommand { Success = true, IsFinalized = true, ChunkIndex = command.ChunkIndex });
            }
            var next = string.IsNullOrEmpty(upload.filepath) ? 0 : int.Parse(Path.GetFileNameWithoutExtension(upload.filepath)) + 1;
            if (command.ChunkIndex < next)
            {
                _unitOfWork.Commit();
                return Success("Parte ja recebida.", new SendFileOutputCommand { Success = true, ChunkIndex = command.ChunkIndex });
            }
            if (command.ChunkIndex != next) throw new PhotoRecoveryException("Parte do video fora de ordem. Reinicie o envio.");
            var total = upload.filesize + command.FileStream.Length;
            if (total > 2L * 1024 * 1024 * 1024) throw new PhotoRecoveryException("O video deve ter no maximo 2 GB.");
            var part = MemoriasStorage.PublicationPath(int.Parse(upload.entityid), $"uploads/{upload.id}/chunks/{command.ChunkIndex}.part");
            await _fileStorage.SaveAsync(command.FileStream, part, ct);
            var key = part.Value;
            if (command.IsFinalChunk)
            {
                var final = MemoriasStorage.PublicationPath(int.Parse(upload.entityid), $"uploads/{upload.id}/video.mp4");
                using (var output = _fileStorage.OpenWrite(final))
                {
                    for (var i = 0; i <= command.ChunkIndex; i++)
                    {
                        using var input = _fileStorage.OpenRead(MemoriasStorage.PublicationPath(int.Parse(upload.entityid), $"uploads/{upload.id}/chunks/{i}.part"));
                        await input.CopyToAsync(output, 81920, ct);
                    }
                }
                using (var input = _fileStorage.OpenRead(final))
                {
                    var header = new byte[12];
                    if (input.Length != total || await input.ReadAtLeastAsync(header, 12, false, ct) < 12
                        || !header.AsSpan(4, 4).SequenceEqual("ftyp"u8))
                        throw new PhotoRecoveryException("O arquivo enviado nao e um MP4 valido.");
                }
                key = final.Value;
            }
            _repWriteyFileUpload.SaveRecoveryVideoProgress(upload.id, key.Replace('\\', '/'), total, command.IsFinalChunk);
            _unitOfWork.Commit();
            if (command.IsFinalChunk)
            {
                for (var i = 0; i <= command.ChunkIndex; i++)
                {
                    try { await _fileStorage.DeleteAsync(MemoriasStorage.PublicationPath(int.Parse(upload.entityid), $"uploads/{upload.id}/chunks/{i}.part"), CancellationToken.None); }
                    catch (Exception error) when (error is IOException or UnauthorizedAccessException) { /* A limpeza volatil removera partes restantes. */ }
                }
            }
            return Success("Video recebido.", new SendFileOutputCommand
            { Success = true, IsFinalized = command.IsFinalChunk, ChunkIndex = command.ChunkIndex });
        }
        catch (PhotoRecoveryException error) { _unitOfWork.Rollback(); return ValidationError(error.Message); }
        catch { _unitOfWork.Rollback(); throw; }
    }
}
