using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.ExportOperationsCustomerTermsAcceptances;

// =========================================================
// FILE: ExportOperationsCustomerTermsAcceptancesUseCase.cs
//
// PURPOSE:
// The acceptances of the company’s terms as a CSV file, with the same filter as the Acceptances tab (owner, 2026-11-26).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.customer_terms.manage, company-wide only; hidden from everyone else as well as refused
// - At most OperationsCustomerTermsAcceptanceCsv.MaxRows lines, newest first; each export is in the activity history
// =========================================================
public sealed class ExportOperationsCustomerTermsAcceptancesUseCase
{
    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsCustomerTermsRepository _terms;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public ExportOperationsCustomerTermsAcceptancesUseCase(OperationsOwnerCheck owner, IOperationsCustomerTermsRepository terms, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _terms = terms ?? throw new ArgumentNullException(nameof(terms));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ExportOperationsCustomerTermsAcceptancesResponse> ExecuteAsync(OperationsAuthorizationContext context, ExportOperationsCustomerTermsAcceptancesRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return ExportOperationsCustomerTermsAcceptancesResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(OperationsPermissions.CustomerTermsManage))
        {
            return ExportOperationsCustomerTermsAcceptancesResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        OperationsCustomerTermsAcceptanceFilter filter = new(request.DocumentId, request.Search);
        (IReadOnlyList<OperationsCustomerTermsAcceptanceLine> lines, int total) = await _terms.ListAcceptancesAsync(filter, 0, OperationsCustomerTermsAcceptanceCsv.MaxRows, cancellationToken);
        _audit.Record(access.User.Id, "ops.customer_terms.acceptances_exported", nameof(OperationsCustomerTermsAcceptance), filter.DocumentId,
            after: new { version = filter.DocumentId, searched = filter.Search is not null, rows = lines.Count, total });

        if (!await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            _unitOfWork.DiscardChanges();
        }

        return ExportOperationsCustomerTermsAcceptancesResponse.Success(lines);
    }
}
