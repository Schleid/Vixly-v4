using Vixly.Platform.Application.Audit;
using Vixly.Platform.Application.CompanyData;
using Vixly.Platform.Application.Ports;
using Vixly.Platform.Application.Security;
using Vixly.Platform.Domain.CompanyData;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Platform.Application.UseCases.CompanyData.UpdatePlatformCompanyDataSettings;

// =========================================================
// FILE: UpdatePlatformCompanyDataSettingsUseCase.cs
//
// PURPOSE:
// Changes the company data settings in Control (owner, 2026-11-27).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - platform.tenants.delete, with a recent second factor; the change is in the history
// - Turn the payment rule on only once the terms that say so are in effect
// =========================================================
public sealed class UpdatePlatformCompanyDataSettingsUseCase
{
    private readonly IPlatformAuthorizationGate _gate;

    private readonly IPlatformStepUpGuard _stepUp;

    private readonly IPlatformCompanyDataSettingsRepository _settings;

    private readonly PlatformAuditTrail _audit;

    private readonly IPlatformUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public UpdatePlatformCompanyDataSettingsUseCase(IPlatformAuthorizationGate gate, IPlatformStepUpGuard stepUp, IPlatformCompanyDataSettingsRepository settings, PlatformAuditTrail audit, IPlatformUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _gate = gate ?? throw new ArgumentNullException(nameof(gate));
        _stepUp = stepUp ?? throw new ArgumentNullException(nameof(stepUp));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<UpdatePlatformCompanyDataSettingsResponse> ExecuteAsync(PlatformAuthorizationContext context, UpdatePlatformCompanyDataSettingsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        await _gate.AuthorizeAsync(context, PlatformPermissions.TenantsDelete, cancellationToken);

        if (!await _stepUp.HasRecentSecondFactorAsync(context, cancellationToken))
        {
            return UpdatePlatformCompanyDataSettingsResponse.Failure(PlatformCommonErrors.StepUpRequired);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        PlatformCompanyDataSettings? settings = await _settings.FindAsync(cancellationToken);

        if (settings is null)
        {
            settings = PlatformCompanyDataSettings.Create(utcNow);
            _settings.Add(settings);
        }

        object before = new
        {
            settings.PaymentRuleOn, settings.ExportWindowDays, settings.DeletionOn, settings.DeleteAfterDays, settings.UnpaidKeepDays, settings.CloseAfterSubscriptionEndedDays,
            settings.ReminderDays
        };

        try
        {
            settings.Update(request.PaymentRuleOn, request.ExportWindowDays, request.DeletionOn, request.DeleteAfterDays, request.UnpaidKeepDays, request.CloseAfterDays,
                request.ReminderDays, context.PlatformUserId, utcNow);
        }
        catch (DomainException exception)
        {
            _unitOfWork.DiscardChanges();
            return UpdatePlatformCompanyDataSettingsResponse.Failure(exception.Error);
        }

        _audit.Record(context.PlatformUserId, "platform.company_data.settings_updated", PlatformPermissions.TenantsDelete, nameof(PlatformCompanyDataSettings), settings.Id,
            arguments: new
            {
                before,
                after = new
                {
                    settings.PaymentRuleOn, settings.ExportWindowDays, settings.DeletionOn, settings.DeleteAfterDays, settings.UnpaidKeepDays, settings.CloseAfterSubscriptionEndedDays,
                    settings.ReminderDays
                }
            });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return UpdatePlatformCompanyDataSettingsResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return UpdatePlatformCompanyDataSettingsResponse.Failure(PlatformCommonErrors.ConcurrencyConflict);
    }
}
