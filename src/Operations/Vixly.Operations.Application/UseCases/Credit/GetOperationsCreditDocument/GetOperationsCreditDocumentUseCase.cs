using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Credit.GetOperationsCreditDocument;

// =========================================================
// FILE: GetOperationsCreditDocumentUseCase.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): a version's PDF in a language, or a customer's signed copy.
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.customers.credit
// =========================================================
public sealed class GetOperationsCreditDocumentUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsCreditRepository _credit;

    private readonly OperationsCreditContracts _contracts;

    public GetOperationsCreditDocumentUseCase(OperationsAccess access, IOperationsCreditRepository credit, OperationsCreditContracts contracts)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
        _contracts = contracts ?? throw new ArgumentNullException(nameof(contracts));
    }

    public async Task<GetOperationsCreditDocumentResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetOperationsCreditDocumentRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? _, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.CustomersCredit, false, cancellationToken);

        if (refused is not null)
        {
            return GetOperationsCreditDocumentResponse.Failure(refused);
        }

        if (request.CustomerId is { } customerId)
        {
            return await _credit.FindByCustomerAsync(customerId, cancellationToken) is { SignatureId: { } signatureId }
                && await _credit.GetSignatureAsync(signatureId, cancellationToken) is { SignedFileKey: { } key }
                && await _contracts.Files.ReadAsync(context.RequiredTenantId, key, cancellationToken) is { } signed
                ? GetOperationsCreditDocumentResponse.Success(signed, "account-terms-signed.pdf")
                : GetOperationsCreditDocumentResponse.Failure(OperationsCreditErrors.NotFound);
        }

        return request.ContractId is { } contractId && await _credit.GetContractAsync(contractId, cancellationToken) is { } contract
            && contract.Languages.Contains(request.Language ?? string.Empty) && await _contracts.ReadAsync(context.RequiredTenantId, contract, request.Language, cancellationToken) is { } file
            ? GetOperationsCreditDocumentResponse.Success(file, "contract-v" + contract.Version + "-" + request.Language + ".pdf")
            : GetOperationsCreditDocumentResponse.Failure(OperationsCreditErrors.NotFound);
    }
}
