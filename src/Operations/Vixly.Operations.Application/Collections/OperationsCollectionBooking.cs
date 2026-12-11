using System.Globalization;
using Vixly.Operations.Application.Messaging;
using Vixly.Operations.Application.Plans;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Settings;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Customers;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;
using Vixly.Operations.Domain.Shipments;
using Vixly.Operations.Domain.Tracking;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsCollectionBooking.cs
//
// PURPOSE:
// Books, moves and cancels door pickups for the portal and the pickup desk alike (door pickup design 2026-12-01, sections 4.3 to 4.5).
//
// RESPONSIBILITIES:
// - Check that door pickup is offered (plan and setting)
// - Find the area of an address, its open dates and whether each is full
// - Book, move and cancel, and write the customer’s email notice
// - Turn requests into rows
//
// IMPORTANT NOTES:
// - Dates in the company’s time zone; a date is bookable before the area’s cut-off and while under its pickups per day
// - The shipment must be the customer’s, open, and leave from the area’s warehouse
// - The caller saves
// =========================================================
public sealed class OperationsCollectionBooking
{
    private readonly IOperationsPlanFeatures _features;

    private readonly Vixly.Operations.Application.Tracking.OperationsTracker _tracker;

    private readonly IOperationsSettingsRepository _settings;

    private readonly IOperationsChargeRepository _charges;

    private readonly IOperationsCollectionAreaRepository _areas;

    private readonly IOperationsCollectionRequestRepository _requests;

    private readonly IOperationsReceivingRepository _receiving;

    private readonly IOperationsLocationRepository _locations;

    private readonly IOperationsCustomerRepository _customers;

    private readonly OperationsNumbering _numbering;

    private readonly OperationsOutboxWriter _outbox;

    private readonly TimeProvider _timeProvider;

    public OperationsCollectionBooking(
        IOperationsPlanFeatures features,
        IOperationsSettingsRepository settings,
        IOperationsCollectionAreaRepository areas,
        IOperationsCollectionRequestRepository requests,
        IOperationsReceivingRepository receiving,
        IOperationsLocationRepository locations,
        IOperationsCustomerRepository customers,
        OperationsNumbering numbering,
        OperationsOutboxWriter outbox,
        TimeProvider timeProvider,
        Vixly.Operations.Application.Tracking.OperationsTracker tracker,
        IOperationsChargeRepository charges)
    {
        _charges = charges ?? throw new ArgumentNullException(nameof(charges));
        _tracker = tracker ?? throw new ArgumentNullException(nameof(tracker));
        _features = features ?? throw new ArgumentNullException(nameof(features));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _areas = areas ?? throw new ArgumentNullException(nameof(areas));
        _requests = requests ?? throw new ArgumentNullException(nameof(requests));
        _receiving = receiving ?? throw new ArgumentNullException(nameof(receiving));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _numbering = numbering ?? throw new ArgumentNullException(nameof(numbering));
        _outbox = outbox ?? throw new ArgumentNullException(nameof(outbox));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public DateTimeOffset UtcNow => _timeProvider.GetUtcNow();

    // Null when offered; otherwise why not (not in the plan, or the company does not offer it).
    public async Task<Error?> RefusedAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        if (!(await _features.GetAsync(tenantId, cancellationToken)).Includes(OperationsPlanModules.DoorPickup))
        {
            return OperationsCommonErrors.NotInPlan;
        }

        return (await _settings.FindAsync(cancellationToken))?.DoorPickupOffered == true ? null : OperationsCollectionErrors.NotOffered;
    }

    public async Task<DateTime> LocalNowAsync(CancellationToken cancellationToken) =>
        OperationsCollectionClock.LocalNow((await _settings.FindAsync(cancellationToken))?.TimeZone, UtcNow);

    public async Task<OperationsCollectionArea?> AreaForAsync(string? postalCode, string? city, CancellationToken cancellationToken) =>
        (await _areas.ListAsync(cancellationToken)).FirstOrDefault(area => area.IsActive && area.Covers(postalCode, city));

