using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Credit.GetOperationsCreditContract;

// =========================================================
// FILE: GetOperationsCreditContractResponse.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): the company's versions, on Settings → Credit → Contract.
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsCreditContractResponse
{
    private GetOperationsCreditContractResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    // Newest first.
    public IReadOnlyList<Vixly.Operations.Domain.Billing.OperationsCreditContract> Versions { get; private init; } = Array.Empty<Vixly.Operations.Domain.Billing.OperationsCreditContract>();

    // The person may upload (the credit department's right).
    public bool CanUpload { get; private init; }

    public static GetOperationsCreditContractResponse Success(IReadOnlyList<Vixly.Operations.Domain.Billing.OperationsCreditContract> versions, bool canUpload) =>
        new() { Succeeded = true, Versions = versions, CanUpload = canUpload };

    public static GetOperationsCreditContractResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsCreditContractResponse { Error = error };
    }
}
