using Microsoft.EntityFrameworkCore;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Billing;
using OperationsInvoice = Vixly.Operations.Domain.Billing.OperationsInvoice;
using Vixly.Operations.Domain.Holds;
using Vixly.Operations.Domain.Pickup;
using Vixly.Operations.Domain.Shipments;
using Vixly.Operations.Domain.Tracking;

namespace Vixly.Operations.Infrastructure.Persistence.Repositories;

// =========================================================
// FILE: OperationsPickupRepository.cs
//
// PURPOSE:
// EF Core access for the pickup counter (Slice 7 step 2).
//
// RESPONSIBILITIES:
// - Shipments ready at a warehouse, their invoices, releases, parcels to remind
//
// IMPORTANT NOTES:
// - Tenant-scoped by the query filter; the list of companies runs in the system scope
// =========================================================
internal sealed class OperationsPickupRepository : IOperationsPickupRepository
{
    private readonly OperationsDbContext _context;

    public OperationsPickupRepository(OperationsDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Add(OperationsPickupRelease release) => _context.PickupReleases.Add(release ?? throw new ArgumentNullException(nameof(release)));

    public async Task<bool> CountCodeTryAsync(OperationsShipment shipment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        int counted = await _context.Shipments.Where(item => item.Id == shipment.Id && item.PickupCodeFailures < OperationsShipment.PickupCodeTries)
            .ExecuteUpdateAsync(set => set.SetProperty(item => item.PickupCodeFailures, item => item.PickupCodeFailures + 1), cancellationToken);
        await _context.Entry(shipment).ReloadAsync(cancellationToken);
        return counted == 1;
    }

    public Task<OperationsPickupRelease?> FindByKeyAsync(Guid requestKey, CancellationToken cancellationToken) =>
        _context.PickupReleases.AsNoTracking().FirstOrDefaultAsync(item => item.RequestKey == requestKey, cancellationToken);

    public async Task<IReadOnlyList<OperationsPickupRelease>> ListReleasesAsync(Guid shipmentId, CancellationToken cancellationToken) =>
        await _context.PickupReleases.AsNoTracking().Where(item => item.ShipmentId == shipmentId).OrderBy(item => item.CreatedUtc).Take(100).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<(OperationsShipment Shipment, Guid WarehouseId, int Ready, DateTimeOffset ReadySince)>> ListReadyAsync(IReadOnlyCollection<Guid> warehouseIds,
        string? number, string? phoneDigits, int take, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouseIds);

        // Owner, 2026-11-05: never the list of everyone waiting.
        if ((number is null && phoneDigits is not { Length: >= 8 }) || warehouseIds.Count == 0)
        {
            return Array.Empty<(OperationsShipment, Guid, int, DateTimeOffset)>();
        }

        List<Guid> places = warehouseIds.Distinct().ToList();

        var groups = _context.Parcels.AsNoTracking()
            .Where(parcel => parcel.WarehouseId != null && places.Contains(parcel.WarehouseId.Value) && parcel.Milestone == OperationsMilestone.ReadyForPickup && parcel.ShipmentId != null
                && (parcel.Flags & OperationsParcelFlags.CustomsHeld) == 0)
            .GroupBy(parcel => new { ShipmentId = parcel.ShipmentId!.Value, WarehouseId = parcel.WarehouseId!.Value })
            .Select(group => new { group.Key.ShipmentId, group.Key.WarehouseId, Ready = group.Count(), Since = group.Min(parcel => parcel.ReadyUtc ?? parcel.LastEventUtc ?? parcel.CreatedUtc) });
        IQueryable<OperationsShipment> shipments = _context.Shipments.AsNoTracking().Where(shipment => shipment.Status == OperationsShipmentStatus.Booked);

        if (number is not null)
        {
            shipments = shipments.Where(shipment => shipment.Number == number || shipment.TrackingNumber == number);
        }
        else
        {
            string digits = phoneDigits!;
            shipments = shipments.Where(shipment => (shipment.RecipientPhone != null && shipment.RecipientPhone.EndsWith(digits))
                || (shipment.CollectorPhone != null && shipment.CollectorPhone.EndsWith(digits))
                || _context.Customers.Any(customer => customer.Id == shipment.CustomerId && customer.Phone.EndsWith(digits)));
        }

        var rows = await (from shipment in shipments
                          join ready in groups on shipment.Id equals ready.ShipmentId
                          orderby ready.Since
                          select new { shipment, ready.WarehouseId, ready.Ready, ready.Since }).Take(take).ToListAsync(cancellationToken);
        return rows.Select(row => (row.shipment, row.WarehouseId, row.Ready, row.Since)).ToList();
    }

