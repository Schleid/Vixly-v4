using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Mail;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Mail.SaveOperationsCompanyMail;

// =========================================================
// FILE: SaveOperationsCompanyMailUseCase.cs
//
// PURPOSE:
// Saves the company's own mail server; its emails keep using Vixly's server until a test passes (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs ops.settings.edit and a fresh second factor
// - The password is kept protected with the server's key, bound to the company; never logged, never shown again
// - Any change goes back to Testing until a test passes
// =========================================================
public sealed class SaveOperationsCompanyMailUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsCompanyMailRepository _mail;

    private readonly IOperationsSecretProtector _protector;

    private readonly IOperationsMailPolicy _policy;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public SaveOperationsCompanyMailUseCase(OperationsAccess access, IOperationsCompanyMailRepository mail, IOperationsSecretProtector protector, IOperationsMailPolicy policy,
        OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _mail = mail ?? throw new ArgumentNullException(nameof(mail));
        _protector = protector ?? throw new ArgumentNullException(nameof(protector));
        _policy = policy ?? throw new ArgumentNullException(nameof(policy));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<SaveOperationsCompanyMailResponse> ExecuteAsync(OperationsAuthorizationContext context, SaveOperationsCompanyMailRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        // Who the company's emails come from changes only after a fresh second factor.
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.SettingsEdit, true, cancellationToken);

        if (refused is not null)
        {
            return SaveOperationsCompanyMailResponse.Failure(refused);
        }

        string password = request.Password ?? string.Empty;

        if (password.Length > OperationsCompanyMailLimits.PasswordMaxLength)
        {
            return SaveOperationsCompanyMailResponse.Failure(OperationsCompanyMailErrors.ServerInvalid);
        }

        string? protectedPassword = password.Length == 0 ? null
            : _protector.Protect(password, OperationsSecretPurposes.ForTenant(OperationsSecretPurposes.MailPassword, context.RequiredTenantId));
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        OperationsCompanyMail? settings = await _mail.GetAsync(cancellationToken);
        object? before = settings is null ? null
            : new { from = settings.FromAddress, server = settings.Host, settings.Port, tls = settings.UseTls, user = settings.UserName, state = settings.State.ToString() };

        try
        {
            if (settings is null)
            {
                settings = OperationsCompanyMail.Create(context.RequiredTenantId, request.FromAddress ?? string.Empty, request.FromName, request.ReplyTo, request.Host ?? string.Empty,
                    request.Port, request.UseTls, request.UserName ?? string.Empty, protectedPassword ?? string.Empty, _policy.RefusedSenderDomains, access!.User.Id, utcNow);
                _mail.Add(settings);
            }
            else
            {
                settings.Change(request.FromAddress ?? string.Empty, request.FromName, request.ReplyTo, request.Host ?? string.Empty, request.Port, request.UseTls,
                    request.UserName ?? string.Empty, protectedPassword, _policy.RefusedSenderDomains, access!.User.Id, utcNow);
            }
        }
        catch (DomainException exception)
        {
            _unitOfWork.DiscardChanges();
            return SaveOperationsCompanyMailResponse.Failure(exception.Error);
        }

        // Never the password: the sender, the server, and whether a new password was given.
        _audit.Record(access!.User.Id, "ops.company_mail.saved", nameof(OperationsCompanyMail), settings.Id, before: before,
            after: new { from = settings.FromAddress, server = settings.Host, settings.Port, tls = settings.UseTls, user = settings.UserName, newPassword = protectedPassword is not null,
                state = settings.State.ToString() });
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? SaveOperationsCompanyMailResponse.Success()
            : SaveOperationsCompanyMailResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
