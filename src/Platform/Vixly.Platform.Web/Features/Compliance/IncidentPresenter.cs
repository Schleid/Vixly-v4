using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.Compliance.AddPlatformIncidentCompany;
using Vixly.Platform.Application.UseCases.Compliance.AddPlatformIncidentEntry;
using Vixly.Platform.Application.UseCases.Compliance.GetPlatformIncident;
using Vixly.Platform.Application.UseCases.Compliance.NotifyPlatformIncidentCompanies;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Compliance;

// =========================================================
// FILE: IncidentPresenter.cs
//
// PURPOSE:
// Behaviour of one incident (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Load the incident, the companies and the record
// - Add a line, add a company, tell the companies not yet told
//
// IMPORTANT NOTES:
// - Telling the companies asks for the second factor
// =========================================================
public sealed class IncidentPresenter : CompliancePresenter<IncidentState>
{
    private readonly GetPlatformIncidentUseCase _get;

    private readonly AddPlatformIncidentEntryUseCase _entry;

    private readonly AddPlatformIncidentCompanyUseCase _company;

    private readonly NotifyPlatformIncidentCompaniesUseCase _notify;

    private Guid _incidentId;

    public IncidentPresenter(GetPlatformIncidentUseCase get, AddPlatformIncidentEntryUseCase entry, AddPlatformIncidentCompanyUseCase company,
        NotifyPlatformIncidentCompaniesUseCase notify, PlatformUseCaseScope scope, ILogger<IncidentPresenter> logger)
        : base(scope, IncidentState.Initial, logger)
    {
        _get = get ?? throw new ArgumentNullException(nameof(get));
        _entry = entry ?? throw new ArgumentNullException(nameof(entry));
        _company = company ?? throw new ArgumentNullException(nameof(company));
        _notify = notify ?? throw new ArgumentNullException(nameof(notify));
    }

    public async Task LoadAsync(Guid incidentId)
    {
        _incidentId = incidentId;
        GetPlatformIncidentResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _get.ExecuteAsync(context, new GetPlatformIncidentRequest { IncidentId = incidentId }, cancellationToken);
            return response.Error;
        });

        SetState(error is null && response is not null
            ? State with { Incident = response.Incident, Companies = response.Companies, Entries = response.Entries, CanManage = response.CanManage, Loaded = true }
            : State with { Loaded = true, Error = error });
    }

    public Task<bool> AddAsync(AddPlatformIncidentEntryRequest request) =>
        ActAsync(async (context, cancellationToken) => (await _entry.ExecuteAsync(context, request, cancellationToken)).Error, "ui.compliance.line_added");

    public Task<bool> AddCompanyAsync(string? tenantCode) =>
        ActAsync(async (context, cancellationToken) => (await _company.ExecuteAsync(context, new AddPlatformIncidentCompanyRequest { IncidentId = _incidentId, TenantCode = tenantCode },
            cancellationToken)).Error, "ui.compliance.company_added");

    public Task<bool> NotifyAsync(string? text) =>
        ActAsync(async (context, cancellationToken) => (await _notify.ExecuteAsync(context, new NotifyPlatformIncidentCompaniesRequest { IncidentId = _incidentId, Text = text },
            cancellationToken)).Error, "ui.compliance.companies_notified");

    protected override Task ReloadAsync() => LoadAsync(_incidentId);
}
