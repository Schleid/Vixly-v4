namespace Vixly.Platform.Application.CompanyData;

// =========================================================
// FILE: PlatformCompanyDataNoticeKind.cs
//
// PURPOSE:
// Which email about a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Name each email
//
// IMPORTANT NOTES:
// - Stored by name in the outbox
// =========================================================
public enum PlatformCompanyDataNoticeKind
{
    Closed = 1,
    Reminder = 2
}
