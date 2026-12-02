using Vixly.Operations.Application.Collections;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Customers;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Operations.Application.UseCases.Collections.ListMyOperationsPickups;

// =========================================================
// FILE: ListMyOperationsPickupsUseCase.cs
//
// PURPOSE:
// The customer’s door pickups, newest first.
//
// RESPONSIBILITIES:
// - Check who asks and that door pickup is offered, then do the work
//
// IMPORTANT NOTES:
// - Customer: the signed-in customer only (S-3)
// - Listed while the plan has door pickup, even when the company no longer offers it
// =========================================================
public sealed class ListMyOperationsPickupsUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly OperationsCollectionBooking _booking;

    private readonly IOperationsCollectionRequestRepository _requests;

    public ListMyOperationsPickupsUseCase(
        OperationsCustomerAccounts accounts,
        OperationsCollectionBooking booking,
        IOperationsCollectionRequestRepository requests)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _booking = booking ?? throw new ArgumentNullException(nameof(booking));
        _requests = requests ?? throw new ArgumentNullException(nameof(requests));
    }

    public async Task<ListMyOperationsPickupsResponse> ExecuteAsync(OperationsAuthorizationContext context, ListMyOperationsPickupsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return ListMyOperationsPickupsResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        // Earlier pickups stay listed when the company stops offering door pickup; booking a new one is refused.
        Error? refused = await _booking.RefusedAsync(context.RequiredTenantId, cancellationToken);

        if (refused == OperationsCommonErrors.NotInPlan)
        {
            return ListMyOperationsPickupsResponse.Failure(refused);
        }

        IReadOnlyList<OperationsCollectionRequest> mine = await _requests.ListForCustomerAsync(signedIn.Customer.Id, cancellationToken);
        return ListMyOperationsPickupsResponse.Success(await _booking.RowsAsync(mine, true, cancellationToken), refused is null);
    }
}
