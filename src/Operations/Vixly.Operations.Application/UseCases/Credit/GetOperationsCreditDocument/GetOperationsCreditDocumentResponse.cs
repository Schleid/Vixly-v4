using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Credit.GetOperationsCreditDocument;

// =========================================================
// FILE: GetOperationsCreditDocumentResponse.cs
//
// PURPOSE:
// The credit contract (credit accounts, owner, 2026-11-11, section 8): a version's PDF in a language, or a customer's signed copy.
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsCreditDocumentResponse
{
    private GetOperationsCreditDocumentResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }


    public byte[] Content { get; private init; } = Array.Empty<byte>();

    public string FileName { get; private init; } = string.Empty;

    public static GetOperationsCreditDocumentResponse Success(byte[] content, string fileName) =>
        new() { Succeeded = true, Content = content, FileName = fileName };

    public static GetOperationsCreditDocumentResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsCreditDocumentResponse { Error = error };
    }
}
