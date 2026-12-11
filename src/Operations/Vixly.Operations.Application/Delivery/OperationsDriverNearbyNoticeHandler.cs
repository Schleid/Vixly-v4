using System.Globalization;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Delivery;
using Vixly.Operations.Domain.Messaging;

namespace Vixly.Operations.Application.Delivery;

// =========================================================
// FILE: OperationsDriverNearbyNoticeHandler.cs
//
// PURPOSE:
// Tells the customer the driver is about N minutes from their stop (driver and customer apps design 2026-12-10, section 4.3; A-9, A-14).
//
// RESPONSIBILITIES:
// - Find the customer of the stop: the shipment's for a delivery, the request's for a door pickup
// - Make the stop's private tracking link and send it by text, email or both, as the company chose
//
// IMPORTANT NOTES:
// - Nothing when the route is no longer out, the stop is done, or the customer is not active
// - A retry makes a new link; the previous one of this notice stops (the "out for delivery" link keeps working)
// =========================================================
public sealed class OperationsDriverNearbyNoticeHandler : IOperationsOutboxHandler
{
    private readonly IOperationsDriverTrackingRepository _tracking;

    private readonly IOperationsReceivingRepository _receiving;

    private readonly IOperationsCollectionRequestRepository _requests;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsSecretGenerator _secrets;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public OperationsDriverNearbyNoticeHandler(IOperationsDriverTrackingRepository tracking, IOperationsReceivingRepository receiving, IOperationsCollectionRequestRepository requests,
        IOperationsCustomerRepository customers, IOperationsSettingsRepository settings, OperationsCustomerAccounts accounts, IOperationsSecretGenerator secrets,
        IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _tracking = tracking ?? throw new ArgumentNullException(nameof(tracking));
        _receiving = receiving ?? throw new ArgumentNullException(nameof(receiving));
        _requests = requests ?? throw new ArgumentNullException(nameof(requests));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _secrets = secrets ?? throw new ArgumentNullException(nameof(secrets));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public string MessageType => OperationsDriverNearbyNotice.MessageType;

    public async Task HandleAsync(OperationsOutboxMessage message, CancellationToken cancellationToken)
    {
        OperationsDriverNearbyNotice notice = OperationsOutboxWriter.Read<OperationsDriverNearbyNotice>(message);

        if (string.IsNullOrWhiteSpace(notice.PortalSlug) || await _tracking.FindStopAsync(notice.StopId, cancellationToken) is not { } found
            || found.Route.Status != OperationsRouteStatus.Out || found.Stop.IsDone)
        {
            return;
        }

        (Guid customerId, string number)? whose = found.Stop.IsPickup
            ? found.Stop.CollectionRequestId is { } requestId && await _requests.GetAsync(requestId, cancellationToken) is { } request ? (request.CustomerId, request.Number) : null
            : await _receiving.GetShipmentAsync(found.Stop.ShipmentId, cancellationToken) is { } shipment ? (shipment.CustomerId, shipment.Number ?? string.Empty) : null;

        if (whose is null || await _customers.GetAsync(whose.Value.customerId, cancellationToken) is not { Status: OperationsCustomerStatus.Active } customer)
        {
            return;
        }

        string token = OperationsDriverTracking.NewToken();
        found.Stop.TrackNear(_secrets.HashToken(token), _timeProvider.GetUtcNow());
        string page = await _unitOfWork.SaveChangesAsync(cancellationToken) ? "/customer/track/" + token : found.Stop.IsPickup ? "/customer/pickups" : "/customer/shipments";
        bool alsoByEmail = (await _settings.FindAsync(cancellationToken))?.DriverNearbyChannel == OperationsDriverNearbyChannel.Both;
        Dictionary<string, string> extra = new(StringComparer.Ordinal)
        {
            ["number"] = whose.Value.number,
            ["minutes"] = Math.Max(1, notice.Minutes).ToString(CultureInfo.InvariantCulture)
        };

        await _accounts.SendAsync(customer, OperationsCustomerMailKind.DriverNearby, _accounts.PortalPage(notice.PortalSlug, page), extra,
            new Dictionary<string, string>(StringComparer.Ordinal), cancellationToken, alsoByEmail: alsoByEmail);
    }
}
