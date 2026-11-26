using Vixly.Operations.Application.Insurance;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Insurance.GetOperationsInsuranceDeclaration;

// =========================================================
// FILE: GetOperationsInsuranceDeclarationResponse.cs
//
// PURPOSE:
// One declaration to the insurer as a document, for its CSV and PDF (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsInsuranceDeclarationResponse
{
    private GetOperationsInsuranceDeclarationResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsDeclarationDocument? Document { get; private init; }

    public static GetOperationsInsuranceDeclarationResponse Success(OperationsDeclarationDocument document)
    {
        return new GetOperationsInsuranceDeclarationResponse { Succeeded = true, Document = document };
    }

    public static GetOperationsInsuranceDeclarationResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsInsuranceDeclarationResponse { Error = error };
    }
}
