---
slug: credit-notes-and-voids
title: Request or decide a credit note or void
summary: Credit notes correct charges at your company; voids cancel an eligible invoice.
section: money
order: 60
permissions: [ops.credits.request, ops.credits.approve]
conditions: []
routes: [/staff/invoices/credits]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoiceRequestForm.razor
  - src/Operations/Vixly.Operations.Web/Components/Invoices/InvoiceCredits.razor
  - src/Operations/Vixly.Operations.Web/Components/Invoices/CreditRequestsPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Billing/RequestOperationsCredit/RequestOperationsCreditUseCase.cs
updated: 2026-11-11
review: ok
---

Credit notes correct charges at {brandName}; voids cancel an eligible invoice. The requester and decision maker must be different people.

## Steps
1. Open the invoice and inspect its lines, payments and previous requests.
2. When the request form is offered, enter the credit amount before tax on each affected line and **Reason**. The reason appears on the document.
3. Choose **Ask for a credit note**; use **Ask for the void of the invoice** only when the whole-invoice cancellation is offered and appropriate.
4. For decisions, open the waiting requests and review the invoice, amounts and explanation. Do not decide your own request.
5. When decision controls are offered, choose **Approve** or enter **Note (when refusing)** and choose **Refuse**.
6. Review the final state and document before telling the customer the correction is complete.

## What happens next
A request is not an approval. A credit on money already paid may leave an amount to refund through the separate refund workflow.

## Worked example
To correct one overcharged line, request only the eligible remaining amount before tax on that line and write a reason suitable for the customer-facing document. To cancel an eligible unpaid invoice completely, use the offered void request instead. A different person reviews the requested amount and reason before approving or refusing. Open the resulting document and inspect the new balance; an approval may still leave money to refund if the invoice had already been paid.

## If the next action is unavailable
You cannot decide your own request. An invoice with payments, credits or an existing waiting request may not offer the same cancellation actions. Do not request a second full credit to make a partial request easier to approve. Refusal needs an explanation; a request remaining visible as waiting has not yet changed the invoice as an approved correction.

## On this screen
1. Reason; 2. Ask for a credit note.

[![Request or decide a credit note or void](/help/media/operations-v2/en-credit-notes-and-voids.png)](/help/media/operations-v2/en-credit-notes-and-voids.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
