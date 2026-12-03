using Vixly.Operations.Domain.Collections;

namespace Vixly.Operations.Application.UseCases.Collections.GetOperationsCollectionArea;

// =========================================================
// FILE: GetOperationsCollectionAreaRequest.cs
//
// PURPOSE:
// Open a pickup area to edit, or a blank one to create.
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetOperationsCollectionAreaRequest
{
    public Guid? AreaId { get; init; }
}
