using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Claims.GetOperationsClaimFile;

// =========================================================
// FILE: GetOperationsClaimFileResponse.cs
//
// PURPOSE:
// A claim's evidence file, for its handler (Slice 5B step 2; design approved by the owner, 2026-10-19; built 2026-11-06).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsClaimFileResponse
{
    private GetOperationsClaimFileResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public byte[] Content { get; private init; } = Array.Empty<byte>();

    public string ContentType { get; private init; } = string.Empty;

    public string Name { get; private init; } = string.Empty;

    public static GetOperationsClaimFileResponse Success(byte[] content, string contentType, string name)
    {
        return new GetOperationsClaimFileResponse { Succeeded = true, Content = content, ContentType = contentType, Name = name };
    }

    public static GetOperationsClaimFileResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsClaimFileResponse { Error = error };
    }
}
