using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Mail.SaveOperationsCompanyMail;

// =========================================================
// FILE: SaveOperationsCompanyMailResponse.cs
//
// PURPOSE:
// The result of: saves the company's own mail server; its emails keep using Vixly's server until a test passes (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class SaveOperationsCompanyMailResponse
{
    private SaveOperationsCompanyMailResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static SaveOperationsCompanyMailResponse Success()
    {
        return new SaveOperationsCompanyMailResponse { Succeeded = true };
    }

    public static SaveOperationsCompanyMailResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new SaveOperationsCompanyMailResponse { Error = error };
    }
}
