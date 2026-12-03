using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetMyOperationsCustomerTerms;

// =========================================================
// FILE: GetMyOperationsCustomerTermsUseCase.cs
//
// PURPOSE:
// The company's terms in effect, for the signed-in customer (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Open while new terms are due: the customer reads them here
// =========================================================
public sealed class GetMyOperationsCustomerTermsUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly IOperationsCustomerTermsGate _gate;

    public GetMyOperationsCustomerTermsUseCase(OperationsCustomerAccounts accounts, IOperationsCustomerTermsRepository terms, IOperationsCustomerTermsGate gate)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _gate = gate ?? throw new ArgumentNullException(nameof(gate));
    }

    public async Task<GetMyOperationsCustomerTermsResponse> ExecuteAsync(OperationsAuthorizationContext context, GetMyOperationsCustomerTermsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return GetMyOperationsCustomerTermsResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        if (await _terms.CurrentAsync(OperationsCustomerTermsKind.Terms, _accounts.UtcNow, cancellationToken) is not { } terms)
        {
            return GetMyOperationsCustomerTermsResponse.Failure(OperationsCustomerTermsErrors.NotFound);
        }

        return GetMyOperationsCustomerTermsResponse.Success(terms, (await _gate.StandingAsync(signedIn.Customer.Id, cancellationToken)).Due);
    }
}
