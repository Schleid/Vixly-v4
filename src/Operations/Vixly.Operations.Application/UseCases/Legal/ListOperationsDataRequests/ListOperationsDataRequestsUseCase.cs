using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Legal;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.ListOperationsDataRequests;

// =========================================================
// FILE: ListOperationsDataRequestsUseCase.cs
//
// PURPOSE:
// Pages the company's data requests (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only; legal view or data-requests handle opens it
// =========================================================
public sealed class ListOperationsDataRequestsUseCase
{
    private readonly OperationsLegalDesk _legal;

    public ListOperationsDataRequestsUseCase(OperationsLegalDesk legal)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
    }

    public async Task<ListOperationsDataRequestsResponse> ExecuteAsync(OperationsAuthorizationContext context, ListOperationsDataRequestsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? view, Error? refused) = await _legal.ReadAsync(context, cancellationToken);

        if (refused is not null)
        {
            return ListOperationsDataRequestsResponse.Failure(refused);
        }

        (IReadOnlyList<OperationsDataRequestRow> items, int total) = await _legal.Requests.ListAsync(request.Status, Math.Max(1, request.Page), Math.Clamp(request.PageSize, 1, 100), cancellationToken);
        return ListOperationsDataRequestsResponse.Success(items, total, _legal.Today, await _legal.AnswerDaysAsync(cancellationToken), view!.HasTenantWide(OperationsPermissions.DataRequestsHandle));
    }
}
