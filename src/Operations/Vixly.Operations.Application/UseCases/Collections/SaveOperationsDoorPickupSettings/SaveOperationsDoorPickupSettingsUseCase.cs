using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Collections;
using Vixly.Operations.Application.Plans;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Locations;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.SaveOperationsDoorPickupSettings;

// =========================================================
// FILE: SaveOperationsDoorPickupSettingsUseCase.cs
//
// PURPOSE:
// Save Settings → Door pickup: whether the company offers it.
//
// RESPONSIBILITIES:
// - Check the right and the plan, then do the work
//
// IMPORTANT NOTES:
// - Door pickup is a plan feature (owner, 2026-12-02): refused while the plan leaves it out
// - Settings rights: ops.settings.view to see, ops.settings.edit to change
// =========================================================
public sealed class SaveOperationsDoorPickupSettingsUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsPlanFeatures _features;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public SaveOperationsDoorPickupSettingsUseCase(
        OperationsAccess access,
        IOperationsPlanFeatures features,
        IOperationsSettingsRepository settings,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _features = features ?? throw new ArgumentNullException(nameof(features));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<SaveOperationsDoorPickupSettingsResponse> ExecuteAsync(OperationsAuthorizationContext context, SaveOperationsDoorPickupSettingsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.SettingsEdit, false, cancellationToken);

        if (refused is not null)
        {
            return SaveOperationsDoorPickupSettingsResponse.Failure(refused);
        }

        if (!(await _features.GetAsync(context.RequiredTenantId, cancellationToken)).Includes(OperationsPlanModules.DoorPickup))
        {
            return SaveOperationsDoorPickupSettingsResponse.Failure(OperationsCommonErrors.NotInPlan);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        OperationsTenantSettings? settings = await _settings.FindAsync(cancellationToken);

        if (settings is null)
        {
            settings = OperationsTenantSettings.CreateDefault(context.RequiredTenantId, utcNow);
            _settings.Add(settings);
        }

        (bool before, bool cash) = (settings.DoorPickupOffered, settings.DoorPickupCashAtDoor);
        settings.ChangeDoorPickup(request.Offered, request.CashAtDoor, utcNow);
        _audit.Record(access!.User.Id, "ops.collections.settings_saved", nameof(OperationsTenantSettings), settings.Id, before: new { offered = before, cashAtDoor = cash },
            after: new { offered = request.Offered, cashAtDoor = request.CashAtDoor });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return SaveOperationsDoorPickupSettingsResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return SaveOperationsDoorPickupSettingsResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
