namespace Vixly.Operations.Application.Collections;

// =========================================================
// FILE: OperationsWarehouseChoice.cs
//
// PURPOSE:
// A warehouse a pickup area may bring its goods to.
//
// RESPONSIBILITIES:
// - Carry the id and the name
//
// IMPORTANT NOTES:
// - Active warehouses only
// =========================================================
public sealed record OperationsWarehouseChoice(Guid Id, string Name);
