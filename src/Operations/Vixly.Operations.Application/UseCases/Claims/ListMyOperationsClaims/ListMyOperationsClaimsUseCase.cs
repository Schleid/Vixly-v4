using Vixly.Operations.Application.Claims;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Customers;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.Claims.ListMyOperationsClaims;

// =========================================================
// FILE: ListMyOperationsClaimsUseCase.cs
//
// PURPOSE:
// The customer's claims on the portal, the newest first (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Another customer's claims are never listed (S-3)
// - MayOpen: whether the company lets customers open claims on the portal
// =========================================================
public sealed class ListMyOperationsClaimsUseCase
{
    private readonly OperationsMyClaims _my;

    private readonly IOperationsClaimRepository _claims;

    private readonly IOperationsReceivingRepository _receiving;

    public ListMyOperationsClaimsUseCase(
        OperationsMyClaims my,
        IOperationsClaimRepository claims,
        IOperationsReceivingRepository receiving)
    {
        _my = my ?? throw new ArgumentNullException(nameof(my));
        _claims = claims ?? throw new ArgumentNullException(nameof(claims));
        _receiving = receiving ?? throw new ArgumentNullException(nameof(receiving));
    }

    public async Task<ListMyOperationsClaimsResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        ListMyOperationsClaimsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _my.CustomerAsync(request.SessionToken, cancellationToken) is not { } customer)
        {
            return ListMyOperationsClaimsResponse.Failure(Vixly.Operations.Application.Customers.OperationsCustomerAuthErrors.SessionRequired);
        }

        IReadOnlyList<OperationsClaim> claims = await _claims.ListForCustomerAsync(customer.Id, OperationsMyClaims.MaxListed, cancellationToken);
        IReadOnlyDictionary<Guid, string> numbers = claims.Count == 0
            ? new Dictionary<Guid, string>()
            : await _receiving.ShipmentNumbersAsync(claims.Select(claim => claim.ShipmentId).Distinct().ToList(), cancellationToken);
        return ListMyOperationsClaimsResponse.Success(claims, await _my.MayOpenAsync(context.RequiredTenantId, cancellationToken), numbers);
    }
}
