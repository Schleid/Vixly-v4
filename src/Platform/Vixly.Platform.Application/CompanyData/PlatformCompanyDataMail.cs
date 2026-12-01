namespace Vixly.Platform.Application.CompanyData;

// =========================================================
// FILE: PlatformCompanyDataMail.cs
//
// PURPOSE:
// What an email about a closed company’s data says (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Carry the dates and, with the payment rule on, what is owed
//
// IMPORTANT NOTES:
// - ExportUntilUtc is null when no export can be asked any more; Owed is null when nothing is owed or the rule is off
// =========================================================
public sealed record PlatformCompanyDataMail(PlatformCompanyDataNoticeKind Kind, DateTimeOffset ClosedUtc, DateTimeOffset? ExportUntilUtc, DateTimeOffset DeleteOnUtc, DateTimeOffset LimitUtc,
    string? Owed);
