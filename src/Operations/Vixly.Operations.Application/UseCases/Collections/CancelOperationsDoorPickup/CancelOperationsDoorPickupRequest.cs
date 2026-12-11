using Vixly.Operations.Application.Collections;

namespace Vixly.Operations.Application.UseCases.Collections.CancelOperationsDoorPickup;

// =========================================================
// FILE: CancelOperationsDoorPickupRequest.cs
//
// PURPOSE:
// Staff cancel a door pickup with a reason; the customer is emailed.
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class CancelOperationsDoorPickupRequest
{
    public Guid RequestId { get; init; }

    public string? Reason { get; init; }

    public string? PortalSlug { get; init; }
}
