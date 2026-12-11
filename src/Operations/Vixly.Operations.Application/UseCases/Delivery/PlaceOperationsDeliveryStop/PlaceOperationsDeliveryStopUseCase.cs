using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Delivery;
using Vixly.Operations.Application.Locations;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Delivery;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Delivery.PlaceOperationsDeliveryStop;

// =========================================================
// FILE: PlaceOperationsDeliveryStopUseCase.cs
//
// PURPOSE:
// Puts a stop's address on the map by hand (driver and customer apps design 2026-12-10, section 4.1).
//
// RESPONSIBILITIES:
// - The planner places it on the map; the route's driver saves the place where they stand, at the door
// - Keep the place for the address, so later routes to it use it too
//
// IMPORTANT NOTES:
// - ops.delivery.plan at the route's warehouse, or its own driver while the route is out
// - Not on a route that is settled or cancelled
// - A place set by hand wins over the map service
// =========================================================
public sealed class PlaceOperationsDeliveryStopUseCase
{
    private readonly OperationsDeliveryDesk _desk;

    private readonly OperationsAddressPoints _points;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public PlaceOperationsDeliveryStopUseCase(OperationsDeliveryDesk desk, OperationsAddressPoints points, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork)
    {
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _points = points ?? throw new ArgumentNullException(nameof(points));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<PlaceOperationsDeliveryStopResponse> ExecuteAsync(OperationsAuthorizationContext context, PlaceOperationsDeliveryStopRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, OperationsDeliveryRouteView? view, bool planner, Error? refused) = await _desk.RouteForAsync(context, request.RouteId, cancellationToken);

        if (refused is not null || view is null)
        {
            return PlaceOperationsDeliveryStopResponse.Failure(refused ?? OperationsDeliveryErrors.NotFound);
        }

        if (view.Route.Status is OperationsRouteStatus.Settled or OperationsRouteStatus.Cancelled || (!planner && view.Route.Status != OperationsRouteStatus.Out))
        {
            return PlaceOperationsDeliveryStopResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (view.Stops.FirstOrDefault(stop => stop.Id == request.StopId) is not { } stop || OperationsDeliveryDesk.AddressOf(view, stop) is not { } address)
        {
            return PlaceOperationsDeliveryStopResponse.Failure(OperationsDeliveryErrors.NotFound);
        }

        try
        {
            await _points.PlaceAsync(context.RequiredTenantId, address, request.Latitude, request.Longitude, access!.User.Id, cancellationToken);
        }
        catch (DomainException exception)
        {
            _unitOfWork.DiscardChanges();
            return PlaceOperationsDeliveryStopResponse.Failure(exception.Error);
        }

        _audit.Record(access.User.Id, "ops.delivery.stop_placed", nameof(OperationsDeliveryRoute), view.Route.Id, after: new { stop = stop.Id, by = planner ? "planner" : "driver" });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return PlaceOperationsDeliveryStopResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return PlaceOperationsDeliveryStopResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
