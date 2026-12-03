using Vixly.Operations.Application.Training;

namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingClock.cs
//
// PURPOSE:
// Staging's clock (owner, 2026-11-06, T-9): the real time, except inside a training load, where each step happens on its own day of the last four weeks.
//
// RESPONSIBILITIES:
// - Show the real time to everyone else
// - Show the training day to the load only, through its own async flow (At)
// - Give the real time to whoever needs it (IOperationsRealClock): signed calls to Control
//
// IMPORTANT NOTES:
// - Registered only when Operations.Web runs as Staging; Production keeps TimeProvider.System
// - The shift travels with the load's async flow only (AsyncLocal): a request served at the same moment sees the real time
// =========================================================
public sealed class OperationsTrainingClock : TimeProvider, IOperationsRealClock
{
    private static readonly AsyncLocal<TimeSpan?> Shift = new();

    public static OperationsTrainingClock Instance { get; } = new();

    private OperationsTrainingClock()
    {
    }

    public DateTimeOffset RealUtcNow => System.GetUtcNow();

    public override TimeZoneInfo LocalTimeZone => System.LocalTimeZone;

    public override DateTimeOffset GetUtcNow() => Shift.Value is { } shift ? System.GetUtcNow() + shift : System.GetUtcNow();

    // From now on, in this flow only, the clock shows this moment and runs on from it; Now() goes back to the real time.
    public static void At(DateTimeOffset moment) => Shift.Value = moment - System.GetUtcNow();

    public static void Now() => Shift.Value = null;
}
