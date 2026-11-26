namespace Vixly.Operations.Application.Training;

// =========================================================
// FILE: IOperationsTrainingGate.cs
//
// PURPOSE:
// Whether a company may load and reset training data (owner, 2026-11-06, T-2 and T-3).
//
// RESPONSIBILITIES:
// - Answer for one company: staging, and tagged `training` in Control
//
// IMPORTANT NOTES:
// - Closed everywhere by default (OperationsTrainingClosed); only a staging Operations.Web registers one that can open
// =========================================================
public interface IOperationsTrainingGate
{
    // The URL of the Training data page, hidden from the menu while the gate is closed.
    const string Page = "/staff/settings/training-data";

    Task<bool> IsOpenAsync(Guid tenantId, CancellationToken cancellationToken);
}
