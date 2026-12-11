namespace Vixly.Operations.Infrastructure.Maps;

// =========================================================
// FILE: OperationsMapOptions.cs
//
// PURPOSE:
// Where the map pictures come from (Slice 12C, owner H-5), section "OperationsMaps".
//
// RESPONSIBILITIES:
// - The tile address with {z}, {x}, {y} (and an API key in it when the provider needs one), the attribution and the name sent to the provider
//
// IMPORTANT NOTES:
// - Empty TileUrl: no map; the pages show the stops left in words only
// - The tile address (and its key) stays on the server: browsers ask Vixly for tiles (/maps/tiles), never the provider
// - OpenStreetMap's own tiles are fine for staging, not for production traffic: production needs a provider account
// - GoogleApiKey finds where addresses are (driver and customer apps design 2026-12-10); set it as an environment variable
//   (OperationsMaps__GoogleApiKey), never in web.config. Empty: routes are ordered only with places set by staff
// =========================================================
public sealed class OperationsMapOptions
{
    public const string SectionName = "OperationsMaps";

    public string TileUrl { get; set; } = string.Empty;

    public string Attribution { get; set; } = string.Empty;

    public string UserAgent { get; set; } = "Operations map tiles";

    public int MaxZoom { get; set; } = 18;

    public string GoogleApiKey { get; set; } = string.Empty;

    public string GeocodeUrl { get; set; } = "https://maps.googleapis.com/maps/api/geocode/json";

    // Driving times for the "driver is N minutes away" notice (Routes API, Essentials: no traffic).
    public string RoutesUrl { get; set; } = "https://routes.googleapis.com/directions/v2:computeRoutes";
}
