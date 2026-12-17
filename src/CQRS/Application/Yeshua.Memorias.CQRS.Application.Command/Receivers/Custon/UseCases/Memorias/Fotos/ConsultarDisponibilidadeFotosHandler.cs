using Aplication.Interfaces.Services;
using Command.Media;
using Command.UseCase;
using Dominio.Interfaces;
using RepositoryInterfaces.Patterns.Command;

namespace Command.Receivers.UseCase;

public partial class ConsultarDisponibilidadeFotosHandler
{
    private readonly PhotoRecovery _recovery;
    public ConsultarDisponibilidadeFotosHandler(ILogger logger, IExecutionContext context, PhotoRecovery recovery) : base(logger, context)
    { _logger = logger; _executionContext = context; _recovery = recovery; }

    protected partial async Task<State<ConsultarDisponibilidadeFotosOutputCommand>> CustomActionHookAsync(
        State<ConsultarDisponibilidadeFotosOutputCommand> state, ConsultarDisponibilidadeFotosInputCommand comand, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _recovery.Inspect(comand.AlbumId, comand.PublicacaoAlbumId, cancellationToken);
            return Success("Disponibilidade verificada.", new ConsultarDisponibilidadeFotosOutputCommand
            {
                AlbumId = comand.AlbumId, TotalFotos = result.Photos.Count, FotosAusentes = result.Missing.Count,
                FotosRecuperaveis = result.Recoverable, PublicacaoAlbumId = result.Publication?.Id ?? 0,
                VideoDisponivel = result.VideoAvailable, PossuiMapa = result.Map is not null,
                EmRecuperacao = result.Active, RecuperacaoFalhou = result.Failed,
                FotosRecuperadas = result.Photos.Where(photo => photo.RecoveredFrom > 0).Select(photo => photo.Id).ToList(),
                Mensagem = result.Active ? "Recuperacao em andamento. Use Atualizar fotos para consultar."
                    : result.Failed && result.Missing.Count > 0 ? "A ultima recuperacao falhou. O YouTube pode exigir autorizacao ou limitar o download. Envie o MP4 ou tente novamente mais tarde."
                    : result.Missing.Count == 0 ? "Todas as fotos estao disponiveis."
                    : result.Recoverable == 0 ? "As fotos expiraram e esta publicacao nao possui referencia para recupera-las."
                    : result.VideoAvailable ? "Existem fotos ausentes que podem ser recuperadas do video."
                    : result.Publication?.CanDownloadDirect == true ? "O video local expirou. Podemos tentar recuperar as fotos baixando a publicacao do YouTube."
                    : "O video local expirou. A recuperacao exige uma exportacao autorizada pela API ou o MP4 desta publicacao."
            });
        }
        catch (PhotoRecoveryException error) { return ValidationError(error.Message); }
        catch (IOException) { return ValidationError("Nao foi possivel verificar o armazenamento agora. Tente novamente."); }
        catch (UnauthorizedAccessException) { return ValidationError("Armazenamento indisponivel para verificacao."); }
    }
}
