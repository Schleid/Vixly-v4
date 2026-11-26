using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Vixly.Shared.Hosting.Diagnostics;

// =========================================================
// FILE: VixlyCallTimingHandler.cs
//
// PURPOSE:
// Adds each outgoing call to the request that made it (performance plan P-1).
//
// RESPONSIBILITIES:
// - Time every call made through the HTTP client factory, such as Operations to Control
//
// IMPORTANT NOTES:
// - Calls outside a request (background jobs) are not counted; nothing about the call is logged here
// - Never awaits the call (owner, 2026-11-08): a cancelled or failed call went back through here, and Visual
//   Studio stopped on it as if it were unhandled. The call is handed straight back; its time is added when it ends.
// =========================================================
[DebuggerNonUserCode]
public sealed class VixlyCallTimingHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _http;

    public VixlyCallTimingHandler(IHttpContextAccessor http)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (_http.HttpContext?.Features.Get<VixlyRequestTimes>() is not { } times)
        {
            return base.SendAsync(request, cancellationToken);
        }

        long started = Stopwatch.GetTimestamp();
        Task<HttpResponseMessage> call;

        try
        {
            call = base.SendAsync(request, cancellationToken);
        }
        catch
        {
            // Refused before it started (rare): counted, and the error goes on to the caller.
            times.AddCall(Stopwatch.GetElapsedTime(started));
            throw;
        }

        // Counted however the call ends; the caller still sees its answer or its error.
        _ = call.ContinueWith(_ => times.AddCall(Stopwatch.GetElapsedTime(started)), CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        return call;
    }
}
