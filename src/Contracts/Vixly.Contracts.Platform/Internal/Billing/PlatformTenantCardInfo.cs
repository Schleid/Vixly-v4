namespace Vixly.Contracts.Platform.Internal.Billing;

// =========================================================
// FILE: PlatformTenantCardInfo.cs
//
// PURPOSE:
// One card the company saved: brand, last four and expiry only (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry data over HTTP between Platform.Api and Operations
//
// IMPORTANT NOTES:
// - Wire type: BCL only (C-0); never a domain type
// - Version 1: add fields only; consumers ignore unknown fields (D-K4)
// =========================================================
public sealed record PlatformTenantCardInfo(Guid CardId, string Brand, string Last4, int ExpiryMonth, int ExpiryYear, bool IsDefault, bool IsExpired);
