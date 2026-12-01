namespace Vixly.Contracts.Platform.Internal.Tenant;

// =========================================================
// FILE: PlatformDataDeletionResultBody.cs
//
// PURPOSE:
// What Operations tells Control once a closed company's data is deleted (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry data over HTTP between Operations and Platform.Api
//
// IMPORTANT NOTES:
// - Sent once, when nothing of the company is left; the counts are for the history
// - Wire type: BCL only (C-0)
// =========================================================
public sealed record PlatformDataDeletionResultBody(long Rows, int Files);
