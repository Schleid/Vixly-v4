using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Plans;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Collections;

namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsDoorPickupWithdrawals.cs
//
// PURPOSE:
// When a company's plan no longer has door pickup, its pickups not yet on a route are cancelled (door pickup design 2026-12-01, section 4.9).
//
// RESPONSIBILITIES:
// - For one company: when its plan lacks door pickup, cancel each request on no route and email its customer
//
// IMPORTANT NOTES:
// - Pickups already on a route are finished: the driver records them and they are received
// - Platform silent: the plan features stay on, so nothing is cancelled by mistake
// - Runs inside the company's scope; the worker calls it company by company
// =========================================================
public sealed class OperationsDoorPickupWithdrawals
{
    private const int Batch = 200;

    private readonly IOperationsPlanFeatures _features;

    private readonly IOperationsCollectionRequestRepository _requests;

    private readonly OperationsOutboxWriter _outbox;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly OperationsCollectionBooking _booking;

    public OperationsDoorPickupWithdrawals(IOperationsPlanFeatures features, IOperationsCollectionRequestRepository requests, OperationsOutboxWriter outbox, IOperationsUnitOfWork unitOfWork,
        OperationsCollectionBooking booking)
    {
        _booking = booking ?? throw new ArgumentNullException(nameof(booking));
        _features = features ?? throw new ArgumentNullException(nameof(features));
        _requests = requests ?? throw new ArgumentNullException(nameof(requests));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    // The number of pickups cancelled.
    public async Task<int> RunAsync(Guid tenantId, string? portalSlug, DateTimeOffset utcNow, CancellationToken cancellationToken)
    {
        if ((await _features.GetAsync(tenantId, cancellationToken)).Includes(OperationsPlanModules.DoorPickup))
        {
            return 0;
        }

        IReadOnlyList<OperationsCollectionRequest> requests = await _requests.ListRequestedForUpdateAsync(Batch, cancellationToken);

        foreach (OperationsCollectionRequest request in requests)
        {
            request.Withdraw(utcNow);

            if (await _booking.TrackAsync(request, Vixly.Operations.Domain.Tracking.OperationsTrackingCodes.DoorPickupCancelled, new Dictionary<string, string>(StringComparer.Ordinal),
                "withdrawn", null, null, cancellationToken, bySystem: true) is not null)
            {
                _unitOfWork.DiscardChanges();
                return 0;
            }

            if (!string.IsNullOrWhiteSpace(portalSlug))
            {
                _outbox.Write(OperationsCollectionNotice.MessageType, tenantId, request.Id, new OperationsCollectionNotice(request.Id, OperationsCollectionNotice.Withdrawn, portalSlug));
            }
        }

        if (requests.Count == 0)
        {
            return 0;
        }

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return requests.Count;
        }

        _unitOfWork.DiscardChanges();
        return 0;
    }
}
