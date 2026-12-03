using Vixly.Operations.Application.Collections;

namespace Vixly.Operations.Application.UseCases.Collections.ListMyOperationsPickups;

// =========================================================
// FILE: ListMyOperationsPickupsRequest.cs
//
// PURPOSE:
// The customer’s door pickups, newest first.
//
// RESPONSIBILITIES:
// - Carry the caller’s input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class ListMyOperationsPickupsRequest
{
    public string? SessionToken { get; init; }
}
