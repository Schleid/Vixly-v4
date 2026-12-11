namespace Vixly.Contracts.Platform.Internal.Billing;

// =========================================================
// FILE: PlatformTenantCancelBody.cs
//
// PURPOSE:
// The company's own cancellation, with an optional reason (owner, 2026-12-03: self-service, Terms 9.1).
//
// RESPONSIBILITIES:
// - Carry data over HTTP between Platform.Api and Operations
//
// IMPORTANT NOTES:
// - Wire type: BCL only (C-0); never a domain type
// - Version 1: add fields only; consumers ignore unknown fields (D-K4)
// =========================================================
public sealed record PlatformTenantCancelBody(string? Reason);
