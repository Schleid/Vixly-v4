namespace Vixly.Platform.Application.Queries;

// =========================================================
// FILE: PlatformEmailEntry.cs
//
// PURPOSE:
// One email or text message Vixly sends, for the legal team's catalogue (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the app that sends it, its key, whether it is an email or a text message, who receives it and which server sends it
// - Carry its wording and a fingerprint of all of it (every part in every language)
//
// IMPORTANT NOTES:
// - Audience and Server are codes (texts ui.email_catalogue.audience.* and .server.*)
// - Shared pieces (the layout lines, the collections lines) are entries of their own
// =========================================================
public sealed record PlatformEmailEntry(string App, string Key, string Channel, string Audience, string Server, IReadOnlyList<PlatformEmailPart> Parts, string Fingerprint);
