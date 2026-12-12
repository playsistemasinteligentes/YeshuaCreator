using Clinica.Atendimentos;
using Clinica.Modelos;
using System.Text.Json;

namespace Input.Repository.Sesoes;

public partial class SesoesWriteRepository
{
    public global::Clinica.Modelos.ModeloResumo SalvarModeloResumo(global::Clinica.Modelos.ModeloResumo modelo)
    {
        modelo=ModelosResumo.Validar(modelo with { Sistema=false, Padrao=false });
        var json=JsonSerializer.Serialize(new DefinicaoResumo(modelo.OrientacaoGeral,modelo.Campos),ModelosResumoJson.Default.DefinicaoResumo);
        var args=new { modelo.Id,modelo.Nome,modelo.Ativo,Json=json,Tenant=_insightContext.TenantID,Actor=_insightContext.UserId };
        const string owner=@" AND NOT EXISTS(SELECT 1 FROM yTenant WHERE Id=@Tenant AND SystemRole='configuration.standard')
            AND EXISTS(SELECT 1 FROM Profissional WHERE TenantID=@Tenant AND UsuarioAcessoId=@Actor AND Deleted=0)";
        if(modelo.Id==0) {
            var id=_UnitOfWork.ExecuteScalar<int>(@"
                INSERT TemplateResumo(Nome,ConfiguracaoJson,Ativo,TenantID,UserId,Deleted,Changed,OperationalEntityId)
                OUTPUT inserted.Id SELECT @Nome,@Json,@Ativo,@Tenant,@Actor,0,SYSUTCDATETIME(),REPLACE(CONVERT(varchar(36),NEWID()),'-','')
                WHERE @Tenant>0"+owner,args);
            if(id<=0) throw new AtendimentoException("Template indisponível para esta clínica.",403);
            return modelo with{Id=id};
        }
        var count=_UnitOfWork.Execute(@"
            UPDATE TemplateResumo SET Nome=@Nome,ConfiguracaoJson=@Json,Ativo=@Ativo,Changed=SYSUTCDATETIME(),UserId=@Actor
            WHERE Id=@Id AND TenantID=@Tenant AND Deleted=0"+owner,args);
        if(count!=1) throw new AtendimentoException("Padrões são preservados. Salve uma cópia para personalizar.",403);
        return modelo;
    }
}
