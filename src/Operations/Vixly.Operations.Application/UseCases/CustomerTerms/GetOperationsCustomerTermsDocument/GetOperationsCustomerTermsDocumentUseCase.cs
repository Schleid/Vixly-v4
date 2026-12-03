using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsDocument;

// =========================================================
// FILE: GetOperationsCustomerTermsDocumentUseCase.cs
//
// PURPOSE:
// Shows one version of the company's terms or privacy notice (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.customer_terms.manage, company-wide only; hidden from everyone else as well as refused
// =========================================================
public sealed class GetOperationsCustomerTermsDocumentUseCase
{
    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly IOperationsSettingsRepository _settings;

    private readonly TimeProvider _timeProvider;

    public GetOperationsCustomerTermsDocumentUseCase(OperationsOwnerCheck owner, IOperationsCustomerTermsRepository terms, IOperationsSettingsRepository settings, TimeProvider timeProvider)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<GetOperationsCustomerTermsDocumentResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsCustomerTermsDocumentRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return GetOperationsCustomerTermsDocumentResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(OperationsPermissions.CustomerTermsManage))
        {
            return GetOperationsCustomerTermsDocumentResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        IReadOnlyList<OperationsCustomerTermsDocument> all = await _terms.ListAsync(cancellationToken);

        if (all.FirstOrDefault(item => item.Id == request.DocumentId) is not { } document)
        {
            return GetOperationsCustomerTermsDocumentResponse.Failure(OperationsCustomerTermsErrors.NotFound);
        }

        IReadOnlyDictionary<Guid, int> accepted = await _terms.CountAcceptancesAsync(cancellationToken);
        int customers = document.IsDraft && document.NeedsAcceptance ? await _terms.CountActiveCustomersAsync(cancellationToken) : 0;
        return GetOperationsCustomerTermsDocumentResponse.Success(document, OperationsCustomerTermsStates.Of(document, all, _timeProvider.GetUtcNow()), accepted.GetValueOrDefault(document.Id), customers,
            (await _settings.FindAsync(cancellationToken))?.TimeZone);
    }
}
