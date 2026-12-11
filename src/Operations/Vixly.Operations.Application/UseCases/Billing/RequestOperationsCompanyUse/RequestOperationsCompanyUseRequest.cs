namespace Vixly.Operations.Application.UseCases.Billing.RequestOperationsCompanyUse;

// =========================================================
// FILE: RequestOperationsCompanyUseRequest.cs
//
// PURPOSE:
// Ask to clear a company shipment's invoice as company use (owner, 2026-11-05, C-4, C-5).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain; the reason is required
// =========================================================
public sealed class RequestOperationsCompanyUseRequest
{
    public Guid ShipmentId { get; init; }

    public string? Reason { get; init; }

    // The form's key (ADR-0019): sent twice, one request.
    public Guid RequestKey { get; init; }
}
