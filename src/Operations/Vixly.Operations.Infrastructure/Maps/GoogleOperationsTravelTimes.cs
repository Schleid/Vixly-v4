using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Infrastructure.Maps;

// =========================================================
// FILE: GoogleOperationsTravelTimes.cs
//
// PURPOSE:
// Driving times from Google Maps Platform's Routes API (driver and customer apps design 2026-12-10, section 4.3, A-12).
//
// RESPONSIBILITIES:
// - Ask computeRoutes for one route by car, without traffic (the Essentials price), and read its duration
//
// IMPORTANT NOTES:
// - The same key as the geocoder (OperationsMaps:GoogleApiKey, environment variable); the Routes API must be on for it
// - Any failure gives none and a warning without the key or the places: the straight-line estimate is used instead
// =========================================================
public sealed class GoogleOperationsTravelTimes : IOperationsTravelTimes
{
    public const string HttpClientName = "operations-travel-times";

    private readonly IHttpClientFactory _http;

    private readonly OperationsMapOptions _options;

    private readonly ILogger<GoogleOperationsTravelTimes> _logger;

    public GoogleOperationsTravelTimes(IHttpClientFactory http, IOptions<OperationsMapOptions> options, ILogger<GoogleOperationsTravelTimes> logger)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.GoogleApiKey) && !string.IsNullOrWhiteSpace(_options.RoutesUrl);

    public async Task<int?> MinutesAsync(OperationsGeoPoint from, OperationsGeoPoint to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);

        if (!IsConfigured)
        {
            return null;
        }

        object body = new
        {
            origin = new { location = new { latLng = new { latitude = from.Latitude, longitude = from.Longitude } } },
            destination = new { location = new { latLng = new { latitude = to.Latitude, longitude = to.Longitude } } },
            travelMode = "DRIVE",
            routingPreference = "TRAFFIC_UNAWARE"
        };

        try
        {
            using HttpRequestMessage request = new(HttpMethod.Post, _options.RoutesUrl.Trim()) { Content = JsonContent.Create(body) };
            request.Headers.Add("X-Goog-Api-Key", _options.GoogleApiKey.Trim());
            request.Headers.Add("X-Goog-FieldMask", "routes.duration");
            using HttpResponseMessage response = await _http.CreateClient(HttpClientName).SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("The map service gave no travel time just now: it answered {Status}.", (int)response.StatusCode);
                return null;
            }

            using JsonDocument document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
            return Read(document.RootElement);
        }
        catch (Exception exception) when ((exception is HttpRequestException or JsonException || exception is TaskCanceledException) && !cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("The map service gave no travel time just now: {Reason}", exception is TaskCanceledException ? "timed out" : exception.GetType().Name);
            return null;
        }
    }

    // The first route's duration ("523s"), rounded up to whole minutes; none without a route.
    internal static int? Read(JsonElement root)
    {
        if (!root.TryGetProperty("routes", out JsonElement routes) || routes.ValueKind != JsonValueKind.Array || routes.GetArrayLength() == 0
            || !routes[0].TryGetProperty("duration", out JsonElement duration) || duration.GetString() is not { } text || !text.EndsWith('s')
            || !double.TryParse(text[..^1], NumberStyles.Float, CultureInfo.InvariantCulture, out double seconds) || seconds < 0)
        {
            return null;
        }

        return (int)Math.Ceiling(seconds / 60);
    }
}
