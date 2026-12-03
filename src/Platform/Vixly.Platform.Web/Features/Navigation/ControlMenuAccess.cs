namespace Vixly.Platform.Web.Features.Navigation;

// =========================================================
// FILE: ControlMenuAccess.cs
//
// PURPOSE:
// The signed-in person's rights, as the menu reads them (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Say whether a page may show: the person holds one of its rights, or is SuperUser, or the page needs none
//
// IMPORTANT NOTES:
// - Nobody: nothing that needs a right shows (rights not loaded, or loading failed)
// =========================================================
public sealed record ControlMenuAccess(IReadOnlySet<string> Codes, bool IsSuperUser)
{
    public static ControlMenuAccess Nobody { get; } = new(new HashSet<string>(StringComparer.Ordinal), false);

    public bool Shows(string address)
    {
        ArgumentNullException.ThrowIfNull(address);

        return IsSuperUser
            || !ControlMenuRights.Pages.TryGetValue(address, out string[]? rights)
            || rights.Any(Codes.Contains);
    }

    public bool ShowsAny(IEnumerable<string> addresses)
    {
        ArgumentNullException.ThrowIfNull(addresses);

        return addresses.Any(Shows);
    }
}
