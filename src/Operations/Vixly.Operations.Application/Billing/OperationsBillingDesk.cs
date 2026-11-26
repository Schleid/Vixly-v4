using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Receiving;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.Billing;

// =========================================================
// FILE: OperationsBillingDesk.cs
//
// PURPOSE:
// Opens invoices for a person (Slice 5F, I-8 and I-9): the warehouses where they hold a right about invoices.
//
// RESPONSIBILITIES:
// - Refuse a person without the right in any warehouse
// - Say whether they hold a right at one invoice's warehouse
// - Say where an invoice is paid: a freight-collect invoice at its shipment's destination warehouse (owner, 2026-11-05)
//
// IMPORTANT NOTES:
// - ops.invoices.view, ops.credits.request and ops.credits.approve are given per warehouse (the invoice's)
// - Money is taken, kept in a drawer and given back where the invoice is paid; the invoice still belongs to its own warehouse
// =========================================================
public sealed class OperationsBillingDesk
{
    private readonly OperationsOwnerCheck _owner;

    private readonly OperationsReceivingScope _scope;

    private readonly IOperationsReceivingRepository _receiving;

    public OperationsBillingDesk(OperationsOwnerCheck owner, OperationsReceivingScope scope, IOperationsReceivingRepository receiving)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _scope = scope ?? throw new ArgumentNullException(nameof(scope));
        _receiving = receiving ?? throw new ArgumentNullException(nameof(receiving));
    }

    // Owner, 2026-11-05 (C-5): the credit requests a person decides: credit notes and voids at the warehouses where they approve credits, and company use
    // anywhere when they approve it for the whole company.
    public async Task<(OperationsAccessView? Access, IReadOnlyList<OperationsWarehouse> Credits, IReadOnlyList<OperationsWarehouse> All, bool CompanyUse, Error? Refused)> OpenCreditsAsync(
        OperationsAuthorizationContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return (null, Array.Empty<OperationsWarehouse>(), Array.Empty<OperationsWarehouse>(), false, OperationsAccessErrors.SignInRequired);
        }

        IReadOnlyList<OperationsWarehouse> credits = await _scope.WarehousesAsync(access, OperationsPermissions.CreditsApprove, false, cancellationToken);
        bool companyUse = access.HasTenantWide(OperationsPermissions.CompanyShipmentsApprove);
        IReadOnlyList<OperationsWarehouse> all = companyUse ? await _scope.WarehousesAsync(access, OperationsPermissions.CompanyShipmentsApprove, false, cancellationToken) : credits;
        return credits.Count == 0 && !companyUse ? (access, credits, all, false, OperationsAccessErrors.PermissionRequired) : (access, credits, all, companyUse, null);
    }

    // May this person decide this request (C-5): company use with the company-wide right, anything else where they approve credits.
    public static bool Decides(Vixly.Operations.Domain.Billing.OperationsCreditNote note, IReadOnlyList<OperationsWarehouse> credits, bool companyUse) =>
        (note ?? throw new ArgumentNullException(nameof(note))).Kind == Vixly.Operations.Domain.Billing.OperationsCreditNoteKind.CompanyUse ? companyUse : credits.Any(warehouse => warehouse.Id == note.WarehouseId);

    // Owner, 2026-11-05: freight collect is paid at the destination, so its cashier takes it into a drawer there. Otherwise the invoice's warehouse.
    public async Task<Guid> PayingWarehouseAsync(Vixly.Operations.Domain.Billing.OperationsInvoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);

        return invoice.PayAtDestination && invoice.ShipmentId is { } shipmentId
            && await _receiving.GetShipmentAsync(shipmentId, cancellationToken) is { DestinationWarehouseId: { } destination }
                ? destination
                : invoice.WarehouseId;
    }

    public async Task<(OperationsAccessView? Access, IReadOnlyList<OperationsWarehouse> Warehouses, Error? Refused)> OpenAsync(OperationsAuthorizationContext context, string permission,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (await _owner.LoadAsync(context, cancellationToken) is not { } access)
        {
            return (null, Array.Empty<OperationsWarehouse>(), OperationsAccessErrors.SignInRequired);
        }

        IReadOnlyList<OperationsWarehouse> warehouses = await _scope.WarehousesAsync(access, permission, false, cancellationToken);
        return warehouses.Count == 0 ? (access, warehouses, OperationsAccessErrors.PermissionRequired) : (access, warehouses, null);
    }

    public async Task<IReadOnlyList<OperationsWarehouse>> WarehousesAsync(OperationsAccessView access, string permission, CancellationToken cancellationToken) =>
        await _scope.WarehousesAsync(access ?? throw new ArgumentNullException(nameof(access)), permission, false, cancellationToken);
}
