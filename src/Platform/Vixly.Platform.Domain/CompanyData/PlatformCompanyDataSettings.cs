using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.CompanyData;

// =========================================================
// FILE: PlatformCompanyDataSettings.cs
//
// PURPOSE:
// The one row of company data settings: the payment rule, the export window, and the automatic closing and deletion (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Start with everything automatic off, a 30-day export window and deletion 90 days after the account ends, as the terms 2026.10 promise
// - Check every change against the bounds and against each other
//
// IMPORTANT NOTES:
// - The payment rule (owner, 2026-11-27): while a company owes money, its data is neither exported nor deleted. It is switched on once the terms that say so are in effect
// - Automatic closing and deletion are off until someone turns them on: nothing is closed, scheduled or deleted before that
// =========================================================
public sealed class PlatformCompanyDataSettings : AuditableEntity
{
    public const string SingletonKey = "default";

    public const int ExportWindowMinDays = 7;

    public const int ExportWindowMaxDays = 90;

    public const int DefaultExportWindowDays = 30;

    public const int DeleteAfterMinDays = 30;

    public const int DeleteAfterMaxDays = 365;

    public const int DefaultDeleteAfterDays = 90;

    public const int UnpaidKeepMaxDays = 1095;

    public const int DefaultUnpaidKeepDays = 365;

    public const int CloseAfterMinDays = 7;

    public const int CloseAfterMaxDays = 90;

    public const int DefaultCloseAfterDays = 30;

    public const int ReminderMinDays = 1;

    public const int ReminderMaxDays = 30;

    public const int DefaultReminderDays = 7;

    private PlatformCompanyDataSettings()
    {
        Key = SingletonKey;
    }

    private PlatformCompanyDataSettings(DateTimeOffset utcNow)
        : base(utcNow)
    {
        Key = SingletonKey;
        ExportWindowDays = DefaultExportWindowDays;
        DeleteAfterDays = DefaultDeleteAfterDays;
        UnpaidKeepDays = DefaultUnpaidKeepDays;
        CloseAfterSubscriptionEndedDays = DefaultCloseAfterDays;
        ReminderDays = DefaultReminderDays;
    }

    public string Key { get; private set; }

    public bool PaymentRuleOn { get; private set; }

    public int ExportWindowDays { get; private set; }

    // Owner, 2026-11-27: automatic closing and deletion; off until turned on.
    public bool DeletionOn { get; private set; }

    public int DeleteAfterDays { get; private set; }

    // With the payment rule on, an unpaid company's data waits at most this long after the account ends.
    public int UnpaidKeepDays { get; private set; }

    public int CloseAfterSubscriptionEndedDays { get; private set; }

    // The reminder before the deletion.
    public int ReminderDays { get; private set; }

    public Guid? UpdatedByUserId { get; private set; }

    public static PlatformCompanyDataSettings Create(DateTimeOffset utcNow) => new(utcNow);

    public void Update(bool paymentRuleOn, int exportWindowDays, bool deletionOn, int deleteAfterDays, int unpaidKeepDays, int closeAfterDays, int reminderDays, Guid actorUserId,
        DateTimeOffset utcNow)
    {
        if (exportWindowDays is < ExportWindowMinDays or > ExportWindowMaxDays)
        {
            throw new DomainException(PlatformCompanyDataErrors.ExportWindowInvalid);
        }

        // The data stays at least as long as the export can be asked for.
        if (deleteAfterDays < Math.Max(DeleteAfterMinDays, exportWindowDays) || deleteAfterDays > DeleteAfterMaxDays)
        {
            throw new DomainException(PlatformCompanyDataErrors.DeleteAfterInvalid(Math.Max(DeleteAfterMinDays, exportWindowDays)));
        }

        if (unpaidKeepDays < deleteAfterDays || unpaidKeepDays > UnpaidKeepMaxDays)
        {
            throw new DomainException(PlatformCompanyDataErrors.UnpaidKeepInvalid(deleteAfterDays));
        }

        if (closeAfterDays is < CloseAfterMinDays or > CloseAfterMaxDays)
        {
            throw new DomainException(PlatformCompanyDataErrors.CloseAfterInvalid);
        }

        if (reminderDays < ReminderMinDays || reminderDays > ReminderMaxDays || reminderDays >= deleteAfterDays)
        {
            throw new DomainException(PlatformCompanyDataErrors.ReminderInvalid);
        }

        PaymentRuleOn = paymentRuleOn;
        ExportWindowDays = exportWindowDays;
        DeletionOn = deletionOn;
        DeleteAfterDays = deleteAfterDays;
        UnpaidKeepDays = unpaidKeepDays;
        CloseAfterSubscriptionEndedDays = closeAfterDays;
        ReminderDays = reminderDays;
        UpdatedByUserId = actorUserId == Guid.Empty ? null : actorUserId;
        MarkAsModified(utcNow);
    }
}
