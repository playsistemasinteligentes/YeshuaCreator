using Dominio;
using Dominio.Migration;
using Migration.Dominio.Schemas.CQRS;

namespace Yeshua.Studio.Central.Migrations;

[Migration(000002)]
public sealed class M000002 : MigrationBase
{
    public override void Up()
    {
        ConfigureSagaWorkers(1000, generateQueueWorkers: true);
        AddEntity("ChamadoSuporte", "Chamado de suporte")
            .InternalToUseCase("Central", "Suporte", "ExecutarChamadoSuporte")
            .AddColumn("Id", "Chamado").Varchar(32).Key()
            .AddColumn("Aplicativo", "Aplicativo").Varchar(100).NotNull()
            .AddColumn("Modulo", "Modulo").Varchar(100)
            .AddColumn("Tela", "Tela").Varchar(100)
            .AddColumn("TituloTela", "Nome da tela").Varchar(160)
            .AddColumn("Rota", "Rota").Varchar(150)
            .AddColumn("Caminho", "Caminho").Varchar(300)
            .AddColumn("Versao", "Versao instalada").Varchar(32).NotNull()
            .AddColumn("FusoHorario", "Fuso horario").Varchar(100)
            .AddColumn("MomentoClienteUtc", "Momento informado").Varchar(40)
            .AddColumn("Assunto", "Assunto").Varchar(200)
            .AddColumn("Descricao", "Descricao").VarcharMax().ClassifyOperationalData(OperationalDataClassification.NeverCapture)
            .AddColumn("Status", "Status").Int().NotNull()
            .AddColumn("CriadoEmUtc", "Criado em UTC").DateTime().NotNull()
            .AddColumn("AbertoEmUtc", "Aberto em UTC").DateTime();

        var commands = AddUsecaseGroup("Central").AddUseCaseSubGrup("Suporte");
        commands.AddCommand("PrepararChamadoSuporte", new ChamadoSuporteInput(), new ChamadoSuporteOutput())
            .Authorization(Authorization.User).Documentacao(DocumentarMetodoPrepararChamadoSuporte);
        commands.ParametroEntrada("ChamadoId").Documentacao(DocumentarParametroChamadoIdNaPreparacao);
        commands.ParametroEntrada("Aplicativo").Documentacao(DocumentarParametroAplicativo);
        commands.ParametroEntrada("Modulo").Documentacao(DocumentarParametroModulo);
        commands.ParametroEntrada("Tela").Documentacao(DocumentarParametroTela);
        commands.ParametroEntrada("TituloTela").Documentacao(DocumentarParametroTituloTela);
        commands.ParametroEntrada("Rota").Documentacao(DocumentarParametroRota);
        commands.ParametroEntrada("Caminho").Documentacao(DocumentarParametroCaminho);
        commands.ParametroEntrada("FusoHorario").Documentacao(DocumentarParametroFusoHorario);
        commands.ParametroEntrada("MomentoClienteUtc").Documentacao(DocumentarParametroMomentoClienteUtc);
        commands.ParametroSaida("ChamadoId").Documentacao(DocumentarParametroChamadoIdRetornado);
        commands.ParametroSaida("Aberto").Documentacao(DocumentarParametroAberto);

        commands.AddCommand("AbrirChamadoSuporte", new ChamadoSuporteInput(), new ChamadoSuporteOutput())
            .Authorization(Authorization.User).Documentacao(DocumentarMetodoAbrirChamadoSuporte);
        commands.ParametroEntrada("ChamadoId").Documentacao(DocumentarParametroChamadoIdDoRascunho);
        commands.ParametroEntrada("Assunto").Documentacao(DocumentarParametroAssunto);
        commands.ParametroEntrada("Descricao").Documentacao(DocumentarParametroDescricao);
        commands.ParametroSaida("ChamadoId").Documentacao(DocumentarParametroChamadoIdRetornado);
        commands.ParametroSaida("Aberto").Documentacao(DocumentarParametroAberto);

        commands.AddCommand("ConsultarChamadoSuporte", new ChamadoSuporteInput(), new ChamadoSuporteOutput())
            .Authorization(Authorization.User).Documentacao(DocumentarMetodoConsultarChamadoSuporte);
        commands.ParametroEntrada("ChamadoId").Documentacao(DocumentarParametroChamadoIdDoRascunho);
        commands.ParametroSaida("Aberto").Documentacao(DocumentarParametroAberto);
        commands.AddCommand("ExecutarChamadoSuporte", new ExecucaoChamadoSuporteInput(), new ChamadoSuporteOutput()).Internal();

        AddUsecaseGroup("Central").AddUseCaseSubGrup("Suporte")
            .AddSaga("TranscreverAudioSuporte")
            .AddStepGroup("transcricao")
                .AddStepWait("transcreverAudioChamado")
                    .AddOutBoxPollingWorker("ai.tasks", ExchangeType.topic, "audio.transcribe.outbox", "audio.transcribe")
                    .AddInboxListenerWorker("ai.results", ExchangeType.topic, "central.audio.transcribed.inbox", "central.audio.transcribed");
    }

    private static void DocumentarMetodoPrepararChamadoSuporte(Documentacao d) => d
        .Descricao("Prepara o rascunho de um chamado na Central e devolve seu identificador.")
        .FuncionamentoERegras("Informe aplicativo. Em uma conversa sem tela, omita caminho e rota. Ao omitir chamadoId, a Central gera um GUID. Guarde o chamadoId retornado para abrir ou consultar o mesmo rascunho. Use AbrirChamadoSuporte para enviar assunto e descrição. Após timeout na preparação sem ID, não repita automaticamente, pois o rascunho pode já ter sido gravado.")
        .DerivacaoDeTermos("preparar chamado", "preparar rascunho de chamado", "rascunho de suporte")
        .RelacionarOperacao("Central.Central.Suporte.AbrirChamadoSuporte")
        .RelacionarOperacao("Central.Central.Suporte.ConsultarChamadoSuporte");

