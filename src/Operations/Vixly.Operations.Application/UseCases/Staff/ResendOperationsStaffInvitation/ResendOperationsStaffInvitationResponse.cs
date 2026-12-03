using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Staff.ResendOperationsStaffInvitation;

// =========================================================
// FILE: ResendOperationsStaffInvitationResponse.cs
//
// PURPOSE:
// Output of ResendOperationsStaffInvitation.
//
// RESPONSIBILITIES:
// - Report success, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class ResendOperationsStaffInvitationResponse
{
    private ResendOperationsStaffInvitationResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public static ResendOperationsStaffInvitationResponse Success()
    {
        return new ResendOperationsStaffInvitationResponse { Succeeded = true };
    }

    public static ResendOperationsStaffInvitationResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ResendOperationsStaffInvitationResponse { Error = error };
    }
}
