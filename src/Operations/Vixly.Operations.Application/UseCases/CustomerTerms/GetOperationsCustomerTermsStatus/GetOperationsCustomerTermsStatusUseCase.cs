using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsStatus;

// =========================================================
// FILE: GetOperationsCustomerTermsStatusUseCase.cs
//
// PURPOSE:
// A customer's acceptance of the company's terms, for staff (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Those who serve the counter or look after customers
// =========================================================
public sealed class GetOperationsCustomerTermsStatusUseCase
{
    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly IOperationsCustomerRepository _customers;

    private readonly TimeProvider _timeProvider;

    public GetOperationsCustomerTermsStatusUseCase(OperationsOwnerCheck owner, IOperationsCustomerTermsRepository terms, IOperationsCustomerRepository customers, TimeProvider timeProvider)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<GetOperationsCustomerTermsStatusResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsCustomerTermsStatusRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return GetOperationsCustomerTermsStatusResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!OperationsCustomerTermsReaders.May(access))
        {
            return GetOperationsCustomerTermsStatusResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (await _customers.GetAsync(request.CustomerId, cancellationToken) is null)
        {
            return GetOperationsCustomerTermsStatusResponse.Failure(OperationsCustomerTermsErrors.NotFound);
        }

        OperationsCustomerTermsDocument? current = await _terms.CurrentAsync(OperationsCustomerTermsKind.Terms, _timeProvider.GetUtcNow(), cancellationToken);
        IReadOnlyList<OperationsCustomerTermsAcceptance> history = await _terms.ListForCustomerAsync(request.CustomerId, cancellationToken);
        OperationsCustomerTermsDocument? asked = current is { NeedsAcceptance: true } ? current : null;
        return GetOperationsCustomerTermsStatusResponse.Success(new OperationsCustomerTermsView(request.CustomerId, asked,
            asked is null ? null : history.FirstOrDefault(item => item.DocumentId == asked.Id), history));
    }
}
