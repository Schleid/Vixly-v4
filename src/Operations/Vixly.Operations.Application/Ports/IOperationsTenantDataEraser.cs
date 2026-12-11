namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsTenantDataEraser.cs
//
// PURPOSE:
// Deletes a closed company’s rows from the database, in rounds (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Delete up to a number of rows; say how many and whether nothing is left
//
// IMPORTANT NOTES:
// - Only the company’s rows: every statement is filtered by its id
// - Safe to run again: each round deletes what is left
// =========================================================
public interface IOperationsTenantDataEraser
{
    Task<(long Rows, bool Finished)> EraseAsync(Guid tenantId, int maxRows, CancellationToken cancellationToken);
}
