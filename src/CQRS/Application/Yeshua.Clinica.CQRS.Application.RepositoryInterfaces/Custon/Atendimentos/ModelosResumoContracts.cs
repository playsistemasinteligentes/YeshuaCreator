using Clinica.Modelos;

namespace IRepository.Read;

public partial interface ISesoesReadRepository
{
    IReadOnlyList<ModeloResumo> ConsultarModelosResumo();
    ModeloResumo ExigirModeloResumo(int id);
    ConfiguracaoResumo PrepararResumoConsulta(int sessaoId, int? templateResumoId = null);
}
