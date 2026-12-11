using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Company;
using Vixly.Operations.Application.Devices;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Common;

namespace Vixly.Operations.Application.UseCases.Devices.WithdrawOperationsDeviceRelease;

// =========================================================
// FILE: WithdrawOperationsDeviceReleaseUseCase.cs
//
// PURPOSE:
// The company takes back a licence release it asked for, before Control decides (owner, 2026-11-19, P-6).
//
// RESPONSIBILITIES:
// - Check the role or permission, then a fresh second-factor code, then ask Platform
//
// IMPORTANT NOTES:
// - Same permission as asking for the release; Platform checks the device is still waiting
// =========================================================
public sealed class WithdrawOperationsDeviceReleaseUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsActors _actors;

    private readonly OperationsStepUp _stepUp;

    private readonly IOperationsDeviceClient _client;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public WithdrawOperationsDeviceReleaseUseCase(
        OperationsAccess access,
        OperationsActors actors,
        OperationsStepUp stepUp,
        IOperationsDeviceClient client,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _actors = actors ?? throw new ArgumentNullException(nameof(actors));
        _stepUp = stepUp ?? throw new ArgumentNullException(nameof(stepUp));
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<WithdrawOperationsDeviceReleaseResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        WithdrawOperationsDeviceReleaseRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return WithdrawOperationsDeviceReleaseResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        if (!access.HasTenantWide(Vixly.Operations.Domain.Access.OperationsPermissions.DevicesRelease))
        {
            return WithdrawOperationsDeviceReleaseResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (await _stepUp.CheckAsync(access.User, request.Code, cancellationToken) is { } stepUpRefused)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return WithdrawOperationsDeviceReleaseResponse.Failure(stepUpRefused);
        }

        OperationsPlatformCall<bool> call = await _client.WithdrawReleaseAsync(_actors.For(context, access.User, stepUp: true), request.DeviceId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (!call.Succeeded)
        {
            return WithdrawOperationsDeviceReleaseResponse.Failure(call.Error!);
        }

        _audit.Record(access.User.Id, "ops.devices.release_withdrawn", "Device", request.DeviceId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return WithdrawOperationsDeviceReleaseResponse.Success();
    }
}
