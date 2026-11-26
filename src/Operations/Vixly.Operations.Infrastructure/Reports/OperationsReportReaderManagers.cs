using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Reports;
using Vixly.Operations.Domain.Arrivals;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Charges;
using Vixly.Operations.Domain.Delivery;
using Vixly.Operations.Domain.Tracking;
using Vixly.Operations.Infrastructure.Persistence;
using static Vixly.Operations.Infrastructure.Reports.OperationsReportReader;

namespace Vixly.Operations.Infrastructure.Reports;

// =========================================================
// FILE: OperationsReportReaderManagers.cs
//
// PURPOSE:
// Reports for warehouse and branch managers: arrivals, pickups, pickup releases, deliveries and delivery failures (owner, 2026-11-07; design R-1 to R-3).
//
// RESPONSIBILITIES:
// - Arrivals: one line per dispatch received at the warehouses, or one per warehouse
// - Pickups: ready and collected per day or warehouse, storage billed, and what waits now by age
// - Pickup releases: one line per release, with who collected and the clerk who released
// - Deliveries: per driver, warehouse or day; delivery failures by reason
//
// IMPORTANT NOTES:
// - Only the warehouses of the query (those the person covers), days in the time zone of each warehouse
// - Read only, not tracked; voided tracking events are not counted; money left empty without the finance right (Hide)
// - Staff names are those recorded; no customer phone or email, no ID digits
// =========================================================
internal sealed class OperationsReportReaderManagers
{
    private readonly OperationsDbContext _context;

