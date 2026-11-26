using Vixly.Operations.Application.Claims;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Customers;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.Claims.GetMyOperationsClaim;

// =========================================================
// FILE: GetMyOperationsClaimUseCase.cs
//
// PURPOSE:
// One of the customer's claims: what it claims, its step, the messages, its files and the decision (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Another customer's claim answers "not found" (S-3)
// - The caller shows only what the customer may see: messages, never internal notes; its own files; the decision once made
// =========================================================
public sealed class GetMyOperationsClaimUseCase
{
    private readonly OperationsMyClaims _my;

    private readonly IOperationsReceivingRepository _receiving;

    public GetMyOperationsClaimUseCase(
        OperationsMyClaims my,
        IOperationsReceivingRepository receiving)
    {
        _my = my ?? throw new ArgumentNullException(nameof(my));
        _receiving = receiving ?? throw new ArgumentNullException(nameof(receiving));
    }

    public async Task<GetMyOperationsClaimResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        GetMyOperationsClaimRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _my.CustomerAsync(request.SessionToken, cancellationToken) is not { } customer)
        {
            return GetMyOperationsClaimResponse.Failure(Vixly.Operations.Application.Customers.OperationsCustomerAuthErrors.SessionRequired);
        }

        if (await _my.OwnAsync(customer, request.ClaimId, cancellationToken) is not { } claim)
        {
            return GetMyOperationsClaimResponse.Failure(OperationsClaimErrors.NotFound);
        }

        IReadOnlyList<Vixly.Operations.Domain.Tracking.OperationsParcel> parcels = claim.ParcelIds.Count == 0
            ? Array.Empty<Vixly.Operations.Domain.Tracking.OperationsParcel>()
            : (await _receiving.ListShipmentParcelsAsync(claim.ShipmentId, cancellationToken)).Where(parcel => claim.ParcelIds.Contains(parcel.Id)).ToList();
        return GetMyOperationsClaimResponse.Success(claim, await _receiving.GetShipmentAsync(claim.ShipmentId, cancellationToken), parcels);
    }
}
