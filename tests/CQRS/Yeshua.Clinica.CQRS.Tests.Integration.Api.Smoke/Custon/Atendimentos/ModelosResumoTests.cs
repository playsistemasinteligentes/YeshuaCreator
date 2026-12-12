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
    [Fact] public void Three_examples_cover_distinct_destinations_and_simple_consultations_only_receive_their_fields()
    {
        Assert.Equal(3, ModelosResumo.Exemplos.Count);
        Assert.Equal(new[] {3,6,9}, ModelosResumo.Exemplos.Select(m=>ModelosResumo.Preparar(m,1).Fields.Count));
        foreach(var model in ModelosResumo.Exemplos) {
            var config=ModelosResumo.Preparar(model,2);
            Assert.All(config.Fields,f=>Assert.Contains(f.Key,new[]{"Prontuario","InformacoesRelevantesFuturasConsultas"}));
            ModelosResumo.ValidarConfiguracao(config);
        }
    }
    [Fact] public void Frozen_configuration_does_not_change_when_the_template_is_edited()
    {
        var fields=new[]{new CampoResumo("Prontuario","Instrução original")};
        var model=new Modelo(Guid.NewGuid().ToString("N"),"Minha versão","Orientação",fields);
        var snapshot=ModelosResumo.Preparar(model,1);
        fields[0]=new("Prontuario","Nova instrução");
        var payload=JsonSerializer.Serialize(new{summaryConfiguration=JsonSerializer.SerializeToElement(snapshot,ModelosResumoJson.Default.ConfiguracaoResumo)});
        Assert.Equal("Instrução original",ModelosResumo.LerConfiguracao(payload)!.Fields.Single().Instruction);
        Assert.Null(ModelosResumo.LerConfiguracao("{\"text\":\"legado\"}"));
    }
    [Fact] public void Unknown_duplicate_inactive_or_incompatible_fields_are_rejected()
    {
        var model=ModelosResumo.Exemplos[0];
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
        var config=ModelosResumo.Preparar(ModelosResumo.Exemplos[2],1);
        string Response(IEnumerable<object> fields)=>JsonSerializer.Serialize(new{status="text.summarize.completed",result=new{fields}});
        var fields=config.Fields.Select(f=>new{key=f.Key,value=f.Key=="Prontuario"?"Fato relatado":""}).ToArray();
        Assert.Equal(9,SessionInsightContract.ReadSummary(Response(fields),config).Count);
        Assert.Throws<SagaStepExecutionException>(()=>SessionInsightContract.ReadSummary(Response(fields.Skip(1)),config));
        Assert.Throws<SagaStepExecutionException>(()=>SessionInsightContract.ReadSummary(Response(fields.Append(fields[0])),config));
        Assert.Throws<SagaStepExecutionException>(()=>SessionInsightContract.ReadSummary(Response(fields.Select(f=>new{f.key,value=f.key=="QueixaPrincipal"?new string('x',1001):f.value})),config));
    }
    [Theory] [InlineData("objetivo")] [InlineData("")]
    public async Task Consultation_chooses_override_or_service_default_without_writing_notes(string selected)
    {
        string? resolved=null;object?[]? written=null;var committed=false;
        var read=Fake<ISesoesReadRepository>((m,a)=>m.Name switch {
            "ExigirAtendimento"=>new global::Clinica.Atendimentos.RegistroAtendimentoInfo(Id:9,Versao:4,ModeloConsulta:1,ModeloResumoPadraoId:"detalhado"),
            "ExigirModeloResumo"=>ModelosResumo.Exemplos.Single(x=>x.Id==(resolved=(string)a![0]!)),_=>null});
        var write=Fake<ISesoesWriteRepository>((m,a)=>{Assert.Equal("SelecionarModeloResumoConsulta",m.Name);written=a;return 5;});
        var work=Fake<IUnitOfWork>((m,_)=>{if(m.Name=="Commit")committed=true;return null;});
        var handler=new SelecionarModeloResumoConsultaHandler(new Shered.Logger.Logger(),Context(),read,write,work);
        var result=await handler.ExecuteAsync(new SelecionarModeloResumoConsultaInputCommand{SessaoId=9,Versao=4,ModeloResumoId=selected});
        Assert.Equal(200,result.StatusCode);Assert.True(committed);Assert.Equal(selected,written![2]);
        Assert.Equal(selected.Length==0?"detalhado":"objetivo",resolved);Assert.Equal(5,result.Data.Versao);
    }
    [Fact] public async Task Stale_selection_is_rejected_without_writing()
    {
        var read=Fake<ISesoesReadRepository>((_,_)=>new global::Clinica.Atendimentos.RegistroAtendimentoInfo(Id:9,Versao:5));
        var handler=new SelecionarModeloResumoConsultaHandler(new Shered.Logger.Logger(),Context(),read,
            Fake<ISesoesWriteRepository>((_,_)=>throw new Exception("No write expected")),Fake<IUnitOfWork>((_,_)=>null));
        Assert.Equal(409,(await handler.ExecuteAsync(new SelecionarModeloResumoConsultaInputCommand{SessaoId=9,Versao=4})).StatusCode);
    }
    [Fact] public void Custom_template_write_binds_tenant_and_actor_and_preserves_system_examples()
    {
        object? args=null;
        var work=Fake<IUnitOfWork>((m,a)=>{if(m.Name=="Execute"){args=a![1];return 1;}return null;});
        var repository=new Input.Repository.Sesoes.SesoesWriteRepository(work,Fake<ISesoesQueryWrite>((_,_)=>null),Context());
        var result=repository.SalvarModeloResumo(ModelosResumo.Exemplos[0] with{Id="",Sistema=false});
        Assert.True(Guid.TryParseExact(result.Id,"N",out _));Assert.False(result.Sistema);
        Assert.Equal(7,Property(args!,"Tenant"));Assert.Equal(13,Property(args!,"Actor"));
        Assert.Throws<AtendimentoException>(()=>repository.SalvarModeloResumo(ModelosResumo.Exemplos[0]));
        var denied=new Input.Repository.Sesoes.SesoesWriteRepository(Fake<IUnitOfWork>((m,_)=>m.Name=="Execute"?0:null),Fake<ISesoesQueryWrite>((_,_)=>null),Context());
        Assert.Equal(403,Assert.Throws<AtendimentoException>(()=>denied.SalvarModeloResumo(result)).Status);
    }
    private static object Property(object value,string key)=>value.GetType().GetProperty(key)!.GetValue(value)!;
    private static IExecutionContext Context(){var context=new global::Yeshua.Clinica.CQRS.Tests.Integration.Api.Smoke.Custon.Saga.SessionInsightFlowTests.Context();context.SetTenantId(7);context.SetUserId(13);return context;}
    private static T Fake<T>(Func<MethodInfo,object?[]?,object?> call) where T:class
    {var proxy=DispatchProxy.Create<T,Proxy>();((Proxy)(object)proxy).Call=call;return proxy;}
    public class Proxy:DispatchProxy
    {public Func<MethodInfo,object?[]?,object?> Call=null!;protected override object? Invoke(MethodInfo? method,object?[]? args)=>Call(method!,args);}
}
