using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Insurance.PrepareOperationsInsuranceDeclaration;

// =========================================================
// FILE: PrepareOperationsInsuranceDeclarationResponse.cs
//
// PURPOSE:
// Prepare the declaration to the insurer of a policy for the period that ended last (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class PrepareOperationsInsuranceDeclarationResponse
{
    private PrepareOperationsInsuranceDeclarationResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid DeclarationId { get; private init; }

    public static PrepareOperationsInsuranceDeclarationResponse Success(Guid declarationId)
    {
        return new PrepareOperationsInsuranceDeclarationResponse { Succeeded = true, DeclarationId = declarationId };
    }

    public static PrepareOperationsInsuranceDeclarationResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new PrepareOperationsInsuranceDeclarationResponse { Error = error };
    }
}
