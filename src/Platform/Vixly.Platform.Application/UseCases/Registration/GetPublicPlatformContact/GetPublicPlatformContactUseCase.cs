using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.Billing;

namespace Vixly.Platform.Application.UseCases.Registration.GetPublicPlatformContact;

// =========================================================
// FILE: GetPublicPlatformContactUseCase.cs
//
// PURPOSE:
// Vixly's own support phone and email for the public site's Contact page (owner, 2026-11-10).
//
// RESPONSIBILITIES:
// - Read them from Vixly's company profile (Control, Billing settings): the support contact, else the company's own
//
// IMPORTANT NOTES:
// - Anonymous (Platform.Api, rate-limited and cached); nothing else of the profile leaves Control
// - Nothing hard-coded: an empty profile gives no phone and no email, and the page shows neither
// =========================================================
public sealed class GetPublicPlatformContactUseCase
{
    private readonly IPlatformBillingRepository _billing;

    public GetPublicPlatformContactUseCase(IPlatformBillingRepository billing)
    {
        _billing = billing ?? throw new ArgumentNullException(nameof(billing));
    }

    public async Task<GetPublicPlatformContactResponse> ExecuteAsync(
        PlatformAnonymousAuthorizationContext context,
        GetPublicPlatformContactRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        PlatformCompanyProfile? profile = await _billing.GetProfileAsync(cancellationToken);

        return profile is null
            ? GetPublicPlatformContactResponse.Success(null, null)
            : GetPublicPlatformContactResponse.Success(profile.SupportPhone ?? profile.Company.Phone.Value, profile.SupportEmail ?? profile.Company.Email.Value);
    }
}
