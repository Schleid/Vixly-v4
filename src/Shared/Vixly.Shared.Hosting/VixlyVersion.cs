using System.Reflection;

namespace Vixly.Shared.Hosting;

// =========================================================
// FILE: VixlyVersion.cs
//
// PURPOSE:
// The release version every V4 site was built as (owner, 2026-11-07: 4.0.<package>).
//
// RESPONSIBILITIES:
// - Read the version set once for every project in Directory.Build.props
//
// IMPORTANT NOTES:
// - Raised by one with every package, so a running site tells which package it is
// - Never shown on a company website or the customer portal (white label)
// =========================================================
public static class VixlyVersion
{
    // Every project is built with the same Version, so this library's own is the site's.
    public static string Current { get; } = Read();

    private static string Read()
    {
        string? text = typeof(VixlyVersion).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        if (string.IsNullOrWhiteSpace(text))
        {
            return typeof(VixlyVersion).Assembly.GetName().Version?.ToString(3) ?? "0.0.0";
        }

        int metadata = text.IndexOf('+', StringComparison.Ordinal);
        return metadata < 0 ? text : text[..metadata];
    }
}
