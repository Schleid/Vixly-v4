using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Collections;

// =========================================================
// FILE: OperationsCollectionArea.cs
//
// PURPOSE:
// A pickup area of the company: where it picks up at the door, on which days, and for how much (door pickup design 2026-12-01, sections 4.1 and 5).
//
// RESPONSIBILITIES:
// - Keep the coverage (postal codes, cities), the calendar (weekdays, extra and blocked dates), the window, the cut-off, the capacity and the fee
// - Tell whether an address is covered and which dates can still be booked
//
// IMPORTANT NOTES:
// - Postal codes are kept upper case without spaces; "331*" covers every code starting with 331
// - Never deleted: taken out of use, so later requests keep their area
// - The fee is copied onto each request when it is booked, so a change never alters a booked pickup
// =========================================================
public sealed class OperationsCollectionArea : OperationsEntity
{
    public const int NameMaxLength = 80;

    public const int MaxPostalCodes = 300;

    public const int PostalCodeMaxLength = 12;

    public const int MaxCities = 40;

    public const int CityMaxLength = 80;

    public const int MaxDates = 200;

    public const int MaxCutoffDays = 14;

    public const int MaxCapacity = 500;

    public const decimal MaxFee = 10_000m;

    public const int MaxAreas = 100;

    public const int CalendarDays = 56;

    private readonly List<OperationsCollectionAreaDate> _dates = new();

    private OperationsCollectionArea()
    {
        Name = string.Empty;
        PostalCodes = string.Empty;
        Cities = string.Empty;
    }

    private OperationsCollectionArea(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Name = string.Empty;
        PostalCodes = string.Empty;
        Cities = string.Empty;
        IsActive = true;
    }

    public string Name { get; private set; }

    public Guid WarehouseId { get; private set; }

    // Normalized, separated by commas.
    public string PostalCodes { get; private set; }

    // As typed (trimmed), separated by "|".
    public string Cities { get; private set; }

    public OperationsCollectionWeekdays Weekdays { get; private set; }

    public TimeOnly WindowFrom { get; private set; }

    public TimeOnly WindowTo { get; private set; }

    // Booking, changing and cancelling close this many days before the pickup, at the cut-off time (company time).
    public int CutoffDays { get; private set; }

    public TimeOnly CutoffTime { get; private set; }

    public int? Capacity { get; private set; }

    public OperationsCollectionFee Fee { get; private set; }

    public decimal FeeAmount { get; private set; }

    public int? FreeFromPieces { get; private set; }

    public decimal? MissedFee { get; private set; }

    public bool IsActive { get; private set; }

    public IReadOnlyList<OperationsCollectionAreaDate> Dates => _dates;

    public IReadOnlyList<string> PostalCodeList => PostalCodes.Length == 0 ? Array.Empty<string>() : PostalCodes.Split(',');

    public IReadOnlyList<string> CityList => Cities.Length == 0 ? Array.Empty<string>() : Cities.Split('|');

    public static OperationsCollectionArea Create(Guid tenantId, OperationsCollectionAreaTerms terms, DateTimeOffset utcNow)
    {
        OperationsCollectionArea area = new(tenantId, utcNow);
        area.Apply(terms);
        return area;
    }

    public void Change(OperationsCollectionAreaTerms terms, bool active, DateTimeOffset utcNow)
    {
        Apply(terms);
        IsActive = active;
        MarkAsModified(utcNow);
    }

    // An extra date served (open) or a blocked date; a second entry for the same date replaces the first.
    public void SetDate(DateOnly date, bool open, DateOnly today, DateTimeOffset utcNow)
    {
        if (date < today || date > today.AddYears(2))
        {
            throw new DomainException(OperationsCollectionErrors.DateInvalid);
        }

        _dates.RemoveAll(item => item.Date == date || item.Date < today);

        if (_dates.Count >= MaxDates)
        {
            throw new DomainException(OperationsCollectionErrors.TooManyDates);
        }

        _dates.Add(new OperationsCollectionAreaDate(date, open));
        _dates.Sort((left, right) => left.Date.CompareTo(right.Date));
        MarkAsModified(utcNow);
    }

    public void RemoveDate(DateOnly date, DateTimeOffset utcNow)
    {
        if (_dates.RemoveAll(item => item.Date == date) > 0)
        {
            MarkAsModified(utcNow);
        }
    }

    // Pickups happen on this date: an extra date, or one of the weekdays unless blocked.
    public bool ServesOn(DateOnly date)
    {
        OperationsCollectionAreaDate? exception = _dates.FirstOrDefault(item => item.Date == date);
        return exception?.Open ?? Weekdays.HasFlag(OperationsCollectionWeekdaysOf.Of(date));
    }

    // The latest moment (company time) a pickup on this date can be booked, changed or cancelled.
    public DateTime Deadline(DateOnly date) => date.AddDays(-CutoffDays).ToDateTime(CutoffTime);

    // The dates still open for booking from now, within the next days (eight weeks on the website).
    public IReadOnlyList<DateOnly> OpenDates(DateTime localNow, int days = CalendarDays)
    {
        DateOnly today = DateOnly.FromDateTime(localNow);
        List<DateOnly> open = new();

        for (int offset = 0; offset <= days; offset++)
        {
            DateOnly date = today.AddDays(offset);

            if (ServesOn(date) && localNow < Deadline(date))
            {
                open.Add(date);
            }
        }

        return open;
    }

