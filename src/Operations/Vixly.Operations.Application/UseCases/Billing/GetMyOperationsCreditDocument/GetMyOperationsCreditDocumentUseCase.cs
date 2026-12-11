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

namespace Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditDocument;

// =========================================================
// FILE: GetMyOperationsCreditDocumentUseCase.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): the contract to read before signing, or the customer's signed copy.
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The signed-in customer's own account only (S-3)
// =========================================================
public sealed class GetMyOperationsCreditDocumentUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsCreditRepository _credit;

    private readonly OperationsCreditContracts _contracts;

    public GetMyOperationsCreditDocumentUseCase(OperationsCustomerAccounts accounts, IOperationsCreditRepository credit, OperationsCreditContracts contracts)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _contracts = contracts ?? throw new ArgumentNullException(nameof(contracts));
    }

    public async Task<GetMyOperationsCreditDocumentResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetMyOperationsCreditDocumentRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return GetMyOperationsCreditDocumentResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        if (await _credit.FindByCustomerAsync(signedIn.Customer.Id, cancellationToken) is not { } account)
        {
            return GetMyOperationsCreditDocumentResponse.Failure(OperationsCreditErrors.NotFound);
        }

        Guid tenantId = signedIn.Customer.TenantId;

        if (request.Signed)
        {
            return account.SignatureId is { } signatureId && await _credit.GetSignatureAsync(signatureId, cancellationToken) is { SignedFileKey: { } key }
                && await _contracts.Files.ReadAsync(tenantId, key, cancellationToken) is { } signed
                ? GetMyOperationsCreditDocumentResponse.Success(signed, "account-terms-signed.pdf")
                : GetMyOperationsCreditDocumentResponse.Failure(OperationsCreditErrors.NotFound);
        }

        return await _contracts.LatestAsync(cancellationToken) is { } contract
            && await _contracts.ReadAsync(tenantId, contract, signedIn.Customer.PreferredLanguage.Value, cancellationToken) is { } file
            ? GetMyOperationsCreditDocumentResponse.Success(file, "contract.pdf")
            : GetMyOperationsCreditDocumentResponse.Failure(OperationsCreditErrors.NotFound);
    }
}
