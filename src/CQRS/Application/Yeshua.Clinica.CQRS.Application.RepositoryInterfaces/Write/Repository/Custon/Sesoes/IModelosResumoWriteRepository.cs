using Clinica.Modelos;

namespace IRepository.Write;

public partial interface ISesoesWriteRepository
{
    ModeloResumo SalvarModeloResumo(ModeloResumo modelo);
}
