namespace Vixly.Operations.Web.Components.Settings;

// =========================================================
// FILE: CustomerTermsTyped.cs
//
// PURPOSE:
// What was typed in a refused save of the terms or privacy notice (owner, 2026-11-25).
//
// RESPONSIBILITIES:
// - Carry the typed values back to the page
//
// IMPORTANT NOTES:
// - Shown again as typed, encoded by Razor; never saved
// =========================================================
public sealed record CustomerTermsTyped(string? Version, bool AcceptanceRequired, string? Effective, string? Body, string? Summary);
