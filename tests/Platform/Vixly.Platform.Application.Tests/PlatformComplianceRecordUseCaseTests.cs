using System.Text;
using Vixly.Platform.Application.Messaging;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Tests.Fakes;
using Vixly.Platform.Application.UseCases.Compliance;
using Vixly.Platform.Application.UseCases.Compliance.AddPlatformDataRequestStep;
using Vixly.Platform.Application.UseCases.Compliance.AddPlatformIncidentCompany;
using Vixly.Platform.Application.UseCases.Compliance.AddPlatformIncidentEntry;
using Vixly.Platform.Application.UseCases.Compliance.AddPlatformServiceProvider;
using Vixly.Platform.Application.UseCases.Compliance.GetPlatformComplianceFile;
using Vixly.Platform.Application.UseCases.Compliance.LogPlatformDataRequest;
using Vixly.Platform.Application.UseCases.Compliance.NotifyPlatformIncidentCompanies;
using Vixly.Platform.Application.UseCases.Compliance.OpenPlatformIncident;
using Vixly.Platform.Application.UseCases.Compliance.RecordPlatformProviderObjection;
using Vixly.Platform.Application.UseCases.Compliance.UpdatePlatformComplianceSettings;
using Vixly.Platform.Domain.Compliance;
using Vixly.Platform.Domain.Messaging;

namespace Vixly.Platform.Application.Tests;

// =========================================================
// FILE: PlatformComplianceRecordUseCaseTests.cs
//
// PURPOSE:
// Proves the service providers, data requests, incidents and legal periods over fakes (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Viewing is not enough to change; a new provider of company data tells every active company
// - A data request uses the answer period; forwarding a company's request emails its owner
// - An incident keeps the periods; telling the companies writes one notice each, once
// - The legal periods are saved within bounds
//
// IMPORTANT NOTES:
// - Tests assert codes and states, never text (L-1)
// =========================================================
public sealed class PlatformComplianceRecordUseCaseTests
{
    private readonly LegalTestKit _kit = new();

    private readonly FakeComplianceRecords _records = new();

    private PlatformComplianceAdministration Compliance() => new(_kit.Administration(), _records, _records, _kit.Kit.Tenants.Outbox());

    private PlatformAuthorizationContext? _legal;

    // One signed-in legal user per test: the fake session tokens run out when signing in again and again at the same time.
    private PlatformAuthorizationContext Legal() => _legal ??= _kit.Kit.Staff(PlatformPermissions.ComplianceView, PlatformPermissions.ComplianceManage);

    private DateOnly Today => DateOnly.FromDateTime(_kit.Now.UtcDateTime);

    private int Notices(string kind) => _kit.Kit.Tenants.Tenants.Outbox.Count(message => message.Type == PlatformMessageTypes.ComplianceNotice
        && PlatformOutboxWriter.Read<PlatformComplianceNotice>(message).Kind == kind);

    [Fact]
    public async Task NewProviderOfCompanyData_TellsEveryActiveCompany_AndObjectionsAreRecorded()
    {
        _records.Tenants.AddRange(new[] { new PlatformComplianceTenant(Guid.NewGuid(), "Orbit", "TEN-1"), new PlatformComplianceTenant(Guid.NewGuid(), "Comet", "TEN-2") });
        AddPlatformServiceProviderRequest request = new()
        {
            Name = "Mailer", Purpose = "Sends email", DataReceived = "Email addresses", Country = "US", ProcessesCompanyData = true, StartsOn = Today.AddDays(31)
        };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => new AddPlatformServiceProviderUseCase(Compliance()).ExecuteAsync(
            _kit.Kit.Staff(PlatformPermissions.ComplianceView), request, CancellationToken.None));

        AddPlatformServiceProviderResponse added = await new AddPlatformServiceProviderUseCase(Compliance()).ExecuteAsync(Legal(), request, CancellationToken.None);
        Assert.True(added.Succeeded, added.Error?.Code);
        Assert.Equal(2, added.CompaniesTold);
        Assert.Equal(2, Notices(PlatformComplianceNotice.ProviderChange));
        Assert.NotNull(Assert.Single(_records.Providers).NoticeSentUtc);

        Assert.Equal("platform.compliance.notice_too_short", (await new AddPlatformServiceProviderUseCase(Compliance()).ExecuteAsync(Legal(),
            new AddPlatformServiceProviderRequest { Name = "Soon", Purpose = "x", Country = "US", ProcessesCompanyData = true, StartsOn = Today.AddDays(5) }, CancellationToken.None)).Error!.Code);

