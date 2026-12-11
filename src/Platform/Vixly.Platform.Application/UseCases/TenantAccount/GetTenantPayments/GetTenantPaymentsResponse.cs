using Vixly.Platform.Application.UseCases.Payments;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.GetTenantPayments;

// =========================================================
// FILE: GetTenantPaymentsResponse.cs
//
// PURPOSE:
// The result of: the company reads whether its card is charged automatically and which cards it saved (owner, 2026-12-03: self-service).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetTenantPaymentsResponse
{
    private GetTenantPaymentsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public bool AutoCharge { get; private init; }

    public DateTimeOffset? ConsentUtc { get; private init; }

    public IReadOnlyList<PlatformSavedCardItem> Cards { get; private init; } = Array.Empty<PlatformSavedCardItem>();

    public static GetTenantPaymentsResponse Success(bool autoCharge, DateTimeOffset? consentUtc, IReadOnlyList<PlatformSavedCardItem> cards)
    {
        return new GetTenantPaymentsResponse { Succeeded = true, AutoCharge = autoCharge, ConsentUtc = consentUtc, Cards = cards };
    }

    public static GetTenantPaymentsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetTenantPaymentsResponse { Error = error };
    }
}
