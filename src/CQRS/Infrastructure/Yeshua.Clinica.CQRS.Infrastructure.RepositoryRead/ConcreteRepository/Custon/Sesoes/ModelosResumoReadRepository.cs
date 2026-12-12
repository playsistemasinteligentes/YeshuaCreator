using Clinica.Atendimentos;
using Clinica.Modelos;
using System.Text.Json;

namespace Read.Repository;

public partial class SesoesReadRepository
{
    public IReadOnlyList<ModeloResumo> ConsultarModelosResumo()
    {
        if (_executionContext.TenantID <= 0 || _executionContext.UserId <= 0 ||
            _unitOfWork.ExecuteScalar<int>(@"SELECT COUNT(*) FROM Profissional WHERE TenantID=@Tenant AND UsuarioAcessoId=@Actor AND Deleted=0",
                PainelParameters()) != 1)
            throw new AtendimentoException("Profissional não vinculado à clínica.", 403);
        var custom = _unitOfWork.Query<ModeloResumoRow>(
            "SELECT Id,Nome,ConfiguracaoJson,Ativo FROM ModeloResumo WHERE TenantID=@Tenant AND Deleted=0 ORDER BY Nome,Id",
            PainelParameters()).Select(row =>
        {
            var model = JsonSerializer.Deserialize(row.ConfiguracaoJson, ModelosResumoJson.Default.ModeloResumo)
                ?? throw new AtendimentoException("Template inválido.");
            return ModelosResumo.Validar(model with { Id = row.Id, Nome = row.Nome, Ativo = row.Ativo, Sistema = false });
        });
        return ModelosResumo.Exemplos.Concat(custom).ToArray();
    }

    public ModeloResumo ExigirModeloResumo(string id)
    {
        if (!ModelosResumo.IdentificadorValido(id)) throw new AtendimentoException("Template inválido.");
        return ConsultarModelosResumo().SingleOrDefault(m => m.Id == id && m.Ativo)
            ?? throw new AtendimentoException("O template não está disponível nesta clínica.", 400);
    }

    public ConfiguracaoResumo PrepararResumoConsulta(int sessaoId)
    {
        var session = ExigirAtendimento(sessaoId);
        var id = string.IsNullOrEmpty(session.ModeloResumoEfetivoId) ? ModelosResumo.Padrao : session.ModeloResumoEfetivoId;
        return ModelosResumo.Preparar(ExigirModeloResumo(id), session.ModeloConsulta);
    }
    private sealed class ModeloResumoRow
    {
        public string Id { get; set; } = "";
        public string Nome { get; set; } = "";
        public string ConfiguracaoJson { get; set; } = "";
        public bool Ativo { get; set; }
    }
}
