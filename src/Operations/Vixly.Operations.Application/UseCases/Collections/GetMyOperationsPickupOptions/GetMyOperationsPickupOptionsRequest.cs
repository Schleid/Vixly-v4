using Vixly.Operations.Application.Collections;

namespace Vixly.Operations.Application.UseCases.Collections.GetMyOperationsPickupOptions;

// =========================================================
// FILE: GetMyOperationsPickupOptionsRequest.cs
//
// PURPOSE:
// The customer’s door pickup form: the area of an address, its dates and the customer’s shipments that can be picked up.
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetMyOperationsPickupOptionsRequest
{
    public string? SessionToken { get; init; }

    public string? PostalCode { get; init; }

    public string? City { get; init; }
}
