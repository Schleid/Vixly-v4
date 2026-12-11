namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsSavedCard.cs
//
// PURPOSE:
// One card the company saved: brand, last four and expiry only (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry what Platform answered
//
// IMPORTANT NOTES:
// - Read-only; mapped from Contracts.Platform in Infrastructure
// =========================================================
public sealed record OperationsSavedCard(Guid CardId, string Brand, string Last4, int ExpiryMonth, int ExpiryYear, bool IsDefault, bool IsExpired);
