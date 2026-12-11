using Vixly.Operations.Domain.Locations;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsGeocoder.cs
//
// PURPOSE:
// Finds where an address is on the map (driver and customer apps design 2026-12-10, section 4.1).
//
// RESPONSIBILITIES:
// - Turn an address into a latitude and a longitude, with the map service's accuracy
//
// IMPORTANT NOTES:
// - Implemented in Infrastructure (Google Maps Platform); off when no key is set
// - None when the map service finds nothing; throws only when it cannot be reached
// =========================================================
public interface IOperationsGeocoder
{
    bool IsConfigured { get; }

    Task<OperationsGeoPoint?> FindAsync(OperationsPostalAddress address, CancellationToken cancellationToken);
}
