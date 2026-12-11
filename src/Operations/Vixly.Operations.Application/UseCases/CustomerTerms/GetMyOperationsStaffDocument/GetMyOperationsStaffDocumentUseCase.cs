using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetMyOperationsStaffDocument;

// =========================================================
// FILE: GetMyOperationsStaffDocumentUseCase.cs
//
// PURPOSE:
// Tells a signed-in staff member which staff notice or partner agreement they must read or accept now, in their language (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only; null when nothing is due (the gate lets the person through)
// =========================================================
public sealed class GetMyOperationsStaffDocumentUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsStaffDocuments _documents;

    public GetMyOperationsStaffDocumentUseCase(OperationsAccess access, OperationsStaffDocuments documents)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _documents = documents ?? throw new ArgumentNullException(nameof(documents));
    }

    public async Task<GetMyOperationsStaffDocumentResponse> ExecuteAsync(OperationsAuthorizationContext context, GetMyOperationsStaffDocumentRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return GetMyOperationsStaffDocumentResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        OperationsCustomerTermsDocument? document = await _documents.DueAsync(access, cancellationToken);
        return GetMyOperationsStaffDocumentResponse.Success(document, document?.Shown(request.Language) ?? "en");
    }
}