        RecordPlatformProviderObjectionUseCase objection = new(Compliance());
        Assert.Equal("platform.compliance.company_required", (await objection.ExecuteAsync(Legal(),
            new RecordPlatformProviderObjectionRequest { ProviderId = added.ProviderId, TenantCode = "NOPE", Note = "No" }, CancellationToken.None)).Error!.Code);
        Assert.True((await objection.ExecuteAsync(Legal(), new RecordPlatformProviderObjectionRequest { ProviderId = added.ProviderId, TenantCode = "ten-1", Note = "We object" },
            CancellationToken.None)).Succeeded);
        Assert.Single(_records.Objections);
    }

    [Fact]
    public async Task DataRequest_UsesTheAnswerPeriod_AndForwardingEmailsTheCompany()
    {
        PlatformComplianceTenant orbit = new(Guid.NewGuid(), "Orbit", "TEN-1");
        _records.Tenants.Add(orbit);
        Assert.True((await new UpdatePlatformComplianceSettingsUseCase(Compliance()).ExecuteAsync(Legal(),
            new UpdatePlatformComplianceSettingsRequest { ProviderNoticeDays = 30, DataRequestDays = 20, IncidentCompanyHours = 48, IncidentAuthorityDays = 30 }, CancellationToken.None)).Succeeded);

        LogPlatformDataRequestResponse logged = await new LogPlatformDataRequestUseCase(Compliance()).ExecuteAsync(Legal(), new LogPlatformDataRequestRequest
        {
            ReceivedOn = Today, RequesterName = "Ada", Kind = PlatformDataRequestKind.See, TenantCode = "TEN-1", Details = "What do you hold about me?"
        }, CancellationToken.None);
        Assert.True(logged.Succeeded, logged.Error?.Code);
        Assert.Equal(Today.AddDays(20), Assert.Single(_records.Requests).DueOn);

        AddPlatformDataRequestStepUseCase step = new(Compliance());
        Assert.Equal("platform.compliance.step_invalid", (await step.ExecuteAsync(Legal(), new AddPlatformDataRequestStepRequest
        {
            RequestId = logged.RequestId, Kind = PlatformComplianceEntryKind.Decision, Text = "x"
        }, CancellationToken.None)).Error!.Code);
        Assert.True((await step.ExecuteAsync(Legal(), new AddPlatformDataRequestStepRequest
        {
            RequestId = logged.RequestId, Kind = PlatformComplianceEntryKind.Forwarded, Text = "Sent to the owner", FileName = "letter.pdf", FileContentType = "application/pdf",
            FileContent = Encoding.ASCII.GetBytes("%PDF-1.7 letter")
        }, CancellationToken.None)).Succeeded);
        Assert.Equal(PlatformDataRequestStatus.Forwarded, _records.Requests[0].Status);
        Assert.Equal(1, Notices(PlatformComplianceNotice.RequestForwarded));

        Guid entry = Assert.Single(_records.Entries).Id;
        Assert.Equal("letter.pdf", (await new GetPlatformComplianceFileUseCase(Compliance()).ExecuteAsync(_kit.Kit.Staff(PlatformPermissions.ComplianceView),
            new GetPlatformComplianceFileRequest { EntryId = entry }, CancellationToken.None)).File!.Name);
    }

    [Fact]
    public async Task Incident_KeepsThePeriods_AndTellsEachCompanyOnce()
    {
        PlatformComplianceTenant orbit = new(Guid.NewGuid(), "Orbit", "TEN-1");
        _records.Tenants.Add(orbit);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => new OpenPlatformIncidentUseCase(Compliance()).ExecuteAsync(_kit.Kit.Staff(PlatformPermissions.ComplianceView),
            new OpenPlatformIncidentRequest { FoundUtc = _kit.Now, Title = "x", WhatHappened = "y" }, CancellationToken.None));
        OpenPlatformIncidentResponse opened = await new OpenPlatformIncidentUseCase(Compliance()).ExecuteAsync(Legal(),
            new OpenPlatformIncidentRequest { FoundUtc = _kit.Now.AddHours(-1), Title = "Leaked key", WhatHappened = "A key was shared" }, CancellationToken.None);
        Assert.True(opened.Succeeded, opened.Error?.Code);
        Assert.Equal(_kit.Now.AddHours(71), _records.Incidents[0].TellCompaniesByUtc);

        NotifyPlatformIncidentCompaniesUseCase notify = new(Compliance());
        Assert.Equal("platform.compliance.nobody_to_notify", (await notify.ExecuteAsync(Legal(), new NotifyPlatformIncidentCompaniesRequest { IncidentId = opened.IncidentId, Text = "Hello" },
            CancellationToken.None)).Error!.Code);
        Assert.True((await new AddPlatformIncidentCompanyUseCase(Compliance()).ExecuteAsync(Legal(), new AddPlatformIncidentCompanyRequest { IncidentId = opened.IncidentId, TenantCode = "TEN-1" },
            CancellationToken.None)).Succeeded);
        Assert.Equal("platform.compliance.company_already_listed", (await new AddPlatformIncidentCompanyUseCase(Compliance()).ExecuteAsync(Legal(),
            new AddPlatformIncidentCompanyRequest { IncidentId = opened.IncidentId, TenantCode = "TEN-1" }, CancellationToken.None)).Error!.Code);
        Assert.Equal(1, (await notify.ExecuteAsync(Legal(), new NotifyPlatformIncidentCompaniesRequest { IncidentId = opened.IncidentId, Text = "We found a problem." },
            CancellationToken.None)).Told);
        Assert.Equal(1, Notices(PlatformComplianceNotice.IncidentNotice));
        Assert.Equal("platform.compliance.nobody_to_notify", (await notify.ExecuteAsync(Legal(), new NotifyPlatformIncidentCompaniesRequest { IncidentId = opened.IncidentId, Text = "Again" },
            CancellationToken.None)).Error!.Code);

        AddPlatformIncidentEntryUseCase entry = new(Compliance());
        Assert.True((await entry.ExecuteAsync(Legal(), new AddPlatformIncidentEntryRequest { IncidentId = opened.IncidentId, Kind = PlatformComplianceEntryKind.Closed, Text = "Fixed" },
            CancellationToken.None)).Succeeded);
        Assert.Equal("platform.compliance.closed", (await entry.ExecuteAsync(Legal(), new AddPlatformIncidentEntryRequest
        {
            IncidentId = opened.IncidentId, Kind = PlatformComplianceEntryKind.Note, Text = "Late note"
        }, CancellationToken.None)).Error!.Code);
    }
}
