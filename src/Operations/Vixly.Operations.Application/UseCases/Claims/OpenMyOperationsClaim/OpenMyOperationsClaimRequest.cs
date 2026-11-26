using Vixly.Operations.Domain.Claims;

namespace Vixly.Operations.Application.UseCases.Claims.OpenMyOperationsClaim;

// =========================================================
// FILE: OpenMyOperationsClaimRequest.cs
//
// PURPOSE:
// The customer opens a claim on one of its shipments, or one parcel of it, with a first file if it has one (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class OpenMyOperationsClaimRequest
{
    public string SessionToken { get; init; } = string.Empty;

    public Guid ShipmentId { get; init; }

    public Guid? ParcelId { get; init; }

    public OperationsClaimKind Kind { get; init; }

    public DateOnly? FoundOn { get; init; }

    public string? Description { get; init; }

    public decimal? AmountClaimed { get; init; }

    public byte[]? File { get; init; }

    public string? FileName { get; init; }

    // The form's key: the same form sent again changes nothing (ADR-0019).
    public string CommandKey { get; init; } = string.Empty;

}
