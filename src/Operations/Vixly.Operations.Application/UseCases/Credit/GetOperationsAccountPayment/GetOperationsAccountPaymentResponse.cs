using Vixly.Operations.Application.Billing;
using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Credit.GetOperationsAccountPayment;

// =========================================================
// FILE: GetOperationsAccountPaymentResponse.cs
//
// PURPOSE:
// Read a payment on a credit account, its receipt, or the receipt as a PDF (credit accounts, owner, 2026-11-11, section 5).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class GetOperationsAccountPaymentResponse
{
    private GetOperationsAccountPaymentResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    public OperationsAccountReceipt? Receipt { get; private init; }

    // The PDF, when asked.
    public byte[]? Content { get; private init; }

    public string FileName => (Receipt?.Payment.Number ?? "receipt") + ".pdf";

    public static GetOperationsAccountPaymentResponse Success(OperationsAccountReceipt receipt, byte[]? content)
    {
        ArgumentNullException.ThrowIfNull(receipt);

        return new GetOperationsAccountPaymentResponse { Succeeded = true, Receipt = receipt, Content = content };
    }

    public static GetOperationsAccountPaymentResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new GetOperationsAccountPaymentResponse { Error = error };
    }
}
