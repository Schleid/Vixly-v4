namespace Vixly.Operations.Application.UseCases.Insurance.MarkOperationsInsuranceDeclarationSent;

// =========================================================
// FILE: MarkOperationsInsuranceDeclarationSentRequest.cs
//
// PURPOSE:
// Record that a declaration was sent to the insurer (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class MarkOperationsInsuranceDeclarationSentRequest
{
    public Guid DeclarationId { get; init; }

}
