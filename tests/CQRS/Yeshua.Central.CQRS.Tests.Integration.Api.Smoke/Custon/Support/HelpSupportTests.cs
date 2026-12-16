using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using Aplication.Interfaces.Services;
using Command.Patterns.FileUpload;
using Command.Receivers.UseCase;
using Command.UseCase;
using IRepository.Read;
using IRepository.Write;
using RepositoryInterfaces.Patterns.UnitOfWork;

namespace Yeshua.Central.CQRS.Tests.Integration.Api.Smoke.Custon.Support;

public sealed class HelpSupportTests
{
    [Fact]
    public async Task My_ticket_history_is_bounded_and_reports_evidence_without_attachment_payloads()
    {
        var context = new Context();
        var listCalls = 0;
        var read = Fake<IChamadoSuporteReadRepository>((name, args) => {
            if (name == "ContarAbertosDoUsuario") return 23;
            Assert.Equal("ListarAbertosDoUsuario", name);
            Assert.Equal(3, args![0]); Assert.Equal(10, args[1]); listCalls++;
            return new List<SupportTicketSummary> {
                new() { ChamadoId = "one", Assunto = "Pendente", ColetaId = "capture", ColetaEstado = "Consolidating" },
                new() { ChamadoId = "two", Assunto = "Pronto", ColetaId = "ready", ColetaCompletude = "Complete" },
                new() { ChamadoId = "three", Assunto = "Texto" },
                new() { ChamadoId = "four", Assunto = "Falha na consolidação", ColetaId = "failed", ColetaEstado = "Failed" }
            };
        });
        var handler = new ListarMeusChamadosSuporteHandler(new Shered.Logger.Logger(), context, read);
        var result = await handler.ExecuteAsync(new ListarMeusChamadosSuporteInputCommand { Pagina = 8, TamanhoPagina = 10 });
        Assert.Equal(200, result.StatusCode); Assert.Equal(3, result.Data.Pagina);
        Assert.Equal(23, result.Data.Total); Assert.Equal(1, listCalls);
        using var document = JsonDocument.Parse(result.Data.ChamadosJson);
        Assert.Equal("Em preparação", document.RootElement[0].GetProperty("evidenciasStatus").GetString());
        Assert.Equal("Concluídas", document.RootElement[1].GetProperty("evidenciasStatus").GetString());
        Assert.Equal("Sem coleta", document.RootElement[2].GetProperty("evidenciasStatus").GetString());
        Assert.Equal("Não concluídas", document.RootElement[3].GetProperty("evidenciasStatus").GetString());
        Assert.False(document.RootElement[0].TryGetProperty("descricao", out _));
        Assert.False(document.RootElement[0].TryGetProperty("manifestoJson", out _));
    }

    [Theory]
    [InlineData(0, 10, 2, 7)]
    [InlineData(1, 0, 2, 7)]
    [InlineData(1, 51, 2, 7)]
    [InlineData(1, 10, 0, 7)]
    [InlineData(1, 10, 2, 0)]
    public async Task Invalid_history_queries_do_not_access_the_repository(int page, int size, int tenant, int user)
    {
        var context = new Context(); context.SetTenantId(tenant); context.SetUserId(user);
        var read = Fake<IChamadoSuporteReadRepository>((_, _) => throw new InvalidOperationException("Unexpected I/O"));
        var handler = new ListarMeusChamadosSuporteHandler(new Shered.Logger.Logger(), context, read);
        var result = await handler.ExecuteAsync(new ListarMeusChamadosSuporteInputCommand { Pagina = page, TamanhoPagina = size });
        Assert.Equal(400, result.StatusCode);
    }

    [Fact]
    public async Task Preparing_does_not_submit_and_opening_is_idempotent_with_reviewed_text()
    {
        var fixture = new Fixture();
        var first = await fixture.Run("Preparar");
        Assert.Equal(200, first.StatusCode); Assert.False(first.Data.Aberto);
        Assert.Equal(0, fixture.Opened);
        await fixture.Run("Preparar"); Assert.Equal(1, fixture.Inserted);
        var submitted = await fixture.Run("Abrir", "Assunto", "Texto revisado pelo usuario.");
        Assert.True(submitted.Data.Aberto); Assert.Equal(1, fixture.Opened);
        var retried = await fixture.Run("Abrir", "Outra descricao", "Outro texto");
        Assert.Equal(1, fixture.Opened);
        Assert.Equal("Texto revisado pelo usuario.", retried.Data.Descricao);
        Assert.Matches(@"^\d+\.\d+\.\d+$", submitted.Data.Versao);
    }

