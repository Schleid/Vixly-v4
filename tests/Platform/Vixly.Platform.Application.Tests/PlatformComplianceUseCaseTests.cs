using Vixly.Platform.Application.Messaging;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Tests.Fakes;
using Vixly.Platform.Application.UseCases.Legal.ExportPlatformTermsAcceptances;
using Vixly.Platform.Application.UseCases.Legal.GetPlatformEmailCatalogue;
using Vixly.Platform.Application.UseCases.Legal.ListPlatformTermsAcceptances;
using Vixly.Platform.Application.UseCases.Legal.ReviewPlatformEmail;
using Vixly.Platform.Domain.Legal;
using Vixly.Platform.Domain.Messaging;
using Vixly.Platform.Domain.Subscriptions;
using Vixly.Platform.Domain.Tenants;

namespace Vixly.Platform.Application.Tests;

// =========================================================
// FILE: PlatformComplianceUseCaseTests.cs
//
// PURPOSE:
// Proves the legal workspace over fakes (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - The Legal role holds only the legal and compliance rights; the administrator gets them too
// - Acceptances need legal view; the export is written to the audit
// - The catalogue shows review states; a review needs the right, the second factor and the wording read
// - A sign-up whose acceptance cannot be recorded is written to the audit instead of skipped
//
// IMPORTANT NOTES:
// - Tests assert codes and states, never text (L-1)
// =========================================================
public sealed class PlatformComplianceUseCaseTests
{
    private readonly LegalTestKit _kit = new();

    private readonly FakeComplianceStore _store = new();

    private static PlatformEmailEntry Email(string key, string english, char print) =>
        new("operations", key, "email", "customers", "company", new[] { new PlatformEmailPart(key + ".subject", english, english + " (fr)", english + " (es)") }, new string(print, 64));

    [Fact]
    public void LegalRole_HoldsOnlyLegalAndComplianceRights_AndTheAdministratorGetsThemToo()
    {
        IReadOnlyCollection<string> legal = PlatformSystemRoles.Definitions[PlatformSystemRoles.Legal];

        Assert.All(legal, code => Assert.True(code.StartsWith("platform.legal.", StringComparison.Ordinal) || code.StartsWith("platform.compliance.", StringComparison.Ordinal), code));
        Assert.Contains(PlatformPermissions.ComplianceManage, legal);
        Assert.Contains(PlatformPermissions.ComplianceView, PlatformSystemRoles.Definitions[PlatformSystemRoles.Administrator]);
        Assert.True(PlatformPermissions.IsGrantable(PlatformPermissions.ComplianceView));
    }

    [Fact]
    public async Task Acceptances_NeedLegalView_AndTheExportIsAudited()
    {
        Guid tenant = Guid.NewGuid();
        _store.Rows.Add(new PlatformAcceptanceRow(Guid.NewGuid(), tenant, "Orbit", "TEN-1", Guid.NewGuid(), "2026-11", "en", PlatformTermsAcceptanceSource.Registration, _kit.Now,
            "Grace", "203.0.113.7", "UA", new string('a', 64), null, false));
        _store.MissingItems.Add(new PlatformMissingAcceptanceItem(Guid.NewGuid(), "Comet", "TEN-2", PlatformTenantStatus.Active, _kit.Now, "2026-11"));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => new ListPlatformTermsAcceptancesUseCase(_kit.Administration(), _store).ExecuteAsync(
            _kit.Kit.Staff(PlatformPermissions.BillingView), new ListPlatformTermsAcceptancesRequest(), CancellationToken.None));

        ListPlatformTermsAcceptancesResponse list = await new ListPlatformTermsAcceptancesUseCase(_kit.Administration(), _store).ExecuteAsync(
            _kit.Kit.Staff(PlatformPermissions.LegalView), new ListPlatformTermsAcceptancesRequest { Version = " 2026-11 ", Search = "orbit" }, CancellationToken.None);
        Assert.Single(list.Acceptances!.Items);
        Assert.Single(list.Missing);
        Assert.Equal(new[] { "2026-11" }, list.Versions);