    private static void DocumentarMetodoAbrirChamadoSuporte(Documentacao d) => d
        .Descricao("Abre um chamado de suporte a partir de um rascunho existente do usuário.")
        .FuncionamentoERegras("Execute PrepararChamadoSuporte primeiro. Envie chamadoId retornado, assunto e descrição revisada. O contexto de navegação é o do rascunho. Confirme aberto=true e informe chamadoId como protocolo. Em caso de timeout, consulte o mesmo ID. Repetir a abertura do mesmo chamado devolve o registro aberto e preserva o relato já enviado.")
        .DerivacaoDeTermos("abrir chamado", "criar chamado", "enviar chamado de suporte", "abrir chamado de ajuda")
        .RelacionarOperacao("Central.Central.Suporte.PrepararChamadoSuporte")
        .RelacionarOperacao("Central.Central.Suporte.ConsultarChamadoSuporte");

    private static void DocumentarMetodoConsultarChamadoSuporte(Documentacao d) => d
        .Descricao("Consulta o estado de um chamado do próprio usuário e organização pelo seu identificador.")
        .FuncionamentoERegras("Envie o chamadoId retornado pela preparação ou abertura. aberto=true confirma que o chamado já foi enviado.")
        .RelacionarOperacao("Central.Central.Suporte.AbrirChamadoSuporte");

    private static void DocumentarParametroChamadoIdNaPreparacao(Documentacao d) => d
        .Descricao("Opcional. Omita para a Central gerar um GUID. Informe um GUID válido, diferente de zero, somente se já tiver um identificador para reutilizar.");
    private static void DocumentarParametroChamadoIdDoRascunho(Documentacao d) => d
        .Descricao("Obrigatório. Reutilize o chamadoId da resposta de PrepararChamadoSuporte.");
    private static void DocumentarParametroChamadoIdRetornado(Documentacao d) => d
        .Descricao("Identificador do rascunho ou protocolo do chamado aberto, devolvido como 32 dígitos hexadecimais.");
    private static void DocumentarParametroAberto(Documentacao d) => d
        .Descricao("Verdadeiro quando o chamado foi enviado. Falso enquanto o registro estiver como rascunho.");
    private static void DocumentarParametroAplicativo(Documentacao d) => d
        .Descricao("Obrigatório para preparar um novo rascunho. Identificador do aplicativo relacionado ao chamado, com até 100 caracteres.")
        .Exemplo("\"Central\"");
    private static void DocumentarParametroModulo(Documentacao d) => d.Descricao("Módulo relacionado, se conhecido. Até 100 caracteres.");
    private static void DocumentarParametroTela(Documentacao d) => d.Descricao("Identificador da tela, quando houver. Até 100 caracteres.");
    private static void DocumentarParametroTituloTela(Documentacao d) => d.Descricao("Título da tela, quando houver. Até 160 caracteres.");
    private static void DocumentarParametroRota(Documentacao d) => d
        .Descricao("Rota interna opcional, com até 150 caracteres. Aceita o identificador de rota da interface iniciado por #. Remova ? e os parâmetros da URL.");
    private static void DocumentarParametroCaminho(Documentacao d) => d
        .Descricao("Caminho opcional de até 300 caracteres. Quando informado, deve iniciar por / e estar livre de ? e #. Omita em conversas sem tela.")
        .Exemplo("\"/spa/\"");
    private static void DocumentarParametroFusoHorario(Documentacao d) => d
        .Descricao("Fuso horário do contexto, se conhecido. Até 100 caracteres.").Exemplo("\"America/Sao_Paulo\"");
    private static void DocumentarParametroMomentoClienteUtc(Documentacao d) => d
        .Descricao("Momento do relato em UTC, se conhecido. Até 40 caracteres.");
    private static void DocumentarParametroAssunto(Documentacao d) => d
        .Descricao("Obrigatório para abrir o chamado. Resuma o problema em até 200 caracteres.");
    private static void DocumentarParametroDescricao(Documentacao d) => d
        .Descricao("Obrigatória para abrir o chamado. Envie o relato revisado, com passos, comportamento observado e esperado, em até 20000 caracteres.");
}

public class ChamadoSuporteInput
{
    public string ChamadoId { get; set; } = "";
    public string Aplicativo { get; set; } = "";
    public string Modulo { get; set; } = "";
    public string Tela { get; set; } = "";
    public string TituloTela { get; set; } = "";
    public string Rota { get; set; } = "";
    public string Caminho { get; set; } = "";
    public string FusoHorario { get; set; } = "";
    public string MomentoClienteUtc { get; set; } = "";
    public string Assunto { get; set; } = "";
    public string Descricao { get; set; } = "";
}

public sealed class ExecucaoChamadoSuporteInput : ChamadoSuporteInput
{
    public string Operacao { get; set; } = "";
}

public sealed class ChamadoSuporteOutput
{
    public string ChamadoId { get; set; } = "";
    public bool Aberto { get; set; }
    public string Assunto { get; set; } = "";
    public string Descricao { get; set; } = "";
    public string Aplicativo { get; set; } = "";
    public string Modulo { get; set; } = "";
    public string Tela { get; set; } = "";
    public string Versao { get; set; } = "";
    public string TranscricaoStatus { get; set; } = "none";
    public string Transcricao { get; set; } = "";
    public string ErroTranscricao { get; set; } = "";
    public int SagaId { get; set; }
}
