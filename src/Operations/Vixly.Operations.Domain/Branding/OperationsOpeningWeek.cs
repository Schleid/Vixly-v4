using System.Globalization;
using System.Text;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Branding;

// =========================================================
// FILE: OperationsOpeningWeek.cs
//
// PURPOSE:
// The company's general opening hours: for each day of the week, closed or up to two time ranges (owner, 2026-11-19).
//
// RESPONSIBILITIES:
// - Read the editor's 28 time fields (7 days x 2 ranges x from/to) and refuse impossible ranges
// - Store as a short text ("1=0800-1200,1300-1700;2=...") and read it back
// - Say whether the company is open at a moment, and when it next opens or closes
//
// IMPORTANT NOTES:
// - Days are ISO: 1 Monday ... 7 Sunday. Times are local to the company's time zone (settings)
// - A day with no range is closed; a week with no range is "no hours shown"
// =========================================================
public sealed class OperationsOpeningWeek
{
    public const int Days = 7;

    public const int RangesPerDay = 2;

    public const int FieldCount = Days * RangesPerDay * 2;

    public const int StoredMaxLength = 200;

    private readonly IReadOnlyList<(TimeOnly From, TimeOnly To)>[] _days;

    private OperationsOpeningWeek(IReadOnlyList<(TimeOnly, TimeOnly)>[] days)
    {
        _days = days;
    }

    public static OperationsOpeningWeek Empty { get; } = new(Enumerable.Range(0, Days).Select(_ => (IReadOnlyList<(TimeOnly, TimeOnly)>)Array.Empty<(TimeOnly, TimeOnly)>()).ToArray());

    public bool IsEmpty => _days.All(day => day.Count == 0);

    // isoDay: 1 Monday ... 7 Sunday.
    public IReadOnlyList<(TimeOnly From, TimeOnly To)> On(int isoDay) => _days[isoDay - 1];

    // The editor's fields in order: day 1 range 1 from, to, range 2 from, to; day 2 ...; empty fields are skipped.
    public static OperationsOpeningWeek FromFields(IReadOnlyList<string?>? fields)
    {
        if (fields is null || fields.All(string.IsNullOrWhiteSpace))
        {
            return Empty;
        }

        if (fields.Count != FieldCount)
        {
            throw new DomainException(OperationsBrandingErrors.HoursInvalid);
        }

        var days = new IReadOnlyList<(TimeOnly, TimeOnly)>[Days];

        for (int day = 0; day < Days; day++)
        {
            List<(TimeOnly, TimeOnly)> ranges = new();

            for (int range = 0; range < RangesPerDay; range++)
            {
                string? from = fields[(day * RangesPerDay + range) * 2];
                string? to = fields[(day * RangesPerDay + range) * 2 + 1];

                if (string.IsNullOrWhiteSpace(from) && string.IsNullOrWhiteSpace(to))
                {
                    continue;
                }

                if (!TimeOnly.TryParseExact(from?.Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly start)
                    || !TimeOnly.TryParseExact(to?.Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly end)
                    || end <= start
                    || (ranges.Count > 0 && start < ranges[^1].Item2))
                {
                    throw new DomainException(OperationsBrandingErrors.HoursInvalid);
                }

                ranges.Add((start, end));
            }

            days[day] = ranges;
        }

        return new OperationsOpeningWeek(days);
    }

    public static OperationsOpeningWeek Parse(string? stored)
    {
        if (string.IsNullOrWhiteSpace(stored))
        {
            return Empty;
        }

        string?[] fields = new string?[FieldCount];

        foreach (string part in stored.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] dayAndRanges = part.Split('=');

            if (dayAndRanges.Length != 2 || !int.TryParse(dayAndRanges[0], NumberStyles.None, CultureInfo.InvariantCulture, out int day) || day is < 1 or > Days)
            {
                return Empty;
            }

            string[] ranges = dayAndRanges[1].Split(',');

            for (int range = 0; range < Math.Min(ranges.Length, RangesPerDay); range++)
            {
                string[] times = ranges[range].Split('-');

                if (times.Length != 2 || times[0].Length != 4 || times[1].Length != 4)
                {
                    return Empty;
                }

                fields[((day - 1) * RangesPerDay + range) * 2] = times[0][..2] + ":" + times[0][2..];
                fields[((day - 1) * RangesPerDay + range) * 2 + 1] = times[1][..2] + ":" + times[1][2..];
            }
        }

        try
        {
            return FromFields(fields);
        }
        catch (DomainException)
        {
            return Empty;
        }
    }

    public string? Stored()
    {
        if (IsEmpty)
        {
            return null;
        }

        StringBuilder text = new();

        for (int day = 0; day < Days; day++)
        {
            if (_days[day].Count == 0)
            {
                continue;
            }

            text.Append(day + 1).Append('=')
                .Append(string.Join(",", _days[day].Select(range => range.From.ToString("HHmm", CultureInfo.InvariantCulture) + "-" + range.To.ToString("HHmm", CultureInfo.InvariantCulture))))
                .Append(';');
        }

        return text.ToString();
    }

    // The editor's value for one field (HH:mm) or empty.
    public string Field(int isoDay, int range, bool from) =>
        On(isoDay) is { } ranges && range < ranges.Count ? (from ? ranges[range].From : ranges[range].To).ToString("HH:mm", CultureInfo.InvariantCulture) : string.Empty;

    // Open at this local moment, and until when; otherwise the next local opening within a week.
    public (bool Open, TimeOnly? ClosesAt, DateTime? NextOpening) At(DateTime local)
    {
        TimeOnly now = TimeOnly.FromDateTime(local);
        int today = IsoDay(local.DayOfWeek);

        foreach ((TimeOnly from, TimeOnly to) in On(today))
        {
            if (now >= from && now < to)
            {
                return (true, to, null);
            }
        }

        for (int ahead = 0; ahead <= Days; ahead++)
        {
            DateTime date = local.Date.AddDays(ahead);

            foreach ((TimeOnly from, TimeOnly _) in On(IsoDay(date.DayOfWeek)))
            {
                if (ahead > 0 || from > now)
                {
                    return (false, null, date.Add(from.ToTimeSpan()));
                }
            }
        }

        return (false, null, null);
    }

    public static int IsoDay(DayOfWeek day) => day == DayOfWeek.Sunday ? 7 : (int)day;

    public static DayOfWeek DayOf(int isoDay) => isoDay == 7 ? DayOfWeek.Sunday : (DayOfWeek)isoDay;
}
