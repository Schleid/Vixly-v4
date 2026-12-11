using System.Net;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Vixly.Operations.Web.Tests;

// =========================================================
// FILE: OperationsTrainingCoverage.cs
//
// PURPOSE:
// The rule that keeps training data up to date (owner, 2026-12-03): every area of the menu opens with something in it.
//
// RESPONSIBILITIES:
// - Read the staff menu as the company Owner sees it, after a training load
// - Open each area, at each warehouse when the page is per warehouse, and look for the area's own "nothing here" sentence
// - List what is empty, apart from the named exceptions and their reasons
//
// IMPORTANT NOTES:
// - The "nothing here" sentences are the English resource texts whose key ends in .none, .empty or .nothing
// - A new menu item fails the build until the training story fills it or it is added to Exceptions with its reason
// - VIXLY_TRAINING_REPORT=<file> writes what each area shows instead of failing (to find the gaps)
// =========================================================
internal static class OperationsTrainingCoverage
{
    // Areas that may open empty on a training company, and why.
    public static readonly IReadOnlyDictionary<string, string> Exceptions = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["/staff/settings/training-data"] = "the page that loads the training data",
        ["/staff/help"] = "help articles, not records",
        ["/staff/settings/api"] = "a training company has no API keys or webhooks (T-6)",
        ["/staff/settings/email"] = "the company sends through Vixly's server on staging",
        ["/staff/drive"] = "the routes belong to the fictional drivers; a trainee driver gets one when the hub plans a route for them",
    };

    // A sentence that may show on an area that has records (a section of the page, not the page), and why: "area key".
    public static readonly IReadOnlyDictionary<string, string> AllowedSentences = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["/staff/site ui.editor.site.publish.none"] = "says the site has no unpublished change, not that it is empty",
        ["/staff/settings/payments ui.editor.none"] = "card readers need the company's own Stripe account, which a training company never has (T-6)",
    };

    private static readonly Regex Links = new("href=\"(/staff/[a-z0-9/\\-]+)\"", RegexOptions.Compiled);

    public static async Task<IReadOnlyList<string>> GapsAsync(CookieClient owner, IReadOnlyCollection<Guid> warehouses)
    {
        Dictionary<string, string> empty = EmptySentences();
        string menu = (await owner.GetAsync("/staff")).Html;
        List<string> areas = Links.Matches(menu).Select(match => match.Groups[1].Value).Distinct(StringComparer.Ordinal).OrderBy(item => item, StringComparer.Ordinal).ToList();
        List<string> gaps = new();
        List<string> report = new();

        foreach (string area in areas)
        {
            if (Exceptions.ContainsKey(area) || area.StartsWith("/staff/help/", StringComparison.Ordinal))
            {
                report.Add(area + "  [exception] " + (Exceptions.TryGetValue(area, out string? why) ? why : "help articles, not records"));
                continue;
            }

            (HttpResponseMessage response, string html) = await owner.GetAsync(area);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                gaps.Add(area + ": " + (int)response.StatusCode);
                report.Add(area + "  [status " + (int)response.StatusCode + "]");
                continue;
            }

            List<string> found = Found(area, html, empty);

            if (found.Count > 0 && html.Contains("warehouse=", StringComparison.Ordinal))
            {
                foreach (Guid warehouse in warehouses)
                {
                    (HttpResponseMessage at, string atHtml) = await owner.GetAsync(area + "?warehouse=" + warehouse);

                    if (at.StatusCode == HttpStatusCode.OK && Found(area, atHtml, empty).Count == 0)
                    {
                        found.Clear();
                        break;
                    }
                }
            }

            report.Add(area + (found.Count == 0 ? "  ok" : "  EMPTY " + string.Join(" | ", found)));

            if (found.Count > 0)
            {
                gaps.Add(area + ": " + string.Join(" | ", found));
            }
        }

        string? file = Environment.GetEnvironmentVariable("VIXLY_TRAINING_REPORT");

        if (!string.IsNullOrEmpty(file))
        {
            await File.WriteAllLinesAsync(file, report);
            return Array.Empty<string>();
        }

        return gaps;
    }

    private static List<string> Found(string area, string html, Dictionary<string, string> empty)
    {
        string text = WebUtility.HtmlDecode(html);
        return empty.Where(item => !AllowedSentences.ContainsKey(area + " " + item.Key) && text.Contains(">" + item.Value + "<", StringComparison.Ordinal))
            .Select(item => item.Key + " \"" + item.Value + "\"").ToList();
    }

    private static Dictionary<string, string> EmptySentences()
    {
        string root = AppContext.BaseDirectory;

        while (!File.Exists(Path.Combine(root, "Vixly.Operations.slnx")))
        {
            root = Path.GetDirectoryName(root) ?? throw new InvalidOperationException("Repository root not found.");
        }

        return XDocument.Load(Path.Combine(root, "src", "Operations", "Vixly.Operations.Resources", "OperationsText.resx")).Root!.Elements("data")
            .Select(item => ((string)item.Attribute("name")!, ((string?)item.Element("value") ?? string.Empty).Trim()))
            .Where(item => item.Item1.StartsWith("ui.", StringComparison.Ordinal) && Regex.IsMatch(item.Item1, "\\.(none|empty|nothing)$")
                && item.Item2.Count(char.IsLetter) >= 4 && !item.Item2.Contains('{'))
            .GroupBy(item => item.Item1, StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.First().Item2, StringComparer.Ordinal);
    }
}
