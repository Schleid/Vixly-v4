namespace Vixly.Operations.Application.UseCases.Insurance.GetOperationsInsuranceDeclaration;

// =========================================================
// FILE: GetOperationsInsuranceDeclarationRequest.cs
//
// PURPOSE:
// One declaration to the insurer as a document, for its CSV and PDF (claims step 3, 2026-11-08).
//
// RESPONSIBILITIES:
// - Carry the caller's input
//
// IMPORTANT NOTES:
// - Validated by the use case and the domain
// =========================================================
public sealed class GetOperationsInsuranceDeclarationRequest
{
    public Guid DeclarationId { get; init; }

}
