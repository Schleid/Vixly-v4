using Vixly.Operations.Application.Billing;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditSigning;

// =========================================================
// FILE: GetMyOperationsCreditSigningResponse.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): what the customer signs on the portal.
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetMyOperationsCreditSigningResponse
{
    private GetMyOperationsCreditSigningResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public OperationsCreditTermsSheet? Sheet { get; private init; }

    // Asked to sign now; otherwise the account's last signature, if any.
    public bool AwaitsSignature { get; private init; }

    public DateTimeOffset? SignedUtc { get; private init; }

    public bool HasSignedCopy { get; private init; }

    public static GetMyOperationsCreditSigningResponse Success(OperationsCreditTermsSheet? sheet, bool awaitsSignature, DateTimeOffset? signedUtc, bool hasSignedCopy) =>
        new() { Succeeded = true, Sheet = sheet, AwaitsSignature = awaitsSignature, SignedUtc = signedUtc, HasSignedCopy = hasSignedCopy };

    public static GetMyOperationsCreditSigningResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetMyOperationsCreditSigningResponse { Error = error };
    }
}
