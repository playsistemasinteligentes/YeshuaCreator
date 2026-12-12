using Clinica.Atendimentos;
using Clinica.Modelos;
using System.Text.Json;

namespace Input.Repository.Sesoes;

public partial class SesoesWriteRepository
{
    public global::Clinica.Modelos.ModeloResumo SalvarModeloResumo(global::Clinica.Modelos.ModeloResumo modelo)
    {
        var novo = string.IsNullOrEmpty(modelo.Id);
        if (!novo && !Guid.TryParseExact(modelo.Id, "N", out _))
            throw new AtendimentoException("Os exemplos do sistema são preservados. Salve uma cópia para personalizar.");
        modelo = ModelosResumo.Validar(modelo with { Id = novo ? Guid.NewGuid().ToString("N") : modelo.Id, Sistema = false });
        var json = JsonSerializer.Serialize(modelo, ModelosResumoJson.Default.ModeloResumo);
        var args = new { modelo.Id, modelo.Nome, modelo.Ativo, Json = json,
            Tenant = _insightContext.TenantID, Actor = _insightContext.UserId };
        var count = novo
            ? _UnitOfWork.Execute(@"INSERT INTO ModeloResumo(Id,Nome,ConfiguracaoJson,Ativo,TenantID,UserId,Deleted,Changed,OperationalEntityId)
                SELECT @Id,@Nome,@Json,@Ativo,@Tenant,@Actor,0,SYSUTCDATETIME(),@Id
                WHERE EXISTS(SELECT 1 FROM Profissional WHERE TenantID=@Tenant AND UsuarioAcessoId=@Actor AND Deleted=0)", args)
            : _UnitOfWork.Execute(@"UPDATE ModeloResumo SET Nome=@Nome,ConfiguracaoJson=@Json,Ativo=@Ativo,Changed=SYSUTCDATETIME(),UserId=@Actor
                WHERE Id=@Id AND TenantID=@Tenant AND Deleted=0
                AND EXISTS(SELECT 1 FROM Profissional WHERE TenantID=@Tenant AND UsuarioAcessoId=@Actor AND Deleted=0)", args);
        if (count != 1) throw new AtendimentoException("Template indisponível para esta clínica.", 403);
        return modelo;
    }

    public int SelecionarModeloResumoConsulta(int sessaoId, int versao, string modeloResumoId)
    {
        var result = _UnitOfWork.Query<int>(@"UPDATE s SET ModeloResumoId=NULLIF(@Modelo,''),
                VersaoAtendimento=VersaoAtendimento+1,Changed=SYSUTCDATETIME(),UserId=@Actor
            OUTPUT inserted.VersaoAtendimento FROM Sesoes s WHERE " + Own + @"
                AND s.Id=@Id AND s.VersaoAtendimento=@Versao AND s.RegistroFinalizadoEm IS NULL
                AND ISNULL(s.StatusProntuario,2)<>3",
            new { Id = sessaoId, Versao = versao, Modelo = modeloResumoId,
                Tenant = _insightContext.TenantID, Actor = _insightContext.UserId }).ToArray();
        if (result.Length != 1) throw new AtendimentoException("A consulta mudou ou o registro já foi finalizado. Atualize para continuar.", 409);
        return result[0];
    }
}
