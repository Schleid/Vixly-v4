using Vixly.Operations.Application.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.GetOperationsDoorPickupForm;

// =========================================================
// FILE: GetOperationsDoorPickupFormResponse.cs
//
// PURPOSE:
// The result of: staff book a door pickup for a customer who calls: the customer, the area of the address, its dates and the customer’s shipments.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsDoorPickupFormResponse
{
    private GetOperationsDoorPickupFormResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public Guid CustomerId { get; private init; }

    public string CustomerName { get; private init; } = string.Empty;

    public OperationsCollectionOptions Options { get; private init; } = null!;

    public string Line1 { get; private init; } = string.Empty;

    public string City { get; private init; } = string.Empty;

    public string? PostalCode { get; private init; }

    public string CountryCode { get; private init; } = string.Empty;

    public string Phone { get; private init; } = string.Empty;

    public static GetOperationsDoorPickupFormResponse Success(Guid customerId, string customerName, OperationsCollectionOptions options, string line1, string city, string? postalCode, string countryCode, string phone)
    {
        return new GetOperationsDoorPickupFormResponse { Succeeded = true, CustomerId = customerId, CustomerName = customerName, Options = options, Line1 = line1, City = city, PostalCode = postalCode, CountryCode = countryCode, Phone = phone };
    }

    public static GetOperationsDoorPickupFormResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsDoorPickupFormResponse { Error = error };
    }
}
