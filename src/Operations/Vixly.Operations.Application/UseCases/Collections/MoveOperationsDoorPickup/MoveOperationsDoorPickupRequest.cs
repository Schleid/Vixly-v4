using Vixly.Operations.Application.Collections;

namespace Vixly.Operations.Application.UseCases.Collections.MoveOperationsDoorPickup;

// =========================================================
// FILE: MoveOperationsDoorPickupRequest.cs
//
// PURPOSE:
// Staff move a door pickup to another date of its area; the customer is emailed.
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class MoveOperationsDoorPickupRequest
{
    public Guid RequestId { get; init; }

    public DateOnly Date { get; init; }

    public string? PortalSlug { get; init; }
}
