namespace Vixly.Operations.Application.UseCases.Staff.ResendOperationsStaffInvitation;

// =========================================================
// FILE: ResendOperationsStaffInvitationRequest.cs
//
// PURPOSE:
// Input of ResendOperationsStaffInvitation.
//
// RESPONSIBILITIES:
// - Carry the person, the address to send to (corrected or not) and the company's portal
//
// IMPORTANT NOTES:
// - Email empty or unchanged: the link goes to the address on file
// =========================================================
public sealed class ResendOperationsStaffInvitationRequest
{
    public Guid UserId { get; init; }

    public string? Email { get; init; }

    public string PortalSlug { get; init; } = string.Empty;
}
