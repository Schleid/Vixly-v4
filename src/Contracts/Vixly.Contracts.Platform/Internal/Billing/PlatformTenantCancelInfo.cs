namespace Vixly.Contracts.Platform.Internal.Billing;

// =========================================================
// FILE: PlatformTenantCancelInfo.cs
//
// PURPOSE:
// The outcome of the company's cancellation: ended now (trial or unpaid start) or at the end of the period (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry data over HTTP between Platform.Api and Operations
//
// IMPORTANT NOTES:
// - Wire type: BCL only (C-0); never a domain type
// - Version 1: add fields only; consumers ignore unknown fields (D-K4)
// =========================================================
public sealed record PlatformTenantCancelInfo(bool EndedNow, DateTimeOffset? EndsUtc);
