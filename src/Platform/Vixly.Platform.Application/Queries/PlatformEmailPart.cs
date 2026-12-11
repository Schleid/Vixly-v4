namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformEmailPart.cs
//
// PURPOSE:
// One piece of an email's wording (subject, body, button or a shared line) in the three languages (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the text key and its English, French and Spanish wording as written in the resource files
//
// IMPORTANT NOTES:
// - Placeholders stay as written, for example {company}
// =========================================================
public sealed record PlatformEmailPart(string Key, string English, string French, string Spanish);
