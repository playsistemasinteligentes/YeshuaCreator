using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Central.BusinessMcp;

namespace Yeshua.Central.BusinessMcp.Tests;

public sealed class BusinessApiCatalogTests
{
    private const string Document = """
    {"openapi":"3.0.1","paths":{
      "/yapi/records/{id}":{"get":{"operationId":"records.get","description":"Read one record.","security":[],
        "parameters":[{"in":"path","name":"id","required":true,"schema":{"type":"integer"}},
          {"in":"query","name":"term","schema":{"$ref":"#/components/schemas/Search"}}],
        "responses":{"200":{"content":{"application/json":{"schema":{"type":"object","required":["ok"],"properties":{"ok":{"type":"boolean"}}}}}}}},
        "delete":{"operationId":"records.delete","parameters":[{"in":"path","name":"id","required":true,"schema":{"type":"integer"}}],"responses":{"204":{"description":"Deleted"}}}},
      "/yapi/records":{"put":{"operationId":"records.update","requestBody":{"required":true,"content":{"application/json":{"schema":{"type":"object","required":["tenantId"],"properties":{"tenantId":{"type":"integer"}}}}}},"responses":{"201":{"description":"Updated"}}}},
      "/yapi/upload":{"post":{"operationId":"records.upload","requestBody":{"required":true,"content":{"multipart/form-data":{"schema":{"type":"object","required":["file"],"properties":{"file":{"type":"string","format":"binary"},"caption":{"type":"string"}}}}}},"responses":{"200":{"description":"Uploaded"}}}},
      "/yapi/hidden":{"get":{"operationId":"records.hidden","x-yeshua-agent-excluded":true,"responses":{"200":{"description":"OK"}}}},
      "/yapi/labeled":{"get":{"operationId":"records.labeled","x-yeshua-internal":true,"x-yeshua-administrative":true,"responses":{"200":{"description":"OK"}}}}
    },"components":{"schemas":{"Search":{"type":"string","maxLength":40}}}}
    """;

    private static TrustedBusinessCatalog Catalog(string? document = null) => new([new("Sample", new Uri("https://sample.test/apps/sample/"), BusinessMcpTests.Json(document ?? Document), [])]);

    [Fact]
    public void AllPublishedApiMethodsAppearWithoutExposureFlagsExceptAnExplicitExclusion()
    {
        var operations = Catalog().PublicOperations();
        Assert.Equal(5, operations.Count); Assert.DoesNotContain(operations, op => op.Id == "records.hidden");
        Assert.Contains(operations, op => op.Id == "records.labeled");
        var read = Assert.Single(operations, op => op.Id == "records.get");
        Assert.Equal("GET", read.Method); Assert.False(read.RequiresAuthentication); Assert.True(read.StructuredParameters);
        Assert.Contains("multipart/form-data", Assert.Single(operations, op => op.Id == "records.upload").RequestContentTypes!);
    }

