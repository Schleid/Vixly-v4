using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Locations;

namespace Vixly.Operations.Application.Locations;

// =========================================================
// FILE: OperationsAddressPoints.cs
//
// PURPOSE:
// Where addresses are on the map, looked up when needed (driver and customer apps design 2026-12-10, section 4.1).
//
// RESPONSIBILITIES:
// - Give the known places of some addresses (no map service call)
// - Look up the missing or stale ones with the map service, a bounded number at a time, and keep them
// - Place an address by hand (staff's pin wins over the map service)
//
// IMPORTANT NOTES:
// - The caller saves (unit of work); a map service that cannot be reached leaves the address without a place, never fails the caller
// - At most MaxLookups calls per use, so a long route never waits on hundreds of calls
// =========================================================
public sealed class OperationsAddressPoints
{
    public const int MaxLookups = 60;

    private readonly IOperationsAddressPointRepository _points;

    private readonly IOperationsGeocoder _geocoder;

    private readonly TimeProvider _timeProvider;

    public OperationsAddressPoints(IOperationsAddressPointRepository points, IOperationsGeocoder geocoder, TimeProvider timeProvider)
    {
        _points = points ?? throw new ArgumentNullException(nameof(points));
        _geocoder = geocoder ?? throw new ArgumentNullException(nameof(geocoder));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public bool CanLookUp => _geocoder.IsConfigured;

    // The places known for these addresses, by address key; addresses without a place are left out.
    public async Task<IReadOnlyDictionary<string, OperationsGeoPoint>> KnownAsync(IEnumerable<OperationsPostalAddress> addresses, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(addresses);
        List<string> keys = addresses.Select(OperationsAddressPoint.KeyOf).Distinct(StringComparer.Ordinal).ToList();

        if (keys.Count == 0)
        {
            return new Dictionary<string, OperationsGeoPoint>(StringComparer.Ordinal);
        }

        return (await _points.ListAsync(keys, cancellationToken)).Where(point => point.HasPlace)
            .ToDictionary(point => point.AddressKey, point => new OperationsGeoPoint(point.Latitude, point.Longitude, point.Accuracy), StringComparer.Ordinal);
    }

    // Looks up the addresses with no place yet, or a stale one, then gives every place known; the caller saves.
    public async Task<IReadOnlyDictionary<string, OperationsGeoPoint>> LocateAsync(Guid tenantId, IEnumerable<OperationsPostalAddress> addresses, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(addresses);
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        Dictionary<string, OperationsPostalAddress> byKey = new(StringComparer.Ordinal);

        foreach (OperationsPostalAddress address in addresses)
        {
            byKey.TryAdd(OperationsAddressPoint.KeyOf(address), address);
        }

        Dictionary<string, OperationsAddressPoint> known = (await _points.ListAsync(byKey.Keys.ToList(), cancellationToken)).ToDictionary(point => point.AddressKey, StringComparer.Ordinal);
        int lookups = 0;

        foreach ((string key, OperationsPostalAddress address) in byKey)
        {
            known.TryGetValue(key, out OperationsAddressPoint? point);

            if (!_geocoder.IsConfigured || lookups >= MaxLookups || (point is not null && !point.Stale(utcNow)))
            {
                continue;
            }

            lookups++;
            OperationsGeoPoint? found;

            try
            {
                found = await _geocoder.FindAsync(address, cancellationToken);
            }
            catch (Exception exception) when ((exception is HttpRequestException || exception is TaskCanceledException) && !cancellationToken.IsCancellationRequested)
            {
                // The geocoder logs it; the addresses left keep the place they had, or none, until next time.
                break;
            }

            if (point is null)
            {
                point = OperationsAddressPoint.Start(tenantId, key, utcNow);
                _points.Add(point);
                known[key] = point;
            }

            if (found is null)
            {
                point.Missing(utcNow);
            }
            else
            {
                point.Found(found.Latitude, found.Longitude, found.Accuracy, utcNow);
            }
        }

        return known.Values.Where(point => point.HasPlace)
            .ToDictionary(point => point.AddressKey, point => new OperationsGeoPoint(point.Latitude, point.Longitude, point.Accuracy), StringComparer.Ordinal);
    }

    // Staff place the address by hand; the caller saves.
    public async Task PlaceAsync(Guid tenantId, OperationsPostalAddress address, decimal latitude, decimal longitude, Guid userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(address);
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        string key = OperationsAddressPoint.KeyOf(address);
        OperationsAddressPoint? point = (await _points.ListAsync(new[] { key }, cancellationToken)).FirstOrDefault();

        if (point is null)
        {
            point = OperationsAddressPoint.Start(tenantId, key, utcNow);
            _points.Add(point);
        }

        point.Place(latitude, longitude, userId, utcNow);
    }
}
