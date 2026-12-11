using Vixly.Operations.Application.Legal;

namespace Vixly.Operations.Application.Ports;

// =========================================================
// FILE: IOperationsEmailCatalogue.cs
//
// PURPOSE:
// The emails and text messages the company sends in its name, with their wording (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - List them with the server each uses
//
// IMPORTANT NOTES:
// - Read only: the wording changes only with a release
// =========================================================
public interface IOperationsEmailCatalogue
{
    IReadOnlyList<OperationsEmailCatalogueEntry> List();
}
