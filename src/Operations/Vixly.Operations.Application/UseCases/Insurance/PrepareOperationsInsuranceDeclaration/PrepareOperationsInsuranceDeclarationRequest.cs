namespace Vixly.Operations.Application.UseCases.Insurance.PrepareOperationsInsuranceDeclaration;

// =========================================================
// FILE: PrepareOperationsInsuranceDeclarationRequest.cs
//
// PURPOSE:
// Prepare the declaration to the insurer of a policy for the period that ended last (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class PrepareOperationsInsuranceDeclarationRequest
{
    public Guid PolicyId { get; init; }

}
