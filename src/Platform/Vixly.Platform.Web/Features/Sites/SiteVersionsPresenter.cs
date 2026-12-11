using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.Sites.ListPlatformSiteVersions;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Sites;

// =========================================================
// FILE: SiteVersionsPresenter.cs
//
// PURPOSE:
// Loads the deployed versions page (owner, 2026-11-08: the sites are copied separately).
//
// RESPONSIBILITIES:
// - Run ListPlatformSiteVersions with the version of Control itself
//
// IMPORTANT NOTES:
// - Presenter (ADR-0001): no markup
// =========================================================
public sealed class SiteVersionsPresenter : PlatformPresenter<SiteVersionsState>
{
    private readonly ListPlatformSiteVersionsUseCase _list;

    public SiteVersionsPresenter(ListPlatformSiteVersionsUseCase list, PlatformUseCaseScope scope, ILogger<SiteVersionsPresenter> logger)
        : base(scope, SiteVersionsState.Initial, logger)
    {
        _list = list ?? throw new ArgumentNullException(nameof(list));
    }

    public async Task LoadAsync()
    {
        ListPlatformSiteVersionsResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _list.ExecuteAsync(context, new ListPlatformSiteVersionsRequest { ControlVersion = Vixly.Shared.Hosting.VixlyVersion.Current }, cancellationToken);
            return response.Error;
        });
        SetState(error is null && response is { Succeeded: true }
            ? new SiteVersionsState(true, response.Sites, response.Newest, null)
            : SiteVersionsState.Initial with { Loaded = true, Error = error });
    }
}
