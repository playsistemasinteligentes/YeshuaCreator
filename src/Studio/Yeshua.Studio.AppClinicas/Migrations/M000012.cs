using Dominio;
using Dominio.Migration;
using Migration.Dominio.Schemas.CQRS;

namespace AppClinicas;

[Migration(000012)]
public sealed partial class M000012 : MigrationBase
{
    public override void Up()
    {
        AddEntity("TemplateResumo", "Template de resumo").Documentacao(DocumentarEntidadeTemplateResumo).SharedConfiguration()
            .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeTemplateResumo).Int().Incremento().Key()
            .AddColumn("Nome", "Nome").Campo("Nome").Documentacao(DocumentarCampoNomeDaEntidadeTemplateResumo).Varchar(150, false).NotNull()
            .AddColumn("ConfiguracaoJson", "Instruções por campo").Campo("ConfiguracaoJson").Documentacao(DocumentarCampoConfiguracaoJsonDaEntidadeTemplateResumo).VarcharMax().NotNull()
                .ClassifyOperationalData(OperationalDataClassification.NeverCapture)
            .AddColumn("Ativo", "Ativo").Campo("Ativo").Documentacao(DocumentarCampoAtivoDaEntidadeTemplateResumo).Boolean().NotNull()
            .AddColumn("LegacyId", "Referência anterior").Campo("LegacyId").Documentacao(DocumentarCampoLegacyIdDaEntidadeTemplateResumo).Varchar(32, false).DefaultValue("#null").Immutable().EditFront(false).VisivelFront(false);
        Entitys.Last().AddColumns.Last().IsBackEndField = true;
        AlterEntity("Servico").AddColumn("TemplateResumoId", "Template padrão do resumo").Campo("TemplateResumoId").Documentacao(DocumentarCampoTemplateResumoIdDaEntidadeServico).Int().FK("TemplateResumo", "Id");
        var legacyServico = AlterEntity("Servico").AlterColumn("ModeloResumoId", "Referência anterior")
            .Campo("ModeloResumoId").Documentacao(DocumentarCampoModeloResumoIdDaEntidadeServico)
            .Varchar(32, false).DefaultValue("#null").Immutable().EditFront(false).VisivelFront(false);
        legacyServico.AlterColumns.Last().IsBackEndField = true;
        var legacySesoes = AlterEntity("Sesoes").AlterColumn("ModeloResumoId", "Referência anterior")
            .Campo("ModeloResumoId").Documentacao(DocumentarCampoModeloResumoIdDaEntidadeSesoes)
            .Varchar(32, false).DefaultValue("#null").Immutable().EditFront(false).VisivelFront(false);
        legacySesoes.AlterColumns.Last().IsBackEndField = true;
        StandardRecord("TemplateResumo", "essencial", new { Nome = "Essencial", ConfiguracaoJson = "{\"orientacaoGeral\":\"Produza um resumo claro, objetivo e fiel à transcrição, sem acrescentar fatos.\",\"campos\":[{\"chave\":\"Prontuario\",\"instrucao\":\"Organize o relato, o que foi trabalhado e a evolução explicitamente observada.\"},{\"chave\":\"QueixaPrincipal\",\"instrucao\":\"Resuma em uma frase a queixa explicitamente relatada; deixe vazio se ausente.\"},{\"chave\":\"RegistroDocumental\",\"instrucao\":\"Registre de modo descritivo os fatos e intervenções explicitamente relatados.\"}]}", Ativo = true });
        StandardRecord("TemplateResumo", "objetivo", new { Nome = "Objetivo e próximos passos", ConfiguracaoJson = "{\"orientacaoGeral\":\"Seja breve. Prefira tópicos curtos e separe fatos de ações combinadas.\",\"campos\":[{\"chave\":\"Prontuario\",\"instrucao\":\"Faça uma síntese breve em tópicos, apenas com os fatos da transcrição.\"},{\"chave\":\"QueixaPrincipal\",\"instrucao\":\"Identifique a queixa principal relatada, sem inferir diagnóstico.\"},{\"chave\":\"RegistroDocumental\",\"instrucao\":\"Resuma as intervenções e o que foi explicitamente combinado.\"},{\"chave\":\"ObjetivosCurtoPrazo\",\"instrucao\":\"Liste somente objetivos de curto prazo explicitamente combinados.\"},{\"chave\":\"ExerciciosTarefasSugeridas\",\"instrucao\":\"Liste apenas tarefas e exercícios combinados, sem sugerir novos.\"},{\"chave\":\"InformacoesRelevantesFuturasConsultas\",\"instrucao\":\"Destaque os assuntos e combinações a retomar.\"}]}", Ativo = true });
        StandardRecord("TemplateResumo", "detalhado", new { Nome = "Detalhado por campos", ConfiguracaoJson = "{\"orientacaoGeral\":\"Organize o relato por campo, com linguagem descritiva e sem repetir o mesmo conteúdo entre campos.\",\"campos\":[{\"chave\":\"Prontuario\",\"instrucao\":\"Descreva o relato e a evolução com o contexto presente na transcrição.\"},{\"chave\":\"QueixaPrincipal\",\"instrucao\":\"Registre a queixa expressamente relatada.\"},{\"chave\":\"RegistroDocumental\",\"instrucao\":\"Organize os fatos, as intervenções e os acordos relatados.\"},{\"chave\":\"ObjetivosCurtoPrazo\",\"instrucao\":\"Registre objetivos de curto prazo explicitamente mencionados.\"},{\"chave\":\"ObjetivosLongoPrazo\",\"instrucao\":\"Registre objetivos de longo prazo explicitamente mencionados.\"},{\"chave\":\"ExerciciosTarefasSugeridas\",\"instrucao\":\"Registre tarefas ou exercícios explicitamente combinados.\"},{\"chave\":\"EncaminhamentoOutrosProfissionais\",\"instrucao\":\"Registre somente encaminhamentos explicitamente relatados.\"},{\"chave\":\"FrequenciaSugeridaSessooes\",\"instrucao\":\"Registre a frequência apenas quando explicitamente mencionada.\"},{\"chave\":\"InformacoesRelevantesFuturasConsultas\",\"instrucao\":\"Organize os pontos explicitamente indicados para retomada.\"}]}", Ativo = true });
        DataMigration("""
            INSERT TemplateResumo(Nome,ConfiguracaoJson,Ativo,LegacyId,TenantID,UserId,Deleted,Changed,OperationalEntityId)
            SELECT m.Nome,m.ConfiguracaoJson,m.Ativo,m.Id,m.TenantID,m.UserId,m.Deleted,m.Changed,m.OperationalEntityId
            FROM ModeloResumo m WHERE NOT EXISTS(SELECT 1 FROM TemplateResumo n WHERE n.TenantID=m.TenantID AND n.LegacyId=m.Id);
            UPDATE s SET TemplateResumoId=t.Id
            FROM Servico s JOIN TemplateResumo t ON
                (t.LegacyId=s.ModeloResumoId AND t.TenantID=s.TenantID)
                OR (t.StandardKey=s.ModeloResumoId AND t.TenantID=(SELECT Id FROM yTenant WHERE SystemRole='configuration.standard'))
            WHERE s.TemplateResumoId IS NULL;
            """);
    }
}
