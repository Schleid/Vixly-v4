namespace Vixly.Platform.Application.Messaging;

// =========================================================
// FILE: PlatformLicenceNotice.cs
//
// PURPOSE:
// Payload of a licence notice to the company owner (owner, 2026-11-19, P-5, P-10, P-11).
//
// RESPONSIBILITIES:
// - Say which notice, how many devices hold a licence, the limit, the licences and the date it is about
//
// IMPORTANT NOTES:
// - DateUtc is the renewal date (over the limit, dropped change) or the new period start (true-up)
// =========================================================
public sealed record PlatformLicenceNotice(
    Guid PlatformSubscriptionId,
    Guid PlatformTenantId,
    PlatformLicenceNoticeKind Kind,
    int InUse,
    int Limit,
    int Licences,
    DateTimeOffset DateUtc,
    DateTimeOffset OccurredUtc);