    public OperationsReportReaderManagers(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    // ---------------------------------------------------------------- R-1 arrivals

    // Each dispatch received at the warehouses in the days: its parcels, those received here, what was missing or extra, and how long from arrival to ready.
    internal async Task<OperationsReportTable> ArrivalsAsync(OperationsReportQuery query, CancellationToken cancellationToken)
    {
        (DateTimeOffset fromUtc, DateTimeOffset toUtc) = Range(query);
        Dictionary<Guid, OperationsReportPlace> places = query.Places.ToDictionary(place => place.Id);
        List<Guid> ids = places.Keys.ToList();
        Dictionary<Guid, TimeZoneInfo> zones = Zones(query);
        var dispatches = (await _context.Dispatches.AsNoTracking()
                .Where(item => item.ReceivingWarehouseId != null && ids.Contains(item.ReceivingWarehouseId.Value) && item.ArrivedUtc >= fromUtc && item.ArrivedUtc < toUtc)
                .Select(item => new { item.Id, item.Number, Warehouse = item.ReceivingWarehouseId!.Value, Arrived = item.ArrivedUtc!.Value, item.DepartedUtc })
                .ToListAsync(cancellationToken))
            .Where(item => Between(query, Local(item.Arrived, zones, item.Warehouse))).OrderBy(item => item.Arrived).ToList();
        List<Guid> dispatchIds = dispatches.Select(item => item.Id).ToList();

        // The parcels each dispatch carried: in its bundles, their small bundles, or loose in a hub bundle (as the arrival page counts them).
        var links = await _context.DispatchBundles.AsNoTracking().Where(link => dispatchIds.Contains(link.DispatchId)).Select(link => new { link.DispatchId, link.BundleId })
            .ToListAsync(cancellationToken);
        List<Guid> top = links.Select(link => link.BundleId).Distinct().ToList();
        var inner = await _context.Bundles.AsNoTracking().Where(bundle => bundle.ParentBundleId != null && top.Contains(bundle.ParentBundleId.Value))
            .Select(bundle => new { bundle.Id, Parent = bundle.ParentBundleId!.Value }).ToListAsync(cancellationToken);
        Dictionary<Guid, Guid> topOf = inner.ToDictionary(item => item.Id, item => item.Parent);
        List<Guid> all = top.Concat(inner.Select(item => item.Id)).ToList();
        var parcels = await _context.Parcels.AsNoTracking()
            .Where(parcel => (parcel.BundleId != null && all.Contains(parcel.BundleId.Value)) || (parcel.HubBundleId != null && top.Contains(parcel.HubBundleId.Value)))
            .Select(parcel => new { parcel.Id, parcel.BundleId, parcel.HubBundleId }).ToListAsync(cancellationToken);
        Dictionary<Guid, List<Guid>> bundlesOf = links.GroupBy(link => link.DispatchId).ToDictionary(group => group.Key, group => group.Select(link => link.BundleId).ToList());
        Guid? TopOf(Guid? bundle) => bundle is not { } id ? null : topOf.TryGetValue(id, out Guid parent) ? parent : id;
        Dictionary<Guid, List<Guid>> carried = dispatchIds.ToDictionary(id => id, id => parcels
            .Where(parcel => bundlesOf.GetValueOrDefault(id, new List<Guid>()).Any(bundle => TopOf(parcel.BundleId) == bundle || parcel.HubBundleId == bundle))
            .Select(parcel => parcel.Id).Distinct().ToList());
        List<Guid> parcelIds = carried.Values.SelectMany(list => list).Distinct().ToList();
        // The steps of those parcels, wherever recorded: destination steps carry no warehouse code (2026-11-07), so the dispatch's receiving warehouse is the place.
        string[] steps = { OperationsTrackingCodes.ArrivedDestinationWarehouse, OperationsTrackingCodes.ReadyForPickup };
        var events = parcelIds.Count == 0 ? new() : await (from e in _context.TrackingEvents.AsNoTracking()
                                                          where e.SubjectKind == OperationsTrackingSubject.Parcel && parcelIds.Contains(e.SubjectId) && steps.Contains(e.Code)
                                                              && !_context.TrackingEvents.Any(v => v.VoidsEventId == e.Id)
                                                          select new { e.SubjectId, e.Code, e.OccurredUtc }).ToListAsync(cancellationToken);
        var discrepancies = await _context.ArrivalDiscrepancies.AsNoTracking().Where(item => item.DispatchId != null && dispatchIds.Contains(item.DispatchId.Value) && ids.Contains(item.WarehouseId))
            .Select(item => new { Dispatch = item.DispatchId!.Value, item.WarehouseId, item.Kind, item.Status }).ToListAsync(cancellationToken);

        List<(Guid Warehouse, OperationsReportLabel Label, decimal Expected, decimal Received, decimal Missing, decimal Extra, decimal Open, List<double> Hours)> lines = new();

        foreach (var dispatch in dispatches)
        {
            string code = places[dispatch.Warehouse].Code;
            List<Guid> mine = carried[dispatch.Id];

            // This trip only: the steps after the dispatch left (a parcel sent on from a hub arrives twice).
            DateTimeOffset since = dispatch.DepartedUtc ?? dispatch.Arrived.AddDays(-60);
            var here = events.Where(item => mine.Contains(item.SubjectId) && item.OccurredUtc >= since).ToList();
            Dictionary<Guid, DateTimeOffset> arrived = here.Where(item => item.Code == OperationsTrackingCodes.ArrivedDestinationWarehouse)
                .GroupBy(item => item.SubjectId).ToDictionary(group => group.Key, group => group.Min(item => item.OccurredUtc));
            List<double> hours = here.Where(item => item.Code == OperationsTrackingCodes.ReadyForPickup && arrived.ContainsKey(item.SubjectId))
                .GroupBy(item => item.SubjectId).Select(group => (group.Min(item => item.OccurredUtc) - arrived[group.Key]).TotalHours).Where(value => value >= 0).ToList();
            var found = discrepancies.Where(item => item.Dispatch == dispatch.Id && item.WarehouseId == dispatch.Warehouse).ToList();
            DateTimeOffset local = TimeZoneInfo.ConvertTime(dispatch.Arrived, zones[dispatch.Warehouse]);
            lines.Add((dispatch.Warehouse,
                new OperationsReportLabel(Text: local.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture) + " · " + code + " · " + dispatch.Number),
                mine.Count, arrived.Count,
                found.Count(item => item.Kind is OperationsDiscrepancyKind.MissingParcel or OperationsDiscrepancyKind.MissingBundle),
                found.Count(item => item.Kind is OperationsDiscrepancyKind.ExtraParcel or OperationsDiscrepancyKind.ExtraBundle),
                found.Count(item => item.Status == OperationsDiscrepancyStatus.Open), hours));
        }

        decimal?[] Row(IEnumerable<(Guid Warehouse, OperationsReportLabel Label, decimal Expected, decimal Received, decimal Missing, decimal Extra, decimal Open, List<double> Hours)> group)
        {
            var list = group.ToList();
            return new decimal?[] { list.Sum(item => item.Expected), list.Sum(item => item.Received), list.Sum(item => item.Missing), list.Sum(item => item.Extra), list.Sum(item => item.Open),
                Median(list.SelectMany(item => item.Hours)) };
        }

        List<OperationsReportRow> rows = query.Dimension == OperationsReportDimension.Warehouse
            ? query.Places.Select(place => new OperationsReportRow(new OperationsReportLabel(Text: place.Code + " · " + place.Name), Row(lines.Where(line => line.Warehouse == place.Id))))
                .ToList()
            : lines.Select(line => new OperationsReportRow(line.Label, Row(new[] { line }))).ToList();
        return new OperationsReportTable(rows.Take(OperationsReportTable.MaxRows).ToList(), Row(lines)) { Truncated = rows.Count > OperationsReportTable.MaxRows };
    }

