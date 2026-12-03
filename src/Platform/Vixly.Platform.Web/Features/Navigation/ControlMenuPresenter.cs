using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.MyAccount.GetMyPlatformAccess;

namespace Vixly.Platform.Web.Features.Navigation;

// =========================================================
// FILE: ControlMenuPresenter.cs
//
// PURPOSE:
// Behaviour of the rights behind the menu, the home buttons and links (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Load the signed-in person's rights once
//
// IMPORTANT NOTES:
// - The same source as the help pages (GetMyPlatformAccess); a failure shows nothing that needs a right
// =========================================================
public sealed class ControlMenuPresenter : PlatformPresenter<ControlMenuState>
{
    private readonly GetMyPlatformAccessUseCase _access;

    public ControlMenuPresenter(GetMyPlatformAccessUseCase access, PlatformUseCaseScope scope, ILogger<ControlMenuPresenter> logger)
        : base(scope, ControlMenuState.Initial, logger)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
    }

    public async Task LoadAsync()
    {
        if (State.Loaded)
        {
            return;
        }

        GetMyPlatformAccessResponse? response = null;
        await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _access.ExecuteAsync(context, new GetMyPlatformAccessRequest(), cancellationToken);
            return response.Error;
        });

        SetState(response is { Succeeded: true }
            ? new ControlMenuState(new ControlMenuAccess(response.PermissionCodes.ToHashSet(StringComparer.Ordinal), response.IsSuperUser), true)
            : ControlMenuState.Initial with { Loaded = true });
    }
}