    public async Task<IReadOnlyList<OperationsCollectionDate>> DatesAsync(OperationsCollectionArea area, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(area);

        IReadOnlyList<DateOnly> open = area.OpenDates(await LocalNowAsync(cancellationToken));

        if (open.Count == 0)
        {
            return Array.Empty<OperationsCollectionDate>();
        }

        IReadOnlyDictionary<DateOnly, int> booked = area.Capacity is null
            ? new Dictionary<DateOnly, int>()
            : await _requests.CountByDateAsync(area.Id, open[0], open[^1], cancellationToken);
        return open.Select(date => new OperationsCollectionDate(date, area.Capacity is { } capacity && booked.TryGetValue(date, out int count) && count >= capacity)).ToList();
    }

    public async Task<OperationsCollectionOptions> OptionsAsync(OperationsCustomer customer, string? postalCode, string? city, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customer);

        string currency = (await _settings.FindAsync(cancellationToken))?.CurrencyCode ?? OperationsTenantSettings.DefaultCurrency;
        bool asked = !string.IsNullOrWhiteSpace(postalCode) || !string.IsNullOrWhiteSpace(city);
        OperationsCollectionArea? area = asked ? await AreaForAsync(postalCode, city, cancellationToken) : null;

        if (area is null)
        {
            return new OperationsCollectionOptions(null, Array.Empty<OperationsCollectionDate>(), Array.Empty<OperationsCollectionShipmentChoice>(), asked, currency);
        }

