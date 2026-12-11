using Vixly.Operations.Application.Collections;

namespace Vixly.Operations.Application.UseCases.Collections.GetOperationsDoorPickupForm;

// =========================================================
// FILE: GetOperationsDoorPickupFormRequest.cs
//
// PURPOSE:
// Staff book a door pickup for a customer who calls: the customer, the area of the address, its dates and the customer’s shipments.
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Customer: the customer’s number, email or id
// =========================================================
public sealed class GetOperationsDoorPickupFormRequest
{
    public string? Customer { get; init; }

    public string? PostalCode { get; init; }

    public string? City { get; init; }
}
