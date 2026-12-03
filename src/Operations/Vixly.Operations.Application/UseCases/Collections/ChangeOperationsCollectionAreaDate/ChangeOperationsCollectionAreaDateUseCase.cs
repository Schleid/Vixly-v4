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

namespace Vixly.Operations.Application.UseCases.Collections.ChangeOperationsCollectionAreaDate;

// =========================================================
// FILE: ChangeOperationsCollectionAreaDateUseCase.cs
//
// PURPOSE:
// Add an extra or a blocked date to a pickup area, or take one off.
//
// RESPONSIBILITIES:
// - Check the right and the plan, then do the work
//
// IMPORTANT NOTES:
// - Door pickup is a plan feature (owner, 2026-12-02): refused while the plan leaves it out
// - Settings rights: ops.settings.view to see, ops.settings.edit to change
// =========================================================
public sealed class ChangeOperationsCollectionAreaDateUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsPlanFeatures _features;

    private readonly IOperationsCollectionAreaRepository _areas;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public ChangeOperationsCollectionAreaDateUseCase(
        OperationsAccess access,
        IOperationsPlanFeatures features,
        IOperationsCollectionAreaRepository areas,
        IOperationsSettingsRepository settings,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _features = features ?? throw new ArgumentNullException(nameof(features));
        _areas = areas ?? throw new ArgumentNullException(nameof(areas));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<ChangeOperationsCollectionAreaDateResponse> ExecuteAsync(OperationsAuthorizationContext context, ChangeOperationsCollectionAreaDateRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.SettingsEdit, false, cancellationToken);

        if (refused is not null)
        {
            return ChangeOperationsCollectionAreaDateResponse.Failure(refused);
        }

        if (!(await _features.GetAsync(context.RequiredTenantId, cancellationToken)).Includes(OperationsPlanModules.DoorPickup))
        {
            return ChangeOperationsCollectionAreaDateResponse.Failure(OperationsCommonErrors.NotInPlan);
        }

        OperationsCollectionArea? area = await _areas.GetAsync(request.AreaId, cancellationToken);

        if (area is null)
        {
            return ChangeOperationsCollectionAreaDateResponse.Failure(OperationsCollectionErrors.NotFound);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        DateOnly today = DateOnly.FromDateTime(OperationsCollectionClock.LocalNow((await _settings.FindAsync(cancellationToken))?.TimeZone, utcNow));

        try
        {
            if (request.Open is { } open)
            {
                area.SetDate(request.Date, open, today, utcNow);
            }
            else
            {
                area.RemoveDate(request.Date, utcNow);
            }
        }
        catch (DomainException exception)
        {
            _unitOfWork.DiscardChanges();
            return ChangeOperationsCollectionAreaDateResponse.Failure(exception.Error);
        }

        _audit.Record(access!.User.Id, request.Open is null ? "ops.collections.date_removed" : "ops.collections.date_set", nameof(OperationsCollectionArea), area.Id,
            arguments: new { date = request.Date.ToString("yyyy-MM-dd"), open = request.Open });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return ChangeOperationsCollectionAreaDateResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return ChangeOperationsCollectionAreaDateResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
