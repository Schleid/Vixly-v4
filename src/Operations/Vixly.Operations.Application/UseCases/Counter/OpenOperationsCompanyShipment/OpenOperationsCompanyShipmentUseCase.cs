using Vixly.Operations.Application.Counter;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Counter.OpenOperationsCompanyShipment;

// =========================================================
// FILE: OpenOperationsCompanyShipmentUseCase.cs
//
// PURPOSE:
// Open the company's own account for a company shipment, made when the company has none (owner, 2026-11-05, C-1 to C-3).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - ops.counter.serve and ops.company_shipments.send at a counter
// - One account per company (OperationsCompanyAccounts); two at once make one (a unique index), the second reads it
// - Owner, 2026-11-08: the counter opens it by the company phone; this is the same step for the training story
// =========================================================
public sealed class OpenOperationsCompanyShipmentUseCase
{
    private readonly OperationsCounterDesk _desk;

    private readonly IOperationsCustomerRepository _customers;

    private readonly OperationsCompanyAccounts _accounts;

    private readonly IOperationsUnitOfWork _unitOfWork;

    public OpenOperationsCompanyShipmentUseCase(
        OperationsCounterDesk desk,
        IOperationsCustomerRepository customers,
        OperationsCompanyAccounts accounts,
        IOperationsUnitOfWork unitOfWork)
    {
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<OpenOperationsCompanyShipmentResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        OpenOperationsCompanyShipmentRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, IReadOnlyList<OperationsWarehouse> counters, Error? refused) = await _desk.OpenAsync(context, cancellationToken);

        if (refused is not null)
        {
            return OpenOperationsCompanyShipmentResponse.Failure(refused);
        }

        if (!counters.Any(counter => counter.IsOrigin && access!.CoversWarehouse(OperationsPermissions.CompanyShipmentsSend, counter.Id, counter.BranchId)))
        {
            return OpenOperationsCompanyShipmentResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        if (await _customers.FindCompanyAccountAsync(cancellationToken) is { } account)
        {
            return OpenOperationsCompanyShipmentResponse.Success(account.Id);
        }

        Guid made;

        try
        {
            made = (await _accounts.EnsureAsync(context.RequiredTenantId, null, null, access!.User.Id, cancellationToken)).Id;
        }
        catch (DomainException exception)
        {
            return OpenOperationsCompanyShipmentResponse.Failure(exception.Error);
        }

        if (await _unitOfWork.SaveChangesAsync(cancellationToken))
        {
            return OpenOperationsCompanyShipmentResponse.Success(made);
        }

        _unitOfWork.DiscardChanges();
        return await _customers.FindCompanyAccountAsync(cancellationToken) is { } first
            ? OpenOperationsCompanyShipmentResponse.Success(first.Id)
            : OpenOperationsCompanyShipmentResponse.Failure(Vixly.Operations.Domain.Common.OperationsCommonErrors.ConcurrencyConflict);
    }
}
