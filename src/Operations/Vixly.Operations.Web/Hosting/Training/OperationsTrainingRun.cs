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

    public void Done(int customers, int shipments, IReadOnlyList<OperationsTrainingLogin> logins, DateTimeOffset utcNow)
    {
        (Customers, Shipments, _logins, FinishedUtc) = (customers, shipments, logins, utcNow);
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
