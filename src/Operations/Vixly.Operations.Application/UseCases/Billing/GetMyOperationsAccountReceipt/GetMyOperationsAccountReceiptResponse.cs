using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Billing.GetMyOperationsAccountReceipt;

// =========================================================
// FILE: GetMyOperationsAccountReceiptResponse.cs
//
// PURPOSE:
// The receipt of a payment on the customer's own credit account, as a PDF (credit accounts, owner, 2026-11-11, section 5).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetMyOperationsAccountReceiptResponse
{
    private GetMyOperationsAccountReceiptResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public byte[] Content { get; private init; } = Array.Empty<byte>();

    public string FileName { get; private init; } = string.Empty;

    public static GetMyOperationsAccountReceiptResponse Success(byte[] content, string fileName) =>
        new() { Succeeded = true, Content = content ?? throw new ArgumentNullException(nameof(content)), FileName = fileName };

    public static GetMyOperationsAccountReceiptResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetMyOperationsAccountReceiptResponse { Error = error };
    }
}
