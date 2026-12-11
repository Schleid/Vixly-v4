using System.Text;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Domain.Legal;
using Vixly.Platform.Domain.Tenants;
using Vixly.Platform.Infrastructure.Persistence;
using Vixly.Platform.Infrastructure.Persistence.Queries;
using Vixly.Platform.Infrastructure.Persistence.Repositories;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Kernel.Paging;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Platform.Infrastructure.Tests;

// =========================================================
// FILE: PlatformComplianceDatabaseTests.cs
//
// PURPOSE:
// Proves the legal workspace queries against SQL Server (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - A company that signed up and is active with no acceptance shows as Missing until one is recorded
// - The acceptances list filters by version, source and company, and carries the proof
// - The latest review of an email wins; the Terms versions list marks the one in force
//
// IMPORTANT NOTES:
// - Needs VIXLY_TEST_SQL_SERVER; skipped otherwise
// - Shared database: each test uses its own labels
// =========================================================
public sealed class PlatformComplianceDatabaseTests : IClassFixture<PlatformDatabaseFixture>
{
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    private static readonly byte[] Pdf = Encoding.ASCII.GetBytes("%PDF-1.7\n% compliance test\n");

    private readonly PlatformDatabaseFixture _database;

    public PlatformComplianceDatabaseTests(PlatformDatabaseFixture database)
    {
        _database = database;
    }

