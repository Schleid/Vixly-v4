using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Vixly.Operations.Infrastructure.Push;

namespace Vixly.Operations.Infrastructure.Tests;

// =========================================================
// FILE: OperationsPushSenderTests.cs
//
// PURPOSE:
// Proves the Firebase push sender's own rules (driver and customer apps design 2026-12-10, section 13.4).
//
// RESPONSIBILITIES:
// - The service account is read from its key file's text; an unreadable one turns push off
// - The sign-in assertion is a JWT signed with the account's key
// - Firebase's "token gone" answers are recognised
//
// IMPORTANT NOTES:
// - No network; a key made for the test
// =========================================================
public sealed class OperationsPushSenderTests
{
    [Fact]
    public void TheServiceAccount_SignsItsAssertion_WithItsKey()
    {
        using RSA rsa = RSA.Create(2048);
        string json = JsonSerializer.Serialize(new { project_id = "driver-test", client_email = "push@driver-test.iam.gserviceaccount.com", private_key = rsa.ExportPkcs8PrivateKeyPem() });

        FirebaseOperationsPushSender.ServiceAccount account = Assert.IsType<FirebaseOperationsPushSender.ServiceAccount>(FirebaseOperationsPushSender.ServiceAccount.Read(json));
        string[] parts = account.Assertion("https://oauth2.googleapis.com/token", new DateTimeOffset(2026, 12, 10, 15, 0, 0, TimeSpan.Zero)).Split('.');

        Assert.Equal("driver-test", account.ProjectId);
        Assert.Equal(3, parts.Length);
        using JsonDocument claims = JsonDocument.Parse(Decode(parts[1]));
        Assert.Equal("push@driver-test.iam.gserviceaccount.com", claims.RootElement.GetProperty("iss").GetString());
        Assert.Equal("https://www.googleapis.com/auth/firebase.messaging", claims.RootElement.GetProperty("scope").GetString());
        Assert.True(rsa.VerifyData(Encoding.ASCII.GetBytes(parts[0] + "." + parts[1]), Decode(parts[2]), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("""{"project_id":"x"}""")]
    public void AnUnreadableServiceAccount_TurnsPushOff(string? json)
    {
        Assert.Null(FirebaseOperationsPushSender.ServiceAccount.Read(json));
    }

    [Fact]
    public void TokensGone_AreRecognised()
    {
        Assert.True(FirebaseOperationsPushSender.Gone(HttpStatusCode.NotFound, "{}"));
        Assert.True(FirebaseOperationsPushSender.Gone(HttpStatusCode.BadRequest, """{"error":{"details":[{"errorCode":"UNREGISTERED"}]}}"""));
        Assert.True(FirebaseOperationsPushSender.Gone(HttpStatusCode.BadRequest, """{"error":{"message":"The registration token is not a valid FCM registration token"}}"""));
        Assert.False(FirebaseOperationsPushSender.Gone(HttpStatusCode.Unauthorized, "{}"));
        Assert.False(FirebaseOperationsPushSender.Gone(HttpStatusCode.ServiceUnavailable, "{}"));
    }

    private static byte[] Decode(string part)
    {
        string text = part.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(text.PadRight(text.Length + ((4 - (text.Length % 4)) % 4), '='));
    }
}
