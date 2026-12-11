using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Insurance.MarkOperationsInsuranceDeclarationSent;

// =========================================================
// FILE: MarkOperationsInsuranceDeclarationSentResponse.cs
//
// PURPOSE:
// Record that a declaration was sent to the insurer (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class MarkOperationsInsuranceDeclarationSentResponse
{
    private MarkOperationsInsuranceDeclarationSentResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static MarkOperationsInsuranceDeclarationSentResponse Success()
    {
        return new MarkOperationsInsuranceDeclarationSentResponse { Succeeded = true };
    }

    public static MarkOperationsInsuranceDeclarationSentResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new MarkOperationsInsuranceDeclarationSentResponse { Error = error };
    }
}
