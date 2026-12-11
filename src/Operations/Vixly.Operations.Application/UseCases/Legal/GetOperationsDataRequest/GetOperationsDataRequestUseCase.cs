using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Legal;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.GetOperationsDataRequest;

// =========================================================
// FILE: GetOperationsDataRequestUseCase.cs
//
// PURPOSE:
// Opens one data request with its record and what would stop anonymising (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed class GetOperationsDataRequestUseCase
{
    private readonly OperationsLegalDesk _legal;

    public GetOperationsDataRequestUseCase(OperationsLegalDesk legal)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
    }

    public async Task<GetOperationsDataRequestResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsDataRequestRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? view, Error? refused) = await _legal.ReadAsync(context, cancellationToken);

        if (refused is not null)
        {
            return GetOperationsDataRequestResponse.Failure(refused);
        }

        if (await _legal.Requests.GetRowAsync(request.RequestId, cancellationToken) is not { } row)
        {
            return GetOperationsDataRequestResponse.Failure(OperationsPrivacyErrors.RequestNotFound);
        }

        return GetOperationsDataRequestResponse.Success(row, await _legal.Requests.ListEntriesAsync(row.Id, cancellationToken),
            row.Anonymised ? Array.Empty<Error>() : await _legal.Person.BlockersAsync(row.CustomerId, cancellationToken), _legal.Today,
            view!.HasTenantWide(OperationsPermissions.DataRequestsHandle));
    }
}
