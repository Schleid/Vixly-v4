using Vixly.Operations.Application.Bundles;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Bundles;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Shipments;
using Vixly.Operations.Domain.Tracking;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Bundles.GetOperationsForward;

// =========================================================
// FILE: GetOperationsForwardUseCase.cs
//
// PURPOSE:
// To forward (owner, 2026-11-05, H-10): what waits at a hub to go on to its towns.
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.bundles.manage or ops.bundles.fill, at a hub where the person holds one (H-13)
// - Packages taken out of their hub bundle here, and closed bundles that arrived here for a town, grouped by town and service
// - Forwarding is always in a bundle (answer 2): packages are bundled first, bundles go on a dispatch
// =========================================================
public sealed class GetOperationsForwardUseCase
{
    // Enough for a busy hub; the oldest first.
    private const int Take = 1000;

    private readonly OperationsBundleDesk _desk;

    private readonly IOperationsBundleRepository _bundles;

    private readonly IOperationsLocationRepository _locations;

    private readonly IOperationsShippingServiceRepository _services;

    private readonly IOperationsSettingsRepository _settings;

    private readonly TimeProvider _timeProvider;

    public GetOperationsForwardUseCase(
        OperationsBundleDesk desk,
        IOperationsBundleRepository bundles,
        IOperationsLocationRepository locations,
        IOperationsShippingServiceRepository services,
        IOperationsSettingsRepository settings,
        TimeProvider timeProvider)
    {
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _bundles = bundles ?? throw new ArgumentNullException(nameof(bundles));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
        _services = services ?? throw new ArgumentNullException(nameof(services));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<GetOperationsForwardResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetOperationsForwardRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, IReadOnlyList<OperationsWarehouse> warehouses, Error? refused) =
            await _desk.OpenAsync(context, new[] { OperationsPermissions.BundlesManage, OperationsPermissions.BundlesFill }, cancellationToken);

        if (refused is not null)
        {
            return GetOperationsForwardResponse.Failure(refused);
        }

        Vixly.Operations.Domain.Settings.OperationsTenantSettings settings = await _settings.FindAsync(cancellationToken)
            ?? Vixly.Operations.Domain.Settings.OperationsTenantSettings.CreateDefault(context.RequiredTenantId, _timeProvider.GetUtcNow());
        List<OperationsWarehouse> hubs = warehouses.Where(warehouse => warehouse.IsHub).OrderBy(warehouse => warehouse.Code, StringComparer.Ordinal).ToList();
        OperationsWarehouse? here = request.WarehouseId is { } chosen ? hubs.FirstOrDefault(warehouse => warehouse.Id == chosen) : hubs.FirstOrDefault();

        if (here is null)
        {
            return request.WarehouseId is null
                ? GetOperationsForwardResponse.Success(hubs, null, Array.Empty<OperationsForwardGroup>(), false, false, Array.Empty<string>(), settings.WeightUnit,
                    new Dictionary<string, decimal?>())
                : GetOperationsForwardResponse.Failure(OperationsBundleErrors.NotFound);
        }

        Dictionary<Guid, OperationsWarehouse> all = (await _locations.ListWarehousesAsync(cancellationToken)).ToDictionary(warehouse => warehouse.Id);
        IReadOnlyList<(OperationsParcel Parcel, OperationsShipment Shipment)> parcels = await _bundles.ListToForwardAsync(here.Id, Take, cancellationToken);
        IReadOnlyList<OperationsBundle> waiting = await _bundles.ListWaitingBundlesAsync(here.Id, Take, cancellationToken);
        List<(Guid Destination, string Service, OperationsForwardItem Item, bool IsBundle)> rows = parcels
            .Where(row => row.Shipment.DestinationWarehouseId is not null)
            .Select(row => (row.Shipment.DestinationWarehouseId!.Value, row.Shipment.ServiceCode ?? string.Empty,
                new OperationsForwardItem(row.Parcel.Id, row.Parcel.Number ?? string.Empty, row.Shipment.Number, 1, row.Parcel.WeightKg ?? 0m, row.Parcel.ForwardUtc)
                {
                    Held = OperationsBundling.Ready(row.Parcel, row.Shipment) is not null
                }, false))
            .Concat(waiting.Select(bundle => (bundle.DestinationWarehouseId!.Value, bundle.ServiceCode,
                new OperationsForwardItem(bundle.Id, bundle.Number, null, bundle.ParcelCount, bundle.WeightKg ?? bundle.ParcelsWeightKg, bundle.ArrivedUtc), true)))
            .ToList();
        List<OperationsForwardGroup> groups = rows.GroupBy(row => (row.Destination, row.Service))
            .Select(group => new OperationsForwardGroup(group.Key.Destination, all.GetValueOrDefault(group.Key.Destination)?.Code ?? string.Empty,
                all.GetValueOrDefault(group.Key.Destination)?.Name ?? string.Empty, group.Key.Service,
                group.Where(row => !row.IsBundle).Select(row => row.Item).ToList(), group.Where(row => row.IsBundle).Select(row => row.Item).ToList()))
            .OrderBy(group => group.DestinationName, StringComparer.CurrentCulture).ThenBy(group => group.ServiceCode, StringComparer.Ordinal).ToList();
        IReadOnlyList<Vixly.Operations.Domain.Settings.OperationsShippingServiceSetup> services = (await _services.ListAsync(cancellationToken)).Where(service => service.Offered).ToList();
        return GetOperationsForwardResponse.Success(hubs, here, groups, OperationsBundleDesk.Can(access!, OperationsPermissions.BundlesManage, here),
            OperationsBundleDesk.Can(access!, OperationsPermissions.DispatchesManage, here), settings.BundleTypeList(), settings.WeightUnit,
            services.ToDictionary(service => service.ServiceCode, service => service.VolumetricDivisor, StringComparer.Ordinal));
    }
}
