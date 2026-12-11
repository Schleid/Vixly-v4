using System.Text;
using Vixly.Platform.Domain.Compliance;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Domain.Tests;

// =========================================================
// FILE: PlatformComplianceDomainTests.cs
//
// PURPOSE:
// Proves the rules of the service providers, data requests, incidents and legal periods (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - A new provider of company data starts after the notice period; one already in use may start any day; ending keeps it
// - A data request gets its deadline and moves through its steps; a file must be a real PDF, PNG or JPEG
// - An incident keeps its deadlines; a closed one refuses changes until reopened; a company is told once
// - The legal periods stay within their bounds
//
// IMPORTANT NOTES:
// - Tests assert codes, never text (L-1)
// =========================================================
public sealed class PlatformComplianceDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    private static readonly DateOnly Today = new(2026, 12, 3);

    private static readonly Guid User = Guid.NewGuid();

    private static string Code(Action action) => Assert.Throws<DomainException>(action).Error.Code;

    [Fact]
    public void Provider_OfCompanyData_StartsAfterTheNotice_AndIsEndedNotDeleted()
    {
        Assert.Equal("platform.compliance.notice_too_short", Code(() =>
            PlatformServiceProvider.Add("Mailer", "Sends email", "Addresses", "US", PlatformProviderAccount.Vixly, null, true, Today.AddDays(29), false, 30, User, Now)));
        Assert.Equal("platform.compliance.country_invalid", Code(() =>
            PlatformServiceProvider.Add("Mailer", "Sends email", null, "USA", PlatformProviderAccount.Vixly, null, true, Today.AddDays(40), false, 30, User, Now)));
        Assert.Equal("platform.compliance.link_invalid", Code(() =>
            PlatformServiceProvider.Add("Mailer", "Sends email", null, "US", PlatformProviderAccount.Vixly, "ftp://x", true, Today.AddDays(40), false, 30, User, Now)));

        PlatformServiceProvider existing = PlatformServiceProvider.Add("Host", "Hosting", "All company data", "us", PlatformProviderAccount.Vixly, "https://example.com/dpa", true,
            Today.AddYears(-1), true, 30, User, Now);
        Assert.Equal("US", existing.Country);
        Assert.True(existing.InEffect(Today));

        Assert.Equal("platform.compliance.end_date_invalid", Code(() => existing.End(Today.AddDays(-1), Now)));
        existing.End(Today.AddDays(10), Now);
        Assert.False(existing.InEffect(Today.AddDays(10)));
        Assert.Equal("platform.compliance.already_ended", Code(() => existing.End(Today.AddDays(20), Now)));

        PlatformServiceProvider later = PlatformServiceProvider.Add("Maps", "Map tiles", null, "DE", PlatformProviderAccount.Vixly, null, false, Today, false, 30, User, Now);
        Assert.False(later.ProcessesCompanyData);
    }

    [Fact]
    public void DataRequest_GetsItsDeadline_AndMovesThroughItsSteps()
    {
        Assert.Equal("platform.compliance.found_in_future", Code(() =>
            PlatformDataRequest.Log(Today.AddDays(1), "Ada", null, PlatformDataRequestChannel.Email, PlatformDataRequestKind.See, null, "Copy please", 30, User, Now)));

        PlatformDataRequest own = PlatformDataRequest.Log(Today, "Ada", "ada@example.com", PlatformDataRequestChannel.Email, PlatformDataRequestKind.Delete, null, "Delete me", 30, User, Now);
        Assert.Equal(Today.AddDays(30), own.DueOn);
        Assert.True(own.Overdue(Today.AddDays(31)));
        Assert.Equal("platform.compliance.step_invalid", Code(() => own.Step(PlatformComplianceEntryKind.Forwarded, Now)));
        own.Step(PlatformComplianceEntryKind.Answered, Now);
        Assert.False(own.Overdue(Today.AddDays(31)));
        own.Step(PlatformComplianceEntryKind.Closed, Now);
        Assert.Equal("platform.compliance.step_invalid", Code(() => own.Step(PlatformComplianceEntryKind.Closed, Now)));
        own.Step(PlatformComplianceEntryKind.Reopened, Now);
        Assert.Equal(PlatformDataRequestStatus.Open, own.Status);

        PlatformDataRequest company = PlatformDataRequest.Log(Today, "Bob", null, PlatformDataRequestChannel.Letter, PlatformDataRequestKind.See, Guid.NewGuid(), "What do you hold?", 30, User, Now);
        company.Step(PlatformComplianceEntryKind.Forwarded, Now);
        Assert.Equal(PlatformDataRequestStatus.Forwarded, company.Status);
    }

    [Fact]
    public void Entry_File_MustBeARealPdfPngOrJpeg()
    {
        Guid record = Guid.NewGuid();
        byte[] pdf = Encoding.ASCII.GetBytes("%PDF-1.7 test");

        PlatformComplianceEntry entry = PlatformComplianceEntry.Write(PlatformComplianceRecordKind.Incident, record, PlatformComplianceEntryKind.Evidence, "Log export", User, Now,
            "log.pdf", "application/pdf", pdf);
        Assert.Equal("log.pdf", entry.FileName);
        Assert.Equal("platform.compliance.file_invalid", Code(() => PlatformComplianceEntry.Write(PlatformComplianceRecordKind.Incident, record, PlatformComplianceEntryKind.Evidence,
            "No file", User, Now)));
        Assert.Equal("platform.compliance.file_invalid", Code(() => PlatformComplianceEntry.Write(PlatformComplianceRecordKind.Incident, record, PlatformComplianceEntryKind.Note,
            "Fake", User, Now, "x.pdf", "application/pdf", Encoding.ASCII.GetBytes("<html>"))));
        Assert.Equal("platform.compliance.note_required", Code(() => PlatformComplianceEntry.Write(PlatformComplianceRecordKind.DataRequest, record, PlatformComplianceEntryKind.Note,
            " ", User, Now)));
    }

    [Fact]
    public void Incident_KeepsItsDeadlines_AndAClosedOneRefusesChanges()
    {
        PlatformIncident incident = PlatformIncident.Open(Now.AddHours(-2), "Leaked key", "A key was shared", "Customer names", 72, 30, User, Now);
        Assert.Equal(Now.AddHours(70), incident.TellCompaniesByUtc);
        Assert.Equal(Now.AddHours(-2).AddDays(30), incident.TellAuthoritiesByUtc);
        Assert.Equal("platform.compliance.found_in_future", Code(() => PlatformIncident.Open(Now.AddHours(1), "x", "y", null, 72, 30, User, Now)));

        incident.Close(Now);
        Assert.Equal("platform.compliance.closed", Code(() => incident.EnsureOpen()));
        incident.Reopen(Now);
        incident.EnsureOpen();

        PlatformIncidentCompany company = PlatformIncidentCompany.Add(incident.Id, Guid.NewGuid(), Now);
        company.Notified("We found...", Now);
        company.Notified("Second text", Now.AddHours(1));
        Assert.Equal("We found...", company.NoticeText);
        Assert.Equal(Now, company.NotifiedUtc);
    }

    [Fact]
    public void Settings_StayWithinTheirBounds()
    {
        PlatformComplianceSettings settings = PlatformComplianceSettings.Defaults(Now);
        Assert.Equal((30, 30, 72, 30), (settings.ProviderNoticeDays, settings.DataRequestDays, settings.IncidentCompanyHours, settings.IncidentAuthorityDays));
        Assert.Equal("platform.compliance.period_invalid", Code(() => settings.Change(29, 30, 72, 30, Now)));
        settings.Change(45, 20, 48, 60, Now);
        Assert.Equal(48, settings.IncidentCompanyHours);
    }
}
