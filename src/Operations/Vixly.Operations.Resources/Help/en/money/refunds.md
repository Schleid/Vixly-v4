---
slug: refunds
title: Refund a payment
summary: A refund returns money after an eligible credit on a paid invoice at your company.
section: money
order: 40
permissions: [ops.payments.refund]
conditions: []
routes: []
related: [credit-notes-and-voids, invoices]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoiceRefundForm.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Cashier/RefundOperationsPayment/RefundOperationsPaymentUseCase.cs
updated: 2026-11-11
review: ok
---

A refund returns money after an eligible credit on a paid invoice at {brandName}. A credit note alone is not a refund.

## Steps
1. Open the intended invoice and review its payments and approved credit notes.
2. Find the refund form when a refundable balance is available. Confirm the displayed maximum before entering a value.
3. Choose **Method** and enter **Amount** no higher than the refundable balance.
4. Enter **Reason** and the applicable **Reference**. For cash, use your own open drawer at the invoice warehouse.
5. Review the customer, method and amount with care, then choose **Give back** only for the actual refund being made.
6. Check the refund record and remaining refundable balance before making another refund.

## What happens next
The refund is recorded against the invoice and cash drawer where applicable. It does not create a second credit note.

## Worked example
An invoice of 30 was paid in full and later receives an approved credit of 5. Its refundable amount is 5, not the original 30. Open the refund form, choose an offered refund method, enter no more than 5, and provide the reason and reference. For a cash refund, physically return the money from your own open drawer at the paying warehouse and check the refund record afterward.

## If the next action is unavailable
A requested credit that has not been approved is not a refundable balance. An invoice merely reduced before payment may have nothing to return. Check prior refunds before retrying after an interruption. The record must describe an actual refund; recording a transfer reference does not send a bank transfer by itself. Where a card refund is offered, read its provider result rather than assuming it completed instantly.

## On this screen
1. Method Cash Bank transfer; 2. Amount; 3. Reason.

[![Refund a payment](/help/media/operations-v2/en-refunds.png)](/help/media/operations-v2/en-refunds.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
