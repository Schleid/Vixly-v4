---
slug: subscription-invoices
title: Read your subscription invoices
summary: Subscription billing concerns the service account used by your company.
section: team-and-company
order: 70
permissions: [ops.company.view]
conditions: []
routes: []
related: [plan-shipments, licences-and-devices]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/BillingPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCompanyEndpoints.cs
updated: 2026-11-11
review: ok
---

Subscription billing concerns the service account used by {brandName}. These invoices are separate from invoices the company issues to its shipping customers.

## Steps
1. Open **Billing** from the company area.
2. Review the plan, billing term, renewal or end date and licence usage shown.
3. Find the intended number under **Invoices**. Compare issue date, due date, total and remaining balance.
4. Open the billing document offered for that invoice and check that it belongs to the intended billing period.
5. Use **Pay online** only when payment is intended and the link is offered. Review the external payment details before completing any payment. The payment page opens by itself; if it does not, select **Continue to payment**.
6. Return to billing afterward to check the recorded status; opening a payment page alone does not settle an invoice.

## What happens next
Overdue subscription bills and customer shipment balances are different obligations. Do not use the customer cashier to settle the company's subscription invoice.

## Worked example
Find the subscription invoice for the intended billing period and compare its number, issue date, due date, total and balance. Read the plan and licence information separately from shipping charges issued to customers. If payment is needed, review the offered online-payment destination and amount, complete payment through that process, then return to check the recorded status.

## If the next action is unavailable
Opening a payment page is not payment confirmation. A customer's shipment invoice belongs in the customer cashier, while the company's subscription invoice belongs here. Do not enter the subscription number as a customer invoice or record an unrelated cash receipt to make this balance disappear.

## On this screen
1. Pay online.

[![Read your subscription invoices](/help/media/operations-v2/en-subscription-invoices.png)](/help/media/operations-v2/en-subscription-invoices.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
