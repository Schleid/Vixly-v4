using Vixly.Platform.Application.Queries;

namespace Vixly.Platform.Application.Ports;

// =========================================================
// FILE: IPlatformEmailCatalogue.cs
//
// PURPOSE:
// Every email and text message Vixly sends, with its wording as released (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - List the entries of both apps, Control and Operations
// - Find one by app and key
//
// IMPORTANT NOTES:
// - Read from the released resource files; the wording changes only with a release
// =========================================================
public interface IPlatformEmailCatalogue
{
    IReadOnlyList<PlatformEmailEntry> List();

    PlatformEmailEntry? Find(string? app, string? key);
}
