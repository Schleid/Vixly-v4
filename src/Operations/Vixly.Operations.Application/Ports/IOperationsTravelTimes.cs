namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsTravelTimes.cs
//
// PURPOSE:
// How long the drive is between two places by road (driver and customer apps design 2026-12-10, section 4.3).
//
// RESPONSIBILITIES:
// - Give the driving time in minutes, without traffic
//
// IMPORTANT NOTES:
// - Implemented in Infrastructure (Google Routes API, Essentials); off when no key is set
// - None when the service gives no route or cannot be reached: the caller keeps its straight-line estimate
// =========================================================
public interface IOperationsTravelTimes
{
    bool IsConfigured { get; }

    Task<int?> MinutesAsync(OperationsGeoPoint from, OperationsGeoPoint to, CancellationToken cancellationToken);
}
