namespace Vixly.Operations.Application.UseCases.CustomerTerms.AcceptMyOperationsStaffDocument;

// =========================================================
// FILE: AcceptMyOperationsStaffDocumentRequest.cs
//
// PURPOSE:
// Records that a staff member read the staff notice, or that a partner or support agent accepted the agreement (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class AcceptMyOperationsStaffDocumentRequest
{
    public Guid DocumentId { get; init; }

    public string? Language { get; init; }

    public string? ClientIp { get; init; }

    public string? UserAgent { get; init; }
}
