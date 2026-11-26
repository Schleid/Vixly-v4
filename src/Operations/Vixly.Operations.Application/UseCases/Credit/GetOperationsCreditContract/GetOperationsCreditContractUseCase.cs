using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Credit.GetOperationsCreditContract;

// =========================================================
// FILE: GetOperationsCreditContractUseCase.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): the company's versions, on Settings → Credit → Contract.
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.customers.credit
// =========================================================
public sealed class GetOperationsCreditContractUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsCreditRepository _credit;

    public GetOperationsCreditContractUseCase(OperationsAccess access, IOperationsCreditRepository credit)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _credit = credit ?? throw new ArgumentNullException(nameof(credit));
    }

    public async Task<GetOperationsCreditContractResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetOperationsCreditContractRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.CustomersCredit, false, cancellationToken);

        return refused is not null
            ? GetOperationsCreditContractResponse.Failure(refused)
            : GetOperationsCreditContractResponse.Success(await _credit.ListContractsAsync(20, cancellationToken), true);
    }
}
