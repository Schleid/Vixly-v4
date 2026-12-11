namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: OperationsGeoPoint.cs
//
// PURPOSE:
// A place on the map (driver and customer apps design 2026-12-10).
//
// RESPONSIBILITIES:
// - Carry a latitude, a longitude and, from the map service, its accuracy
//
// IMPORTANT NOTES:
// - Degrees, WGS 84 (what phones and map services use)
// =========================================================
public sealed record OperationsGeoPoint(decimal Latitude, decimal Longitude, string? Accuracy = null);
