using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Reports;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Insurance;
using Vixly.Operations.Infrastructure.Persistence;
using static Vixly.Operations.Infrastructure.Reports.OperationsReportReader;

namespace Vixly.Operations.Infrastructure.Reports;

// =========================================================
// FILE: OperationsReportReaderClaims.cs
//
// PURPOSE:
// The claims reports (claims step 3, 2026-11-08; Slice 5B design, reports): the loss ratio, open claims by age, and recoveries.
//
// RESPONSIBILITIES:
// - Loss ratio: premiums of insured shipments booked in the period against claims paid, still reserved and recovered; by period or warehouse
// - Open claims: not closed at the end date, by days since opened, with the reserve still held; by warehouse
// - Recoveries: on claims opened in the period, by whom they were asked of
//
// IMPORTANT NOTES:
// - Only the reader's warehouses: a claim by its warehouse, a premium by the shipment's origin
// - Money is left empty when the reader may not see it (finance right)
// - Paid counts on the day the claim was settled; reserved on the day it was opened; recovered on the day it was closed; days in each warehouse's time zone
// =========================================================
internal sealed class OperationsReportReaderClaims
{
    private const int LossColumns = 5;

    private readonly OperationsDbContext _context;

    public OperationsReportReaderClaims(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    // Premiums of the insured shipments booked in the period, against what the company paid, still expects to pay, and got back.
    // The loss ratio: (paid + reserved - recovered) / premiums, in percent; empty with no premium.
    internal async Task<OperationsReportTable> LossRatioAsync(OperationsReportQuery query, CancellationToken cancellationToken)
    {
        (DateTimeOffset fromUtc, DateTimeOffset toUtc) = Range(query);
        Dictionary<Guid, TimeZoneInfo> zones = Zones(query);
        List<Guid> places = query.Places.Select(place => place.Id).ToList();
        var premiums = await (from certificate in _context.InsuranceCertificates.AsNoTracking()
                              join shipment in _context.Shipments.AsNoTracking() on certificate.ShipmentId equals shipment.Id
                              where certificate.Status == OperationsCertificateStatus.Final && shipment.BookedUtc >= fromUtc && shipment.BookedUtc < toUtc
                                  && places.Contains(shipment.OriginWarehouseId)
                              select new { Booked = shipment.BookedUtc!.Value, Warehouse = shipment.OriginWarehouseId, Premium = certificate.Premium ?? 0m }).ToListAsync(cancellationToken);
        List<OperationsClaim> claims = await Claims(places, fromUtc, toUtc).ToListAsync(cancellationToken);
        List<(DateOnly Day, Guid Warehouse, int Column, decimal Value)> items = new();
        items.AddRange(premiums.Select(item => (Local(item.Booked, zones, item.Warehouse), item.Warehouse, 0, item.Premium)));

        foreach (OperationsClaim claim in claims)
        {
            if (claim.SettledUtc is { } settled)
            {
                items.Add((Local(settled, zones, claim.WarehouseId), claim.WarehouseId, 1, claim.SettledAmount ?? 0m));
            }

            // Still expected to be paid: a customer's claim not settled, not denied, not closed.
            if (claim.IsCustomerClaim && claim.SettledUtc is null && claim.Outcome != OperationsClaimOutcome.Denied && claim.Status != OperationsClaimStatus.Closed)
            {
                items.Add((Local(claim.CreatedUtc, zones, claim.WarehouseId), claim.WarehouseId, 2, claim.Reserve ?? 0m));
            }

            if (claim.ClosedUtc is { } closed)
            {
                items.Add((Local(closed, zones, claim.WarehouseId), claim.WarehouseId, 3, claim.Recovered));
            }
        }

        items = items.Where(item => Between(query, item.Day)).ToList();
        OperationsReportTable table;

        if (query.Dimension == OperationsReportDimension.Period)
        {
            table = OverTime(query, LossColumns, add =>
            {
                foreach ((DateOnly day, Guid _, int column, decimal value) in items)
                {
                    add(day, column, value);
                }
            });
        }
        else
        {
            Dictionary<Guid, string> names = query.Places.ToDictionary(place => place.Id, place => place.Name);
            table = Ranked(items.GroupBy(item => item.Warehouse).Select(group =>
                (new OperationsReportLabel(Text: names.TryGetValue(group.Key, out string? name) ? name : group.Key.ToString()),
                    Enumerable.Range(0, LossColumns).Select(column => (decimal?)group.Where(item => item.Column == column).Sum(item => item.Value)).ToArray())), 0, LossColumns);
        }

        return table with
        {
            Rows = table.Rows.Select(row => row with { Values = Hide(query, Ratio(row.Values.ToArray())) }).ToList(),
            Totals = Hide(query, Ratio(table.Totals.ToArray()))
        };
    }

    // Claims not closed at the end date, by warehouse: how many, by days since they were opened, and the reserve still held.
    internal async Task<OperationsReportTable> OpenAsync(OperationsReportQuery query, CancellationToken cancellationToken)
    {
        DateTimeOffset end = Range(query).ToUtc;
        Dictionary<Guid, TimeZoneInfo> zones = Zones(query);
        List<Guid> places = query.Places.Select(place => place.Id).ToList();
        var claims = await _context.Claims.AsNoTracking()
            .Where(item => places.Contains(item.WarehouseId) && item.CreatedUtc < end && (item.ClosedUtc == null || item.ClosedUtc > end))
            .Select(item => new { item.WarehouseId, item.CreatedUtc, item.Reserve, item.SettledUtc }).ToListAsync(cancellationToken);
        Dictionary<Guid, string> names = query.Places.ToDictionary(place => place.Id, place => place.Name);
        return Ranked(claims.Where(item => Local(item.CreatedUtc, zones, item.WarehouseId) <= query.To).GroupBy(item => item.WarehouseId).Select(group =>
        {
            decimal?[] values = new decimal?[7];
            values[0] = group.Count();

            foreach (var claim in group)
            {
                int days = query.To.DayNumber - Local(claim.CreatedUtc, zones, claim.WarehouseId).DayNumber;
                int bucket = days <= 7 ? 1 : days <= 30 ? 2 : days <= 60 ? 3 : days <= 90 ? 4 : 5;
                values[bucket] = (values[bucket] ?? 0m) + 1;
            }

            values[6] = group.Where(claim => claim.SettledUtc == null).Sum(claim => claim.Reserve ?? 0m);
            return (new OperationsReportLabel(Text: names.TryGetValue(group.Key, out string? name) ? name : group.Key.ToString()), Hide(query, values));
        }), 0, 7) is var table ? table with { Totals = Hide(query, table.Totals.ToArray()) } : null!;
    }

    // What the company claimed back on the claims opened in the period, by whom it was asked of: how many, asked, received, and still outstanding.
    // A recovery the insurer pursues itself is the insurer's, not the company's (no one is paid twice).
    internal async Task<OperationsReportTable> RecoveriesAsync(OperationsReportQuery query, CancellationToken cancellationToken)
    {
        (DateTimeOffset fromUtc, DateTimeOffset toUtc) = Range(query);
        Dictionary<Guid, TimeZoneInfo> zones = Zones(query);
        List<Guid> places = query.Places.Select(place => place.Id).ToList();
        List<OperationsClaim> claims = await _context.Claims.AsNoTracking()
            .Where(item => places.Contains(item.WarehouseId) && item.CreatedUtc >= fromUtc && item.CreatedUtc < toUtc).ToListAsync(cancellationToken);
        var recoveries = claims.Where(claim => Between(query, Local(claim.CreatedUtc, zones, claim.WarehouseId)))
            .SelectMany(claim => claim.Recoveries.Where(item => !item.PursuedByInsurer).Select(item => new { Claim = claim.Id, item.Party, item.Asked, item.Received, item.IsPending }))
            .ToList();
        return Ranked(recoveries.GroupBy(item => item.Party).Select(group => (new OperationsReportLabel(TextKey: "ui.claims.party." + group.Key),
            Hide(query, new decimal?[]
            {
                group.Select(item => item.Claim).Distinct().Count(), group.Sum(item => item.Asked), group.Sum(item => item.Received),
                group.Where(item => item.IsPending).Sum(item => Math.Max(0m, item.Asked - item.Received))
            }))), 1, 4) is var table ? table with { Totals = Hide(query, table.Totals.ToArray()) } : null!;
    }

    // The claims that touch the period: opened, settled or closed in it (local days are checked after).
    private IQueryable<OperationsClaim> Claims(List<Guid> places, DateTimeOffset fromUtc, DateTimeOffset toUtc) =>
        _context.Claims.AsNoTracking().Where(item => places.Contains(item.WarehouseId)
            && ((item.CreatedUtc >= fromUtc && item.CreatedUtc < toUtc) || (item.SettledUtc >= fromUtc && item.SettledUtc < toUtc) || (item.ClosedUtc >= fromUtc && item.ClosedUtc < toUtc)));

    private static decimal?[] Ratio(decimal?[] values)
    {
        decimal premiums = values[0] ?? 0m;
        values[4] = premiums > 0m ? Math.Round(((values[1] ?? 0m) + (values[2] ?? 0m) - (values[3] ?? 0m)) * 100m / premiums, 1) : null;
        return values;
    }
}
