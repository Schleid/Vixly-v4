using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Billing.SignMyOperationsCreditContract;

// =========================================================
// FILE: SignMyOperationsCreditContractResponse.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): the customer signs its contract and account terms on the portal.
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class SignMyOperationsCreditContractResponse
{
    private SignMyOperationsCreditContractResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public Guid SignatureId { get; private init; }

    public static SignMyOperationsCreditContractResponse Success(Guid signatureId) =>
        new() { Succeeded = true, SignatureId = signatureId };

    public static SignMyOperationsCreditContractResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new SignMyOperationsCreditContractResponse { Error = error };
    }
}
