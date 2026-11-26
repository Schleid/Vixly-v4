using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Credit.UploadOperationsCreditContract;

// =========================================================
// FILE: UploadOperationsCreditContractResponse.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): upload a new version, a PDF per language.
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class UploadOperationsCreditContractResponse
{
    private UploadOperationsCreditContractResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public int Version { get; private init; }

    public int Asked { get; private init; }

    public static UploadOperationsCreditContractResponse Success(int version, int asked) =>
        new() { Succeeded = true, Version = version, Asked = asked };

    public static UploadOperationsCreditContractResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new UploadOperationsCreditContractResponse { Error = error };
    }
}