    // An address is covered by its postal code (exact, or a "prefix*" entry), or else by its city.
    public bool Covers(string? postalCode, string? city)
    {
        string? postal = NormalizePostalCode(postalCode);

        if (postal is not null && PostalCodeList.Any(entry => entry.EndsWith('*') ? postal.StartsWith(entry[..^1], StringComparison.Ordinal) : entry == postal))
        {
            return true;
        }

        string? place = string.IsNullOrWhiteSpace(city) ? null : city.Trim();
        return place is not null && CityList.Any(entry => string.Equals(entry, place, StringComparison.OrdinalIgnoreCase));
    }

    // Upper case, no spaces; letters, digits, "-" and a final "*"; null when empty or not a code.
    public static string? NormalizePostalCode(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        string code = new(value.Where(letter => !char.IsWhiteSpace(letter)).Select(char.ToUpperInvariant).ToArray());

        if (code.Length == 0 || code.Length > PostalCodeMaxLength)
        {
            return null;
        }

        for (int index = 0; index < code.Length; index++)
        {
            char letter = code[index];
            bool star = letter == '*' && index == code.Length - 1 && index > 0;

            if (!star && !(letter is >= 'A' and <= 'Z' || letter is >= '0' and <= '9' || letter == '-'))
            {
                return null;
            }
        }

        return code;
    }

    private void Apply(OperationsCollectionAreaTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);

        string name = terms.Name?.Trim() ?? string.Empty;

        if (name.Length == 0 || name.Length > NameMaxLength || name.Any(char.IsControl) || name.IndexOfAny(['<', '>']) >= 0)
        {
            throw new DomainException(OperationsCollectionErrors.NameRequired);
        }

        if (terms.WarehouseId == Guid.Empty)
        {
            throw new DomainException(OperationsCollectionErrors.WarehouseRequired);
        }

        List<string> codes = new();

        foreach (string typed in terms.PostalCodes ?? Array.Empty<string>())
        {
            if (string.IsNullOrWhiteSpace(typed))
            {
                continue;
            }

            string code = NormalizePostalCode(typed) ?? throw new DomainException(OperationsCollectionErrors.PostalCodesInvalid);

            if (!codes.Contains(code, StringComparer.Ordinal))
            {
                codes.Add(code);
            }
        }

        if (codes.Count > MaxPostalCodes)
        {
            throw new DomainException(OperationsCollectionErrors.PostalCodesInvalid);
        }

        List<string> cities = new();

        foreach (string typed in terms.Cities ?? Array.Empty<string>())
        {
            string city = typed?.Trim() ?? string.Empty;

            if (city.Length == 0)
            {
                continue;
            }

            if (city.Length > CityMaxLength || city.Any(char.IsControl) || city.IndexOfAny(['<', '>', '|']) >= 0)
            {
                throw new DomainException(OperationsCollectionErrors.CitiesInvalid);
            }

            if (!cities.Contains(city, StringComparer.OrdinalIgnoreCase))
            {
                cities.Add(city);
            }
        }

        if (cities.Count > MaxCities)
        {
            throw new DomainException(OperationsCollectionErrors.CitiesInvalid);
        }

        if (codes.Count == 0 && cities.Count == 0)
        {
            throw new DomainException(OperationsCollectionErrors.CoverageRequired);
        }

        if (terms.WindowFrom >= terms.WindowTo)
        {
            throw new DomainException(OperationsCollectionErrors.WindowInvalid);
        }

        if (terms.CutoffDays < 0 || terms.CutoffDays > MaxCutoffDays)
        {
            throw new DomainException(OperationsCollectionErrors.CutoffInvalid);
        }

        if (terms.Capacity is { } capacity && (capacity < 1 || capacity > MaxCapacity))
        {
            throw new DomainException(OperationsCollectionErrors.CapacityInvalid);
        }

        bool charged = terms.Fee is OperationsCollectionFee.PerPickup or OperationsCollectionFee.PerPiece;

        if (!Enum.IsDefined(terms.Fee)
            || (charged && (terms.FeeAmount <= 0 || terms.FeeAmount > MaxFee || decimal.Round(terms.FeeAmount, 2) != terms.FeeAmount))
            || (!charged && (terms.FeeAmount != 0 || terms.FreeFromPieces is not null))
            || (terms.FreeFromPieces is { } from && (from < 2 || from > 1000))
            || (terms.MissedFee is { } missed && (missed <= 0 || missed > MaxFee || decimal.Round(missed, 2) != missed)))
        {
            throw new DomainException(OperationsCollectionErrors.FeeInvalid);
        }

        Name = name;
        WarehouseId = terms.WarehouseId;
        PostalCodes = string.Join(',', codes);
        Cities = string.Join('|', cities);
        Weekdays = terms.Weekdays & (OperationsCollectionWeekdays)127;
        (WindowFrom, WindowTo) = (terms.WindowFrom, terms.WindowTo);
        (CutoffDays, CutoffTime) = (terms.CutoffDays, terms.CutoffTime);
        Capacity = terms.Capacity;
        (Fee, FeeAmount, FreeFromPieces, MissedFee) = (terms.Fee, charged ? terms.FeeAmount : 0m, charged ? terms.FreeFromPieces : null, terms.MissedFee);
    }
}
