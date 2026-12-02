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

namespace Vixly.Operations.Application.UseCases.Collections.CancelOperationsDoorPickup;

// =========================================================
// FILE: CancelOperationsDoorPickupUseCase.cs
//
// PURPOSE:
// Staff cancel a door pickup with a reason; the customer is emailed.
//
// RESPONSIBILITIES:
// - Check who asks and that door pickup is offered, then do the work
//
// IMPORTANT NOTES:
// - Staff: ops.door_pickups.manage
// - Door pickup must be in the plan and offered by the company
// =========================================================
public sealed class CancelOperationsDoorPickupUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsCollectionBooking _booking;

    private readonly IOperationsCollectionRequestRepository _requests;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public CancelOperationsDoorPickupUseCase(
        OperationsAccess access,
        OperationsCollectionBooking booking,
        IOperationsCollectionRequestRepository requests,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _booking = booking ?? throw new ArgumentNullException(nameof(booking));
        _requests = requests ?? throw new ArgumentNullException(nameof(requests));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<CancelOperationsDoorPickupResponse> ExecuteAsync(OperationsAuthorizationContext context, CancelOperationsDoorPickupRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? denied) = await _access.RequireAsync(context, OperationsPermissions.DoorPickupsManage, false, cancellationToken);

        if (denied is not null)
        {
            return CancelOperationsDoorPickupResponse.Failure(denied);
        }

        // Staff may still cancel what was booked after the company stopped offering door pickup.
        if (await _booking.RefusedAsync(context.RequiredTenantId, cancellationToken) == OperationsCommonErrors.NotInPlan)
        {
            return CancelOperationsDoorPickupResponse.Failure(OperationsCommonErrors.NotInPlan);
        }

        OperationsCollectionRequest? pickup = await _requests.GetAsync(request.RequestId, cancellationToken);

        if (pickup is null)
        {
            return CancelOperationsDoorPickupResponse.Failure(OperationsCollectionErrors.RequestNotFound);
        }

        try
        {
            pickup.Cancel(request.Reason, false, _booking.UtcNow);
        }
        catch (DomainException exception)
        {
            return CancelOperationsDoorPickupResponse.Failure(exception.Error);
        }

        _booking.Notify(pickup, OperationsCollectionNotice.Cancelled, request.PortalSlug);

        // Step 3: the shipment's history shows it cancelled.
        if (await _booking.TrackAsync(pickup, Vixly.Operations.Domain.Tracking.OperationsTrackingCodes.DoorPickupCancelled, new Dictionary<string, string>(StringComparer.Ordinal), "cancelled",
            access!.User.Id, null, cancellationToken) is { } untracked)
        {
            _unitOfWork.DiscardChanges();
            return CancelOperationsDoorPickupResponse.Failure(untracked);
        }

        _audit.Record(access!.User.Id, "ops.collections.cancelled", nameof(OperationsCollectionRequest), pickup.Id, reason: pickup.CancelReason);

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return CancelOperationsDoorPickupResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return CancelOperationsDoorPickupResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
