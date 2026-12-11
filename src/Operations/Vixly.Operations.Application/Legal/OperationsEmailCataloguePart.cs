namespace Vixly.Operations.Application.Legal;

// =========================================================
// FILE: OperationsEmailCataloguePart.cs
//
// PURPOSE:
// One piece of an email's wording in the three languages (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry read data to the pages
//
// IMPORTANT NOTES:
// - Read only
// =========================================================
public sealed record OperationsEmailCataloguePart(string Key, string English, string French, string Spanish);
