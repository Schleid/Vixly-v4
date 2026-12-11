namespace Vixly.Operations.Application.UseCases.CustomerTerms.GetMyOperationsStaffDocument;

// =========================================================
// FILE: GetMyOperationsStaffDocumentRequest.cs
//
// PURPOSE:
// Tells a signed-in staff member which staff notice or partner agreement they must read or accept now, in their language (owner, 2026-12-03, legal package 7a).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetMyOperationsStaffDocumentRequest
{
    // The language to show; English when the version is not written in it.
    public string? Language { get; init; }
}
