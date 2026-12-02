using Vixly.Operations.Domain.Collections;

namespace Vixly.Operations.Application.UseCases.Collections.ChangeOperationsCollectionAreaDate;

// =========================================================
// FILE: ChangeOperationsCollectionAreaDateRequest.cs
//
// PURPOSE:
// Add an extra or a blocked date to a pickup area, or take one off.
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Open true: an extra date; false: blocked; null: take the date off
// =========================================================
public sealed class ChangeOperationsCollectionAreaDateRequest
{
    public Guid AreaId { get; init; }

    public DateOnly Date { get; init; }

    public bool? Open { get; init; }
}