    [Fact]
    public async Task Public_handlers_prepare_without_an_id_or_screen_and_open_the_returned_draft()
    {
        var f = new Fixture();
        var logger = new Shered.Logger.Logger();
        var prepare = new PrepararChamadoSuporteHandler(logger, f.Context, f.Handler);
        var open = new AbrirChamadoSuporteHandler(logger, f.Context, f.Handler);

        var prepared = await prepare.ExecuteAsync(new PrepararChamadoSuporteInputCommand { Aplicativo = "Central" });
        Assert.Equal(200, prepared.StatusCode);
        Assert.False(prepared.Data.Aberto);
        Assert.True(Guid.TryParseExact(prepared.Data.ChamadoId, "N", out var id));
        Assert.NotEqual(Guid.Empty, id);
        Assert.Equal(prepared.Data.ChamadoId, f.Ticket!.Id);
        Assert.Empty(f.Ticket.Caminho);
        Assert.Equal(0, f.Opened);

        var opened = await open.ExecuteAsync(new AbrirChamadoSuporteInputCommand {
            ChamadoId = prepared.Data.ChamadoId, Assunto = "Suporte via MCP", Descricao = "Relato revisado.",
        });
        Assert.Equal(200, opened.StatusCode);
        Assert.True(opened.Data.Aberto);
        Assert.Equal(prepared.Data.ChamadoId, opened.Data.ChamadoId);
        Assert.Equal(1, f.Inserted);
        Assert.Equal(1, f.Opened);
    }

    [Theory]
    [InlineData(9, 7)]
    [InlineData(2, 8)]
    public async Task Another_tenant_or_user_cannot_read_submit_or_record_for_the_draft(int tenant, int user)
    {
        var f = new Fixture(); await f.Run("Preparar");
        f.Context.SetTenantId(tenant); f.Context.SetUserId(user);
        foreach (var operation in new[] { "Consultar", "AutorizarGravacao", "Abrir" })
        {
            var result = await f.Run(operation, "Assunto", "Texto");
            Assert.Equal(400, result.StatusCode);
        }
        Assert.Equal(0, f.Opened);
    }

    [Fact]
    public async Task Transcription_is_returned_for_review_without_opening_or_replacing_the_ticket()
    {
        var f = new Fixture(); await f.Run("Preparar");
        f.Ticket!.UploadId = 1; f.Ticket.UploadStatus = 1; f.Ticket.SagaId = 71;
        f.Ticket.StepStatus = 5; f.Ticket.TranscriptPayload = "{\"text\":\"Relato transcrito.\"}";
        var result = await f.Run("Consultar");
        Assert.Equal("completed", result.Data.TranscricaoStatus);
        Assert.Equal("Relato transcrito.", result.Data.Transcricao);
        Assert.False(result.Data.Aberto); Assert.Empty(result.Data.Descricao); Assert.Equal(0, f.Opened);
        f.Ticket.StepStatus = 6;
        Assert.Equal("failed", (await f.Run("Consultar")).Data.TranscricaoStatus);
    }

    [Theory]
    [InlineData("Central", "/spa?token=private", "", "caminho")]
    [InlineData("Central", "/spa#secret", "", "caminho")]
    [InlineData("Central", "spa", "", "caminho")]
    [InlineData("Central", "/spa/", "#dashboard?token=private", "rota")]
    [InlineData("", "", "", "aplicativo")]
    public async Task Preparing_reports_the_field_and_does_not_store_invalid_metadata(
        string application, string path, string route, string field)
    {
        var f = new Fixture();
        var prepare = new PrepararChamadoSuporteHandler(new Shered.Logger.Logger(), f.Context, f.Handler);
        var invalid = await prepare.ExecuteAsync(new PrepararChamadoSuporteInputCommand {
            Aplicativo = application, Caminho = path, Rota = route,
        });
        Assert.Equal(400, invalid.StatusCode);
        Assert.Contains(field, invalid.Message);
        Assert.DoesNotContain("private", invalid.Message);
        Assert.Equal(0, f.Inserted);
    }

    [Fact]
    public async Task Opening_requires_the_returned_id_subject_and_description()
    {
        var f = new Fixture();
        var open = new AbrirChamadoSuporteHandler(new Shered.Logger.Logger(), f.Context, f.Handler);
        var missingId = await open.ExecuteAsync(new AbrirChamadoSuporteInputCommand { Assunto = "Assunto", Descricao = "Relato" });
        Assert.Equal(400, missingId.StatusCode);
        Assert.Contains("chamadoId", missingId.Message);

        await f.Run("Preparar");
        var missingSubject = await f.Run("Abrir", " ", "Relato");
        Assert.Equal(400, missingSubject.StatusCode);
        Assert.Contains("assunto", missingSubject.Message);
        var missingDescription = await f.Run("Abrir", "Assunto", " ");
        Assert.Equal(400, missingDescription.StatusCode);
        Assert.Contains("descricao", missingDescription.Message);
        Assert.Equal(0, f.Opened);
    }

