namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsCollectionDate.cs
//
// PURPOSE:
// A date a pickup area serves and can still be booked, and whether it is full.
//
// RESPONSIBILITIES:
// - Carry the date and the full flag
//
// IMPORTANT NOTES:
// - Full when the area’s pickups per day are reached
// =========================================================
public sealed record OperationsCollectionDate(DateOnly Date, bool Full);
