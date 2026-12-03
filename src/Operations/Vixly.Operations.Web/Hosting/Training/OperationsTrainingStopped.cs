namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingStopped.cs
//
// PURPOSE:
// A training load that a rule refused (owner, 2026-11-06, T-5): the step and the reason, for the administrator.
//
// RESPONSIBILITIES:
// - Carry the step's name and the refusal's code
//
// IMPORTANT NOTES:
// - Shown on the Training data page; the reset left the company as it was or the load stopped there
// =========================================================
public sealed class OperationsTrainingStopped : Exception
{
    public OperationsTrainingStopped(string step, string code)
        : base("Training data stopped at \"" + step + "\": " + code + ".")
    {
        Step = step;
        Code = code;
    }

    public string Step { get; }

    public string Code { get; }
}
