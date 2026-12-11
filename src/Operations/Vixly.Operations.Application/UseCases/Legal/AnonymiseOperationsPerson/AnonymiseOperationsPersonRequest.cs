namespace Vixly.Operations.Application.UseCases.Legal.AnonymiseOperationsPerson;

// =========================================================
// FILE: AnonymiseOperationsPersonRequest.cs
//
// PURPOSE:
// Anonymises one customer at their request: names, email, phone and address replaced, traces removed, account closed (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class AnonymiseOperationsPersonRequest
{
    public Guid RequestId { get; init; }
}
