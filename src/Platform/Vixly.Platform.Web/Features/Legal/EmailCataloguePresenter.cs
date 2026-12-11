using Microsoft.Extensions.Logging;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Application.UseCases.Legal.GetPlatformEmailCatalogue;
using Vixly.Platform.Application.UseCases.Legal.ReviewPlatformEmail;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Platform.Web.Features.Legal;

// =========================================================
// FILE: EmailCataloguePresenter.cs
//
// PURPOSE:
// Behaviour of the email catalogue (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Load the emails with their review state for the chosen app, state and search
// - Record a review, asking for the second factor first when needed
//
// IMPORTANT NOTES:
// - The wording is read only here; it changes with a release
// =========================================================
public sealed class EmailCataloguePresenter : PlatformPresenter<EmailCatalogueState>
{
    private readonly GetPlatformEmailCatalogueUseCase _get;

    private readonly ReviewPlatformEmailUseCase _review;

    private (string? App, string? State, string? Search) _filter;

    public EmailCataloguePresenter(GetPlatformEmailCatalogueUseCase get, ReviewPlatformEmailUseCase review, PlatformUseCaseScope scope, ILogger<EmailCataloguePresenter> logger)
        : base(scope, EmailCatalogueState.Initial, logger)
    {
        _get = get ?? throw new ArgumentNullException(nameof(get));
        _review = review ?? throw new ArgumentNullException(nameof(review));
    }

    public async Task LoadAsync(string? app, string? state, string? search)
    {
        _filter = (app, state, search);
        GetPlatformEmailCatalogueResponse? response = null;
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) =>
        {
            response = await _get.ExecuteAsync(context, new GetPlatformEmailCatalogueRequest { App = app, State = state, Search = search }, cancellationToken);
            return response.Error;
        });

        SetState(error is null && response is not null
            ? State with { Rows = response.Rows, CanReview = response.CanReview, Loaded = true, Error = null }
            : State with { Loaded = true, Error = error });
    }

    public async Task ReviewAsync(EmailReviewDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);
        Error? error = await RunUseCaseAsync(async (context, cancellationToken) => (await _review.ExecuteAsync(context,
            new ReviewPlatformEmailRequest { App = draft.App, Key = draft.Key, Fingerprint = draft.Fingerprint, Note = draft.Note }, cancellationToken)).Error);

        if (PlatformCommonErrors.StepUpRequired.Equals(error))
        {
            SetState(State with { Pending = draft, Error = null, DoneKey = null });
            return;
        }

        SetState(State with { Pending = null, Error = error, DoneKey = error is null ? "ui.email_catalogue.reviewed_done" : null });

        if (error is null)
        {
            await LoadAsync(_filter.App, _filter.State, _filter.Search);
        }
    }

    public Task ConfirmStepUpAsync() => State.Pending is { } pending ? ReviewAsync(pending) : Task.CompletedTask;

    public void CancelStepUp()
    {
        SetState(State with { Pending = null });
    }
}
