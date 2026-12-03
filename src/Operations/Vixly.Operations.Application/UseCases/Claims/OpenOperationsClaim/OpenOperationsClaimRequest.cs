using Vixly.Operations.Domain.Claims;

namespace Vixly.Operations.Application.UseCases.Claims.OpenOperationsClaim;

// =========================================================
// FILE: OpenOperationsClaimRequest.cs
//
// PURPOSE:
// Staff open a claim for a customer, or the company's own claim, on a shipment or one of its parcels (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class OpenOperationsClaimRequest
{
    // Vixly's tracking number, the shipment number or a parcel's number.
    public string? Number { get; init; }

    public OperationsClaimKind Kind { get; init; }

    public DateOnly? FoundOn { get; init; }

    public string? Description { get; init; }

    // What the customer claims; none for the company's own claim.
    public decimal? AmountClaimed { get; init; }

    // The company's own claim (against its insurer, a carrier or a partner), with no customer claim behind it.
    public bool CompanyOwn { get; init; }

    // The form sent again (a double click) changes nothing (ADR-0019).
    public string? CommandKey { get; init; }
}
