using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Infrastructure.Mail;

// =========================================================
// FILE: OperationsDomainRecords.cs
//
// PURPOSE:
// Reads a domain's SPF and DMARC records through DNS over HTTPS (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Ask the configured resolver (OperationsMail:DnsLookupUrl) for the TXT records of the domain and of _dmarc.domain
// - Keep the answer 10 minutes per domain
//
// IMPORTANT NOTES:
// - A lookup that fails or takes more than 3 seconds answers "not checked", never "missing"
// - No resolver set: not checked
// =========================================================
public sealed class OperationsDomainRecords : IOperationsDomainRecords
{
    public const string HttpClientName = "Vixly.Operations.DomainRecords";

    private static readonly TimeSpan Kept = TimeSpan.FromMinutes(10);

    private readonly IHttpClientFactory _http;

    private readonly IMemoryCache _cache;

    private readonly OperationsMailOptions _options;

    private readonly ILogger<OperationsDomainRecords> _logger;

    public OperationsDomainRecords(IHttpClientFactory http, IMemoryCache cache, IOptions<OperationsMailOptions> options, ILogger<OperationsDomainRecords> logger)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<OperationsDomainRecordsAnswer> ReadAsync(string domain, CancellationToken cancellationToken)
    {
        string name = (domain ?? string.Empty).Trim().ToLowerInvariant();

        if (name.Length == 0 || string.IsNullOrWhiteSpace(_options.DnsLookupUrl))
        {
            return new OperationsDomainRecordsAnswer(false, null, null);
        }

        if (_cache.TryGetValue("ops.mail.records:" + name, out OperationsDomainRecordsAnswer? kept) && kept is not null)
        {
            return kept;
        }

        try
        {
            using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(3));
            string? spf = (await TxtAsync(name, timeout.Token)).FirstOrDefault(value => value.StartsWith("v=spf1", StringComparison.OrdinalIgnoreCase));
            string? dmarc = (await TxtAsync("_dmarc." + name, timeout.Token)).FirstOrDefault(value => value.StartsWith("v=DMARC1", StringComparison.OrdinalIgnoreCase));
            OperationsDomainRecordsAnswer answer = new(true, spf, dmarc);
            _cache.Set("ops.mail.records:" + name, answer, Kept);
            return answer;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or JsonException or OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation("The sending records of a domain could not be read: {Reason}", exception.GetType().Name);
            return new OperationsDomainRecordsAnswer(false, null, null);
        }
    }

    // The TXT values of a name, quotes removed and split strings joined.
    private async Task<IReadOnlyList<string>> TxtAsync(string name, CancellationToken cancellationToken)
    {
        HttpClient client = _http.CreateClient(HttpClientName);
        using HttpRequestMessage request = new(HttpMethod.Get, _options.DnsLookupUrl + "?name=" + Uri.EscapeDataString(name) + "&type=TXT");
        request.Headers.Accept.ParseAdd("application/dns-json");
        using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        using JsonDocument json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        List<string> values = new();

        if (json.RootElement.TryGetProperty("Answer", out JsonElement answers) && answers.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement answer in answers.EnumerateArray())
            {
                if (answer.TryGetProperty("type", out JsonElement type) && type.ValueKind == JsonValueKind.Number && type.GetInt32() == 16
                    && answer.TryGetProperty("data", out JsonElement data) && data.GetString() is { } text)
                {
                    values.Add(string.Concat(text.Split('"', StringSplitOptions.RemoveEmptyEntries).Where(part => part.Trim().Length > 0)).Trim());
                }
            }
        }

        return values;
    }
}
