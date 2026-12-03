using Vixly.Platform.Web.Features.Licensing;

namespace Vixly.ControlHelpCapture;

// =========================================================
// FILE: CaptureDeviceView.cs
// PURPOSE:
// Keeps actual Control render trees independent of live loaders.
// RESPONSIBILITIES:
// - Suppress only automatic data loading for fictional captures.
// IMPORTANT NOTES:
// - No production registration; no business action is executed.
// =========================================================
public sealed class CaptureDeviceView : DeviceView
{
    protected override Task OnParametersSetAsync() => Task.CompletedTask;

    protected override void PrepareScope(IServiceProvider services) { }
}
