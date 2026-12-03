using Vixly.Shared.Kernel.Errors;

namespace Vixly.Operations.Application.UseCases.Billing.PayMyOperationsAccount;

// =========================================================
// FILE: PayMyOperationsAccountResponse.cs
//
// PURPOSE:
// The customer pays its credit account by Zelle or bank transfer on the portal (credit accounts, owner, 2026-11-11, section 6).
//
// RESPONSIBILITIES:
// - Report success with its values, or the error code
//
// IMPORTANT NOTES:
// - Failure carries a code, never text (L-1)
// =========================================================
public sealed class PayMyOperationsAccountResponse
{
    private PayMyOperationsAccountResponse()
    {
    }

    public bool Succeeded { get; private init; }

    public Error? Error { get; private init; }

    // The customer's code: written in the memo, so the company knows whose account it is.
    public string Memo { get; private init; } = string.Empty;

    public decimal Amount { get; private init; }

    public string CurrencyCode { get; private init; } = string.Empty;

    // Zelle: the terms; bank transfer: the instructions; in the customer's language.
    public string? Text { get; private init; }

    public string? Tag { get; private init; }

    public string? Contact { get; private init; }

    public string? Name { get; private init; }

    public bool HasQr { get; private init; }

    // Once reported: the receipt.
    public Guid? AccountPaymentId { get; private init; }

    public string? PaymentNumber { get; private init; }

    public static PayMyOperationsAccountResponse Success(string memo, decimal amount, string currencyCode, string? text, string? tag, string? contact, string? name, bool hasQr) =>
        new() { Succeeded = true, Memo = memo, Amount = amount, CurrencyCode = currencyCode, Text = text, Tag = tag, Contact = contact, Name = name, HasQr = hasQr };

    public static PayMyOperationsAccountResponse Reported(Guid accountPaymentId, string paymentNumber) =>
        new() { Succeeded = true, AccountPaymentId = accountPaymentId, PaymentNumber = paymentNumber };

    public static PayMyOperationsAccountResponse Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new PayMyOperationsAccountResponse { Error = error };
    }
}
