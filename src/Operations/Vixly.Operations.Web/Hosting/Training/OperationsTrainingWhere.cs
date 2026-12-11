using System.Text.RegularExpressions;

namespace Vixly.Operations.Web.Hosting.Training;

// =========================================================
// FILE: OperationsTrainingWhere.cs
//
// PURPOSE:
// Names the step of the training story that met an unexpected error, for the Training data page (owner, 2026-11-06).
//
// RESPONSIBILITIES:
// - The story's own line first (OperationsTrainingStory or OperationsTrainingSetup), then the helper it called, never the generic database plumbing
// - Short: class, method and line, without the build folder
//
// IMPORTANT NOTES:
// - Line numbers exist only where the build ships its symbols (staging does)
// - Nothing found: "unexpected"
// =========================================================
public static partial class OperationsTrainingWhere
{
    private static readonly string[] Plumbing = { "OperationsTrainingSteps.WithAsync", "OperationsTrainingSteps.Query", "OperationsTrainingSteps.Use" };

    public static string Find(string? stackTrace)
    {
        List<(string Name, string Line)> frames = (stackTrace ?? string.Empty).Split('\n')
            .Select(line => Frame().Match(line.Trim()))
            .Where(match => match.Success && Class().IsMatch(match.Groups["full"].Value))
            .Select(match => (Name(match.Groups["full"].Value), match.Groups["line"].Success ? match.Groups["line"].Value : string.Empty))
            .Where(frame => !Plumbing.Contains(frame.Item1, StringComparer.Ordinal))
            .Distinct()
            .ToList();

        if (frames.Count == 0)
        {
            return "unexpected";
        }

        int story = frames.FindIndex(frame => frame.Name.StartsWith("OperationsTrainingStory.", StringComparison.Ordinal) || frame.Name.StartsWith("OperationsTrainingSetup.", StringComparison.Ordinal));

        return story <= 0 ? Text(frames[0]) : Text(frames[story]) + " (" + Text(frames[0]) + ")";
    }

    private static string Text((string Name, string Line) frame)
    {
        return frame.Line.Length > 0 ? frame.Name + ", line " + frame.Line : frame.Name;
    }

    // "Vixly...OperationsTrainingSetup.<>c__DisplayClass12_0.<<RunAsync>b__3>d.MoveNext" becomes "OperationsTrainingSetup.RunAsync".
    private static string Name(string full)
    {
        string type = Class().Match(full).Value;
        MatchCollection inner = Inner().Matches(full);
        string method = inner.Count > 0 ? inner[^1].Groups[1].Value : full[(full.LastIndexOf('.') + 1)..].Split('[')[0];
        return type + "." + method;
    }

    [GeneratedRegex(@"^at (?<full>[^(]+)\(.*?\)(?: in .*:line (?<line>\d+))?", RegexOptions.CultureInvariant)]
    private static partial Regex Frame();

    [GeneratedRegex(@"OperationsTraining\w+", RegexOptions.CultureInvariant)]
    private static partial Regex Class();

    [GeneratedRegex(@"<(\w+)>", RegexOptions.CultureInvariant)]
    private static partial Regex Inner();
}
