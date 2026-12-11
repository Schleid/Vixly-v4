using Vixly.Operations.Domain.Delivery;

namespace Vixly.Operations.Application.UseCases.Delivery.SaveOperationsDriverNearbySettings;

// =========================================================
// FILE: SaveOperationsDriverNearbySettingsRequest.cs
//
// PURPOSE:
// Save the "driver is N minutes away" notice under Settings → Delivery (driver and customer apps design 2026-12-10, A-13, A-14).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Minutes from 2 to 30
// =========================================================
public sealed class SaveOperationsDriverNearbySettingsRequest
{
    public bool On { get; init; }

    public int Minutes { get; init; }

    public OperationsDriverNearbyChannel Channel { get; init; }
}
