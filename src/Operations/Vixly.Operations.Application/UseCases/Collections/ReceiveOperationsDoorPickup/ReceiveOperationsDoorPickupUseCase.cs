using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Collections;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Tracking;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.ReceiveOperationsDoorPickup;

// =========================================================
// FILE: ReceiveOperationsDoorPickupUseCase.cs
//
// PURPOSE:
// Goods picked up at a sender’s address are received at the warehouse (door pickup design 2026-12-01, section 4.7).
//
// RESPONSIBILITIES:
// - Mark the pickup received; the shipment’s history says so; the customer is emailed when the company sends progress emails
// - Answer with the shipment, so staff add its pieces at the counter (the counter drop-off procedure, ADR-0022)
// - When its pieces are already in, the shipment is booked now (it waited for this pickup)
//
// IMPORTANT NOTES:
// - ops.door_pickups.manage, while the plan includes door pickup; received once (a double click answers the same)
// =========================================================
public sealed class ReceiveOperationsDoorPickupUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsCollectionBooking _booking;

    private readonly IOperationsCollectionRequestRepository _requests;

    private readonly IOperationsLocationRepository _locations;

    private readonly OperationsAuditTrail _audit;

    private readonly Vixly.Operations.Application.Shipments.OperationsShipmentBooking _shipments;

    private readonly IOperationsReceivingRepository _receiving;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public ReceiveOperationsDoorPickupUseCase(OperationsAccess access, OperationsCollectionBooking booking, IOperationsCollectionRequestRepository requests,
        IOperationsLocationRepository locations, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider,
        Vixly.Operations.Application.Shipments.OperationsShipmentBooking shipments, IOperationsReceivingRepository receiving)
    {
        _shipments = shipments ?? throw new ArgumentNullException(nameof(shipments));
        _receiving = receiving ?? throw new ArgumentNullException(nameof(receiving));
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _booking = booking ?? throw new ArgumentNullException(nameof(booking));
        _requests = requests ?? throw new ArgumentNullException(nameof(requests));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<ReceiveOperationsDoorPickupResponse> ExecuteAsync(OperationsAuthorizationContext context, ReceiveOperationsDoorPickupRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? denied) = await _access.RequireAsync(context, OperationsPermissions.DoorPickupsManage, false, cancellationToken);

        if (denied is not null)
        {
            return ReceiveOperationsDoorPickupResponse.Failure(denied);
        }

        if (await _booking.RefusedAsync(context.RequiredTenantId, cancellationToken) == OperationsCommonErrors.NotInPlan)
        {
            return ReceiveOperationsDoorPickupResponse.Failure(OperationsCommonErrors.NotInPlan);
        }

        if (await _requests.GetAsync(request.RequestId, cancellationToken) is not { } pickup)
        {
            return ReceiveOperationsDoorPickupResponse.Failure(OperationsCollectionErrors.RequestNotFound);
        }

        if (pickup.Status == OperationsCollectionStatus.Received)
        {
            return ReceiveOperationsDoorPickupResponse.Success(pickup.ShipmentId);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        try
        {
            pickup.Receive(access!.User.Id, utcNow);
        }
        catch (DomainException exception)
        {
            return ReceiveOperationsDoorPickupResponse.Failure(exception.Error);
        }

        Vixly.Operations.Domain.Locations.OperationsWarehouse? warehouse = await _locations.GetWarehouseAsync(pickup.WarehouseId, cancellationToken);

        if (await _booking.TrackAsync(pickup, OperationsTrackingCodes.DoorPickupReceived, new Dictionary<string, string>(StringComparer.Ordinal) { ["warehouse"] = warehouse?.Name ?? string.Empty },
            "received", access.User.Id, warehouse?.Code, cancellationToken) is { } untracked)
        {
            _unitOfWork.DiscardChanges();
            return ReceiveOperationsDoorPickupResponse.Failure(untracked);
        }

        await _booking.NotifyProgressAsync(pickup, OperationsCollectionNotice.Received, request.PortalSlug, cancellationToken);

        // Its pieces may already be in at the counter: the shipment no longer waits for this pickup.
        if (await _receiving.GetShipmentAsync(pickup.ShipmentId, cancellationToken) is { } shipment)
        {
            await _shipments.TryBookAsync(shipment, OperationsTrackingActor.Staff, access.User.Id, warehouse?.Code, OperationsTrackingSource.Manual, utcNow, cancellationToken);
        }
        _audit.Record(access.User.Id, "ops.collections.received", nameof(OperationsCollectionRequest), pickup.Id, after: new { pickup.Number, pieces = pickup.PiecesTaken });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return ReceiveOperationsDoorPickupResponse.Success(pickup.ShipmentId);
        }

        _unitOfWork.DiscardChanges();
        return ReceiveOperationsDoorPickupResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
