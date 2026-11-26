namespace Vixly.Operations.Application.UseCases.Claims.GetOperationsClaim;

// =========================================================
// FILE: GetOperationsClaimRequest.cs
//
// PURPOSE:
// One claim case for its handler: the claim, what Vixly knows of the shipment and parcels, the cover found, the suggested responsibility and the claims Vixly proposes (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetOperationsClaimRequest
{
    public Guid ClaimId { get; init; }
}
