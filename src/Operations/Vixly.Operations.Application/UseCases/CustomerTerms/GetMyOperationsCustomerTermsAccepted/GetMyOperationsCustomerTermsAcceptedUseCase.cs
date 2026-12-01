using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetMyOperationsCustomerTermsAccepted;

// =========================================================
// FILE: GetMyOperationsCustomerTermsAcceptedUseCase.cs
//
// PURPOSE:
// The last version of the company’s terms the signed-in customer accepted, to read again from their profile (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The customer’s own acceptance only; not found when they accepted none
// =========================================================
public sealed class GetMyOperationsCustomerTermsAcceptedUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsCustomerTermsRepository _terms;

    public GetMyOperationsCustomerTermsAcceptedUseCase(OperationsCustomerAccounts accounts, IOperationsCustomerTermsRepository terms)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
    }

    public async Task<GetMyOperationsCustomerTermsAcceptedResponse> ExecuteAsync(OperationsAuthorizationContext context, GetMyOperationsCustomerTermsAcceptedRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return GetMyOperationsCustomerTermsAcceptedResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        if ((await _terms.ListForCustomerAsync(signedIn.Customer.Id, cancellationToken)).FirstOrDefault() is not { } acceptance
            || await _terms.GetAsync(acceptance.DocumentId, cancellationToken) is not { } document)
        {
            return GetMyOperationsCustomerTermsAcceptedResponse.Failure(OperationsCustomerTermsErrors.NotFound);
        }

        return GetMyOperationsCustomerTermsAcceptedResponse.Success(acceptance, document);
    }
}
