using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;

namespace Vixly.Shared.Hosting.Navigation;

// =========================================================
// FILE: VixlyReturn.cs
//
// PURPOSE:
// A detail page's back link returns to the page it was opened from (owner, 2026-11-19).
//
// RESPONSIBILITIES:
// - Read ?from= of the current page, kept only when safe (VixlyReturnAddress)
// - Give the back link's address and text: the origin and "Back to {page}", else the page's own parent and text
//
// IMPORTANT NOTES:
// - Scoped: one per request (plain pages) or per connection (Control's live pages); reads the current address each time
// - Without a safe origin (a bookmark, a typed address, an email link) nothing changes
// =========================================================
public sealed class VixlyReturn
{
    private readonly NavigationManager _navigation;

    private readonly IVixlyReturnPages _pages;

    public VixlyReturn(NavigationManager navigation, IVixlyReturnPages pages)
    {
        _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
        _pages = pages ?? throw new ArgumentNullException(nameof(pages));
    }

    public string? From
    {
        get
        {
            string uri;

            try
            {
                uri = _navigation.Uri;
            }
            catch (InvalidOperationException)
            {
                return null;
            }

            int query = uri.IndexOf('?', StringComparison.Ordinal);

            if (query < 0)
            {
                return null;
            }

            string search = uri[query..].Split('#', 2)[0];
            return QueryHelpers.ParseQuery(search).TryGetValue(VixlyReturnAddress.Parameter, out Microsoft.Extensions.Primitives.StringValues values) && values.Count == 1
                ? VixlyReturnAddress.Safe(values[0], _pages.Prefix)
                : null;
        }
    }

    public string Href(string fallback)
    {
        ArgumentNullException.ThrowIfNull(fallback);
        return From ?? fallback;
    }

    public string Label(string fallback)
    {
        ArgumentNullException.ThrowIfNull(fallback);

        if (From is not { } from)
        {
            return fallback;
        }

        return _pages.PageName(VixlyReturnAddress.PathOf(from)) is { Length: > 0 } page ? _pages.BackTo(page) : _pages.Back;
    }

    // The text for a page without its own back text: "Back to {page}" for the origin, else for the given parent.
    public string Text(string fallback)
    {
        ArgumentNullException.ThrowIfNull(fallback);
        string target = From ?? fallback;

        return _pages.PageName(VixlyReturnAddress.PathOf(target)) is { Length: > 0 } page ? _pages.BackTo(page) : _pages.Back;
    }

    // A link to another page that keeps this page's own origin (tabs, a second step of the same task).
    public string Keep(string address)
    {
        ArgumentNullException.ThrowIfNull(address);
        return From is { } from ? VixlyReturnAddress.With(address, from) : address;
    }
}
