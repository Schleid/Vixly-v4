using Vixly.Operations.Domain.Locations;

namespace Vixly.OperationsHelpCapture;

// =========================================================
// FILE: CaptureWarehouseData.cs
// PURPOSE:
// Supplies one fictional warehouse for the screen setup controls.
// RESPONSIBILITIES:
// - Keep capture examples independent of live company locations.
// IMPORTANT NOTES:
// - These entities are never saved or sent to any service.
// =========================================================
public static class CaptureWarehouseData
{
    public static IReadOnlyList<OperationsWarehouse> Create() => new[]
    {
        OperationsWarehouse.Create(Guid.Parse("11111111-1111-4111-8111-111111111111"),
            Guid.Parse("22222222-2222-4222-8222-222222222222"),
            new("MIA", "Demo receiving warehouse", OperationsPostalAddress.Create("10 Example Way", null, "Doral", "FL", "33100", "US"),
                null, null, null, false), OperationsWarehouseRoles.Receiving, true,
            DateTimeOffset.Parse("2026-11-11T12:00:00Z", System.Globalization.CultureInfo.InvariantCulture))
    };
}
