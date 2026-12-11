using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;

namespace Vixly.Platform.Application.UseCases.Compliance.GetPublicServiceProviders;

// =========================================================
// FILE: GetPublicServiceProvidersUseCase.cs
//
// PURPOSE:
// Lists the service providers handling company data today, for the public legal page (owner, 2026-12-03, DPA §6).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Public: no permission; only names, purposes, countries and start dates
// =========================================================
public sealed class GetPublicServiceProvidersUseCase
{
    private readonly IPlatformComplianceRecords _records;

    private readonly TimeProvider _clock;

    public GetPublicServiceProvidersUseCase(IPlatformComplianceRecords records, TimeProvider clock)
    {
        _records = records ?? throw new ArgumentNullException(nameof(records));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    public async Task<GetPublicServiceProvidersResponse> ExecuteAsync(
        PlatformAnonymousAuthorizationContext context,
        GetPublicServiceProvidersRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        IReadOnlyList<PlatformPublicProviderItem> providers = await _records.ListPublicProvidersAsync(DateOnly.FromDateTime(_clock.GetUtcNow().UtcDateTime), cancellationToken);
        return GetPublicServiceProvidersResponse.Success(providers.Take(Math.Clamp(request.Take, 1, 500)).ToArray());
    }
}
