namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsPayments.cs
//
// PURPOSE:
// Whether the company's card is charged automatically, and the cards it saved (owner, 2026-12-03: self-service).
//
// RESPONSIBILITIES:
// - Carry what Platform answered
//
// IMPORTANT NOTES:
// - Read-only; mapped from Contracts.Platform in Infrastructure
// =========================================================
public sealed record OperationsPayments(bool AutoCharge, DateTimeOffset? ConsentUtc, IReadOnlyList<OperationsSavedCard> Cards);
