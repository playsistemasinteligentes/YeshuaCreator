using Clinica.Modelos;

namespace IRepository.Read;

public partial interface ISesoesReadRepository
{
    IReadOnlyList<ModeloResumo> ConsultarModelosResumo();
    ModeloResumo ExigirModeloResumo(string id);
    ConfiguracaoResumo PrepararResumoConsulta(int sessaoId);
}
