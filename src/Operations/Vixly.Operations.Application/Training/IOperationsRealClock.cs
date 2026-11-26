namespace Vixly.Operations.Application.Training;

// =========================================================
// FILE: IOperationsRealClock.cs
//
// PURPOSE:
// The real time, for a clock that can show another one (owner, 2026-11-06: training data dated over four weeks).
//
// RESPONSIBILITIES:
// - Give the wall-clock time whatever the clock shows
//
// IMPORTANT NOTES:
// - Only the staging training clock implements it; a signed call to Control always uses the real time (OperationsRealTime)
// =========================================================
public interface IOperationsRealClock
{
    DateTimeOffset RealUtcNow { get; }
}
