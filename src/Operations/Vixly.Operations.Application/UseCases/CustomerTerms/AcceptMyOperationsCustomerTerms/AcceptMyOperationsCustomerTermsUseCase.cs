using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.AcceptMyOperationsCustomerTerms;

// =========================================================
// FILE: AcceptMyOperationsCustomerTermsUseCase.cs
//
// PURPOSE:
// The signed-in customer accepts the company's terms in effect (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Only the version in effect, in the language shown; accepting twice keeps the first
// - The address and browser come from the portal's call
// =========================================================
public sealed class AcceptMyOperationsCustomerTermsUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly IOperationsCustomerTermsGate _gate;

    private readonly IOperationsRequestMetadata _metadata;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public AcceptMyOperationsCustomerTermsUseCase(OperationsCustomerAccounts accounts, IOperationsCustomerTermsRepository terms, IOperationsCustomerTermsGate gate, IOperationsRequestMetadata metadata, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _gate = gate ?? throw new ArgumentNullException(nameof(gate));
        _metadata = metadata ?? throw new ArgumentNullException(nameof(metadata));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<AcceptMyOperationsCustomerTermsResponse> ExecuteAsync(OperationsAuthorizationContext context, AcceptMyOperationsCustomerTermsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return AcceptMyOperationsCustomerTermsResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        // Only the version in effect now: a page left open on an older one asks again.
        if (await _terms.CurrentAsync(OperationsCustomerTermsKind.Terms, _accounts.UtcNow, cancellationToken) is not { NeedsAcceptance: true } terms || terms.Id != request.DocumentId)
        {
            return AcceptMyOperationsCustomerTermsResponse.Failure(OperationsCustomerTermsErrors.NotInEffect);
        }

        if (await _terms.HasAcceptedAsync(signedIn.Customer.Id, terms.Id, cancellationToken))
        {
            _gate.Accepted(signedIn.Customer.Id, terms.Id);
            return AcceptMyOperationsCustomerTermsResponse.Success();
        }

        OperationsCustomerTermsAcceptance accepted;

        try
        {
            accepted = OperationsCustomerTermsAcceptance.Online(context.RequiredTenantId, signedIn.Customer.Id, terms, request.Language, false, _metadata.ClientIp, _metadata.UserAgent,
                _accounts.UtcNow);
        }
        catch (DomainException exception)
        {
            return AcceptMyOperationsCustomerTermsResponse.Failure(exception.Error);
        }

        _terms.Add(accepted);
        _audit.Record(null, "ops.customer_terms.accepted", nameof(OperationsCustomerTermsAcceptance), accepted.Id,
            after: new { customer = signedIn.Customer.Id, version = terms.Version, language = accepted.Language });

        if (!await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            // Accepted at the same moment in another tab: the first one stands.
            _unitOfWork.DiscardChanges();
        }

        _gate.Accepted(signedIn.Customer.Id, terms.Id);
        return AcceptMyOperationsCustomerTermsResponse.Success();
    }
}
