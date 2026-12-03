using Vixly.Platform.Application.CompanyData;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Tests.Fakes;
using Vixly.Platform.Application.UseCases.CompanyData.GetPlatformCompanyDataSettings;
using Vixly.Platform.Application.UseCases.CompanyData.UpdatePlatformCompanyDataSettings;
using Vixly.Platform.Application.UseCases.TenantAccount.GetTenantDataExportAllowance;
using Vixly.Platform.Domain.CompanyData;

namespace Vixly.Platform.Application.Tests;

// =========================================================
// FILE: PlatformCompanyDataSettingsTests.cs
//
// PURPOSE:
// Tests the company data settings and the Owner’s export allowance (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Settings: the right, the second factor, the bounds, the history
// - Allowance: off by default; on, refused only with something overdue
//
// IMPORTANT NOTES:
// - In memory
// =========================================================
public sealed class PlatformCompanyDataSettingsTests
{
    private readonly TenantTestKit _kit = new();

    private readonly FakeCompanyData _data = new();

    [Fact]
    public async Task Settings_NeedTheRight_AndARecentSecondFactor_AndStayInBounds()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => Get().ExecuteAsync(_kit.Staff(PlatformPermissions.TenantsDeactivate), new GetPlatformCompanyDataSettingsRequest(),
            CancellationToken.None));

        PlatformAuthorizationContext admin = _kit.Staff(PlatformPermissions.TenantsDelete);
        PlatformCompanyDataSettings shown = (await Get().ExecuteAsync(admin, new GetPlatformCompanyDataSettingsRequest(), CancellationToken.None)).Settings!;
        Assert.Equal((false, 30), (shown.PaymentRuleOn, shown.ExportWindowDays));

        Assert.Equal(PlatformCompanyDataErrors.ExportWindowInvalid, (await Update().ExecuteAsync(admin, new UpdatePlatformCompanyDataSettingsRequest { PaymentRuleOn = true, ExportWindowDays = 3 },
            CancellationToken.None)).Error);
        Assert.True((await Update().ExecuteAsync(admin, new UpdatePlatformCompanyDataSettingsRequest { PaymentRuleOn = true, ExportWindowDays = 45 }, CancellationToken.None)).Succeeded);
        Assert.Equal((true, 45), (_data.Settings!.PaymentRuleOn, _data.Settings.ExportWindowDays));
        Assert.Contains(_kit.Store.AuditEntries, entry => entry.ActionCode == "platform.company_data.settings_updated");

        _kit.Clock.Advance(TimeSpan.FromMinutes(6));
        Assert.Equal(PlatformCommonErrors.StepUpRequired, (await Update().ExecuteAsync(admin, new UpdatePlatformCompanyDataSettingsRequest { ExportWindowDays = 30 },
            CancellationToken.None)).Error);
    }

    [Fact]
    public async Task Allowance_IsYesWhileTheRuleIsOff_AndRefusesOnlyWithSomethingOverdue()
    {
        Guid tenant = Guid.NewGuid();
        PlatformTenantAuthorizationContext operations = new(tenant, "ops", "Operations");
        _data.Debts[tenant] = new PlatformTenantDebt([new("USD", 84m)], [new("USD", 84m)], null);
        Assert.True((await Allowance().ExecuteAsync(operations, new GetTenantDataExportAllowanceRequest(), CancellationToken.None)).Allowed);

        PlatformCompanyDataSettings settings = PlatformCompanyDataSettings.Create(_kit.Clock.UtcNow);
        settings.Update(true, 30, false, 90, 365, 30, 7, Guid.NewGuid(), _kit.Clock.UtcNow);
        _data.Add(settings);
        GetTenantDataExportAllowanceResponse refused = await Allowance().ExecuteAsync(operations, new GetTenantDataExportAllowanceRequest(), CancellationToken.None);
        Assert.False(refused.Allowed);
        Assert.Equal(84m, Assert.Single(refused.Overdue).Amount);

        // An invoice issued but not yet due does not block the Owner's export.
        _data.Debts[tenant] = new PlatformTenantDebt([new("USD", 84m)], [], null);
        Assert.True((await Allowance().ExecuteAsync(operations, new GetTenantDataExportAllowanceRequest(), CancellationToken.None)).Allowed);
    }

    private PlatformCompanyDataRules Rules() => new(_data, _data);

    private GetPlatformCompanyDataSettingsUseCase Get() => new(_kit.Gate(), Rules(), _kit.Clock);

    private UpdatePlatformCompanyDataSettingsUseCase Update() => new(_kit.Gate(), new PlatformStepUpGuard(_kit.Store, _kit.Clock), _data, _kit.Audit(), _kit.Store, _kit.Clock);

    private GetTenantDataExportAllowanceUseCase Allowance() => new(Rules(), _kit.Clock);
}
