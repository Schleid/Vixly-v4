using Microsoft.Extensions.DependencyInjection;

namespace Vixly.Shared.Hosting.Assets;

// =========================================================
// FILE: VixlyAssetUrlsServiceCollectionExtensions.cs
//
// PURPOSE:
// Registers the fingerprinted stylesheet and script addresses (owner, 2026-11-07).
//
// RESPONSIBILITIES:
// - Add VixlyAssetUrls once per site, as a singleton that keeps each fingerprint until its file changes
//
// IMPORTANT NOTES:
// - Called by Operations Web, Customer Web and Control
// =========================================================
public static class VixlyAssetUrlsServiceCollectionExtensions
{
    public static IServiceCollection AddVixlyAssetUrls(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddSingleton<VixlyAssetUrls>();
        return services;
    }
}
