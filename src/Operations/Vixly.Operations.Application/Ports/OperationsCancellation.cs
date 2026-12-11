namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsCancellation.cs
//
// PURPOSE:
// The outcome of the company's cancellation: ended now (trial or unpaid start) or at the end of the period (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry what Platform answered
//
// IMPORTANT NOTES:
// - Read-only; mapped from Contracts.Platform in Infrastructure
// =========================================================
public sealed record OperationsCancellation(bool EndedNow, DateTimeOffset? EndsUtc);
