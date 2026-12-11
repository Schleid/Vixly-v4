using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Notifications;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Account.RegisterMyOperationsPushToken;

// =========================================================
// FILE: RegisterMyOperationsPushTokenUseCase.cs
//
// PURPOSE:
// The driver app gives its push token for the person signed in (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Keep the token for that person (a token already known moves to them); refresh when it was seen
//
// IMPORTANT NOTES:
// - ops.delivery.drive: only drivers get pushes for now
// - No audit entry: a phone's token is technical and changes on its own
// =========================================================
public sealed class RegisterMyOperationsPushTokenUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsPushTokenRepository _tokens;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public RegisterMyOperationsPushTokenUseCase(OperationsAccess access, IOperationsPushTokenRepository tokens, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<RegisterMyOperationsPushTokenResponse> ExecuteAsync(OperationsAuthorizationContext context, RegisterMyOperationsPushTokenRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.DeliveryDrive, false, cancellationToken);

        if (refused is not null)
        {
            return RegisterMyOperationsPushTokenResponse.Failure(refused);
        }

        if (!OperationsPushToken.Valid(request.Token))
        {
            return RegisterMyOperationsPushTokenResponse.Failure(OperationsCommonErrors.NotFound);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        if (await _tokens.FindAsync(request.Token!.Trim(), cancellationToken) is { } known)
        {
            known.Seen(access!.User.Id, request.Platform, utcNow);
        }
        else
        {
            _tokens.Add(OperationsPushToken.Register(context.RequiredTenantId, access!.User.Id, request.Token, request.Platform, utcNow));
        }

        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? RegisterMyOperationsPushTokenResponse.Success()
            : RegisterMyOperationsPushTokenResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
