namespace Vixly.Contracts.Platform.Internal.Billing;

// =========================================================
// FILE: PlatformTenantPaymentsInfo.cs
//
// PURPOSE:
// The company's automatic charging and saved cards, for its own billing page (owner, 2026-12-03: self-service, Terms 9.1).
//
// RESPONSIBILITIES:
// - Carry data over HTTP between Platform.Api and Operations
//
// IMPORTANT NOTES:
// - Wire type: BCL only (C-0); never a domain type
// - Version 1: add fields only; consumers ignore unknown fields (D-K4)
// =========================================================
public sealed record PlatformTenantPaymentsInfo(bool AutoCharge, DateTimeOffset? ConsentUtc, IReadOnlyList<PlatformTenantCardInfo> Cards);
