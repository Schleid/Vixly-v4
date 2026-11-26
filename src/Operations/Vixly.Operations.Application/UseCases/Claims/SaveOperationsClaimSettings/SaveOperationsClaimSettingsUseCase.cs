using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Claims;
using Vixly.Operations.Application.Identity;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Common;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.SaveOperationsClaimSettings;

// =========================================================
// FILE: SaveOperationsClaimSettingsUseCase.cs
//
// PURPOSE:
// The company's claim settings: the amount a handler settles without approval, and the deadline to claim per kind (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - The insurance right, company-wide (ops.insurance.manage); changing the approval amount needs a fresh confirmation, as money settings do
// - All optional (owner, I-2 and I-5): no amount, every settlement is approved; no deadline, none
// =========================================================
public sealed class SaveOperationsClaimSettingsUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public SaveOperationsClaimSettingsUseCase(OperationsAccess access, IOperationsSettingsRepository settings, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<SaveOperationsClaimSettingsResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        SaveOperationsClaimSettingsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        Vixly.Operations.Domain.Settings.OperationsTenantSettings? saved = await _settings.FindAsync(cancellationToken);
        bool limitChanges = request.ApprovalLimit != saved?.ClaimApprovalLimit;
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.InsuranceManage, limitChanges, cancellationToken);

        if (refused is not null)
        {
            return SaveOperationsClaimSettingsResponse.Failure(refused);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        Vixly.Operations.Domain.Settings.OperationsTenantSettings settings = saved ?? Vixly.Operations.Domain.Settings.OperationsTenantSettings.CreateDefault(context.RequiredTenantId, utcNow);
        object before = new { limit = settings.ClaimApprovalLimit, days = new[] { settings.ClaimLossDays, settings.ClaimDamageDays, settings.ClaimShortageDays, settings.ClaimDelayDays }, portal = settings.ClaimsOnPortal };

        try
        {
            settings.ChangeClaims(request.ApprovalLimit, request.LossDays, request.DamageDays, request.ShortageDays, request.DelayDays, request.ClaimsOnPortal, utcNow);
        }
        catch (DomainException exception)
        {
            return SaveOperationsClaimSettingsResponse.Failure(exception.Error);
        }

        if (saved is null)
        {
            _settings.Add(settings);
        }

        _audit.Record(access!.User.Id, "ops.claims.settings_changed", nameof(Vixly.Operations.Domain.Settings.OperationsTenantSettings), settings.Id, before: before,
            after: new { limit = settings.ClaimApprovalLimit, days = new[] { settings.ClaimLossDays, settings.ClaimDamageDays, settings.ClaimShortageDays, settings.ClaimDelayDays }, portal = settings.ClaimsOnPortal });
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? SaveOperationsClaimSettingsResponse.Success()
            : SaveOperationsClaimSettingsResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
