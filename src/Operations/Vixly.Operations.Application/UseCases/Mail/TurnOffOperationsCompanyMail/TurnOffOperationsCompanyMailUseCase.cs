using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Mail;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Mail.TurnOffOperationsCompanyMail;

// =========================================================
// FILE: TurnOffOperationsCompanyMailUseCase.cs
//
// PURPOSE:
// Stops using the company's own mail server: its emails go through Vixly's server again, held ones included (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs ops.settings.edit and a fresh second factor
// - The settings are kept (turned off), so turning it back on needs only a test
// =========================================================
public sealed class TurnOffOperationsCompanyMailUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsCompanyMailRepository _mail;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public TurnOffOperationsCompanyMailUseCase(OperationsAccess access, IOperationsCompanyMailRepository mail, OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _mail = mail ?? throw new ArgumentNullException(nameof(mail));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<TurnOffOperationsCompanyMailResponse> ExecuteAsync(OperationsAuthorizationContext context, TurnOffOperationsCompanyMailRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.SettingsEdit, true, cancellationToken);

        if (refused is not null)
        {
            return TurnOffOperationsCompanyMailResponse.Failure(refused);
        }

        if (await _mail.GetAsync(cancellationToken) is not { } settings || settings.State == OperationsCompanyMailState.Off)
        {
            return TurnOffOperationsCompanyMailResponse.Failure(OperationsCompanyMailErrors.NotSet);
        }

        string before = settings.State.ToString();
        settings.TurnOff(access!.User.Id, _timeProvider.GetUtcNow());
        _audit.Record(access.User.Id, "ops.company_mail.turned_off", nameof(OperationsCompanyMail), settings.Id, before: new { state = before },
            after: new { state = settings.State.ToString() });
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? TurnOffOperationsCompanyMailResponse.Success()
            : TurnOffOperationsCompanyMailResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
