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

namespace Vixly.Operations.Application.UseCases.Collections.ListOperationsDoorPickups;

// =========================================================
// FILE: ListOperationsDoorPickupsUseCase.cs
//
// PURPOSE:
// The pickup desk: door pickups by date and area.
//
// RESPONSIBILITIES:
// - Check who asks and that door pickup is offered, then do the work
//
// IMPORTANT NOTES:
// - Staff: ops.door_pickups.manage
// - Two weeks from today unless asked; at most about two months
// =========================================================
public sealed class ListOperationsDoorPickupsUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsCollectionBooking _booking;

    private readonly IOperationsCollectionRequestRepository _requests;

    private readonly IOperationsCollectionAreaRepository _areas;

    public ListOperationsDoorPickupsUseCase(
        OperationsAccess access,
        OperationsCollectionBooking booking,
        IOperationsCollectionRequestRepository requests,
        IOperationsCollectionAreaRepository areas)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _booking = booking ?? throw new ArgumentNullException(nameof(booking));
        _requests = requests ?? throw new ArgumentNullException(nameof(requests));
        _areas = areas ?? throw new ArgumentNullException(nameof(areas));
    }

    public async Task<ListOperationsDoorPickupsResponse> ExecuteAsync(OperationsAuthorizationContext context, ListOperationsDoorPickupsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? denied) = await _access.RequireAsync(context, OperationsPermissions.DoorPickupsManage, false, cancellationToken);

        if (denied is not null)
        {
            return ListOperationsDoorPickupsResponse.Failure(denied);
        }

        if (await _booking.RefusedAsync(context.RequiredTenantId, cancellationToken) == OperationsCommonErrors.NotInPlan)
        {
            return ListOperationsDoorPickupsResponse.Failure(OperationsCommonErrors.NotInPlan);
        }

        DateOnly today = DateOnly.FromDateTime(await _booking.LocalNowAsync(cancellationToken));
        string show = Shows.Contains(request.Show ?? string.Empty, StringComparer.Ordinal) ? request.Show! : All;

        // What is missed or still to receive looks back four weeks (and forward to the routes already out) unless chosen.
        DateOnly from = request.From ?? (show is Missed or ToReceive ? today.AddDays(-28) : today);
        DateOnly to = request.To is { } end && end >= from && end <= from.AddDays(62) ? end : show is Missed or ToReceive ? today.AddDays(31) : from.AddDays(13);
        IReadOnlyList<OperationsCollectionRequest> found = await _requests.ListAsync(from, to, request.AreaId, cancellationToken, show switch
        {
            Waiting => new[] { OperationsCollectionStatus.Requested },
            OnRoute => new[] { OperationsCollectionStatus.Scheduled },
            Missed => new[] { OperationsCollectionStatus.Missed },
            ToReceive => new[] { OperationsCollectionStatus.PickedUp },
            Received => new[] { OperationsCollectionStatus.Received },
            _ => null
        });
        IReadOnlyList<OperationsCollectionAreaView> areas = (await _areas.ListAsync(cancellationToken)).Select(area => OperationsCollectionAreaView.Of(area, string.Empty)).ToList();
        return ListOperationsDoorPickupsResponse.Success(await _booking.RowsAsync(found, false, cancellationToken), areas, from, to, show);
    }

    public const string All = "all";

    public const string Waiting = "waiting";

    public const string OnRoute = "on_route";

    public const string Missed = "missed";

    public const string ToReceive = "to_receive";

    public const string Received = "received";

    public static IReadOnlyList<string> Shows { get; } = new[] { All, Waiting, OnRoute, Missed, ToReceive, Received };
}
