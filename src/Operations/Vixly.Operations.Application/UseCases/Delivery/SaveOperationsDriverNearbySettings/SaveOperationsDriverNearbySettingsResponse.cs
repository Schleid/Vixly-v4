using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Delivery.SaveOperationsDriverNearbySettings;

// =========================================================
// FILE: SaveOperationsDriverNearbySettingsResponse.cs
//
// PURPOSE:
// Save the "driver is N minutes away" notice under Settings → Delivery (driver and customer apps design 2026-12-10, A-13, A-14).
//
// RESPONSIBILITIES:
// - Report success, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class SaveOperationsDriverNearbySettingsResponse
{
    private SaveOperationsDriverNearbySettingsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static SaveOperationsDriverNearbySettingsResponse Success() => new() { Succeeded = true };

    public static SaveOperationsDriverNearbySettingsResponse Failure(Error error) => new() { Error = error ?? throw new ArgumentNullException(nameof(error)) };
}
