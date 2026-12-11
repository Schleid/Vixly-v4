using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Usage;

// =========================================================
// FILE: PlatformUsageAlertRecipient.cs
//
// PURPOSE:
// A Control staff member who chose to receive the trial emails (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Record the choice, made on the person's own profile
//
// IMPORTANT NOTES:
// - Off by default: no row, no email. The emails also need See usage counts at sending time
// =========================================================
public sealed class PlatformUsageAlertRecipient : AuditableEntity
{
    private PlatformUsageAlertRecipient()
    {
    }

    private PlatformUsageAlertRecipient(Guid platformUserId, DateTimeOffset utcNow)
        : base(utcNow)
    {
        PlatformUserId = platformUserId;
    }

    public Guid PlatformUserId { get; private set; }

    public static PlatformUsageAlertRecipient Start(Guid platformUserId, DateTimeOffset utcNow)
    {
        if (platformUserId == Guid.Empty)
        {
            throw new ArgumentException("A recipient needs a user.", nameof(platformUserId));
        }

        return new PlatformUsageAlertRecipient(platformUserId, utcNow);
    }
}
