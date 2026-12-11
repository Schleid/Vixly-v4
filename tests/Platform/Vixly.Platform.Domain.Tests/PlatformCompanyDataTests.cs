using Vixly.Platform.Domain.CompanyData;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Tests;

// =========================================================
// FILE: PlatformCompanyDataTests.cs
//
// PURPOSE:
// Tests the company data settings and the deletion of a closed company’s data (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Settings bounds
// - Deletion: schedule, wait, hold, release, cancel
//
// IMPORTANT NOTES:
// - Pure domain
// =========================================================
public sealed class PlatformCompanyDataTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 27, 6, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Settings_KeepTheDataAtLeastAsLongAsTheExportCanBeAsked()
    {
        PlatformCompanyDataSettings settings = PlatformCompanyDataSettings.Create(Now);
        Assert.Equal((false, false, 30, 90, 365, 30, 7), (settings.PaymentRuleOn, settings.DeletionOn, settings.ExportWindowDays, settings.DeleteAfterDays, settings.UnpaidKeepDays,
            settings.CloseAfterSubscriptionEndedDays, settings.ReminderDays));

        Assert.Equal("platform.company_data.delete_after_invalid", Assert.Throws<DomainException>(() => settings.Update(false, 60, true, 45, 365, 30, 7, Guid.NewGuid(), Now)).Error.Code);
        Assert.Equal("platform.company_data.unpaid_keep_invalid", Assert.Throws<DomainException>(() => settings.Update(false, 30, true, 90, 60, 30, 7, Guid.NewGuid(), Now)).Error.Code);
        Assert.Equal("platform.company_data.close_after_invalid", Assert.Throws<DomainException>(() => settings.Update(false, 30, true, 90, 365, 3, 7, Guid.NewGuid(), Now)).Error.Code);
        Assert.Equal("platform.company_data.reminder_invalid", Assert.Throws<DomainException>(() => settings.Update(false, 30, true, 30, 365, 30, 30, Guid.NewGuid(), Now)).Error.Code);

        settings.Update(true, 30, true, 120, 400, 14, 10, Guid.NewGuid(), Now);
        Assert.Equal((true, true, 120, 400, 14, 10), (settings.PaymentRuleOn, settings.DeletionOn, settings.DeleteAfterDays, settings.UnpaidKeepDays, settings.CloseAfterSubscriptionEndedDays,
            settings.ReminderDays));
    }

    [Fact]
    public void Deletion_WaitsForPayment_UntilTheLimit_AndAHoldNeedsAReason()
    {
        PlatformTenantDeletion deletion = PlatformTenantDeletion.Schedule(Guid.NewGuid(), Now, PlatformCompanyDataSettings.Create(Now), Now);
        Assert.Equal((Now.AddDays(90), Now.AddDays(365)), (deletion.DueUtc, deletion.LimitUtc));

        Assert.False(deletion.Advance(owes: true, Now.AddDays(10)));
        Assert.True(deletion.ReminderDue(7, Now.AddDays(83)));
        Assert.True(deletion.Advance(owes: true, Now.AddDays(90)));
        Assert.Equal(PlatformTenantDeletionStatus.WaitingForPayment, deletion.Status);
        Assert.True(deletion.Advance(owes: true, Now.AddDays(365)));
        Assert.Equal(PlatformTenantDeletionStatus.ReadyToDelete, deletion.Status);

        Assert.Equal("platform.company_data.hold_reason_required", Assert.Throws<DomainException>(() => deletion.Hold(" ", Guid.NewGuid(), Now)).Error.Code);
        deletion.Hold("Dispute", Guid.NewGuid(), Now.AddDays(366));
        Assert.False(deletion.Advance(owes: false, Now.AddDays(400)));
        deletion.Release(Now.AddDays(401));
        Assert.Equal(PlatformTenantDeletionStatus.Scheduled, deletion.Status);
        Assert.True(deletion.Cancel(Now.AddDays(402)));
        Assert.False(deletion.IsOpen);
        Assert.Equal("platform.company_data.cannot_hold", Assert.Throws<DomainException>(() => deletion.Hold("Late", Guid.NewGuid(), Now)).Error.Code);
    }
}
