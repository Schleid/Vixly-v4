using Vixly.Operations.Domain.Collections;

namespace Vixly.Operations.Application.UseCases.Collections.SaveOperationsCollectionArea;

// =========================================================
// FILE: SaveOperationsCollectionAreaRequest.cs
//
// PURPOSE:
// Create or change a pickup area.
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class SaveOperationsCollectionAreaRequest
{
    public Guid? AreaId { get; init; }

    public OperationsCollectionAreaTerms Terms { get; init; } = null!;

    public bool Active { get; init; }
}
