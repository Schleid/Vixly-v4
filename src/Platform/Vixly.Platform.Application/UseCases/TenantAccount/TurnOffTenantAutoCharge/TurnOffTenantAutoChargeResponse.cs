using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Application.UseCases.TenantAccount.TurnOffTenantAutoCharge;

// =========================================================
// FILE: TurnOffTenantAutoChargeResponse.cs
//
// PURPOSE:
// The result of: the company's Owner turns off automatic charging; invoices are then paid by link (owner, 2026-12-03: Terms 9.1).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class TurnOffTenantAutoChargeResponse
{
    private TurnOffTenantAutoChargeResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static TurnOffTenantAutoChargeResponse Success()
    {
        return new TurnOffTenantAutoChargeResponse { Succeeded = true };
    }

    public static TurnOffTenantAutoChargeResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new TurnOffTenantAutoChargeResponse { Error = error };
    }
}
