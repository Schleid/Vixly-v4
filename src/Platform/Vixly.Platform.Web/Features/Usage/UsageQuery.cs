namespace Vixly.Platform.Web.Features.Usage;

// =========================================================
// FILE: UsageQuery.cs
//
// PURPOSE:
// The range, filters, sort and chart figure of the Usage page, as they stand in its address (usage counts, owner 2026-12-09).
//
// RESPONSIBILITIES:
// - Carry the values read from the address
// - Write them back as an address for a link, a bookmark or the CSV export
//
// IMPORTANT NOTES:
// - UI-3: the view lives in the URL, so it can be shared with someone who has the right
// =========================================================
public sealed record UsageQuery(
    DateOnly? From,
    DateOnly? To,
    bool Trial,
    bool Soon,
    Guid? Plan,
    string? Status,
    string? Country,
    string? Search,
    string? Sort,
    bool Descending,
    string? Figure)
{
    public const string Address = "/usage";

    public const string CsvAddress = "/usage.csv";

    public static UsageQuery Empty { get; } = new(null, null, false, false, null, null, null, null, null, false, null);

    public string Url(string path)
    {
        Dictionary<string, string?> query = new()
        {
            ["from"] = From?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            ["to"] = To?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            ["trial"] = Trial ? "true" : null,
            ["soon"] = Soon ? "true" : null,
            ["plan"] = Plan?.ToString("D"),
            ["status"] = string.IsNullOrWhiteSpace(Status) ? null : Status,
            ["country"] = string.IsNullOrWhiteSpace(Country) ? null : Country,
            ["q"] = string.IsNullOrWhiteSpace(Search) ? null : Search.Trim(),
            ["sort"] = path == CsvAddress || string.IsNullOrWhiteSpace(Sort) ? null : Sort,
            ["desc"] = path == CsvAddress || !Descending ? null : "true",
            ["figure"] = path == CsvAddress || string.IsNullOrWhiteSpace(Figure) ? null : Figure
        };

        return Microsoft.AspNetCore.WebUtilities.QueryHelpers.AddQueryString(path, query.Where(pair => pair.Value is not null));
    }
}
