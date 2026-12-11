using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Settings;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Delivery.SaveOperationsDriverNearbySettings;

// =========================================================
// FILE: SaveOperationsDriverNearbySettingsUseCase.cs
//
// PURPOSE:
// Save the "driver is N minutes away" notice under Settings → Delivery (driver and customer apps design 2026-12-10, A-13, A-14).
//
// RESPONSIBILITIES:
// - On or off, the minutes, and email, text or both; audited
//
// IMPORTANT NOTES:
// - ops.settings.edit
// - Text and both turn on the text notice DriverNearby (Settings → Text messages shows the same choice)
// =========================================================
public sealed class SaveOperationsDriverNearbySettingsUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public SaveOperationsDriverNearbySettingsUseCase(OperationsAccess access, IOperationsSettingsRepository settings, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<SaveOperationsDriverNearbySettingsResponse> ExecuteAsync(OperationsAuthorizationContext context, SaveOperationsDriverNearbySettingsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.SettingsEdit, false, cancellationToken);

        if (refused is not null)
        {
            return SaveOperationsDriverNearbySettingsResponse.Failure(refused);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        OperationsTenantSettings? settings = await _settings.FindAsync(cancellationToken);

        if (settings is null)
        {
            settings = OperationsTenantSettings.CreateDefault(context.RequiredTenantId, utcNow);
            _settings.Add(settings);
        }

        object before = new { on = settings.DriverNearby, minutes = settings.DriverNearbyMinutes, channel = settings.DriverNearbyChannel.ToString() };

        try
        {
            settings.ChangeDriverNearby(request.On, request.Minutes, request.Channel, utcNow);
        }
        catch (DomainException exception)
        {
            _unitOfWork.DiscardChanges();
            return SaveOperationsDriverNearbySettingsResponse.Failure(exception.Error);
        }

        _audit.Record(access!.User.Id, "ops.delivery.nearby_saved", nameof(OperationsTenantSettings), settings.Id, before: before,
            after: new { on = settings.DriverNearby, minutes = settings.DriverNearbyMinutes, channel = settings.DriverNearbyChannel.ToString() });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return SaveOperationsDriverNearbySettingsResponse.Success();
        }

        _unitOfWork.DiscardChanges();
        return SaveOperationsDriverNearbySettingsResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
