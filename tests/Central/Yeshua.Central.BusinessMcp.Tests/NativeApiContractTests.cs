using System.Text.Json;
using Central.BusinessMcp;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using RepositoryInterfaces.Patterns.Command;

namespace Yeshua.Central.BusinessMcp.Tests;

public sealed class NativeApiContractTests
{
    [Fact]
    public async Task NativeDeleteContractAndMcpAcceptTheExistingEnvelopeWithNullData()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer(); builder.Services.AddEndpointsApiExplorer();
        await using var app = builder.Build();
        var deletes = 0;
        app.MapDelete("/yapi/yTenant/DeleteyTenant", ([FromBody] DeleteRequest input) =>
        {
            Assert.Equal(42, input.Id); deletes++;
            return Results.Json(new State<Dominio.Entitys.yTenantEntity>(200, "OK", null!));
        }).Produces<State<Dominio.Entitys.yTenantEntity>>();
        app.UseRouting(); app.UseEndpoints(_ => { });
        var path = Path.Combine(Path.GetTempPath(), "native-delete-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            global::API.Migrations.BusinessApiContract.Export(app, path);
            using var document = JsonDocument.Parse(await File.ReadAllTextAsync(path));
            var catalog = new TrustedBusinessCatalog([new("Central", new Uri("https://native.test/"), document.RootElement.Clone(), [])]);
            var operation = Assert.Single(catalog.PublicOperations());
            Assert.Equal("DELETE", operation.Method);
            await app.StartAsync();
            var receiver = new BusinessMcpReceiver(catalog,
                new DelegatedAccess(new BusinessMcpTests.Store(), TimeProvider.System),
                new Destination(app.GetTestClient()), new BusinessMcpTests.Audit());
            var result = await receiver.ExecuteAsync(BusinessMcpTests.Principal(),
                new("Central", operation.Id, BusinessMcpTests.Json("""{"id":42}""")), default);
            Assert.Equal("completed", result.Outcome); Assert.Equal(200, result.HttpStatus);
            Assert.Equal(JsonValueKind.Null, result.Data!.Value.GetProperty("data").ValueKind);
            Assert.Equal("OK", result.Data.Value.GetProperty("message").GetString());
            Assert.Equal(1, deletes);
        }
        finally { File.Delete(path); }
    }

    public sealed record DeleteRequest(int Id);

    [Fact]
    public async Task EngineContractExportsAndExecutesTheActualReadPageWithoutAnySwaggerServices()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddEndpointsApiExplorer();
        await using var app = builder.Build();
        var broken = false;
        app.MapPost("/yapi/yTenant/ReadyTenant", ([FromBody] ReadRequest input) =>
            broken ? Results.Json(new { statusCode = 200, data = new { id = 1 } })
                : Results.Json(new { statusCode = 200, message = "OK", messageList = Array.Empty<string>(),
                    data = new { items = Array.Empty<object>(), page = input.Paginacao.Page, pageSize = input.Paginacao.PageSize, totalItems = (int?)null, totalPages = (int?)null } }))
            // Simulate a previously generated endpoint: the Engine's common typed contract
            // must override the obsolete single-entity declaration without changing JSON.
            .Produces<State<Dominio.Entitys.yTenantEntity>>();
        app.MapGet("/custom/{id:int}", ([FromRoute] int id, [FromQuery] string? term) => new ManualResult(id, term))
            .WithName("Central.custom.read");
        app.MapPost("/custom/upload", ([FromForm] UploadRequest input) => Results.NoContent())
            .DisableAntiforgery().WithName("Central.custom.upload");
        app.UseRouting(); app.UseEndpoints(_ => { });
        var path = Path.Combine(Path.GetTempPath(), "native-api-contract-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            global::API.Migrations.BusinessApiContract.Export(app, path);
            using var document = JsonDocument.Parse(await File.ReadAllTextAsync(path));
            Assert.Equal("3.1.0", document.RootElement.GetProperty("openapi").GetString());
            var catalog = new TrustedBusinessCatalog([new("Central", new Uri("https://native.test/"), document.RootElement.Clone(), [])]);
            var read = Assert.Single(catalog.PublicOperations(), operation => operation.Path == "/yapi/yTenant/ReadyTenant");
            Assert.Contains("DataPagination", read.OutputSchema.GetRawText());
            var manual = Assert.Single(catalog.PublicOperations(), operation => operation.Id == "Central.custom.read");
            Assert.True(manual.StructuredParameters); Assert.Equal("GET", manual.Method);
            var upload = Assert.Single(catalog.PublicOperations(), operation => operation.Id == "Central.custom.upload");
            Assert.Contains("multipart/form-data", upload.RequestContentTypes!);
            await app.StartAsync();
            var sender = new Destination(app.GetTestClient());
            var receiver = new BusinessMcpReceiver(catalog, new DelegatedAccess(new BusinessMcpTests.Store(), TimeProvider.System), sender, new BusinessMcpTests.Audit());
            var input = BusinessMcpTests.Json("""{"paginacao":{"page":1,"pageSize":5}}""");
            var result = await receiver.ExecuteAsync(BusinessMcpTests.Principal(), new("Central", read.Id, input), default);
            Assert.Equal("completed", result.Outcome); Assert.Equal(200, result.HttpStatus);
            Assert.Equal(0, result.Data!.Value.GetProperty("data").GetProperty("items").GetArrayLength());
            Assert.Equal(5, result.Data.Value.GetProperty("data").GetProperty("pageSize").GetInt32());
            broken = true;
            result = await receiver.ExecuteAsync(BusinessMcpTests.Principal(), new("Central", read.Id, input), default);
            Assert.Equal("invalid_destination_response", result.Outcome);
            result = await receiver.ExecuteAsync(BusinessMcpTests.Principal(), new("Central", manual.Id,
                BusinessMcpTests.Json("""{"path":{"id":7},"query":{"term":"álbum e fotos"}}""")), default);
            Assert.Equal("completed", result.Outcome);
            Assert.Equal(7, result.Data!.Value.GetProperty("id").GetInt32());
            Assert.Equal("álbum e fotos", result.Data.Value.GetProperty("term").GetString());
        }
        finally { File.Delete(path); }
    }

    public sealed class ReadRequest
    {
        public PageRequest Paginacao { get; set; } = new();
    }
    public sealed class PageRequest { public int Page { get; set; } public int PageSize { get; set; } }
    public sealed class UploadRequest { public IFormFile? File { get; set; } public string? Caption { get; set; } }
    public sealed record ManualResult(int Id, string? Term);
    private sealed class Destination(HttpClient client) : IApplicationDelegationSender
    {
        public Task<HttpResponseMessage> SendAsync(DelegatedIdentity identity, string application, string grant, HttpRequestMessage request, CancellationToken ct)
            => client.SendAsync(request, ct);
    }
}
