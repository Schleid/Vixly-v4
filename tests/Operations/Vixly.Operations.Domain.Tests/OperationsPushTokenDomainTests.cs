using Vixly.Operations.Domain.Notifications;

namespace Vixly.Operations.Domain.Tests;

// =========================================================
// FILE: OperationsPushTokenDomainTests.cs
//
// PURPOSE:
// Proves the staff phones' push tokens (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - A token is required, printable and not too long; it follows the latest person signed in on the phone
//
// IMPORTANT NOTES:
// - No database
// =========================================================
public sealed class OperationsPushTokenDomainTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 10, 15, 0, 0, TimeSpan.Zero);

    [Fact]
    public void AToken_FollowsTheLatestPersonOnThePhone()
    {
        Guid first = Guid.NewGuid();
        Guid second = Guid.NewGuid();
        OperationsPushToken token = OperationsPushToken.Register(Guid.NewGuid(), first, " abc:DEF_123 ", null, Now);

        Assert.Equal("abc:DEF_123", token.Token);
        Assert.Equal("android", token.Platform);

        token.Seen(second, "iOS", Now.AddHours(1));

        Assert.Equal(second, token.UserId);
        Assert.Equal("ios", token.Platform);
        Assert.Equal(Now.AddHours(1), token.LastSeenUtc);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("has space")]
    public void AToken_MustBePrintableWithoutSpaces(string? token)
    {
        Assert.False(OperationsPushToken.Valid(token));
        Assert.False(OperationsPushToken.Valid(new string('a', OperationsPushToken.TokenMaxLength + 1)));
    }
}
