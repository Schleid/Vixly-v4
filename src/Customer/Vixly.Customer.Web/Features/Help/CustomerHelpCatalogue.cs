using Vixly.Customer.Resources;
using Vixly.Shared.Help;

namespace Vixly.Customer.Web.Features.Help;

// =========================================================
// FILE: CustomerHelpCatalogue.cs
// PURPOSE:
// Publishes the three priority Customer Version 2 guides.
// RESPONSIBILITIES:
// - Validate routes, translations and local image addresses.
// IMPORTANT NOTES:
// - Contains no customer profiles, sessions or company names.
// =========================================================
public sealed class CustomerHelpCatalogue
{
    public CustomerHelpCatalogue() => Catalogue = new(HelpArticleSource.Read(typeof(CustomerText).Assembly), new()
    {
        Sections = new HashSet<string> { "getting-started", "your-packages", "shipping", "paying", "when-something-is-wrong", "your-account" },
        Routes = new HashSet<string> { "/customer/", "/customer/packages/new", "/customer/packages/shipments/new", "/customer/pickups" },
        // Door pickup (2026-12-02): its guide shows only while the company offers it.
        Conditions = new HashSet<string> { DoorPickup },
        Tokens = new HashSet<string> { "brandName" }, Customer = true, TenantBranded = true,
        MediaPath = "/customer/help/media/", ArticleAddress = Address
    });

    public const string DoorPickup = "door_pickup";

    public HelpCatalogue Catalogue { get; }

    // What the company offers that some guides depend on.
    public static IReadOnlyList<string> ConditionsOf(Vixly.Contracts.Operations.Customers.CustomerPortalBrandDto? brand) =>
        brand?.DoorPickup == true ? new[] { DoorPickup } : Array.Empty<string>();

    public static string Address(string language, string slug) => "/customer/help/" + slug;
    public string ContextAddress(string language, string route, bool signedIn, IReadOnlyList<string>? conditions = null) =>
        Catalogue.ForRoute(language, route == "/customer" ? "/customer/" : route, new([], conditions ?? Array.Empty<string>(), signedIn)) is { } article
            ? Address(language, article.Metadata.Slug) : "/customer/help";
}
