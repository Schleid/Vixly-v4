using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Insurance;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Insurance;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.Insurance.MarkOperationsInsuranceDeclarationSent;

// =========================================================
// FILE: MarkOperationsInsuranceDeclarationSentUseCase.cs
//
// PURPOSE:
// Record that a declaration was sent to the insurer (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Whoever manages insurance; once only
// =========================================================
public sealed class MarkOperationsInsuranceDeclarationSentUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsInsuranceRepository _insurance;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public MarkOperationsInsuranceDeclarationSentUseCase(
        OperationsAccess access,
        IOperationsInsuranceRepository insurance,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _insurance = insurance ?? throw new ArgumentNullException(nameof(insurance));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<MarkOperationsInsuranceDeclarationSentResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        MarkOperationsInsuranceDeclarationSentRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? access, Vixly.Shared.Kernel.Errors.Error? refused) = await _access.RequireAsync(context, OperationsPermissions.InsuranceManage, false, cancellationToken);

        if (refused is not null)
        {
            return MarkOperationsInsuranceDeclarationSentResponse.Failure(refused);
        }

        if (await _insurance.GetDeclarationAsync(request.DeclarationId, cancellationToken) is not { } declaration)
        {
            return MarkOperationsInsuranceDeclarationSentResponse.Failure(OperationsInsuranceErrors.NotFound);
        }

        try
        {
            declaration.MarkSent(access!.User.Id, _timeProvider.GetUtcNow());
        }
        catch (DomainException exception)
        {
            return MarkOperationsInsuranceDeclarationSentResponse.Failure(exception.Error);
        }

        _audit.Record(access.User.Id, "ops.insurance.declaration_sent", nameof(OperationsInsuranceDeclaration), declaration.Id, after: new { sent = declaration.SentUtc });
        return await _unitOfWork.SaveChangesAsync(cancellationToken)
            ? MarkOperationsInsuranceDeclarationSentResponse.Success()
            : MarkOperationsInsuranceDeclarationSentResponse.Failure(OperationsCommonErrors.ConcurrencyConflict);
    }
}
