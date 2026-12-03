using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Collections;
using Vixly.Operations.Application.Delivery;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Delivery;
using Vixly.Operations.Domain.Pickup;
using Vixly.Operations.Domain.Settings;
using Vixly.Operations.Domain.Tracking;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Delivery.RecordOperationsPickupStop;

// =========================================================
// FILE: RecordOperationsPickupStopUseCase.cs
//
// PURPOSE:
// The driver records a door pickup stop: picked up or missed (door pickup design 2026-12-01, section 4.6).
//
// RESPONSIBILITIES:
// - Picked up: the sender’s name, the pieces taken, the signature and photo the company asks for; the request is picked up and the shipment’s history says so
// - Missed: why, with a note; the customer is emailed with a link to book again
// - The route returns once every stop is done
// - Owner, 2026-12-02: with the company's cash policy, the driver collects the fee for the pieces taken; it is billed on its own invoice and settled with the route
//
// IMPORTANT NOTES:
// - The route’s driver on the phone page, or staff entering the run sheet (R-12), as for deliveries
// - Without the cash policy, or when the customer cannot pay, nothing is collected at the door: the fee goes on the shipment’s invoice
// - A double click records once; the proof files of a stop not saved are removed
// =========================================================
public sealed class RecordOperationsPickupStopUseCase
{
    private const int SignatureMaxBytes = 200 * 1024;

    private const int PhotoMaxBytes = 10 * 1024 * 1024;

    private static readonly byte[] PngHeader = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    private readonly OperationsDeliveryDesk _desk;

    private readonly OperationsCollectionBooking _booking;

    private readonly IOperationsDeliveryRepository _routes;

    private readonly IOperationsFileStore _files;

    private readonly IOperationsImageInspector _images;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    private readonly Vixly.Operations.Application.Billing.OperationsInvoicing _invoicing;

