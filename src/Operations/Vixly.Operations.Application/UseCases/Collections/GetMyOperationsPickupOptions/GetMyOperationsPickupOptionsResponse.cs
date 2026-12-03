using Vixly.Operations.Application.Collections;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Collections.GetMyOperationsPickupOptions;

// =========================================================
// FILE: GetMyOperationsPickupOptionsResponse.cs
//
// PURPOSE:
// The result of: the customer’s door pickup form: the area of an address, its dates and the customer’s shipments that can be picked up.
//
// RESPONSIBILITIES:
// - Carry the outcome
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetMyOperationsPickupOptionsResponse
{
    private GetMyOperationsPickupOptionsResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsCollectionOptions Options { get; private init; } = null!;

    public string Line1 { get; private init; } = string.Empty;

    public string? Line2 { get; private init; }

    public string City { get; private init; } = string.Empty;

    public string? Region { get; private init; }

    public string? PostalCode { get; private init; }

    public string CountryCode { get; private init; } = string.Empty;

    public string Phone { get; private init; } = string.Empty;

    public static GetMyOperationsPickupOptionsResponse Success(OperationsCollectionOptions options, string line1, string? line2, string city, string? region, string? postalCode, string countryCode, string phone)
    {
        return new GetMyOperationsPickupOptionsResponse { Succeeded = true, Options = options, Line1 = line1, Line2 = line2, City = city, Region = region, PostalCode = postalCode, CountryCode = countryCode, Phone = phone };
    }

    public static GetMyOperationsPickupOptionsResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetMyOperationsPickupOptionsResponse { Error = error };
    }
}
