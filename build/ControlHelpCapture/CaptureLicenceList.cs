using Vixly.Platform.Web.Features.Licensing;

namespace Vixly.ControlHelpCapture;

// =========================================================
// FILE: CaptureLicenceList.cs
// PURPOSE:
// Renders the real licence table with fictional display state.
// RESPONSIBILITIES:
// - Suppress automatic loading in this read-only fixture only.
// IMPORTANT NOTES:
// - No business use case or identity is provided.
// =========================================================
public sealed class CaptureLicenceList : TenantLicenceList
{
    protected override Task OnParametersSetAsync() => Task.CompletedTask;

    protected override void PrepareScope(IServiceProvider services) { }
}
