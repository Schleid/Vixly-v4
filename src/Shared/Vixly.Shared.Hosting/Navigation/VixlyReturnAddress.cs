namespace Vixly.Shared.Hosting.Navigation;

// =========================================================
// FILE: VixlyReturnAddress.cs
//
// PURPOSE:
// The page a detail page was opened from, carried in ?from= so its back link returns there (owner, 2026-11-19).
//
// RESPONSIBILITIES:
// - Accept only an address inside the same application, under its own path
// - Add the origin to an address the application redirects to
//
// IMPORTANT NOTES:
// - Security: never another site, never a scheme, never "//" or a backslash, no control characters,
//   no ".." segment, limited length; anything else is ignored and the page's own parent is used
// - The value comes from the visitor: it is only ever written into a link or a redirect inside the same application
// =========================================================
public static class VixlyReturnAddress
{
    public const string Parameter = "from";

    public const int MaxLength = 1500;

    // The address when it is safe to send the user to, else null. prefix: the application's own paths ("/" for all, "/staff", "/customer").
    public static string? Safe(string? value, string prefix)
    {
        ArgumentNullException.ThrowIfNull(prefix);

        if (string.IsNullOrEmpty(value) || value.Length > MaxLength || value[0] != '/')
        {
            return null;
        }

        if (value.Length > 1 && (value[1] == '/' || value[1] == '\\'))
        {
            return null;
        }

        foreach (char character in value)
        {
            if (char.IsControl(character) || character == '\\' || character == '#')
            {
                return null;
            }
        }

        string path = value.Split('?', 2)[0];

        if (path.Split('/').Any(segment => segment is ".." or "." || segment.Contains('%', StringComparison.Ordinal) && segment.Contains("2e", StringComparison.OrdinalIgnoreCase)))
        {
            return null;
        }

        string root = prefix.TrimEnd('/');

        return root.Length == 0 || string.Equals(path, root, StringComparison.OrdinalIgnoreCase) || path.StartsWith(root + "/", StringComparison.OrdinalIgnoreCase)
            ? value
            : null;
    }

    // The path of an address, without its query.
    public static string PathOf(string address)
    {
        ArgumentNullException.ThrowIfNull(address);
        return address.Split('?', 2)[0];
    }

    // An address with ?from= added (before any #fragment), unless it already has one.
    public static string With(string address, string from)
    {
        ArgumentNullException.ThrowIfNull(address);
        ArgumentNullException.ThrowIfNull(from);

        string[] parts = address.Split('#', 2);
        string main = parts[0];

        if (Has(main))
        {
            return address;
        }

        string joined = main + (main.Contains('?', StringComparison.Ordinal) ? "&" : "?") + Parameter + "=" + Uri.EscapeDataString(from);
        return parts.Length == 2 ? joined + "#" + parts[1] : joined;
    }

    public static bool Has(string address)
    {
        ArgumentNullException.ThrowIfNull(address);
        int query = address.IndexOf('?', StringComparison.Ordinal);

        return query >= 0 && address[(query + 1)..].Split('&').Any(pair => pair.StartsWith(Parameter + "=", StringComparison.Ordinal));
    }
}
