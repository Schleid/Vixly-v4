using Vixly.Operations.Application.Claims;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Claims;
using Vixly.Operations.Domain.Customers;
using Vixly.Shared.Kernel.Domain;

namespace Vixly.Operations.Application.UseCases.Claims.PrepareMyOperationsClaim;

// =========================================================
// FILE: PrepareMyOperationsClaimUseCase.cs
//
// PURPOSE:
// The form to open a claim on one of the customer's shipments: the shipment and its parcels (Claims step 3 (design approved by the owner, 2026-10-19; portal opening and emails agreed 2026-11-08)).
//
// RESPONSIBILITIES:
// - Run the rule and return a response; never throw for an expected refusal
//
// IMPORTANT NOTES:
// - Only the customer's own booked shipment; another one answers "not found" (S-3)
// - Refused when the company has not opened claims on the portal
// =========================================================
public sealed class PrepareMyOperationsClaimUseCase
{
    private readonly OperationsMyClaims _my;

    private readonly IOperationsReceivingRepository _receiving;

    public PrepareMyOperationsClaimUseCase(
        OperationsMyClaims my,
        IOperationsReceivingRepository receiving)
    {
        _my = my ?? throw new ArgumentNullException(nameof(my));
        _receiving = receiving ?? throw new ArgumentNullException(nameof(receiving));
    }

    public async Task<PrepareMyOperationsClaimResponse> ExecuteAsync(
        OperationsAuthorizationContext context,
        PrepareMyOperationsClaimRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);

        if (await _my.CustomerAsync(request.SessionToken, cancellationToken) is not { } customer)
        {
            return PrepareMyOperationsClaimResponse.Failure(Vixly.Operations.Application.Customers.OperationsCustomerAuthErrors.SessionRequired);
        }

        if (!await _my.MayOpenAsync(context.RequiredTenantId, cancellationToken))
        {
            return PrepareMyOperationsClaimResponse.Failure(OperationsClaimErrors.PortalClosed);
        }

        return await _receiving.GetShipmentAsync(request.ShipmentId, cancellationToken) is { IsBooked: true } shipment && shipment.CustomerId == customer.Id
            ? PrepareMyOperationsClaimResponse.Success(shipment, await _receiving.ListShipmentParcelsAsync(shipment.Id, cancellationToken))
            : PrepareMyOperationsClaimResponse.Failure(OperationsClaimErrors.ShipmentNotFound);
    }
}
