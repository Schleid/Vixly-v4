using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Customers;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Billing.SignMyOperationsCreditContract;

// =========================================================
// FILE: SignMyOperationsCreditContractUseCase.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): the customer signs its contract and account terms on the portal.
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The signed-in customer's own account only
// - Keeps the device's address and browser; the signed copy is emailed
// =========================================================
public sealed class SignMyOperationsCreditContractUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsCreditRepository _credit;

    private readonly OperationsCreditContracts _contracts;

    private readonly IOperationsRequestMetadata _metadata;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public SignMyOperationsCreditContractUseCase(OperationsCustomerAccounts accounts, IOperationsCreditRepository credit, OperationsCreditContracts contracts, IOperationsRequestMetadata metadata,
        OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _contracts = contracts ?? throw new ArgumentNullException(nameof(contracts));
        _metadata = metadata ?? throw new ArgumentNullException(nameof(metadata));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<SignMyOperationsCreditContractResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        SignMyOperationsCreditContractRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return SignMyOperationsCreditContractResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        OperationsCustomer customer = signedIn.Customer;

        if (await _credit.FindByCustomerAsync(customer.Id, cancellationToken) is not { } account)
        {
            return SignMyOperationsCreditContractResponse.Failure(OperationsCreditErrors.NotFound);
        }

        if (!account.AwaitsSignature || await _contracts.LatestAsync(cancellationToken) is not { } contract)
        {
            return SignMyOperationsCreditContractResponse.Failure(OperationsCreditErrors.NothingToSign);
        }

        bool wasActive = account.IsActive;
        OperationsCreditSignature signature;

        try
        {
            (signature, byte[] _) = await _contracts.SignAsync(customer.TenantId, account, customer, contract, request.Agreed, request.TypedName, _metadata.ClientIp, _metadata.UserAgent,
                _accounts.UtcNow, cancellationToken);
        }
        catch (DomainException exception)
        {
            return SignMyOperationsCreditContractResponse.Failure(exception.Error);
        }

        // A new account opens for charges; the customer's credit mark follows it (K-1).
        if (!wasActive && account.IsActive && !customer.CreditAllowed)
        {
            customer.FollowCreditAccount(true, null, _accounts.UtcNow);
        }

        _contracts.Tell(customer.TenantId, account, OperationsCreditSignatureNotice.SignedKind, signature.Id, request.PortalSlug);
        _audit.Record(null, "ops.credit.contract_signed", nameof(OperationsCreditSignature), signature.Id,
            after: new { customer = customer.Code, version = signature.ContractVersion, signature.Limit, signature.TermsDays, signature.Language });

        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? SignMyOperationsCreditContractResponse.Success(signature.Id)
            : SignMyOperationsCreditContractResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