    // ---------------------------------------------------------------- R-2 pickups

    // Ready and collected (parcels, per local day), storage billed on the destination invoices, and the parcels waiting now by how long they have waited.
    internal async Task<OperationsReportTable> PickupsAsync(OperationsReportQuery query, CancellationToken cancellationToken)
    {
        (DateTimeOffset fromUtc, DateTimeOffset toUtc) = Range(query);
        Dictionary<Guid, TimeZoneInfo> zones = Zones(query);
        List<Guid> ids = query.Places.Select(place => place.Id).ToList();

        // Ready: the parcels that became ready at the warehouses in the days; collected: the parcels handed over at their counters (both kept on the records
        // themselves, as destination steps carry no warehouse code, 2026-11-07).
        var ready = (await _context.Parcels.AsNoTracking()
                .Where(parcel => parcel.WarehouseId != null && ids.Contains(parcel.WarehouseId.Value) && parcel.ReadyUtc >= fromUtc && parcel.ReadyUtc < toUtc)
                .Select(parcel => new { Warehouse = parcel.WarehouseId!.Value, Ready = parcel.ReadyUtc!.Value }).ToListAsync(cancellationToken))
            .Select(item => (item.Warehouse, Day: Local(item.Ready, zones, item.Warehouse), Count: 1)).Where(item => Between(query, item.Day)).ToList();
        var collected = (await _context.PickupReleases.AsNoTracking()
                .Where(release => ids.Contains(release.WarehouseId) && release.CreatedUtc >= fromUtc && release.CreatedUtc < toUtc)
                .Select(release => new { release.WarehouseId, release.CreatedUtc, release.ParcelCount }).ToListAsync(cancellationToken))
            .Select(item => (Warehouse: item.WarehouseId, Day: Local(item.CreatedUtc, zones, item.WarehouseId), Count: item.ParcelCount)).Where(item => Between(query, item.Day)).ToList();

        // Storage billed: the storage lines of the destination invoices issued in the days (lines are kept with their invoice).
        var invoices = await _context.Invoices.AsNoTracking()
            .Where(item => item.Kind == OperationsInvoiceKind.Destination && item.Status == OperationsInvoiceStatus.Issued && ids.Contains(item.WarehouseId)
                && item.IssuedOn >= query.From && item.IssuedOn <= query.To)
            .ToListAsync(cancellationToken);
        var storage = invoices.Select(item => (item.WarehouseId, Day: item.IssuedOn,
            Amount: item.Lines.Where(line => line.ChargeKind == OperationsChargeLineKind.Storage).Sum(line => line.Gross - line.Discount))).ToList();

        // Waiting now, by days since ready (customs-held parcels are not ready).
        DateTimeOffset now = query.UtcNow == default ? DateTimeOffset.UtcNow : query.UtcNow;
        var waiting = (await _context.Parcels.AsNoTracking()
                .Where(parcel => parcel.WarehouseId != null && ids.Contains(parcel.WarehouseId.Value) && parcel.Milestone == OperationsMilestone.ReadyForPickup)
                .Select(parcel => new { Warehouse = parcel.WarehouseId!.Value, parcel.ReadyUtc, parcel.LastEventUtc, parcel.CreatedUtc, parcel.Flags }).ToListAsync(cancellationToken))
            .Where(item => !item.Flags.HasFlag(OperationsParcelFlags.CustomsHeld))
            .Select(item => (item.Warehouse, Days: Local(now, zones, item.Warehouse).DayNumber - Local(item.ReadyUtc ?? item.LastEventUtc ?? item.CreatedUtc, zones, item.Warehouse).DayNumber))
            .ToList();

        decimal?[] Ages(Func<Guid, bool> where) => new decimal?[]
        {
            waiting.Count(item => where(item.Warehouse) && item.Days <= 7), waiting.Count(item => where(item.Warehouse) && item.Days is >= 8 and <= 14),
            waiting.Count(item => where(item.Warehouse) && item.Days is >= 15 and <= 30), waiting.Count(item => where(item.Warehouse) && item.Days > 30)
        };

        if (query.Dimension == OperationsReportDimension.Warehouse)
        {
            List<OperationsReportRow> lines = query.Places.Select(place => new OperationsReportRow(new OperationsReportLabel(Text: place.Code + " · " + place.Name),
                Hide(query, new decimal?[]
                {
                    ready.Where(item => item.Warehouse == place.Id).Sum(item => item.Count),
                    collected.Where(item => item.Warehouse == place.Id).Sum(item => item.Count),
                    storage.Where(item => item.WarehouseId == place.Id).Sum(item => item.Amount)
                }.Concat(Ages(warehouse => warehouse == place.Id)).ToArray()))).ToList();
            decimal?[] sums = Enumerable.Range(0, 7).Select(column => (decimal?)lines.Sum(line => line.Values[column] ?? 0m)).ToArray();
            return new OperationsReportTable(lines, Hide(query, sums));
        }

        // By day: ready, collected and storage per cut; what waits now only in the totals (it is today's picture, not a day's).
        OperationsReportTable table = OverTime(query, 7, add =>
        {
            ready.ForEach(item => add(item.Day, 0, item.Count));
            collected.ForEach(item => add(item.Day, 1, item.Count));
            storage.ForEach(item => add(item.Day, 2, item.Amount));
        });
        decimal?[] totals = table.Totals.Take(3).Concat(Ages(_ => true)).ToArray();
        return new OperationsReportTable(table.Rows.Select(row => row with { Values = Hide(query, row.Values.Take(3).Concat(new decimal?[] { null, null, null, null }).ToArray()) }).ToList(),
            Hide(query, totals));
    }

