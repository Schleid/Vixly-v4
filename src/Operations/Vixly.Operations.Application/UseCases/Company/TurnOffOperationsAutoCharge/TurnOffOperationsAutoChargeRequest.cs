namespace Vixly.Operations.Application.UseCases.Company.TurnOffOperationsAutoCharge;

// =========================================================
// FILE: TurnOffOperationsAutoChargeRequest.cs
//
// PURPOSE:
// The company's Owner turns off automatic charging of the saved card; invoices are then paid by link (owner, 2026-12-03: Terms 9.1).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class TurnOffOperationsAutoChargeRequest
{
    // The second factor (authenticator code, or the password when the company allows it).
    public string Code { get; init; } = string.Empty;
}
