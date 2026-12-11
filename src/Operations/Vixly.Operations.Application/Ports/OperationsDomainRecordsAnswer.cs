namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsDomainRecordsAnswer.cs
//
// PURPOSE:
// A domain's sending records as read (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry whether the lookup was made, and the SPF and DMARC values found
//
// IMPORTANT NOTES:
// - Checked false: unknown, not missing
// =========================================================
public sealed record OperationsDomainRecordsAnswer(bool Checked, string? Spf, string? Dmarc);
