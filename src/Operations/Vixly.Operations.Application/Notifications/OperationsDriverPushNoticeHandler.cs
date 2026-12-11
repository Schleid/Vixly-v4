using System.Globalization;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Delivery;
using Vixly.Operations.Domain.Messaging;
using Vixly.Operations.Domain.Notifications;

namespace Vixly.Operations.Application.Notifications;

// =========================================================
// FILE: OperationsDriverPushNoticeHandler.cs
//
// PURPOSE:
// Sends a driver's push notification to their phones (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Word it in the driver's language with the route's number and date; it opens the route page
// - Forget the tokens the push service says are gone
//
// IMPORTANT NOTES:
// - Nothing when push is off, the driver is no longer active, or the route is settled or cancelled
// - Best effort: a failed send is not retried (the driver's pages show the same)
// =========================================================
public sealed class OperationsDriverPushNoticeHandler : IOperationsOutboxHandler
{
    private readonly IOperationsPushSender _sender;

    private readonly IOperationsPushTokenRepository _tokens;

    private readonly IOperationsUserRepository _users;

    private readonly IOperationsDeliveryRepository _routes;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public OperationsDriverPushNoticeHandler(IOperationsPushSender sender, IOperationsPushTokenRepository tokens, IOperationsUserRepository users, IOperationsDeliveryRepository routes,
        IOperationsUnitOfWork unitOfWork)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        _tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _routes = routes ?? throw new ArgumentNullException(nameof(routes));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public string MessageType => OperationsDriverPushNotice.MessageType;

    public async Task HandleAsync(OperationsOutboxMessage message, CancellationToken cancellationToken)
    {
        OperationsDriverPushNotice notice = OperationsOutboxWriter.Read<OperationsDriverPushNotice>(message);

        if (!_sender.IsConfigured || await _users.GetAsync(notice.UserId, cancellationToken) is not { } user || !user.Account.IsActive
            || await _routes.FindByIdAsync(notice.RouteId, cancellationToken) is not { } route || route.Status is OperationsRouteStatus.Settled or OperationsRouteStatus.Cancelled
            || route.DriverUserId != user.Id)
        {
            return;
        }

        Dictionary<string, string> values = new(StringComparer.Ordinal)
        {
            ["number"] = route.Number,
            ["date"] = route.ServiceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        };
        bool forgot = false;

        foreach (OperationsPushToken token in await _tokens.ListForUserAsync(user.Id, cancellationToken))
        {
            OperationsPushResult result = await _sender.SendAsync(new OperationsPushMessage(token.Token, "driver." + notice.What, user.PreferredLanguage, values,
                "/staff/delivery/routes/" + route.Id), cancellationToken);

            if (result == OperationsPushResult.Gone)
            {
                _tokens.Remove(token);
                forgot = true;
            }
        }

        if (forgot)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
