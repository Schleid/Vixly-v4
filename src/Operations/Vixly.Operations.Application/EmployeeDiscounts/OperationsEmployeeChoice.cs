namespace Vixly.Operations.Application.EmployeeDiscounts;

// =========================================================
// FILE: OperationsEmployeeChoice.cs
//
// PURPOSE:
// A member of staff who may be given a discount level (owner, 2026-11-05, E-3).
//
// RESPONSIBILITIES:
// - Carry their id and name
//
// IMPORTANT NOTES:
// - Active staff only, never the person choosing (E-7)
// =========================================================
public sealed record OperationsEmployeeChoice(Guid UserId, string Name);
