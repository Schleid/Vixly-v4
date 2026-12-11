---
slug: take-a-payment
title: Take a payment at the cashier
summary: Use the cashier to settle an invoice for your company.
section: money
order: 10
permissions: [ops.payments.take]
conditions: []
routes: [/staff/cashier, /staff/cashier/invoices/{invoiceId:guid}]
related: [cash-drawers, confirm-zelle-and-transfers, account-payments]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Cashier/CashierInvoicePage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCashierEndpoints.cs
  - src/Operations/Vixly.Operations.Application/UseCases/Cashier/GetOperationsCashierInvoice/GetOperationsCashierInvoiceUseCase.cs
updated: 2026-11-11
review: ok
---

Use the cashier to settle an invoice for {brandName}. An account payment follows its own account-payment workflow.

## Steps
1. Open **Cashier**, enter the customer or invoice information and choose **Find**.
2. Verify the customer and open **Pay** beside the intended invoice.
3. Review what remains due. Choose **Method**, enter **Amount** and the reference when needed.
4. For cash, use your open drawer at this warehouse and record the cash received. Add the payment lines; they must cover the invoice in full.
5. If a card is offered, process it last for the remaining amount. Follow the displayed payment page or reader instructions.
6. Choose **Take the payment** for the applicable non-card payment and check its result before serving the next customer.

## What happens next
A transfer awaiting confirmation is not confirmed money. Review payment state and any remaining balance; do not promise package release from the entry alone.

## Worked example
For an invoice owing 30, a customer may give 20 in cash and settle the remaining 10 using another offered method. Enter the cash payment amount separately from the cash physically handed over; the latter is used to work out change. Add the line and check the remaining amount before adding another. If using a card, process the card last for the remainder. Verify the resulting payment record and receipt instead of relying on an opened card page or a clicked button.

## If the next action is unavailable
Cash is unavailable without your open drawer at the paying warehouse. The invoice payment must cover its remaining balance; payments on credit accounts use the separate account-payment desk and can be any eligible amount. A Zelle or transfer line may await confirmation. Do not tell the warehouse that money is confirmed until the displayed state establishes it.

## On this screen
1. Method Cash Bank transfer; 2. Amount; 3. Cash handed over.

[![Take a payment at the cashier](/help/media/operations-v2/en-take-a-payment.png)](/help/media/operations-v2/en-take-a-payment.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
