using Vixly.Operations.Domain.Common;

namespace Vixly.Operations.Domain.Notifications;

// =========================================================
// FILE: OperationsPushToken.cs
//
// PURPOSE:
// A staff phone that receives push notifications (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Keep the app's push token for the person signed in on that phone, and when it was last seen
//
// IMPORTANT NOTES:
// - One row per company and token; a token that moves to another person on the same phone follows the latest sign-in
// - Removed at sign-out, or when the push service says it is gone
// - Bound to its tenant by OperationsEntity
// =========================================================
public sealed class OperationsPushToken : OperationsEntity
{
    public const int TokenMaxLength = 512;

    public const int PlatformMaxLength = 16;

    private OperationsPushToken()
    {
        Token = string.Empty;
        Platform = string.Empty;
    }

    private OperationsPushToken(Guid tenantId, DateTimeOffset utcNow)
        : base(tenantId, utcNow)
    {
        Token = string.Empty;
        Platform = string.Empty;
    }

    public Guid UserId { get; private set; }

    public string Token { get; private set; }

    public string Platform { get; private set; }

    public DateTimeOffset LastSeenUtc { get; private set; }

    public static OperationsPushToken Register(Guid tenantId, Guid userId, string token, string? platform, DateTimeOffset utcNow)
    {
        OperationsPushToken push = new(tenantId, utcNow) { Token = Check(token) };
        push.Seen(userId, platform, utcNow);
        return push;
    }

    public static bool Valid(string? token) => !string.IsNullOrWhiteSpace(token) && token.Trim().Length <= TokenMaxLength && token.Trim().All(character => character > ' ' && character < 127);

    public void Seen(Guid userId, string? platform, DateTimeOffset utcNow)
    {
        UserId = userId == Guid.Empty ? throw new ArgumentException("A person is required.", nameof(userId)) : userId;
        Platform = (platform ?? "android").Trim().ToLowerInvariant() is { Length: > 0 and <= PlatformMaxLength } named ? named : "android";
        LastSeenUtc = utcNow;
        MarkAsModified(utcNow);
    }

    private static string Check(string token) => Valid(token) ? token.Trim() : throw new ArgumentException("A push token is required.", nameof(token));
}
