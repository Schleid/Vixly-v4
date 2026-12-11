using Vixly.Operations.Domain.Legal;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsRetentionDomainTests.cs
//
// PURPOSE:
// Proves the rules of the company's keeping periods (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - A period is 1 to 120 months or empty (kept); the four periods are saved together
// - A run records its counts
//
// IMPORTANT NOTES:
// - Tests assert codes, never text (L-1)
// =========================================================
public sealed class OperationsRetentionDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    private static readonly Guid Tenant = Guid.NewGuid();

    [Fact]
    public void Periods_AreOneTo120Months_OrEmpty()
    {
        OperationsTenantSettings settings = OperationsTenantSettings.CreateDefault(Tenant, Now);
        Assert.False(settings.KeepsAnyPeriod);

        Assert.Equal("ops.legal.keep_months_invalid", Assert.Throws<DomainException>(() => settings.ChangeRetention(0, null, null, null, Now)).Error.Code);
        Assert.Equal("ops.legal.keep_months_invalid", Assert.Throws<DomainException>(() => settings.ChangeRetention(null, null, null, 121, Now)).Error.Code);
        Assert.False(settings.KeepsAnyPeriod);

        settings.ChangeRetention(24, 12, null, 6, Now);
        Assert.True(settings.KeepsAnyPeriod);
        Assert.Equal((24, 12, (int?)null, 6), (settings.KeepClosedAccountsMonths!.Value, settings.KeepPhotosMonths!.Value, settings.KeepConversationsMonths, settings.KeepTextLogMonths!.Value));

        settings.ChangeRetention(null, null, null, null, Now);
        Assert.False(settings.KeepsAnyPeriod);
    }

    [Fact]
    public void Run_RecordsItsCounts()
    {
        OperationsRetentionRun run = OperationsRetentionRun.Record(Tenant, 2, 1, 5, 3, 40, Now);

        Assert.Equal((2, 1, 5, 3, 40), (run.Accounts, run.Waiting, run.Photos, run.Conversations, run.TextLog));
        Assert.Equal(Tenant, run.TenantId);
        Assert.Equal(Now, run.CreatedUtc);
    }
}
