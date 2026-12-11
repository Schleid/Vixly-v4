namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingRun.cs
//
// PURPOSE:
// One load or reset of a company's training data, and how it ended (owner, 2026-11-06, T-5).
//
// RESPONSIBILITIES:
// - Say whether it is running, done or stopped, with counts or the step that was refused
// - Give the portal passwords once, to the administrator who ran it
// - Say how far it is (owner, 2026-12-10): the part (emptying, loading), the chapter, the share done, and a time left from the last run
//
// IMPORTANT NOTES:
// - Kept in memory: a restart of the site forgets it (the data stays)
// =========================================================
public sealed class OperationsTrainingRun
{
    private IReadOnlyList<OperationsTrainingLogin> _logins = Array.Empty<OperationsTrainingLogin>();

    public OperationsTrainingRun(bool reset, Guid byUserId, DateTimeOffset startedUtc)
    {
        Reset = reset;
        ByUserId = byUserId;
        StartedUtc = startedUtc;
    }

    public bool Reset { get; }

    public Guid ByUserId { get; }

    public DateTimeOffset StartedUtc { get; }

    public DateTimeOffset? FinishedUtc { get; private set; }

    public bool Running => FinishedUtc is null;

    public string? StoppedAt { get; private set; }

    public string? StoppedCode { get; private set; }

    public int Customers { get; private set; }

    public int Shipments { get; private set; }

    public Task Work { get; set; } = Task.CompletedTask;

    // Owner, 2026-12-10: the progress bar. A reset empties the tables first (a small share), then loads.
    public const double ResetShare = 0.15;

    // A load that emptied a half-filled company first (owner, 2026-12-10) counts the emptying like a reset.
    public bool Emptied { get; private set; }

    // "reset" while emptying the tables, "load" while loading the story.
    public string Part { get; private set; } = "load";

    // The chapter of the story being loaded, or none while emptying.
    public string? Chapter { get; private set; }

    public int Step { get; private set; }

    public int Steps { get; private set; }

    // How much of the whole run is done, from 0 to 1.
    public double Done { get; private set; }

    // How long the last finished run of the same kind took for this company; none the first time.
    public TimeSpan? Expected { get; set; }

    public TimeSpan? Took => FinishedUtc - StartedUtc;

    public void Emptying(int done, int total)
    {
        (Part, Chapter, Step, Steps) = ("reset", null, done, total);
        Emptied = true;
        Done = total == 0 ? ResetShare : ResetShare * done / total;
    }

    // Loading: the chapter, its number and how much of the story is behind it (by weight).
    public void Loading(string chapter, int step, int steps, double storyDone)
    {
        double start = Reset || Emptied ? ResetShare : 0;
        (Part, Chapter, Step, Steps) = ("load", chapter, step, steps);
        Done = start + ((1 - start) * Math.Clamp(storyDone, 0, 1));
    }

    // The time left from the last run: none the first time, or once it took longer than last time.
    public TimeSpan? Left(DateTimeOffset utcNow) =>
        Expected is { } expected && Done > 0.02 && Running ? expected - (utcNow - StartedUtc) is { Ticks: > 0 } left ? left : null : null;

    public void Finished(int customers, int shipments, IReadOnlyList<OperationsTrainingLogin> logins, DateTimeOffset utcNow)
    {
        (Customers, Shipments, _logins, FinishedUtc, Done) = (customers, shipments, logins, utcNow, 1);
    }

    public void Stopped(string step, string code, DateTimeOffset utcNow)
    {
        (StoppedAt, StoppedCode, FinishedUtc) = (step, code, utcNow);
    }

    // The portal passwords, once, to the person who ran the load; nobody sees them again.
    public IReadOnlyList<OperationsTrainingLogin> TakeLogins(Guid userId)
    {
        if (userId != ByUserId)
        {
            return Array.Empty<OperationsTrainingLogin>();
        }

        IReadOnlyList<OperationsTrainingLogin> logins = _logins;
        _logins = Array.Empty<OperationsTrainingLogin>();
        return logins;
    }
}
