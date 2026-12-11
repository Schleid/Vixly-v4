using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Mail;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Mail.TestOperationsCompanyMail;

// =========================================================
// FILE: TestOperationsCompanyMailUseCase.cs
//
// PURPOSE:
// Sends a test email through the company's own mail server to the person asking; when it goes, the company's emails use that server (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Needs ops.settings.edit; the test goes to the person's own email
// - A test that fails leaves a server being tested as it is; a server in use is marked failing (its emails wait)
// =========================================================
public sealed class TestOperationsCompanyMailUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsCompanyMailRepository _mail;

    private readonly IOperationsCompanyMailServer _server;

    private readonly IOperationsBrandRepository _brands;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public TestOperationsCompanyMailUseCase(OperationsAccess access, IOperationsCompanyMailRepository mail, IOperationsCompanyMailServer server, IOperationsBrandRepository brands,
        OperationsAuditTrail audit, IOperationsUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _mail = mail ?? throw new ArgumentNullException(nameof(mail));
        _server = server ?? throw new ArgumentNullException(nameof(server));
        _brands = brands ?? throw new ArgumentNullException(nameof(brands));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<TestOperationsCompanyMailResponse> ExecuteAsync(OperationsAuthorizationContext context, TestOperationsCompanyMailRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? refused) = await _access.RequireAsync(context, OperationsPermissions.SettingsEdit, false, cancellationToken);

        if (refused is not null)
        {
            return TestOperationsCompanyMailResponse.Failure(refused);
        }

        if (await _mail.GetAsync(cancellationToken) is not { } settings || settings.State == OperationsCompanyMailState.Off)
        {
            return TestOperationsCompanyMailResponse.Failure(OperationsCompanyMailErrors.NotSet);
        }

        string company = (await _brands.FindDisplayNameAsync(cancellationToken)) ?? string.Empty;
        string? failure = await _server.TestAsync(settings, access!.User.Email.Value, access.User.FullName, company, access.User.PreferredLanguage, cancellationToken);
        DateTimeOffset utcNow = _timeProvider.GetUtcNow();

        if (failure is null)
        {
            settings.TestPassed(utcNow);
        }
        else if (settings.State == OperationsCompanyMailState.On)
        {
            settings.Failed(failure, utcNow);
        }

        _audit.Record(access.User.Id, failure is null ? "ops.company_mail.test_passed" : "ops.company_mail.test_failed", nameof(OperationsCompanyMail), settings.Id,
            after: new { server = settings.Host, state = settings.State.ToString() });

        if (!await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return TestOperationsCompanyMailResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
        }

        return failure is null ? TestOperationsCompanyMailResponse.Success() : TestOperationsCompanyMailResponse.Refused(failure);
    }
}
