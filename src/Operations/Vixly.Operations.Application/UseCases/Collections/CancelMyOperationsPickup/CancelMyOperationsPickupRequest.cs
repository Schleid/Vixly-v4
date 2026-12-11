using Vixly.Operations.Application.Collections;

namespace Vixly.Operations.Application.UseCases.Collections.CancelMyOperationsPickup;

// =========================================================
// FILE: CancelMyOperationsPickupRequest.cs
//
// PURPOSE:
// The customer cancels one of their door pickups before its cut-off.
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class CancelMyOperationsPickupRequest
{
    public string? SessionToken { get; init; }

    public Guid RequestId { get; init; }

    public string? PortalSlug { get; init; }
}