    public async Task<IReadOnlyList<OperationsInvoice>> ListInvoicesAsync(IReadOnlyCollection<Guid> shipmentIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(shipmentIds);
        List<OperationsInvoice> found = new();

        foreach (Guid[] slice in shipmentIds.Distinct().Chunk(1000))
        {
            found.AddRange(await _context.Invoices.AsNoTracking().Where(invoice => invoice.ShipmentId != null && slice.Contains(invoice.ShipmentId.Value)
                && (invoice.Kind == OperationsInvoiceKind.Shipment || invoice.Kind == OperationsInvoiceKind.Destination || invoice.Kind == OperationsInvoiceKind.DoorPickup)
                && invoice.Status != OperationsInvoiceStatus.Voided)
                .ToListAsync(cancellationToken));
        }

        return found;
    }

    public async Task<IReadOnlyList<OperationsShipment>> ListRemindableAsync(DateTimeOffset utcNow, IReadOnlyList<int> reminderDays, int take, CancellationToken cancellationToken) =>
        await Remindable(utcNow, reminderDays).OrderBy(shipment => shipment.PickupReadyUtc).Take(take).ToListAsync(cancellationToken);

    // Owner, 2026-12-03: each company sets its days (from 1), so any shipment ready for a day or more may be due.
    public async Task<IReadOnlyList<Guid>> ListTenantsWithRemindableAsync(DateTimeOffset utcNow, CancellationToken cancellationToken) =>
        await Remindable(utcNow, AnyDay).AsNoTracking().Select(shipment => shipment.TenantId).Distinct().OrderBy(id => id).Take(10_000).ToListAsync(cancellationToken);

    private static readonly IReadOnlyList<int> AnyDay = new[] { 1, 1, 1, 1 };

    // Waiting at its pickup counter, not collected, with its next step due (the company's days; by default 7, 14, 21, 25).
    private IQueryable<OperationsShipment> Remindable(DateTimeOffset utcNow, IReadOnlyList<int> days)
    {
        DateTimeOffset first = utcNow.AddDays(-days[0]);
        DateTimeOffset second = utcNow.AddDays(-days[1]);
        DateTimeOffset third = utcNow.AddDays(-days[2]);
        DateTimeOffset fourth = utcNow.AddDays(-days[3]);
        // Only while a parcel waits ready and the company charges storage (review).
        return _context.Shipments.Where(shipment => shipment.PickupReadyUtc != null && shipment.PickedUpUtc == null
            && _context.Parcels.Any(parcel => parcel.ShipmentId == shipment.Id && parcel.Milestone == OperationsMilestone.ReadyForPickup)
            && _context.TenantSettings.Any(settings => settings.TenantId == shipment.TenantId && settings.DestinationStorage)
            && ((shipment.PickupRemindersSent == 0 && shipment.PickupReadyUtc <= first) || (shipment.PickupRemindersSent == 1 && shipment.PickupReadyUtc <= second)
                || (shipment.PickupRemindersSent == 2 && shipment.PickupReadyUtc <= third) || (shipment.PickupRemindersSent == 3 && shipment.PickupReadyUtc <= fourth)));
    }
}
