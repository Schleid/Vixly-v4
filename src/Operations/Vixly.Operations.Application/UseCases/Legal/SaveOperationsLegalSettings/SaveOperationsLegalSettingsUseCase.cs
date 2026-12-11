using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Legal;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.SaveOperationsLegalSettings;

// =========================================================
// FILE: SaveOperationsLegalSettingsUseCase.cs
//
// PURPOSE:
// Saves the company's legal settings (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs ops.legal.manage and the second factor
// =========================================================
public sealed class SaveOperationsLegalSettingsUseCase
{
    private readonly OperationsLegalDesk _legal;

    public SaveOperationsLegalSettingsUseCase(OperationsLegalDesk legal)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
    }

    public async Task<SaveOperationsLegalSettingsResponse> ExecuteAsync(OperationsAuthorizationContext context, SaveOperationsLegalSettingsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? view, Error? refused) = await _legal.RequireAsync(context, OperationsPermissions.LegalManage, true, cancellationToken);

        if (refused is not null)
        {
            return SaveOperationsLegalSettingsResponse.Failure(refused);
        }

        if (await _legal.Settings.FindAsync(cancellationToken) is not { } settings)
        {
            return SaveOperationsLegalSettingsResponse.Failure(OperationsPrivacyErrors.StepInvalid);
        }

        try
        {
            settings.ChangeLegal(request.PrivacyBeforeSignUp, request.DataRequestDays, _legal.UtcNow);
        }
        catch (DomainException exception)
        {
            _legal.Discard();
            return SaveOperationsLegalSettingsResponse.Failure(exception.Error);
        }

        _legal.Audit(view!.User.Id, "ops.legal.settings_changed", settings.Id, new { request.PrivacyBeforeSignUp, request.DataRequestDays });
        return await _legal.SaveAsync(cancellationToken) ? SaveOperationsLegalSettingsResponse.Success() : SaveOperationsLegalSettingsResponse.Failure(OperationsPrivacyErrors.StepInvalid);
    }
}
