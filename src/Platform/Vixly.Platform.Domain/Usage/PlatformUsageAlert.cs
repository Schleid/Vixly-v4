using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Usage;

// =========================================================
// FILE: PlatformUsageAlert.cs
//
// PURPOSE:
// Records that a trial email about a company went out, so it goes only once (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Hold the company, the kind of email and what it was about (a key such as the trial or the last sign-in day)
//
// IMPORTANT NOTES:
// - One row per company, kind and key (unique index); kept one year, and removed with the company's data
// =========================================================
public sealed class PlatformUsageAlert : AuditableEntity
{
    public const int KindMaxLength = 20;

    public const int KeyMaxLength = 60;

    public const int KeepDays = 365;

    private PlatformUsageAlert()
    {
        Kind = string.Empty;
        AlertKey = string.Empty;
    }

    private PlatformUsageAlert(Guid platformTenantId, string kind, string key, int recipients, DateTimeOffset utcNow)
        : base(utcNow)
    {
        PlatformTenantId = platformTenantId;
        Kind = kind;
        AlertKey = key;
        Recipients = recipients;
    }

    public Guid PlatformTenantId { get; private set; }

    public string Kind { get; private set; }

    public string AlertKey { get; private set; }

    // How many people it was sent to.
    public int Recipients { get; private set; }

    public static PlatformUsageAlert Sent(Guid platformTenantId, string kind, string key, int recipients, DateTimeOffset utcNow)
    {
        if (platformTenantId == Guid.Empty)
        {
            throw new DomainException(PlatformUsageErrors.TenantRequired);
        }

        string cleanKind = (kind ?? string.Empty).Trim();
        string cleanKey = (key ?? string.Empty).Trim();

        if (cleanKind.Length is 0 or > KindMaxLength || cleanKey.Length is 0 or > KeyMaxLength)
        {
            throw new ArgumentException("An alert needs a kind and a key.");
        }

        return new PlatformUsageAlert(platformTenantId, cleanKind, cleanKey, Math.Max(0, recipients), utcNow);
    }
}