        string warehouse = (await _locations.ListWarehousesAsync(cancellationToken)).FirstOrDefault(item => item.Id == area.WarehouseId)?.Name ?? string.Empty;
        IReadOnlyList<OperationsCollectionShipmentChoice> shipments = (await _receiving.ListCustomerShipmentsAsync(customer.Id, cancellationToken))
            .Where(shipment => shipment.Status == OperationsShipmentStatus.Open && shipment.OriginWarehouseId == area.WarehouseId)
            .OrderByDescending(shipment => shipment.CreatedUtc)
            .Select(shipment => new OperationsCollectionShipmentChoice(shipment.Id, Label(shipment)))
            .ToList();
        return new OperationsCollectionOptions(OperationsCollectionAreaView.Of(area, warehouse), await DatesAsync(area, cancellationToken), shipments, false, currency)
        {
            Kinds = await KindsAsync(cancellationToken)
        };
    }

    public async Task<(OperationsCollectionRequest? Request, Error? Error)> BookAsync(Guid tenantId, OperationsCustomer customer, OperationsCollectionDraft draft, Guid? bookedByUserId,
        string? portalSlug, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(draft);

        // The address is in the area's country: the warehouse the goods go to is there.
        OperationsCollectionArea? area = await AreaForAsync(draft.PostalCode, draft.City, cancellationToken);

        if (area is null)
        {
            return (null, OperationsCollectionErrors.NotCovered);
        }

        string country = (await _locations.ListWarehousesAsync(cancellationToken)).FirstOrDefault(item => item.Id == area.WarehouseId)?.Address.CountryCode ?? string.Empty;
        OperationsPostalAddress address;

        try
        {
            address = OperationsPostalAddress.Create(draft.Line1, draft.Line2, draft.City, draft.Region, draft.PostalCode, country);
        }
        catch (DomainException exception)
        {
            return (null, exception.Error);
        }

        if (await DateRefusedAsync(area, draft.Date, null, cancellationToken) is { } closed)
        {
            return (null, closed);
        }

        OperationsShipment? shipment = await _receiving.GetShipmentAsync(draft.ShipmentId, cancellationToken);

        if (shipment is null || shipment.CustomerId != customer.Id || shipment.Status != OperationsShipmentStatus.Open || shipment.OriginWarehouseId != area.WarehouseId)
        {
            return (null, OperationsCollectionErrors.ShipmentInvalid);
        }

        // Owner, 2026-12-02: the pieces by kind, when given, from the company's active item types; the pieces are then their total.
        List<OperationsCollectionKindDraft> lines = draft.Kinds.Where(line => line.Count > 0 && line.ItemTypeId != Guid.Empty).ToList();
        Dictionary<Guid, string> names = lines.Count == 0 ? new Dictionary<Guid, string>() : (await KindsAsync(cancellationToken)).ToDictionary(kind => kind.Id, kind => kind.Name);

        if (lines.Any(line => !names.ContainsKey(line.ItemTypeId)))
        {
            return (null, OperationsCollectionErrors.KindsInvalid);
        }

        int pieces = lines.Count == 0 ? draft.Pieces : lines.Sum(line => Math.Min(line.Count, OperationsCollectionRequest.MaxPieces + 1));

        try
        {
            OperationsCollectionRequest request = OperationsCollectionRequest.Book(tenantId, await _numbering.NextAsync(OperationsNumberKind.Pickup, cancellationToken), customer.Id, shipment.Id,
                area, draft.Date, draft.ReadyFrom, address, draft.Phone, pieces, draft.Weight, draft.Contents, draft.Note, bookedByUserId, draft.RequestKey, UtcNow);
            request.DescribePieces(lines.Select(line => new OperationsCollectionPieceKind(line.ItemTypeId, names[line.ItemTypeId], line.Count)).ToList(), UtcNow);
            _requests.Add(request);
            Notify(request, OperationsCollectionNotice.Booked, portalSlug);

            // Step 3: the shipment's history shows the pickup booked (its goods have no parcels yet).
            if (await TrackAsync(request, OperationsTrackingCodes.DoorPickupBooked, new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["date"] = request.PickupDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                }, "booked", bookedByUserId, null, cancellationToken) is { } refused)
            {
                return (null, refused);
            }

            return (request, null);
        }
        catch (DomainException exception)
        {
            return (null, exception.Error);
        }
    }

    // A date the area serves, still before its cut-off, and not full (a request moving within the same date does not count itself).
    public async Task<Error?> DateRefusedAsync(OperationsCollectionArea area, DateOnly date, OperationsCollectionRequest? moving, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(area);

        OperationsCollectionDate? open = (await DatesAsync(area, cancellationToken)).FirstOrDefault(item => item.Date == date);
        return open is null ? OperationsCollectionErrors.DateClosed : open.Full && moving?.PickupDate != date ? OperationsCollectionErrors.DateFull : null;
    }

    // The customer may change a request only while it is requested and before its area's cut-off.
    public async Task<bool> CustomerMayChangeAsync(OperationsCollectionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return request.Status == OperationsCollectionStatus.Requested && await _areas.GetAsync(request.AreaId, cancellationToken) is { } area
            && await LocalNowAsync(cancellationToken) < area.Deadline(request.PickupDate);
    }

    public void Notify(OperationsCollectionRequest request, string what, string? portalSlug)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!string.IsNullOrWhiteSpace(portalSlug))
        {
            _outbox.Write(OperationsCollectionNotice.MessageType, request.TenantId, request.Id, new OperationsCollectionNotice(request.Id, what, portalSlug));
        }
    }

    // Owner, 2026-12-02: the company's active item types, by name.
    public async Task<IReadOnlyList<OperationsCollectionKindChoice>> KindsAsync(CancellationToken cancellationToken) =>
        (await _charges.ListItemTypesAsync(cancellationToken)).Where(type => type.IsActive).OrderBy(type => type.Name, StringComparer.CurrentCultureIgnoreCase)
            .Select(type => new OperationsCollectionKindChoice(type.Id, type.Name)).ToList();

    // Step 3: an event on the request's shipment; by staff when a person is named, else by the customer (booking) or the system.
    public async Task<Error?> TrackAsync(OperationsCollectionRequest request, string code, IReadOnlyDictionary<string, string> arguments, string step, Guid? userId, string? locationCode,
        CancellationToken cancellationToken, bool bySystem = false)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(arguments);
        Dictionary<string, string> values = new(arguments, StringComparer.Ordinal) { ["number"] = request.Number };
        (OperationsTrackingActor actor, OperationsTrackingSource source) = userId is not null
            ? (OperationsTrackingActor.Staff, OperationsTrackingSource.Manual)
            : bySystem ? (OperationsTrackingActor.System, OperationsTrackingSource.System) : (OperationsTrackingActor.Customer, OperationsTrackingSource.Customer);
        OperationsTrackingDraft draft = new(OperationsTrackingSubject.Shipment, request.ShipmentId, code, values, UtcNow, "pickup:" + step + ":" + request.Id.ToString("N"), actor, source)
        {
            ActorUserId = userId,
            LocationCode = locationCode
        };
        return (await _tracker.RecordAsync(draft, cancellationToken)).Error;
    }

    // Step 3: the progress emails, when the company sends them.
    public async Task NotifyProgressAsync(OperationsCollectionRequest request, string what, string? portalSlug, CancellationToken cancellationToken)
    {
        OperationsDoorPickupNotices wanted = what switch
        {
            OperationsCollectionNotice.OnTheWay => OperationsDoorPickupNotices.OnTheWay,
            OperationsCollectionNotice.PickedUp => OperationsDoorPickupNotices.PickedUp,
            OperationsCollectionNotice.Missed => OperationsDoorPickupNotices.Missed,
            OperationsCollectionNotice.Received => OperationsDoorPickupNotices.Received,
            _ => OperationsDoorPickupNotices.None
        };

        if (wanted == OperationsDoorPickupNotices.None || ((await _settings.FindAsync(cancellationToken))?.DoorPickupNotices ?? OperationsDoorPickupNotices.All).HasFlag(wanted))
        {
            Notify(request, what, portalSlug);
        }
    }

    public async Task<IReadOnlyList<OperationsCollectionRow>> RowsAsync(IReadOnlyList<OperationsCollectionRequest> requests, bool forCustomer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requests);

        if (requests.Count == 0)
        {
            return Array.Empty<OperationsCollectionRow>();
        }

        string currency = (await _settings.FindAsync(cancellationToken))?.CurrencyCode ?? OperationsTenantSettings.DefaultCurrency;
        Dictionary<Guid, OperationsCollectionArea> areas = (await _areas.ListAsync(cancellationToken)).ToDictionary(area => area.Id);
        Dictionary<Guid, OperationsShipment> shipments = (await _receiving.ListShipmentsAsync(requests.Select(request => request.ShipmentId).Distinct().ToList(), cancellationToken))
            .ToDictionary(shipment => shipment.Id);
        DateTime localNow = await LocalNowAsync(cancellationToken);
        List<OperationsCollectionRow> rows = new();

        foreach (OperationsCollectionRequest request in requests)
        {
            areas.TryGetValue(request.AreaId, out OperationsCollectionArea? area);
            OperationsCustomer? customer = forCustomer ? null : await _customers.GetAsync(request.CustomerId, cancellationToken);
            bool changeable = request.Status == OperationsCollectionStatus.Requested && (!forCustomer || (area is not null && localNow < area.Deadline(request.PickupDate)));
            rows.Add(new OperationsCollectionRow(request.Id, request.Number, request.PickupDate, request.ReadyFrom, area?.WindowTo ?? request.ReadyFrom, area?.Name ?? string.Empty,
                AddressLine(request.Address), request.Phone, request.Pieces, request.Weight, request.Contents, request.Note, request.Status, request.CancelReason,
                Done(request) ? request.ChargeDue : request.FeeFor(request.Pieces), currency, customer?.FullName ?? string.Empty, customer?.Code,
                shipments.TryGetValue(request.ShipmentId, out OperationsShipment? shipment) ? Label(shipment) : null, changeable)
            {
                PiecesTaken = request.PiecesTaken, MissReason = request.MissReason, MissNote = request.MissNote, Withdrawn = request.Withdrawn, ShipmentId = request.ShipmentId,
                OnRoute = request.RouteId is not null, Billed = request.InvoiceId is not null, Kinds = request.KindsLine, PaidAtDoor = request.PaidAtDoor
            });
        }

        return rows;
    }

    // Picked up, received or missed: the price is what is owed now.
    private static bool Done(OperationsCollectionRequest request) =>
        request.Status is OperationsCollectionStatus.PickedUp or OperationsCollectionStatus.Received or OperationsCollectionStatus.Missed;

    public static string AddressLine(OperationsPostalAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);

        return string.Join(", ", new[] { address.Line1, address.Line2, address.City, address.Region, address.PostalCode }.Where(part => !string.IsNullOrWhiteSpace(part)));
    }

    private static string Label(OperationsShipment shipment) =>
        shipment.Number ?? shipment.CreatedUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + (shipment.DestinationCountryCode is { } country ? " → " + country : string.Empty);
}