    [Fact]
    public void Upload_tokens_are_actor_bound_and_separate_from_clinical_tokens()
    {
        var central = new UploadTokenHelper(new string('c', 64));
        var clinic = new UploadTokenHelper(new string('k', 64));
        var token = central.Generate(1, 7, 2);
        Assert.Equal((1, 7, 2), central.ValidateAndExtract(token));
        Assert.ThrowsAny<Exception>(() => clinic.ValidateAndExtract(token));
        Assert.NotEqual(AudioChunkStorage.AudioKey(2, 1), AudioChunkStorage.AudioKey(2, 1, "central"));
        Assert.ThrowsAny<Exception>(() => AudioChunkStorage.AudioKey(2, 1, "../escape"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Shared_http_transcriber_accepts_Central_contract_and_isolates_its_audio(bool groq)
    {
        var storage = Fake<Command.Interfaces.Patterns.FileStore.IFileStorage>((name, _) => name switch {
            "ExistsAsync" => Task.FromResult(true),
            "OpenRead" => new MemoryStream("RIFF0000WAVEfixture"u8.ToArray()), _ => null });
        using var client = new HttpClient(new MockHttp());
        var options = new global::Central.Infrastructure.OutboxDelivery.CentralTranscriptionOptions {
            ApiKey="fixture", Groq=new() { ApiKey="fixture" } };
        Command.Patterns.OutBox.IOutboxDeliveryStrategy strategy = groq
            ? new global::Central.Infrastructure.OutboxDelivery.GroqTranscriptionDeliveryStrategy(client,storage,options)
            : new global::Central.Infrastructure.OutboxDelivery.OpenAITranscriptionDeliveryStrategy(client,storage,options);
        var message = new Command.Patterns.Queue.QueueMessage("audio.transcribe",
            JsonSerializer.Serialize(new { StorageKey=AudioChunkStorage.AudioKey(2,1,"central"),uploadId=1 })) {
            MenssageId="support-request",CorrelationId="support-step" };
        var request = new Command.Patterns.OutBox.OutboxDeliveryRequest(message,"{}",2,2,"central.audio.transcribed");
        var result = await strategy.DeliverAsync(request,CancellationToken.None);
        Assert.Equal("Relato de suporte.",result!.result.GetProperty("text").GetString());
        Assert.Equal("support-request",result.requestId);
        await Assert.ThrowsAsync<Command.Patterns.OutBox.OutboxDeliveryException>(() =>
            strategy.DeliverAsync(request with { ResultContract="audio.transcribed" },CancellationToken.None));
    }
    private sealed class MockHttp : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK) {
                Content=new StringContent("{\"text\":\"Relato de suporte.\"}") });
    }

    private sealed class Fixture
    {
        public readonly string Id = Guid.NewGuid().ToString("N");
        public readonly Context Context = new();
        public readonly ExecutarChamadoSuporteHandler Handler;
        public SupportTicketData? Ticket;
        public int Inserted, Opened;
        public Fixture()
        {
            var read = Fake<IChamadoSuporteReadRepository>((_, args) =>
                Context.TenantID == 2 && Context.UserId == 7 && (string)args![0]! == Ticket?.Id ? Ticket : null);
            var write = Fake<IChamadoSuporteWriteRepository>((name, args) => {
                if (name == "InserirRascunho") { Ticket = (SupportTicketData)args![0]!; Inserted++; }
                if (name == "Abrir") { Opened++; return true; }
                return null;
            });
            Handler = new(new Shered.Logger.Logger(), Context, Fake<IUnitOfWork>((_, _) => null), read, write);
        }
        public Task<RepositoryInterfaces.Patterns.Command.State<ExecutarChamadoSuporteOutputCommand>> Run(string operation, string subject="", string text="")
            => Handler.ExecuteAsync(new ExecutarChamadoSuporteInputCommand {
                ChamadoId=Id, Operacao=operation, Aplicativo="Memorias", Modulo="Albuns", Tela="memorias-estudio",
                Caminho="/spa/", Rota="#dashboard", Assunto=subject, Descricao=text });
    }
    private sealed class Context : IExecutionContext
    {
        public int UserId { get; private set; } = 7;
        public int TenantID { get; private set; } = 2;
        public string TraceId => "help-test";
        public string ProcessingScope => "help-test";
        public ExecutionOrigin Origem => (ExecutionOrigin)0;
        public IEnumerable<Claim> Claims => [];
        public void SetTenantId(int id) => TenantID=id;
        public void SetUserId(int id) => UserId=id;
        public void SetTraceId(string id) { }
        public void SetOrigem(ExecutionOrigin origin) { }
    }
    public class Stub<T> : DispatchProxy
    {
        public Func<string, object?[]?, object?> Call = default!;
        protected override object? Invoke(MethodInfo? method, object?[]? args) => Call(method!.Name,args);
    }
    private static T Fake<T>(Func<string,object?[]?,object?> call) where T:class
    {
        var proxy=DispatchProxy.Create<T,Stub<T>>(); ((Stub<T>)(object)proxy).Call=call; return proxy;
    }
}
