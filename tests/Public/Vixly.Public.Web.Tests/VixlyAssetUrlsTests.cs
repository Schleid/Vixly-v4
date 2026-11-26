using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Vixly.Shared.Hosting;
using Vixly.Shared.Hosting.Assets;

namespace Vixly.Public.Web.Tests;

// =========================================================
// FILE: VixlyAssetUrlsTests.cs
//
// PURPOSE:
// Proves the fingerprinted stylesheet and script addresses and the release version (owner, 2026-11-07).
//
// RESPONSIBILITIES:
// - A file gets ?v= and 12 hex of its content; the same content, the same address; changed content, a new one
// - An address under a path base is found; a missing file keeps its address
// - The version is 4.0.<package>
//
// IMPORTANT NOTES:
// - Shared by every site; the public site carries its tests because it has the lightest host
// =========================================================
public sealed class VixlyAssetUrlsTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("vixly-assets-").FullName;

    public void Dispose() => Directory.Delete(_root, true);

    [Fact]
    public void AFile_GetsAFingerprintOfItsContent_AndANewOneWhenItChanges()
    {
        string css = Path.Combine(_root, "css", "site.css");
        Directory.CreateDirectory(Path.GetDirectoryName(css)!);
        File.WriteAllText(css, "body { color: red; }");
        using PhysicalFileProvider files = new(_root);
        VixlyAssetUrls urls = new(new Root(files));

        string first = urls.Url("/css/site.css");
        Assert.Matches("^/css/site\\.css\\?v=[0-9a-f]{12}$", first);
        Assert.Equal(first, urls.Url("/css/site.css"));

        File.WriteAllText(css, "body { color: blue; }");
        File.SetLastWriteTimeUtc(css, DateTime.UtcNow.AddMinutes(1));
        string second = urls.Url("/css/site.css");
        Assert.Matches("^/css/site\\.css\\?v=[0-9a-f]{12}$", second);
        Assert.NotEqual(first, second);

        // Relative, and under a path base (the customer portal at /customer).
        Assert.Equal(second.TrimStart('/'), urls.Url("css/site.css"));
        Assert.Matches("^/customer/css/site\\.css\\?v=[0-9a-f]{12}$", urls.Url("/customer/css/site.css"));

        // Not found: as given, never an error.
        Assert.Equal("/css/missing.css", urls.Url("/css/missing.css"));
    }

    [Fact]
    public void TheVersion_IsFourZeroAndThePackage() => Assert.Matches("^4\\.0\\.[0-9]+$", VixlyVersion.Current);

    private sealed class Root(IFileProvider files) : IWebHostEnvironment
    {
        public IFileProvider WebRootFileProvider { get; set; } = files;

        public string WebRootPath { get; set; } = string.Empty;

        public string ApplicationName { get; set; } = "Tests";

        public IFileProvider ContentRootFileProvider { get; set; } = files;

        public string ContentRootPath { get; set; } = string.Empty;

        public string EnvironmentName { get; set; } = "Production";
    }
}
