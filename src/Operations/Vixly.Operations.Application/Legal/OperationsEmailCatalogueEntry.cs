namespace Vixly.Operations.Application.Legal;

// =========================================================
// FILE: OperationsEmailCatalogueEntry.cs
//
// PURPOSE:
// One email or text message the company sends in its name, with its wording (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record OperationsEmailCatalogueEntry(string Key, string Channel, string Server, IReadOnlyList<OperationsEmailCataloguePart> Parts);
