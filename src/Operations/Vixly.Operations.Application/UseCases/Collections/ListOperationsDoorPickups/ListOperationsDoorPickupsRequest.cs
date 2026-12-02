using Vixly.Operations.Application.Collections;

namespace Vixly.Operations.Application.UseCases.Collections.ListOperationsDoorPickups;

// =========================================================
// FILE: ListOperationsDoorPickupsRequest.cs
//
// PURPOSE:
// The pickup desk: door pickups by date and area.
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ListOperationsDoorPickupsRequest
{
    public DateOnly? From { get; init; }

    public DateOnly? To { get; init; }

    public Guid? AreaId { get; init; }

    // Step 3: all, waiting (requested, on no route), on_route, missed, to_receive (picked up), received.
    public string? Show { get; init; }
}
