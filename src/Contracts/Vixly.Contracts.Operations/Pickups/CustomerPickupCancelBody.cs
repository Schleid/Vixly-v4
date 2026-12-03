namespace Vixly.Contracts.Operations.Pickups;

// =========================================================
// FILE: CustomerPickupCancelBody.cs
//
// PURPOSE:
// The customer cancels a door pickup; the portal names itself for the email.
//
// RESPONSIBILITIES:
// - Carry the values between Customer.Web and Operations.Api
//
// IMPORTANT NOTES:
// - Wire type: add fields at the end, never rename (ADR-0014)
// =========================================================
public sealed record CustomerPickupCancelBody(string? PortalSlug);
