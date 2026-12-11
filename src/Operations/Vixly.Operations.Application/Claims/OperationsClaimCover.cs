using Vixly.Operations.Domain.Insurance;

namespace Vixly.Operations.Application.Claims;

// =========================================================
// FILE: OperationsClaimCover.cs
//
// PURPOSE:
// The cover Vixly finds for a claim's shipment (Slice 5B step 2 (built 2026-11-06), design section 5: cover found by Vixly).
//
// RESPONSIBILITIES:
// - Insured: the certificate, the declared value, the premium and the policy it sits under
// - Not insured: the company's liability terms for the mode, and the most they give for the parcels
//
// IMPORTANT NOTES:
// - The handler can say it is not the right one, with a note on the claim
// =========================================================
public sealed record OperationsClaimCover(bool Insured, string? CertificateNumber, decimal? DeclaredValue, decimal? Premium, Guid? PolicyId, string? PolicyName, int? NoticeDays,
    OperationsLiabilityBasis? LiabilityBasis, decimal? LiabilityLimit);
