using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Branding;
using Vixly.Operations.Domain.Common;

namespace Vixly.Operations.Application.UseCases.Customers.GetOperationsCustomerPortalBrand;

// =========================================================
// FILE: GetOperationsCustomerPortalBrandUseCase.cs
//
// PURPOSE:
// The tenant's published look for the customer portal, after the plan's branding features (Slice 2, W-4).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - One use case per behaviour (Global Standard 5.1)
// =========================================================
public sealed class GetOperationsCustomerPortalBrandUseCase
{
    private readonly IOperationsBrandRepository _brands;

    private readonly IOperationsPlanFeatures _features;

    private readonly Vixly.Operations.Application.Site.OperationsCustomerReviews _reviews;

    private readonly IOperationsSettingsRepository _settings;

    public GetOperationsCustomerPortalBrandUseCase(
        IOperationsBrandRepository brands,
        IOperationsPlanFeatures features,
        Vixly.Operations.Application.Site.OperationsCustomerReviews reviews,
        IOperationsSettingsRepository settings)
    {
        _brands = brands ?? throw new ArgumentNullException(nameof(brands));
        _features = features ?? throw new ArgumentNullException(nameof(features));
        _reviews = reviews ?? throw new ArgumentNullException(nameof(reviews));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public async Task<GetOperationsCustomerPortalBrandResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetOperationsCustomerPortalBrandRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        // Harmonization H-1: the published settings only, never the website texts.
        if (await _brands.FindPublishedAsync(cancellationToken) is not { } published)
        {
            return GetOperationsCustomerPortalBrandResponse.Failure(OperationsCommonErrors.NotFound);
        }

        OperationsPlanFeatures features = await _features.GetAsync(context.RequiredTenantId, cancellationToken);
        OperationsBrandSettings settings = features.ThemeCustomization ? published : published.WithDefaultTheme();
        bool claims = features.Includes(Vixly.Operations.Application.Plans.OperationsPlanModules.Insurance) && (await _settings.FindAsync(cancellationToken))?.ClaimsOnPortal == true;
        return GetOperationsCustomerPortalBrandResponse.Success(settings, await _reviews.AskedAsync(context.RequiredTenantId, cancellationToken), claims);
    }
}
