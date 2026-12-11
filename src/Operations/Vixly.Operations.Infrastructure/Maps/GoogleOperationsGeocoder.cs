using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Domain.Locations;

namespace Vixly.Operations.Infrastructure.Maps;

// =========================================================
// FILE: GoogleOperationsGeocoder.cs
//
// PURPOSE:
// Finds where an address is with Google Maps Platform's Geocoding API (driver and customer apps design 2026-12-10, A-12).
//
// RESPONSIBILITIES:
// - Send the address (limited to its country) and read the first answer's place and accuracy
//
// IMPORTANT NOTES:
// - The key comes from OperationsMaps:GoogleApiKey, set as an environment variable; it is never logged
// - Nothing found: none. Refused, over quota or unreachable: throws HttpRequestException, so nothing is kept
//   and the address is tried again next time
// =========================================================
public sealed class GoogleOperationsGeocoder : IOperationsGeocoder
{
    public const string HttpClientName = "operations-geocoder";

    private readonly IHttpClientFactory _http;

    private readonly OperationsMapOptions _options;

    private readonly ILogger<GoogleOperationsGeocoder> _logger;

    public GoogleOperationsGeocoder(IHttpClientFactory http, IOptions<OperationsMapOptions> options, ILogger<GoogleOperationsGeocoder> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.GoogleApiKey) && !string.IsNullOrWhiteSpace(_options.GeocodeUrl);

    public async Task<OperationsGeoPoint?> FindAsync(OperationsPostalAddress address, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(address);

        if (!IsConfigured)
        {
            return null;
        }

        string text = string.Join(", ", new[] { address.Line1, address.Line2, address.City, address.Region, address.PostalCode }
            .Where(part => !string.IsNullOrWhiteSpace(part)).Select(part => part!.Trim()));

        if (text.Length == 0)
        {
            return null;
        }

        string query = "?address=" + Uri.EscapeDataString(text)
            + (string.IsNullOrWhiteSpace(address.CountryCode) ? string.Empty : "&components=country:" + Uri.EscapeDataString(address.CountryCode.Trim()))
            + "&key=" + Uri.EscapeDataString(_options.GoogleApiKey.Trim());
        try
        {
            using HttpResponseMessage response = await _http.CreateClient(HttpClientName).GetAsync(_options.GeocodeUrl.Trim() + query, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException("The map service answered " + (int)response.StatusCode + ".");
            }

            using JsonDocument document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
            return Read(document.RootElement);
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(exception, "The map service's answer could not be read.");
            throw new HttpRequestException("The map service's answer could not be read.", exception);
        }
        catch (Exception exception) when ((exception is HttpRequestException || exception is TaskCanceledException) && !cancellationToken.IsCancellationRequested)
        {
            // The message never holds the address or the key.
            _logger.LogWarning("The map service could not find where addresses are just now: {Reason}", exception is HttpRequestException ? exception.Message : "timed out");
            throw;
        }
    }

    // The answer's place; none when nothing was found; throws when the service refused the question.
    internal static OperationsGeoPoint? Read(JsonElement root)
    {
        string status = root.TryGetProperty("status", out JsonElement state) ? state.GetString() ?? string.Empty : string.Empty;

        if (status == "ZERO_RESULTS")
        {
            return null;
        }

        if (status != "OK")
        {
            throw new HttpRequestException("The map service refused the address (" + status + ").");
        }

        if (!root.TryGetProperty("results", out JsonElement results) || results.ValueKind != JsonValueKind.Array || results.GetArrayLength() == 0
            || !results[0].TryGetProperty("geometry", out JsonElement geometry) || !geometry.TryGetProperty("location", out JsonElement location))
        {
            return null;
        }

        decimal latitude = decimal.Parse(location.GetProperty("lat").GetRawText(), NumberStyles.Float, CultureInfo.InvariantCulture);
        decimal longitude = decimal.Parse(location.GetProperty("lng").GetRawText(), NumberStyles.Float, CultureInfo.InvariantCulture);
        string? accuracy = geometry.TryGetProperty("location_type", out JsonElement kind) ? kind.GetString() : null;
        return new OperationsGeoPoint(latitude, longitude, accuracy);
    }
}