    [Fact]
    public void PaginationAndExactLookupPreserveTheCompleteInventory()
    {
        var catalog = Catalog(); var ids = new HashSet<string>(); var arguments = BusinessMcpTests.Json("{\"application\":\"Sample\",\"limit\":2}");
        do
        {
            var page = JsonSerializer.SerializeToElement(catalog.OperationsPage(arguments), new JsonSerializerOptions(JsonSerializerDefaults.Web));
            Assert.Equal(5, page.GetProperty("total").GetInt32());
            foreach (var operation in page.GetProperty("operations").EnumerateArray()) Assert.True(ids.Add(operation.GetProperty("id").GetString()!));
            if (page.GetProperty("next").ValueKind == JsonValueKind.Null) break;
            arguments = page.GetProperty("next").GetProperty("arguments").Clone();
        } while (true);
        Assert.Equal(5, ids.Count);
        var exact = JsonSerializer.SerializeToElement(catalog.OperationsPage(BusinessMcpTests.Json("{\"application\":\"Sample\",\"operation\":\"records.upload\"}")), new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal(1, exact.GetProperty("total").GetInt32());
    }

    [Theory]
    [InlineData("records.get", "{\"path\":{\"id\":42},\"query\":{\"term\":\"álbum #1 & fotos\"}}", "GET", "/apps/sample/yapi/records/42", 200)]
    [InlineData("records.delete", "{\"path\":{\"id\":42}}", "DELETE", "/apps/sample/yapi/records/42", 204)]
    [InlineData("records.update", "{\"tenantId\":7}", "PUT", "/apps/sample/yapi/records", 201)]
    public async Task DestinationGetsTheActualVerbPathAndParameters(string id, string input, string method, string path, int status)
    {
        var sender = new Destination(status); var receiver = new BusinessMcpReceiver(Catalog(),
            new DelegatedAccess(new BusinessMcpTests.Store(), TimeProvider.System), sender, new BusinessMcpTests.Audit());
        var result = await receiver.ExecuteAsync(BusinessMcpTests.Principal(), new("Sample", id, BusinessMcpTests.Json(input)), default);
        Assert.Equal("completed", result.Outcome); Assert.Equal(method, sender.Method); Assert.Equal(path, sender.Target!.AbsolutePath);
        if (method == "GET") Assert.Equal("?term=%C3%A1lbum%20%231%20%26%20fotos", sender.Target.Query);
        if (method == "PUT") Assert.Equal(input, sender.Body);
        Assert.Equal(1, sender.Calls);
    }

    [Fact]
    public async Task MissingOrInvalidPathParametersNeverReachTheApi()
    {
        var sender = new Destination(200); var receiver = new BusinessMcpReceiver(Catalog(),
            new DelegatedAccess(new BusinessMcpTests.Store(), TimeProvider.System), sender, new BusinessMcpTests.Audit());
        foreach (var input in new[] { "{}", "{\"path\":{\"id\":\"../admin\"}}", "{\"path\":{\"id\":42},\"query\":{\"term\":17}}" })
            Assert.Equal("invalid_parameters", (await receiver.ExecuteAsync(BusinessMcpTests.Principal(),
                new("Sample", "records.get", BusinessMcpTests.Json(input)), default)).Outcome);
        Assert.Equal(0, sender.Calls);
    }

    [Fact]
    public async Task MultipartUsesExplicitFileBytesAndNotLocalFilePaths()
    {
        var referenced = JsonNode.Parse(Document)!;
        var body = referenced["paths"]!["/yapi/upload"]!["post"]!["requestBody"]!["content"]!["multipart/form-data"]!;
        referenced["components"]!["schemas"]!["Upload"] = body["schema"]!.DeepClone();
        body["schema"] = new JsonObject { ["$ref"] = "#/components/schemas/Upload" };
        foreach (var catalog in new[] { Catalog(), Catalog(referenced.ToJsonString()) })
        {
            var sender = new Destination(200); var receiver = new BusinessMcpReceiver(catalog,
                new DelegatedAccess(new BusinessMcpTests.Store(), TimeProvider.System), sender, new BusinessMcpTests.Audit());
            var input = """{"body":{"caption":"example","file":{"fileName":"sample.txt","contentType":"text/plain","base64":"aGVsbG8="}}}""";
            var result = await receiver.ExecuteAsync(BusinessMcpTests.Principal(), new("Sample", "records.upload", BusinessMcpTests.Json(input)), default);
            Assert.Equal("completed", result.Outcome); Assert.StartsWith("multipart/form-data;", sender.ContentType);
            Assert.Contains("sample.txt", sender.Body); Assert.Contains("hello", sender.Body); Assert.Contains("example", sender.Body);
        }
    }

    [Fact]
    public async Task TextAndBinaryApiResponsesAreReturnedWithoutExecutingLinks()
    {
        foreach (var type in new[] { "application/xml", "application/octet-stream" })
        {
            var sender = new Destination(200) { ContentType = type, Body = "<document>test</document>" };
            var receiver = new BusinessMcpReceiver(Catalog(), new DelegatedAccess(new BusinessMcpTests.Store(), TimeProvider.System), sender, new BusinessMcpTests.Audit());
            var result = await receiver.ExecuteAsync(BusinessMcpTests.Principal(), new("Sample", "records.labeled", BusinessMcpTests.Json("{}")), default);
            Assert.Equal("completed", result.Outcome); Assert.Equal(type, result.Data!.Value.GetProperty("contentType").GetString());
            Assert.True(result.Data.Value.TryGetProperty(type == "application/xml" ? "text" : "base64", out _));
            Assert.Equal(1, sender.Calls);
        }
    }

    private sealed class Destination(int status) : IApplicationDelegationSender
    {
        public int Calls; public string? Method; public Uri? Target; public string? Body; public string? ContentType;
        public async Task<HttpResponseMessage> SendAsync(DelegatedIdentity identity, string app, string grant, HttpRequestMessage request, CancellationToken ct)
        {
            Calls++; Method = request.Method.Method; Target = request.RequestUri;
            var responseType = ContentType ?? "application/json"; var responseBody = Body ?? "{\"ok\":true}";
            Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(ct);
            ContentType = request.Content?.Headers.ContentType?.ToString();
            return new((HttpStatusCode)status) { Content = new StringContent(responseBody, Encoding.UTF8, responseType) };
        }
    }
}
