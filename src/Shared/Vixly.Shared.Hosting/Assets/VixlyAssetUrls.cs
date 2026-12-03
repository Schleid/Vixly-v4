using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;

namespace Vixly.Shared.Hosting.Assets;

// =========================================================
// FILE: VixlyAssetUrls.cs
//
// PURPOSE:
// The address of a stylesheet or script with a fingerprint of its content (owner, 2026-11-07: no version typed by hand).
//
// RESPONSIBILITIES:
// - Give "/css/ops-editor.css?v=<first 12 hex of its SHA-256>" for a file of the web root (wwwroot, and _content of the shared UI)
// - Read a file again only when it changed on disk
//
// IMPORTANT NOTES:
// - A changed file gets a new address by itself, so browsers never keep an old copy and nobody bumps a ?v= by hand
// - An address with a path base ("/customer/js/x.js") is found without its first segment too
// - A file that is not found keeps its address as given (no fingerprint), never an error
// =========================================================
public sealed class VixlyAssetUrls
{
    private const int FingerprintLength = 12;

    private readonly IFileProvider _files;
    private readonly ConcurrentDictionary<string, (DateTimeOffset Changed, string Url)> _known = new(StringComparer.Ordinal);

    public VixlyAssetUrls(IWebHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(environment);
        _files = environment.WebRootFileProvider;
    }

    public string Url(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (Find(path) is not { } file)
        {
            return path;
        }

        if (_known.TryGetValue(path, out (DateTimeOffset Changed, string Url) known) && known.Changed == file.LastModified)
        {
            return known.Url;
        }

        using Stream stream = file.CreateReadStream();
        string url = path + "?v=" + Convert.ToHexStringLower(SHA256.HashData(stream))[..FingerprintLength];
        _known[path] = (file.LastModified, url);
        return url;
    }

    private IFileInfo? Find(string path)
    {
        string relative = path.TrimStart('/');

        if (_files.GetFileInfo(relative) is { Exists: true, IsDirectory: false } file)
        {
            return file;
        }

        int slash = relative.IndexOf('/', StringComparison.Ordinal);
        return slash > 0 && _files.GetFileInfo(relative[(slash + 1)..]) is { Exists: true, IsDirectory: false } underBase ? underBase : null;
    }
}
