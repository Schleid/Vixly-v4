namespace Vixly.Operations.Domain.Delivery;

// =========================================================
// FILE: OperationsStopKind.cs
//
// PURPOSE:
// What the driver does at a stop of a route (door pickup design 2026-12-01, section 4.6).
//
// RESPONSIBILITIES:
// - Name the values: a home delivery, or a door pickup
//
// IMPORTANT NOTES:
// - Stored as a number; never renumber. Stops made before door pickup are deliveries
// =========================================================
public enum OperationsStopKind
{
    Delivery = 1,
    Pickup = 2
}
