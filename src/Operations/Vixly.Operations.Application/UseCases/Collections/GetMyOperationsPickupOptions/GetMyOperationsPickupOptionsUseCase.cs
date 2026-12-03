using Vixly.Operations.Application.Collections;
using Vixly.Operations.Application.Customers;
using Vixly.Operations.Application.Audit;
using Vixly.Operations.Application.Ports;
using Vixly.Operations.Application.Security;
using Vixly.Operations.Domain.Access;
using Vixly.Operations.Domain.Collections;
using Vixly.Operations.Domain.Common;
using Vixly.Operations.Domain.Customers;
using Vixly.Shared.Kernel.Domain;
using Vixly.Shared.Kernel.Errors;
using Vixly.Shared.Kernel.ValueObjects;

namespace Vixly.Operations.Application.UseCases.Collections.GetMyOperationsPickupOptions;

// =========================================================
// FILE: GetMyOperationsPickupOptionsUseCase.cs
//
// PURPOSE:
// The customer’s door pickup form: the area of an address, its dates and the customer’s shipments that can be picked up.
//
// RESPONSIBILITIES:
// - Check who asks and that door pickup is offered, then do the work
//
// IMPORTANT NOTES:
// - Customer: the signed-in customer only (S-3); a request of another customer is not found
// - Door pickup must be in the plan and offered by the company
// =========================================================
public sealed class GetMyOperationsPickupOptionsUseCase
{
    private readonly OperationsCustomerAccounts _accounts;

    private readonly OperationsCollectionBooking _booking;

    public GetMyOperationsPickupOptionsUseCase(
        OperationsCustomerAccounts accounts,
        OperationsCollectionBooking booking)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
        _booking = booking ?? throw new ArgumentNullException(nameof(booking));
    }

    public async Task<GetMyOperationsPickupOptionsResponse> ExecuteAsync(OperationsAuthorizationContext context, GetMyOperationsPickupOptionsRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        if (await _accounts.SignedInAsync(request.SessionToken, cancellationToken) is not { } signedIn)
        {
            return GetMyOperationsPickupOptionsResponse.Failure(OperationsCustomerAuthErrors.SessionRequired);
        }

        if (await _booking.RefusedAsync(context.RequiredTenantId, cancellationToken) is { } refused)
        {
            return GetMyOperationsPickupOptionsResponse.Failure(refused);
        }

        Vixly.Operations.Domain.Locations.OperationsPostalAddress? home = signedIn.Customer.HomeAddress;
        string? postal = request.PostalCode ?? home?.PostalCode;
        string? city = request.PostalCode is null && request.City is null ? home?.City : request.City;
        OperationsCollectionOptions options = await _booking.OptionsAsync(signedIn.Customer, postal, city, cancellationToken);
        return GetMyOperationsPickupOptionsResponse.Success(options, home?.Line1 ?? string.Empty, home?.Line2, home?.City ?? string.Empty, home?.Region, postal, home?.CountryCode ?? string.Empty,
            signedIn.Customer.Phone);
    }
}
