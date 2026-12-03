using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Claims;
using Vixly.Operations.Application.Identity;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Locations;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.ListOperationsClaims;

// =========================================================
// FILE: ListOperationsClaimsUseCase.cs
//
// PURPOSE:
// The claims at the warehouses where the person handles claims, by step (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Open (every step before settled), decided, settled, closed or all; the earliest deadline first
// - The customer's code only (staff look the customer up with it)
// =========================================================
public sealed class ListOperationsClaimsUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsClaimDesk _desk;

    private readonly IOperationsClaimRepository _claims;

    private readonly IOperationsCustomerRepository _customers;

    private readonly IOperationsSettingsRepository _settings;

    public ListOperationsClaimsUseCase(OperationsAccess access, OperationsClaimDesk desk, IOperationsClaimRepository claims, IOperationsCustomerRepository customers, IOperationsSettingsRepository settings)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _desk = desk ?? throw new ArgumentNullException(nameof(desk));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public async Task<ListOperationsClaimsResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        ListOperationsClaimsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _access.LoadAsync(context, cancellationToken) is not { } access)
        {
            return ListOperationsClaimsResponse.Failure(OperationsAccessErrors.SignInRequired);
        }

        IReadOnlyList<OperationsWarehouse> warehouses = await _desk.WarehousesAsync(access, cancellationToken);

        if (warehouses.Count == 0)
        {
            return ListOperationsClaimsResponse.Failure(OperationsAccessErrors.PermissionRequired);
        }

        string group = OperationsClaimFilter.Groups.Contains(request.Group ?? string.Empty) ? request.Group! : OperationsClaimFilter.Open;
        Guid? warehouse = warehouses.Any(item => item.Id == request.WarehouseId) ? request.WarehouseId : null;
        (IReadOnlyList<OperationsClaim> items, int total) = await _claims.ListAsync(warehouses.Select(item => item.Id).ToList(), new OperationsClaimFilter(group, warehouse, null),
            Math.Max(request.Page, 1), OperationsClaimLimits.PageSize, cancellationToken);
        List<Guid> ids = items.Where(item => item.CustomerId is not null).Select(item => item.CustomerId!.Value).Distinct().ToList();
        Dictionary<Guid, string> customers = (await _customers.ListByIdsAsync(ids, cancellationToken)).ToDictionary(item => item.Id, item => item.Code ?? string.Empty);
        return ListOperationsClaimsResponse.Success(items, total, warehouses, customers, (await _settings.FindAsync(cancellationToken))?.ClaimApprovalLimit,
            access.HasTenantWide(OperationsPermissions.ClaimsApprove));
    }
}
