using Vixly.Operations.Domain.Branding;

namespace Vixly.Operations.Application.Site;

// =========================================================
// FILE: OperationsPublicSite.cs
//
// PURPOSE:
// Everything a tenant site page shows (Slice 1B).
//
// RESPONSIBILITIES:
// - Carry the settings, texts, locations and contacts of one language
//
// IMPORTANT NOTES:
// - Built from the published version, or the draft for an Owner preview
// =========================================================
public sealed record OperationsPublicSite(
    OperationsBrandSettings Settings,
    IReadOnlyDictionary<string, string> Texts,
    int Version,
    bool IsPreview,
    IReadOnlyList<OperationsPublicLocation> Locations,
    IReadOnlyList<OperationsPublicContact> Contacts)
{
    public string? Text(string key) => Texts.TryGetValue(key, out string? value) ? value : null;

    // The prices the company publishes (owner, 2026-10-21); none while it does not.
    // Only the Pricing page carries the lists; every page knows whether the menu shows Pricing.
    public Vixly.Operations.Application.Charges.OperationsPricingView? Pricing { get; init; }

    public bool PricingShown { get; init; }

    // Vixly Lite (owner, 2026-10-30): the customer portal is in the company's plan (sign-in and account links show).
    public bool PortalShown { get; init; } = true;

    // Landing page marketing (owner, 2026-10-30): packages delivered from the company's records, rounded down; null below the minimum or when hidden.
    public int? DeliveredPackages { get; init; }

    // The testimonials the company shows, in its order; empty when it shows none.
    public IReadOnlyList<OperationsSiteTestimonial> Testimonials { get; init; } = Array.Empty<OperationsSiteTestimonial>();

    // Contact page (owner, 2026-11-19): where the company works, for "open now"; null when not set.
    public string? TimeZone { get; init; }

    // Owner, 2026-11-25: the company's terms and privacy notice for its customers, linked in the footer once published.
    public bool TermsShown { get; init; }

    public bool PrivacyShown { get; init; }

    // Door pickup (owner, 2026-12-01): the Pickup calendar page and its menu link, while the plan has it, the company offers it and an area is active.
    public bool PickupShown { get; init; }

    // Countries in display order: those with locations or contacts, each once.
    public IReadOnlyList<string> Countries =>
        Locations.Select(location => location.CountryCode).Concat(Contacts.Select(contact => contact.CountryCode)).Distinct(StringComparer.Ordinal).ToList();
}
