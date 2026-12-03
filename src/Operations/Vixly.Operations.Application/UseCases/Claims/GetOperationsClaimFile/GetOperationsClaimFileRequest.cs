namespace Vixly.Operations.Application.UseCases.Claims.GetOperationsClaimFile;

// =========================================================
// FILE: GetOperationsClaimFileRequest.cs
//
// PURPOSE:
// A claim's evidence file, for its handler (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetOperationsClaimFileRequest
{
    public Guid ClaimId { get; init; }

    public Guid FileId { get; init; }
}
