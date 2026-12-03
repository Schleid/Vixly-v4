using Vixly.Operations.Application.Collections;

namespace Vixly.Operations.Application.UseCases.Collections.BookOperationsDoorPickup;

// =========================================================
// FILE: BookOperationsDoorPickupRequest.cs
//
// PURPOSE:
// Staff book a door pickup for a customer.
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class BookOperationsDoorPickupRequest
{
    public Guid CustomerId { get; init; }

    public Guid ShipmentId { get; init; }

    public string? Line1 { get; init; }

    public string? Line2 { get; init; }

    public string? City { get; init; }

    public string? Region { get; init; }

    public string? PostalCode { get; init; }

    public string? CountryCode { get; init; }

    public DateOnly Date { get; init; }

    public TimeOnly ReadyFrom { get; init; }

    public string? Phone { get; init; }

    public int Pieces { get; init; }

    public decimal? Weight { get; init; }

    public string? Contents { get; init; }

    public string? Note { get; init; }

    public Guid? RequestKey { get; init; }

    // Owner, 2026-12-02: the pieces by kind (optional).
    public IReadOnlyList<Vixly.Operations.Application.Collections.OperationsCollectionKindDraft> Kinds { get; init; } =
        Array.Empty<Vixly.Operations.Application.Collections.OperationsCollectionKindDraft>();

    public string? PortalSlug { get; init; }
}
