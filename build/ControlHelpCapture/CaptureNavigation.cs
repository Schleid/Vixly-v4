using Microsoft.AspNetCore.Components;

namespace Vixly.ControlHelpCapture;

// =========================================================
// FILE: CaptureNavigation.cs
// PURPOSE:
// Gives offline HTML rendering an explicit fictional base URI.
// RESPONSIBILITIES:
// - Initialize navigation without a browser or HTTP request.
// IMPORTANT NOTES:
// - No navigation or business submission is allowed.
// =========================================================
public sealed class CaptureNavigation : NavigationManager
{
    public CaptureNavigation() => Initialize("http://127.0.0.1:7446/", "http://127.0.0.1:7446/capture/en/subscription");

    protected override void NavigateToCore(string uri, bool forceLoad) => throw new InvalidOperationException("Read-only capture.");
}
