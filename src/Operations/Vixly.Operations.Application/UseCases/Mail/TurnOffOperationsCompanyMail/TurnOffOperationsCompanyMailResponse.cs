using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Mail.TurnOffOperationsCompanyMail;

// =========================================================
// FILE: TurnOffOperationsCompanyMailResponse.cs
//
// PURPOSE:
// The result of: stops using the company's own mail server: its emails go through Vixly's server again, held ones included (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class TurnOffOperationsCompanyMailResponse
{
    private TurnOffOperationsCompanyMailResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static TurnOffOperationsCompanyMailResponse Success()
    {
        return new TurnOffOperationsCompanyMailResponse { Succeeded = true };
    }

    public static TurnOffOperationsCompanyMailResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new TurnOffOperationsCompanyMailResponse { Error = error };
    }
}
