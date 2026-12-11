using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Legal;

namespace Vixly.Platform.Application.UseCases.Legal.ExportPlatformTermsAcceptances;

// =========================================================
// FILE: ExportPlatformTermsAcceptancesUseCase.cs
//
// PURPOSE:
// Gives every acceptance matching the filters, for the CSV export (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - At most MaxRows rows; the export is recorded in the audit
// =========================================================
public sealed class ExportPlatformTermsAcceptancesUseCase
{
    public const int MaxRows = 20000;

    private readonly PlatformLegalAdministration _legal;

    private readonly IPlatformComplianceQueries _queries;

    public ExportPlatformTermsAcceptancesUseCase(PlatformLegalAdministration legal, IPlatformComplianceQueries queries)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
        _queries = queries ?? throw new ArgumentNullException(nameof(queries));
    }

    public async Task<ExportPlatformTermsAcceptancesResponse> ExecuteAsync(
        PlatformAuthorizationContext context,
        ExportPlatformTermsAcceptancesRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _legal.AuthorizeAsync(context, PlatformPermissions.LegalView, requireStepUp: false, cancellationToken) is { } refused)
        {
            return ExportPlatformTermsAcceptancesResponse.Failure(refused);
        }

        PlatformAcceptanceFilter filter = PlatformAcceptanceFilters.From(request.Version, request.Source, request.Search);
        IReadOnlyList<PlatformAcceptanceRow> rows = await _queries.ExportAcceptancesAsync(filter, MaxRows, cancellationToken);

        // The file holds names and IP addresses: who took it is recorded.
        _legal.Audit(context.PlatformUserId, "platform.legal.acceptances_exported", PlatformPermissions.LegalView, nameof(PlatformTenantTermsAcceptance), null,
            new { count = rows.Count, version = filter.Version, source = filter.Source?.ToString(), search = filter.Search });
        await _legal.SaveAsync(cancellationToken);

        return ExportPlatformTermsAcceptancesResponse.Success(rows);
    }
}
