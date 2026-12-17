using Aplication.Interfaces.Services;
using Command.Media;
using Command.UseCase;
using Dominio.Interfaces;
using RepositoryInterfaces.Patterns.Command;

namespace Command.Receivers.UseCase;

public partial class RecuperarFotosAlbumHandler
{
    private readonly PhotoRecovery _recovery;
    public RecuperarFotosAlbumHandler(ILogger logger, IExecutionContext context, PhotoRecovery recovery) : base(logger, context)
    { _logger = logger; _executionContext = context; _recovery = recovery; }

    protected partial async Task<State<RecuperarFotosAlbumOutputCommand>> CustomActionHookAsync(
        State<RecuperarFotosAlbumOutputCommand> state, RecuperarFotosAlbumInputCommand comand, CancellationToken cancellationToken)
    {
        try
        {
            var correlation = await _recovery.Request(comand.AlbumId, comand.PublicacaoAlbumId, comand.VideoUploadToken, cancellationToken);
            return Success("Recuperacao solicitada.", new RecuperarFotosAlbumOutputCommand
            { Aceito = true, CorrelationId = correlation, Mensagem = "Recuperacao solicitada. As imagens terao a qualidade disponivel no video." });
        }
        catch (PhotoRecoveryException error) { return ValidationError(error.Message); }
        catch (IOException) { return ValidationError("Armazenamento indisponivel. Tente novamente."); }
    }
}