    [SqlServerFact]
    public async Task MissingAcceptances_TheList_TheLatestReview_AndTheVersions()
    {
        Guid actor = _database.ActorUserId;
        string tag = Guid.NewGuid().ToString("N")[..8];
        PlatformTenant signedUp = NewTenant(actor, tag);
        PlatformTenantRegistration registration = PlatformTenantRegistration.Start(
            PlatformCompanyDetails.Create("Orbit Freight LLC", "Orbit " + tag, EmailAddress.Create("office@orbit.example"), PhoneNumber.Create("+1 305 555 0199"),
                PlatformPostalAddress.Create("1 Dock Road", null, "Miami", "FL", "33101", "US")),
            "Grace Hopper", EmailAddress.Create("grace@orbit.example"), PhoneNumber.Create("+1 305 555 0101"), LanguageCode.En, "America/New_York", "c-" + tag,
            new string('b', 64), true, "t-" + tag, "p-" + tag, "203.0.113.9", Now, "Mozilla/5.0 test");
        registration.MarkEmailVerified(signedUp.Id, Now);
        PlatformLegalDocument terms = PlatformLegalDocument.CreateDraft(PlatformLegalDocumentKind.Terms, "t-" + tag, actor, Now);
        PlatformLegalDocumentFile file = PlatformLegalDocumentFile.Create(terms.Id, "en", Pdf, "First", Now);

        await using (PlatformDbContext context = _database.NewContext())
        {
            context.Tenants.Add(signedUp);
            context.TenantRegistrations.Add(registration);
            new PlatformEmailReviewRepository(context).Add(PlatformEmailReview.Record("operations", "email.test." + tag, new string('1', 64), "first", actor, Now));
            new PlatformEmailReviewRepository(context).Add(PlatformEmailReview.Record("operations", "email.test." + tag, new string('2', 64), "second", actor, Now.AddMinutes(5)));
            Assert.True(await new PlatformUnitOfWork(context).SaveChangesAsync(CancellationToken.None));
        }

        await using (PlatformDbContext context = _database.NewContext())
        {
            PlatformComplianceQueries queries = new(context);
            PlatformMissingAcceptanceItem missing = Assert.Single(await queries.ListMissingAsync(500, CancellationToken.None), item => item.PlatformTenantId == signedUp.Id);
            Assert.Equal("t-" + tag, missing.RegistrationTermsVersion);
            Assert.True(await queries.CountMissingAsync(CancellationToken.None) >= 1);

            PlatformEmailReviewItem review = Assert.Single(await queries.LatestReviewsAsync(CancellationToken.None), item => item.EmailKey == "email.test." + tag);
            Assert.Equal(new string('2', 64), review.Fingerprint);
            Assert.Equal("second", review.Note);
            Assert.False(string.IsNullOrWhiteSpace(review.ReviewedByName));

            PlatformTenantRegistration storedRegistration = context.TenantRegistrations.Single(item => item.Id == registration.Id);
            Assert.Equal("Mozilla/5.0 test", storedRegistration.ConsentUserAgent);

            // Accepted while published, then superseded before saving, so other tests' published versions stay untouched.
            PlatformLegalDocument privacy = PlatformLegalDocument.CreateDraft(PlatformLegalDocumentKind.Privacy, "p-" + tag, actor, Now);
            PlatformLegalDocument dpa = PlatformLegalDocument.CreateDraft(PlatformLegalDocumentKind.DataProcessing, "d-" + tag, actor, Now);
            string[] languages = { "en", "fr", "es" };
            privacy.Publish(languages, Array.Empty<PlatformLegalDocumentKind>(), actor, Now);
            dpa.Publish(languages, Array.Empty<PlatformLegalDocumentKind>(), actor, Now);
            terms.SetParts(new[] { privacy, dpa }, Now);
            terms.Publish(languages, Array.Empty<PlatformLegalDocumentKind>(), actor, Now);
            PlatformLegalRepository legal = new(context);
            legal.AddAcceptance(PlatformTenantTermsAcceptance.AtRegistration(signedUp.Id, terms, file, registration.Id, "Grace Hopper", "203.0.113.9", Now, Now,
                storedRegistration.ConsentUserAgent));

            foreach (PlatformLegalDocument document in new[] { privacy, dpa, terms })
            {
                document.Supersede(Now);
                legal.AddDocument(document);
            }

            legal.AddFile(file);
            Assert.True(await new PlatformUnitOfWork(context).SaveChangesAsync(CancellationToken.None));
        }

        await using (PlatformDbContext context = _database.NewContext())
        {
            PlatformComplianceQueries queries = new(context);
            Assert.DoesNotContain(await queries.ListMissingAsync(500, CancellationToken.None), item => item.PlatformTenantId == signedUp.Id);

            PagedResult<PlatformAcceptanceRow> page = await queries.ListAcceptancesAsync(new PlatformAcceptanceFilter("t-" + tag, PlatformTermsAcceptanceSource.Registration, signedUp.TenantCode),
                PagedRequest.Create(1, 25), CancellationToken.None);
            PlatformAcceptanceRow row = Assert.Single(page.Items);
            Assert.Equal((terms.Id, "en", "Grace Hopper", "203.0.113.9", "Mozilla/5.0 test", file.Sha256), (row.DocumentId, row.Language, row.ActorName, row.ClientIp, row.UserAgent, row.Sha256));
            Assert.Empty((await queries.ListAcceptancesAsync(new PlatformAcceptanceFilter("t-" + tag, PlatformTermsAcceptanceSource.StaffRecord, null), PagedRequest.Create(1, 25),
                CancellationToken.None)).Items);
            Assert.Single(await queries.ExportAcceptancesAsync(new PlatformAcceptanceFilter(null, null, signedUp.TenantCode), 100, CancellationToken.None));
            Assert.Contains("t-" + tag, await queries.ListAcceptedVersionsAsync(CancellationToken.None));
            Assert.False(Assert.Single(await queries.ListTermsVersionsAsync(CancellationToken.None), item => item.DocumentId == terms.Id).Current);
        }
    }

    private static PlatformTenant NewTenant(Guid actor, string tag)
    {
        PlatformTenant tenant = PlatformTenant.CreateByStaff(
            "TEN-" + tag[..6].ToUpperInvariant(),
            "cmp-" + tag,
            PlatformCompanyDetails.Create("Orbit Freight LLC", "Orbit " + tag, EmailAddress.Create("office@orbit.example"), PhoneNumber.Create("+1 305 555 0199"),
                PlatformPostalAddress.Create("1 Dock Road", null, "Miami", "FL", "33101", "US")),
            PlatformTenantContactDetails.Create(PlatformTenantContactRole.Owner, "Ada Byron", EmailAddress.Create("owner@orbit.example"), null),
            LanguageCode.En,
            "America/New_York",
            actor,
            Now.AddDays(-1)).Tenant;
        tenant.Activate(actor, Now.AddDays(-1));
        return tenant;
    }
}
