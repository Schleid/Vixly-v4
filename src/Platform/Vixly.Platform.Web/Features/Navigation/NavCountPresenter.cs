using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.Queries;
using Vixly.Platform.Application.UseCases.MyAccount.GetPlatformAttentionCount;

namespace Vixly.Platform.Web.Features.Navigation;

// =========================================================
// FILE: NavCountPresenter.cs
//
// PURPOSE:
// Behaviour of a menu entry's count (owner, 2026-11-04).
//
// RESPONSIBILITIES:
// - Load the count for one page, again at most every 30 seconds
// - Refresh it every 30 seconds while the page is open, so a new item shows without a click (owner, 2026-11-08)
//
// IMPORTANT NOTES:
// - No permission, no number; a failure shows no number rather than an error
// - One question at a time (2026-12-02): a page change, the layout's new parameters and the timer may ask together
// =========================================================
public sealed class NavCountPresenter : PlatformPresenter<NavCountState>
{
    private static readonly TimeSpan Fresh = TimeSpan.FromSeconds(30);

    // How often an open page asks again (owner, 2026-11-08: "Those badges must be live").
    public static TimeSpan Every { get; } = TimeSpan.FromSeconds(30);

    private readonly GetPlatformAttentionCountUseCase _count;

    private readonly TimeProvider _timeProvider;

    public NavCountPresenter(GetPlatformAttentionCountUseCase count, TimeProvider timeProvider, PlatformUseCaseScope scope, ILogger<NavCountPresenter> logger)
        : base(scope, NavCountState.Initial, logger)
    {
        _count = count ?? throw new ArgumentNullException(nameof(count));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task LoadAsync(PlatformAttention attention)
    {
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        if (State.LoadedUtc is { } loaded && utcNow - loaded < Fresh)
        {
            return;
        }

        await RefreshAsync(attention);
    }

    // Asks again whatever the age of the last answer (the 30-second refresh). A page change and the timer can ask together:
    // only one question runs at a time.
    public Task RefreshAsync(PlatformAttention attention) => AloneAsync(() => AskAsync(attention));

    private async Task AskAsync(PlatformAttention attention)
    {
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        GetPlatformAttentionCountResponse? response = null;
        await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _count.ExecuteAsync(context, new GetPlatformAttentionCountRequest { Attention = attention }, cancellationToken);
            return response.Error;
        });
        SetState(new NavCountState(response?.Count, utcNow));
    }
}
