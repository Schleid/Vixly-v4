using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Billing.GetMyOperationsCreditDocument;

// =========================================================
// FILE: GetMyOperationsCreditDocumentResponse.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): the contract to read before signing, or the customer's signed copy.
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetMyOperationsCreditDocumentResponse
{
    private GetMyOperationsCreditDocumentResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public byte[] Content { get; private init; } = Array.Empty<byte>();

    public string FileName { get; private init; } = string.Empty;

    public static GetMyOperationsCreditDocumentResponse Success(byte[] content, string fileName) =>
        new() { Succeeded = true, Content = content, FileName = fileName };

    public static GetMyOperationsCreditDocumentResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetMyOperationsCreditDocumentResponse { Error = error };
    }
}