    public RecordOperationsPickupStopUseCase(OperationsDeliveryDesk desk, OperationsCollectionBooking booking, IOperationsDeliveryRepository routes, IOperationsFileStore files,
        IOperationsImageInspector images, IOperationsSettingsRepository settings, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider,
        Vixly.Operations.Application.Billing.OperationsInvoicing invoicing)
    {
        _invoicing = invoicing ?? throw new ArgumentNullException(nameof(invoicing));
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _booking = booking ?? throw new ArgumentNullException(nameof(booking));
        _routes = routes ?? throw new ArgumentNullException(nameof(routes));
        _files = files ?? throw new ArgumentNullException(nameof(files));
        _images = images ?? throw new ArgumentNullException(nameof(images));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<RecordOperationsPickupStopResponse> ExecuteAsync(OperationsAuthorizationContext context, RecordOperationsPickupStopRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, OperationsDeliveryRouteView? view, bool planner, Error? refused) = await _desk.RouteForAsync(context, request.RouteId, cancellationToken);

        if (refused is not null || view is null)
        {
            return RecordOperationsPickupStopResponse.Failure(refused ?? OperationsDeliveryErrors.NotFound);
        }

        OperationsTenantSettings settings = await _settings.FindAsync(cancellationToken) ?? OperationsTenantSettings.CreateDefault(context.RequiredTenantId, _timeProvider.GetUtcNow());

        if (!planner && settings.DeliveryRecording != OperationsDeliveryRecording.Phone)
        {
            return RecordOperationsPickupStopResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (view.Stops.FirstOrDefault(item => item.Id == request.StopId) is not { IsPickup: true } stop || view.PickupOf(stop) is not { } pickup)
        {
            return RecordOperationsPickupStopResponse.Failure(OperationsDeliveryErrors.NotFound);
        }

        if (stop.IsDone)
        {
            return stop.Status == (request.PickedUp ? OperationsStopStatus.Delivered : OperationsStopStatus.Failed)
                ? RecordOperationsPickupStopResponse.Success()
                : RecordOperationsPickupStopResponse.Failure(OperationsDeliveryErrors.StopDone);
        }

        if (view.Route.Status != OperationsRouteStatus.Out)
        {
            return RecordOperationsPickupStopResponse.Failure(OperationsDeliveryErrors.NotOut);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        Guid userId = access!.User.Id;

        if (!request.PickedUp)
        {
            try
            {
                stop.Miss(request.Reason, request.Note, userId, utcNow);
                pickup.Missed(stop.FailureReason!, stop.Note, utcNow);
                view.Route.StopDone(0m, view.Stops.All(item => item.IsDone), utcNow);
            }
            catch (DomainException exception)
            {
                _unitOfWork.DiscardChanges();
                return RecordOperationsPickupStopResponse.Failure(exception.Error);
            }

            if (await _booking.TrackAsync(pickup, OperationsTrackingCodes.DoorPickupMissed, new Dictionary<string, string>(StringComparer.Ordinal) { ["miss"] = stop.FailureReason! },
                "missed", userId, view.Warehouse.Code, cancellationToken) is { } untracked)
            {
                _unitOfWork.DiscardChanges();
                return RecordOperationsPickupStopResponse.Failure(untracked);
            }

            await _booking.NotifyProgressAsync(pickup, OperationsCollectionNotice.Missed, request.PortalSlug, cancellationToken);
            _audit.Record(userId, "ops.collections.missed", nameof(OperationsCollectionRequest), pickup.Id, after: new { pickup.Number, route = view.Route.Number, reason = stop.FailureReason });
            return await SaveAsync(stop.Id, OperationsStopStatus.Failed, cancellationToken);
        }

        // Entered from the printed run sheet: the sender signed the paper; no photo was taken (R-12).
        bool fromSheet = planner && settings.DeliveryRecording == OperationsDeliveryRecording.Sheet;
        OperationsDeliveryProofs proofs = fromSheet ? settings.DeliveryProofs & ~(OperationsDeliveryProofs.Signature | OperationsDeliveryProofs.Photo) : settings.DeliveryProofs;
        byte[]? signature = request.Signature is { Length: > 60 and <= SignatureMaxBytes } drawn && drawn.AsSpan(0, 8).SequenceEqual(PngHeader)
            && _images.Inspect(drawn) is { ContentType: "image/png" } ? drawn : null;

        if ((proofs.HasFlag(OperationsDeliveryProofs.Signature) && signature is null) || (request.Signature is { Length: > 0 } && signature is null))
        {
            return RecordOperationsPickupStopResponse.Failure(OperationsPickupErrors.SignatureRequired);
        }

        OperationsImageInfo? photo = request.Photo is { Length: > 0 and <= PhotoMaxBytes } taken ? _images.Inspect(taken) : null;

        if ((proofs.HasFlag(OperationsDeliveryProofs.Photo) && photo is null) || (request.Photo is { Length: > 0 } && photo is null))
        {
            return RecordOperationsPickupStopResponse.Failure(OperationsPickupErrors.PhotoRequired);
        }

        List<string> saved = new();
        bool committed = false;

        try
        {
            string? signatureKey = signature is null ? null : await _files.SaveAsync(context.RequiredTenantId, "pickups", signature, "image/png", cancellationToken);

            if (signatureKey is not null)
            {
                saved.Add(signatureKey);
            }

            string? photoKey = photo is null ? null : await _files.SaveAsync(context.RequiredTenantId, "pickups", request.Photo!, photo.ContentType, cancellationToken);

            if (photoKey is not null)
            {
                saved.Add(photoKey);
            }

            // The company's cash policy: the fee for the pieces taken, unless the customer could not pay.
            decimal cash = settings.DoorPickupCashAtDoor && !request.NotPaid && request.Pieces is > 0 and <= OperationsCollectionRequest.MaxPieces
                ? pickup.FeeFor(request.Pieces) : 0m;

            try
            {
                stop.PickUp(request.SenderName, request.Pieces, signatureKey, photoKey, fromSheet, userId, utcNow, cash);
                pickup.PickedUp(request.Pieces, utcNow);
                view.Route.StopDone(cash, view.Stops.All(item => item.IsDone), utcNow);

                if (cash > 0m)
                {
                    if (await _invoicing.IssueForDoorPickupAsync(pickup, view.Warehouse, cash, utcNow, cancellationToken) is not { } invoice)
                    {
                        _unitOfWork.DiscardChanges();
                        return RecordOperationsPickupStopResponse.Failure(OperationsDeliveryErrors.NotFound);
                    }

                    pickup.PaidToDriver(invoice.Id, utcNow);
                }
            }
            catch (DomainException exception)
            {
                _unitOfWork.DiscardChanges();
                return RecordOperationsPickupStopResponse.Failure(exception.Error);
            }

            if (await _booking.TrackAsync(pickup, OperationsTrackingCodes.DoorPickupCollected,
                new Dictionary<string, string>(StringComparer.Ordinal) { ["pieces"] = request.Pieces.ToString(System.Globalization.CultureInfo.InvariantCulture) }, "collected", userId,
                view.Warehouse.Code, cancellationToken) is { } untracked)
            {
                _unitOfWork.DiscardChanges();
                return RecordOperationsPickupStopResponse.Failure(untracked);
            }

            await _booking.NotifyProgressAsync(pickup, OperationsCollectionNotice.PickedUp, request.PortalSlug, cancellationToken);
            _audit.Record(userId, "ops.collections.picked_up", nameof(OperationsCollectionRequest), pickup.Id, after: new
            {
                pickup.Number, route = view.Route.Number, pieces = request.Pieces, signed = signature is not null, photo = photo is not null, sheet = fromSheet, cash
            });
            RecordOperationsPickupStopResponse response = await SaveAsync(stop.Id, OperationsStopStatus.Delivered, cancellationToken);
            committed = response.Succeeded;
            return response;
        }
        finally
        {
            if (!committed)
            {
                foreach (string file in saved)
                {
                    await _files.DeleteAsync(context.RequiredTenantId, file, CancellationToken.None);
                }
            }
        }
    }

    private async Task<RecordOperationsPickupStopResponse> SaveAsync(Guid stopId, OperationsStopStatus wanted, CancellationToken cancellationToken)
    {
        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return RecordOperationsPickupStopResponse.Success();
        }

        // A double click: recorded by the first.
        _unitOfWork.DiscardChanges();
        return await _routes.FindStopAsync(stopId, cancellationToken) is { } saved && saved.Status == wanted
            ? RecordOperationsPickupStopResponse.Success()
            : RecordOperationsPickupStopResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
