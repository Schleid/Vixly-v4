namespace Vixly.Contracts.Platform.Internal.Tenant;

// =========================================================
// FILE: PlatformDataExportAllowanceInfo.cs
//
// PURPOSE:
// Whether an open company's Owner may export its data now, and what is overdue when not (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry data over HTTP between Operations and Platform.Api
//
// IMPORTANT NOTES:
// - Control decides (the payment rule and its switch); Operations only shows and obeys
// - Wire type: BCL only (C-0)
// =========================================================
public sealed record PlatformDataExportAllowanceInfo(bool Allowed, IReadOnlyList<Vixly.Contracts.Platform.Internal.Entitlements.PlatformMoneyInfo> Overdue);
