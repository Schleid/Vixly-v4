using System.Text.Json;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Infrastructure.Maps;

namespace Vixly.Operations.Infrastructure.Tests;

// =========================================================
// FILE: OperationsGeocoderTests.cs
//
// PURPOSE:
// Proves how the map service's answers are read (driver and customer apps design 2026-12-10, A-12).
//
// RESPONSIBILITIES:
// - A place with its accuracy; nothing found; a refusal throws so nothing is kept
//
// IMPORTANT NOTES:
// - No network: the answers are Google's documented shapes
// =========================================================
public sealed class OperationsGeocoderTests
{
    [Fact]
    public void AnAnswer_GivesThePlaceAndItsAccuracy()
    {
        using JsonDocument answer = JsonDocument.Parse("""
            {"status":"OK","results":[{"geometry":{"location":{"lat":25.7741728,"lng":-80.19362},"location_type":"ROOFTOP"}}]}
            """);

        OperationsGeoPoint? point = GoogleOperationsGeocoder.Read(answer.RootElement);

        Assert.NotNull(point);
        Assert.Equal(25.7741728m, point.Latitude);
        Assert.Equal(-80.19362m, point.Longitude);
        Assert.Equal("ROOFTOP", point.Accuracy);
    }

    [Fact]
    public void NothingFound_GivesNone()
    {
        using JsonDocument answer = JsonDocument.Parse("""{"status":"ZERO_RESULTS","results":[]}""");
        Assert.Null(GoogleOperationsGeocoder.Read(answer.RootElement));
    }

    [Theory]
    [InlineData("REQUEST_DENIED")]
    [InlineData("OVER_QUERY_LIMIT")]
    [InlineData("INVALID_REQUEST")]
    public void ARefusal_Throws_SoNothingIsKept(string status)
    {
        using JsonDocument answer = JsonDocument.Parse("{\"status\":\"" + status + "\"}");
        Assert.Throws<HttpRequestException>(() => GoogleOperationsGeocoder.Read(answer.RootElement));
    }
}
