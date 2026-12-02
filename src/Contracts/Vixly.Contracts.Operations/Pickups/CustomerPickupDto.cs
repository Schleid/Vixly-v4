namespace Vixly.Contracts.Operations.Pickups;

// =========================================================
// FILE: CustomerPickupDto.cs
//
// PURPOSE:
// One of the customer’s door pickups.
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// =========================================================
public sealed record CustomerPickupDto(Guid Id, string Number, DateOnly PickupDate, TimeOnly ReadyFrom, TimeOnly WindowTo, string AreaName, string Address, int Pieces, string Contents,
    string Status, string? CancelReason, decimal Fee, string CurrencyCode, string? ShipmentNumber, bool Changeable, string? MissReason = null, int? PiecesTaken = null, bool Withdrawn = false,
    string? Kinds = null, bool PaidAtDoor = false);
