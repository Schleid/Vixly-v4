---
slug: confirm-zelle-and-transfers
title: Confirm Zelle and bank transfers
summary: Use the verification list to decide whether money actually reached your company.
section: money
order: 30
permissions: [ops.payments.confirm]
conditions: []
routes: [/staff/cashier/verify]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Cashier/VerifyPaymentsPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Cashier/ListOperationsPaymentsToVerify/ListOperationsPaymentsToVerifyUseCase.cs
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCashierEndpoints.cs
updated: 2026-11-11
review: ok
---

Use the verification list to decide whether money actually reached {brandName}. A customer's submission alone does not prove receipt.

## Steps
1. Open **Payments to verify** and identify the payment and invoice.
2. Compare the method, amount and supplied reference with the actual bank or Zelle activity.
3. Check each pending payment line separately. Do not use a screenshot or confirmation number alone as proof of cleared funds.
4. Enter **Bank reference, or why it did not arrive** with the bank reference or a clear explanation of why the money did not arrive.
5. Choose **Received** only when the funds are verified; otherwise use **Not received** when that is the correct conclusion.
6. Read the updated payment state before telling another colleague it has been confirmed.

## What happens next
The decision updates the pending payment. Other unpaid amounts or parcel holds may still prevent release.

## Worked example
A customer reports transferring 30 with reference DEMO-REFERENCE. Match the destination account, actual amount and bank activity to that payment line. Record the bank reference or the reason it cannot be confirmed, then choose the appropriate received/not-received decision. Review the updated invoice balance afterward. For a mixed payment, verify the pending transfer line, not an already confirmed cash line.

## If the next action is unavailable
A customer screenshot or transfer notification is supporting information, not confirmation that the company received usable funds. A not-received result makes the amount owed again and can notify the customer. Do not mark received merely to unblock a shipment, or submit another confirmation because a colleague has not yet refreshed their page.

## On this screen
1. Bank reference, or why it did not arrive; 2. Received; 3. Not received.

[![Confirm Zelle and bank transfers](/help/media/operations-v2/en-confirm-zelle-and-transfers.png)](/help/media/operations-v2/en-confirm-zelle-and-transfers.png)

Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.
