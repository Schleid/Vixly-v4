using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.DeleteOperationsCustomerTermsDraft;

// =========================================================
// FILE: DeleteOperationsCustomerTermsDraftUseCase.cs
//
// PURPOSE:
// Deletes a draft; a published version is kept forever (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.customer_terms.manage, company-wide only; hidden from everyone else as well as refused
// =========================================================
public sealed class DeleteOperationsCustomerTermsDraftUseCase
{
    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public DeleteOperationsCustomerTermsDraftUseCase(OperationsOwnerCheck owner, IOperationsCustomerTermsRepository terms, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<DeleteOperationsCustomerTermsDraftResponse> ExecuteAsync(OperationsAuthorizationContext context, DeleteOperationsCustomerTermsDraftRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return DeleteOperationsCustomerTermsDraftResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(OperationsPermissions.CustomerTermsManage))
        {
            return DeleteOperationsCustomerTermsDraftResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (await _terms.GetAsync(request.DocumentId, cancellationToken) is not { } document)
        {
            return DeleteOperationsCustomerTermsDraftResponse.Failure(OperationsCustomerTermsErrors.NotFound);
        }

        if (!document.IsDraft)
        {
            return DeleteOperationsCustomerTermsDraftResponse.Failure(OperationsCustomerTermsErrors.NotDraft);
        }

        _terms.Remove(document);
        _audit.Record(access.User.Id, "ops.customer_terms.draft_deleted", nameof(OperationsCustomerTermsDocument), document.Id, before: new { kind = document.Kind.ToString(), version = document.Version });
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? DeleteOperationsCustomerTermsDraftResponse.Success()
            : DeleteOperationsCustomerTermsDraftResponse.Failure(OperationsCustomerTermsErrors.NotFound);
    }
}
