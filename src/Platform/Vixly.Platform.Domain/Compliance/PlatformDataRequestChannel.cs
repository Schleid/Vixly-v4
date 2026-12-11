namespace Vixly.Platform.Domain.Compliance;

// =========================================================
// FILE: PlatformDataRequestChannel.cs
//
// PURPOSE:
// How a data request reached TechCrafters (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Name the values
//
// IMPORTANT NOTES:
// - Stored as numbers; never renumber
// =========================================================
public enum PlatformDataRequestChannel
{
    Email = 1,
    Phone = 2,
    Letter = 3,
    Form = 4,
    Other = 9
}
