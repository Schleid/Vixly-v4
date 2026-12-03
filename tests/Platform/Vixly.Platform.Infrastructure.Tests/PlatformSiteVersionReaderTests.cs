using Vixly.Platform.Application.Sites;
using Vixly.Platform.Infrastructure.Sites;

namespace Vixly.Platform.Infrastructure.Tests;

// =========================================================
// FILE: PlatformSiteVersionReaderTests.cs
//
// PURPOSE:
// Proves how a site's health answer is read (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - "Healthy 4.0.260" gives the version; "Healthy" alone, none yet; anything else, no answer
// - A site that is stopped, never answers or has a broken address is "no answer" on its own line (owner, 2026-11-08)
//
// IMPORTANT NOTES:
// - The calls themselves are plain HTTP GETs of /health/live
// =========================================================
public sealed class PlatformSiteVersionReaderTests
{
    [Theory]
    [InlineData("Healthy 4.0.260", PlatformSiteVersionState.Known, "4.0.260")]
    [InlineData(" Healthy 4.0.260\n", PlatformSiteVersionState.Known, "4.0.260")]
    [InlineData("Healthy", PlatformSiteVersionState.NoVersion, null)]
    [InlineData("Unhealthy", PlatformSiteVersionState.Unreachable, null)]
    [InlineData("<html>Cloudflare</html>", PlatformSiteVersionState.Unreachable, null)]
    [InlineData(null, PlatformSiteVersionState.Unreachable, null)]
    public void TheAnswer_IsRead(string? body, PlatformSiteVersionState state, string? version) =>
        Assert.Equal((state, version), PlatformSiteVersionReader.Read(body));

    [Fact]
    public async Task AStoppedSite_IsNoAnswer()
    {
        using HttpClient http = new(new Answer(_ => throw new HttpRequestException("No connection could be made")));

        PlatformSiteVersion site = await PlatformSiteVersionReader.AskAsync(http, "operations_api", "https://localhost:7405", CancellationToken.None);

        Assert.Equal(PlatformSiteVersionState.Unreachable, site.State);
    }

    [Fact]
    public async Task ASiteThatNeverAnswers_IsNoAnswer_AfterTheWait()
    {
        using HttpClient http = new(new Answer(async token => { await Task.Delay(Timeout.Infinite, token); return new HttpResponseMessage(); })) { Timeout = TimeSpan.FromMilliseconds(200) };

        PlatformSiteVersion site = await PlatformSiteVersionReader.AskAsync(http, "public", "https://localhost:7403", CancellationToken.None);

        Assert.Equal(PlatformSiteVersionState.Unreachable, site.State);
    }

    [Fact]
    public async Task ABrokenAddress_IsNoAnswer()
    {
        using HttpClient http = new(new Answer(_ => Task.FromResult(new HttpResponseMessage())));

        PlatformSiteVersion site = await PlatformSiteVersionReader.AskAsync(http, "operations_web", "https://bad address:x", CancellationToken.None);

        Assert.Equal(PlatformSiteVersionState.Unreachable, site.State);
    }

    [Fact]
    public async Task ASiteThatAnswers_GivesItsVersion()
    {
        using HttpClient http = new(new Answer(_ => Task.FromResult(new HttpResponseMessage { Content = new StringContent("Healthy 4.0.262") })));

        PlatformSiteVersion site = await PlatformSiteVersionReader.AskAsync(http, "platform_api", "https://localhost:7402", CancellationToken.None);

        Assert.Equal((PlatformSiteVersionState.Known, "4.0.262"), (site.State, site.Version));
    }

    [Fact]
    public void ACompanyOnThisComputer_IsAskedAtLocalhost_WithItsOwnAddressAsHost()
    {
        using HttpRequestMessage local = PlatformSiteVersionReader.Ask("https://northwind-freight.localhost:7404/customer");
        using HttpRequestMessage live = PlatformSiteVersionReader.Ask("https://northwind-freight.vixly.ltd");

        Assert.Equal(("https://localhost:7404/customer/health/live", "northwind-freight.localhost:7404"), (local.RequestUri!.ToString(), local.Headers.Host));
        Assert.Equal(("https://northwind-freight.vixly.ltd/health/live", null), (live.RequestUri!.ToString(), live.Headers.Host));
    }

    private sealed class Answer(Func<CancellationToken, Task<HttpResponseMessage>> answer) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => answer(cancellationToken);
    }
}
