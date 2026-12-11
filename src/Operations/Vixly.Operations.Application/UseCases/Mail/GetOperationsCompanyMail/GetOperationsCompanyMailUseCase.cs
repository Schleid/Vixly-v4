using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Mail;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Mail.GetOperationsCompanyMail;

// =========================================================
// FILE: GetOperationsCompanyMailUseCase.cs
//
// PURPOSE:
// Shows Settings → Email: the company's own mail server, its state, the held emails and the domain's records (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs ops.settings.view; the password is never returned, only whether one is set
// - The domain's records are read each time the page opens (short timeout; unknown when the lookup fails)
// =========================================================
public sealed class GetOperationsCompanyMailUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsCompanyMailRepository _mail;

    private readonly IOperationsDomainRecords _records;

    public GetOperationsCompanyMailUseCase(OperationsAccess access, IOperationsCompanyMailRepository mail, IOperationsDomainRecords records)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _mail = mail ?? throw new ArgumentNullException(nameof(mail));
        _records = records ?? throw new ArgumentNullException(nameof(records));
    }

    public async Task<GetOperationsCompanyMailResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsCompanyMailRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.SettingsView, false, cancellationToken);

        if (refused is not null)
        {
            return GetOperationsCompanyMailResponse.Failure(refused);
        }

        OperationsCompanyMail? settings = await _mail.GetAsync(cancellationToken);
        IReadOnlyList<OperationsHeldEmailLine> dropped = (await _mail.ListDroppedAsync(20, cancellationToken))
            .Select(email => new OperationsHeldEmailLine(email.Kind, email.ToAddress, email.Subject, email.CreatedUtc, email.DoneUtc)).ToList();
        OperationsDomainRecordsAnswer? records = settings is null ? null : await _records.ReadAsync(settings.Domain, cancellationToken);
        return GetOperationsCompanyMailResponse.Success(settings, await _mail.CountHeldAsync(cancellationToken), dropped, records, access!.Has(OperationsPermissions.SettingsEdit));
    }
}