        ExportPlatformTermsAcceptancesResponse export = await new ExportPlatformTermsAcceptancesUseCase(_kit.Administration(), _store).ExecuteAsync(
            _kit.Kit.Staff(PlatformPermissions.LegalView), new ExportPlatformTermsAcceptancesRequest { Source = PlatformTermsAcceptanceSource.Registration }, CancellationToken.None);
        Assert.Single(export.Rows);
        Assert.Contains(_kit.Kit.Tenants.Store.AuditEntries, entry => entry.ActionCode == "platform.legal.acceptances_exported");
    }

    [Fact]
    public async Task Catalogue_ShowsReviewStates_AndAReviewNeedsTheRightAndTheCurrentWording()
    {
        PlatformEmailEntry quote = Email("email.customer.quote", "Your quote", 'a');
        PlatformEmailEntry receipt = Email("email.customer.receipt", "Your receipt", 'b');
        _store.Emails.AddRange(new[] { quote, receipt });
        _store.Reviews.Add(PlatformEmailReview.Record("operations", "email.customer.receipt", new string('0', 64), null, Guid.NewGuid(), _kit.Now.AddDays(-1)));
        PlatformAuthorizationContext legal = _kit.Kit.Staff(PlatformPermissions.ComplianceView, PlatformPermissions.ComplianceManage);

        GetPlatformEmailCatalogueResponse all = await new GetPlatformEmailCatalogueUseCase(_kit.Administration(), _store, _store).ExecuteAsync(legal, new GetPlatformEmailCatalogueRequest(), CancellationToken.None);
        Assert.True(all.CanReview);
        Assert.Equal(2, all.Rows.Count);
        Assert.True(Assert.Single(all.Rows, row => row.Email.Key == "email.customer.receipt").ChangedSinceReview);

        GetPlatformEmailCatalogueResponse viewer = await new GetPlatformEmailCatalogueUseCase(_kit.Administration(), _store, _store).ExecuteAsync(
            _kit.Kit.Staff(PlatformPermissions.ComplianceView), new GetPlatformEmailCatalogueRequest { State = "not_reviewed" }, CancellationToken.None);
        Assert.False(viewer.CanReview);
        Assert.Equal("email.customer.quote", Assert.Single(viewer.Rows).Email.Key);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => new ReviewPlatformEmailUseCase(_kit.Administration(), _store, _store).ExecuteAsync(
            _kit.Kit.Staff(PlatformPermissions.ComplianceView), new ReviewPlatformEmailRequest { App = "operations", Key = quote.Key, Fingerprint = quote.Fingerprint }, CancellationToken.None));

        ReviewPlatformEmailUseCase review = new(_kit.Administration(), _store, _store);
        Assert.Equal("platform.legal.email_unknown", (await review.ExecuteAsync(legal, new ReviewPlatformEmailRequest { App = "operations", Key = "email.none", Fingerprint = quote.Fingerprint },
            CancellationToken.None)).Error!.Code);
        Assert.Equal("platform.legal.email_changed", (await review.ExecuteAsync(legal, new ReviewPlatformEmailRequest { App = "operations", Key = quote.Key, Fingerprint = receipt.Fingerprint },
            CancellationToken.None)).Error!.Code);
        Assert.True((await review.ExecuteAsync(legal, new ReviewPlatformEmailRequest { App = "operations", Key = quote.Key, Fingerprint = quote.Fingerprint, Note = "Checked" },
            CancellationToken.None)).Succeeded);
        Assert.Contains(_kit.Kit.Tenants.Store.AuditEntries, entry => entry.ActionCode == "platform.compliance.email_reviewed");

        GetPlatformEmailCatalogueResponse after = await new GetPlatformEmailCatalogueUseCase(_kit.Administration(), _store, _store).ExecuteAsync(legal,
            new GetPlatformEmailCatalogueRequest { State = "reviewed" }, CancellationToken.None);
        Assert.Equal("email.customer.quote", Assert.Single(after.Rows).Email.Key);
    }

    [Fact]
    public async Task SignUpWithAnUnknownVersion_IsWrittenToTheAudit_NotSkippedSilently()
    {
        (PlatformTenant tenant, PlatformSubscription _) = _kit.Licensing.Tenant();
        PlatformTenantRegistration registration = PlatformTenantRegistration.Start(
            TenantTestKit.Company(), "Grace Hopper", Vixly.Shared.Kernel.ValueObjects.EmailAddress.Create("grace@orbit.example"), Vixly.Shared.Kernel.ValueObjects.PhoneNumber.Create("+1 514 555 0101"),
            Vixly.Shared.Kernel.Localization.LanguageCode.En, "America/Toronto", "orbit", new string('a', 64), true, "no-such-version", "p-1", "203.0.113.7", _kit.Now, "Mozilla/5.0");
        registration.MarkEmailVerified(tenant.Id, _kit.Now);
        _kit.Kit.Tenants.Tenants.Registrations.Add(registration);
        _kit.Kit.Tenants.Outbox().Write(PlatformMessageTypes.TenantStatusChanged, tenant.Id,
            new PlatformTenantStatusChanged(tenant.Id, tenant.TenantCode, PlatformTenantStatus.PendingActivation, PlatformTenantStatus.Active, null, _kit.Now));

        await new PlatformLegalRegistrationHandler(_kit.Administration()).HandleAsync(_kit.Kit.Tenants.Tenants.Outbox.Last(), CancellationToken.None);

        Assert.Empty(_kit.Store.Acceptances);
        Assert.Contains(_kit.Kit.Tenants.Store.AuditEntries, entry => entry.ActionCode == "platform.legal.registration_acceptance_missing" && entry.TargetId == tenant.Id);
        Assert.Equal("Mozilla/5.0", registration.ConsentUserAgent);
    }
}
