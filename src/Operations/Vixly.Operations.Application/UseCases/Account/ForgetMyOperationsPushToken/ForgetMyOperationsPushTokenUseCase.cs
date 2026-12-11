using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Common;

namespace Vixly.Operations.Application.UseCases.Account.ForgetMyOperationsPushToken;

// =========================================================
// FILE: ForgetMyOperationsPushTokenUseCase.cs
//
// PURPOSE:
// The driver app forgets its push token at sign-out or when it leaves the company (driver and customer apps design 2026-12-10, section 13.3).
//
// RESPONSIBILITIES:
// - Remove the token when it belongs to the person signed in; an unknown token is already forgotten
//
// IMPORTANT NOTES:
// - Any signed-in staff member, for their own phone only
// =========================================================
public sealed class ForgetMyOperationsPushTokenUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsPushTokenRepository _tokens;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public ForgetMyOperationsPushTokenUseCase(OperationsAccess access, IOperationsPushTokenRepository tokens, IOperationsUnitOfWork unitOfWork)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<ForgetMyOperationsPushTokenResponse> ExecuteAsync(OperationsAuthorizationContext context, ForgetMyOperationsPushTokenRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return ForgetMyOperationsPushTokenResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (string.IsNullOrWhiteSpace(request.Token) || await _tokens.FindAsync(request.Token.Trim(), cancellationToken) is not { } token || token.UserId != access.User.Id)
        {
            return ForgetMyOperationsPushTokenResponse.Success();
        }

        _tokens.Remove(token);
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? ForgetMyOperationsPushTokenResponse.Success()
            : ForgetMyOperationsPushTokenResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
