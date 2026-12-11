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

namespace Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditSigning;

// =========================================================
// FILE: GetMyOperationsCreditSigningUseCase.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): what the customer signs on the portal.
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The signed-in customer's own account only
// =========================================================
public sealed class GetMyOperationsCreditSigningUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsCreditRepository _credit;

    private readonly OperationsCreditContracts _contracts;

    public GetMyOperationsCreditSigningUseCase(OperationsCustomerAccounts accounts, IOperationsCreditRepository credit, OperationsCreditContracts contracts)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _contracts = contracts ?? throw new ArgumentNullException(nameof(contracts));
    }

    public async Task<GetMyOperationsCreditSigningResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetMyOperationsCreditSigningRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return GetMyOperationsCreditSigningResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        if (await _credit.FindByCustomerAsync(signedIn.Customer.Id, cancellationToken) is not { } account)
        {
            return GetMyOperationsCreditSigningResponse.Failure(OperationsCreditErrors.NotFound);
        }

        OperationsCreditContract? contract = await _contracts.LatestAsync(cancellationToken);
        OperationsCreditTermsSheet? sheet = account.AwaitsSignature && contract is not null
            ? await _contracts.SheetAsync(signedIn.Customer.TenantId, account, signedIn.Customer, contract, _accounts.UtcNow, cancellationToken)
            : null;
        return GetMyOperationsCreditSigningResponse.Success(sheet, sheet is not null, account.SignedUtc, account.SignatureId is not null);
    }
}
