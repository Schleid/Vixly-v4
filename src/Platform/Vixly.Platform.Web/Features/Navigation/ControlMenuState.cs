namespace Vixly.Platform.Web.Features.Navigation;

// =========================================================
// FILE: ControlMenuState.cs
//
// PURPOSE:
// State of the rights behind the menu (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Hold the person's rights once loaded
//
// IMPORTANT NOTES:
// - Immutable; the presenter replaces it
// =========================================================
public sealed record ControlMenuState(ControlMenuAccess Access, bool Loaded)
{
    public static ControlMenuState Initial { get; } = new(ControlMenuAccess.Nobody, false);
}
