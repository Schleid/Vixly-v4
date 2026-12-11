using Vixly.Operations.Application.CustomerTerms;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.CustomerTerms;

namespace Vixly.Operations.Application.UseCases.CustomerTerms.ListOperationsStaffDocumentAcceptances;

// =========================================================
// FILE: ListOperationsStaffDocumentAcceptancesUseCase.cs
//
// PURPOSE:
// Lists who read each version of the staff notice and who accepted each version of the partner agreement, and who has not yet (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The legal view right or the customer terms right, company-wide
// - Names and email addresses of the company's own staff only
// =========================================================
public sealed class ListOperationsStaffDocumentAcceptancesUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsStaffDocuments _documents;

    public ListOperationsStaffDocumentAcceptancesUseCase(OperationsAccess access, OperationsStaffDocuments documents)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _documents = documents ?? throw new ArgumentNullException(nameof(documents));
    }

    public async Task<ListOperationsStaffDocumentAcceptancesResponse> ExecuteAsync(OperationsAuthorizationContext context, ListOperationsStaffDocumentAcceptancesRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return ListOperationsStaffDocumentAcceptancesResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(OperationsPermissions.LegalView) && !access.HasTenantWide(OperationsPermissions.CustomerTermsManage))
        {
            return ListOperationsStaffDocumentAcceptancesResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        IReadOnlyList<OperationsCustomerTermsDocument> versions = (await _documents.Terms.ListAsync(cancellationToken))
            .Where(document => document.IsForStaff && !document.IsDraft)
            .OrderBy(document => document.Kind)
            .ThenByDescending(document => document.EffectiveUtc)
            .ToList();
        OperationsCustomerTermsDocument? selected = request.DocumentId is { } id
            ? versions.FirstOrDefault(document => document.Id == id)
            : versions.FirstOrDefault(document => document.IsInEffect(_documents.UtcNow));

        if (selected is null)
        {
            return ListOperationsStaffDocumentAcceptancesResponse.Success(versions, null, Array.Empty<OperationsStaffDocumentLine>(), Array.Empty<OperationsStaffDocumentLine>());
        }

        IReadOnlyList<OperationsStaffDocumentLine> accepted = await _documents.Store.ListAsync(selected.Id, cancellationToken);
        HashSet<Guid> done = accepted.Select(line => line.UserId).ToHashSet();
        bool current = (await _documents.Terms.CurrentAsync(selected.Kind, _documents.UtcNow, cancellationToken))?.Id == selected.Id;
        IReadOnlyList<OperationsStaffDocumentLine> waiting = current
            ? (await _documents.Store.ExpectedAsync(selected.Kind, cancellationToken)).Where(line => !done.Contains(line.UserId)).ToList()
            : Array.Empty<OperationsStaffDocumentLine>();

        return ListOperationsStaffDocumentAcceptancesResponse.Success(versions, selected, accepted, waiting);
    }
}
