namespace Vixly.Operations.Application.Delivery;

// =========================================================
// FILE: OperationsPickupWaitingRow.cs
//
// PURPOSE:
// A door pickup waiting for a route, as the delivery desk lists it (door pickup design 2026-12-01, section 4.6).
//
// RESPONSIBILITIES:
// - Carry the pickup's number, date, where and what to pick up
//
// IMPORTANT NOTES:
// - Requested and on no route; the route must be of its date and warehouse
// =========================================================
public sealed record OperationsPickupWaitingRow(Guid Id, string Number, DateOnly PickupDate, string? PostalCode, string City, int Pieces, string Contents);
