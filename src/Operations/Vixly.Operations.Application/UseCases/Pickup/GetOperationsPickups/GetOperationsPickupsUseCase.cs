using Vixly.Operations.Application.Arrivals;
using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Billing;
using Vixly.Operations.Application.Bundles;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Pickup;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Application.Tracking;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Billing;
using Vixly.Operations.Domain.Charges;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Pickup;
using Vixly.Operations.Domain.Settings;
using Vixly.Operations.Domain.Shipments;
using Vixly.Operations.Domain.Tracking;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Pickup.GetOperationsPickups;

// =========================================================
// FILE: GetOperationsPickupsUseCase.cs
//
// PURPOSE:
// The shipments ready for pickup at a destination warehouse for the person at the counter (Slice 7 step 2, R-9).
// Owner, 2026-11-05: "the pickup counter list all the package available for pickup, it is a security risk".
//
// RESPONSIBILITIES:
// - Nothing until the clerk searches: never the list of everyone with a package waiting
// - Find by the full phone number of the recipient, the sender (the customer) or the person named to collect,
//   or by the exact shipment or tracking number
// - Record every phone search and stop a person after OperationsAccessLimits.CustomerLookupsPerHour an hour
//
// IMPORTANT NOTES:
// - ops.pickup.release, per warehouse
// - No search by name, no part of a phone: at least 8 digits, matched as the end of the stored number
// - The audit keeps only the number's last 4 digits; staff with the company's customer list are not limited (as customer lookups)
// =========================================================
public sealed class GetOperationsPickupsUseCase
{
    public const string ActionCode = "ops.lookups.pickup";

    public const int PhoneMinDigits = 8;

    private const int MaxResults = 20;

    private readonly OperationsPickupDesk _desk;

    private readonly IOperationsPickupRepository _pickups;

    private readonly IOperationsAuditReader _audit;

    private readonly OperationsAuditTrail _trail;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public GetOperationsPickupsUseCase(
        OperationsPickupDesk desk,
        IOperationsPickupRepository pickups,
        IOperationsAuditReader audit,
        OperationsAuditTrail trail,
        IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _pickups = pickups ?? throw new ArgumentNullException(nameof(pickups));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _trail = trail ?? throw new ArgumentNullException(nameof(trail));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<GetOperationsPickupsResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetOperationsPickupsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, IReadOnlyList<OperationsWarehouse> warehouses, Error? refused) = await _desk.OpenAsync(context, cancellationToken);

        if (refused is not null)
        {
            return GetOperationsPickupsResponse.Failure(refused);
        }

        // Owner, 2026-11-07: no choice of warehouse. A clerk can only hand over what is in their custody, so the search looks at every counter the person
        // serves and each row says where the parcels are; for most people that is one warehouse.
        OperationsWarehouse here = warehouses[0];
        List<OperationsArrivalPlace> places = warehouses.Select(item => new OperationsArrivalPlace(item.Id, item.Code, item.Name, item.ClearsCustoms) { TimeZone = item.TimeZone }).ToList();
        string text = request.Query?.Trim() ?? string.Empty;

        if (text.Length == 0)
        {
            return GetOperationsPickupsResponse.Success(places, here.Id, Array.Empty<OperationsPickupRow>());
        }

        text = text.Length > 64 ? text[..64] : text;
        string? number = null;
        string? phone = null;

        if (OperationsTrackingNumbers.Read(text) is { } tracking)
        {
            number = tracking;
        }
        else if (Phone(text) is { } digits)
        {
            phone = digits;
        }
        else if (text.Any(char.IsAsciiLetter) && text.Any(char.IsAsciiDigit) && !text.Any(char.IsWhiteSpace))
        {
            // A shipment number has letters and digits: a name alone is never searched.
            number = text.ToUpperInvariant();
        }

        if (number is null && phone is null)
        {
            return GetOperationsPickupsResponse.Success(places, here.Id, Array.Empty<OperationsPickupRow>(), refused: OperationsPickupErrors.SearchInvalid);
        }

        if (phone is not null && !access!.HasTenantWide(OperationsPermissions.CustomersView))
        {
            (IReadOnlyList<Vixly.Operations.Domain.Audit.OperationsAuditEntry> _, int lastHour) = await _audit.ListAsync(
                new OperationsAuditFilter(access.User.Id, "lookups", _timeProvider.GetUtcNow().AddHours(-1), null), 1, 1, cancellationToken);

            if (lastHour >= OperationsAccessLimits.CustomerLookupsPerHour)
            {
                return GetOperationsPickupsResponse.Success(places, here.Id, Array.Empty<OperationsPickupRow>(), refused: Vixly.Operations.Domain.Customers.OperationsCustomerErrors.LookupLimit);
            }
        }

        IReadOnlyList<(OperationsShipment Shipment, Guid WarehouseId, int Ready, DateTimeOffset ReadySince)> ready =
            await _pickups.ListReadyAsync(warehouses.Select(item => item.Id).ToList(), number, phone, MaxResults, cancellationToken);

        if (phone is not null)
        {
            _trail.Record(access!.User.Id, ActionCode, nameof(OperationsShipment), ready.Count == 1 ? ready[0].Shipment.Id : null,
                after: new { warehouse = warehouses.Count == 1 ? here.Code : string.Join(",", warehouses.Select(item => item.Code)), phone = "…" + phone[^4..], found = ready.Count });
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        HashSet<Guid> unpaid = (await _pickups.ListInvoicesAsync(ready.Select(item => item.Shipment.Id).ToList(), cancellationToken))
            .Where(invoice => OperationsBundling.Unpaid(new[] { invoice })).Select(invoice => invoice.ShipmentId!.Value).ToHashSet();
        return GetOperationsPickupsResponse.Success(places, here.Id, ready.Select(item => new OperationsPickupRow(item.Shipment.Id, item.Shipment.Number ?? string.Empty,
            item.Shipment.RecipientName, item.Shipment.CollectorName, item.Ready, item.ReadySince, unpaid.Contains(item.Shipment.Id), item.WarehouseId)).ToList(), searched: true);
    }

    // A phone number as typed (+, spaces, dashes, dots and brackets allowed): its digits when there are at least 8, else null.
    private static string? Phone(string text)
    {
        if (!text.All(character => char.IsAsciiDigit(character) || character is '+' or ' ' or '-' or '.' or '(' or ')'))
        {
            return null;
        }

        string digits = new(text.Where(char.IsAsciiDigit).ToArray());
        return digits.Length >= PhoneMinDigits ? digits : null;
    }
}
