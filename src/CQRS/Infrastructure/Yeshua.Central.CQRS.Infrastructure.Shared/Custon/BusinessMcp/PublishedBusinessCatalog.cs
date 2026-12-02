using System.Text.Json;

namespace Central.BusinessMcp;

// Both hosts consume the same reviewed OpenAPI projection, bundled with their
// binary. This is startup metadata: no Swagger fetch, Git or SQL per operation.
public static class PublishedBusinessCatalog
{
    public static TrustedBusinessCatalog Load()
    {
        const string prefix = "Yeshua.Central.CQRS.Infrastructure.Shared.Custon.BusinessMcp.Catalog.";
        var assembly = typeof(PublishedBusinessCatalog).Assembly;
        Stream Open(string name) => assembly.GetManifestResourceStream(prefix + name)
            ?? throw new InvalidOperationException("Missing published business contract: " + name);
        return Load(Open);
    }

    // Offline build validation uses the SAME adapter before embedding the files.
    // Runtime still loads embedded resources once; no external catalog at runtime.
    public static TrustedBusinessCatalog Load(string directory) =>
        Load(name => File.OpenRead(Path.Combine(directory, name)));

    private static TrustedBusinessCatalog Load(Func<string, Stream> Open)
    {
        using var manifestStream = Open("manifest.json");
        using var manifest = JsonDocument.Parse(manifestStream);
        var sources = new List<TrustedBusinessCatalog.Source>();
        foreach (var source in manifest.RootElement.GetProperty("sources").EnumerateArray())
        {
            var name = source.GetProperty("openApi").GetString()!;
            if (Path.GetFileName(name) != name || !name.EndsWith(".json", StringComparison.Ordinal))
                throw new InvalidOperationException("Invalid published business contract name.");
            using var stream = Open(name);
            using var document = JsonDocument.Parse(stream);
            var exposures = source.GetProperty("exposures").Deserialize<BusinessExposure[]>(
                new JsonSerializerOptions(JsonSerializerDefaults.Web))
                ?? throw new InvalidOperationException("Missing business exposure mapping.");
            sources.Add(new(source.GetProperty("application").GetString()!,
                new Uri(source.GetProperty("baseAddress").GetString()!), document.RootElement.Clone(), exposures));
        }
        return new TrustedBusinessCatalog(sources);
    }
}
