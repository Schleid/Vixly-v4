using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.Sites;
using Vixly.Platform.Application.Tests.Fakes;
using Vixly.Platform.Application.UseCases.Sites.ListPlatformSiteVersions;
using Vixly.Platform.Domain.Identity;
using Vixly.Shared.Kernel.Localization;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Platform.Application.Tests;

// =========================================================
// FILE: PlatformSiteVersionsUseCaseTests.cs
//
// PURPOSE:
// Proves the deployed versions page (owner, 2026-11-08: the sites are copied separately).
//
// RESPONSIBILITIES:
// - Only Vixly IT (the Jobs right) sees it
// - Control first with its own version; a site older than the newest, or without a version, is behind; no answer and no address are not
//
// IMPORTANT NOTES:
// - The sites are faked; the reader's own reading is proven in Infrastructure
// =========================================================
public sealed class PlatformSiteVersionsUseCaseTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 8, 12, 0, 0, TimeSpan.Zero);

    private readonly FakePlatformStore _store = new();

    private readonly FixedTimeProvider _clock = new(Now);

    [Fact]
    public async Task Versions_NeedTheJobsPermission()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            List().ExecuteAsync(User(PlatformUserAuthorityLevel.Standard), new ListPlatformSiteVersionsRequest { ControlVersion = "4.0.261" }, CancellationToken.None));
    }

    [Fact]
    public async Task EachSite_ShowsItsVersion_AndThoseBehindTheNewestAreMarked()
    {
        ListPlatformSiteVersionsResponse response = await List().ExecuteAsync(User(PlatformUserAuthorityLevel.SuperUser),
            new ListPlatformSiteVersionsRequest { ControlVersion = "4.0.261" }, CancellationToken.None);

        Assert.True(response.Succeeded);
        Assert.Equal("4.0.261", response.Newest);
        Assert.Equal(new[] { "control", "platform_api", "operations_web", "operations_api", "customer_portal", "public" }, response.Sites.Select(site => site.Key).ToArray());
        Assert.False(response.Sites[0].Behind);
        Assert.True(response.Sites.Single(site => site.Key == "operations_web").Behind);
        Assert.False(response.Sites.Single(site => site.Key == "platform_api").Behind);
        Assert.True(response.Sites.Single(site => site.Key == "public").Behind);
        Assert.False(response.Sites.Single(site => site.Key == "operations_api").Behind);
        Assert.False(response.Sites.Single(site => site.Key == "customer_portal").Behind);
    }

    private ListPlatformSiteVersionsUseCase List() => new(new PlatformAuthorizationGate(new PlatformAuthorizationService(_store, _clock)), new Sites());

    private PlatformAuthorizationContext User(PlatformUserAuthorityLevel level)
    {
        PlatformUser user = PlatformUser.Invite("Sites", "Reader", EmailAddress.Create($"s{_store.Users.Count}@example.com"), LanguageCode.En, level, null, null, Now);
        user.AcceptInvitation("H:password", Now);
        _store.Users.Add(user);
        return new PlatformAuthorizationContext(user.Id, level);
    }

    private sealed class Sites : IPlatformSiteVersions
    {
        public Task<IReadOnlyList<PlatformSiteVersion>> ReadAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<PlatformSiteVersion>>(new[]
        {
            new PlatformSiteVersion("platform_api", "https://api.example", "4.0.261", PlatformSiteVersionState.Known),
            new PlatformSiteVersion("operations_web", "https://co.example", "4.0.259", PlatformSiteVersionState.Known),
            new PlatformSiteVersion("operations_api", "https://ops.example", null, PlatformSiteVersionState.Unreachable),
            new PlatformSiteVersion("customer_portal", null, null, PlatformSiteVersionState.NotSet),
            new PlatformSiteVersion("public", "https://site.example", null, PlatformSiteVersionState.NoVersion)
        });
    }
}
