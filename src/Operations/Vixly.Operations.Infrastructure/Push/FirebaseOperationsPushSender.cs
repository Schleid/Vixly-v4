using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Resources;
using Vixly.Shared.Localization;

namespace Vixly.Operations.Infrastructure.Push;

// =========================================================
// FILE: FirebaseOperationsPushSender.cs
//
// PURPOSE:
// Sends the driver app's push notifications with Firebase Cloud Messaging, HTTP v1 (driver and customer apps design 2026-12-10, section 13.4).
//
// RESPONSIBILITIES:
// - Sign in to Google with the service account (a signed JWT for an access token, kept until shortly before it ends)
// - Word the notification in the reader's language (push.{kind}.title and .body) and send it with its link
// - Say Gone when Firebase says the phone's token is no longer valid
//
// IMPORTANT NOTES:
// - The key and the tokens are never logged; a failure logs its status only
// - Off when the service account is empty or cannot be read
// =========================================================
public sealed class FirebaseOperationsPushSender : IOperationsPushSender, IDisposable
{
    public const string HttpClientName = "operations-push";

    private readonly IHttpClientFactory _http;

    private readonly IStringLocalizer<OperationsText> _text;

    private readonly ILogger<FirebaseOperationsPushSender> _logger;

    private readonly OperationsPushOptions _options;

    private readonly ServiceAccount? _account;

    private readonly SemaphoreSlim _gate = new(1, 1);

    private (string Token, DateTimeOffset EndsUtc)? _access;

    public FirebaseOperationsPushSender(IHttpClientFactory http, IOptions<OperationsPushOptions> options, IStringLocalizer<OperationsText> text,
        ILogger<FirebaseOperationsPushSender> logger)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _text = text ?? throw new ArgumentNullException(nameof(text));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _account = ServiceAccount.Read(_options.FirebaseServiceAccount);
    }

    public bool IsConfigured => _account is not null;

    public async Task<OperationsPushResult> SendAsync(OperationsPushMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (_account is null)
        {
            return OperationsPushResult.Failed;
        }

        (string title, string body) = Words(message);

        try
        {
            string access = await AccessAsync(cancellationToken);
            object payload = new
            {
                message = new
                {
                    token = message.Token,
                    notification = new { title, body },
                    data = new Dictionary<string, string>(StringComparer.Ordinal) { ["link"] = message.Link, ["kind"] = message.Kind },
                    android = new { priority = "HIGH" }
                }
            };
            using HttpRequestMessage request = new(HttpMethod.Post, _options.SendUrl.Replace("{project}", Uri.EscapeDataString(_account.ProjectId), StringComparison.Ordinal))
            {
                Content = JsonContent.Create(payload)
            };
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", access);
            using HttpResponseMessage response = await _http.CreateClient(HttpClientName).SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return OperationsPushResult.Sent;
            }

            string answer = await response.Content.ReadAsStringAsync(cancellationToken);

            if (Gone(response.StatusCode, answer))
            {
                return OperationsPushResult.Gone;
            }

            _logger.LogWarning("A push notification was not sent: the push service answered {Status}.", (int)response.StatusCode);
            return OperationsPushResult.Failed;
        }
        catch (Exception exception) when ((exception is HttpRequestException or JsonException or CryptographicException || exception is TaskCanceledException)
            && !cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("A push notification was not sent: {Reason}", exception is TaskCanceledException ? "timed out" : exception.GetType().Name);
            return OperationsPushResult.Failed;
        }
    }

    public void Dispose() => _gate.Dispose();

    // Firebase's answer for a token that no longer reaches an app (404 UNREGISTERED, or 400 about the token itself).
    internal static bool Gone(HttpStatusCode status, string answer) =>
        status == HttpStatusCode.NotFound || answer.Contains("UNREGISTERED", StringComparison.Ordinal)
        || (status == HttpStatusCode.BadRequest && answer.Contains("registration token", StringComparison.OrdinalIgnoreCase));

    private (string Title, string Body) Words(OperationsPushMessage message)
    {
        CultureInfo previous = CultureInfo.CurrentUICulture;

        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(message.Language.Value);
            Dictionary<string, object> values = message.Values.ToDictionary(pair => pair.Key, pair => (object)pair.Value, StringComparer.Ordinal);
            return (VixlyText.Format(_text, "push." + message.Kind + ".title", values), VixlyText.Format(_text, "push." + message.Kind + ".body", values));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    private async Task<string> AccessAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            if (_access is { } kept && kept.EndsUtc > DateTimeOffset.UtcNow.AddMinutes(5))
            {
                return kept.Token;
            }

            using HttpResponseMessage response = await _http.CreateClient(HttpClientName).PostAsync(_options.TokenUrl, new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "urn:ietf:params:oauth:grant-type:jwt-bearer",
                ["assertion"] = _account!.Assertion(_options.TokenUrl, DateTimeOffset.UtcNow)
            }), cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException("Google sign-in answered " + (int)response.StatusCode + ".");
            }

            using JsonDocument document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
            string token = document.RootElement.GetProperty("access_token").GetString() ?? throw new JsonException("No access token.");
            int seconds = document.RootElement.TryGetProperty("expires_in", out JsonElement expires) ? expires.GetInt32() : 3600;
            _access = (token, DateTimeOffset.UtcNow.AddSeconds(seconds));
            return token;
        }
        finally
        {
            _gate.Release();
        }
    }

    // The service account's key file: its project, its email and its private key.
    internal sealed class ServiceAccount
    {
        private ServiceAccount(string projectId, string clientEmail, string privateKey)
        {
            ProjectId = projectId;
            ClientEmail = clientEmail;
            PrivateKey = privateKey;
        }

        public string ProjectId { get; }

        public string ClientEmail { get; }

        private string PrivateKey { get; }

        public static ServiceAccount? Read(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                using JsonDocument document = JsonDocument.Parse(json);
                JsonElement root = document.RootElement;
                string? project = root.TryGetProperty("project_id", out JsonElement p) ? p.GetString() : null;
                string? email = root.TryGetProperty("client_email", out JsonElement e) ? e.GetString() : null;
                string? key = root.TryGetProperty("private_key", out JsonElement k) ? k.GetString() : null;
                return string.IsNullOrWhiteSpace(project) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(key) ? null : new ServiceAccount(project, email, key);
            }
            catch (JsonException)
            {
                return null;
            }
        }

        // A JWT signed with the account's key (RS256), asking for the messaging scope for one hour.
        public string Assertion(string audience, DateTimeOffset utcNow)
        {
            string header = Base64Url(JsonSerializer.SerializeToUtf8Bytes(new { alg = "RS256", typ = "JWT" }));
            string claims = Base64Url(JsonSerializer.SerializeToUtf8Bytes(new
            {
                iss = ClientEmail,
                scope = "https://www.googleapis.com/auth/firebase.messaging",
                aud = audience,
                iat = utcNow.ToUnixTimeSeconds(),
                exp = utcNow.AddHours(1).ToUnixTimeSeconds()
            }));
            using RSA rsa = RSA.Create();
            rsa.ImportFromPem(PrivateKey);
            byte[] signature = rsa.SignData(Encoding.ASCII.GetBytes(header + "." + claims), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            return header + "." + claims + "." + Base64Url(signature);
        }

        private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
}
