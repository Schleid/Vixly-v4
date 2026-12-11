using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.CustomerTerms;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.AcceptMyOperationsStaffDocument;

// =========================================================
// FILE: AcceptMyOperationsStaffDocumentUseCase.cs
//
// PURPOSE:
// Records that a staff member read the staff notice, or that a partner or support agent accepted the agreement (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Any signed-in staff member, for themselves only
// - Recorded in the audit with the version and the fingerprint of the text shown
// =========================================================
public sealed class AcceptMyOperationsStaffDocumentUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsStaffDocuments _documents;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public AcceptMyOperationsStaffDocumentUseCase(OperationsAccess access, OperationsStaffDocuments documents, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _documents = documents ?? throw new ArgumentNullException(nameof(documents));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<AcceptMyOperationsStaffDocumentResponse> ExecuteAsync(OperationsAuthorizationContext context, AcceptMyOperationsStaffDocumentRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return AcceptMyOperationsStaffDocumentResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        // Only the version this person is asked for now: an older version or one meant for someone else is refused.
        if (await _documents.DueAsync(access, cancellationToken) is not { } document || document.Id != request.DocumentId)
        {
            return AcceptMyOperationsStaffDocumentResponse.Failure(OperationsCustomerTermsErrors.NotInEffect);
        }

        OperationsStaffDocumentAcceptance acceptance;

        try
        {
            acceptance = OperationsStaffDocumentAcceptance.Record(access.User.TenantId, access.User.Id, document, request.Language, request.ClientIp, request.UserAgent, _documents.UtcNow);
        }
        catch (DomainException exception)
        {
            return AcceptMyOperationsStaffDocumentResponse.Failure(exception.Error);
        }

        _documents.Store.Add(acceptance);
        _audit.Record(access.User.Id, document.Kind == OperationsCustomerTermsKind.PartnerAgreement ? "ops.staff_documents.agreement_accepted" : "ops.staff_documents.notice_read",
            nameof(OperationsCustomerTermsDocument), document.Id, after: new { version = document.Version, language = acceptance.Language, sha256 = acceptance.Sha256 });

        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? AcceptMyOperationsStaffDocumentResponse.Success()
            : AcceptMyOperationsStaffDocumentResponse.Failure(OperationsCustomerTermsErrors.NotInEffect);
    }
}
