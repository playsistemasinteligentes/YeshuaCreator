using Clinica.Atendimentos;
using Clinica.Modelos;
using System.Text.Json;

namespace Read.Repository;

public partial class SesoesReadRepository
{
    public IReadOnlyList<ModeloResumo> ConsultarModelosResumo()
    {
        if (_executionContext.TenantID <= 0 || _executionContext.UserId <= 0 ||
            _unitOfWork.ExecuteScalar<int>("SELECT COUNT(*) FROM Profissional WHERE TenantID=@Tenant AND UsuarioAcessoId=@Actor AND Deleted=0", PainelParameters()) != 1)
            throw new AtendimentoException("Profissional não vinculado à clínica.", 403);
        return _unitOfWork.Query<ModeloResumoRow>(@"
            SELECT t.Id,t.Nome,t.ConfiguracaoJson,t.Ativo,
                CAST(CASE WHEN st.Id IS NOT NULL THEN 1 ELSE 0 END AS bit) Sistema,
                CAST(CASE WHEN st.Id IS NOT NULL AND t.StandardKey='essencial' THEN 1 ELSE 0 END AS bit) Padrao
            FROM TemplateResumo t LEFT JOIN yTenant st ON st.Id=t.TenantID AND st.SystemRole='configuration.standard' AND st.Deleted=0
            WHERE (t.TenantID=@Tenant OR st.Id IS NOT NULL) AND t.Deleted=0 ORDER BY t.Nome,t.Id", PainelParameters())
            .Select(row => {
                var definition = JsonSerializer.Deserialize(row.ConfiguracaoJson, ModelosResumoJson.Default.DefinicaoResumo)
                    ?? throw new AtendimentoException("Template inválido.");
                return ModelosResumo.Validar(new(row.Id,row.Nome,definition.OrientacaoGeral,definition.Campos,row.Sistema,row.Ativo,row.Padrao));
            }).ToArray();
    }

    public ModeloResumo ExigirModeloResumo(int id) => ConsultarModelosResumo().SingleOrDefault(m => m.Id==id && m.Ativo)
        ?? throw new AtendimentoException("O template não está disponível nesta clínica.",400);

    public ConfiguracaoResumo PrepararResumoConsulta(int sessaoId, int? templateResumoId = null)
    {
        if (templateResumoId is < 1) throw new AtendimentoException("Escolha um template válido.");
        var session=ExigirAtendimento(sessaoId);
        var catalog=ConsultarModelosResumo();
        var id=templateResumoId ?? (session.TemplateResumoPadraoId>0 ? session.TemplateResumoPadraoId : catalog.SingleOrDefault(m=>m.Sistema && m.Padrao && m.Ativo)?.Id);
        var selected=catalog.SingleOrDefault(m=>m.Id==id && m.Ativo)
            ?? throw new AtendimentoException("O template não está disponível nesta clínica. Escolha outro.");
        return ModelosResumo.Preparar(selected,session.ModeloConsulta);
    }
    private sealed class ModeloResumoRow
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string ConfiguracaoJson { get; set; } = "";
        public bool Ativo { get; set; }
        public bool Sistema { get; set; }
        public bool Padrao { get; set; }
    }
}
