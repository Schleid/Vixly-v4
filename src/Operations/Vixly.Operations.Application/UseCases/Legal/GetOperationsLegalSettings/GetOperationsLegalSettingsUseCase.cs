using Vixly.Operations.Application.Legal;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Legal;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Legal.GetOperationsLegalSettings;

// =========================================================
// FILE: GetOperationsLegalSettingsUseCase.cs
//
// PURPOSE:
// Reads the company's legal settings: privacy notice before sign-up and the answer period (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Check the permission first (gate), then run the rule
// - Return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Read with the terms right or legal view
// =========================================================
public sealed class GetOperationsLegalSettingsUseCase
{
    private readonly OperationsLegalDesk _legal;

    public GetOperationsLegalSettingsUseCase(OperationsLegalDesk legal)
    {
        _legal = legal ?? throw new ArgumentNullException(nameof(legal));
    }

    public async Task<GetOperationsLegalSettingsResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsLegalSettingsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? view, Error? refused) = await _legal.RequireAsync(context, OperationsPermissions.CustomerTermsManage, false, cancellationToken);

        if (refused is not null)
        {
            (view, refused) = await _legal.RequireAsync(context, OperationsPermissions.LegalView, false, cancellationToken);
        }

        if (refused is not null)
        {
            return GetOperationsLegalSettingsResponse.Failure(refused);
        }

        Vixly.Operations.Domain.Settings.OperationsTenantSettings? settings = await _legal.Settings.FindAsync(cancellationToken);
        return GetOperationsLegalSettingsResponse.Success(settings?.PrivacyBeforeSignUp ?? true, settings?.DataRequestDays ?? OperationsLegalLimits.DefaultAnswerDays,
            await _legal.Terms.CurrentAsync(Vixly.Operations.Domain.CustomerTerms.OperationsCustomerTermsKind.Privacy, _legal.UtcNow, cancellationToken) is not null, view!.HasTenantWide(OperationsPermissions.LegalManage));
    }
}
