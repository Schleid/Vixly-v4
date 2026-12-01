using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.ListOperationsCustomerTermsAcceptances;

// =========================================================
// FILE: ListOperationsCustomerTermsAcceptancesUseCase.cs
//
// PURPOSE:
// Settings → Terms and privacy → Acceptances: who accepted which version, when, how, from which address and browser (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.customer_terms.manage, company-wide only; hidden from everyone else as well as refused (withheld without the customer portal)
// - 50 a page, newest first; the versions offered in the filter are the published terms of service
// =========================================================
public sealed class ListOperationsCustomerTermsAcceptancesUseCase
{
    public const int PageSize = 50;

    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly IOperationsSettingsRepository _settings;

    private readonly TimeProvider _timeProvider;

    public ListOperationsCustomerTermsAcceptancesUseCase(OperationsOwnerCheck owner, IOperationsCustomerTermsRepository terms, IOperationsSettingsRepository settings, TimeProvider timeProvider)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<ListOperationsCustomerTermsAcceptancesResponse> ExecuteAsync(OperationsAuthorizationContext context, ListOperationsCustomerTermsAcceptancesRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return ListOperationsCustomerTermsAcceptancesResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(OperationsPermissions.CustomerTermsManage))
        {
            return ListOperationsCustomerTermsAcceptancesResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        IReadOnlyList<OperationsCustomerTermsDocument> all = await _terms.ListAsync(cancellationToken);
        List<OperationsCustomerTermsRow> versions = all
            .Where(item => item.Kind == OperationsCustomerTermsKind.Terms && !item.IsDraft)
            .OrderByDescending(item => item.EffectiveUtc)
            .Select(item => new OperationsCustomerTermsRow(item.Id, item.Kind, item.Version, OperationsCustomerTermsStates.Of(item, all, utcNow), item.NeedsAcceptance, item.EffectiveUtc,
                item.PublishedUtc, 0))
            .ToList();
        int page = Math.Clamp(request.Page, 1, 100_000);
        (IReadOnlyList<OperationsCustomerTermsAcceptanceLine> lines, int total) = await _terms.ListAcceptancesAsync(new OperationsCustomerTermsAcceptanceFilter(request.DocumentId, request.Search),
            (page - 1) * PageSize, PageSize, cancellationToken);
        return ListOperationsCustomerTermsAcceptancesResponse.Success(lines, total, page, versions, (await _settings.FindAsync(cancellationToken))?.TimeZone);
    }
}
