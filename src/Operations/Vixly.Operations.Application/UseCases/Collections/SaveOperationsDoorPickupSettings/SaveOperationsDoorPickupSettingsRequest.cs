using Vixly.Operations.Domain.Collections;

namespace Vixly.Operations.Application.UseCases.Collections.SaveOperationsDoorPickupSettings;

// =========================================================
// FILE: SaveOperationsDoorPickupSettingsRequest.cs
//
// PURPOSE:
// Save Settings → Door pickup: whether the company offers it.
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class SaveOperationsDoorPickupSettingsRequest
{
    public bool Offered { get; init; }

    // Owner, 2026-12-02: the driver collects the pickup fee at the door.
    public bool CashAtDoor { get; init; }
}
