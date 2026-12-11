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

namespace Vixly.Operations.Application.UseCases.Collections.CancelMyOperationsPickup;

// =========================================================
// FILE: CancelMyOperationsPickupUseCase.cs
//
// PURPOSE:
// The customer cancels one of their door pickups before its cut-off.
//
// RESPONSIBILITIES:
// - Check who asks and that door pickup is offered, then do the work
//
// IMPORTANT NOTES:
// - Customer: the signed-in customer only (S-3); a request of another customer is not found
// - Door pickup must be in the plan and offered by the company
// =========================================================
public sealed class CancelMyOperationsPickupUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly OperationsCollectionBooking _booking;

    private readonly IOperationsCollectionRequestRepository _requests;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public CancelMyOperationsPickupUseCase(
        OperationsCustomerAccounts accounts,
        OperationsCollectionBooking booking,
        IOperationsCollectionRequestRepository requests,
        IOperationsUnitOfWork unitOfWork)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _booking = booking ?? throw new ArgumentNullException(nameof(booking));
        _requests = requests ?? throw new ArgumentNullException(nameof(requests));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<CancelMyOperationsPickupResponse> ExecuteAsync(OperationsAuthorizationContext context, CancelMyOperationsPickupRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return CancelMyOperationsPickupResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        OperationsCollectionRequest? pickup = await _requests.GetAsync(request.RequestId, cancellationToken);

        if (pickup is null || pickup.CustomerId != signedIn.Customer.Id)
        {
            return CancelMyOperationsPickupResponse.Failure(OperationsCollectionErrors.RequestNotFound);
        }

        if (!await _booking.CustomerMayChangeAsync(pickup, cancellationToken))
        {
            return CancelMyOperationsPickupResponse.Failure(pickup.Status == OperationsCollectionStatus.Requested ? OperationsCollectionErrors.TooLate : OperationsCollectionErrors.NotRequested);
        }

        pickup.Cancel(null, true, _booking.UtcNow);
        _booking.Notify(pickup, OperationsCollectionNotice.Cancelled, request.PortalSlug);

        // Step 3: the shipment's history shows it cancelled.
        if (await _booking.TrackAsync(pickup, Vixly.Operations.Domain.Tracking.OperationsTrackingCodes.DoorPickupCancelled, new Dictionary<string, string>(StringComparer.Ordinal), "cancelled",
            null, null, cancellationToken) is { } untracked)
        {
            _unitOfWork.DiscardChanges();
            return CancelMyOperationsPickupResponse.Failure(untracked);
        }

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return CancelMyOperationsPickupResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return CancelMyOperationsPickupResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
