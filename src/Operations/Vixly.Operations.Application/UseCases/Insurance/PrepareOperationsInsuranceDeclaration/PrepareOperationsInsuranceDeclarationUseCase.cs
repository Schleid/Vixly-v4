using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Insurance;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Insurance;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.Insurance.PrepareOperationsInsuranceDeclaration;

// =========================================================
// FILE: PrepareOperationsInsuranceDeclarationUseCase.cs
//
// PURPOSE:
// Prepare the declaration to the insurer of a policy for the period that ended last (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Whoever manages insurance; the policy covers customer shipments and asks for monthly or quarterly declarations
// - The period: the last month or quarter that ended, in the company's days; one declaration per policy and period
// - Every live certificate of a shipment booked before the period ended and never declared goes on it; an empty declaration is kept too (nothing to declare)
// =========================================================
public sealed class PrepareOperationsInsuranceDeclarationUseCase
{
    private readonly OperationsAccess _access;

    private readonly IOperationsInsuranceRepository _insurance;

    private readonly IOperationsSettingsRepository _settings;

    private readonly OperationsDeclarations _declarations;

    private readonly OperationsAuditTrail _audit;

    private readonly IOperationsUnitOfWork _unitOfWork;

    private readonly TimeProvider _timeProvider;

    public PrepareOperationsInsuranceDeclarationUseCase(
        OperationsAccess access,
        IOperationsInsuranceRepository insurance,
        IOperationsSettingsRepository settings,
        OperationsDeclarations declarations,
        OperationsAuditTrail audit,
        IOperationsUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _insurance = insurance ?? throw new ArgumentNullException(nameof(insurance));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _declarations = declarations ?? throw new ArgumentNullException(nameof(declarations));
        _audit = audit ?? throw new ArgumentNullException(nameof(audit));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<PrepareOperationsInsuranceDeclarationResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        PrepareOperationsInsuranceDeclarationRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        (OperationsAccessView? access, Vixly.Shared.Kernel.Errors.Error? refused) = await _access.RequireAsync(context, OperationsPermissions.InsuranceManage, false, cancellationToken);

        if (refused is not null)
        {
            return PrepareOperationsInsuranceDeclarationResponse.Failure(refused);
        }

        if (await _insurance.GetPolicyAsync(request.PolicyId, cancellationToken) is not { } policy)
        {
            return PrepareOperationsInsuranceDeclarationResponse.Failure(OperationsInsuranceErrors.NotFound);
        }

        DateTimeOffset utcNow = _timeProvider.GetUtcNow();
        string? zone = (await _settings.FindAsync(cancellationToken))?.TimeZone;
        DateOnly today = Vixly.Operations.Domain.Locations.OperationsTimeZones.Today(utcNow, zone);

        if (OperationsInsuranceDeclaration.LastPeriod(policy.Declarations, today) is not { } period)
        {
            return PrepareOperationsInsuranceDeclarationResponse.Failure(OperationsInsuranceErrors.DeclarationNotDue);
        }

        if ((await _insurance.ListDeclarationsAsync(policy.Id, cancellationToken)).Any(item => item.PeriodFrom == period.From))
        {
            return PrepareOperationsInsuranceDeclarationResponse.Failure(OperationsInsuranceErrors.DeclarationExists);
        }

        OperationsInsuranceDeclaration declaration;

        try
        {
            IReadOnlyList<OperationsInsuranceCertificate> certificates = await _declarations.ToDeclareAsync(policy.Id,
                Vixly.Operations.Domain.Locations.OperationsTimeZones.StartOfDay(period.To.AddDays(1), zone), utcNow, cancellationToken);
            declaration = OperationsInsuranceDeclaration.Prepare(context.RequiredTenantId, policy, period.From, period.To, certificates, access!.User.Id, today, utcNow);
        }
        catch (DomainException exception)
        {
            return PrepareOperationsInsuranceDeclarationResponse.Failure(exception.Error);
        }

        _insurance.Add(declaration);
        _audit.Record(access.User.Id, "ops.insurance.declaration_prepared", nameof(OperationsInsuranceDeclaration), declaration.Id,
            after: new { policy = policy.Id, from = declaration.PeriodFrom, to = declaration.PeriodTo, count = declaration.Count });

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return PrepareOperationsInsuranceDeclarationResponse.Success(declaration.Id);
        }

        // Two at once: the other one prepared it.
        _unitOfWork.DiscardChanges();
        return PrepareOperationsInsuranceDeclarationResponse.Failure(OperationsInsuranceErrors.DeclarationExists);
    }
}
