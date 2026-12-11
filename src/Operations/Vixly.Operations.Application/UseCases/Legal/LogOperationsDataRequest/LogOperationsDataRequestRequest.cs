namespace Vixly.Operations.Application.UseCases.Legal.LogOperationsDataRequest;

// =========================================================
// FILE: LogOperationsDataRequestRequest.cs
//
// PURPOSE:
// Logs a customer's request about their data, with its deadline (owner, 2026-12-03).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class LogOperationsDataRequestRequest
{
    // The customer's code, email or phone.
    public string? Customer { get; init; }

    public Vixly.Operations.Domain.Legal.OperationsDataRequestKind Kind { get; init; } = Vixly.Operations.Domain.Legal.OperationsDataRequestKind.See;

    public DateOnly ReceivedOn { get; init; }

    public string? Details { get; init; }
}
