namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformDataRequestKind.cs
//
// PURPOSE:
// What a person asks about their data (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the values
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum PlatformDataRequestKind
{
    See = 1,
    Correct = 2,
    Delete = 3,
    Object = 4,
    Other = 9
}
