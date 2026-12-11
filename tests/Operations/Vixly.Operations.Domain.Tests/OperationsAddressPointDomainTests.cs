using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsAddressPointDomainTests.cs
//
// PURPOSE:
// Proves where an address is on the map (driver and customer apps design 2026-12-10, section 4.1).
//
// RESPONSIBILITIES:
// - The key: the same address however spaced or capitalised; another address, another key
// - The map service's place is refreshed after 30 days; a place set by staff wins and is kept
// - A place off the map is refused
//
// IMPORTANT NOTES:
// - No database
// =========================================================
public sealed class OperationsAddressPointDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 10, 12, 0, 0, TimeSpan.Zero);

    private static readonly Guid Tenant = Guid.NewGuid();

    private static OperationsPostalAddress Address(string line1 = "12 Palm Street", string city = "Miami") =>
        OperationsPostalAddress.Create(line1, null, city, "FL", "33101", "US");

    [Fact]
    public void TheKey_IsTheSameForTheSameAddress_AndHoldsNoAddressText()
    {
        string key = OperationsAddressPoint.KeyOf(Address());

        Assert.Equal(key, OperationsAddressPoint.KeyOf(Address("  12  palm STREET ", "MIAMI")));
        Assert.NotEqual(key, OperationsAddressPoint.KeyOf(Address("14 Palm Street")));
        Assert.Equal(OperationsAddressPoint.KeyLength, key.Length);
        Assert.DoesNotContain("palm", key, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void TheMapServicesPlace_IsLookedUpAgainAfter30Days()
    {
        OperationsAddressPoint point = OperationsAddressPoint.Start(Tenant, OperationsAddressPoint.KeyOf(Address()), Now);
        Assert.False(point.HasPlace);

        point.Found(25.7741234567m, -80.1934m, "ROOFTOP", Now);

        Assert.True(point.HasPlace);
        Assert.Equal(25.774123m, point.Latitude);
        Assert.Equal(OperationsAddressPointSource.MapService, point.Source);
        Assert.False(point.Stale(Now.AddDays(29)));
        Assert.True(point.Stale(Now.AddDays(30)));
    }

    [Fact]
    public void APlaceSetByStaff_WinsOverTheMapService_AndIsNeverLookedUpAgain()
    {
        Guid user = Guid.NewGuid();
        OperationsAddressPoint point = OperationsAddressPoint.Start(Tenant, OperationsAddressPoint.KeyOf(Address()), Now);
        point.Place(25.1m, -80.2m, user, Now);

        point.Found(26m, -81m, "APPROXIMATE", Now.AddDays(40));
        point.Missing(Now.AddDays(41));

        Assert.True(point.HasPlace);
        Assert.Equal(25.1m, point.Latitude);
        Assert.Equal(OperationsAddressPointSource.Staff, point.Source);
        Assert.Equal(user, point.PlacedByUserId);
        Assert.False(point.Stale(Now.AddDays(400)));
    }

    [Theory]
    [InlineData(91, 0)]
    [InlineData(-91, 0)]
    [InlineData(0, 181)]
    [InlineData(0, -181)]
    public void APlaceOffTheMap_IsRefused(double latitude, double longitude)
    {
        OperationsAddressPoint point = OperationsAddressPoint.Start(Tenant, OperationsAddressPoint.KeyOf(Address()), Now);

        DomainException refused = Assert.Throws<DomainException>(() => point.Place((decimal)latitude, (decimal)longitude, Guid.NewGuid(), Now));
        Assert.Equal(OperationsLocationErrors.PlaceInvalid, refused.Error);
    }
}
