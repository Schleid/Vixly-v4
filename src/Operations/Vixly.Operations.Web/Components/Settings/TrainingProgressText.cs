using System.Globalization;
using Microsoft.Extensions.Localization;
using Vixly.Operations.Resources;
using Vixly.Operations.Web.Hosting.Training;

namespace Vixly.Operations.Web.Components.Settings;

// =========================================================
// FILE: TrainingProgressText.cs
//
// PURPOSE:
// The words under the training data's progress bar (owner, 2026-12-10).
//
// RESPONSIBILITIES:
// - Say what is being done: emptying the tables (n of N), or loading a chapter (n of N)
// - Say about how long is left, in minutes, when the last run tells
//
// IMPORTANT NOTES:
// - Text from OperationsText (L-10); used by the page and by the progress address alike
// =========================================================
public static class TrainingProgressText
{
    public static string Label(IStringLocalizer<OperationsText> text, OperationsTrainingRun run)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(run);

        if (run.Part == "reset")
        {
            return Vixly.Shared.Localization.VixlyText.Format(text, "ui.training.progress_emptying", new Dictionary<string, object> { ["step"] = run.Step, ["steps"] = run.Steps });
        }

        if (run.Chapter is null)
        {
            return text["ui.training.progress_starting"].Value;
        }

        return Vixly.Shared.Localization.VixlyText.Format(text, "ui.training.progress_loading", new Dictionary<string, object>
        {
            ["chapter"] = text["ui.training.chapter." + run.Chapter].Value, ["step"] = run.Step, ["steps"] = run.Steps
        });
    }

    public static string? Left(IStringLocalizer<OperationsText> text, TimeSpan? left)
    {
        ArgumentNullException.ThrowIfNull(text);
        return left is { } time
            ? Vixly.Shared.Localization.VixlyText.Format(text, "ui.training.progress_left", "minutes", Math.Max(1, (int)Math.Ceiling(time.TotalMinutes)).ToString(CultureInfo.InvariantCulture))
            : null;
    }
}