    // Each release in the days: when, where, the shipment, who collected, how many parcels, whether the code was checked, and the clerk who released.
    internal async Task<OperationsReportTable> PickupReleasesAsync(OperationsReportQuery query, CancellationToken cancellationToken)
    {
        (DateTimeOffset fromUtc, DateTimeOffset toUtc) = Range(query);
        Dictionary<Guid, OperationsReportPlace> places = query.Places.ToDictionary(place => place.Id);
        List<Guid> ids = places.Keys.ToList();
        Dictionary<Guid, TimeZoneInfo> zones = Zones(query);
        var releases = (await (from release in _context.PickupReleases.AsNoTracking()
                               join shipment in _context.Shipments.AsNoTracking() on release.ShipmentId equals shipment.Id
                               join clerk in _context.Users.AsNoTracking() on release.ReleasedByUserId equals clerk.Id into clerks
                               from clerk in clerks.DefaultIfEmpty()
                               where ids.Contains(release.WarehouseId) && release.CreatedUtc >= fromUtc && release.CreatedUtc < toUtc
                               orderby release.CreatedUtc
                               select new { release.WarehouseId, release.CreatedUtc, shipment.Number, release.CollectorName, release.ParcelCount, release.CodeChecked,
                                   Clerk = clerk == null ? null : clerk.FullName })
                .Take(5000).ToListAsync(cancellationToken))
            .Where(item => Between(query, Local(item.CreatedUtc, zones, item.WarehouseId))).ToList();
        List<OperationsReportRow> rows = releases.Select(item => new OperationsReportRow(
            new OperationsReportLabel(Text: TimeZoneInfo.ConvertTime(item.CreatedUtc, zones[item.WarehouseId]).ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)
                + " · " + places[item.WarehouseId].Code + " · " + (item.Number ?? "—") + " · " + item.CollectorName + " · " + (item.Clerk ?? "—")),
            new decimal?[] { item.ParcelCount, item.CodeChecked ? 1 : 0 })).ToList();
        return new OperationsReportTable(rows.Take(OperationsReportTable.MaxRows).ToList(), new decimal?[] { rows.Sum(row => row.Values[0] ?? 0m), rows.Sum(row => row.Values[1] ?? 0m) })
        {
            Truncated = rows.Count > OperationsReportTable.MaxRows
        };
    }

    // ---------------------------------------------------------------- R-3 deliveries

    // The routes of the days (not cancelled), per driver, warehouse or day: stops, delivered, failed, delivered on the first try, and the cash.
    internal async Task<OperationsReportTable> DeliveriesAsync(OperationsReportQuery query, CancellationToken cancellationToken)
    {
        Dictionary<Guid, OperationsReportPlace> places = query.Places.ToDictionary(place => place.Id);
        List<Guid> ids = places.Keys.ToList();
        var routes = await _context.DeliveryRoutes.AsNoTracking()
            .Where(route => ids.Contains(route.WarehouseId) && route.ServiceDate >= query.From && route.ServiceDate <= query.To && route.Status != OperationsRouteStatus.Cancelled)
            .Select(route => new { route.Id, route.WarehouseId, route.ServiceDate, route.DriverUserId, route.DriverName, route.CashCollected, route.CashHandedIn })
            .ToListAsync(cancellationToken);
        List<Guid> routeIds = routes.Select(route => route.Id).ToList();
        var stops = await _context.DeliveryStops.AsNoTracking().Where(stop => routeIds.Contains(stop.RouteId))
            .Select(stop => new { stop.RouteId, stop.ShipmentId, stop.Status, stop.DoneUtc }).ToListAsync(cancellationToken);

        // First try: delivered, and that shipment had no failed stop before (on any route).
        List<Guid> delivered = stops.Where(stop => stop.Status == OperationsStopStatus.Delivered).Select(stop => stop.ShipmentId).Distinct().ToList();
        var failures = await _context.DeliveryStops.AsNoTracking().Where(stop => delivered.Contains(stop.ShipmentId) && stop.Status == OperationsStopStatus.Failed)
            .Select(stop => new { stop.ShipmentId, stop.DoneUtc }).ToListAsync(cancellationToken);
        bool FirstTry(Guid shipment, DateTimeOffset? done) => !failures.Any(failure => failure.ShipmentId == shipment && (done is null || failure.DoneUtc < done));

        decimal?[] Row(IEnumerable<Guid> group)
        {
            HashSet<Guid> mine = group.ToHashSet();
            var routeList = routes.Where(route => mine.Contains(route.Id)).ToList();
            var stopList = stops.Where(stop => mine.Contains(stop.RouteId)).ToList();
            int done = stopList.Count(stop => stop.Status == OperationsStopStatus.Delivered);
            int first = stopList.Count(stop => stop.Status == OperationsStopStatus.Delivered && FirstTry(stop.ShipmentId, stop.DoneUtc));
            decimal collected = routeList.Sum(route => route.CashCollected);
            decimal handed = routeList.Sum(route => route.CashHandedIn ?? 0m);
            return Hide(query, new decimal?[]
            {
                routeList.Count, stopList.Count, done, stopList.Count(stop => stop.Status == OperationsStopStatus.Failed),
                done == 0 ? null : Math.Round(first * 100m / done, 1), collected, handed, collected - handed
            });
        }

        IEnumerable<(OperationsReportLabel Label, IEnumerable<Guid> Routes)> groups = query.Dimension switch
        {
            OperationsReportDimension.Warehouse => query.Places.Select(place => (new OperationsReportLabel(Text: place.Code + " · " + place.Name),
                routes.Where(route => route.WarehouseId == place.Id).Select(route => route.Id))),
            OperationsReportDimension.Period => OperationsReportPeriods.Cuts(query.From, query.To, query.Grain).Select(cut => (new OperationsReportLabel(Date: cut),
                routes.Where(route => OperationsReportPeriods.Start(route.ServiceDate, query.Grain) == cut).Select(route => route.Id))),
            _ => routes.GroupBy(route => (route.DriverUserId, route.DriverName)).OrderBy(group => group.Key.DriverName, StringComparer.CurrentCulture)
                .Select(group => (new OperationsReportLabel(Text: group.Key.DriverName), group.Select(route => route.Id)))
        };
        List<OperationsReportRow> rows = groups.Select(group => new OperationsReportRow(group.Label, Row(group.Routes))).ToList();
        return new OperationsReportTable(rows.Take(OperationsReportTable.MaxRows).ToList(), Row(routes.Select(route => route.Id))) { Truncated = rows.Count > OperationsReportTable.MaxRows };
    }

    // Failed stops of the routes of the days, by the reason the driver chose.
    internal async Task<OperationsReportTable> DeliveryFailuresAsync(OperationsReportQuery query, CancellationToken cancellationToken)
    {
        List<Guid> ids = query.Places.Select(place => place.Id).ToList();
        List<string?> reasons = await (from stop in _context.DeliveryStops.AsNoTracking()
                                       join route in _context.DeliveryRoutes.AsNoTracking() on stop.RouteId equals route.Id
                                       where ids.Contains(route.WarehouseId) && route.ServiceDate >= query.From && route.ServiceDate <= query.To
                                           && route.Status != OperationsRouteStatus.Cancelled && stop.Status == OperationsStopStatus.Failed
                                       select stop.FailureReason).ToListAsync(cancellationToken);
        return Ranked(reasons.GroupBy(reason => string.IsNullOrWhiteSpace(reason) ? "other" : reason)
            .Select(group => (new OperationsReportLabel(TextKey: "ui.delivery.failure." + group.Key), new decimal?[] { group.Count() })), 0, 1);
    }

    private static decimal? Median(IEnumerable<double> values)
    {
        List<double> sorted = values.OrderBy(value => value).ToList();
        return sorted.Count == 0 ? null : Math.Round((decimal)sorted[(sorted.Count - 1) / 2], 1);
    }
}
