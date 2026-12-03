namespace Vixly.Platform.Application.Messaging;

// =========================================================
// FILE: PlatformLicenceNoticeKind.cs
//
// PURPOSE:
// Which licence notice the owner receives (owner, 2026-11-19, P-5, P-10, P-11).
//
// RESPONSIBILITIES:
// - Name the three notices
//
// IMPORTANT NOTES:
// - Carried in PlatformLicenceNotice; the mailer picks the email from it
// =========================================================
public enum PlatformLicenceNoticeKind
{
    // More devices hold a licence than the plan allows (an override ended or was lowered); sent at once, then 14 and 3 days before the renewal.
    OverLimit = 0,

    // The scheduled change was dropped at renewal: too many devices still held a licence.
    ChangeDropped = 1,

    // The renewal bills the licences in use above the limit.
    TrueUp = 2
}
