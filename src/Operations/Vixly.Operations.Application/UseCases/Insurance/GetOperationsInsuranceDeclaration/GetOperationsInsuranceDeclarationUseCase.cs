using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Insurance;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Insurance;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.Insurance.GetOperationsInsuranceDeclaration;

// =========================================================
// FILE: GetOperationsInsuranceDeclarationUseCase.cs
//
// PURPOSE:
// One declaration to the insurer as a document, for its CSV and PDF (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Whoever may see insurance
// - The rows come from the certificates on it; nothing changes
// =========================================================
public sealed class GetOperationsInsuranceDeclarationUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsInsuranceRepository _insurance;

    private readonly OperationsDeclarations _declarations;

    private readonly IOperationsBrandRepository _brands;

    public GetOperationsInsuranceDeclarationUseCase(
        OperationsAccess access,
        IOperationsInsuranceRepository insurance,
        OperationsDeclarations declarations,
        IOperationsBrandRepository brands)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _insurance = insurance ?? throw new ArgumentNullException(nameof(insurance));
        _declarations = declarations ?? throw new ArgumentNullException(nameof(declarations));
        _brands = brands ?? throw new ArgumentNullException(nameof(brands));
    }

    public async Task<GetOperationsInsuranceDeclarationResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetOperationsInsuranceDeclarationRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? _, Vixly.Shared.Kernel.Errors.Error? refused) = await _access.RequireAsync(context, OperationsPermissions.InsuranceView, false, cancellationToken);

        if (refused is not null)
        {
            return GetOperationsInsuranceDeclarationResponse.Failure(refused);
        }

        if (await _insurance.GetDeclarationAsync(request.DeclarationId, cancellationToken) is not { } declaration
            || await _insurance.GetPolicyAsync(declaration.PolicyId, cancellationToken) is not { } policy)
        {
            return GetOperationsInsuranceDeclarationResponse.Failure(OperationsInsuranceErrors.NotFound);
        }

        return GetOperationsInsuranceDeclarationResponse.Success(await _declarations.DocumentAsync(declaration, policy, await _brands.FindDisplayNameAsync(cancellationToken) ?? string.Empty,
            cancellationToken));
    }
}
