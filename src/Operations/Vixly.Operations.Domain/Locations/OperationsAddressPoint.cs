using System.Security.Cryptography;
using System.Text;
using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Domain.Locations;

// =========================================================
// FILE: OperationsAddressPoint.cs
//
// PURPOSE:
// Where an address is on the map (driver and customer apps design 2026-12-10, section 4.1).
//
// RESPONSIBILITIES:
// - Keep the place of one address of the company: found by the map service, or placed by staff on the map
// - Say when a place found by the map service must be looked up again
//
// IMPORTANT NOTES:
// - One row per company and address (the key is a hash of the address, never the address itself)
// - A place set by staff wins over the map service and is never looked up again
// - The map service's places are refreshed after 30 days (its terms allow keeping them that long)
// - Bound to its tenant by OperationsEntity
// =========================================================
public sealed class OperationsAddressPoint : OperationsEntity
{
    public const int KeyLength = 64;

    public const int AccuracyMaxLength = 40;

    public static readonly TimeSpan FoundKeptFor = TimeSpan.FromDays(30);

    private OperationsAddressPoint()
    {
        AddressKey = string.Empty;
    }

    private OperationsAddressPoint(Guid tenantId, string addressKey, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        AddressKey = addressKey;
    }

    public string AddressKey { get; private set; }

    public decimal Latitude { get; private set; }

    public decimal Longitude { get; private set; }

    public OperationsAddressPointSource Source { get; private set; }

    // What the map service said about it (for example ROOFTOP or APPROXIMATE); none for a place set by staff.
    public string? Accuracy { get; private set; }

    // The map service found nothing for the address; tried again after the same 30 days.
    public bool NotFound { get; private set; }

    public DateTimeOffset LocatedUtc { get; private set; }

    public Guid? PlacedByUserId { get; private set; }

    public bool HasPlace => !NotFound;

    public static OperationsAddressPoint Start(Guid tenantId, string addressKey, DateTimeOffset utcNow)
    {
        if (string.IsNullOrWhiteSpace(addressKey) || addressKey.Length != KeyLength)
        {
            throw new ArgumentException("An address point needs the address key.", nameof(addressKey));
        }

        return new OperationsAddressPoint(tenantId, addressKey, utcNow) { NotFound = true, LocatedUtc = utcNow };
    }

    // The address's key: the same address, however it is spaced or capitalised, gives the same key.
    public static string KeyOf(OperationsPostalAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);
        string text = string.Join('|', new[] { address.Line1, address.Line2, address.City, address.Region, address.PostalCode, address.CountryCode }
            .Select(part => string.Join(' ', (part ?? string.Empty).Trim().ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries))));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
    }

    // Look it up again: never for a place set by staff; after 30 days for the map service's answer.
    public bool Stale(DateTimeOffset utcNow) => Source != OperationsAddressPointSource.Staff && utcNow - LocatedUtc >= FoundKeptFor;

    public void Found(decimal latitude, decimal longitude, string? accuracy, DateTimeOffset utcNow)
    {
        if (Source == OperationsAddressPointSource.Staff)
        {
            return;
        }

        Check(latitude, longitude);
        Latitude = decimal.Round(latitude, 6);
        Longitude = decimal.Round(longitude, 6);
        Accuracy = string.IsNullOrWhiteSpace(accuracy) ? null : accuracy.Trim()[..Math.Min(accuracy.Trim().Length, AccuracyMaxLength)];
        Source = OperationsAddressPointSource.MapService;
        NotFound = false;
        LocatedUtc = utcNow;
        MarkAsModified(utcNow);
    }

    public void Missing(DateTimeOffset utcNow)
    {
        if (Source == OperationsAddressPointSource.Staff)
        {
            return;
        }

        NotFound = true;
        LocatedUtc = utcNow;
        MarkAsModified(utcNow);
    }

    public void Place(decimal latitude, decimal longitude, Guid userId, DateTimeOffset utcNow)
    {
        Check(latitude, longitude);
        Latitude = decimal.Round(latitude, 6);
        Longitude = decimal.Round(longitude, 6);
        Accuracy = null;
        Source = OperationsAddressPointSource.Staff;
        NotFound = false;
        PlacedByUserId = userId == Guid.Empty ? null : userId;
        LocatedUtc = utcNow;
        MarkAsModified(utcNow);
    }

    private static void Check(decimal latitude, decimal longitude)
    {
        if (latitude is < -90m or > 90m || longitude is < -180m or > 180m)
        {
            throw new DomainException(OperationsLocationErrors.PlaceInvalid);
        }
    }
}
