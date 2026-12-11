using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Application.Delivery;

// =========================================================
// FILE: OperationsRouteOrderStop.cs
//
// PURPOSE:
// One stop as the route ordering sees it (driver and customer apps design 2026-12-10, section 4.2).
//
// RESPONSIBILITIES:
// - Carry the stop, its current place in the route, its place on the map and, for a pickup, when it is ready
//
// IMPORTANT NOTES:
// - A delivery has no ready time: it may come first
// =========================================================
public sealed record OperationsRouteOrderStop(Guid Id, int Sequence, OperationsGeoPoint? Point, TimeOnly? ReadyFrom);
