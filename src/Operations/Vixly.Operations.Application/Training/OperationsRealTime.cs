namespace Vixly.Operations.Application.Training;

// =========================================================
// FILE: OperationsRealTime.cs
//
// PURPOSE:
// The real time from any clock (owner, 2026-11-06).
//
// RESPONSIBILITIES:
// - Read through the training clock to the wall clock
//
// IMPORTANT NOTES:
// - For what another system checks against its own clock: signed tokens to Control
// =========================================================
public static class OperationsRealTime
{
    public static DateTimeOffset Now(TimeProvider clock) =>
        (clock ?? throw new ArgumentNullException(nameof(clock))) is IOperationsRealClock real ? real.RealUtcNow : clock.GetUtcNow();
}
