using System.Reflection;
using System.Text.Json;
using Aplication.Interfaces.Services;
using Clinica.Atendimentos;
using Clinica.Modelos;
using Command.Receivers;
using Command.Receivers.UseCase;
using Command.UseCase;
using Dominio.Patterns.Saga;
using IRepository.Read;
using IRepository.Write;
using IQuery.Write;
using RepositoryInterfaces.Patterns.UnitOfWork;
using Modelo = Clinica.Modelos.ModeloResumo;

namespace Yeshua.Clinica.CQRS.Tests.Integration.Api.Smoke.Custon.Atendimentos;

public class ModelosResumoTests
{
    [Fact] public void New_templates_are_active_by_default_but_explicit_deactivation_is_preserved()
    {
        Assert.True(JsonSerializer.Deserialize<SalvarModeloResumoInputCommand>("{}")!.Ativo);
        Assert.False(JsonSerializer.Deserialize<SalvarModeloResumoInputCommand>("{\"Ativo\":false}")!.Ativo);
    }
    [Fact] public void Frozen_configuration_does_not_change_when_the_template_is_edited()
    {
        var fields=new[]{new CampoResumo("Prontuario","Instrução original")};
        var model=new Modelo(42,"Minha versão","Orientação",fields);
        var snapshot=ModelosResumo.Preparar(model,1);
        fields[0]=new("Prontuario","Nova instrução");
        var payload=JsonSerializer.Serialize(new{summaryConfiguration=JsonSerializer.SerializeToElement(snapshot,ModelosResumoJson.Default.ConfiguracaoResumo)});
        Assert.Equal("Instrução original",ModelosResumo.LerConfiguracao(payload)!.Fields.Single().Instruction);
        Assert.Null(ModelosResumo.LerConfiguracao("{\"text\":\"legado\"}"));
    }
    [Fact] public void Unknown_duplicate_inactive_or_incompatible_fields_are_rejected()
    {
        var model=Example();
        Assert.Throws<ArgumentException>(()=>ModelosResumo.Validar(model with{Campos=[new("Outro","Teste")]}));
        Assert.Throws<ArgumentException>(()=>ModelosResumo.Validar(model with{Campos=[model.Campos[0],model.Campos[0]]}));
        Assert.Throws<ArgumentException>(()=>ModelosResumo.Preparar(model with{Ativo=false},1));
        Assert.Throws<ArgumentException>(()=>ModelosResumo.Preparar(model with{Campos=[new("QueixaPrincipal","Teste")]},2));
        Assert.Throws<ArgumentException>(()=>ModelosResumo.Validar(model with{Campos=[new("Prontuario",new string('x',2001))]}));
        var config=ModelosResumo.Preparar(model,1);
        Assert.Throws<ArgumentException>(()=>ModelosResumo.ValidarConfiguracao(config with{Fields=[null!]}));
        Assert.Throws<ArgumentException>(()=>ModelosResumo.ValidarConfiguracao(config with{Fields=[config.Fields[0] with{MaxLength=10000}]}));
    }
    [Fact] public void Summary_requires_exact_requested_keys_and_limits_but_does_not_invent_missing_plan_items()
    {
        var config=ModelosResumo.Preparar(Example(true),1);
        string Response(IEnumerable<object> fields)=>JsonSerializer.Serialize(new{status="text.summarize.completed",result=new{fields}});
        var fields=config.Fields.Select(f=>new{key=f.Key,value=f.Key=="Prontuario"?"Fato relatado":""}).ToArray();
        Assert.Equal(9,SessionInsightContract.ReadSummary(Response(fields),config).Count);
        Assert.Throws<SagaStepExecutionException>(()=>SessionInsightContract.ReadSummary(Response(fields.Skip(1)),config));
        Assert.Throws<SagaStepExecutionException>(()=>SessionInsightContract.ReadSummary(Response(fields.Append(fields[0])),config));
        Assert.Throws<SagaStepExecutionException>(()=>SessionInsightContract.ReadSummary(Response(fields.Select(f=>new{f.key,value=f.key=="QueixaPrincipal"?new string('x',1001):f.value})),config));
    }
    [Fact] public void Custom_template_write_binds_tenant_and_actor_and_copy_gets_a_new_database_identity()
    {
        object? args=null;string? sql=null;
        var work=Fake<IUnitOfWork>((m,a)=>{
            if(m.Name=="ExecuteScalar"){sql=(string)a![0]!;args=a[1];return 77;}
            if(m.Name=="Execute")return 0;
            return null;
        });
        var repository=new Input.Repository.Sesoes.SesoesWriteRepository(work,Fake<ISesoesQueryWrite>((_,_)=>null),Context());
        var result=repository.SalvarModeloResumo(Example() with{Id=0,Sistema=true});
        Assert.Equal(77,result.Id);Assert.False(result.Sistema);Assert.False(result.Padrao);
        Assert.Equal(7,Property(args!,"Tenant"));Assert.Equal(13,Property(args!,"Actor"));
        Assert.Contains("OUTPUT inserted.Id",sql);Assert.Contains("SystemRole='configuration.standard'",sql);
        Assert.Equal(403,Assert.Throws<AtendimentoException>(()=>repository.SalvarModeloResumo(Example())).Status);
    }
    [Fact] public async Task Retired_consultation_selection_never_writes_a_template_override()
    {
        var handler=new SelecionarModeloResumoConsultaHandler(new Shered.Logger.Logger(),Context());
        Assert.Equal(410,(await handler.ExecuteAsync(new SelecionarModeloResumoConsultaInputCommand{SessaoId=9,Versao=4})).StatusCode);
    }
    [Fact] public void Frozen_legacy_snapshot_remains_readable_without_a_code_catalog()
    {
        var config=ModelosResumo.Preparar(Example(),1) with{ModeloId="essencial"};
        var payload=JsonSerializer.Serialize(new{summaryConfiguration=JsonSerializer.SerializeToElement(config,ModelosResumoJson.Default.ConfiguracaoResumo)});
        Assert.Equal("essencial",ModelosResumo.LerConfiguracao(payload)!.ModeloId);
    }
    private static Modelo Example(bool all=false)=>new(42,"Template cadastrado","Somente fatos relatados",
        (all?ModelosResumo.Campos.Keys.ToArray():new[]{"Prontuario","QueixaPrincipal","RegistroDocumental"}).Select(k=>new CampoResumo(k,"Somente fatos relatados")).ToArray());
    private static object Property(object value,string key)=>value.GetType().GetProperty(key)!.GetValue(value)!;
    private static IExecutionContext Context(){var context=new global::Yeshua.Clinica.CQRS.Tests.Integration.Api.Smoke.Custon.Saga.SessionInsightFlowTests.Context();context.SetTenantId(7);context.SetUserId(13);return context;}
    private static T Fake<T>(Func<MethodInfo,object?[]?,object?> call) where T:class
    {var proxy=DispatchProxy.Create<T,Proxy>();((Proxy)(object)proxy).Call=call;return proxy;}
    public class Proxy:DispatchProxy
    {public Func<MethodInfo,object?[]?,object?> Call=null!;protected override object? Invoke(MethodInfo? method,object?[]? args)=>Call(method!,args);}
}
