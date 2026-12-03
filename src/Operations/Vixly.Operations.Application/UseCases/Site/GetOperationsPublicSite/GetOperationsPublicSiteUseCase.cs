using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Application.Site;
using Vixly.Operations.Domain.Branding;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Locations;

namespace Vixly.Operations.Application.UseCases.Site.GetOperationsPublicSite;

// =========================================================
// FILE: GetOperationsPublicSiteUseCase.cs
//
// PURPOSE:
// The published tenant site in one language, or the draft for the Owner (Slice 1B).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Anonymous: the tenant comes from the host
// - Only the Owner sees the draft; anyone else asking for a preview gets the published site
// - The company's time zone comes with the site, for the contact page's opening status
// =========================================================
public sealed class GetOperationsPublicSiteUseCase
{
    private readonly IOperationsSiteRepository _site;

    private readonly IOperationsLocationRepository _locations;

    private readonly OperationsOwnerCheck _owner;

    private readonly IOperationsPlanFeatures _features;

    private readonly IOperationsSettingsRepository _settings;

    private readonly IOperationsCollectionAreaRepository _collectionAreas;

    public GetOperationsPublicSiteUseCase(
        IOperationsSiteRepository site,
        IOperationsLocationRepository locations,
        OperationsOwnerCheck owner,
        IOperationsPlanFeatures features,
        IOperationsSettingsRepository settings,
        IOperationsCollectionAreaRepository collectionAreas)
    {
        _collectionAreas = collectionAreas ?? throw new ArgumentNullException(nameof(collectionAreas));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _features = features ?? throw new ArgumentNullException(nameof(features));
        _site = site ?? throw new ArgumentNullException(nameof(site));
        _locations = locations ?? throw new ArgumentNullException(nameof(locations));
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    public async Task<GetOperationsPublicSiteResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetOperationsPublicSiteRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        OperationsTenantBrand? brand = await _site.FindBrandAsync(cancellationToken);

        if (brand is null)
        {
            return GetOperationsPublicSiteResponse.Failure(OperationsCommonErrors.NotFound);
        }

        bool preview = request.Preview && await _owner.RefuseUnlessAllowedAsync(context, Vixly.Operations.Domain.Access.OperationsPermissions.BrandView, cancellationToken) is null;
        OperationsSiteTextStage stage = preview ? OperationsSiteTextStage.Draft : OperationsSiteTextStage.Published;
        IReadOnlyList<OperationsBranch> branches = await _locations.ListBranchesAsync(cancellationToken);
        IReadOnlyList<OperationsPublicLocation> locations = branches
            .Where(branch => branch.IsPublic)
            .Select(branch => Location(branch.Id, "branch", branch.Name, branch.Address!, branch.OpeningHours, OperationsWarehouseRoles.None, false))
            .Concat((await _locations.ListWarehousesAsync(cancellationToken))
                .Where(warehouse => warehouse.IsPublic)
                .Select(warehouse => Location(warehouse.Id, "warehouse", warehouse.Name, warehouse.Address, warehouse.OpeningHours, warehouse.Roles, warehouse.AcceptingDeliveries)))
            .OrderBy(location => location.CountryCode, StringComparer.Ordinal)
            .ThenBy(location => location.City, StringComparer.CurrentCulture)
            .ThenBy(location => location.Name, StringComparer.CurrentCulture)
            .ToList();
        IReadOnlyList<OperationsPublicContact> contacts = (await _locations.ListContactsAsync(cancellationToken))
            .Select(contact => new OperationsPublicContact(contact.CountryCode, contact.Label, contact.Phones, contact.WhatsApp))
            .ToList();

        // What the plan does not include falls back to the defaults, for visitors and in the preview alike (W-4, Slice 1B).
        // The theme, font and air and sea photos are kept as published after a downgrade (website themes W-4: nothing breaks).
        OperationsPlanFeatures features = await _features.GetAsync(context.RequiredTenantId, cancellationToken);
        OperationsBrandSettings settings = preview ? brand.Draft : brand.Published;
        settings = features.ThemeCustomization ? settings : settings.WithDefaultTheme();
        settings = features.ContentCustomization ? settings : settings.WithDefaultContent();

        if (preview && request.Theme is { } theme && Enum.IsDefined(theme))
        {
            settings = settings.WithLook(theme, settings.Font);
        }

        // Landing page marketing: real figures and real customers only, each switched on by the company.
        Vixly.Operations.Domain.Settings.OperationsTenantSettings? companySettings = await _settings.FindAsync(cancellationToken);
        int? delivered = request.Home && settings.ShowDelivered ? OperationsPublicFigures.Delivered(await _site.CountDeliveredPackagesAsync(cancellationToken)) : null;
        IReadOnlyList<OperationsSiteTestimonial> testimonials = request.Home && settings.ShowTestimonials
            ? await _site.ListTestimonialsAsync(Vixly.Operations.Application.Site.OperationsTestimonialView.Published, OperationsSiteTestimonial.ShownOnSite, cancellationToken)
            : Array.Empty<OperationsSiteTestimonial>();

        return GetOperationsPublicSiteResponse.Success(new OperationsPublicSite(
            settings,
            features.ContentCustomization ? brand.TextsFor(stage, request.Language) : new Dictionary<string, string>(StringComparer.Ordinal),
            brand.PublishedVersion,
            preview,
            locations,
            contacts)
        {
            PortalShown = features.Includes(Vixly.Operations.Application.Plans.OperationsPlanModules.CustomerPortal),
            DeliveredPackages = delivered,
            Testimonials = testimonials,
            TimeZone = companySettings?.TimeZone,
            PickupShown = features.Includes(Vixly.Operations.Application.Plans.OperationsPlanModules.DoorPickup) && companySettings?.DoorPickupOffered == true
                && await _collectionAreas.AnyActiveAsync(cancellationToken)
        });
    }

    private static OperationsPublicLocation Location(Guid id, string kind, string name, OperationsPostalAddress address, string? hours, OperationsWarehouseRoles roles, bool accepting)
    {
        return new OperationsPublicLocation(id, kind, name, address.Line1, address.Line2, address.City, address.Region, address.PostalCode, address.CountryCode, hours,
            roles.HasFlag(OperationsWarehouseRoles.Receiving), roles.HasFlag(OperationsWarehouseRoles.PickupPoint), accepting);
    }
}
