namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsDataExportAllowance.cs
//
// PURPOSE:
// Asks Control whether the Owner may export the company’s data now: the payment rule (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Return the answer, what is overdue, or that Control could not answer
//
// IMPORTANT NOTES:
// - Control decides; Operations only shows and obeys
// - Not answered: the export is not started (try again later)
// =========================================================
public interface IOperationsDataExportAllowance
{
    Task<OperationsDataExportAllowance> CheckAsync(Guid tenantId, CancellationToken cancellationToken);
}
