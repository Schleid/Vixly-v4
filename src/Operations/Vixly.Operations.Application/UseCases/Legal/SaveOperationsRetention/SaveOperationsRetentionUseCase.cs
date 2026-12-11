using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Legal;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.SaveOperationsRetention;

// =========================================================
// FILE: SaveOperationsRetentionUseCase.cs
//
// PURPOSE:
// Saves the company's keeping periods, first showing what a new or shorter period would remove today (owner, 2026-12-03: keeping data).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs the legal manage right and the second factor; recorded in the audit
// - Empty periods keep the data; the clean-up runs at night
// =========================================================
public sealed class SaveOperationsRetentionUseCase
{
    private readonly OperationsLegalDesk _legal;

    private readonly IOperationsRetentionStore _store;

    public SaveOperationsRetentionUseCase(OperationsLegalDesk legal, IOperationsRetentionStore store)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public async Task<SaveOperationsRetentionResponse> ExecuteAsync(OperationsAuthorizationContext context, SaveOperationsRetentionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? view, Error? refused) = await _legal.RequireAsync(context, OperationsPermissions.LegalManage, true, cancellationToken);

        if (refused is not null)
        {
            return SaveOperationsRetentionResponse.Failure(refused);
        }

        if (await _legal.Settings.FindAsync(cancellationToken) is not { } settings)
        {
            return SaveOperationsRetentionResponse.Failure(OperationsPrivacyErrors.StepInvalid);
        }

        OperationsRetentionPeriods before = new(settings.KeepClosedAccountsMonths, settings.KeepPhotosMonths, settings.KeepConversationsMonths, settings.KeepTextLogMonths);
        OperationsRetentionPeriods after = new(request.ClosedAccounts, request.Photos, request.Conversations, request.TextLog);

        try
        {
            settings.ChangeRetention(after.ClosedAccounts, after.Photos, after.Conversations, after.TextLog, _legal.UtcNow);
        }
        catch (DomainException exception)
        {
            _legal.Discard();
            return SaveOperationsRetentionResponse.Failure(exception.Error);
        }

        // Design 2.3: before a period removes anything, the page shows how many records would go today.
        if (!request.Confirmed && after.RemovesMoreThan(before) && await _store.CountAsync(after, _legal.UtcNow, cancellationToken) is { Total: > 0 } preview)
        {
            _legal.Discard();
            return SaveOperationsRetentionResponse.Success(false, preview);
        }

        _legal.Audit(view!.User.Id, "ops.legal.retention_changed", settings.Id, new { before, after });
        return await _legal.SaveAsync(cancellationToken) ? SaveOperationsRetentionResponse.Success(true, null) : SaveOperationsRetentionResponse.Failure(OperationsPrivacyErrors.StepInvalid);
    }
}
