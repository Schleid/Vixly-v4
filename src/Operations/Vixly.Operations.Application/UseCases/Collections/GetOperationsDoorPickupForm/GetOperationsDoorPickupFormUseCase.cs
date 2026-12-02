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

namespace Vixly.Operations.Application.UseCases.Collections.GetOperationsDoorPickupForm;

// =========================================================
// FILE: GetOperationsDoorPickupFormUseCase.cs
//
// PURPOSE:
// Staff book a door pickup for a customer who calls: the customer, the area of the address, its dates and the customer’s shipments.
//
// RESPONSIBILITIES:
// - Check who asks and that door pickup is offered, then do the work
//
// IMPORTANT NOTES:
// - Staff: ops.door_pickups.manage
// - Door pickup must be in the plan and offered by the company
// =========================================================
public sealed class GetOperationsDoorPickupFormUseCase
{
    private readonly OperationsAccess _access;

    private readonly OperationsCollectionBooking _booking;

    private readonly IOperationsCustomerRepository _customers;

    public GetOperationsDoorPickupFormUseCase(
        OperationsAccess access,
        OperationsCollectionBooking booking,
        IOperationsCustomerRepository customers)
    {
        _access = access ?? throw new ArgumentNullException(nameof(access));
        _booking = booking ?? throw new ArgumentNullException(nameof(booking));
        _customers = customers ?? throw new ArgumentNullException(nameof(customers));
    }

    public async Task<GetOperationsDoorPickupFormResponse> ExecuteAsync(OperationsAuthorizationContext context, GetOperationsDoorPickupFormRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        (OperationsAccessView? access, Error? denied) = await _access.RequireAsync(context, OperationsPermissions.DoorPickupsManage, false, cancellationToken);

        if (denied is not null)
        {
            return GetOperationsDoorPickupFormResponse.Failure(denied);
        }

        if (await _booking.RefusedAsync(context.RequiredTenantId, cancellationToken) is { } refused)
        {
            return GetOperationsDoorPickupFormResponse.Failure(refused);
        }

        OperationsCustomer? customer = await FindAsync(request.Customer, cancellationToken);

        if (customer is null)
        {
            return GetOperationsDoorPickupFormResponse.Failure(OperationsCommonErrors.NotFound);
        }

        Vixly.Operations.Domain.Locations.OperationsPostalAddress? home = customer.HomeAddress;
        string? postal = request.PostalCode ?? home?.PostalCode;
        string? city = request.PostalCode is null && request.City is null ? home?.City : request.City;
        return GetOperationsDoorPickupFormResponse.Success(customer.Id, customer.FullName, await _booking.OptionsAsync(customer, postal, city, cancellationToken), home?.Line1 ?? string.Empty,
            home?.City ?? string.Empty, postal, home?.CountryCode ?? string.Empty, customer.Phone);
    }

    // By the customer's number, or by email.
    private async Task<OperationsCustomer?> FindAsync(string? typed, CancellationToken cancellationToken)
    {
        string text = typed?.Trim() ?? string.Empty;

        if (text.Length == 0)
        {
            return null;
        }

        if (Guid.TryParse(text, out Guid id))
        {
            return await _customers.GetAsync(id, cancellationToken);
        }

        return text.Contains('@', StringComparison.Ordinal)
            ? EmailAddress.TryCreate(text, out EmailAddress? email) ? await _customers.FindByEmailAsync(email!, cancellationToken) : null
            : await _customers.FindByCodeAsync(text.ToUpperInvariant(), cancellationToken);
    }
}
