using System.Globalization;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Messaging;

namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsCollectionNoticeHandler.cs
//
// PURPOSE:
// Emails the customer that a door pickup was booked, moved or cancelled (door pickup design 2026-12-01, section 4.4).
//
// RESPONSIBILITIES:
// - Read the request and the customer; send the email in the customer’s language with the number, date, hours and address
//
// IMPORTANT NOTES:
// - An inactive customer gets nothing
// - The link opens the customer’s pickups on the portal; "on the way" links to the driver for that day instead (A-9), like a delivery
// =========================================================
public sealed class OperationsCollectionNoticeHandler : IOperationsOutboxHandler
{
    private readonly IOperationsCollectionRequestRepository _requests;

    private readonly IOperationsCollectionAreaRepository _areas;

    private readonly IOperationsCustomerRepository _customers;

    private readonly OperationsCustomerAccounts _accounts;

    private readonly IOperationsDriverTrackingRepository _tracking;

    private readonly IOperationsSecretGenerator _secrets;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public OperationsCollectionNoticeHandler(IOperationsCollectionRequestRepository requests, IOperationsCollectionAreaRepository areas, IOperationsCustomerRepository customers,
        OperationsCustomerAccounts accounts, IOperationsDriverTrackingRepository tracking, IOperationsSecretGenerator secrets, IOperationsUnitOfWork unitOfWork)
    {
        _tracking = tracking ?? throw new ArgumentNullException(nameof(tracking));
        _secrets = secrets ?? throw new ArgumentNullException(nameof(secrets));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _requests = requests ?? throw new ArgumentNullException(nameof(requests));
        _areas = areas ?? throw new ArgumentNullException(nameof(areas));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
    }

    public string MessageType => OperationsCollectionNotice.MessageType;

    public async Task HandleAsync(OperationsOutboxMessage message, CancellationToken cancellationToken)
    {
        OperationsCollectionNotice notice = OperationsOutboxWriter.Read<OperationsCollectionNotice>(message);

        if (await _requests.GetAsync(notice.RequestId, cancellationToken) is not { } request
            || await _customers.GetAsync(request.CustomerId, cancellationToken) is not { Status: OperationsCustomerStatus.Active } customer)
        {
            return;
        }

        OperationsCustomerMailKind kind = notice.What switch
        {
            OperationsCollectionNotice.Moved => OperationsCustomerMailKind.PickupMoved,
            OperationsCollectionNotice.Cancelled => OperationsCustomerMailKind.PickupCancelled,
            OperationsCollectionNotice.OnTheWay => OperationsCustomerMailKind.PickupOnTheWay,
            OperationsCollectionNotice.PickedUp => OperationsCustomerMailKind.PickupCollected,
            OperationsCollectionNotice.Missed => OperationsCustomerMailKind.PickupMissed,
            OperationsCollectionNotice.Received => OperationsCustomerMailKind.PickupReceived,
            OperationsCollectionNotice.Withdrawn => OperationsCustomerMailKind.PickupWithdrawn,
            _ => OperationsCustomerMailKind.PickupBooked
        };
        OperationsCollectionArea? area = await _areas.GetAsync(request.AreaId, cancellationToken);
        Dictionary<string, string> extra = new(StringComparer.Ordinal)
        {
            ["number"] = request.Number,
            ["date"] = request.PickupDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["hours"] = request.ReadyFrom.ToString("HH:mm", CultureInfo.InvariantCulture) + " – " + (area?.WindowTo ?? request.ReadyFrom).ToString("HH:mm", CultureInfo.InvariantCulture),
            ["address"] = OperationsCollectionBooking.AddressLine(request.Address),
            ["pieces"] = (request.PiecesTaken ?? request.Pieces).ToString(CultureInfo.InvariantCulture),
            ["reason"] = request.CancelReason ?? request.MissNote ?? string.Empty
        };

        // Words the mailer looks up in the customer's language: why a pickup was missed.
        Dictionary<string, string> worded = new(StringComparer.Ordinal);

        if (kind == OperationsCustomerMailKind.PickupMissed && request.MissReason is { } miss)
        {
            worded["miss"] = "ui.door_pickups.miss." + miss;
        }

        string page = kind is OperationsCustomerMailKind.PickupMissed or OperationsCustomerMailKind.PickupWithdrawn ? "/customer/pickups/new" : "/customer/pickups";

        // Driver and customer apps (2026-12-10, A-9): the pickup customer follows the driver for that day too; a retry makes a new link.
        if (kind == OperationsCustomerMailKind.PickupOnTheWay && await _tracking.FindOutPickupStopAsync(request.Id, cancellationToken) is { } stop)
        {
            string token = Vixly.Operations.Application.Delivery.OperationsDriverTracking.NewToken();
            stop.Stop.Track(_secrets.HashToken(token), DateTimeOffset.UtcNow);

            if (await _unitOfWork.SaveChangesAsync(cancellationToken))
            {
                page = "/customer/track/" + token;
            }
        }

        await _accounts.SendAsync(customer, kind, _accounts.PortalPage(notice.PortalSlug, page), extra, worded, cancellationToken);
    }
}
