using Vixly.Operations.Application.Ports;

namespace Vixly.Operations.Application.Company;

// =========================================================
// FILE: OperationsBillingView.cs
//
// PURPOSE:
// What the billing page shows (Slice 1E).
//
// RESPONSIBILITIES:
// - Carry the plan, the invoices and the billing PDFs
//
// IMPORTANT NOTES:
// - Read-only
// =========================================================
public sealed record OperationsBillingView(
    OperationsSubscription? Subscription,
    IReadOnlyList<OperationsInvoice> Invoices,
    int InvoiceCount,
    IReadOnlyList<OperationsBillingDocument> Documents,
    int DocumentCount,
    IReadOnlyList<OperationsPlanOption>? Plans = null,
    IReadOnlyList<OperationsDevice>? Devices = null,
    OperationsDeviceSeats? Seats = null,
    bool PasswordConfirms = false,
    OperationsPayments? Payments = null,
    bool IsOwner = false)
{
    // Owner, 2026-11-19 (P-2): the change invoice to pay while a change waits for payment (the newest unpaid one asked since).
    public OperationsInvoice? WaitingInvoice => Subscription?.Pending is { } pending
        ? Invoices.Where(item => item.Kind == "change" && item.Balance > 0 && item.Status is not ("paid" or "void") && item.IssuedUtc >= pending.EffectiveUtc.AddMinutes(-5))
            .OrderByDescending(item => item.IssuedUtc).FirstOrDefault()
        : null;

    // The plan the company is on, among those offered (matched by code).
    public OperationsPlanOption? CurrentPlan => Subscription is { } subscription ? Plans?.FirstOrDefault(item => item.Code == subscription.PlanCode) : null;
}
