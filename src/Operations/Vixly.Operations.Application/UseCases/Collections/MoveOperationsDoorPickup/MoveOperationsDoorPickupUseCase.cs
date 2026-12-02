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

namespace Vixly.Operations.Application.UseCases.Collections.MoveOperationsDoorPickup;

// =========================================================
// FILE: MoveOperationsDoorPickupUseCase.cs
//
// PURPOSE:
// Staff move a door pickup to another date of its area; the customer is emailed.
//
// RESPONSIBILITIES:
// - Check who asks and that door pickup is offered, then do the work
//
// IMPORTANT NOTES:
// - Staff: ops.door_pickups.manage
// - Door pickup must be in the plan and offered by the company
// =========================================================
public sealed class MoveOperationsDoorPickupUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsCollectionBooking _booking;

    private readonly IOperationsCollectionRequestRepository _requests;

    private readonly IOperationsCollectionAreaRepository _areas;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public MoveOperationsDoorPickupUseCase(
        OperationsAccess access,
        OperationsCollectionBooking booking,
        IOperationsCollectionRequestRepository requests,
        IOperationsCollectionAreaRepository areas,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _booking = booking ?? throw new ArgumentNullException(nameof(booking));
        _requests = requests ?? throw new ArgumentNullException(nameof(requests));
        _areas = areas ?? throw new ArgumentNullException(nameof(areas));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<MoveOperationsDoorPickupResponse> ExecuteAsync(OperationsAuthorizationContext context, MoveOperationsDoorPickupRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? denied) = await _access.RequireAsync(context, OperationsPermissions.DoorPickupsManage, false, cancellationToken);

        if (denied is not null)
        {
            return MoveOperationsDoorPickupResponse.Failure(denied);
        }

        if (await _booking.RefusedAsync(context.RequiredTenantId, cancellationToken) is { } refused)
        {
            return MoveOperationsDoorPickupResponse.Failure(refused);
        }

        OperationsCollectionRequest? pickup = await _requests.GetAsync(request.RequestId, cancellationToken);

        if (pickup is null || await _areas.GetAsync(pickup.AreaId, cancellationToken) is not { } area)
        {
            return MoveOperationsDoorPickupResponse.Failure(OperationsCollectionErrors.RequestNotFound);
        }

        if (await _booking.DateRefusedAsync(area, request.Date, pickup, cancellationToken) is { } closed)
        {
            return MoveOperationsDoorPickupResponse.Failure(closed);
        }

        DateOnly before = pickup.PickupDate;

        try
        {
            pickup.Move(request.Date, _booking.UtcNow);
        }
        catch (DomainException exception)
        {
            return MoveOperationsDoorPickupResponse.Failure(exception.Error);
        }

        _booking.Notify(pickup, OperationsCollectionNotice.Moved, request.PortalSlug);

        // Step 3: the shipment's history shows the new date.
        if (await _booking.TrackAsync(pickup, Vixly.Operations.Domain.Tracking.OperationsTrackingCodes.DoorPickupBooked, new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["date"] = request.Date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)
            }, "moved_" + request.Date.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture), access!.User.Id, null, cancellationToken) is { } untracked)
        {
            _unitOfWork.DiscardChanges();
            return MoveOperationsDoorPickupResponse.Failure(untracked);
        }

        _audit.Record(access!.User.Id, "ops.collections.moved", nameof(OperationsCollectionRequest), pickup.Id, before: new { date = before.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) },
            after: new { date = request.Date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return MoveOperationsDoorPickupResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return MoveOperationsDoorPickupResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
