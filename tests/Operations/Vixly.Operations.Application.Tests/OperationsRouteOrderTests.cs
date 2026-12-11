using Vixly.Operations.Application.Delivery;
using Vixly.Operations.Application.Locations;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Locations;

namespace Vixly.Operations.Application.Tests;

// =========================================================
// FILE: OperationsRouteOrderTests.cs
//
// PURPOSE:
// Proves Order the route and the address places behind it (driver and customer apps design 2026-12-10, sections 4.1 and 4.2).
//
// RESPONSIBILITIES:
// - From the warehouse, always the nearest stop next; a pickup ready later after the stops ready earlier; stops not on the map last
// - Places are looked up once, kept, refreshed after 30 days, at most MaxLookups at a time; a map service that cannot be reached fails nothing
//
// IMPORTANT NOTES:
// - Pure, with an in-memory store and map service; no database
// =========================================================
public sealed class OperationsRouteOrderTests
{
    private static readonly OperationsGeoPoint Warehouse = new(25.7600m, -80.1900m);

    private static OperationsRouteOrderStop Stop(int sequence, decimal? latitude, TimeOnly? ready = null) =>
        new(Guid.NewGuid(), sequence, latitude is { } lat ? new OperationsGeoPoint(lat, -80.1900m) : null, ready);

    [Fact]
    public void Order_GoesToTheNearestStopEachTime_FromTheWarehouse()
    {
        OperationsRouteOrderStop far = Stop(1, 25.9000m);
        OperationsRouteOrderStop near = Stop(2, 25.7700m);
        OperationsRouteOrderStop middle = Stop(3, 25.8200m);

        Assert.Equal(new[] { near.Id, middle.Id, far.Id }, OperationsRouteOrder.Order(Warehouse, new[] { far, near, middle }));
    }

    [Fact]
    public void Order_PutsAPickupReadyLaterAfterTheStopsReadyEarlier_AndStopsNotOnTheMapLast()
    {
        OperationsRouteOrderStop lost = Stop(1, null);
        OperationsRouteOrderStop afternoon = Stop(2, 25.7610m, new TimeOnly(14, 0));
        OperationsRouteOrderStop delivery = Stop(3, 25.9000m);
        OperationsRouteOrderStop morning = Stop(4, 25.9100m, new TimeOnly(9, 0));
        OperationsRouteOrderStop lostToo = Stop(5, null);

        Assert.Equal(new[] { delivery.Id, morning.Id, afternoon.Id, lost.Id, lostToo.Id },
            OperationsRouteOrder.Order(Warehouse, new[] { lost, afternoon, delivery, morning, lostToo }));
    }

    [Fact]
    public void Order_WithoutTheWarehousesPlace_StartsWithTheFirstStop()
    {
        OperationsRouteOrderStop first = Stop(1, 25.9000m);
        OperationsRouteOrderStop second = Stop(2, 25.7000m);
        OperationsRouteOrderStop third = Stop(3, 25.8900m);

        Assert.Equal(new[] { first.Id, third.Id, second.Id }, OperationsRouteOrder.Order(null, new[] { first, second, third }));
    }

    [Fact]
    public void Distance_IsAsTheCrowFlies()
    {
        double km = OperationsRouteOrder.KilometresBetween(new OperationsGeoPoint(25.7617m, -80.1918m), new OperationsGeoPoint(26.1224m, -80.1373m));
        Assert.InRange(km, 39.5, 40.8);
    }

    [Fact]
    public async Task Places_AreLookedUpOnce_KeptAndRefreshedAfter30Days()
    {
        Clock clock = new(new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.Zero));
        Store store = new();
        Geocoder geocoder = new();
        OperationsAddressPoints points = new(store, geocoder, clock);
        OperationsPostalAddress home = OperationsPostalAddress.Create("12 Palm Street", null, "Miami", "FL", "33101", "US");
        OperationsPostalAddress nowhere = OperationsPostalAddress.Create("Nowhere", null, "Miami", "FL", "33101", "US");

        IReadOnlyDictionary<string, OperationsGeoPoint> found = await points.LocateAsync(Guid.NewGuid(), new[] { home, nowhere, home }, CancellationToken.None);
        await points.LocateAsync(Guid.NewGuid(), new[] { home, nowhere }, CancellationToken.None);

        Assert.Single(found);
        Assert.True(found.ContainsKey(OperationsAddressPoint.KeyOf(home)));
        Assert.Equal(2, geocoder.Calls);
        Assert.Equal(2, store.Points.Count);

        clock.Now = clock.Now.AddDays(31);
        await points.LocateAsync(Guid.NewGuid(), new[] { home }, CancellationToken.None);
        Assert.Equal(3, geocoder.Calls);
    }

    [Fact]
    public async Task Places_ThatCannotBeLookedUp_FailNothing_AndAPlaceSetByHandIsKnown()
    {
        Clock clock = new(new DateTimeOffset(2026, 12, 10, 12, 0, 0, TimeSpan.Zero));
        Store store = new();
        Geocoder geocoder = new() { Down = true };
        OperationsAddressPoints points = new(store, geocoder, clock);
        OperationsPostalAddress home = OperationsPostalAddress.Create("12 Palm Street", null, "Miami", "FL", "33101", "US");

        Assert.Empty(await points.LocateAsync(Guid.NewGuid(), new[] { home }, CancellationToken.None));
        Assert.Empty(store.Points);

        await points.PlaceAsync(Guid.NewGuid(), home, 25.77m, -80.19m, Guid.NewGuid(), CancellationToken.None);
        Assert.Equal(25.77m, (await points.KnownAsync(new[] { home }, CancellationToken.None))[OperationsAddressPoint.KeyOf(home)].Latitude);
    }

    [Fact]
    public async Task Places_AreLookedUpAtMostMaxLookupsAtATime()
    {
        Geocoder geocoder = new();
        OperationsAddressPoints points = new(new Store(), geocoder, new Clock(DateTimeOffset.UtcNow));
        IEnumerable<OperationsPostalAddress> many = Enumerable.Range(1, OperationsAddressPoints.MaxLookups + 5)
            .Select(number => OperationsPostalAddress.Create(number + " Palm Street", null, "Miami", "FL", "33101", "US"));

        await points.LocateAsync(Guid.NewGuid(), many, CancellationToken.None);

        Assert.Equal(OperationsAddressPoints.MaxLookups, geocoder.Calls);
    }

    private sealed class Clock(DateTimeOffset now) : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = now;

        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class Store : IOperationsAddressPointRepository
    {
        public List<OperationsAddressPoint> Points { get; } = new();

        public Task<IReadOnlyList<OperationsAddressPoint>> ListAsync(IReadOnlyCollection<string> addressKeys, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<OperationsAddressPoint>>(Points.Where(point => addressKeys.Contains(point.AddressKey)).ToList());

        public void Add(OperationsAddressPoint point) => Points.Add(point);
    }

    private sealed class Geocoder : IOperationsGeocoder
    {
        public int Calls { get; private set; }

        public bool Down { get; init; }

        public bool IsConfigured => true;

        public Task<OperationsGeoPoint?> FindAsync(OperationsPostalAddress address, CancellationToken cancellationToken)
        {
            Calls++;

            if (Down)
            {
                throw new HttpRequestException("down");
            }

            return Task.FromResult(address.Line1 == "Nowhere" ? null : new OperationsGeoPoint(25.7m + (Calls / 1000m), -80.19m, "ROOFTOP"));
        }
    }
}
