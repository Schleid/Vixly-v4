namespace Vixly.Operations.Application.UseCases.Legal.AddOperationsDataRequestStep;

// =========================================================
// FILE: AddOperationsDataRequestStepRequest.cs
//
// PURPOSE:
// Adds a note to a data request, or marks it answered, closed or reopened (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class AddOperationsDataRequestStepRequest
{
    public Guid RequestId { get; init; }

    public Vixly.Operations.Domain.Legal.OperationsDataRequestStep Step { get; init; } = Vixly.Operations.Domain.Legal.OperationsDataRequestStep.Note;

    public string? Note { get; init; }
}
