using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.UseCases.Legal.ListPlatformTermsAcceptances;
using Vixly.Platform.Domain.Legal;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Legal;

// =========================================================
// FILE: LegalAcceptancesPresenter.cs
//
// PURPOSE:
// Behaviour of the acceptances list (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Load one page of every company's Terms acceptances, with the companies Missing one
//
// IMPORTANT NOTES:
// - Read only; the export is a download link (PlatformLegalEndpoints)
// =========================================================
public sealed class LegalAcceptancesPresenter : PlatformPresenter<LegalAcceptancesState>
{
    private readonly ListPlatformTermsAcceptancesUseCase _list;

    public LegalAcceptancesPresenter(ListPlatformTermsAcceptancesUseCase list, PlatformUseCaseScope scope, ILogger<LegalAcceptancesPresenter> logger)
        : base(scope, LegalAcceptancesState.Initial, logger)
    {
        _list = list ?? throw new ArgumentNullException(nameof(list));
    }

    public async Task LoadAsync(string? version, PlatformTermsAcceptanceSource? source, string? search, int page)
    {
        ListPlatformTermsAcceptancesResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _list.ExecuteAsync(context, new ListPlatformTermsAcceptancesRequest { Version = version, Source = source, Search = search, Page = page }, cancellationToken);
            return response.Error;
        });

        SetState(error is null && response?.Acceptances is { } result
            ? new LegalAcceptancesState(result.Items, response.Missing, response.Versions, result.Page, result.TotalPages, result.TotalCount, true, null)
            : State with { Loaded = true, Error = error });
    }
}
