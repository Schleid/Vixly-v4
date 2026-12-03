using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetOperationsCustomerTermsProof;

// =========================================================
// FILE: GetOperationsCustomerTermsProofUseCase.cs
//
// PURPOSE:
// The signature or the scanned paper kept with an acceptance recorded at the counter, opened from the Acceptances tab (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.customer_terms.manage, company-wide only; the file is read from the company’s file store
// - The type comes from the file’s first bytes
// =========================================================
public sealed class GetOperationsCustomerTermsProofUseCase
{
    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly IOperationsFileStore _files;

    public GetOperationsCustomerTermsProofUseCase(OperationsOwnerCheck owner, IOperationsCustomerTermsRepository terms, IOperationsFileStore files)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _files = files ?? throw new ArgumentNullException(nameof(files));
    }

    public async Task<GetOperationsCustomerTermsProofResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsCustomerTermsProofRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return GetOperationsCustomerTermsProofResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(OperationsPermissions.CustomerTermsManage))
        {
            return GetOperationsCustomerTermsProofResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (await _terms.GetAcceptanceAsync(request.AcceptanceId, cancellationToken) is not { EvidenceKey: { } key } accepted
            || await _files.ReadAsync(accepted.TenantId, key, cancellationToken) is not { Length: > 4 } content)
        {
            return GetOperationsCustomerTermsProofResponse.Failure(OperationsCustomerTermsErrors.NotFound);
        }

        return GetOperationsCustomerTermsProofResponse.Success(content, OperationsCustomerTermsEvidence.TypeOf(content) ?? "application/octet-stream");
    }
}
