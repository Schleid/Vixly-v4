using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsList;

// =========================================================
// FILE: GetOperationsCustomerTermsListUseCase.cs
//
// PURPOSE:
// Lists the company's terms and privacy notice versions (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.customer_terms.manage, company-wide only; hidden from everyone else as well as refused
// =========================================================
public sealed class GetOperationsCustomerTermsListUseCase
{
    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly IOperationsSettingsRepository _settings;

    private readonly TimeProvider _timeProvider;

    public GetOperationsCustomerTermsListUseCase(OperationsOwnerCheck owner, IOperationsCustomerTermsRepository terms, IOperationsSettingsRepository settings, TimeProvider timeProvider)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<GetOperationsCustomerTermsListResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsCustomerTermsListRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return GetOperationsCustomerTermsListResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(OperationsPermissions.CustomerTermsManage))
        {
            return GetOperationsCustomerTermsListResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        IReadOnlyList<OperationsCustomerTermsDocument> all = await _terms.ListAsync(cancellationToken);
        IReadOnlyDictionary<Guid, int> accepted = await _terms.CountAcceptancesAsync(cancellationToken);
        List<OperationsCustomerTermsRow> rows = all
            .Select(item => new OperationsCustomerTermsRow(item.Id, item.Kind, item.Version, OperationsCustomerTermsStates.Of(item, all, utcNow), item.NeedsAcceptance, item.EffectiveUtc, item.PublishedUtc,
                accepted.GetValueOrDefault(item.Id)))
            .ToList();
        return GetOperationsCustomerTermsListResponse.Success(rows, (await _settings.FindAsync(cancellationToken))?.TimeZone);
    }
}
