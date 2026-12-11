namespace Vixly.Operations.Application.UseCases.Legal.GetOperationsDataRequest;

// =========================================================
// FILE: GetOperationsDataRequestRequest.cs
//
// PURPOSE:
// Opens one data request with its record and what would stop anonymising (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetOperationsDataRequestRequest
{
    public Guid RequestId { get; init; }
}
