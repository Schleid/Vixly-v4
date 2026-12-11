using System.Text.Json;
using Vixly.Operations.Infrastructure.Maps;

namespace Vixly.Operations.Infrastructure.Tests;

// =========================================================
// FILE: OperationsTravelTimesTests.cs
//
// PURPOSE:
// Proves how the Routes API's answer is read (driver and customer apps design 2026-12-10, section 4.3).
//
// RESPONSIBILITIES:
// - A duration in seconds becomes whole minutes, rounded up; no route gives none
//
// IMPORTANT NOTES:
// - No network: the answers are Google's documented shapes
// =========================================================
public sealed class OperationsTravelTimesTests
{
    [Theory]
    [InlineData("""{"routes":[{"duration":"523s"}]}""", 9)]
    [InlineData("""{"routes":[{"duration":"60s"}]}""", 1)]
    [InlineData("""{"routes":[{"duration":"0s"}]}""", 0)]
    public void ADuration_IsWholeMinutesRoundedUp(string json, int minutes)
    {
        using JsonDocument answer = JsonDocument.Parse(json);
        Assert.Equal(minutes, GoogleOperationsTravelTimes.Read(answer.RootElement));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"routes":[]}""")]
    [InlineData("""{"routes":[{"duration":"soon"}]}""")]
    public void NoRoute_GivesNone(string json)
    {
        using JsonDocument answer = JsonDocument.Parse(json);
        Assert.Null(GoogleOperationsTravelTimes.Read(answer.RootElement));
    }
}
