using Vixly.Operations.Application.Training;

namespace Vixly.Operations.Infrastructure.Training;

// =========================================================
// FILE: OperationsTrainingClosed.cs
//
// PURPOSE:
// The training gate everywhere but staging: always closed (owner, 2026-11-06, T-2).
//
// RESPONSIBILITIES:
// - Say no, without asking anyone
//
// IMPORTANT NOTES:
// - Production never registers anything else, so training data can never be loaded or reset there
// =========================================================
public sealed class OperationsTrainingClosed : IOperationsTrainingGate
{
    public Task<bool> IsOpenAsync(Guid tenantId, CancellationToken cancellationToken) => Task.FromResult(false);
}
