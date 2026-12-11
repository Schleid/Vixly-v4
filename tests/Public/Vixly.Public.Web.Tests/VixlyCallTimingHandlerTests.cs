using Microsoft.AspNetCore.Http;
using Vixly.Shared.Hosting.Diagnostics;

namespace Vixly.Public.Web.Tests;

// =========================================================
// FILE: VixlyCallTimingHandlerTests.cs
//
// PURPOSE:
// Proves the call timing handler counts every call and changes none (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - A call that answers and one that fails are both counted; the failure reaches the caller unchanged
//
// IMPORTANT NOTES:
// - The handler never awaits the call, so Visual Studio no longer stops in it when a call fails
// =========================================================
public sealed class VixlyCallTimingHandlerTests
{
    [Fact]
    public async Task EveryCall_IsCounted_AndAFailureReachesTheCaller()
    {
        DefaultHttpContext request = new();
        VixlyRequestTimes times = new(new object());
        request.Features.Set(times);
        bool fail = false;
        using HttpClient http = new(new VixlyCallTimingHandler(new HttpContextAccessor { HttpContext = request })
        {
            InnerHandler = new Answer(() => fail ? throw new HttpRequestException("No such host is known") : new HttpResponseMessage())
        });

        using HttpResponseMessage answered = await http.GetAsync("https://localhost/health/live");
        fail = true;
        await Assert.ThrowsAsync<HttpRequestException>(() => http.GetAsync("https://localhost/health/live"));

        Assert.Equal(2, times.CallCount);
    }

    private sealed class Answer(Func<HttpResponseMessage> answer) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(answer());
    }
}
